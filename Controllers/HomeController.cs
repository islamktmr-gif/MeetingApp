using MeetingApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace MeetingApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            int saat = DateTime.Now.Hour;
            ViewBag.Mesaj = saat > 12 ? "İyi Günler" : "İyi Akşamlar";
            // ViewData["isim"] = "İslam";
            int KisiSayisi = Repository.Users.Where(u => u.WillAttend == true).Count();

            var Meetinginfo = new Meetinginfo()
            {
                Id = 1,
                Location = "Ankara",
                Date = DateTime.Now,
                NumberofPeople = KisiSayisi
            };
            return View(Meetinginfo);
        }
    }
}