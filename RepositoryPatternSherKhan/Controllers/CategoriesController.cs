using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepositoryPatternSherKhan.Models;
using RepositoryPatternSherKhan.Services.Interfaces;
using RepositoryPatternSherKhan.ViewModels;
using System.Threading.Tasks;

namespace RepositoryPatternSherKhan.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        ICategoryService service;
        ILogger<CategoriesController> logger;

        public CategoriesController(ICategoryService service, ILogger<CategoriesController> logger)
        {
            this.service = service;
            this.logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            logger.LogInformation("Category page accessed.");

            ViewData["category-active"] = "active";

            var categories = await service.GetAllCategoriesAsync();
            return View(categories);
        }

        public async Task<IActionResult> Create()
        {
            logger.LogInformation("Create category page accessed.");
            ViewBag.Number = await service.GetNextCategoryNumber();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Category category)
        {
            if (ModelState.IsValid)
            {
                logger.LogInformation("New Category saved.");

                await service.AddCategoryAsync(category);

                return RedirectToAction("Index");
            }
            return View();

            throw new Exception("Something went wrong.");
        }

        public async Task<IActionResult> Edit(int id)
        {
            logger.LogInformation("Edit category page accessed.");

            var category = await service.GetCategoryByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                logger.LogInformation("category updated.");

                await service.UpdateCategoryAsync(category.Id, category);

                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> Delete(int id)
        {
            logger.LogInformation("Category deleted.");

            await service.DeleteCategoryAsync(id);
            return RedirectToAction("Index");
        }
    }
}
