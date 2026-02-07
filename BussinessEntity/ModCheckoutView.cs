using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessEntity
{
    public class ModCheckoutView
    {
        // 🔥 ADD THIS
        public string OrderId { get; set; }
        public int ProductId { get; set; }
        public string productcode { get; set; }
        public string ProductName { get; set; }
        public string Quantity { get; set; }
        public string Item { get; set; }
        public string prise { get; set; }
        public int unit { get; set; }
        public string gst_per { get; set; }
        public string gst_amount { get; set; }
        public string mrp_price { get; set; }
        public string sell_price { get; set; }
        public string discount { get; set; }
        public string txt_type {  get; set; }
        public string image { get; set; }
        public string PaymentOption { get; set; }

        // 🔥 Address
        public int SelectedAddressId { get; set; }
        public List<ModAddress> AddressList { get; set; }

    }
}
