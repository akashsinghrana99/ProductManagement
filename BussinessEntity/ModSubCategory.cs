using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace BussinessEntity
{
    public class ModSubCategory
    {
        public int Id { get; set; }
        public int CatId { get; set; }
        public string SubCategoryName { get; set; }
        public string CategoryName { get; set; }
        public string SubCategoryImage { get; set; }
        public HttpPostedFileBase ImageFile { get; set; }
        public int Status { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime UpdateDate { get; set; }
    }
}
