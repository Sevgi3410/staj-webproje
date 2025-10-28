using Eticaret.Core.Entities;
using Eticaret.Data;
using Eticaret.Servis.Abstract;
using Eticaret.WebUI.Models;
using Eticaret.WebUI.Utils;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Security.Claims;

namespace Eticaret.WebUI.Controllers
{
    public class AccountController : Controller
    {
       /* private readonly DatebaseContext _context;

        public AccountController(DatebaseContext context)
        {
            _context = context;
        }
       */

        private readonly IService<AppUser> _service;
        private readonly IService<Order> _servicOrder;

        public AccountController(IService<AppUser> service, IService<Order> servicOrder)
        {
            _service = service;
            _servicOrder = servicOrder;
        }

        [Authorize]
        public async Task<IActionResult> Index()
        {
            AppUser user = await _service.GetAsync(x => x.UserGuid.ToString() == HttpContext.User.FindFirst("UserGuid").Value);
            if (user is null)
            {
                return NotFound();
            }
            var model = new UserEditViewModel()
            {
                Email = user.Email,
                Id = user.Id,
                Name = user.Name,
                Password = user.Password,
                Phone = user.Phone,
                Surname = user.Surname
            };
            return View(model);
        }

        [HttpPost, Authorize]
        public async Task<IActionResult> IndexAsync(UserEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    AppUser user = await _service.GetAsync(x => x.UserGuid.ToString() == HttpContext.User.FindFirst("UserGuid").Value);
                    if (user is not null)
                    {
                        user.Email = model.Email;
                        user.Name = model.Name;
                        user.Password = model.Password;
                        user.Phone = model.Phone;
                        user.Surname = model.Surname;
                        _service.Update(user);
                        var sonuc = _service.SaveChanges();


                        if (sonuc > 0)
                        {
                            TempData["Message"] = @"<div class=""alert alert-success alert-dismissible fade show"" role=""alert"">
    <strong>Kayıt Başarıyla Güncellenmiştir!</strong>
    <button type=""button"" class=""btn-close"" data-bs-dismiss=""alert"" aria-label=""Close""></button>
</div>
";
                            // await MailHelper.SendMailAsync(contact);
                            return RedirectToAction("Index");
                        }
                    }
                }

                catch (Exception)
                {
                    ModelState.AddModelError("", "Hata Oluştu");
                }
            }
            return View(model);
        }


        [Authorize]
        public async Task<IActionResult> MyOrders()
        {
            AppUser user = await _service.GetAsync(x => x.UserGuid.ToString() == HttpContext.User.FindFirst("UserGuid").Value);
            if (user is null)
            {
                await HttpContext.SignOutAsync();
                return RedirectToAction("SignIn"); ;
            }
            var model = _servicOrder.GetQueryable().Where(s => s.AppUserId == user.Id).Include(o=>o.OrderLines).ThenInclude(P=>P.Product);
            return View(model);
        } 
        
        public IActionResult SignIn()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignInAsync(LoginViewModel loginViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(loginViewModel);
            }

            try
            {
                var account = await _service.GetAsync(x =>
                    x.Email == loginViewModel.Email &&
                    x.Password == loginViewModel.Password &&
                    x.IsActive);

                if (account == null)
                {
                    ModelState.AddModelError("", "Giriş başarısız. Lütfen bilgilerinizi kontrol edin.");
                    return View(loginViewModel);
                }

                // UserGuid null ise yeni bir tane üret
                if (account.UserGuid == null || account.UserGuid == Guid.Empty)
                {
                    account.UserGuid = Guid.NewGuid();
                    _service.Update(account);
                    await _service.SaveChangesAsync();
                }

                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, account.Name),
            new Claim(ClaimTypes.Role, account.IsAdmin ? "Admin" : "Customer"),
            new Claim(ClaimTypes.Email, account.Email),
            new Claim("UserId", account.Id.ToString()),
            new Claim("UserGuid", account.UserGuid.ToString()) // 🔥 kritik claim burada
        };

                var userIdentity = new ClaimsIdentity(claims, "Login");
                var userPrincipal = new ClaimsPrincipal(userIdentity);

                await HttpContext.SignInAsync(userPrincipal);

                return Redirect(string.IsNullOrEmpty(loginViewModel.ReturnUrl) ? "/" : loginViewModel.ReturnUrl);
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Giriş sırasında beklenmeyen bir hata oluştu.");
                return View(loginViewModel);
            }
        }


        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignUpAsync(AppUser appUser)
        {
            appUser.IsAdmin = false;
            appUser.IsActive = true;
            if (ModelState.IsValid)
            {
                await _service.AddAsync(appUser);
                await _service.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(appUser);
        }

        public async Task<IActionResult> SignOutAsync()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("SignIn");
        }

        public IActionResult PasswordRenew()
        {
            return View();
        }
        
      

        [HttpPost]
        public async Task<IActionResult> PasswordRenewAsync(string Email)
        {
            if(string.IsNullOrWhiteSpace(Email))
            {
                ModelState.AddModelError("","Email alanı boş geçilemez!");
                return View();
            }
            AppUser user = await _service.GetAsync(x => x.Email == Email);
            if (user is null)
            {
                ModelState.AddModelError("", "Girdiğiniz Email Bulunamadı!");
                return View();
            }
            string mesaj = $"Sayın {user.Name} {user.Surname} <br> Şifrenizi yenilemek için lütfen  <a href='https://localhost:7048/Account/PasswordChange?user={user.UserGuid.ToString()}'> Buraya tıklayınız</a>";
            var sonuc = await MailHelper.SendMailAsync(Email, "Şifremi Yenile", mesaj);
            if (sonuc)
            {
                TempData["Message"] = @"<div class=""alert alert-success alert-dismissible fade show"" role=""alert"">
    <strong>Şifre sıfırlama bağlantınız mail adresinize gönderilmiştir!</strong>
    <button type=""button"" class=""btn-close"" data-bs-dismiss=""alert"" aria-label=""Close""></button>
</div>";
            }
            else
            {
                TempData["Message"] = @"<div class=""alert alert-danger alert-dismissible fade show"" role=""alert"">
    <strong>Hata oluştu!</strong>
    <button type=""button"" class=""btn-close"" data-bs-dismiss=""alert"" aria-label=""Close""></button>
</div>";
            }
                return View();
        }


        public async Task<IActionResult> PasswordChangeAsync(string user)
        {
            if (user is null)
            {
                return BadRequest("Geçersiz istek!");
            }

            AppUser appUser = await _service.GetAsync(x=>x.UserGuid.ToString()==user);
            if (appUser is null)
            {
                return NotFound("Geçersiz Değer");
            }

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> PasswordChange(string user,string Password)
        {
            if (user is null)
            {
                return BadRequest("Geçersiz istek!");
            }

            AppUser appUser = await _service.GetAsync(x=>x.UserGuid.ToString()==user);
            if (appUser is null)
            {
                ModelState.AddModelError("", "Geçersiz Değer!");
                return View();
            }
            appUser.Password = Password;
            var sonuc=await _service.SaveChangesAsync();
            if(sonuc>0)
            {
                TempData["Message"] = @"<div class=""alert alert-success alert-dismissible fade show"" role=""alert"">
    <strong>Şifreniz Güncellenmiştir!Giriş Ekranından Oturum Açabilirsiniz</strong>
    <button type=""button"" class=""btn-close"" data-bs-dismiss=""alert"" aria-label=""Close""></button>
</div>";
            }
            else
            {
                ModelState.AddModelError("", "Güncelleme Başarısız!");
            }
            return View();
        }
    }
}
