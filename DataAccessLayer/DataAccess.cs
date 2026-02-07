using BussinessEntity;
using ConnectionManagement;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class DataAccess
    {
        SqlConnection con = new SqlConnection(ClsConnection.str);

        public int Adminlogin(ModAdmin obj)
        {
            int id = 0;
            try
            {
                SqlCommand cmd = new SqlCommand("SP_AdminLogin", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@name", obj.name);
                cmd.Parameters.AddWithValue("@password", obj.password);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt != null && dt.Rows.Count > 0)
                {
                    id = Convert.ToInt32(dt.Rows[0]["id"]);
                    return id;
                }
                else
                {
                    return id;
                }

            }
            catch (Exception ex)
            {
                return id;
            }
        }

        public bool UpdatePassword(ModAdmin obj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_UpdateAdminLogin", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@password", obj.password);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public bool changepassword(ModAdmin obj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_ChangeAdminPassword", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@password", obj.password);
                cmd.Parameters.AddWithValue("@oldpassword", obj.OldPassword);
                cmd.Parameters.AddWithValue("@id", obj.id);

                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }


            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool IsCategoryExists(ModCategory obj)
        {
            con.Open();
            using (SqlCommand cmd = new SqlCommand("SP_IsCatExit", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@name", obj.CategoryName);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                con.Close();
                return count > 0;
            }
        }
        public bool InsertCategory(ModCategory obj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("AddCategory", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@name", obj.CategoryName);
                cmd.Parameters.AddWithValue("@image", obj.CategoryImage);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool UpdateCategory(ModCategory obj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("UpdateCategory", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", obj.Id);
                cmd.Parameters.AddWithValue("@name", obj.CategoryName);
                cmd.Parameters.AddWithValue("@image", obj.CategoryImage);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }


            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool DeleteCategory(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("DeleteCategory", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public DataTable GetCategory()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("GetCategory", con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt;
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool IsSubCategoryExists(int categoryId, string subCategoryName)
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                SqlCommand cmd = new SqlCommand("SP_IfSubCatExit", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@name", subCategoryName);
                cmd.Parameters.AddWithValue("@cat_id", categoryId);

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                con.Close();

                return count > 0;



            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool AddSubCat(ModSubCategory obj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_AddSubCat", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("cat_id", obj.CatId);
                cmd.Parameters.AddWithValue("name", obj.SubCategoryName);
                cmd.Parameters.AddWithValue("image", obj.SubCategoryImage);

                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }


            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public DataTable GetSubCat()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_GetSubCat", con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt;
                }
                else
                {
                    return null;
                }


            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public bool UpdateSubCat(ModSubCategory obj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateSubCat", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", obj.Id);
                cmd.Parameters.AddWithValue("cat_id", obj.CatId);
                cmd.Parameters.AddWithValue("name", obj.SubCategoryName);
                cmd.Parameters.AddWithValue("image", obj.SubCategoryImage);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool DeleteSubCat(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteSubCat", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }


            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool CatStatusupdate(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_UpdateCatStatus", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }


            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool SubCatStatusupdate(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_UpdateSubCatStatus", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }


            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool UnitStatusupdate(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_UpdateUnitStatus", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }


            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool SliderStatusupdate(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_UpdateSliderStatus", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }


            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool DeliveryBoyStatusUpdate(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_UpdateDeliveryBoyStatus", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }


            }
            catch (Exception ex)
            {
                return false;
            }
        }
        
        public bool IsUnitExists(int categoryId, int subcatId, string unitName, string unit)
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                SqlCommand cmd = new SqlCommand("SP_IsUnitExit", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@unit_name", unitName);
                cmd.Parameters.AddWithValue("@unit", unit);
                cmd.Parameters.AddWithValue("@cat_id", categoryId);
                cmd.Parameters.AddWithValue("@subcatid", subcatId);

                // Use ExecuteScalar to get the COUNT(1) value
                int count = Convert.ToInt32(cmd.ExecuteScalar());

                con.Close();

                return count > 0;
            }
            catch (Exception ex)
            {
                // Optionally log the exception
                return false;
            }
        }

        public bool AddUnit(ModUnit obj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_AddUnit", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@unit_name", obj.Unit_Name);
                cmd.Parameters.AddWithValue("@unit", obj.Unit);
                cmd.Parameters.AddWithValue("@catid", obj.catid);
                cmd.Parameters.AddWithValue("@subcatid", obj.subcatid);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public DataTable GetUnit()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetUnit", con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt;
                }
                else
                {
                    return null;
                }


            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public bool UpdateUnit(ModUnit obj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_UpdateUnit", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", obj.Id);
                cmd.Parameters.AddWithValue("@unit_name", obj.Unit_Name);
                cmd.Parameters.AddWithValue("@unit", obj.Unit);
                cmd.Parameters.AddWithValue("@catid", obj.catid);
                cmd.Parameters.AddWithValue("@subcatid", obj.subcatid);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool DeleteUnits(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_DeleteUnit", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool IsProductExists(int categoryId, int subcatId, string productName)
        {
            if (string.IsNullOrWhiteSpace(productName))
                return false;

            using (SqlCommand cmd = new SqlCommand("SP_IsProductExit", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@product_name", productName);
                cmd.Parameters.AddWithValue("@cat_id", categoryId);
                cmd.Parameters.AddWithValue("@subcatid", subcatId);

                if (con.State == ConnectionState.Closed)
                    con.Open();

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                con.Close();

                return count > 0;
            }
        }


        public bool AddProduct(ModProduct obj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_AddProduct", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@cat_id", obj.CatId);
                cmd.Parameters.AddWithValue("@subcat_id", obj.subcatid);
                cmd.Parameters.AddWithValue("@product_name", obj.ProductName);
                cmd.Parameters.AddWithValue("@unit", obj.UnitId);
                cmd.Parameters.AddWithValue("@hsn_code", obj.hsn);
                cmd.Parameters.AddWithValue("@product_code", obj.ProductCode);
                cmd.Parameters.AddWithValue("@quantity", obj.Quantity);
                cmd.Parameters.AddWithValue("@txt_type", obj.txt_type);
                cmd.Parameters.AddWithValue("@no_of_item", obj.Item);
                cmd.Parameters.AddWithValue("@price", obj.prise);
                cmd.Parameters.AddWithValue("@gst_per", obj.gst_per);
                cmd.Parameters.AddWithValue("@gst_amount", obj.gst_amount);
                cmd.Parameters.AddWithValue("@amount_with_gst", obj.amount_with_gst);
                cmd.Parameters.AddWithValue("@sell_price", obj.sell_price);
                cmd.Parameters.AddWithValue("@mrp_price", obj.mrp_price);
                cmd.Parameters.AddWithValue("@discount", obj.discount);
                cmd.Parameters.AddWithValue("@total_amount", obj.total_amount);
                cmd.Parameters.AddWithValue("@image", obj.image);
                cmd.Parameters.AddWithValue("@product_description", obj.ProductDescription);

                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public DataTable GetProduct()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetProduct", con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt;
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public bool UpdateProduct(ModProduct obj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_UpdateProduct", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", obj.Id);
                cmd.Parameters.AddWithValue("@cat_id", obj.CatId);
                cmd.Parameters.AddWithValue("@subcat_id", obj.subcatid);
                cmd.Parameters.AddWithValue("@product_name", obj.ProductName);
                cmd.Parameters.AddWithValue("@unit", obj.UnitId);
                cmd.Parameters.AddWithValue("@hsn_code", obj.hsn);
                cmd.Parameters.AddWithValue("@product_code", obj.ProductCode);
                cmd.Parameters.AddWithValue("@quantity", obj.Quantity);
                cmd.Parameters.AddWithValue("@txt_type", obj.txt_type);
                cmd.Parameters.AddWithValue("@no_of_item", obj.Item);
                cmd.Parameters.AddWithValue("@price", obj.prise);
                cmd.Parameters.AddWithValue("@gst_per", obj.gst_per);
                cmd.Parameters.AddWithValue("@gst_amount", obj.gst_amount);
                cmd.Parameters.AddWithValue("@amount_with_gst", obj.amount_with_gst);
                cmd.Parameters.AddWithValue("@sell_price", obj.sell_price);
                cmd.Parameters.AddWithValue("@mrp_price", obj.mrp_price);
                cmd.Parameters.AddWithValue("@discount", obj.discount);
                cmd.Parameters.AddWithValue("@total_amount", obj.total_amount);
                cmd.Parameters.AddWithValue("@image", obj.image);
                cmd.Parameters.AddWithValue("@product_description", obj.ProductDescription);

                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool DeleteProduct(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_DeleteProduct", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool AddSlider(ModSlider obj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_AddSlider", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@cat_id", obj.cat_id);
                cmd.Parameters.AddWithValue("@slider_name", obj.slider_name);
                cmd.Parameters.AddWithValue("@image", obj.image);

                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }


            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool UpdateSlider(ModSlider obj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_UpdateSlider", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@cat_id", obj.cat_id);
                cmd.Parameters.AddWithValue("@slider_name", obj.slider_name);
                cmd.Parameters.AddWithValue("@image", obj.image);
                cmd.Parameters.AddWithValue("@id", obj.Id);

                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();

                return i > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool DelSlider(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_DeleteSlider", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public DataTable GetSlider()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetSlider", con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt;
                }
                else
                {
                    return null;
                }


            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool AddDeliveryBoy(ModDelieveryBoy obj)
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                SqlCommand cmd = new SqlCommand("SP_AddDeliveryBoy", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@name", obj.Name);
                cmd.Parameters.AddWithValue("@mobile_no", obj.mobile_no);
                cmd.Parameters.AddWithValue("@email", obj.email);
                cmd.Parameters.AddWithValue("@dob", obj.dob);
                cmd.Parameters.AddWithValue("@country", obj.country);
                cmd.Parameters.AddWithValue("@state", obj.state);
                cmd.Parameters.AddWithValue("@city", obj.city);
                cmd.Parameters.AddWithValue("@address", obj.address);
                cmd.Parameters.AddWithValue("@pin", obj.pin);
                cmd.Parameters.AddWithValue("@identity_proof", obj.identity_proof);
                cmd.Parameters.AddWithValue("@image", obj.image);

                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool UpdateDeliveryBoy(ModDelieveryBoy obj)
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                SqlCommand cmd = new SqlCommand("SP_UpdateDeliveryBoy", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@name", obj.Name);
                cmd.Parameters.AddWithValue("@mobile_no", obj.mobile_no);
                cmd.Parameters.AddWithValue("@email", obj.email);
                cmd.Parameters.AddWithValue("@dob", obj.dob);
                cmd.Parameters.AddWithValue("@country", obj.country);
                cmd.Parameters.AddWithValue("@state", obj.state);
                cmd.Parameters.AddWithValue("@city", obj.city);
                cmd.Parameters.AddWithValue("@address", obj.address);
                cmd.Parameters.AddWithValue("@pin", obj.pin);
                cmd.Parameters.AddWithValue("@identity_proof", obj.identity_proof);
                cmd.Parameters.AddWithValue("@image", obj.image);
                cmd.Parameters.AddWithValue("@id", obj.Id);

                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }



            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool DeleteDeliveryBoy(int id)
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                SqlCommand cmd = new SqlCommand("SP_DeleteDeliveryBoy", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public DataTable GetDeliveryBoy()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetDeliveryBoy", con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt;
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public ModAdmin GetProfile(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetAdminProfile", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];

                    return new ModAdmin
                    {
                        id = Convert.ToInt32(dr["id"]),
                        name = dr["name"].ToString(),
                        
                    };
                }
                return null;
            }
            catch
            {
                return null;
            }
        }
        public bool UpdateProfile(ModAdmin obj)
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                SqlCommand cmd = new SqlCommand(@"SP_UpdateAdminProfile", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", obj.id);
                cmd.Parameters.AddWithValue("@name", obj.name);
                int i = cmd.ExecuteNonQuery();
                con.Close();

                return i > 0;
            }
            catch
            {
                return false;
            }
        }

        public DataTable OrderStatus(int status)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_OrderLogStatus", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@status", status);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt;
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public bool changeOrderStatus(int id, int status)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_UpdateOrderLogStatus", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@status", status);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }


            }
            catch (Exception ex)
            {
                return false;
            }
        }

    }

}
