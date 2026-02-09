using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using MeetingApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace MeetingApp.Controllers
{
    public class MeetingController : Controller
    {

        [HttpGet]
        public IActionResult Aplay()
        {
            return View();
        }
        [HttpGet]
        public IActionResult List()
        {
            return View(Repository.Users);
        }
        [HttpPost]
        public IActionResult Aplay(Userinfo model)
        {
            if (ModelState.IsValid)
            {
                Repository.AddUser(model);
                ViewBag.KisiSayisi = Repository.Users.Where(u => u.WillAttend == true).Count();
                return View("Thanks", model);
            }
            else
            {
                return View(model);
            }
        }
        public IActionResult Details(int id)
        {
            var user = Repository.GetUserById(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
            //return View(Repository.getUserById(id));
        }

    }
}