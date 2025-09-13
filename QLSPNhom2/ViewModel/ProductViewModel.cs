using QLSPNhom2.DTO;

namespace QLSPNhom2.ViewModel
{
    // ProductViewModel
    public class ProductViewModel : Paging
    {
        public List<CategoryDTO> Categories { get; set; } = new();
        public List<ProductDTO> Products { get; set; } = new();
        public ProductDTO Request { get; set; } = new();
        public ProductDTO Response { get; set; }
        public string? KeyWord { get; set; }
        public int? CategoryId { get; set; }
        public Paging Paging { get; set; } = new Paging();

        // NEW: dùng để mở lại modal khi có lỗi
        public bool ShowCreateModal { get; set; }
    }


}
