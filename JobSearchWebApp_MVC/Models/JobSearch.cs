using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobSearchWebApp_MVC.Models
{
    public class JobSearch
    {
        public int Job_id { get; set; }

        public int Company_id { get; set; }

        public string Job_Tittle { get; set; }

        public string Job_Skills { get; set; }

        public string Job_Experience { get; set; }

        public string Job_Location { get; set; }

        public string Job_Qual { get; set; }

        public DateTime Job_Startdate { get; set; }

        public DateTime Job_enddate { get; set; }

        public string Job_Status { get; set; }

        public List<JobSearch> selectjob { get; set; }

        public JobSearch()
        {
            selectjob = new List<JobSearch>();
        }
    }
}