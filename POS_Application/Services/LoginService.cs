using Microsoft.VisualBasic;
using POS_DataAccess.Repositories;
using POS_DataAccess.Tables;
using POS_Domain.Interfaces.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_Application.Services
{
    public class LoginService : ILoginService
    {
        readonly LoginRepository repository;
        public LoginService(LoginRepository loginRepository)
        {
            repository = loginRepository;
        }

        public string CheckValidate(string username, string password)
        {
            var list = repository.GetUsers();
            string msg = "";
            if (string.IsNullOrEmpty(username))
            {
                return msg = "Invalid User Name";
            }
            else if (string.IsNullOrEmpty(password))
            {
                return msg = "Invalid Password";
            }
            else if (list.Select(x => x.UserName).FirstOrDefault() != username)
            {
                return msg = "Invalid User Name";   
            }
            else if(list.Select(x=>x.Password).FirstOrDefault() != password)
            {
                return msg = "Invalid Password";
            }
            return msg;
        }

        //public List<Logintable> GetUsersDats()
        //{
        //    var list = repository.GetUsers();
        //    return list;
        //}
    }
}
