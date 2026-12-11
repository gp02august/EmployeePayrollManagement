using Payroll.Api.Models.DTOs.Responses;
using Payroll.Api.Services.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace Payroll.Api.Services.Implementations
{
    public class PayslipPdfService : IPayslipPdfService
    {
        public byte[] GeneratePayslipPdf(PayslipResponseDto payslip)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header()
                        .Column(column =>
                        {
                            column.Item()
                                .Text("EMPLOYEE PAYSLIP")
                                .FontSize(22)
                                .Bold()
                                .AlignCenter();

                            column.Item()
                                .PaddingTop(5)
                                .Text($"Payroll: {CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(payslip.Month)} {payslip.Year}")
                                .FontSize(13)
                                .AlignCenter();
                        });

                    page.Content()
                        .PaddingVertical(25)
                        .Column(column =>
                        {
                            column.Spacing(12);

                            column.Item().Text($"Employee Name: {payslip.EmployeeName}");
                            column.Item().Text($"Employee Code: {payslip.EmployeeCode}");
                            column.Item().Text($"Department: {payslip.DepartmentName}");

                            column.Item()
                                .PaddingTop(10)
                                .Text("Attendance Details")
                                .Bold()
                                .FontSize(14);

                            column.Item().Text($"Working Days: {payslip.WorkingDays}");
                            column.Item().Text($"Days Present: {payslip.DaysPresent}");

                            column.Item()
                                .PaddingTop(10)
                                .Text("Salary Details")
                                .Bold()
                                .FontSize(14);

                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(3);
                                    columns.RelativeColumn(2);
                                });

                                void AddRow(string label, string value)
                                {
                                    table.Cell()
                                        .Padding(8)
                                        .BorderBottom(1)
                                        .BorderColor(Colors.Grey.Lighten2)
                                        .Text(label);

                                    table.Cell()
                                        .Padding(8)
                                        .BorderBottom(1)
                                        .BorderColor(Colors.Grey.Lighten2)
                                        .AlignRight()
                                        .Text(value);
                                }

                                AddRow("Basic Salary", payslip.BasicSalary.ToString("C", CultureInfo.GetCultureInfo("en-IN")));
                                AddRow("Gross Pay", payslip.GrossPay.ToString("C", CultureInfo.GetCultureInfo("en-IN")));
                                AddRow("PF Deduction", payslip.PfDeduction.ToString("C", CultureInfo.GetCultureInfo("en-IN")));
                                AddRow("Professional Tax", payslip.ProfessionalTax.ToString("C", CultureInfo.GetCultureInfo("en-IN")));
                                AddRow("Net Pay", payslip.NetPay.ToString("C", CultureInfo.GetCultureInfo("en-IN")));
                            });

                            column.Item()
                                .PaddingTop(20)
                                .Text($"Payroll Finalized At: {payslip.FinalizedAt?.ToString("dd MMM yyyy HH:mm", CultureInfo.InvariantCulture) ?? "N/A"}");
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text("This is a computer-generated payslip.")
                        .FontSize(9)
                        .FontColor(Colors.Grey.Darken1);
                });
            }).GeneratePdf();
        }
    }
}
