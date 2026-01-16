using Microsoft.AspNetCore.Mvc;
using SOA.SupplierService.Contracts;
using SOA.SupplierService.Contracts.Models;
using System.Threading.Tasks;

namespace SOA.SupplierService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuppliersController : ControllerBase
    {
        private readonly ISupplierService _supplierService;

        public SuppliersController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        private int CurrentUserId
        {
            get
            {
                if (Request.Headers.TryGetValue("UserId", out var headerValue) &&
                    int.TryParse(headerValue, out int userId))
                {
                    return userId;
                }
                return 0; 
            }
        }

        // GET: api/Suppliers
        [HttpGet]
        public async Task<IActionResult> GetSuppliers()
        {
            if (CurrentUserId == 0) return Unauthorized();
            var suppliers = await _supplierService.GetAllSuppliersAsync(CurrentUserId);
            return Ok(suppliers);
        }

        // GET: api/Suppliers/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSupplier(int id)
        {
            if (CurrentUserId == 0) return Unauthorized();
            var supplier = await _supplierService.GetSupplierByIdAsync(id, CurrentUserId);
            if (supplier == null) return NotFound();
            return Ok(supplier);
        }

        // POST: api/Suppliers
        [HttpPost]
        public async Task<IActionResult> PostSupplier(Supplier supplier)
        {
            if (CurrentUserId == 0) return Unauthorized();

            // BẢO MẬT: Gán cứng UserId
            supplier.UserId = CurrentUserId;

            var createdSupplier = await _supplierService.CreateSupplierAsync(supplier);
            return CreatedAtAction(nameof(GetSupplier), new { id = createdSupplier.Id }, createdSupplier);
        }

        // PUT: api/Suppliers/1
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSupplier(int id, Supplier supplier)
        {
            if (CurrentUserId == 0) return Unauthorized();
            if (id != supplier.Id) return BadRequest("ID không khớp.");

            var success = await _supplierService.UpdateSupplierAsync(supplier, CurrentUserId);

            if (!success) return NotFound("Không tìm thấy hoặc không có quyền sửa.");
            return NoContent();
        }

        // DELETE: api/Suppliers/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            if (CurrentUserId == 0) return Unauthorized();
            var success = await _supplierService.DeleteSupplierAsync(id, CurrentUserId);

            if (!success) return NotFound("Không tìm thấy hoặc không có quyền xóa.");
            return NoContent();
        }
    }
}