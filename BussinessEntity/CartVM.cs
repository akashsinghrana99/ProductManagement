using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessEntity
{
    public class CartVM
    {
        public int? id { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal prise { get; set; }
        public string mrp_price { get; set; }
        public string discount { get; set; }
        public string gst_amount { get; set; }
        public string product_description { get; set; }
        public string userId { get; set; }
        public string image { get; set; }
        public DateTime CreatedDate { get; set; }
        public string sellprise { get; set; }
    }
}
