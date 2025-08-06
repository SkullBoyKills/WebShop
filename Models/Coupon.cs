using System;
using System.ComponentModel.DataAnnotations;

namespace WebShop.Models
{
    public class Coupon
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Mã giảm giá là bắt buộc")]
        [StringLength(50, ErrorMessage = "Mã giảm giá không được quá 50 ký tự")]
        public string Code { get; set; }
        
        [StringLength(500, ErrorMessage = "Mô tả không được quá 500 ký tự")]
        public string Description { get; set; }
        
        [Range(0, 100, ErrorMessage = "Phần trăm giảm giá phải từ 0 đến 100")]
        public int DiscountPercent { get; set; } // Phần trăm giảm giá
        
        [Range(0, double.MaxValue, ErrorMessage = "Số tiền giảm giá phải lớn hơn 0")]
        public decimal? DiscountAmount { get; set; } // Số tiền giảm giá cố định (nếu có)
        
        [Required(ErrorMessage = "Ngày bắt đầu là bắt buộc")]
        public DateTime StartDate { get; set; }
        
        [Required(ErrorMessage = "Ngày kết thúc là bắt buộc")]
        public DateTime EndDate { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "Giới hạn sử dụng phải lớn hơn 0")]
        public int UsageLimit { get; set; } // Số lần sử dụng tối đa
        
        public int Used { get; set; } // Số lần đã sử dụng
        
        public bool IsActive { get; set; }
    }
}
