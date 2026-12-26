using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobSearchWebApp_MVC.Models
{
    public class Applicationcls
    {
        public int User_id { get; set; }

        public int Company_id { get; set; }

        public int Job_id { get; set; }

        public string Resume { get; set; }

        public DateTime App_Date { get; set; }

        public List<JobDetails> selectjobdetails { get; set; }

        public Applicationcls()
        {
            selectjobdetails = new List<JobDetails>();
        }
    }
}