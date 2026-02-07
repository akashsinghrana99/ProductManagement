using BussinessEntity;
using ConnectionManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DataAccessLayer
{
    public class UserDataAccess
    {
        SqlConnection con = new SqlConnection(ClsConnection.str);

        public bool UserRegister(ModUser obj)
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                SqlCommand cmd = new SqlCommand("Sp_UserRegister", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@username", obj.UserName);
                cmd.Parameters.AddWithValue("@email", obj.Email);
                cmd.Parameters.AddWithValue("@phone", obj.Phone);
                cmd.Parameters.AddWithValue("@userid", obj.UserId);
                cmd.Parameters.AddWithValue("@password", obj.Password);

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

        public DataTable UserLogin(ModUser obj)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlCommand cmd = new SqlCommand("SP_UserLogin", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@user", obj.UserName);
                cmd.Parameters.AddWithValue("@password", obj.Password);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                
                sda.Fill(dt);
                if (dt!=null && dt.Rows.Count>0)
                {
                    return dt;
                }
            }

            catch
            {
                
            }

            return dt;

        }

        public bool ChangePassword(ModUser obj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_UserchangePassword", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@password", obj.Password);
                cmd.Parameters.AddWithValue("@oldpassword", obj.OldPassword);
                cmd.Parameters.AddWithValue("@id", obj.Id);

                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if(i>0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch(Exception ex)
            {
                return false;
            }
        }
        public DataTable GetProductById(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetProductById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                if (dt.Rows.Count > 0)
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

        //public bool AddToCart(string userId, int productId, int quantity,  string image)
        //{
        //    try
        //    {
        //        using (SqlCommand cmd = new SqlCommand(@"IF EXISTS (SELECT 1 FROM Cart WHERE UserId = @UserId AND ProductId = @ProductId) BEGIN UPDATE Cart SET Quantity = Quantity + @Quantity WHERE UserId = @UserId AND ProductId = @ProductId END
        //                                                ELSE
        //                                                   BEGIN
        //                                                        INSERT INTO Cart (UserId, ProductId, Quantity,  Image, CreatedDate)
        //                                                      VALUES (@UserId, @ProductId, @Quantity,  @Image, GETDATE())
        //                                            END", con))
        //        {
        //            cmd.Parameters.Add("@UserId", SqlDbType.NVarChar).Value = userId;
        //            cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
        //            cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
        //           // cmd.Parameters.Add("@prise", SqlDbType.Decimal).Value = prise;
        //            cmd.Parameters.Add("@Image", SqlDbType.NVarChar).Value = image;

        //            con.Open();
        //            cmd.ExecuteNonQuery();
        //            return true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // LOG ex.Message
        //        return false;
        //    }
        //    finally
        //    {
        //        con.Close();
        //    }
        //}
        public bool AddToCart(string userId, int productId, int quantity, string image)
        {
            using (SqlConnection con = new SqlConnection(ClsConnection.str))
            {
                using (SqlCommand cmd = new SqlCommand(@"SP_AddToCart", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@ProductId", productId);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@Image", image);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
        }



        public List<ModCart> GetCartItems(int userId)
        {
            List<ModCart> cartItems = new List<ModCart>();
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SP_GetCartItem", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cartItems.Add(new ModCart
                    {
                        ProductId = Convert.ToInt32(dr["ProductId"]),
                        Quantity = Convert.ToInt32(dr["Quantity"]),
                        //Price = Convert.string(dr["Price"]),
                        Image = Convert.ToString(dr["Image"]),
                        CreatedDate = Convert.ToDateTime(dr["CreatedDate"])
                    });
                }
            }
            finally
            {
                con.Close();
            }
            return cartItems;
        }

        public DataTable GetCart(string userid)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetCartByUserid", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@userid", userid);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if(dt!= null && dt.Rows.Count>0)
                {
                    return dt;
                }
                else
                {
                    return null;
                }

            }
            catch(Exception ex)
            {
                return null;

            }
        }
        //public DataTable CartRemove(string userId)
        //{
        //    DataTable dt = new DataTable();

        //    using (SqlConnection con = new SqlConnection(ClsConnection.str))
        //    {
        //        con.Open();

        //        // Delete items with quantity = 0
        //        SqlCommand deleteCmd = new SqlCommand(
        //            "DELETE FROM cart WHERE UserId = @userid AND Quantity = 0", con);
        //        deleteCmd.Parameters.AddWithValue("@userid", userId);
        //        deleteCmd.ExecuteNonQuery();

        //        // Fetch updated cart
        //        SqlCommand selectCmd = new SqlCommand(@"
        //    SELECT crt.*,
        //           prod.product_name,
        //           ISNULL(prod.price,0) AS price,
        //           prod.mrp_price,
        //           prod.discount,
        //           prod.gst_amount,
        //           prod.product_description
        //    FROM cart crt
        //    LEFT JOIN tbl_product prod ON crt.ProductId = prod.id
        //    WHERE crt.UserId = @userid", con);

        //        selectCmd.Parameters.AddWithValue("@userid", userId);

        //        SqlDataAdapter da = new SqlDataAdapter(selectCmd);
        //        da.Fill(dt);
        //    }

        //    return dt;
        //}
        public DataTable CartRemove(string userId)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(ClsConnection.str))
            {
                con.Open();

                // Delete all cart items for this user
                SqlCommand deleteCmd = new SqlCommand("SP_RemoveCart", con);
                deleteCmd.CommandType = CommandType.StoredProcedure;
                deleteCmd.Parameters.AddWithValue("@userid", userId);
                deleteCmd.ExecuteNonQuery();

                // Return empty cart structure (optional)
                SqlCommand selectCmd = new SqlCommand(@"SP_CartRemove", con); // returns empty rows
                selectCmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(selectCmd);
                da.Fill(dt);
            }

            return dt;
        }
        public void RemoveCartItem(string userId, string productId)
        {
            using (SqlConnection con = new SqlConnection(ClsConnection.str))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SP_CartRemoveItem", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@userid", userId);
                cmd.Parameters.AddWithValue("@productid", productId);
                cmd.ExecuteNonQuery();
            }
        }

        public bool AddAddress(ModAddress obj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_AddAddress", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@pincode", obj.pincode);
                cmd.Parameters.AddWithValue("@lanmark", obj.lanmark);
                cmd.Parameters.AddWithValue("@country", obj.country);
                cmd.Parameters.AddWithValue("@state", obj.state);
                cmd.Parameters.AddWithValue("@city", obj.city);
                cmd.Parameters.AddWithValue("@address", obj.address);
                cmd.Parameters.AddWithValue("@bulding_no", obj.bulding_no);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if(i>0)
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

        public DataTable GetAddressTable()
        {
            SqlCommand cmd = new SqlCommand("SP_GetAddress", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        // Returns single ModAddress
        //public ModAddress GetAddress()
        //{
        //    DataTable dt = GetAddressTable();

        //    if (dt != null && dt.Rows.Count > 0)
        //    {
        //        DataRow dr = dt.Rows[0];
        //        return new ModAddress
        //        {
        //            Id = Convert.ToInt32(dr["Id"]),
        //            // UserId = Convert.ToInt32(dr["UserId"]), // Uncomment if needed
        //            address = dr["Address"].ToString()
        //        };
        //    }
        //    return null;
        //}

        public List<ModProduct> GetproductById(int userId)
        {
            List<ModProduct> productItems = new List<ModProduct>();
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM tbl_product WHERE UserId=@UserId", con);
                cmd.Parameters.AddWithValue("@UserId", userId);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    productItems.Add(new ModProduct
                    {
                        Id = Convert.ToInt32(dr["id"]),
                        CatId = Convert.ToInt32(dr["cat_id"]),
                        category = Convert.ToString(dr["cat_id"]),
                        
                        subcatid = Convert.ToInt32(dr["subcat_id"]),
                        subcat_name = Convert.ToString(dr["subcat_id"]),
                        ProductName = Convert.ToString(dr["product_name"]),
                        UnitId = Convert.ToInt32(dr["unit"]),
                        hsn = Convert.ToString(dr["hsn_code"]),

                        ProductCode = Convert.ToString(dr["product_code"]),
                        Quantity = Convert.ToString(dr["quantity"]),
                        txt_type = Convert.ToString(dr["txt_type"]),
                        Item = Convert.ToString(dr["no_of_item"]),
                        prise = Convert.ToString(dr["price"]),

                        gst_per = Convert.ToString(dr["gst_per"]),
                        gst_amount = Convert.ToString(dr["gst_amount"]),
                        sell_price = Convert.ToString(dr["sell_price"]),
                        mrp_price = Convert.ToString(dr["mrp_price"]),
                        discount = Convert.ToString(dr["discount"]),

                        ProductDescription = Convert.ToString(dr["product_description"]),
                       

                    });
                }
            }
            finally
            {
                con.Close();
            }
            return productItems;
        }
        //public DataTable GetAddressTable()
        //{
        //    SqlCommand cmd = new SqlCommand("SELECT * FROM tblAddress", con);
        //    SqlDataAdapter sda = new SqlDataAdapter(cmd);
        //    DataTable dt = new DataTable();
        //    sda.Fill(dt);
        //    return dt;
        //}

        public bool placeOrderLog(ModOrderLog obj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_PlaceOrder", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@order_id",obj.OrderId);
                cmd.Parameters.AddWithValue("@product_id",obj.ProductId);
                cmd.Parameters.AddWithValue("@quantity",obj.Quantity);
                cmd.Parameters.AddWithValue("@product_name",obj.ProductName);
                cmd.Parameters.AddWithValue("@unit",obj.prise);
                cmd.Parameters.AddWithValue("@product_code", obj.product_code);
                cmd.Parameters.AddWithValue("@txt_type",obj.txt_type);
                cmd.Parameters.AddWithValue("@no_of_item",obj.Item);
                cmd.Parameters.AddWithValue("@price",obj.prise);
                cmd.Parameters.AddWithValue("@gst_per",obj.gst_per);
                cmd.Parameters.AddWithValue("@gst_amount",obj.gst_amount);
                cmd.Parameters.AddWithValue("@sell_price",obj.sell_price);
                cmd.Parameters.AddWithValue("@mrp_prise",obj.mrp_price);
                cmd.Parameters.AddWithValue("@discount",obj.discount);
                cmd.Parameters.AddWithValue("@total_amount",obj.total_amount);
                cmd.Parameters.AddWithValue("@userid",obj.userid);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if(i>0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch(Exception ex)
            {
                return false;
            }
        }

        public DataTable UserOrderStatus(string userid)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_UserOrderStatus", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@userid", userid);
                SqlDataAdapter sda= new SqlDataAdapter(cmd);
                DataTable dt= new DataTable();
                sda.Fill(dt);
                if (dt!=null && dt.Rows.Count > 0)
                {
                    return dt;
                }
                else
                {
                    return null;
                }


            }
            catch(Exception ex)
            {
                return null;
            }
        }

        public DataRow UserProfile(string userid)
        {
            using (SqlCommand cmd = new SqlCommand("SP_UserProfile", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@userid", userid);

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    sda.Fill(dt);

                    if (dt.Rows.Count > 0)
                        return dt.Rows[0];
                }
            }
            return null;
        }

        public bool UpdateProfile(ModUser obj)
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                SqlCommand cmd = new SqlCommand("SP_UpdateProfile", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@username", obj.UserName);
                cmd.Parameters.AddWithValue("@email", obj.Email);
                cmd.Parameters.AddWithValue("@phone", obj.Phone);
                cmd.Parameters.AddWithValue("@userid", obj.UserId);
                cmd.Parameters.AddWithValue("@id", obj.Id);
                
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if(i>0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch(Exception ex)
            {
                return false;
            }
        }

    }
}
