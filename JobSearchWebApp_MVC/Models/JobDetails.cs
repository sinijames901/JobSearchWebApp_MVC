using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobSearchWebApp_MVC.Models
{
    public class JobDetails
    {
        public int Company_idFK { get; set; }

        public string Job_Tittle { get; set; }

        public string Job_Qual { get; set; }

        public string jobtype_name { get; set; }

        public string Job_Experience { get; set; }

        public string Job_Skills { get; set; }

        public DateTime Job_startdate { get; set; }

        public DateTime Job_enddate { get; set; }

        public string Job_Location { get; set; }

        public string Job_Status { get; set; }

    }
}