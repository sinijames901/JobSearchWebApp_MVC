using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobSearchWebApp_MVC.Models
{
    public class UserInsert
    {
        [Required(ErrorMessage = "Enter the Name")]
        public string Name { set; get; }
        [Range(18, 50, ErrorMessage = "Enter the Name")]
        public int Age { set; get; }

        [Required(ErrorMessage = "Enter the Phone")]
        [RegularExpression(@"^(\d{10})$", ErrorMessage = "Enter valid Member")]
        public string Phone { set; get; }

        [Required(ErrorMessage = "Enter the valid Email")]
        public string Email { set; get; }
        [Required(ErrorMessage = "Enter the Address")]
        public string Address { set; get; }

        [Required(ErrorMessage = "Enter Qualification")]
        public string UserQual { get; set; }

        [Required(ErrorMessage = "Enter Experience")]
        [Range(0, 50, ErrorMessage = "Enter valid Experience")]
        public int Experience { get; set; }

        [Required(ErrorMessage = "Enter Skills")]
        public string Skills { get; set; }
        public string Photo { set; get; }

        public string UserName { set; get; }
        public string Password { set; get; }
        [Compare("Password", ErrorMessage = "Password Mismatch")]
        public string CPassword { set; get; }
        public string UserMsg { set; get; }
    }
}