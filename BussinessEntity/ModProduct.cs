using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace BussinessEntity
{
    public class ModProduct
    {
        public int Id { get; set; }
        public int CatId { get; set; }
        public string category { get; set; }
        public int subcatid { get; set; }
        public string subcat_name { get; set; }
        public string ProductName {  get; set; }
        public int UnitId {  get; set; }
        public string hsn { get; set; }
        public string ProductCode { get; set; }
        public string Quantity { get; set; }
        public string txt_type { get; set; }
        public string Item { get; set; }
        public string prise { get; set; }
        public string gst_per {  get; set; }
        public string gst_amount { get; set; }
        public string amount_with_gst { get; set; }
        public string sell_price { get; set; }
        public string mrp_price { get;set; }
        public string discount { get; set; }
        public string image { get; set; }
        public string OrderId { get; set; }
        public string unitname { get; set; }
        public List<ModAddress> AddressList { get; set; }
        public HttpPostedFileBase ImageFile { get; set; }
        public int status { get; set; }
          // ✅ IMPORTANT
        public string ProductDescription { get; set; }
        public DateTime createdDate {  get; set; }
        public DateTime updateDate { get; set; }

        public string total_amount { get; set; }

    }
}
