using System.ComponentModel.DataAnnotations;

namespace SoaClient.Models
{
    public class CategoryViewModel
    {
        // Tên property phải khớp với JSON trả về từ Service (không phân biệt hoa thường)
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [Display(Name = "Tên danh mục")]
        public string Name { get; set; }

        [Display(Name = "Mô tả")]
        public string Description { get; set; }
    }
}