using CoreMVCAgenda.Infrastructure;
using CoreMVCAgenda.Infrastructure.Abstract;
using CoreMVCAgenda.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.ProjectModel;
using System;
using System.Net.Http;
using System.Net.Http.Headers;

namespace CoreMVCAgenda.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private AgendaContext context;
        private IAuthProvider authProvider;
        private ITokenProvider tokenProvider;

        public AccountController(AgendaContext cont, IAuthProvider auth, ITokenProvider token)
        {
            context = cont;
            authProvider = auth;
            tokenProvider = token;
        }

        //
        // GET: /Account/Login

        [AllowAnonymous]
        public ActionResult Login(string returnUrl = "")
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        //
        // POST: /Account/Login

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginModel model, string returnUrl)
        {
            if (ModelState.IsValid)
            {
                if (authProvider.Authenticate(model.UserName, model.Password, model.RememberMe, HttpContext))
                {                    
                    if (!String.IsNullOrEmpty(returnUrl))
                    return Redirect(returnUrl);
                    else
                        return RedirectToAction("Index", "Home");
                }
                else
                {
                    // If we got this far, something failed, redisplay form
                    ModelState.AddModelError("", "The user name or password provided is incorrect.");
                    return View(model);
                }
            }
            else
            {
                return View(model);
            }
        }

        //
        // POST: /Account/LogOff

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            //WebSecurity.Logout();
            authProvider.Logout(HttpContext);
            return RedirectToAction("Index", "Home");
        }

        //
        // GET: /Account/Register

        [AllowAnonymous]
        public ActionResult Register()
        {
            return View();
        }

        //
        // POST: /Account/Register

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterModel model)
        {
            if (ModelState.IsValid)
            {
                // Attempt to register the user
                try
                {

                    Domain.Entities.user user = new Domain.Entities.user();
                    user.username = model.username;
                    user.password = model.password;
                    user.email = model.email;
                    authProvider.CreateUserAndAccount(user, HttpContext);
                    authProvider.Authenticate(model.username, model.password, false, HttpContext);

                    tokenProvider.Register(model);

                    return RedirectToAction("Index", "Home");
                }
                catch (Exception e)
                {
                    ModelState.AddModelError("", e.Message);
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

    }
}
