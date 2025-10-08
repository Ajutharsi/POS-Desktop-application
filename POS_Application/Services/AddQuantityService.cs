using POS_DataAccess.Repositories;
using POS_Domain.Interfaces.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_Application.Services
{
    public class AddQuantityService : IAddQuantityService
    {
        readonly AddQuantityRepository Repository;
        public AddQuantityService(AddQuantityRepository addQuantityRepository)
        {
                Repository = addQuantityRepository;
        }


        public void UpdateQuantity(int qty, int itemid)
        {
           Repository.UpdateQuantity(qty, itemid);
        }
    }
}
