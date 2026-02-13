using AuthDemoMVC.Models;
using AuthDemoMVC.Services;
using AuthDemoMVC.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AuthDemoMVC.Controllers;

public class AuthController : Controller
{
    private readonly IMapper _mapper;

    public AuthController(IMapper mapper)
    {
        _mapper = mapper;
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (IsLoggedIn()) return RedirectToAction(nameof(Welcome));
        return View(new RegisterVm());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(RegisterVm vm)
    {
        if (IsLoggedIn()) return RedirectToAction(nameof(Welcome));

        if (!ModelState.IsValid)
            return View(vm);

        var email = vm.Email.Trim().ToLowerInvariant();
        var exists = AppDatabase.Users.Any(x => x.Email.ToLower() == email);

        if (exists)
        {
            ModelState.AddModelError(nameof(vm.Email), "Bu email artıq qeydiyyatdan keçib");
            return View(vm);
        }

        var user = _mapper.Map<User>(vm);
        user.Id = AppDatabase.NextId();
        user.Email = email;

        AppDatabase.Users.Add(user);

        TempData["Msg"] = "Qeydiyyat uğurlu oldu. İndi login ol.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (IsLoggedIn()) return RedirectToAction(nameof(Welcome));
        return View(new LoginVm());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginVm vm)
    {
        if (IsLoggedIn()) return RedirectToAction(nameof(Welcome));

        if (!ModelState.IsValid)
            return View(vm);

        var email = vm.Email.Trim().ToLowerInvariant();
        var hash = PasswordHasher.Sha256(vm.Password);

        var user = AppDatabase.Users.FirstOrDefault(x => x.Email.ToLower() == email && x.PasswordHash == hash);

        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Email və ya şifrə yanlışdır");
            return View(vm);
        }

        HttpContext.Session.SetString("userEmail", user.Email);
        HttpContext.Session.SetString("userName", user.FullName);

        TempData["Msg"] = "Uğurla daxil oldun ✅";
        return RedirectToAction(nameof(Welcome));
    }

    [HttpGet]
    public IActionResult Welcome()
    {
        if (!IsLoggedIn()) return RedirectToAction(nameof(Login));

        ViewBag.Name = HttpContext.Session.GetString("userName") ?? "User";
        ViewBag.Email = HttpContext.Session.GetString("userEmail") ?? "";
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        TempData["Msg"] = "Çıxış edildi";
        return RedirectToAction(nameof(Login));
    }

    private bool IsLoggedIn()
        => !string.IsNullOrWhiteSpace(HttpContext.Session.GetString("userEmail"));
}
