// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal netSales = 0;
bool isValid = true;
string errorMessage = "Error: Invalid input values. Please check the following:\n";
if (isValid)
{
    // ========== CALCULATIONS ==========
    netSales = grossSales - returnedProducts;
}
else
{
    
}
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
