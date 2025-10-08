using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_DataAccess.Tables
{
  public class tblSupDepartment
    {
        public int SubDepId { get; set; }
        public string SupDepartment { get; set; }
        public int MainDepId { get; set; }
        public bool Status { get; set; }
        public decimal VatPercentage { get; set; }
        public string SubStatus { get; set; }

    }
}
