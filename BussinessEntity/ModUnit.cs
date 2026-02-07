using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessEntity
{
    public class ModUnit
    {
        public int Id { get; set; }
        public string Unit_Name { get; set; }
        public string Unit { get; set; }
        public string categoryname { get; set; }
        public string subcategoryname { get; set; }
        public int Status {  get; set; }
        public int catid {  get; set; }
        public int subcatid {  get; set; }
        public DateTime CreateDate {  get; set; }
        public DateTime UpdateDate { get; set; }
    }
}
