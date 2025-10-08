using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_DataAccess.Tables
{
   public class tblBarcodes
    {
        public int Id { get; set; }
        public int Barcode { get; set; }
        public int Itemid { get; set; }
        public string BarcodeDescription { get; set; }
    }
}
