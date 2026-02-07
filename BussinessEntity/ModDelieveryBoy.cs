using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace BussinessEntity
{
    public  class ModDelieveryBoy
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string mobile_no {  get; set; }
        public string email {  get; set; }
        public DateTime? dob {  get; set; }
        public string country {  get; set; }
        public string state {  get; set; }
        public string city { get; set; }
        public string address {  get; set; }
        public string pin {  get; set; }
        public string identity_proof {  get; set; }
        public int status { get; set; }
        public HttpPostedFileBase IdentityFile { get; set; }
        public string image {  get; set; }
        public HttpPostedFileBase ImageFile { get; set; }
        public DateTime? createdDate {  get; set; }
        public DateTime updatedDate { get; set; }

    }
}
