using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessEntity
{
    public class ModUser
    {
        public int Id { get; set; }
        public string UserName {  get; set; }
        public string Email {  get; set; }
        public string Password { get; set; }
        public string OldPassword { get; set; }
        public string ConFirm_password { get; set; }

        public string Phone {  get; set; }
        public string UserId {  get; set; }
        public DateTime create_date { get; set; }
        public DateTime update_date { get; set; }

    }
}
