using Microsoft.AspNetCore.Mvc;
using Payroll.Api.Models.DTOs.Requests;
using Payroll.Api.Models.DTOs.Responses;
using Payroll.Api.Services.Interfaces;

namespace Payroll.Api.Controllers
{
    [ApiController]
    [Route("api/payroll")]
    public class PayrollController : ControllerBase
    {
        private readonly IPayrollService _payrollService;
        private readonly IPayslipPdfService _payslipPdfService;

        public PayrollController(IPayrollService payrollService, IPayslipPdfService payslipPdfService)
        {
            _payrollService = payrollService;
            _payslipPdfService = payslipPdfService;
        }

        // 1. Run monthly payroll
        [HttpPost("run")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> RunPayroll(
            [FromBody] RunPayrollRequestDto request)
        {
            var runId = await _payrollService.RunPayrollAsync(
                request.Month,
                request.Year);

            return CreatedAtAction(
            nameof(GetPayroll),
            new
            {
                month = request.Month,
                year = request.Year
            },
            new
            {
                message = "Payroll completed successfully.",
                runId,
                month = request.Month,
                year = request.Year
            });
        }

        // 2. Get payroll by month and year
        [HttpGet("{month:int}/{year:int}")]
        [ProducesResponseType(typeof(PayrollRunResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PayrollRunResponseDto>> GetPayroll(
            int month,
            int year,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var payroll = await _payrollService.GetPayrollByMonthYearAsync(
                month,
                year,
                pageNumber,
                pageSize);

            if (payroll is null)
            {
                return NotFound(new
                {
                    message = $"Payroll not found for {month}/{year}."
                });
            }

            return Ok(payroll);
        }

        // 3. Get individual employee payslip
        [HttpGet("{runId:long}/slip/{employeeId:long}")]
        [ProducesResponseType(typeof(PayslipResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PayslipResponseDto>> GetPayslip(
            long runId,
            long employeeId)
        {
            var payslip = await _payrollService.GetPayslipAsync(
                runId,
                employeeId);

            if (payslip is null)
            {
                return NotFound(new
                {
                    message = "Payslip not found for the requested employee and payroll run."
                });
            }

            return Ok(payslip);
        }

        [HttpGet("{runId:long}/slip/{employeeId:long}/pdf")]
        
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DownloadPayslipPdf(
            long runId,
            long employeeId)
        {
            var payslip = await _payrollService.GetPayslipAsync(
                runId,
                employeeId);

            if (payslip is null)
            {
                return NotFound(new
                {
                    message = "Payslip not found for the requested employee and payroll run."
                });
            }

            var pdfBytes = _payslipPdfService.GeneratePayslipPdf(payslip);

            var fileName = $"Payslip_{payslip.EmployeeCode}_{payslip.Month}_{payslip.Year}.pdf";

            return File(pdfBytes, "application/pdf", fileName);
        }

    }
}
