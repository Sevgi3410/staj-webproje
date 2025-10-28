using Eticaret.Core.Entities;
using Eticaret.Servis.Abstract;
using Eticaret.Servis.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Runtime.Loader;

namespace Eticaret.WebUI.Controllers
{
    [Authorize]
    public class MyAddressesController : Controller
    {

        private readonly IService<AppUser> _serviceAppUser;
        private readonly IService<Address> _serviceAddress;

        public MyAddressesController(IService<Address> serviceAddress, IService<AppUser> service)
        {
            _serviceAddress = serviceAddress;
            _serviceAppUser = service;
        }

        public async Task<IActionResult> Index()
        {
            var appUser = await _serviceAppUser.GetAsync(x => x.UserGuid.ToString() == HttpContext.User.FindFirst("UserGuid").Value);
            if (appUser == null)
            {
                return NotFound("Kullanıcı Datası Bulunamadı.Lütfen Oturumunuzu Kapatıp Tekrar Giriş Yapın");
            }
            var model = await _serviceAddress.GetAllAsync(a => a.AppUserId == appUser.Id);
            return View(model);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Address address)
        {
            if (ModelState.IsValid)
            {
                try
                {

                    var appUser = await _serviceAppUser.GetAsync(x => x.UserGuid.ToString() == HttpContext.User.FindFirst("UserGuid").Value);
                    if(appUser != null)
                    {
                        address.AppUserId = appUser.Id;
                        _serviceAddress.Add(address);
                        await _serviceAddress.SaveChangesAsync();
                        return RedirectToAction(nameof(Index));

                    }
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Hata Oluştu!");
                }
                
            }
            ModelState.AddModelError("", "Kayıt Başarısız!");
            return View(address);
        }


        public async Task<IActionResult> Edit(string id)
        {
            var appUser = await _serviceAppUser.GetAsync(x => x.UserGuid.ToString() == HttpContext.User.FindFirst("UserGuid").Value);
            if (appUser == null)
            {
                return NotFound("Kullanıcı Datası Bulunamadı.Lütfen Oturumunuzu Kapatıp Tekrar Giriş Yapın");
            }
            var model = await _serviceAddress.GetAsync(a => a.AddressGuid.ToString() == id && a.AppUserId== appUser.Id);
            if (model == null)
            {
                return NotFound("Adres Bilgisi Bulunamadı!");
            }
            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id,Address address)
        {
            var appUser = await _serviceAppUser.GetAsync(x => x.UserGuid.ToString() == HttpContext.User.FindFirst("UserGuid").Value);
            if (appUser == null)
            {
                return NotFound("Kullanıcı Datası Bulunamadı.Lütfen Oturumunuzu Kapatıp Tekrar Giriş Yapın");
            }
            var model = await _serviceAddress.GetAsync(a => a.AddressGuid.ToString() == id && a.AppUserId == appUser.Id);
            if (model == null)
            {
                return NotFound("Adres Bilgisi Bulunamadı!");
            }
            model.Title=address.Title;
            model.District = address.District;
            model.City = address.City;
            model.OpenAddress = address.OpenAddress;
            model.IsDeliveryAddress = address.IsDeliveryAddress;
            model.IsBilingAddress = address.IsBilingAddress;
            model.IsActive = address.IsActive;
            var orderAddresses=await _serviceAddress.GetAllAsync(x=>x.AppUserId==appUser.Id && x.Id!=model.Id);
            foreach (var orderAddress in orderAddresses)
            {
                orderAddress.IsDeliveryAddress = false;
                orderAddress.IsBilingAddress = false;
                _serviceAddress.Update(orderAddress);
            }

            try
            {
                _serviceAddress.Update(model);
                await _serviceAddress.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            catch(Exception ) 
            {
                ModelState.AddModelError("", "Hata Oluştu!");
            }
            return View(model);
        }



        public async Task<IActionResult> Delete(string id)
        {
            var appUser = await _serviceAppUser.GetAsync(x => x.UserGuid.ToString() == HttpContext.User.FindFirst("UserGuid").Value);
            if (appUser == null)
            {
                return NotFound("Kullanıcı Datası Bulunamadı.Lütfen Oturumunuzu Kapatıp Tekrar Giriş Yapın");
            }
            var model = await _serviceAddress.GetAsync(a => a.AddressGuid.ToString() == id && a.AppUserId == appUser.Id);
            if (model == null)
            {
                return NotFound("Adres Bilgisi Bulunamadı!");
            }
            return View(model);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id, Address address)
        {
            var appUser = await _serviceAppUser.GetAsync(x => x.UserGuid.ToString() == HttpContext.User.FindFirst("UserGuid").Value);
            if (appUser == null)
            {
                return NotFound("Kullanıcı Datası Bulunamadı.Lütfen Oturumunuzu Kapatıp Tekrar Giriş Yapın");
            }
            var model = await _serviceAddress.GetAsync(a => a.AddressGuid.ToString() == id && a.AppUserId == appUser.Id);
            if (model == null)
            {
                return NotFound("Adres Bilgisi Bulunamadı!");
            }
            try
            {
                _serviceAddress.Delete(model);
                await _serviceAddress.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            catch (Exception )
            {
                ModelState.AddModelError("", "Hata Oluştu");
                    
            }
            return View(model);
        }
    }
}
