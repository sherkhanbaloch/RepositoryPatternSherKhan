using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RepositoryPatternSherKhan.Models;
using RepositoryPatternSherKhan.Services.Implementation;
using RepositoryPatternSherKhan.Services.Interfaces;
using System.Diagnostics;


namespace RepositoryPatternSherKhan.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        IDashboardService service;

        public DashboardController(IDashboardService service)
        {
            this.service = service;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["dashboard-active"] = "active";

            var dashboardData = await service.DashboardData();
            return View(dashboardData);
        }
    }
}
