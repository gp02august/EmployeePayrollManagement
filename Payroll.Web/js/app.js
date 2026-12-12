
const API_BASE_URL = "https://localhost:7078/api";

document.addEventListener("DOMContentLoaded", function () {
    loadEmployees();

    document
        .getElementById("payrollForm")
        .addEventListener("submit", runPayroll);

    document
        .getElementById("loadHistoryButton")
        .addEventListener("click", loadPayrollHistory);

    document
        .getElementById("viewPayslipButton")
        .addEventListener("click", loadPayslip);
});


// ==========================================
// 1. GET: Fetch all employees
// ==========================================

async function loadEmployees() {
    const employeeList = document.getElementById("employeeList");

    try {
        const response = await fetch(`${API_BASE_URL}/employees`);

        if (!response.ok) {
            throw new Error("Unable to fetch employees.");
        }

        const employees = await response.json();

        if (!employees || employees.length === 0) {
            employeeList.textContent = "No employees found.";
            return;
        }

        displayEmployees(employees);

    } catch (error) {
        console.error("Employee API Error:", error);

        employeeList.textContent =
            "Unable to load employees. Please check the backend API.";
    }
}


// Display employees
function displayEmployees(employees) {
    const employeeList = document.getElementById("employeeList");

    const table = document.createElement("table");
    table.className = "employee-table";
    table.style.width = "100%";
    table.style.borderCollapse = "collapse";

    const headings = [
        "Employee ID",
        "Employee Code",
        "Employee Name",
        "Department",
        "Basic Salary",
        "Hire Date"
    ];

    const headerRow = document.createElement("tr");

    headings.forEach(function (heading) {
        const th = document.createElement("th");
        th.textContent = heading;
        th.style.padding = "12px";
        th.style.backgroundColor = "#e2e8f0";
        th.style.textAlign = "left";
        headerRow.appendChild(th);
    });

    table.appendChild(headerRow);

    employees.forEach(function (employee) {
        const row = document.createElement("tr");

        const values = [
            employee.employeeId,
            employee.employeeCode,
            `${employee.firstName} ${employee.lastName}`,
            employee.departmentName,
            `₹${Number(employee.basicSalary).toLocaleString("en-IN")}`,
            employee.hireDate
        ];

        values.forEach(function (value, index) {
            const td = document.createElement("td");
            td.textContent = value ?? "-";
            td.dataset.label = headings[index];
            td.style.padding = "12px";
            td.style.borderBottom = "1px solid #e5e7eb";
            row.appendChild(td);
        });

        table.appendChild(row);
    });

    const tableScroll = document.createElement("div");
    tableScroll.className = "table-scroll";
    tableScroll.appendChild(table);

    employeeList.replaceChildren(tableScroll);
}


// ==========================================
// 2. POST: Run payroll
// ==========================================

async function runPayroll(event) {
    event.preventDefault();

    const month = Number(document.getElementById("month").value);
    const year = Number(document.getElementById("year").value);

    const message = document.getElementById("payrollMessage");

    const button = document.querySelector(
        "#payrollForm button[type='submit']"
    );

    if (!month || !year) {
        message.textContent = "Please select month and year.";
        return;
    }

    try {
        button.disabled = true;
        button.textContent = "Processing...";

        message.textContent = "Processing payroll...";

        const response = await fetch(`${API_BASE_URL}/payroll/run`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                month: month,
                year: year
            })
        });

        const result = await response.json();

        if (!response.ok) {
            throw new Error(
                result.detail ||
                result.title ||
                result.message ||
                "Payroll processing failed."
            );
        }

        message.style.color = "green";

        message.textContent =
            `${result.message} Payroll Run ID: ${result.runId}`;

    } catch (error) {
        console.error("Payroll API Error:", error);

        message.style.color = "red";
        message.textContent = error.message;

    } finally {
        button.disabled = false;
        button.textContent = "Run Payroll";
    }
}


// ==========================================
// 3. GET: Fetch payroll history
// ==========================================

async function loadPayrollHistory() {
    const month = Number(
        document.getElementById("historyMonth").value
    );

    const year = Number(
        document.getElementById("historyYear").value
    );

    const payrollList = document.getElementById("payrollList");

    if (!month || !year) {
        payrollList.textContent =
            "Please select month and enter year.";
        return;
    }

    try {
        payrollList.textContent = "Loading payroll history...";

        const response = await fetch(
            `${API_BASE_URL}/payroll/${month}/${year}?pageNumber=1&pageSize=10`
        );

        const result = await response.json();

        if (!response.ok) {
            throw new Error(
                result.detail ||
                result.title ||
                result.message ||
                "Unable to load payroll history."
            );
        }

        displayPayrollHistory(result);

    } catch (error) {
        console.error("Payroll History API Error:", error);
        payrollList.textContent = error.message;
    }
}


// Display payroll summary and employee salary details
function displayPayrollHistory(payroll) {
    const payrollList = document.getElementById("payrollList");

    const employees = payroll.employees.data;

    if (!employees || employees.length === 0) {
        payrollList.textContent =
            "No employee payroll records found.";
        return;
    }

    const summary = document.createElement("div");

    summary.innerHTML = `
        <h3>Payroll Summary</h3>
        <p><strong>Run ID:</strong> ${payroll.runId}</p>
        <p><strong>Month:</strong> ${payroll.month}</p>
        <p><strong>Year:</strong> ${payroll.year}</p>
        <p><strong>Status:</strong> ${payroll.status}</p>
        <p><strong>Total Employees:</strong> ${payroll.employees.totalRecords}</p>
    `;

    const table = document.createElement("table");
    table.className = "payroll-history-table";
    table.style.width = "100%";
    table.style.borderCollapse = "collapse";

    const headings = [
        "Employee ID",
        "Employee Name",
        "Basic Salary",
        "Working Days",
        "Days Present",
        "Gross Pay",
        "PF Deduction",
        "Professional Tax",
        "Net Pay"
    ];

    const headerRow = document.createElement("tr");

    headings.forEach(function (heading) {
        const th = document.createElement("th");
        th.textContent = heading;
        th.style.padding = "10px";
        th.style.backgroundColor = "#e2e8f0";
        th.style.textAlign = "left";
        headerRow.appendChild(th);
    });

    table.appendChild(headerRow);

    employees.forEach(function (employee) {
        const row = document.createElement("tr");

        const values = [
            employee.employeeId,
            employee.employeeName,
            formatCurrency(employee.basicSalary),
            employee.workingDays,
            employee.daysPresent,
            formatCurrency(employee.grossPay),
            formatCurrency(employee.pfDeduction),
            formatCurrency(employee.professionalTax),
            formatCurrency(employee.netPay)
        ];

        values.forEach(function (value) {
            const td = document.createElement("td");
            td.textContent = value ?? "-";
            td.style.padding = "10px";
            td.style.borderBottom = "1px solid #e5e7eb";
            row.appendChild(td);
        });

        table.appendChild(row);
    });

    const pagination = document.createElement("p");

    pagination.textContent =
        `Page ${payroll.employees.pageNumber} of ${payroll.employees.totalPages} | ` +
        `Total Records: ${payroll.employees.totalRecords}`;

    const tableScroll = document.createElement("div");
    tableScroll.className = "table-scroll";
    tableScroll.appendChild(table);

    payrollList.replaceChildren(summary, tableScroll, pagination);
}


// ==========================================
// 4. Currency formatting
// ==========================================

function formatCurrency(amount) {
    return `₹${Number(amount).toLocaleString("en-IN", {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    })}`;
}


// ==========================================
// 5. GET: Fetch employee payslip
// ==========================================

async function loadPayslip() {
    const runId = Number(
        document.getElementById("payslipRunId").value
    );

    const employeeId = Number(
        document.getElementById("payslipEmployeeId").value
    );

    const payslipDetails = document.getElementById("payslipDetails");

    const pdfDownloadSection = document.getElementById(
        "pdfDownloadSection"
    );

    if (!Number.isInteger(runId) || runId <= 0 ||
        !Number.isInteger(employeeId) || employeeId <= 0) {

        payslipDetails.textContent =
            "Please enter valid Payroll Run ID and Employee ID.";

        pdfDownloadSection.replaceChildren();
        return;
    }

    try {
        payslipDetails.textContent = "Loading payslip...";

        pdfDownloadSection.replaceChildren();

        const response = await fetch(
            `${API_BASE_URL}/payroll/${runId}/slip/${employeeId}`
        );

        const result = await response.json();

        if (!response.ok) {
            throw new Error(
                result.detail ||
                result.title ||
                result.message ||
                "Unable to load payslip."
            );
        }

        displayPayslip(result);

    } catch (error) {
        console.error("Payslip API Error:", error);

        payslipDetails.textContent = error.message;
        pdfDownloadSection.replaceChildren();
    }
}


// ==========================================
// Display employee payslip
// ==========================================

// function displayPayslip(payslip) {
//     const payslipDetails = document.getElementById("payslipDetails");

//     const payslipCard = document.createElement("div");

//     payslipCard.innerHTML = `
//         <h3>Employee Payslip</h3>

//         <h4>Employee Information</h4>
//         <p><strong>Employee Code:</strong> ${payslip.employeeCode}</p>
//         <p><strong>Employee Name:</strong> ${payslip.employeeName}</p>
//         <p><strong>Department:</strong> ${payslip.departmentName}</p>

//         <h4>Payroll Information</h4>
//         <p><strong>Payroll Run ID:</strong> ${payslip.runId}</p>
//         <p><strong>Month:</strong> ${payslip.month}</p>
//         <p><strong>Year:</strong> ${payslip.year}</p>
//         <p><strong>Working Days:</strong> ${payslip.workingDays}</p>
//         <p><strong>Days Present:</strong> ${payslip.daysPresent}</p>

//         <h4>Salary Details</h4>
//         <p><strong>Basic Salary:</strong> ${formatCurrency(payslip.basicSalary)}</p>
//         <p><strong>Gross Pay:</strong> ${formatCurrency(payslip.grossPay)}</p>
//         <p><strong>PF Deduction:</strong> ${formatCurrency(payslip.pfDeduction)}</p>
//         <p><strong>Professional Tax:</strong> ${formatCurrency(payslip.professionalTax)}</p>
//         <p><strong>Net Pay:</strong> ${formatCurrency(payslip.netPay)}</p>

//         <p><strong>Finalized At:</strong> ${new Date(payslip.finalizedAt).toLocaleString("en-IN")}</p>
//     `;

//     payslipDetails.replaceChildren(payslipCard);

//     // Create PDF download button inside this function
//     const pdfDownloadSection = document.getElementById(
//         "pdfDownloadSection"
//     );

//     const downloadButton = document.createElement("button");

//     downloadButton.textContent = "Download Payslip PDF";

//     downloadButton.addEventListener("click", function () {
//     downloadPayslipPdf(
//         payslip.runId,
//         payslipEmployeeId(),
//         payslip.employeeCode,
//         payslip.month,
//         payslip.year
//     );
// });

//     pdfDownloadSection.replaceChildren(downloadButton);
// }

function displayPayslip(payslip) {
    const payslipDetails = document.getElementById("payslipDetails");

    const payslipCard = document.createElement("div");
    payslipCard.className = "payslip-card";

    payslipCard.innerHTML = `
        <div class="payslip-info-grid">

            <div class="payslip-info-box">
                <h4>Employee Information</h4>

                <div class="payslip-detail-grid">
                    <p class="payslip-detail"><span>Employee Code</span><strong>${payslip.employeeCode}</strong></p>
                    <p class="payslip-detail"><span>Employee Name</span><strong>${payslip.employeeName}</strong></p>
                    <p class="payslip-detail"><span>Department</span><strong>${payslip.departmentName}</strong></p>
                </div>
            </div>

            <div class="payslip-info-box">
                <h4>Payroll Information</h4>

                <div class="payslip-detail-grid">
                    <p class="payslip-detail"><span>Payroll Run ID</span><strong>${payslip.runId}</strong></p>
                    <p class="payslip-detail"><span>Month</span><strong>${payslip.month}</strong></p>
                    <p class="payslip-detail"><span>Year</span><strong>${payslip.year}</strong></p>
                    <p class="payslip-detail"><span>Working Days</span><strong>${payslip.workingDays}</strong></p>
                    <p class="payslip-detail"><span>Days Present</span><strong>${payslip.daysPresent}</strong></p>
                </div>
            </div>

        </div>

        <div class="payslip-salary-section">
            <h4>Salary Details</h4>

            <div class="payslip-salary-grid">

                <div class="salary-item">
                    <span>Basic Salary</span>
                    <strong>${formatCurrency(payslip.basicSalary)}</strong>
                </div>

                <div class="salary-item">
                    <span>Gross Pay</span>
                    <strong>${formatCurrency(payslip.grossPay)}</strong>
                </div>

                <div class="salary-item">
                    <span>PF Deduction</span>
                    <strong>${formatCurrency(payslip.pfDeduction)}</strong>
                </div>

                <div class="salary-item">
                    <span>Professional Tax</span>
                    <strong>${formatCurrency(payslip.professionalTax)}</strong>
                </div>

                <div class="salary-item net-pay-item">
                    <span>Net Pay</span>
                    <strong>${formatCurrency(payslip.netPay)}</strong>
                </div>

            </div>
        </div>

        <div class="payslip-finalized">
            <strong>Finalized At:</strong>
            ${new Date(payslip.finalizedAt).toLocaleString("en-IN")}
        </div>
    `;

    payslipDetails.replaceChildren(payslipCard);

    // Create PDF download button inside this function
    const pdfDownloadSection = document.getElementById(
        "pdfDownloadSection"
    );

    const downloadButton = document.createElement("button");

    downloadButton.textContent = "Download Payslip PDF";

    downloadButton.addEventListener("click", function () {
        downloadPayslipPdf(
            payslip.runId,
            payslipEmployeeId(),
            payslip.employeeCode,
            payslip.month,
            payslip.year
        );
    });

    pdfDownloadSection.replaceChildren(downloadButton);
}


// Get employee ID from input
function payslipEmployeeId() {
    return Number(
        document.getElementById("payslipEmployeeId").value
    );
}


// ==========================================
// 6. GET: Download employee payslip as PDF
// ==========================================

async function downloadPayslipPdf(
    runId,
    employeeId,
    employeeCode,
    month,
    year
) {
    const pdfUrl =
        `${API_BASE_URL}/payroll/${runId}/slip/${employeeId}/pdf`;

    try {
        console.log("PDF Request URL:", pdfUrl);

        const response = await fetch(pdfUrl);

        console.log("PDF Response Status:", response.status);

        if (!response.ok) {
            const errorText = await response.text();

            console.error("PDF API Error Response:", errorText);

            throw new Error(
                `PDF download failed. HTTP Status: ${response.status}`
            );
        }

        const pdfBlob = await response.blob();

        const objectUrl = URL.createObjectURL(pdfBlob);

        const downloadLink = document.createElement("a");

        downloadLink.href = objectUrl;

        const monthNames = [
            "Jan", "Feb", "Mar", "Apr",
            "May", "Jun", "Jul", "Aug",
            "Sep", "Oct", "Nov", "Dec"
        ];

        const monthName = monthNames[month - 1];

        downloadLink.download =
            `Payslip_${employeeCode}_${monthName}_${year}.pdf`;

        document.body.appendChild(downloadLink);

        downloadLink.click();

        downloadLink.remove();

        URL.revokeObjectURL(objectUrl);

    } catch (error) {
        console.error("PDF Download Error:", error);
        alert(error.message);
    }
}
