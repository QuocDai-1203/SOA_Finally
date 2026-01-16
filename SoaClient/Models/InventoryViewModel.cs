using System.ComponentModel.DataAnnotations;

namespace SoaClient.Models
{
    public class StockAdjustmentViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn sản phẩm")]
        [Display(Name = "Sản phẩm")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Số lượng nhập là bắt buộc")]
        [Range(1, 100000, ErrorMessage = "Số lượng nhập phải lớn hơn 0")]
        [Display(Name = "Số lượng nhập")]
        public int Amount { get; set; }
    }
}