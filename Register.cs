using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Student_Project.Models
{
    public class Register
    {
        [Key]
   public int Sid {  get; set; }
        public string Sname { get; set; }
        public string Semail { get; set; }
        public string Spass { get; set; }
        public string Scpass { get; set; }
        
        public string Sphone {  get; set; }
        public string Sgender { get; set; }
        public string Scountry { get; set; }
        public string Sstate {  get; set; }
        public string Scity { get; set; }
       
    }
}