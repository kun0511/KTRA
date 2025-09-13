using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLSPNhom2.DTO;
using QLSPNhom2.Models;
using QLSPNhom2.ViewModel;

namespace QLSPNhom2.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult Index(string? keyWord, int? categoryId, int pageIndex = 1, int pageSize = 5)
        {
            
            var query = from p in _context.Products
                        join c in _context.Categories on p.IdCategory equals c.Id into pc
                        from c in pc.DefaultIfEmpty()
                        select new ProductDTO
                        {
                            Id = p.Id,
                            Name = p.Name,
                            Price = p.Price,
                            Quantity = p.Quantity,
                            Avatar = p.Avatar,
                            IdCategory = p.IdCategory,
                            CategoryName = c != null ? c.Name : null
                        };

            if (!string.IsNullOrWhiteSpace(keyWord))
                query = query.Where(x => x.Name.Contains(keyWord));

            if (categoryId.HasValue && categoryId > 0)
                query = query.Where(x => x.IdCategory == categoryId);

            int totalRecords = query.Count();

            var products = query
                            .Skip((pageIndex - 1) * pageSize)
                            .Take(pageSize)
                            .ToList();

            var vm = new ProductViewModel
            {
                Products = products,
                Categories = _context.Categories
                                     .Select(x => new CategoryDTO { Id = x.Id, Name = x.Name })
                                     .ToList(),
                Paging = new Paging
                {
                    PageIndex = pageIndex,
                    PageSize = pageSize,
                    TotalItem = totalRecords
                },
                KeyWord = keyWord,
                CategoryId = categoryId
            };

            return View(vm);
        }






        [HttpGet]
        public IActionResult Create()
        {
            var model = new ProductViewModel
            {
                Request = new ProductDTO(),
                Categories = _context.Categories
                                     .Select(c => new CategoryDTO { Id = c.Id, Name = c.Name })
                                     .ToList()
            };
            return View(model);
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ProductViewModel model)
        {
            // Validate chọn danh mục
            if (model.Request.IdCategory == 0)
                ModelState.AddModelError("Request.IdCategory", "Vui lòng chọn danh mục");

            if (!ModelState.IsValid)
            {
                // Build lại dữ liệu như Index
                var query = from p in _context.Products
                            join c in _context.Categories on p.IdCategory equals c.Id into pc
                            from c in pc.DefaultIfEmpty()
                            select new ProductDTO
                            {
                                Id = p.Id,
                                Name = p.Name,
                                Price = p.Price,
                                Quantity = p.Quantity,
                                Avatar = p.Avatar,
                                IdCategory = p.IdCategory,
                                CategoryName = c != null ? c.Name : null
                            };

                if (!string.IsNullOrWhiteSpace(model.KeyWord))
                    query = query.Where(x => x.Name.Contains(model.KeyWord));

                if (model.CategoryId.HasValue && model.CategoryId > 0)
                    query = query.Where(x => x.IdCategory == model.CategoryId);

                int pageIndex = model.Paging?.PageIndex > 0 ? model.Paging.PageIndex : 1;
                int pageSize = model.Paging?.PageSize > 0 ? model.Paging.PageSize : 5;

                int totalRecords = query.Count();
                var products = query.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();

                // Gán lại vào model để trả về Index
                model.Products = products;
                model.Categories = _context.Categories
                                           .Select(x => new CategoryDTO { Id = x.Id, Name = x.Name })
                                           .ToList();
                model.Paging = new Paging { PageIndex = pageIndex, PageSize = pageSize, TotalItem = totalRecords };
                model.ShowCreateModal = true; // MỞ LẠI MODAL

                // QUAN TRỌNG: trả về Index, không phải Create
                return View("Index", model);
            }

            // Hợp lệ → lưu
            var product = new Product
            {
                Name = model.Request.Name,
                IdCategory = model.Request.IdCategory,
                Price = model.Request.Price,
                Quantity = model.Request.Quantity,
                ManuDate = DateTime.Now,
                Description = "",
            };

            if (model.Request.FormFileAvatar != null)
            {
                string uploadsFolder = Path.Combine(_environment.WebRootPath, "images");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                string fileName = Guid.NewGuid() + Path.GetExtension(model.Request.FormFileAvatar.FileName);
                using var stream = new FileStream(Path.Combine(uploadsFolder, fileName), FileMode.Create);
                model.Request.FormFileAvatar.CopyTo(stream);
                product.Avatar = "/images/" + fileName;
            }

            // Sau khi lưu thành công
            _context.Products.Add(product);
            _context.SaveChanges();

            // QUAN TRỌNG: RedirectToAction để reload danh sách từ DB
            return RedirectToAction(nameof(Index), new
            {
                pageIndex = model.Paging?.PageIndex ?? 1,
                pageSize = model.Paging?.PageSize ?? 5,
                keyWord = model.KeyWord,
                categoryId = model.CategoryId
            });

        }

        // GET: Hiển thị form Update
        [HttpGet]
        public IActionResult Update(long id)
        {
            var product = _context.Products
                .Where(p => p.Id == id)
                .Select(p => new ProductDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    ManuDate = p.ManuDate,
                    Quantity = p.Quantity,
                    Avatar = p.Avatar,
                    IdCategory = p.IdCategory
                }).FirstOrDefault();

            if (product == null) return NotFound();

            var vm = new ProductViewModel
            {
                Request = product,
                Categories = _context.Categories
                    .Select(c => new CategoryDTO { Id = c.Id, Name = c.Name })
                    .ToList()
            };

            return View(vm);
        }

        // POST: Cập nhật sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(ProductDTO request)
        {
            var product = _context.Products.Find(request.Id);
            if (product == null) return NotFound();

            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.Quantity = request.Quantity;
            product.ManuDate = request.ManuDate == default ? DateTime.Now : request.ManuDate;
            product.IdCategory = request.IdCategory;

            // Xử lý avatar
            if (request.FormFileAvatar != null && request.FormFileAvatar.Length > 0)
            {
                string uploadsFolder = Path.Combine(_environment.WebRootPath, "images");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(request.FormFileAvatar.FileName);
                string fullPath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    request.FormFileAvatar.CopyTo(stream);
                }

                product.Avatar = "/images/" + fileName;
            }

            _context.Products.Update(product);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(long id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            // Xóa file ảnh cũ nếu có
            if (!string.IsNullOrEmpty(product.Avatar))
            {
                var filePath = Path.Combine(_environment.WebRootPath, product.Avatar.TrimStart('/').Replace("/", "\\"));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            _context.Products.Remove(product);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }





    }
}
