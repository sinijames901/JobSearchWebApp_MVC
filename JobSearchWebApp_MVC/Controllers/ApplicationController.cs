using JobSearchWebApp_MVC.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity.Core.Objects;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace JobSearchWebApp_MVC.Controllers
{
    public class ApplicationController : Controller
    {
        JobSearchMVCAppEntities dbobj = new JobSearchMVCAppEntities();
        public ActionResult Application_load(int jid, int cid)
        {
            TempData["cid"] = cid;
            Session["jid"] = jid;
            TempData["jid"] = jid;

            ObjectParameter op = new ObjectParameter("status", typeof(int));

            int userid = Convert.ToInt32(Session["uid"]);
            int jobids = Convert.ToInt32(Session["jid"]);

            dbobj.SP_CountUserAppliedJobWithID(userid, jobids, op);

            int countapply = Convert.ToInt32(op.Value);

            if (countapply == 1)
            {
                ViewBag.isapplied = countapply;
            }

            return View(getdata());
        }


        public ActionResult Application_click(HttpPostedFileBase file, Applicationcls clsobj)
        {
            if (ModelState.IsValid)
            {
                if (file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);

                    var s = Server.MapPath("~/ApplicationResume");

                    string pa = Path.Combine(s, fname);

                    file.SaveAs(pa);

                    var fullpath = Path.Combine("~/ApplicationResume", fname);

                    clsobj.Resume = fullpath;
                }

                DateTime currentDate = DateTime.Today;

                clsobj.App_Date = currentDate;

                clsobj.User_id = Convert.ToInt32(Session["uid"]);

                clsobj.Company_id = Convert.ToInt32(TempData["cid"]);

                int jobid = Convert.ToInt32(Session["jid"]);

                dbobj.SP_PostApplication(
                    clsobj.User_id,
                    clsobj.Company_id,
                    jobid,
                    clsobj.Resume,
                    clsobj.App_Date,
                    "apply"
                );

                return RedirectToAction("jobview_pageload", "Search");
            }
            else
            {
                return View("Application_load", clsobj);
            }
        }


        //private Applicationcls getdata()
        //{
        //    Applicationcls joblist = new Applicationcls();
        //    joblist.selectjobdetails = new List<JobDetails>();

        //    using (SqlConnection con = new SqlConnection(
        //        ConfigurationManager.ConnectionStrings["importdataconnection"].ConnectionString))
        //    {
        //        SqlCommand cmd = new SqlCommand("SP_GetJobDatawithID", con);
        //        cmd.CommandType = CommandType.StoredProcedure;

        //        cmd.Parameters.AddWithValue("@jobid", TempData["jid"]);

        //        con.Open();

        //        SqlDataReader dr = cmd.ExecuteReader();

        //        while (dr.Read())
        //        {
        //            JobDetails jobcls = new JobDetails();

        //            jobcls.JobAppnId = Convert.ToInt32(dr["JobAppnId"]);
        //            jobcls.UserId = Convert.ToInt32(dr["UserId"]);
        //            jobcls.CompanyId = Convert.ToInt32(dr["CompanyId"]);
        //            jobcls.JobId = Convert.ToInt32(dr["JobId"]);
        //            jobcls.JobAppnDate = Convert.ToDateTime(dr["JobAppnDate"]);
        //            jobcls.Resume = dr["Resume"].ToString();
        //            jobcls.JobAppnStatus = dr["JobAppnStatus"].ToString();

        //            joblist.selectjobdetails.Add(jobcls);
        //        }
        //    }

        //    return joblist;
        //}

        private Applicationcls getdata()
        {
            using (var con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["importdataconnection"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_GetJobDatawithID", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@jobid", TempData["jid"]);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                var joblist = new Applicationcls();

                while (dr.Read())
                {
                    var jobcls = new JobDetails();

                    jobcls.Company_idFK = Convert.ToInt32(dr["CompId"].ToString());
                    jobcls.Job_Tittle = dr["JobTitle"].ToString();
                    jobcls.Job_Qual = dr["JobQual"].ToString();
                    jobcls.Job_Experience = dr["JobExp"].ToString();
                    jobcls.Job_Skills = dr["JobSkills"].ToString();
                    jobcls.Job_enddate = Convert.ToDateTime(dr["EndDate"].ToString());
                    jobcls.Job_startdate = Convert.ToDateTime(dr["StartDate"].ToString());
                    jobcls.Job_Location = dr["JobLocation"].ToString();
                    jobcls.Job_Status = dr["JobStatus"].ToString();

                    joblist.selectjobdetails.Add(jobcls);
                }

                con.Close();
                return joblist;
            }
        }
    }
}