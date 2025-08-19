using System.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_ViewDZ.Models;
using MVC_ViewDZ.Services;

namespace MVC_ViewDZ.Controllers
{
    public class HomeController : Controller
    {
        private RandomArrayService _randomArrayService;

        public HomeController(RandomArrayService randomArrayService)
        {
            _randomArrayService = randomArrayService;
        }

        [ViewData]
        public User SecondUser { get; set; }
        public IActionResult Index()
        {
            //1.
            var FirstUser = new User
            {
                Name = "Jane Smith",
                Age = 25
            };
            ViewData["FirstUser"] = FirstUser;

            //2.
            SecondUser = new User
            {
                Name = "John Doe",
                Age = 30
            };

            //3.
            var ThirdUser = new User
            {
                Name = "Alice Johnson",
                Age = 28
            };
            ViewBag.ThirdUser = ThirdUser;

            //4.
            var FourthUser = new User
            {
                Name = "Bob Brown",
                Age = 35
            };

            return View(model: FourthUser);
        }

        public IActionResult Calculation()
        {
            var arr1 = _randomArrayService.GetRandomArray();
            ViewData ["arr1"] = arr1;

            ViewBag.arr2 = _randomArrayService.GetRandomArray();

            var arr3 = _randomArrayService.GetRandomArray();

            return View(model:arr3);
        }


    }
}
