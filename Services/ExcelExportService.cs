using OfficeOpenXml;
using BillingApp.Models;
using System.IO;
using System.Collections.Generic;

namespace BillingApp.Services
{
    public class ExcelExportService
    {
        public static void ExportOrdersToExcel(IEnumerable<Order> orders, string filePath)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Orders");

            // Headers
            worksheet.Cells[1, 1].Value = "Order ID";
            worksheet.Cells[1, 2].Value = "Date";
            worksheet.Cells[1, 3].Value = "Customer";
            worksheet.Cells[1, 4].Value = "Total Amount";
            worksheet.Cells[1, 5].Value = "Tax";
            worksheet.Cells[1, 6].Value = "Grand Total";
            worksheet.Cells[1, 7].Value = "Payment Status";
            worksheet.Cells[1, 8].Value = "Paid Amount";

            // Style header
            using (var range = worksheet.Cells[1, 1, 1, 8])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            }

            // Data
            int row = 2;
            foreach (var order in orders)
            {
                worksheet.Cells[row, 1].Value = order.Id;
                worksheet.Cells[row, 2].Value = order.OrderDate.ToString("dd/MM/yyyy");
                worksheet.Cells[row, 3].Value = order.Customer?.Name ?? "";
                worksheet.Cells[row, 4].Value = order.TotalAmount;
                worksheet.Cells[row, 5].Value = order.TaxAmount;
                worksheet.Cells[row, 6].Value = order.GrandTotal;
                worksheet.Cells[row, 7].Value = order.PaymentStatus;
                worksheet.Cells[row, 8].Value = order.PaidAmount;
                row++;
            }

            // Auto-fit columns
            worksheet.Cells.AutoFitColumns();

            package.SaveAs(new FileInfo(filePath));
        }
    }
}
