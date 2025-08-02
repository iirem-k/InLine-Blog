using System.Security.Cryptography.Xml;
using BlogV1.Context;
using BlogV1.Identity;
using BlogV1.Models;
using BlogV1.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BlogV1.Controllers
{
    public class BlogsController : Controller
    {
        private readonly BlogDbContext _context;
        public BlogsController(BlogDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            //var blogs = _context.Blogs.ToList();
            //blogsta olanları döndür 
            //razora göndereceğimiz veriyi view içinde yazdık
            var blogs = _context.Blogs.Where(x => x.Status == 1).ToList();
            return View(blogs);
        }
        public IActionResult Details(int id)
        {
            var blog= _context.Blogs.Where(x=> x.Id== id).FirstOrDefault();
            //readmore dediğin zaman ayrı bloglar gelmesini sağlar

            blog.ViewCount += 1; // blogun viewcountunu 1 artır
            _context.SaveChanges(); // değişiklikleri kaydet
            //blogun yorumlarını da çekmek için view bag
            var comment = _context.Comments.Where(x => x.BlogId == id).ToList();
            ViewBag.Comments = comment.ToList();
            return View(blog);
        }
        // db veri gönderi
        [HttpPost]
        public IActionResult CreateComment(Comment model)
        {
            model.PublishDate = DateTime.Now;// modelin publishdate özelliğini güncel tarih yap
            _context.Comments.Add(model); // modeli db ye ekle

            var blog = _context.Blogs.Where(x=> x.Id == model.BlogId).FirstOrDefault(); // blogu bul
            blog.CommentCount += 1; // blogun yorum sayısını 1 artır

            _context.SaveChanges();  // değişiklikleri kaydet
            return RedirectToAction("Details", new {id = model.BlogId});  
        }
        public IActionResult About()
        {
            return View();
        }
        public IActionResult Contact()
        {
            return View();
        }
        [HttpPost] 
        public IActionResult CreateContact(Contact model)
        {
            model.CreatedAt = DateTime.Now; 
            _context.contacts.Add(model);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Support()
        {
            return View();
        }
    }
}
