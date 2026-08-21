using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepositoryPatternSherKhan.Models;
using RepositoryPatternSherKhan.Services.Implementation;
using RepositoryPatternSherKhan.Services.Interfaces;
using RepositoryPatternSherKhan.ViewModels;
using System.Threading.Tasks;

namespace RepositoryPatternSherKhan.Controllers
{
    [Authorize(Roles = "Admin")]
    public class IncomeController : Controller
    {
        IIncomeService service;
        ICategoryService category;

        public IncomeController(IIncomeService service, ICategoryService category)
        {
            this.service = service;
            this.category = category;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["income-active"] = "active";

            var incomes = await service.GetAllIncomeAsync();
            return View(incomes);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await category.GetAllCategoriesAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(IncomeVM incomeVM)
        {
            if (ModelState.IsValid)
            {
                Income income = new Income
                {
                    Title = incomeVM.Title,
                    Description = incomeVM.Description,
                    Amount = incomeVM.Amount,
                    Date = incomeVM.Date,
                    CategoryId = incomeVM.CategoryId
                };

                await service.AddIncomeAsync(income);

                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> Edit(int id)
        {
            var income = await service.GetIncomeByIdAsync(id);

            if (income == null)
            {
                return NotFound();
            }

            IncomeVM incomeVM = new IncomeVM
            {
                Id = income.Id,
                Title = income.Title,
                Description = income.Description,
                Amount = income.Amount,
                Date = income.Date,
                CategoryId = income.CategoryId
            };

            ViewBag.Categories = await category.GetAllCategoriesAsync();

            return View(incomeVM);
        }

        [HttpPost]
        public async Task<IActionResult> EditAsync(IncomeVM incomeVM)
        {
            if (ModelState.IsValid)
            {
                Income income = new Income
                {
                    Id = incomeVM.Id,
                    Title = incomeVM.Title,
                    Description = incomeVM.Description,
                    Amount = incomeVM.Amount,
                    Date = incomeVM.Date,
                    CategoryId = incomeVM.CategoryId
                };

                await service.UpdateIncomeAsync(income.Id, income);

                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> DeleteAsync(int id)
        {
            await service.DeleteIncomeAsync(id);
            return RedirectToAction("Index");
        }
    }
}