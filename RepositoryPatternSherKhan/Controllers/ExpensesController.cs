using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepositoryPatternSherKhan.Models;
using RepositoryPatternSherKhan.Services.Interfaces;
using RepositoryPatternSherKhan.ViewModels;

namespace RepositoryPatternSherKhan.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ExpensesController : Controller
    {
        IExpenseService service;
        ICategoryService category;

        public ExpensesController(IExpenseService service, ICategoryService category)
        {
            this.service = service;
            this.category = category;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["expense-active"] = "active";

            var expenses = await service.GetAllExpensesAsync();
            return View(expenses);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await category.GetAllCategoriesAsync();
            return View();
        }

        [HttpPost]
        public IActionResult Create(ExpenseVM expenseVM)
        {
            if (ModelState.IsValid)
            {
                Expense expense = new Expense
                {
                    Title = expenseVM.Title,
                    Description = expenseVM.Description,
                    Amount = expenseVM.Amount,
                    Date = expenseVM.Date,
                    CategoryId = expenseVM.CategoryId
                };

                service.AddExpenseAsync(expense);

                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> Edit(int id)
        {
            var expense = await service.GetExpenseByIdAsync(id);

            if (expense == null)
            {
                return NotFound();
            }

            ExpenseVM expenseVM = new ExpenseVM
            {
                Id = expense.Id,
                Title = expense.Title,
                Description = expense.Description,
                Amount = expense.Amount,
                Date = expense.Date,
                CategoryId = expense.CategoryId
            };

            ViewBag.Categories = await category.GetAllCategoriesAsync();

            return View(expenseVM);
        }

        [HttpPost]
        public IActionResult Edit(ExpenseVM expenseVM)
        {
            if (ModelState.IsValid)
            {
                Expense expense = new Expense
                {
                    Id = expenseVM.Id,
                    Title = expenseVM.Title,
                    Description = expenseVM.Description,
                    Amount = expenseVM.Amount,
                    Date = expenseVM.Date,
                    CategoryId = expenseVM.CategoryId
                };

                service.UpdateExpenseAsync(expense.Id, expense);

                return RedirectToAction("Index");
            }
            return View();
        }

        public IActionResult Delete(int id)
        {
            service.DeleteExpenseAsync(id);
            return RedirectToAction("Index");
        }
    }
}
