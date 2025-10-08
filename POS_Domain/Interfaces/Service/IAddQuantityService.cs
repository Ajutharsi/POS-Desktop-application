using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_Domain.Interfaces.Service
{
    public interface IAddQuantityService
    {
        void UpdateQuantity(int qty, int itemid);
    }
}
