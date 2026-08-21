using Microsoft.AspNetCore.Mvc;
using RepositoryPatternSherKhan.Models;
using RepositoryPatternSherKhan.Services.Interfaces;
using RepositoryPatternSherKhan.ViewModels;

namespace RepositoryPatternSherKhan.Controllers
{
    public class BankController : Controller
    {
        IBankService service;

        public BankController(IBankService service)
        {
            this.service = service;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(List<AddBankVM> addBankVM)
        {
            foreach (var item in addBankVM)
            {
                var bank = new Bank
                {
                    BankName = item.BankName,
                    AccountNumber = item.AccountNumber,
                };

                await service.AddBankAsync(bank);
            }

            return RedirectToAction("Index");
        }
    }
}
