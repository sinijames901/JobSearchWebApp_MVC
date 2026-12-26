using JobSearchWebApp_MVC.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace JobSearchWebApp_MVC.Controllers
{
    public class SearchController : Controller
    {
        JobSearchMVCAppEntities entities = new JobSearchMVCAppEntities();

        // GET: Search
        public ActionResult jobview_pageload()
        {
            UpdateJobStatus();

            JobSearch obj = getdata("");
            return View(obj);
        }

        public ActionResult searchjob_click(JobSearch clsobj)
        {
            string qry = "";

            if (!string.IsNullOrWhiteSpace(clsobj.Job_Experience))
                qry += " AND JobExp LIKE '%" + clsobj.Job_Experience + "%'";

            if (!string.IsNullOrWhiteSpace(clsobj.Job_Skills))
                qry += " AND JobSkills LIKE '%" + clsobj.Job_Skills + "%'";

            if (!string.IsNullOrWhiteSpace(clsobj.Job_Location))
                qry += " AND JobLocation LIKE '%" + clsobj.Job_Location + "%'";

            return View("jobview_pageload", getdata(qry));
        }

        private JobSearch getdata(string qry)
        {
            JobSearch obj = new JobSearch();
            obj.selectjob = new List<JobSearch>();

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings[
                    "importdataconnection"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_Jobsearches", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@qry", qry);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        JobSearch job = new JobSearch();

                        job.Job_id = Convert.ToInt32(dr["JobId"]);
                        job.Company_id = Convert.ToInt32(dr["CompId"]);
                        job.Job_Tittle = dr["JobTitle"].ToString();
                        job.Job_Skills = dr["JobSkills"].ToString();
                        job.Job_Experience = dr["JobExp"].ToString();
                        job.Job_Location = dr["JobLocation"].ToString();
                        job.Job_Qual = dr["JobQual"].ToString();

                        job.Job_Startdate = Convert.ToDateTime(dr["StartDate"]);
                        job.Job_enddate = Convert.ToDateTime(dr["EndDate"]);

                        job.Job_Status = dr["JobStatus"].ToString();

                        obj.selectjob.Add(job);
                    }
                }
            }

            return obj;
        }

        public ActionResult MyAppliedJobs()
        {
            List<MyAppliedJobs> jobs = new List<MyAppliedJobs>();

            if (Session["uid"] == null)
            {
                return RedirectToAction("Login", "Login");
            }

            int userId = Convert.ToInt32(Session["uid"]);

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings[
                    "importdataconnection"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_MyAppliedJobs", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        jobs.Add(new MyAppliedJobs
                        {
                            JobAppnId = Convert.ToInt32(dr["JobAppnId"]),
                            UserId = Convert.ToInt32(dr["UserId"]),
                            CompanyId = Convert.ToInt32(dr["CompanyId"]),
                            JobId = Convert.ToInt32(dr["JobId"]),

                            JobAppnDate = dr["JobAppnDate"] == DBNull.Value
                                ? DateTime.MinValue
                                : Convert.ToDateTime(dr["JobAppnDate"]),

                            Resume = dr["Resume"] == DBNull.Value
                                ? ""
                                : dr["Resume"].ToString(),

                            JobAppnStatus = dr["JobAppnStatus"] == DBNull.Value
                                ? ""
                                : dr["JobAppnStatus"].ToString()
                        });
                    }
                }
            }

            return View(jobs);
        }

        //public ActionResult MyAppliedJobs()
        //{
        //    //if (Session["uid"] == null)
        //    //{
        //    //    return RedirectToAction("Login", "Login");
        //    //}

        //    int userId = Convert.ToInt32(Session["uid"]);

        //    List<MyAppliedJobs> jobs = entities.sp_MyAppliedJobs(userId)
        //        .Select(x => new MyAppliedJobs
        //        {
        //            JobAppnId = x.JobAppnId,
        //            UserId = x.UserId,
        //            CompanyId = x.CompanyId,
        //            JobId = x.JobId,
        //            JobAppnDate = x.JobAppnDate,
        //            Resume = x.Resume ?? "",
        //            JobAppnStatus = x.JobAppnStatus ?? ""
        //        })
        //        .ToList();

        //    return View(jobs);
        //}



        public void UpdateJobStatus()
        {
            entities.sp_UpdateJobStatus();
        }
    }
}