using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_DataAccess.Tables
{
    public class tblMainDepartment
    {
        public int MainDepId { get; set; }
        public string MainDepartment { get; set; }
        public decimal RequiredMargin { get; set; }
        public bool Status { get; set; }



    }
}
