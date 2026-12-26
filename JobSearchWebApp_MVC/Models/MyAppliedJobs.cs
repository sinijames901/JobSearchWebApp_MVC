using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobSearchWebApp_MVC.Models
{
    public class MyAppliedJobs
    {
        public int JobAppnId { get; set; }
        public int UserId { get; set; }
        public int CompanyId { get; set; }
        public int JobId { get; set; }
        public DateTime JobAppnDate { get; set; }
        public string Resume { get; set; }
        public string JobAppnStatus { get; set; }
    }
}