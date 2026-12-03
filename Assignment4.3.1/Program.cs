/*
Write a program in C# Sharp to calculate and print the Electricity bill of a given customer. The customer id., name and unit consumed 
by the user should be taken from the keyboard and display the total amount to pay to the customer. The charge are as follows: (you may change the charge sheet values)
Unit
Charge/unit
upto 199
@1.20
200 and above but less than 400
@1.50
400 and above but less than 600
@1.80
600 and above
@2.00
If bill exceeds $ 400 then a surcharge of 15% will be charged.
Test Data :
1001
James
800
Expected Output :
Customer IDNO :1001
Customer Name :James
unit Consumed :800
Amount Charges @$ 2.00 per unit : 1600.00
Surcharge Amount : 240.00
Net Amount Paid By the Customer : 1840.00
*/

User user = new User();

Console.Write("Enter customer ID:");
if (!int.TryParse(Console.ReadLine(), out int customerID))
{
    Console.WriteLine("Error, ID must be an integer");
}
user.CustomerID = customerID;

Console.Write("Enter customer Name:");
string customerName;
if ( (customerName = Console.ReadLine() ) == "")
{
    Console.WriteLine("Error, Name must be a string");
}
user.CustomerName = customerName;


Console.Write("Enter units consumed:");
if (!int.TryParse(Console.ReadLine(), out int unitsConsumed))
{
    Console.WriteLine("Error, ID must be an integer");
}
user.UnitsConsumed = unitsConsumed;
user.SetCharges();

Console.WriteLine($"Customer ID: {user.CustomerID}\nCustomer Name: {user.CustomerName}\nUnits consumed: {user.UnitsConsumed}");
Console.WriteLine($"Amount of charges @{user.ChargeRate:C2} per unit: {user.TotalCharge:C2}\nSurchage amount: {user.SurchargeAmount:C2}\nNet charges paid: {user.NetPayment:C2}");




public class User
{
    public int CustomerID { get; set; }
    public string? CustomerName { get; set; }
    public int UnitsConsumed { get; set; }

    public decimal ChargeRate { get; set; }
    public decimal TotalCharge { get; set; }
    public decimal SurchargeAmount = 0;

    public decimal SurchargePercent = 0;
    public decimal NetPayment = 0;
    public void SetCharges()
    {
        ChargeRate = UnitsConsumed switch
        {
            < 200 => 1.20m,
            < 400 => 1.50m,
            < 600 => 1.80m,
            _ => 2.00m
        };
        
        TotalCharge = ChargeRate * UnitsConsumed;
        SurchargeAmount = TotalCharge > 400 ? TotalCharge * .15m : 0;
        NetPayment = TotalCharge + SurchargeAmount;

    }
}