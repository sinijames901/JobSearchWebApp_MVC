using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobSearchWebApp_MVC.Models
{
    public class LoginCls
    {
        [Required(ErrorMessage = "Enter the User Name")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Enter the Password")]
        public string Password { get; set; }
        public string Msg { get; set; }
    }
}