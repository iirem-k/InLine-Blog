using BlogV1.Context;
using BlogV1.Identity;
using BlogV1.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BlogV1.Controllers
{
    public class AccountController : Controller
    {
        private readonly BlogDbContext _context;
        private readonly UserManager<BlogIdentityUser> _userManager;
        private readonly SignInManager<BlogIdentityUser> _signInManager;
        public AccountController(BlogDbContext context, UserManager<BlogIdentityUser> userManager, SignInManager<BlogIdentityUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email); // email ile kullanıcıyı bul
            if (user == null)
            {
                return View();
            }
            var result = await _signInManager.PasswordSignInAsync(user, model.Password, true, false); // kullanıcıyı şifre ile giriş yapmaya çalış
            if (result.Succeeded) // giriş başarılıysa
            {
                return RedirectToAction("Index", "Admin"); // anasayfaya yönlendir
            }
            else
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre yanlış!!!"); // hata mesajı ekle
                return View(); // tekrar giriş sayfasını göster
            }
        }
    }
}
