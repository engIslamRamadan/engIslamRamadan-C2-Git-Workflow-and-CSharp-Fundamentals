// ========== EMPLOYEE DATA ==========
string Employee_name = "Mona Adel";
decimal Basic_Monthly_salary = 8000m;
decimal Gross_monthly_sales_revenue = 210000m;
decimal Returned_product_value = 6000m;
decimal Monthly_sales_target = 120000m;


//========== Validation ===========

bool isValid = true;
string errorMessage = "";

if (isValid) 
{
    //========== Calculation ===========

    decimal Net_sales = Gross_monthly_sales_revenue - Returned_product_value;



    //========== Report ===========

    Console.WriteLine("Employee Name: " + Employee_name);
    Console.WriteLine("Net Sales: " + Net_sales);


}
else
{

}