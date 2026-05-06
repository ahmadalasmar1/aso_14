using class1.Data;
using class1.Models;
using Microsoft.AspNetCore.Mvc;

namespace class1.Controllers
{
    public class UsersController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        public ViewResult Index()
        {
            var userss = context.users.ToList();
            return View("Index",userss);
        }

        public ViewResult Create() 
        {
            return (View("Create"));
        }

        public ViewResult Store(User request)
        {
            context.users.Add(request);
            context.SaveChanges();
           return View("Create");

        }


    }
}
