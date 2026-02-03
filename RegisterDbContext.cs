using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Student_Project.Models
{
    public class RegisterDbContext : DbContext
    {
        public DbSet<Register> Registers { get; set; }   
        
    }
}