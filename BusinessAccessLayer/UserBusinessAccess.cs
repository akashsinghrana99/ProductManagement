using BussinessEntity;
using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessAccessLayer
{
    public class UserBusinessAccess
    {
        UserDataAccess uda = new UserDataAccess();

        public ModProduct GetProductById(int id)
        {
            DataTable dt = uda.GetProductById(id);

            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];

                return new ModProduct
                {
                    Id = Convert.ToInt32(dr["id"]),
                    category = dr["cat_id"].ToString(),
                    subcat_name = dr["subcat_id"].ToString(),
                    ProductName = dr["product_name"].ToString(),
                    hsn = dr["hsn_code"].ToString(),
                    ProductCode = dr["product_code"].ToString(),
                    Quantity = dr["quantity"].ToString(),
                    Item = dr["no_of_item"].ToString(),
                    mrp_price = dr["mrp_price"].ToString(),
                    prise = dr["price"].ToString(),
                    image = dr["image"].ToString(),
                    status = Convert.ToInt32(dr["status"]),
                    createdDate = Convert.ToDateTime(dr["createdDate"]),
                    gst_per = Convert.ToString(dr["gst_per"]),
                    gst_amount = Convert.ToString(dr["gst_amount"]),
                    sell_price = Convert.ToString(dr["sell_price"]),
                    discount = Convert.ToString(dr["discount"]),
                    UnitId = Convert.ToInt32(dr["unit"]),
                    txt_type = Convert.ToString(dr["txt_type"]),
                    total_amount = Convert.ToString(dr["total_amount"])
                    //productcode = Convert.ToString(dr["product_code"])
                };
            }
            return null;
        }

        public List<CartVM> ListCart(string userid)
        {
            List<CartVM> list = new List<CartVM>();
            DataTable dt = uda.GetCart(userid);

            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(new CartVM
                    {
                        id = Convert.ToInt32(dr["Id"]),
                        userId = Convert.ToString(dr["UserId"]),
                        image = Convert.ToString(dr["image"]),
                        ProductId = Convert.ToInt32(dr["ProductId"]),
                        Quantity = Convert.ToInt32(dr["Quantity"]),
                        ProductName = Convert.ToString(dr["product_name"]),
                        prise = Convert.ToDecimal(dr["price"]),
                        sellprise = Convert.ToString(dr["sell_price"]),
                        mrp_price = Convert.ToString(dr["mrp_price"]),
                        discount = Convert.ToString(dr["discount"]),
                        gst_amount = Convert.ToString(dr["gst_amount"]),
                        product_description = Convert.ToString(dr["product_description"]),

                        CreatedDate = Convert.ToDateTime(dr["CreatedDate"])

                    });
                }
            }
            return list;

        }
        //public ModAddress GetAddress()
        //{
        //    DataTable dt = uda.GetAddress();

        //    if (dt != null && dt.Rows.Count > 0)
        //    {
        //        DataRow dr = dt.Rows[0];
        //        return new ModAddress
        //        {
        //            Id = Convert.ToInt32(dr["Id"]),
        //            //userid = Convert.ToInt32(dr["UserId"]),
        //            address = dr["Address"].ToString()
        //        };
        //    }
        //    return null;
        //}

        public List<ModAddress> GetAddresses()
        {
            DataTable dt = uda.GetAddressTable();
            List<ModAddress> list = new List<ModAddress>();

            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(new ModAddress
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        address = dr["Address"].ToString(),
                        city = dr["City"].ToString(),
                        state = dr["State"].ToString(),
                        pincode = dr["Pincode"].ToString(),
                        country = dr["country"].ToString()
                    });
                }
            }
            return list;
        }

        public List<ModOrderLog> GetUserOrderStatus(string userid)
        {
            List<ModOrderLog> list = new List<ModOrderLog>();
            DataTable dt = uda.UserOrderStatus(userid);
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(new ModOrderLog
                    {
                        id = Convert.ToInt32(dr["id"]),
                        OrderId = Convert.ToString(dr["order_id"]),
                        ProductId = Convert.ToInt32(dr["product_id"]),
                        Quantity = Convert.ToString(dr["quantity"]),
                        ProductName = Convert.ToString(dr["product_name"]),
                        unit = Convert.ToString(dr["unit"]),
                        product_code = Convert.ToString(dr["product_code"]),
                        txt_type = Convert.ToString(dr["txt_type"]),
                        Item = Convert.ToString(dr["no_of_item"]),
                        prise = Convert.ToDecimal(dr["price"]),
                        gst_per = Convert.ToDecimal(dr["gst_per"]),
                        gst_amount = Convert.ToDecimal(dr["gst_amount"]),
                        sell_price = Convert.ToDecimal(dr["sell_price"]),
                        mrp_price = Convert.ToDecimal(dr["mrp_prise"]),
                        discount = Convert.ToDecimal(dr["discount"]),
                        total_amount = Convert.ToDecimal(dr["total_amount"]),
                        status = Convert.ToInt32(dr["status"]),
                        createDate = Convert.ToDateTime(dr["createDate"]),
                        userid=Convert.ToString(dr["userid"]),
                    });
                }
               
            }
            return list;
        }

        public ModUser GetUserData(string userid)
        {
            DataRow dr = uda.UserProfile(userid);

            if (dr == null)
                return null;

            return new ModUser
            {
                Id = Convert.ToInt32(dr["id"]),
                UserName = Convert.ToString(dr["username"]),
                Email = Convert.ToString(dr["email"]),
                Phone = Convert.ToString(dr["phone"]),
                UserId = Convert.ToString(dr["userid"]),
                create_date = Convert.ToDateTime(dr["create_date"]),
                update_date = Convert.ToDateTime(dr["update_date"])
            };
        }


    }
}
