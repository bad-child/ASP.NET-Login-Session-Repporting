using latihan2.Models;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace latihan2.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Autherize(latihan2.Models.tbl_user userModel)
        {
            using (invEntities db = new invEntities())
            {
                var userDetails = db.tbl_user.Where(x => x.username == userModel.username && x.password == userModel.password).FirstOrDefault();
                if (userDetails == null)
                {
                    userModel.LoginErrorMessage = "Error.";
                    return View("Index", userModel);
                }
                else
                {
                    Session["id"] = userDetails.id;
                    Session["username"] = userDetails.username;
                    //return RedirectToAction("Index", "Home");

                    if(userDetails.username == "owner")
                    {

                        
                        return RedirectToAction("namaklien2", "Reports");
                    }
                    else
                    {
                        return RedirectToAction("Contact", "Home");
                    }
                }
            }

        }

        public ActionResult Logout()
        {
            int userId = (int)Session["id"];
            Session.Abandon();
            return RedirectToAction("Index", "Login");
        }
    }
}