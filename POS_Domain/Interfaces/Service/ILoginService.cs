using POS_DataAccess.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_Domain.Interfaces.Service
{
    public  interface ILoginService
    {
      //  List<Logintable> GetUsersDats(); 

        string CheckValidate(string username, string password); 
    }
}
