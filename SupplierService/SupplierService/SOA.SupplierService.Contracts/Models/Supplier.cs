namespace SOA.SupplierService.Contracts.Models
{
    public class Supplier
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        
    }
}