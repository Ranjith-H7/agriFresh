using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using BillingApp.Models;
using BillingApp.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace BillingApp.Services
{
    public class InvoiceService
    {
        public static void GenerateInvoice(Order order, string outputPath)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            // Load settings
            var settings = AppSettings.Load();

            using var context = new BillingDbContext();
            var orderWithDetails = context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefault(o => o.Id == order.Id);

            if (orderWithDetails == null)
                throw new Exception("Order not found");

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header()
                        .Row(row =>
                        {
                            row.RelativeColumn().Column(column =>
                            {
                                column.Item().Text(settings.BusinessName).FontSize(20).Bold();
                                column.Item().Text(settings.BusinessAddress).FontSize(10);
                                column.Item().Text($"Phone: {settings.BusinessPhone}").FontSize(10);
                                column.Item().Text($"Email: {settings.BusinessEmail}").FontSize(10);
                                if (!string.IsNullOrEmpty(settings.GSTNumber))
                                    column.Item().Text(settings.GSTNumber).FontSize(10);
                            });

                            row.ConstantColumn(100).AlignRight().Text($"{settings.InvoicePrefix} #{order.Id}")
                                .FontSize(16).Bold();
                        });

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(column =>
                        {
                            column.Spacing(20);

                            // Customer Info
                            column.Item().Row(row =>
                            {
                                row.RelativeColumn().Column(c =>
                                {
                                    c.Item().Text("Bill To:").Bold();
                                    c.Item().Text(orderWithDetails.Customer.Name);
                                    if (!string.IsNullOrEmpty(orderWithDetails.Customer.Address))
                                        c.Item().Text(orderWithDetails.Customer.Address);
                                    if (!string.IsNullOrEmpty(orderWithDetails.Customer.Location))
                                        c.Item().Text(orderWithDetails.Customer.Location);
                                    if (!string.IsNullOrEmpty(orderWithDetails.Customer.Phone))
                                        c.Item().Text($"Phone: {orderWithDetails.Customer.Phone}");
                                });

                                row.RelativeColumn().Column(c =>
                                {
                                    c.Item().AlignRight().Text($"Date: {orderWithDetails.OrderDate:dd/MM/yyyy}").Bold();
                                    c.Item().AlignRight().Text($"Status: {orderWithDetails.PaymentStatus}").Bold();
                                });
                            });

                            column.Item().LineHorizontal(1).LineColor(Colors.Grey.Medium);

                            // Items Table
                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(3);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                });

                                // Header
                                table.Header(header =>
                                {
                                    header.Cell().Element(CellStyle).Text("Item").Bold();
                                    header.Cell().Element(CellStyle).AlignRight().Text("Quantity").Bold();
                                    header.Cell().Element(CellStyle).AlignRight().Text("Unit Price").Bold();
                                    header.Cell().Element(CellStyle).AlignRight().Text("Tax").Bold();
                                    header.Cell().Element(CellStyle).AlignRight().Text("Total").Bold();

                                    static IContainer CellStyle(IContainer container)
                                    {
                                        return container
                                            .BorderBottom(1)
                                            .BorderColor(Colors.Grey.Medium)
                                            .PaddingVertical(5)
                                            .PaddingHorizontal(5);
                                    }
                                });

                                // Items
                                foreach (var detail in orderWithDetails.OrderDetails)
                                {
                                    table.Cell().Element(CellStyle).Text($"{detail.Product.Name} ({detail.Product.Unit})");
                                    table.Cell().Element(CellStyle).AlignRight().Text(detail.Quantity.ToString("0.00"));
                                    table.Cell().Element(CellStyle).AlignRight().Text($"₹{detail.UnitPrice:0.00}");
                                    table.Cell().Element(CellStyle).AlignRight().Text($"₹{(detail.TotalPrice * 0.18m):0.00}");
                                    table.Cell().Element(CellStyle).AlignRight().Text($"₹{detail.TotalPrice:0.00}");

                                    static IContainer CellStyle(IContainer container)
                                    {
                                        return container
                                            .BorderBottom(1)
                                            .BorderColor(Colors.Grey.Lighten2)
                                            .PaddingVertical(5)
                                            .PaddingHorizontal(5);
                                    }
                                }
                            });

                            column.Item().LineHorizontal(1).LineColor(Colors.Grey.Medium);

                            // Totals
                            column.Item().AlignRight().Column(c =>
                            {
                                c.Item().Row(row =>
                                {
                                    row.RelativeColumn().Text("Subtotal:");
                                    row.ConstantColumn(100).AlignRight().Text($"₹{orderWithDetails.TotalAmount:0.00}");
                                });
                                c.Item().Row(row =>
                                {
                                    row.RelativeColumn().Text("Tax (18%):");
                                    row.ConstantColumn(100).AlignRight().Text($"₹{orderWithDetails.TaxAmount:0.00}");
                                });
                                c.Item().Row(row =>
                                {
                                    row.RelativeColumn().Text("Grand Total:").Bold().FontSize(12);
                                    row.ConstantColumn(100).AlignRight().Text($"₹{orderWithDetails.GrandTotal:0.00}").Bold().FontSize(12);
                                });
                                if (orderWithDetails.PaidAmount > 0)
                                {
                                    c.Item().Row(row =>
                                    {
                                        row.RelativeColumn().Text("Paid Amount:");
                                        row.ConstantColumn(100).AlignRight().Text($"₹{orderWithDetails.PaidAmount:0.00}");
                                    });
                                    c.Item().Row(row =>
                                    {
                                        row.RelativeColumn().Text("Balance Due:").Bold();
                                        row.ConstantColumn(100).AlignRight().Text($"₹{(orderWithDetails.GrandTotal - orderWithDetails.PaidAmount):0.00}").Bold();
                                    });
                                }
                            });
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.DefaultTextStyle(x => x.FontSize(10).FontColor(Colors.Grey.Medium));
                            text.Span(settings.FooterMessage);
                        });
                });
            })
            .GeneratePdf(outputPath);
        }
    }
}
