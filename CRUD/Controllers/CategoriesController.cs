using CRUD.Data;
using CRUD.Models;
using Microsoft.AspNetCore.Mvc;

namespace CRUD.Controllers
{
    public class CategoriesController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();

        //to show all categories(Read data from DataBase)
        public IActionResult Index()
        {
            var categories = context.Categories.ToList();
            return View("Index", categories);
        }
         
        //get category details
        public IActionResult GetDetails(int id)
        {
            var category= context.Categories.Find(id);
            return View("Details",category);
        }
        //Create a New Category
        public IActionResult Create()
        {
            return View("Create", new Category());
        }

        public IActionResult AddCategory(Category category)
        {
            if (ModelState.IsValid)
            {
                context.Categories.Add(category);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Create", category);

        }

        //delete category
        public IActionResult DeleteCategory(int id)
        {
            var category= context.Categories.Find(id);
            context.Categories.Remove(category);
            context.SaveChanges();
            return RedirectToAction("Index");
        }

        //Update Category Info
        public IActionResult Edit(int id) {
           var category = context.Categories.Find(id);
           return View("Edit",category);
        }

        public IActionResult UpdateCategory(Category category) {
            if (ModelState.IsValid) {
                var categoryFromDataBase= context.Categories.Find(category.Id);
                categoryFromDataBase.Name= category.Name;
                categoryFromDataBase.Description=category.Description;
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Edit", category);
        }
    }
}
