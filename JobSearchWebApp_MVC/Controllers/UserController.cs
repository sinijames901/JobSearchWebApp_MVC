using JobSearchWebApp_MVC.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace JobSearchWebApp_MVC.Controllers
{
    public class UserController : Controller
    {
        JobSearchMVCAppEntities entities = new JobSearchMVCAppEntities();

        public ActionResult InsertUser_Pageload()
        {
            return View();
        }

        public ActionResult InsertUser_Click(UserInsert userObj, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {

                if (file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/Photo");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullPath = Path.Combine("~\\Photo", fname);
                    userObj.Photo = fullPath;
                }

                var getMaxId = entities.sp_MaxIdLogin().FirstOrDefault();
                int mid = Convert.ToInt32(getMaxId);
                int regId = 0;
                if (mid == 0)
                {
                    regId = 1;
                }
                else
                {
                    regId = mid + 1;
                }

                entities.sp_UserReg(regId, userObj.Name, userObj.Age,userObj.Phone, userObj.Email,userObj.Address,userObj.UserQual,userObj.Experience,userObj.Skills,userObj.Photo,"Active");
                entities.sp_LoginInsert(regId, userObj.UserName, userObj.Password, "User");
                userObj.UserMsg = "Successfully Inserted";
                return View("InsertUser_Pageload", userObj);
            }
            return View("InsertUser_Pageload", userObj);
        }
    }
}