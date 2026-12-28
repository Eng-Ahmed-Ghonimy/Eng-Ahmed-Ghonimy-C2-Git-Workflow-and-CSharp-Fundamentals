// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlySalesTarget = -150000m;
decimal netSales = 0;
bool isValid = true;
string errorMessage = "";

// ========== VALIDATION ==========
//   isValid, errorMessage
//   the checks (Task 2)
if (basicSalary < 0) //done
{
    isValid = false;
    errorMessage += "Error: Basic salary cannot be negative.\n";
}
else if (grossSales < 0) //done
{
    isValid = false;
    errorMessage += "Error: Gross sales cannot be negative.\n";
}
else if (returnedProducts < 0) //done
{
    isValid = false;
    errorMessage += "Error: Returned products cannot be negative.\n";
}
else if (returnedProducts > grossSales) //done
{
    isValid = false;
    errorMessage += "Error: Returned products cannot exceed gross sales.\n";
}
else if (monthlySalesTarget < 0) //done
{
    isValid = false;
    errorMessage += "Error: Monthly sales target cannot be negative.\n";
}
else if (string.IsNullOrWhiteSpace(employeeName)) // done
{
    isValid = false;
    errorMessage += "Error: Employee name cannot be empty.\n";
}
else
{
    isValid = true;
}

if (isValid)
{
    // ========== CALCULATIONS ==========
    netSales = grossSales - returnedProducts;

    // ========== OUTPUT ==========
    Console.WriteLine("==================================================");      
    Console.WriteLine("        MONTHLY SALES COMPENSATION REPORT         ");      
    Console.WriteLine("==================================================");      
    Console.WriteLine($"Employee Name          : {employeeName}");
    Console.WriteLine($"Basic Salary           : {basicSalary:N2} EGP");
    Console.WriteLine("----------------------------------------------");
    Console.WriteLine($"Gross Sales            : {grossSales:N2} EGP");
    Console.WriteLine($"Returned Products      : {returnedProducts:N2} EGP");
    Console.WriteLine($"Net Sales              : {netSales:N2} EGP");
    Console.WriteLine($"Monthly Sales Target   : {monthlySalesTarget:N2} EGP");
}
else
{
    Console.WriteLine(errorMessage);
}