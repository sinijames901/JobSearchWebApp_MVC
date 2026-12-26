using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobSearchWebApp_MVC.Models
{
    public class CompanyInsert
    {
        [Required(ErrorMessage = "Enter the Name")]
        public string CompanyName { set; get; }

        [Required(ErrorMessage = "Enter the valid Email")]
        public string CompanyEmail { set; get; }
       
        [Required(ErrorMessage = "Enter the Phone")]
        [RegularExpression(@"^(\d{10})$", ErrorMessage = "Enter valid Member")]
        public string CompanyPhone { set; get; }

        [Required(ErrorMessage = "Enter the Address")]
        public string CompanyAddress { set; get; }

        public string UserName { set; get; }
        public string Password { set; get; }
        [Compare("Password", ErrorMessage = "Password Mismatch")]
        public string CPassword { set; get; }
        public string CompanyMsg { set; get; }
    }
}