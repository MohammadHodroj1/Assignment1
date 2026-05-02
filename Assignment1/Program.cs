Console.WriteLine("Hello customer, please enter your type to give you back the check");
string customerType = Console.ReadLine();
Console.WriteLine("Please enter the amount of your check");
double checkAmount = Convert.ToDouble(Console.ReadLine());
if (customerType == "Gold")
{
   
    if (checkAmount > 100)
    {
        double  discount= checkAmount * 0.25;
        double amountafter = checkAmount - discount;
        Console.WriteLine($"Your discount is: {discount} JOD");
        Console.WriteLine($"Your check amount after discount is: {amountafter} JOD");

    }
    else
    {
        double discount = checkAmount * 0.20;
        double amountafter = checkAmount - discount;
        Console.WriteLine($"Your discount is: {discount} JOD");
        Console.WriteLine($"Your check amount after discount is: {amountafter} JOD ");

    }
}


else if (customerType == "Silver")
{
    if (checkAmount > 100)
    {
        double discount = checkAmount * 0.13;
        double amountafter = checkAmount - discount;
        Console.WriteLine($"Your discount is: {discount} JOD");
        Console.WriteLine($"Your check amount after discount is: {amountafter} JOD");

    }
    else
    {
        double discount = checkAmount * 0.1;
        double amountafter = checkAmount - discount;
        Console.WriteLine($"Your discount is: {discount} JOD");
        Console.WriteLine($"Your check amount after discount is: {amountafter} JOD");

    }

}
else if (customerType == "Regular")
{
    if (checkAmount > 100)
    {
        double discount = checkAmount * 0.07;
        double amountafter = checkAmount - discount;
        Console.WriteLine($"Your discount is: {discount} JOD");
        Console.WriteLine($"Your check amount after discount is: {amountafter} JOD");

    }
    else
    {
        double discount = checkAmount * 0.05;
        double amountafter = checkAmount - discount;
        Console.WriteLine($"Your discount is: {discount} JOD");
        Console.WriteLine($"Your check amount after discount is: {amountafter} JOD");

    }
}
else
{
    Console.WriteLine("Invalid customer type");
}