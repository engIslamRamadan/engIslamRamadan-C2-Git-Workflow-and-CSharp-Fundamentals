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

    decimal Target_achievement = (Net_sales / Monthly_sales_target) * 100;

    decimal Commission_rate = 0m;
    if (Target_achievement < 50)
    {
        Commission_rate = 0.0m;

    }
    else if (Target_achievement >= 50 && Target_achievement < 100)
    {
        Commission_rate = 0.02m;
    }
    else if (Target_achievement >= 100 && Target_achievement < 150)
    {
        Commission_rate = 0.05m;
    }
    else if (Target_achievement >= 150)
    {
        Commission_rate = 0.08m;
    }

    decimal Original_commission = Net_sales * Commission_rate;

    decimal Return_rate = 0m;

    if (Gross_monthly_sales_revenue == 0)
    {
        Return_rate = 0m;
    }
    else
    {

        Return_rate = Returned_product_value / Gross_monthly_sales_revenue * 100;

    }


    decimal Commission_deduction = 0m;

    if (Return_rate > 10m)
    {
        Commission_deduction = Original_commission * 0.5m;
    }

    decimal Final_commission = Original_commission - Commission_deduction;

    decimal performance_bonus = 0m;
    if (Target_achievement >= 150 && Return_rate <= 5m)
    {
        performance_bonus = 3000m;
    }
    else
    {
        performance_bonus = 0m;
    }

    decimal final_compensaion = Final_commission + performance_bonus + Basic_Monthly_salary;


    //========== Report ===========
    Console.WriteLine("========== MONTHLY SALES COMPENSATION REPORT ==========");
    Console.WriteLine("Employee Name: " + Employee_name);
    Console.WriteLine("Basic salary: " + Basic_Monthly_salary);
    Console.WriteLine("-------------------------------------------------");

    Console.WriteLine("Gross sales revenue: " + Gross_monthly_sales_revenue);
    Console.WriteLine("Returned product value: " + Returned_product_value);
    Console.WriteLine("Net sales: " + Net_sales);
    Console.WriteLine("Target achievement: " + Target_achievement);
    Console.WriteLine("Return rate: " + Return_rate);
    Console.WriteLine("-------------------------------------------------");

    Console.WriteLine("Commission rate: " + Commission_rate);
    Console.WriteLine("Original commission: " + Original_commission);
    Console.WriteLine("Commission deduction: " + Commission_deduction);
    Console.WriteLine("Final commission: " + Final_commission);
    Console.WriteLine("Performance bonus: " + performance_bonus);
    Console.WriteLine("Final compensation: " + final_compensaion);
   Console.WriteLine("-------------------------------------------------");
    if (Target_achievement >= 150)
    {
        Console.WriteLine("performance Status : Outstanding");
    }
    else if (Target_achievement >= 100 && Target_achievement < 150)
    {
        Console.WriteLine("performance Status : ");

    }

    else if (Target_achievement >= 50 && Target_achievement < 100) 
    {
      Console.WriteLine("performance Status : Below Target");

    }else
    {
        Console.WriteLine("performance Status : Needs Improvement");
    }

}
else
{
    Console.WriteLine("Error: " + errorMessage);

}