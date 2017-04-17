using CoreMVCAgenda.Domain.Entities;
using CoreMVCAgenda.Infrastructure.Abstract;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using static Microsoft.AspNetCore.Hosting.Internal.HostingApplication;

namespace CoreMVCAgenda.Infrastructure.Concrete
{
    public class CustomAuthProvider : IAuthProvider
    {
        private IUserRepository repository;
        public CustomAuthProvider(IUserRepository repository)
        {
            this.repository = repository;

        }

        public bool Authenticate(string username, string password, bool rememberme, HttpContext context)
        {
            bool result = ValidateUser(username, password, context); 
            if (result)
            {
                Claim[] claims = new[]
        {
            new Claim("Name", username)
        };
                var identity = new ClaimsIdentity(claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);
                context.Authentication.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity)).Wait();

            }
            return result;
        }

        private bool ValidateUser(string username, string password, HttpContext context)
        {
            if (this.repository.Users.ToList().Exists(m => m.username == username && m.password == password)) {
                context.Session.SetString("userId", this.repository.Users.FirstOrDefault(m => m.username == username && m.password == password).ID.ToString());
                return true;
            }
            else
            { return false;
            }
        }

        public void Logout(HttpContext context)
        {
            context.Authentication.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme).Wait();
        }

        public void CreateUserAndAccount(Domain.Entities.user user, HttpContext context)
        {
                this.repository.SaveUser(user);            
        }

        public int GetSessionUserid(string username, HttpContext context)
        {
            int userid = 0;
            if (!Int32.TryParse(context.Session.GetString("userId"), out userid)) {
                if (this.repository.Users.ToList().Exists(m => m.username == username))
                {
                    context.Session.SetString("userId", this.repository.Users.FirstOrDefault(m => m.username == username).ID.ToString());
                    Int32.TryParse(context.Session.GetString("userId"), out userid);
                }
                else
                {
                    context.Authentication.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme).Wait();
                }
            }
            return userid;
        }
    }
}
