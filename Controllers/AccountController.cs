using FrontMVC.Models.DTO;
using FrontMVC.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace FrontMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly IApiClient _apiClient;
        private readonly IConfiguration _configuration;

        public AccountController(IApiClient apiClient, IConfiguration configuration)
        {
            _apiClient = apiClient;
            _configuration = configuration;
        }

        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(UsuarioDTO usuario)
        {
            var uri = _configuration["ApiUris:UsuariosRegistro"];
            if (string.IsNullOrEmpty(uri))
            {
            return Json(new { error = "API URI for user registration is not configured." });
            }

            var usuarioCreado = await _apiClient.PostAsync<UsuarioDTO, UsuarioDTO>(uri, usuario);

            if (usuarioCreado != null)
            {
            return RedirectToAction("Login", "Account");
            }
            else
            {
            return Json(new { error = "No se pudo agregar la información del usuario." });
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginDTO login)
        {
            // Aquí valida el usuario con tu API o base de datos
            var usuarioValido = await _apiClient.PostAsync<LoginDTO, ResponseLoginDTO>(
                _configuration["ApiUris:UsuariosLogin"]!, login);

            if (usuarioValido != null && usuarioValido.IsSuccess)
            {
                // Crear claims
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, usuarioValido.User!.Nombre!.ToString()),
                    new Claim(ClaimTypes.Email, usuarioValido.User!.Correo!.ToString()),
                    new Claim(ClaimTypes.Role, usuarioValido.User!.RolId.ToString()),
                    // Puedes agregar más claims aquí
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true // Mantener la sesión aunque cierre el navegador
                };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("", "Usuario o contraseña incorrectos");
                return View();
            }
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            foreach (var cookie in Request.Cookies.Keys)
            {
            Response.Cookies.Delete(cookie);
            }
             HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity());

            return RedirectToAction("Login", "Account");
        }
    }
}