using JobSearchWebApp_MVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace JobSearchWebApp_MVC.Controllers
{
    public class LoginController : Controller
    {
        JobSearchMVCAppEntities entities = new JobSearchMVCAppEntities();

        // GET: LoginDB
        public ActionResult Login_Pageload()
        {
            return View();
        }

        public ActionResult CompanyHome()
        {
            return View();
        }
        public ActionResult UserHome()
        {
            return View();
        }

        public ActionResult Login_Click(LoginCls loginCls)
        {
            if (ModelState.IsValid)
            {
                var val = entities.sp_LoginCountId(loginCls.UserName, loginCls.Password).FirstOrDefault();
                if (val == 1)
                {
                    int uid = Convert.ToInt32(entities.sp_LoginId(loginCls.UserName, loginCls.Password).First());
                    Session["uid"] = uid;

                    string loginType = entities.sp_LoginType(loginCls.UserName, loginCls.Password).FirstOrDefault();

                    if (loginType == "Company")
                    {
                        return RedirectToAction("InsertJob_Pageload","Job");
                    }
                    else
                    {
                        return RedirectToAction("UserHome", "Login");
                    }
                }
                else
                {
                    ModelState.Clear();
                    loginCls.Msg = "Invalid Login";
                    return View("Login_Pageload", loginCls);
                }
            }
            return View("Login_Pageload", loginCls);
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Login_Pageload", "Login");
        }
    }
}