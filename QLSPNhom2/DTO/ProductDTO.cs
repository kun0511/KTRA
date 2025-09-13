using QLSPNhom2.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLSPNhom2.DTO
{
    public class ProductDTO
    {
        public long Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public double Price { get; set; }
        public DateTime ManuDate { get; set; }
        public int Quantity { get; set; }
        public string? Avatar { get; set; }
        public IFormFile? FormFileAvatar { get; set; }
        public long IdCategory { get; set; }

        // thêm để hiển thị tên danh mục
        public string? CategoryName { get; set; }
    }

}
