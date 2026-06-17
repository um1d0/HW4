
#region 1
//Console.WriteLine("enter number");
//int.TryParse(Console.ReadLine(),out int number);
//for(int i = 0; i <= 10; i++)
//{
//    Console.WriteLine(number * i);
//}
#endregion
#region 2
//int.TryParse(Console.ReadLine(), out int number);
//for (int i = 1; i <= number; ++i)
//{
//    int index = 0;
//    for (int k = 1; k <= number - i; ++k)
//    {

//        Console.Write(" ");
//    }
//    for (int j = 1; j <= i; ++j)
//    {
//        Console.Write("* ");

//    }

//    Console.WriteLine();
//}

#endregion
#region 3 
//Console.WriteLine("Enter Number");
//int.TryParse(Console.ReadLine(), out int number);
//for (int i = 0; i <= number; i++)
//{
//    if (i % 2 == 0)
//    {
//        Console.WriteLine(i);
//    }
//}


#endregion
#region 4
Random random = new();
int RandomNumb = random.Next(1, 1000);
Console.WriteLine("Enter Number");
Console.WriteLine(RandomNumb);
int number = 0;

while (number != RandomNumb )
{
    Console.WriteLine("Try Again!!");
    int.TryParse(Console.ReadLine(), out number);

}

if (number == RandomNumb)
{
    Console.WriteLine("Congratulations!!");
}


#endregion