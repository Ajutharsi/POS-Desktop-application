using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_DataAccess.Tables
{
    public class tblItems
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int SubDepartmentId { get; set; }
        public decimal Unitprice { get; set; }
        public DateTime CreateDate { get; set; }

    }
}
