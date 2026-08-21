using Microsoft.AspNetCore.Mvc;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RepositoryPatternSherKhan.Services.Interfaces;
using RepositoryPatternSherKhan.ViewModels;
using RepositoryPatternSherKhan.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace RepositoryPatternSherKhan.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {

        IReportsService service;

        public ReportsController(IReportsService service)
        {
            this.service = service;
        }

        public IActionResult BalanceSheet()
        {
            ViewData["reports-active"] = "active";

            ViewBag.BalanceSheetData = new List<BalanceSheetDTO>();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> BalanceSheet(BalanceSheetVM balanceSheetVM)
        {
            ViewBag.BalanceSheetData = await service.BalanceSheetData(balanceSheetVM.FromDate, balanceSheetVM.ToDate);
            return View();
        }

        public IActionResult PrintBalanceSheet(BalanceSheetVM balanceSheetVM)
        {
            var balanceSheetData = service.BalanceSheetData(balanceSheetVM.FromDate, balanceSheetVM.ToDate);

            QuestPDF.Settings.License = LicenseType.Evaluation;

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header()
                        .Text("SK - Financial Tracker")
                        .SemiBold().FontSize(26).FontColor(Colors.Black).AlignCenter();

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                       .Table(table =>
                       {
                           table.ColumnsDefinition(columns =>
                           {
                               columns.RelativeColumn();
                               columns.RelativeColumn();
                               columns.RelativeColumn();
                               columns.RelativeColumn();
                               columns.RelativeColumn();
                               columns.RelativeColumn();
                           });

                           table.Header(header =>
                           {
                               header.Cell().BorderBottom(2).Padding(8).Text("Date");
                               header.Cell().BorderBottom(2).Padding(8).Text("Title");
                               header.Cell().BorderBottom(2).Padding(8).Text("Description");
                               header.Cell().BorderBottom(2).Padding(8).Text("Income");
                               header.Cell().BorderBottom(2).Padding(8).Text("Expense");
                               header.Cell().BorderBottom(2).Padding(8).AlignRight().Text("Balance");
                           });

                           foreach (var item in balanceSheetData.Result)
                           {
                               table.Cell().Padding(8).Text(item.Date.ToString("dd-MM-yyyy"));
                               table.Cell().Padding(8).Text(item.Title);
                               table.Cell().Padding(8).Text(item.Description);
                               table.Cell().Padding(8).Text(item.Income.ToString());
                               table.Cell().Padding(8).Text(item.Expense.ToString());
                               table.Cell().Padding(8).AlignRight().Text(item.Balance.ToString());
                           }
                       });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Page ");
                            x.CurrentPageNumber();
                        });
                });
            })
            .GeneratePdf($"ReportsPDF/BalanceSheet_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");

            return RedirectToAction("BalanceSheet");
        }
    }
}
