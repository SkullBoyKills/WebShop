using System;

namespace WebShop.Models
{
    public class ProductSearchModel
    {
        public string Keyword { get; set; }
        public int? CategoryId { get; set; }
        // Các thuộc tính khác phục vụ cho việc tìm kiếm sản phẩm
    }
}