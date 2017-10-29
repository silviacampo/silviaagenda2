using CoreMVCAgenda.Domain.Entities;
using CoreMVCAgenda.Models;
using Microsoft.AspNetCore.Http;

namespace CoreMVCAgenda.Infrastructure.Abstract
{
    public interface ITokenProvider
    {
        void Register(RegisterModel model);

        void ChangePassword(string oldpassword, user model);
    }
}
