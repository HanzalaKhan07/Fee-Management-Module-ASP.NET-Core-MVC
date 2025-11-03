using Microsoft.AspNetCore.Mvc;
using FeeManage.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FeeManage.Controllers
{
    public class StudentsController : Controller
    {
        // static dummy data (adjust or expand as needed)
        private static readonly List<Student> Students = new List<Student>
        {
            new Student { Id = 1, Name = "Hanzala Khan", FeeAmount = 5000, SubmissionDate = new DateTime(2025, 10, 1) },
            new Student { Id = 2, Name = "Bilal Khan", FeeAmount = 5500, SubmissionDate = new DateTime(2025, 10, 2) },
            new Student { Id = 3, Name = "Junaid Khan", FeeAmount = 5000, SubmissionDate = new DateTime(2025, 10, 3) },
            new Student { Id = 4, Name = "Shaukat Ullah", FeeAmount = 6000, SubmissionDate = new DateTime(2025, 10, 4) },
            new Student { Id = 5, Name = "Zainab Shah", FeeAmount = 5000, SubmissionDate = new DateTime(2025, 10, 5) },
            new Student { Id = 6, Name = "Ayesha Khan", FeeAmount = 5300, SubmissionDate = new DateTime(2025, 10, 6) },
            new Student { Id = 7, Name = "Sami Ullah", FeeAmount = 5200, SubmissionDate = new DateTime(2025, 10, 7) },
            new Student { Id = 8, Name = "Hamza Khan", FeeAmount = 4900, SubmissionDate = new DateTime(2025, 10, 8) },
            new Student { Id = 9, Name = "Asif Khan", FeeAmount = 5100, SubmissionDate = new DateTime(2025, 10, 9) },
            new Student { Id = 10, Name = "Noman Ali", FeeAmount = 5300, SubmissionDate = new DateTime(2025, 10, 10) },
            new Student { Id = 11, Name = "Fatima Noor", FeeAmount = 5500, SubmissionDate = new DateTime(2025, 10, 11) },
            new Student { Id = 12, Name = "Zeeshan Khan", FeeAmount = 6000, SubmissionDate = new DateTime(2025, 10, 12) },
            new Student { Id = 13, Name = "Hassan Raza", FeeAmount = 5800, SubmissionDate = new DateTime(2025, 10, 13) },
            new Student { Id = 14, Name = "Ali Haider", FeeAmount = 5600, SubmissionDate = new DateTime(2025, 10, 14) },
            new Student { Id = 15, Name = "Sara Khan", FeeAmount = 5000, SubmissionDate = new DateTime(2025, 10, 15) },
            new Student { Id = 16, Name = "Usman Khan", FeeAmount = 4900, SubmissionDate = new DateTime(2025, 10, 16) },
            new Student { Id = 17, Name = "Imran Khan", FeeAmount = 5400, SubmissionDate = new DateTime(2025, 10, 17) },
            new Student { Id = 18, Name = "Adeel Ahmed", FeeAmount = 5700, SubmissionDate = new DateTime(2025, 10, 18) },
            new Student { Id = 19, Name = "Sana Ullah", FeeAmount = 5200, SubmissionDate = new DateTime(2025, 10, 19) },
            new Student { Id = 20, Name = "Rashid Khan", FeeAmount = 5100, SubmissionDate = new DateTime(2025, 10, 20) },
            new Student { Id = 21, Name = "Tariq Khan", FeeAmount = 5600, SubmissionDate = new DateTime(2025, 10, 21) },
            new Student { Id = 22, Name = "Yasir Khan", FeeAmount = 5800, SubmissionDate = new DateTime(2025, 10, 22) },
            new Student { Id = 23, Name = "Adnan Ali", FeeAmount = 5500, SubmissionDate = new DateTime(2025, 10, 23) },
            new Student { Id = 24, Name = "Hammad Khan", FeeAmount = 5000, SubmissionDate = new DateTime(2025, 10, 24) },
            new Student { Id = 25, Name = "Umar Farooq", FeeAmount = 5300, SubmissionDate = new DateTime(2025, 10, 25) }
        };

        // Index: search + pagination (unchanged)
        public IActionResult Index(string searchName, DateTime? fromDate, DateTime? toDate, int page = 1)
        {
            int pageSize = 10;
            var filtered = Students.AsQueryable();

            if (!string.IsNullOrEmpty(searchName))
                filtered = filtered.Where(s => s.Name.Contains(searchName, StringComparison.OrdinalIgnoreCase));

            if (fromDate.HasValue)
                filtered = filtered.Where(s => s.SubmissionDate.Date >= fromDate.Value.Date);

            if (toDate.HasValue)
                filtered = filtered.Where(s => s.SubmissionDate.Date <= toDate.Value.Date);

            int totalRecords = filtered.Count();
            var pagedData = filtered
                .OrderBy(s => s.SubmissionDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var totalFees = filtered.Sum(s => s.FeeAmount);

            ViewBag.TotalRecords = totalRecords;
            ViewBag.TotalFees = totalFees;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            return View(pagedData);
        }

        // GenerateReport: produce PDF for ALL if no filters; produce filtered list otherwise.
        [HttpGet]
        public IActionResult GenerateReport(string searchName, DateTime? fromDate, DateTime? toDate)
        {
            var filtered = Students.AsQueryable();

            // Apply name filter if provided
            if (!string.IsNullOrEmpty(searchName))
                filtered = filtered.Where(s => s.Name.Contains(searchName, StringComparison.OrdinalIgnoreCase));

            // Apply date filters if provided (any or both)
            if (fromDate.HasValue)
                filtered = filtered.Where(s => s.SubmissionDate.Date >= fromDate.Value.Date);

            if (toDate.HasValue)
                filtered = filtered.Where(s => s.SubmissionDate.Date <= toDate.Value.Date);

            var list = filtered.OrderBy(s => s.SubmissionDate).ToList();
            var totalFees = list.Sum(s => s.FeeAmount);

            // Build PDF — even if list is empty we render a small message inside the PDF
            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    // Header
                    page.Header().Column(col =>
                    {
                        col.Item().AlignCenter().Text("🏫 BEACONHOUSE SCHOOL SYSTEM").Bold().FontSize(16).FontColor(Colors.Blue.Medium);
                        string rangeText;
                        if (fromDate.HasValue || toDate.HasValue)
                        {
                            rangeText = $"Date Range: {(fromDate.HasValue ? fromDate.Value.ToString("dd/MM/yyyy") : "—")} to {(toDate.HasValue ? toDate.Value.ToString("dd/MM/yyyy") : "—")}";
                        }
                        else
                        {
                            rangeText = "Date Range: All Records";
                        }
                        col.Item().AlignCenter().Text(rangeText).FontSize(10).FontColor(Colors.Grey.Darken1);
                        col.Item().PaddingBottom(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                    });

                    // Content
                    page.Content().PaddingVertical(6).Column(col =>
                    {
                        if (list.Count == 0)
                        {
                            col.Item().AlignCenter().Padding(40).Text("No records found for the selected filters.")
                                .FontSize(12).FontColor(Colors.Grey.Darken1);
                        }
                        else
                        {
                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(40);
                                    columns.RelativeColumn(3);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Text("ID").Bold();
                                    header.Cell().Text("Student Name").Bold();
                                    header.Cell().Text("Fee (₨)").Bold();
                                    header.Cell().Text("Submission Date").Bold();
                                });

                                foreach (var s in list)
                                {
                                    table.Cell().Text(s.Id.ToString());
                                    table.Cell().Text(s.Name);
                                    table.Cell().Text($"₨{s.FeeAmount:N0}");
                                    table.Cell().Text(s.SubmissionDate.ToString("dd/MM/yyyy"));
                                }
                            });

                            col.Item().PaddingTop(8).AlignRight().Text($"Total Records: {list.Count}    |    Total Fees: ₨{totalFees:N0}")
                                .SemiBold();
                        }
                    });

                    // Footer
                    page.Footer().AlignCenter().Text($"Generated: {DateTime.Now:dd MMM yyyy HH:mm}").FontSize(9).FontColor(Colors.Grey.Medium);
                });
            });

            using var ms = new MemoryStream();
            pdf.GeneratePdf(ms);
            ms.Position = 0;

            // Filename includes date range if supplied
            string filename;
            if (fromDate.HasValue || toDate.HasValue)
            {
                var f = fromDate?.ToString("yyyyMMdd") ?? "start";
                var t = toDate?.ToString("yyyyMMdd") ?? "end";
                filename = $"FeeReport_{f}_{t}.pdf";
            }
            else
            {
                filename = "FeeReport_All.pdf";
            }

            return File(ms.ToArray(), "application/pdf", filename);
        }
    }
}
