using CRUD.Data;
using Microsoft.AspNetCore.Mvc;

namespace CRUD.Controllers
{
    public class CategoriesController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();

        //to show all categories(Read data from DataBase)
        public ViewResult Index()
        {
            var categories = context.Categories.ToList();
            return View("Index", categories);
        }
         
        //get category details
        public ViewResult GetDetails(int id)
        {
            var category= context.Categories.Find(id);
            return View("Details",category);
        }

    }
}
