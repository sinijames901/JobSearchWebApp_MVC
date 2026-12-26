using JobSearchWebApp_MVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace JobSearchWebApp_MVC.Controllers
{
    public class JobController : Controller
    {
        JobSearchMVCAppEntities entities = new JobSearchMVCAppEntities();

        // GET: Company
        public ActionResult InsertJob_Pageload()
        {
            int Company_id = Convert.ToInt32(Session["uid"]);
            ViewBag.Company_id = Company_id;

            return View();
        }

        public ActionResult InsertJob_Click(JobSearch job)
        {
            int Company_id = Convert.ToInt32(Session["uid"]);
            ViewBag.Company_id = Company_id;

            if (ModelState.IsValid)
            {
                entities.SP_InsertJob(
                    Company_id,
                    job.Job_Tittle,
                    job.Job_Skills,
                    job.Job_Experience,
                    job.Job_Location,
                    job.Job_Qual,
                    job.Job_Startdate,
                    job.Job_enddate,
                    "Active"
                );
                //return RedirectToAction("InsertJob_Pageload");
                return RedirectToAction("jobview_pageload", "Search");
            }
            return View("InsertJob_Pageload", job);
        }
    }
}