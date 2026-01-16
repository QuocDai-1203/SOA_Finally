using System.ComponentModel.DataAnnotations;

namespace SoaClient.Models
{
    public class SupplierViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên nhà cung cấp là bắt buộc")]
        [Display(Name = "Tên Nhà cung cấp")]
        public string Name { get; set; }

        [Display(Name = "Người liên hệ")]
        public string ContactPerson { get; set; }

        [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [Display(Name = "Địa chỉ")]
        public string Address { get; set; }
    }
}