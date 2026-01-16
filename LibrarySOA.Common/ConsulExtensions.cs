using Consul;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LibrarySOA.Common
{
    public static class ConsulExtensions
    {
        public static IServiceCollection AddConsulConfig(this IServiceCollection services, IConfiguration configuration)
        {
            var consulAddress = configuration["Consul:Host"] ?? "http://localhost:8500";

            services.AddSingleton<IConsulClient, ConsulClient>(p => new ConsulClient(cfg =>
            {
                cfg.Address = new Uri(consulAddress);
            }));

            return services;
        }

        public static WebApplication UseConsul(this WebApplication app)
        {
            var config = app.Configuration;
            var consulClient = app.Services.GetRequiredService<IConsulClient>();
            var lifetime = app.Lifetime;

            var serviceName = config["Consul:ServiceName"] ?? app.Environment.ApplicationName;
            var serviceHost = config["Consul:ServiceHost"] ?? "localhost";

            // 🔹 Lấy port HTTPS từ appsettings.json
            var servicePort = int.TryParse(config["Consul:ServicePort"], out var p) ? p : 5001;
            var scheme = "https"; // 🔹 cố định HTTPS

            // 🔹 Health check path
            var healthCheckPath = "/health"; // bạn cần tạo endpoint /health trả 200 OK trong controller

            lifetime.ApplicationStarted.Register(() =>
            {
                Task.Run(async () =>
                {
                    try
                    {
                        var registration = new AgentServiceRegistration
                        {
                            ID = $"{serviceName}-{Guid.NewGuid()}",
                            Name = serviceName,
                            Address = "localhost",
                            Port = servicePort,
                            Check = new AgentServiceCheck
                            {
                                HTTP = $"{scheme}://localhost:{servicePort}/health",
                                Interval = TimeSpan.FromSeconds(10),
                                Timeout = TimeSpan.FromSeconds(5),
                                DeregisterCriticalServiceAfter = TimeSpan.FromMinutes(1)
                            }
                        };

                        await consulClient.Agent.ServiceRegister(registration);
                        Console.WriteLine($"[Consul] Registered {registration.Name} @ {scheme}://{serviceHost}:{servicePort}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[Consul] Register failed: {ex.Message}");
                    }
                });
            });

            lifetime.ApplicationStopping.Register(() =>
            {
                Task.Run(async () =>
                {
                    try
                    {
                        var allServices = await consulClient.Agent.Services();
                        var service = allServices.Response.Values
                            .FirstOrDefault(s => s.Service.Equals(serviceName, StringComparison.OrdinalIgnoreCase));

                        if (service != null)
                        {
                            await consulClient.Agent.ServiceDeregister(service.ID);
                            Console.WriteLine($"🧹 [Consul] Deregistered {service.Service}");
                        }
                    }
                    catch { }
                });
            });

            return app;
        }
    }
}
