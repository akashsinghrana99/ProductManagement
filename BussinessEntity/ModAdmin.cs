using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessEntity
{
    public class ModAdmin
    {
        public int id {  get; set; }
        public string name { get; set; }
        public string OldPassword { get; set; }
        public string password { get; set; }
        public string ConFirm_password { get; set; }

        public string User_Id { get; set; }
        public string mobile { get; set; }

        public string phone { get; set; }
        public string email { get; set; }
        public DateTime? dob { get; set; }
        public string country { get; set; }
        public string state { get; set; }
        public string city { get; set; }
        public string address { get; set; }
        public string pincode { get; set; }
    }
}
