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

    public class BusinessAccess
    {
        DataAccess daccess = new DataAccess();

       

        public List<ModCategory> ListCategory()
        {
            List<ModCategory> lst= new List<ModCategory>();
            DataTable dt = new DataTable();
            dt = daccess.GetCategory();

            if (dt != null && dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    lst.Add(new ModCategory
                    {
                        Id = Convert.ToInt32(dt.Rows[i]["Id"]),
                        CategoryName = Convert.ToString(dt.Rows[i]["name"]),
                        CategoryImage = Convert.ToString(dt.Rows[i]["image"]),
                        Status = Convert.ToInt32(dt.Rows[i]["status"]),
                        CreateDate = Convert.ToDateTime(dt.Rows[i]["createdDate"]),

                    });
                }
            }
            return lst;

        }

        public List<ModSubCategory> ListSubCategory()
        {
            List<ModSubCategory> list = new List<ModSubCategory>();
            DataTable dt = daccess.GetSubCat();

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ModSubCategory
                    {
                        Id = Convert.ToInt32(row["id"]),
                        CatId = Convert.ToInt32(row["cat_id"]),
                        CategoryName = Convert.ToString(row["categoryname"]),
                        SubCategoryName = Convert.ToString(row["name"]),
                        SubCategoryImage = Convert.ToString(row["image"]),
                        Status = Convert.ToInt32(row["status"]),
                        CreateDate = Convert.ToDateTime(row["createdDate"]),
                        UpdateDate=Convert.ToDateTime(row["updatedate"]),
                    });
                }
            }

            return list;
        }

        public List<ModUnit>ListUnit()
        {
            List<ModUnit> list = new List<ModUnit>();
            DataTable dt = daccess.GetUnit();

            if(dt!= null && dt.Rows.Count>0)
            {
                foreach(DataRow row in dt.Rows)
                {
                    list.Add(new ModUnit
                    {
                        Id = Convert.ToInt32(row["id"]),
                        catid = Convert.ToInt32(row["catid"]),
                        subcatid = Convert.ToInt32(row["subcatid"]),
                        Unit_Name = Convert.ToString(row["unit_name"]),
                        Unit = Convert.ToString(row["unit"]),
                        categoryname = Convert.ToString(row["categoryname"]),
                        subcategoryname = Convert.ToString(row["subcategoryname"]),
                        Status = Convert.ToInt32(row["status"]),
                        CreateDate = Convert.ToDateTime(row["createdDate"]),
                        UpdateDate = Convert.ToDateTime(row["updateDate"]),
                    });

                }
            }
            return list;
        }

        public List<ModProduct> ListProduct()
        {
            List<ModProduct> list = new List<ModProduct>();
            DataTable dt = daccess.GetProduct(); // ✅ CALL DB METHOD

            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(new ModProduct
                    {
                        Id = Convert.ToInt32(dr["id"]),
                        CatId = Convert.ToInt32(dr["cat_id"]),
                        UnitId = Convert.ToInt32(dr["unitid"]),
                        unitname = Convert.ToString(dr["unit_name"]),
                        subcatid = Convert.ToInt32(dr["subcat_id"]),
                        category = dr["category"].ToString(),
                        subcat_name = dr["subcategory"].ToString(),
                        ProductName = dr["product_name"].ToString(),
                        hsn = dr["hsn_code"].ToString(),
                        ProductCode = dr["product_code"].ToString(),
                        Quantity = dr["quantity"].ToString(),
                        Item = dr["no_of_item"].ToString(),
                        mrp_price = dr["mrp_price"].ToString(),
                        txt_type = dr["txt_type"].ToString(),
                        prise = dr["price"].ToString(),
                        gst_per = dr["gst_per"].ToString(),
                        gst_amount = dr["gst_amount"].ToString(),
                        amount_with_gst = dr["amount_with_gst"].ToString(),
                        sell_price = dr["sell_price"].ToString(),
                        total_amount = dr["total_amount"].ToString(),
                        discount = dr["discount"].ToString(),
                        image = dr["image"].ToString(),
                        status = Convert.ToInt32(dr["status"]),
                        createdDate = Convert.ToDateTime(dr["createdDate"])
                    });
                }
            }
            return list;
        }

        public List<ModSlider> ListSlider()
        {
            List<ModSlider> list = new List<ModSlider>();
            DataTable dt = daccess.GetSlider();

            if(dt!= null)
            {
                foreach(DataRow dr in dt.Rows)
                {
                    list.Add(new ModSlider
                    {
                        Id = Convert.ToInt32(dr["id"]),
                        category = Convert.ToString(dr["category"]),
                        cat_id = Convert.ToInt32(dr["cat_id"]),
                        slider_name = Convert.ToString(dr["slider_name"]),
                        image = dr["image"].ToString(),
                        status = Convert.ToInt32(dr["status"])
                        
                    });
                }
            }
            return list;

        }

        public List<ModDelieveryBoy> ListDeliveryBoy()
        {
            List<ModDelieveryBoy> list = new List<ModDelieveryBoy>();
            DataTable dt = daccess.GetDeliveryBoy();
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach(DataRow dr in dt.Rows)
                {
                    list.Add(new ModDelieveryBoy
                    {

                        Id = Convert.ToInt32(dr["id"]),
                        Name = Convert.ToString(dr["name"]),
                        email = Convert.ToString(dr["email"]),
                        mobile_no = Convert.ToString(dr["mobile_no"]),
                        dob = Convert.ToDateTime(dr["dob"]),
                        country = Convert.ToString(dr["country"]),
                        state = Convert.ToString(dr["state"]),
                        city = Convert.ToString(dr["city"]),
                        status = Convert.ToInt32(dr["status"]),
                        address = Convert.ToString(dr["address"]),
                        pin = Convert.ToString(dr["pin"]),
                        identity_proof = Convert.ToString(dr["identity_proof"]),
                        image = Convert.ToString(dr["image"]),
                        createdDate = Convert.ToDateTime(dr["createdDate"])
                       

                    });
                }

            }
            return list;
        }

       
        public List<ModOrderLog> ListOrderStatus(int status)
        {
            List<ModOrderLog> list = new List<ModOrderLog>();
            DataTable dt = daccess.OrderStatus(status);
            if(dt!=null && dt.Rows.Count>0)
            {
                foreach(DataRow dr in dt.Rows)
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
                        createDate = Convert.ToDateTime(dr["createDate"])
                        

                    });
                }
            }
            return list;
        }
        public ModAdmin GetProfile(int id)
        {
            return daccess.GetProfile(id);
        }

        public bool UpdateProfile(ModAdmin obj)
        {
            return daccess.UpdateProfile(obj);
        }
        
    }
}
