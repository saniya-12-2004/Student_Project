using Student_Project.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Student_Project.Controllers
{
    public class RegistrationController : Controller
    {
        RegisterDbContext rb = new RegisterDbContext();
        private int message;

        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Register(Register r)
        {
            rb.Registers.Add(r);
            rb.SaveChanges();
            TempData["message"] = "Registered Successfully";
            return RedirectToAction("View_Students");
        }
        public ActionResult View_Students()
        {
            var a = rb.Registers.ToList();

            return View(a);
        }
        public ActionResult Delete(int id)
        {
            var b = rb.Registers.Find(id);
            rb.Registers.Remove(b);
            rb.SaveChanges();
            return RedirectToAction("View_Students");
        }
        public ActionResult Edit(int id)
        {
            var c = rb.Registers.Find(id);

            return View(c);
        }
        [HttpPost]
        public ActionResult Edit(Register r1)
        {
            var d = rb.Registers.Find(r1.Sid);
            d.Sname = r1.Sname;
            d.Semail = r1.Semail;
            d.Spass = r1.Spass;
            d.Scpass = r1.Scpass;
            d.Sphone = r1.Sphone;
            d.Sgender = r1.Sgender;
            d.Scountry = r1.Scountry;
            d.Sstate = r1.Sstate;
            d.Scity = r1.Scity;
            rb.Registers.AddOrUpdate(d);

            rb.SaveChanges();
            return RedirectToAction("View_Students");
        }
    }
}