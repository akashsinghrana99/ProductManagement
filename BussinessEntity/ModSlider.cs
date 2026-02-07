using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace BussinessEntity
{
    public class ModSlider
    {
        public int Id {  get; set; }
        public int cat_id {  get; set; }
        public string category {  get; set; }
        public string slider_name { get; set; }
        public string image {  get; set; }
        public HttpPostedFileBase ImageFile { get; set; }
        public int status {  get; set; }
        public DateTime createDate {  get; set; }
        public DateTime updateDate { get; set; }
    }
}
