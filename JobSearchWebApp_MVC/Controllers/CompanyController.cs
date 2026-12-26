using JobSearchWebApp_MVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace JobSearchWebApp_MVC.Controllers
{
    public class CompanyController : Controller
    {
        JobSearchMVCAppEntities entities = new JobSearchMVCAppEntities();
        // GET: Company
        public ActionResult InsertCompany_Pageload()
        {
            return View();
        }


        public ActionResult InsertCompany_Click(CompanyInsert company)
        {
            if (ModelState.IsValid)
            {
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


                //get
                entities.sp_CompanyReg(regId, company.CompanyName, company.CompanyEmail, company.CompanyPhone, company.CompanyAddress);
                entities.sp_LoginInsert(regId, company.UserName, company.Password, "Company");
                company.CompanyMsg = "Successfully Inserted";
                return View("InsertCompany_Pageload", company);
            }
            return View("InsertCompany_Pageload", company);
        }

       
    }
}