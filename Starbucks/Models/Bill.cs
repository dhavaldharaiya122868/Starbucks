using System;

namespace Starbucks.Models
{
    public class Bill
    {
        public int BillID { get; set; }
        public DateTime BillDate { get; set; }
        public decimal BillTotal { get; set; }
        public string BillStatus { get; set; }
    }
}
