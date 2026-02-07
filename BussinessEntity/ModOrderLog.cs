using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessEntity
{
    public class ModOrderLog
    {
        public int id {  get; set; }
        public string OrderId {  get; set; }
        public int ProductId {  get; set; }
        public string Quantity { get; set; }
        public string ProductName { get; set; }
        public string unit { get; set; }
        public string product_code { get; set; }
        public string txt_type { get; set; }
        public string Item { get; set; }
        public decimal prise { get; set; }
        public decimal gst_per { get; set; }
        public decimal gst_amount { get; set; }
        public decimal sell_price { get; set; }
        public decimal mrp_price { get; set; }
        public decimal discount { get; set; }
        public decimal total_amount { get; set; }
        public int status { get; set; }
        public DateTime createDate { get; set; }
        public DateTime updateDate { get; set; }

        public string userid {  get; set; }

    }
}
