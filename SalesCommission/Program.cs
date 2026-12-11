// ========== EMPLOYEE DATA ==========
string Employee_name = "Mona Adel";
decimal Basic_Monthly_salary = 8000m;
decimal Gross_monthly_sales_revenue = 210000m;
decimal Returned_product_value = 6000m;
decimal Monthly_sales_target = 120000m;


//========== Validation ===========

bool isValid = true;
string errorMessage = "";

if(Basic_Monthly_salary <0)
{
    isValid = false;
    errorMessage = "Basic salary cannot be negative.";
}
else if (Gross_monthly_sales_revenue <= 0)
{
    isValid = false;
    errorMessage = "Gross  sales revenue cannot be negative.";

}
else if(Returned_product_value < 0)
{
    isValid = false;
    errorMessage = "Returned product value cannot be negative.";
}
else if (Returned_product_value > Gross_monthly_sales_revenue)
{

    isValid = false;
    errorMessage = "Returned product value cannot exceed gross sales revenue.";
}
else if (Monthly_sales_target < 0)
{
    isValid = false;
    errorMessage = "Monthly sales target cannot be negative.";
}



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
    Console.WriteLine("Error: " + errorMessage);

}