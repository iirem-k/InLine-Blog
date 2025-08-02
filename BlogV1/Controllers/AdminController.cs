using System.Threading.Tasks;
using BlogV1.Context;
using BlogV1.Identity;
using BlogV1.Models;
using BlogV1.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BlogV1.Controllers
{
    [Authorize] //giriş yapılmazsa admin paneline erişim engellenir
    public class AdminController : Controller
    {
        private readonly BlogDbContext _context;
        private readonly UserManager<BlogIdentityUser> _userManager;
        private readonly SignInManager<BlogIdentityUser> _signInManager;
        public AdminController(BlogDbContext context, UserManager<BlogIdentityUser> userManager, SignInManager<BlogIdentityUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public IActionResult Index()
        {
            var dashboard = new DashboardViewModel();
            var toplamblogsayisi = _context.Blogs.Count();
            var toplamgoruntulenme = _context.Blogs.Select(x => x.ViewCount).Sum();
            var encokgoruntulenenblog = _context.Blogs.OrderByDescending(x => x.ViewCount).FirstOrDefault();
            var ensonyayinlananblog = _context.Blogs.OrderByDescending(x => x.publishDate).FirstOrDefault();
            var toplamyorumsayisi = _context.Comments.Count();
            var encokyorumalanblogId = _context.Comments.GroupBy(x => x.BlogId)// blog Id ye göre grupla
                .OrderByDescending(g => g.Count()) //Grupları yorum sayısına göre azalan sırala
                .Select(g => g.Key)// en çok yorum alan blog Id yi al
                .FirstOrDefault(); // ilk sonucu getir
            var encokyorumalanblog = _context.Blogs.Where(x => x.Id == encokyorumalanblogId).FirstOrDefault();

            dashboard.TotalBlogCount = toplamblogsayisi;
            dashboard.TotalViewCount = toplamgoruntulenme;
            dashboard.MostviewedCount = encokgoruntulenenblog;
            dashboard.LatesBlog = ensonyayinlananblog;
            dashboard.TotalCommentCount = toplamyorumsayisi;
            dashboard.MostCommentedBlog = encokyorumalanblog;

            return View(dashboard);
        }
        public IActionResult Blogs()
        {
            var blogs = _context.Blogs.ToList();
            return View(blogs);
        }
        public IActionResult EditBlog(int id)
        {
            var blog = _context.Blogs.Where(x => x.Id == id).FirstOrDefault();
            return View(blog);
        }
        //blog silme
        public IActionResult DeleteBlog(int id) // silinecek işlemin seçilmesi için id kullanılıyor
        {
            var blog = _context.Blogs.Where(x => x.Id == id).FirstOrDefault(); // id ile blog buluyor
            _context.Blogs.Remove(blog);
            _context.SaveChanges();
            return RedirectToAction("Blogs");
        }
        //blog kaydetme işlemi
        // edit post işlemi
        [HttpPost]
        public IActionResult EditBlog(Blog model)
        {
            var blog = _context.Blogs.Where(x => x.Id == model.Id).FirstOrDefault();
            blog.Name = model.Name;
            blog.Description = model.Description;
            blog.Tags = model.Tags;
            blog.ImageUrl = model.ImageUrl;
            _context.SaveChanges();
            return RedirectToAction("Blogs");
        }
        //status toggle aç kapa blogu
        // blog aç kapa işlemi 
        public IActionResult ToggleStatus(int id)
        {
            var blog = _context.Blogs.Where(x => x.Id == id).FirstOrDefault(); // id ile blog buluyor bağlanıyor
            if (blog.Status == 1)
            {
                blog.Status = 0;
            }
            else
            {
                blog.Status = 1;
            }
            _context.SaveChanges();
            return RedirectToAction("Blogs");
        }

        // blog ekleme
        public IActionResult CreateBlog()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateBlog(Blog model)
        {
            model.publishDate = DateTime.Now; //postun oluşturulduğu tarih şimdi olsun
            model.Status = 1; // eklenen post aksi işlem yapılmazsa açık olarak eklensin
            _context.Blogs.Add(model);
            _context.SaveChanges();
            return RedirectToAction("Blogs");
        }

        public IActionResult Comments(int? blogId)
        {
            var comments = new List<Comment>();
            if (blogId == null)
            {
                comments = _context.Comments.ToList(); // id si 0sa bütün yorumları getir
            }
            else
            {
                comments = _context.Comments.Where(x => x.BlogId == blogId).ToList(); //id'wi 0 değilse hangi blogun id si varsa onun yorumlarını getirecek
            }
            return View(comments);
        }
        public IActionResult DeleteComment(int id)
        {
            var comment = _context.Comments.Where(x => x.Id == id).FirstOrDefault();
            _context.Comments.Remove(comment);
            _context.SaveChanges();
            return RedirectToAction("Comments");
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (model.Password == model.RePassword)
            {
                var user = new BlogIdentityUser
                {
                    Name = model.Name,
                    Surname = model.Surname,
                    Email = model.Email,
                    UserName = model.Email, // kullanıcı adı olarak email kullanılıyor
                };
                var result = await _userManager.CreateAsync(user, model.Password); // kullanıcıyı oluşturuyor
                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    // Identity hatalarını ModelState'e ekle
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return View(model);
                }
            }
            else
            {
                return View();
            }
        }
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync(); // Oturumu kapat
            // Kullanıcıyı oturumdan çıkart
            //HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Blogs"); // Anasayfaya yönlendir
        }

        public IActionResult Contact()
        {
            var contact = _context.contacts.ToList();
            return View(contact);
        }

    }
}
