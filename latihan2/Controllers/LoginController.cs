using latihan2.Models;
using System.Linq;
using System.Web.Mvc;

namespace latihan2.Controllers
{
    public class LoginController : Controller
    {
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
                    return RedirectToAction("Data", "Home");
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