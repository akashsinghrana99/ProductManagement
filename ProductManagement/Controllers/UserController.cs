using BusinessAccessLayer;
using BussinessEntity;
using ConnectionManagement;
using DataAccessLayer;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.Mvc;

namespace ProductManagement.Controllers
{
    public class UserController : Controller
    {
        SqlConnection con = new SqlConnection(ClsConnection.str);
        // GET: User
        UserDataAccess dt = new UserDataAccess();
        BusinessAccess bslist = new BusinessAccess();
        UserBusinessAccess uba = new UserBusinessAccess();
        public ActionResult DashBoard()
        {
            return View();
        }
        [AllowAnonymous]
        public ActionResult Login()
        {
            ViewBag.userid = "UID" + DateTime.Now.ToString("ddMMyyHHmmss");
            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        public ActionResult Login(ModUser obj)
        {
            if (!string.IsNullOrEmpty(obj.UserName) && !string.IsNullOrEmpty(obj.Password))
            {
                DataTable tbl = new DataTable();
                tbl = dt.UserLogin(obj);
                //int id = dt.UserLogin(obj);
                if (tbl != null && tbl.Rows.Count>0)
                {

                    Session["userid"] = Convert.ToString(tbl.Rows[0]["userid"]);
                    Session["id"] = Convert.ToString(tbl.Rows[0]["id"]); ;
                    return RedirectToAction("DashBoard");
                }
                else
                {
                    ViewBag.Error = "Invalid email/phone or password";
                }
            }
            else
            {
                ViewBag.Error = "Please enter email or phone and password";
            }

            return View();
        }



        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Register(ModUser obj)
        {

            if (ModelState.IsValid)
            {
                if (!string.IsNullOrEmpty(obj.UserName) && !string.IsNullOrEmpty(obj.Email) && !string.IsNullOrEmpty(obj.UserId) &&
                    !string.IsNullOrEmpty(obj.Password) && !string.IsNullOrEmpty(obj.Phone))
                {
                    if (dt.UserRegister(obj))
                    {
                        TempData["Mess"] = "User Registered Successfully";
                    }
                    else
                    {
                        TempData["Error"] = "User Registered Fail";

                    }


                }
                else
                {
                    TempData["Error"] = "All fields are required";
                }
            }


            return RedirectToAction("Login");
        }

        public ActionResult ChangePassword()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(ModUser obj)
        {
            string id = Convert.ToString(Session["id"]);
            if (string.IsNullOrEmpty(id))
                return RedirectToAction("Login");

            obj.Id = Convert.ToInt32(id);
            if (string.IsNullOrWhiteSpace(obj.Password) || string.IsNullOrWhiteSpace(obj.OldPassword) || string.IsNullOrWhiteSpace(obj.ConFirm_password))
            {
                TempData["Error"] = "All fields are required";
                return View(obj);
            }


            if (obj.Password != obj.ConFirm_password)
            {
                TempData["Error"] = "Passwords do not match";
                return View();
            }

            if (dt.ChangePassword(obj))
            {
                TempData["Mess"] = "Password changed successfully";
            }
            else
            {
                TempData["Error"] = "Old password is incorrect";
            }

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Login", "User");
        }
        public ActionResult Product()
        {
            string userId = Convert.ToString(Session["UserId"]);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "User");
            }
            var products = bslist.ListProduct();
            return View(products);
        }
        [HttpGet]
        public ActionResult ProductDetails(int id)
        {
            string userId = Convert.ToString(Session["UserId"]);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "User");
            }
            var product = uba.GetProductById(id);
            return View(product);
        }

        public ActionResult ProductView()
        {
            return View();
        }

        public ActionResult Cart()
        {
            // Check if session exists and has a valid positive UserId
            if (Session["UserId"] == null || !int.TryParse(Session["UserId"].ToString(), out int userId) || userId <= 0)
            {
                // Redirect to login if no valid UserId
                return RedirectToAction("Login", "User");
            }

            // Get cart items for the valid user
            var cartItems = dt.GetCartItems(userId);

            return View(cartItems);
        }





        [HttpPost]
        public ActionResult AddCart(int Id, string image)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "User");
            }


            string userId = Session["UserId"].ToString();


            bool added = dt.AddToCart(userId, Id, 1, image);

            if (!added)
            {
                TempData["Error"] = "Failed to add item to cart";
            }
            return RedirectToAction("Carts");
            //return RedirectToAction("Cart");
        }
        public ActionResult Carts()
        {
            string userId = Convert.ToString(Session["UserId"]);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "User");
            }

            List<CartVM> lst = new List<CartVM>();
            lst = uba.ListCart(userId);

            return View(lst);
        }


        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "User");
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            var cartItems = dt.GetCartItems(userId);

            // Join with products for names
            var cartVM = (from c in cartItems
                          join p in bslist.ListProduct() on c.ProductId equals p.Id
                          select new CartVM
                          {
                              ProductId = c.ProductId,
                              ProductName = p.ProductName,
                              Quantity = c.Quantity,
                              //Price = c.Price
                          }).ToList();

            return View(cartVM);
        }



        //[HttpPost]
        //public IActionResult RemoveCartItem(string productId)
        //{
        //    string userId = HttpContext.Session.GetString("UserId");

        //    RemoveCartItem(userId, productId);

        //    return Json(new { success = true });
        //}
        [HttpPost]
        public ActionResult UpdateCartItem(int id, int qty)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "User");
            }

            if (id <= 0)
            {
                return RedirectToAction("Carts");
            }

            string userId = Session["UserId"].ToString();

            using (SqlConnection con = new SqlConnection(ClsConnection.str))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SP_UpdateDeleteCart", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@qty", qty);
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Carts");
        }
        [HttpPost]
        public ActionResult RemoveCartItem(string productId)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "User");
            }

            if (string.IsNullOrEmpty(productId))
            {
                return RedirectToAction("Cart");
            }

            string userId = Session["UserId"].ToString();

            using (SqlConnection con = new SqlConnection(ClsConnection.str))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand( "DELETE FROM cart WHERE UserId = @userid AND ProductId = @productid", con);

                cmd.Parameters.Add("@userid", SqlDbType.NVarChar).Value = userId;
                cmd.Parameters.Add("@productid", SqlDbType.NVarChar).Value = productId;

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Cart");
        }


        [HttpPost]
        public ActionResult BuyNow(int id)
        {
            string userId = Convert.ToString(Session["UserId"]);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "User");
            }
            return RedirectToAction("Checkout", "User", new { id = id });
        }

        
        public ActionResult Checkout(int id)
        {
            string userId = Convert.ToString(Session["UserId"]);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "User");
            }
            // Business Layer
            ModProduct product = uba.GetProductById(id);
            List<ModAddress> addresses = uba.GetAddresses();
            product.OrderId = "ORD" + DateTime.Now.ToString("yyyyMMddHHmmss");
            product.AddressList = addresses;

           
            return View(product);
        }

        [HttpPost]
        public JsonResult AddAddress(ModAddress obj)
        {
            try
            {
                if (obj == null)
                    return Json(new { result = "Invalid data received" });

                if (string.IsNullOrWhiteSpace(obj.country) || string.IsNullOrWhiteSpace(obj.state) || string.IsNullOrWhiteSpace(obj.city) || string.IsNullOrWhiteSpace(obj.lanmark) ||
                    string.IsNullOrWhiteSpace(obj.pincode) || string.IsNullOrWhiteSpace(obj.bulding_no) || string.IsNullOrWhiteSpace(obj.address))
                {
                    return Json(new { result = "All fields are required" });
                }

                bool isSaved = dt.AddAddress(obj);

                return Json(new
                {
                    result = isSaved ? "Address Added Successfully" : "Failed to add address"
                });
            }
            catch (Exception ex)
            {
                // log ex.Message
                return Json(new { result = "Server error: " + ex.Message });
            }
        }

        [HttpPost]
        public ActionResult Checkout(ModOrderLog obj)
        {
            string userId = Convert.ToString(Session["UserId"]);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "User");
            }
            obj.userid = userId;
            if (!string.IsNullOrEmpty(obj.ProductName) || !string.IsNullOrEmpty(obj.Item) || !string.IsNullOrEmpty(obj.product_code) || !string.IsNullOrEmpty(obj.unit))
            {
                if (dt.placeOrderLog(obj))
                {
                    ViewBag.Mess = "Order Placed SuccessFully";
                }
                else
                {
                    ViewBag.Error = "fall the Order Placed";
                }
            }
            else
            {
                ViewBag.Error = "plese fill the blank";
            }
            ModProduct product = uba.GetProductById(obj.ProductId);
            List<ModAddress> addresses = uba.GetAddresses();
            product.OrderId = "ORD" + DateTime.Now.ToString("yyyyMMddHHmmss");
            product.AddressList = addresses;
            return View(product);

        }
        //[HttpPost]
        //public JsonResult PlaceOrder(ModOrderLog obj)
        //{
        //    // Prepare response object
        //    var response = new
        //    {
        //        success = false,
        //        message = ""
        //    };

        //    // Validate input
        //    if (!string.IsNullOrEmpty(obj.ProductName) && !string.IsNullOrEmpty(obj.Item) && 
        //        !string.IsNullOrEmpty(obj.unit))
        //    {
        //        bool isPlaced = dt.placeOrderLog(obj); // Call your data layer

        //        if (isPlaced)
        //        {
        //            response = new { success = true, message = "Order placed successfully" };
        //        }
        //        else
        //        {
        //            response = new { success = false, message = "Failed to place order" };
        //        }
        //    }
        //    else
        //    {
        //        response = new { success = false, message = "Please fill all required fields" };
        //    }

        //    // Return JSON
        //    return Json(response, JsonRequestBehavior.AllowGet);
        //}

        public ActionResult Profile()
        {
            string userId = Convert.ToString(Session["UserId"]);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return RedirectToAction("Login", "User");
            }

            ModUser user = uba.GetUserData(userId);

            if (user == null)
            {
                return RedirectToAction("Login", "User");
            }

            return View(user);
        }
        [HttpGet]
        public ActionResult UpdateProfile()
        {
            string userId = Convert.ToString(Session["UserId"]);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return RedirectToAction("Login", "User");
            }
            ModUser user = uba.GetUserData(userId);

            if (user == null)
            {
                return RedirectToAction("Profile", "User");
            }

            return View(user);
        }

        [HttpPost]
        public ActionResult UpdateProfile(ModUser obj)
        {
            

            if (ModelState.IsValid)
            {
                bool result = dt.UpdateProfile(obj);

                if (result)
                {
                    TempData["Msg"] = "Profile Updated Successfully";
                }
                else
                {
                    TempData["Error"] = "Profile Update Failed";
                }

                // ✅ Redirect to Profile page
                return RedirectToAction("Profile", "User");
            }
            TempData["Error"] = "Invalid data submitted";
            return RedirectToAction("Profile", "User");
            // If validation fails, reload profile data

        }

        
        public ActionResult MyOrders()
        {
            string userId = Convert.ToString(Session["UserId"]);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return RedirectToAction("Login", "User");
            }
            var item = uba.GetUserOrderStatus(userId);
            return View(item);
        }



    }
}