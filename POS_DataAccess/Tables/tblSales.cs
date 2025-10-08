using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_DataAccess.Tables
{
    public class tblSales
    {
        public int Salesid { get; set; }
        public int itemid { get; set; }
        public string Itemname { get; set; }
        public decimal UnitPrice { get; set; }
        public int SalesQty { get; set; }
        public int TotalPrice { get; set; }
    }
}
