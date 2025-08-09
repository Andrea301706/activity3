using System.Numerics;
using System.Reflection.Metadata.Ecma335;

Console.WriteLine("Electricity Billing Calculator");
Console.Write("Enter the Killowat- hour used:");
int kWh = int.Parse(Console.ReadLine());

Console.Write("Are you a residential, commercial or industrial : ");
string customerType = Console.ReadLine();
Console.Write("Are you paid last month's bill on time (yes/no) :");
string paidonTime = Console.ReadLine();

double rateperhour = 0;



if (customerType == "residential")
{
    rateperhour = 10.0;


}else if (customerType == "commercial")
{
    rateperhour = 15.0;



} else if (customerType == "industrial")
{
    rateperhour = 20;

}

double totalBill = kWh * rateperhour;
if (paidonTime == "no")
{
    totalBill += 250;
    Console.WriteLine();
    Console.WriteLine("Late payment fee of 250 has been added to your bill.");
    Console.WriteLine();
}
Console.WriteLine();
 Console.WriteLine ("Total electricity bill is: " + totalBill);
Console.WriteLine();
if (totalBill > 10000)

{
    Console.WriteLine();
    Console.WriteLine("High Usage Alert: Your bill exceeds 10,000 units.");
    Console.WriteLine();
}
else
{
    Console.WriteLine();
    Console.WriteLine("your bill generated successfully");
    Console.WriteLine();

}