using Microsoft.AspNetCore.Mvc;
using System.Runtime.ExceptionServices;

namespace FoodDeliveryApp.Controllers
{
    //we are cslling this method by custom route in progrsm.cs file
    //order-food
    public class RestaurentController : Controller
    {
        public IActionResult Menu()
        {
            return Content("Restaurant Menu Page");
        }
        [Route("details/{id}")] // this how attribute routing is implemented 
       
        public IActionResult Details(int id)
        {
            return Content("Restaurant Details ID: " + id);
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
