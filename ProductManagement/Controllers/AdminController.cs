using BusinessAccessLayer;
using BussinessEntity;
using ConnectionManagement;
using DataAccessLayer;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
namespace ProductManagement.Controllers
{
    public class AdminController : Controller
    {
        // GET: Admin
        SqlConnection con = new SqlConnection(ClsConnection.str);
        DataAccess dt = new DataAccess();
        BusinessAccess bslist = new BusinessAccess();

        [AllowAnonymous]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public ActionResult Login(ModAdmin obj)
        {
            if (!string.IsNullOrEmpty(obj.name) && !string.IsNullOrEmpty(obj.password))
            {
                int id = dt.Adminlogin(obj);
                if (id > 0)
                {
                    Session["userid"] = obj.name;
                    Session["id"] = id;
                    return RedirectToAction("/DashBoard");
                }
                else
                {
                    ViewBag.Error = "Wrong Username or password";
                }

            }
            else
            {
                ViewBag.Error = "Plese Fill Username or password";
            }
            return View();
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Login", "Admin");
        }


        public ActionResult Dashboard()
        {
            return View();
        }
        public ActionResult AddCategory()
        {
            string userid = Convert.ToString(Session["userid"]);
            if (string.IsNullOrEmpty(userid))
            {
                return RedirectToAction("/Login");
            }
            return View();
        }

        [HttpGet]
        public ActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(ModAdmin obj)
        {
            string id = Convert.ToString(Session["id"]);
            if (string.IsNullOrEmpty(id))
                return RedirectToAction("Login");

            obj.id = Convert.ToInt32(id);
            if (string.IsNullOrWhiteSpace(obj.password) || string.IsNullOrWhiteSpace(obj.OldPassword) || string.IsNullOrWhiteSpace(obj.ConFirm_password))
            {
                TempData["Error"] = "All fields are required";
                return View(obj);
            }


            if (obj.password != obj.ConFirm_password)
            {
                TempData["Error"] = "Passwords do not match";
                return View();
            }

            if (dt.changepassword(obj))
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
        public ActionResult AddCategory(ModCategory obj)
        {
            string userid = Convert.ToString(Session["userid"]);
            if (string.IsNullOrEmpty(userid))
                return RedirectToAction("Login");

            if (string.IsNullOrWhiteSpace(obj.CategoryName))
            {
                ViewBag.Error = "Category name is required";
                //return View();
            }

            if (dt.IsCategoryExists(obj))
            {
                ViewBag.Error = "Category name already exists";
                //return View();
            }
            else
            {



                if (obj.ImageFile == null || obj.ImageFile.ContentLength == 0)
                {
                    ViewBag.Error = "Image is required";
                    //return View();
                }

                string folderPath = Server.MapPath("~/Uploads/");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string extension = Path.GetExtension(obj.ImageFile.FileName);
                string fileName = DateTime.Now.ToString("ddMMyyyyHHmmss") + extension;

                string fullPath = Path.Combine(folderPath, fileName);
                obj.ImageFile.SaveAs(fullPath);

                obj.CategoryImage = fileName;

                if (dt.InsertCategory(obj))
                {
                    ViewBag.Mess = "Category added successfully";
                }
                else
                {
                    ViewBag.Error = "Category not added";
                }


            }
            return View();
        }

        public ActionResult CategoryList()
        {
            string userid = Convert.ToString(Session["userid"]);
            if (string.IsNullOrEmpty(userid))
            {
                return RedirectToAction("/Login");
            }
            var list = bslist.ListCategory();
            return View(list);
        }
        [HttpPost]
        public JsonResult UpdateCategory(ModCategory obj)
        {
            string str = "";
            if (obj.ImageFile != null && obj.ImageFile.ContentLength > 0)
            {
                string folderPath = Server.MapPath("~/Uploads/");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string extension = Path.GetExtension(obj.ImageFile.FileName);
                string fileName = DateTime.Now.ToString("ddMMyyyyhhmmss") + extension;

                string fullPath = Path.Combine(folderPath, fileName);
                obj.ImageFile.SaveAs(fullPath);

                obj.CategoryImage = fileName;
            }
            if (dt.UpdateCategory(obj))
            {
                str = "success";
            }
            else
            {
                ViewBag.Error = "Category Not Updated";
            }
            return Json(new { result = str }, JsonRequestBehavior.AllowGet);


        }
        [HttpPost]
        public JsonResult DeleteCategory(int id)
        {

            bool isDeleted = dt.DeleteCategory(id);

            return Json(new
            {
                result = isDeleted ? "success" : "fail"
            });
        }
        public ActionResult AddSubCategory()
        {
            string userid = Convert.ToString(Session["userid"]);
            if (string.IsNullOrEmpty(userid))
            {
                return RedirectToAction("/Login");
            }
            ViewBag.catlist = bslist.ListCategory();
            return View();
        }
        [HttpPost]

        public ActionResult AddSubCategory(ModSubCategory obj)
        {
            string userid = Convert.ToString(Session["userid"]);
            if (string.IsNullOrEmpty(userid))
                return RedirectToAction("Login");

            // Validate SubCategoryName
            if (string.IsNullOrWhiteSpace(obj.SubCategoryName))
            {
                ViewBag.Error = "Please enter SubCategory name";
                ViewBag.catlist = bslist.ListCategory();
                return View(obj);
            }

            // Validate Category Id
            if (obj.CatId <= 0)
            {
                ViewBag.Error = "Please select a category";
                ViewBag.catlist = bslist.ListCategory();
                return View(obj);
            }

            // Check if SubCategory exists
            if (dt.IsSubCategoryExists(obj.CatId, obj.SubCategoryName))
            {
                ViewBag.Error = "Subcategory name already exists";
                ViewBag.catlist = bslist.ListCategory();
                return View(obj);
            }

            // Validate ImageFile
            if (obj.ImageFile == null || obj.ImageFile.ContentLength == 0)
            {
                ViewBag.Error = "Image is required";
                ViewBag.catlist = bslist.ListCategory();
                return View(obj);
            }

            // Save Image
            string folderPath = Server.MapPath("~/Uploads/");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string extension = Path.GetExtension(obj.ImageFile.FileName);
            string fileName = DateTime.Now.ToString("ddMMyyyyhhmmss") + extension;
            string fullPath = Path.Combine(folderPath, fileName);
            obj.ImageFile.SaveAs(fullPath);
            obj.SubCategoryImage = fileName;

            // Add SubCategory
            if (dt.AddSubCat(obj))
            {
                ViewBag.Mess = "SubCategory Added Successfully";
            }
            else
            {
                ViewBag.Error = "SubCategory Not Added";
            }

            ViewBag.catlist = bslist.ListCategory();
            return View();
        }




        public ActionResult SubCategoryList()
        {
            string userid = Convert.ToString(Session["userid"]);
            if (string.IsNullOrEmpty(userid))
            {
                return RedirectToAction("/Login");
            }
            ViewBag.catlist = bslist.ListCategory();
            var list = bslist.ListSubCategory();
            return View(list);
        }



        [HttpPost]
        public JsonResult DeleteSubCategory(int id)
        {
            bool delet = dt.DeleteSubCat(id);
            return Json(new
            {
                result = delet ? "success" : "fail"
            });
        }
        



        [HttpPost]
        public JsonResult UpdateSubCat(ModSubCategory obj)
        {
            string str = "";
            if (!string.IsNullOrEmpty(obj.SubCategoryName) && obj.CatId > 0)
            {
                if (obj.ImageFile != null && obj.ImageFile.ContentLength > 0)
                {
                    string folderPath = Server.MapPath("~/Uploads/");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    string extension = Path.GetExtension(obj.ImageFile.FileName);
                    string fileName = DateTime.Now.ToString("ddMMyyyyhhmmss") + extension;

                    string fullPath = Path.Combine(folderPath, fileName);
                    obj.ImageFile.SaveAs(fullPath);

                    obj.SubCategoryImage = fileName;


                }
                if (dt.UpdateSubCat(obj))
                {
                    str = "success";
                }
                else
                {
                    ViewBag.Error = "Subcategory Not Updated";
                }
            }
            else
            {
                ViewBag.Error = "All field Required";
            }

            return Json(new { result = str }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult AddUnit()
        {
            string userid = Convert.ToString(Session["userid"]);
            if (string.IsNullOrEmpty(userid))
            {
                return RedirectToAction("/Login");
            }
            ViewBag.catlist = bslist.ListCategory();
            return View();
        }
        public ActionResult GetSubCategory(int categoryId)
        {
            string userid = Convert.ToString(Session["userid"]);
            if (string.IsNullOrEmpty(userid))
            {
                return RedirectToAction("/Login");
            }
            var subcategories = (bslist.ListSubCategory()).Where(x => x.CatId == categoryId);
            return Json(subcategories, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult AddUnit(ModUnit obj)
        {
            string userid = Convert.ToString(Session["userid"]);
            if (string.IsNullOrEmpty(userid))
            if (string.IsNullOrEmpty(userid))
                return RedirectToAction("Login");
            // Load dropdowns
            ViewBag.catlist = bslist.ListCategory();
            ViewBag.bslist = bslist.ListSubCategory();
            // Validate SubCategoryName
            if (string.IsNullOrWhiteSpace(obj.Unit) && string.IsNullOrWhiteSpace(obj.Unit_Name))
            {
                ViewBag.Error = "Please enter Unit  && Unit_name";
                ViewBag.catlist = bslist.ListCategory();
                return View(obj);
            }

            // Validate Category Id
            if (obj.catid <= 0)
            {
                ViewBag.Error = "Please select a category";
                ViewBag.catlist = bslist.ListCategory();
                return View(obj);
            }
            if (obj.subcatid <= 0)
            {
                ViewBag.Error = "Please select subcategory";
                ViewBag.bslist = bslist.ListSubCategory();
                return View(obj);
            }

            // Check if SubCategory exists
            if (dt.IsUnitExists(obj.catid, obj.subcatid, obj.Unit_Name, obj.Unit))
            {
                ViewBag.Error = "Unit_name and Unit already exists";
                ViewBag.catlist = bslist.ListCategory();
                return View(obj);
            }

            if (dt.AddUnit(obj))
            {
                ViewBag.Mess = "Unit Added Successfuly";
            }
            else
            {
                ViewBag.Error = "Unit Not Added ";
            }


            ViewBag.catlist = bslist.ListCategory();
            var list = bslist.ListUnit();
            return View(list);
        }
        [HttpPost]
        public JsonResult DeleteUnits(int id)
        {
            bool delet = dt.DeleteUnits(id);
            return Json(new
            {
                result = delet ? "success" : "fail"
            });
        }
        [HttpPost]
        public JsonResult UpdateUnit(ModUnit obj)
        {
            string str = "";
            if (!string.IsNullOrEmpty(obj.Unit_Name) && !string.IsNullOrEmpty(obj.Unit))
            {

                if (dt.UpdateUnit(obj))
                {
                    str = "success";
                }
                else
                {
                    ViewBag.Error = "unit Not Updated";
                }
            }
            else
            {
                ViewBag.Error = "All field Required";
            }

            return Json(new { result = str }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult UnitList()
        {
            string userid = Convert.ToString(Session["userid"]);
            if (string.IsNullOrEmpty(userid))
            {
                return RedirectToAction("/Login");
            }
            ViewBag.catlist = bslist.ListCategory();
            var list = bslist.ListUnit();
            return View(list);
        }

        public ActionResult AddProduct()
        {
            string userid = Convert.ToString(Session["userid"]);
            if (string.IsNullOrEmpty(userid))
            {
                return RedirectToAction("/Login");
            }
           // var list = bslist.ListUnit();
            //return View(list);
            ViewBag.ProductCode = "PC" + DateTime.Now.ToString("ddmmyyss");
            ViewBag.hsn = "Ak" + DateTime.Now.ToString("ddmmyyss");
            ViewBag.catlist = bslist.ListCategory();
            ViewBag.unitlist = bslist.ListUnit();
            return View();

        }
        [HttpPost]
        public ActionResult AddProduct(ModProduct obj)
        {
            ViewBag.catlist = bslist.ListCategory();
            string userid = Convert.ToString(Session["userid"]);
            if (string.IsNullOrEmpty(userid))
            {
                return RedirectToAction("/Login");
            }
            if (string.IsNullOrWhiteSpace(obj.ProductName) || string.IsNullOrWhiteSpace(obj.mrp_price) || string.IsNullOrWhiteSpace(obj.Item) ||
                string.IsNullOrWhiteSpace(obj.prise) || string.IsNullOrWhiteSpace(obj.hsn) || string.IsNullOrWhiteSpace(obj.ProductCode) ||
                string.IsNullOrWhiteSpace(obj.Quantity) || string.IsNullOrWhiteSpace(obj.txt_type) || string.IsNullOrWhiteSpace(obj.gst_per) ||
                string.IsNullOrWhiteSpace(obj.sell_price) || string.IsNullOrWhiteSpace(obj.discount) || string.IsNullOrWhiteSpace(obj.amount_with_gst) ||
                string.IsNullOrWhiteSpace(obj.gst_amount))
            {
                ViewBag.Error = "Please fill all fields";
                return View();
            }
            else
            {
                if (obj.CatId <= 0)
                {
                    ViewBag.Error = "Please select a category";
                    return View();
                }
                else if (obj.subcatid <= 0)
                {
                    ViewBag.Error = "Please select a subcategory";
                    return View();
                }
                else if (obj.UnitId <= 0)
                {
                    ViewBag.Error = "Please select a unit";
                    return View();
                }
                else if (dt.IsProductExists(obj.CatId, obj.subcatid, obj.ProductName))
                {
                    ViewBag.Error = "This product already exists";
                    return View();
                }

                else if (obj.ImageFile == null || obj.ImageFile.ContentLength == 0)
                {
                    ViewBag.Error = "Image is required";
                    return View();
                }

                string folderPath = Server.MapPath("~/Uploads/");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string extension = Path.GetExtension(obj.ImageFile.FileName);
                string fileName = DateTime.Now.ToString("ddMMyyyyhhmmss") + extension;
                string fullPath = Path.Combine(folderPath, fileName);

                obj.ImageFile.SaveAs(fullPath);
                obj.image = fileName;


                if (dt.AddProduct(obj))
                {
                    ViewBag.Mess = "Product added successfully";
                    return View();
                }
                else
                {
                    ViewBag.Error = "Product not added";
                    return View();
                }

            }

        }
        public ActionResult ProductList()
        {
            string userid = Convert.ToString(Session["userid"]);
            if (string.IsNullOrEmpty(userid))
            {
                return RedirectToAction("/Login");
            }

            ViewBag.catlist = bslist.ListCategory();

            ViewBag.unitlist = bslist.ListUnit();
            var data = bslist.ListProduct();
            return View(data);
        }
        [HttpPost]
        public JsonResult UpdateProduct(ModProduct obj)
        {
            string str = "";

            if (obj.ImageFile != null && obj.ImageFile.ContentLength > 0)
            {
                string folderPath = Server.MapPath("~/Uploads/");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string extension = Path.GetExtension(obj.ImageFile.FileName);
                string fileName = DateTime.Now.ToString("ddMMyyyyhhmmss") + extension;

                string fullPath = Path.Combine(folderPath, fileName);
                obj.ImageFile.SaveAs(fullPath);

                obj.image = fileName;




            }
            if (dt.UpdateProduct(obj))
            {
                str = "success";
            }
            else
            {
                ViewBag.Error = "Product Not Updated";
            }


            return Json(new { result = str }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetUnit(int categoryId, int subcategoryId)
        {
            string userid = Convert.ToString(Session["userid"]);
            if (string.IsNullOrEmpty(userid))
            {
                return RedirectToAction("/Login");
            }
            var unitlist = (bslist.ListUnit()).Where(x => x.catid == categoryId && x.subcatid == subcategoryId).ToList();
            return Json(unitlist, JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddSlider()
        {
            string userid = Convert.ToString(Session["userid"]);
            if (string.IsNullOrEmpty(userid))
            {
                return RedirectToAction("/Login");
            }
            ViewBag.catlist = bslist.ListCategory();

            return View();
        }
        [HttpPost]
        public ActionResult AddSlider(ModSlider obj)
        {
            string userid = Convert.ToString(Session["userid"]);
            if (string.IsNullOrEmpty(userid))
            {
                return RedirectToAction("/Login");
            }
            if (obj.ImageFile != null && obj.ImageFile.ContentLength > 0)
            {
                string folderPath = Server.MapPath("~/Uploads/");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string extension = Path.GetExtension(obj.ImageFile.FileName);
                string fileName = DateTime.Now.ToString("ddMMyyyyhhmmss") + extension;

                string fullPath = Path.Combine(folderPath, fileName);
                obj.ImageFile.SaveAs(fullPath);

                obj.image = fileName;
                if (!string.IsNullOrEmpty(obj.slider_name) && obj.cat_id > 0)

                {
                    if (dt.AddSlider(obj))
                    {
                        ViewBag.Mess = "Slider Added Successfuly";
                    }
                    else
                    {
                        ViewBag.Error = "Slider Added fail";
                    }

                }
                else
                {
                    ViewBag.Error = "All field Required";
                }
            }
            else
            {
                ViewBag.Error = "All field Required";
            }
            return View();

        }
        [HttpPost]
        public JsonResult UpdateSlider(ModSlider obj)
        {
            string str = "";

            try
            {
                // validation
                if (string.IsNullOrEmpty(obj.slider_name) || obj.cat_id <= 0)
                {
                    return Json(new { result = "All field Required" });
                }

                // image upload (ONLY if selected)
                if (obj.ImageFile != null && obj.ImageFile.ContentLength > 0)
                {
                    string folderPath = Server.MapPath("~/Uploads/");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    string extension = Path.GetExtension(obj.ImageFile.FileName);
                    string fileName = DateTime.Now.ToString("ddMMyyyyhhmmss") + extension;

                    string fullPath = Path.Combine(folderPath, fileName);
                    obj.ImageFile.SaveAs(fullPath);

                    obj.image = fileName;   // new image
                }
                else
                {
                    obj.image = null;       // keep old image
                }

                if (dt.UpdateSlider(obj))
                {
                    str = "Slider Updated Successfuly";
                }
                else
                {
                    str = "Slider Updated fail";
                }
            }
            catch
            {
                str = "Error occurred";
            }

            return Json(new { result = str }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SliderList()
        {
            string userid = Convert.ToString(Session["userid"]);
            if (string.IsNullOrEmpty(userid))
            {
                return RedirectToAction("/Login");
            }
            var list = bslist.ListSlider();
            ViewBag.catlist = bslist.ListCategory();
            return View(list);
        }

        
        [HttpPost]
        public JsonResult DeleteProductData(int id)
        {
            bool delet = dt.DeleteProduct(id);
            return Json(new
            {
                result = delet ? "success" : "fail"
            });
        }
        [HttpPost]
        public JsonResult DeleteSlide(int id)
        {
            bool delet = dt.DelSlider(id);
            return Json(new
            {
                result = delet ? "success" : "fail"
            });
        }

        public ActionResult AddDelieveryBoy()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddDelieveryBoy(ModDelieveryBoy obj)
        {
            string userid = Convert.ToString(Session["userid"]);
            if (string.IsNullOrEmpty(userid))
            {
                return RedirectToAction("/Login");
            }
            bool imageMissing = obj.ImageFile == null || obj.ImageFile.ContentLength == 0;
            bool identityMissing = obj.IdentityFile == null || obj.IdentityFile.ContentLength == 0;

            if (imageMissing || identityMissing)
            {
                ViewBag.Error = "Both images are required";
                return View(obj);
            }

            string folderPath = Server.MapPath("~/Uploads/");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // ---------- Save User Image ----------
            string imgExt = Path.GetExtension(obj.ImageFile.FileName);
            string imgName = "IMG_" + DateTime.Now.ToString("yyyyMMddHHmmss") + imgExt;
            obj.ImageFile.SaveAs(Path.Combine(folderPath, imgName));
            obj.image = imgName;

            // ---------- Save Identity Proof ----------
            string idExt = Path.GetExtension(obj.IdentityFile.FileName);
            string idName = "ID_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + idExt;
            obj.IdentityFile.SaveAs(Path.Combine(folderPath, idName));
            obj.identity_proof = idName;


            if (string.IsNullOrEmpty(obj.Name) || string.IsNullOrEmpty(obj.email) || string.IsNullOrEmpty(obj.mobile_no) || string.IsNullOrEmpty(obj.country) ||
               string.IsNullOrEmpty(obj.city) || string.IsNullOrEmpty(obj.state) || string.IsNullOrEmpty(obj.address) || string.IsNullOrEmpty(obj.pin))
            {
                ViewBag.Error = "All fields are required";
                return View(obj);
            }
            if (dt.AddDeliveryBoy(obj))
            {
                ViewBag.Mess = "Delivery Boy Added Successfully";
            }
            else
            {
                ViewBag.Error = "Delivery Boy Add Failed";
            }

            return View();
        }

        public ActionResult DeleveryBoyList()
        {
            var list = bslist.ListDeliveryBoy();
            return View(list);
        }
        [HttpPost]
        public JsonResult UpdateDeliveryBoy(ModDelieveryBoy obj)
        {
            string str = "";

            string folderPath = Server.MapPath("~/Uploads/");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // ---------- User Image (Optional) ----------
            if (obj.ImageFile != null && obj.ImageFile.ContentLength > 0)
            {
                string imgExt = Path.GetExtension(obj.ImageFile.FileName);
                string imgName = "IMG_" + DateTime.Now.ToString("yyyyMMddHHmmss") + imgExt;
                obj.ImageFile.SaveAs(Path.Combine(folderPath, imgName));
                obj.image = imgName;
            }
            else
            {
                obj.image = null; // keeps old image
            }

            // ---------- Identity Proof (Optional) ----------
            if (obj.IdentityFile != null && obj.IdentityFile.ContentLength > 0)
            {
                string idExt = Path.GetExtension(obj.IdentityFile.FileName);
                string idName = "ID_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + idExt;
                obj.IdentityFile.SaveAs(Path.Combine(folderPath, idName));
                obj.identity_proof = idName;
            }
            else
            {
                obj.identity_proof = null; // keeps old identity
            }

            // ---------- Required Field Validation ----------
            if (string.IsNullOrEmpty(obj.Name) || string.IsNullOrEmpty(obj.email) ||
                string.IsNullOrEmpty(obj.mobile_no) || string.IsNullOrEmpty(obj.country) ||
                string.IsNullOrEmpty(obj.city) || string.IsNullOrEmpty(obj.state) ||
                string.IsNullOrEmpty(obj.address) || string.IsNullOrEmpty(obj.pin))
            {
                return Json(new { result = "All fields are required" }, JsonRequestBehavior.AllowGet);
            }

            if (dt.UpdateDeliveryBoy(obj))
            {
                str = "success";
            }
            else
            {
                str = "fail";
            }

            return Json(new { result = str }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleverBoyDlt(int id)
        {
            bool delet = dt.DeleteDeliveryBoy(id);
            return Json(new
            {
                result = delet ? "success" : "fail"
            });
        }

        public ActionResult Profile()
        {
            int adminId = 1; // get from Session
            ModAdmin model = bslist.GetProfile(adminId);
            return View(model);
        }

        [HttpPost]
        public ActionResult Profile(ModAdmin model)
        {
            if (ModelState.IsValid)
            {
                bool result = bslist.UpdateProfile(model);

                if (result)
                {
                    ViewBag.Msg = "Profile Updated Successfully";
                }
                else
                {
                    ViewBag.Msg = "Update Failed";
                }
                // bslist.UpdateProfile(model);
                //ViewBag.Msg = "Profile Updated Successfully";
            }
            return View(model);
        }

        public ActionResult PendingOrder()
        {
            var list = bslist.ListOrderStatus(0);
            return View(list);
        }

        public ActionResult CancleOrder()
        {
            var list = bslist.ListOrderStatus(-1);
            return View(list);
        }
        public ActionResult CompleateOrder()
        {
            var list = bslist.ListOrderStatus(2);
            return View(list);
        }
        public ActionResult ConfirmOrder()
        {
            var list = bslist.ListOrderStatus(1);
            return View(list);
        }

        [HttpPost]
        public JsonResult UpdateOrderStatus(int id, int status)
        {
            bool st = dt.changeOrderStatus(id, status);

            return Json(new
            {
                result = st ? "success" : "fail",
                message = st ? "Order status updated successfully" : "Status update failed"
            });
        }

        [HttpPost]
        public JsonResult UpdateCategoryStatus(int id)
        {
            bool delet = dt.CatStatusupdate(id);
            return Json(new
            {
                result = delet ? "success" : "fail"
            });
        }

        [HttpPost]
        public JsonResult UpdateSubCategoryStatus(int id)
        {
            bool stats = dt.SubCatStatusupdate(id);
            return Json(new
            {
                result = stats ? "success" : "fail"
            });
        }
        [HttpPost]
        public JsonResult UpdateUnitStatus(int id)
        {
            bool stats = dt.UnitStatusupdate(id);
            return Json(new
            {
                result = stats ? "success" : "fail"
            });
        }
        [HttpPost]
        public JsonResult UpdateSliderStatus(int id)
        {
            bool stats = dt.SliderStatusupdate(id);
            return Json(new
            {
                result = stats ? "success" : "fail"
            });
        }
        [HttpPost]
        public JsonResult UpdateDeliveryBoystatus(int id)
        {
            bool stats = dt.DeliveryBoyStatusUpdate(id);
            return Json(new
            {
                result = stats ? "success" : "fail"
            });
        }
    }
}



//public ActionResult DelieveryBoyList()
//{
//    string list = bslist.ListDeliveryBoy();
//    return View(list);
//}


