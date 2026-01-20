//homeTask-1
/*
List<int> numbers=new List<int>{1,2,3,4,5,};
int sum=0;
foreach (var item in numbers)
{
    sum+=item;
}
Console.WriteLine("The sum all of numbers is : "+ sum);
*/
//Hometask-2
/*
List<string> words=new List<string>{"Hello","C#","!"};
string contact="";
foreach (var item in words)
{
    contact+=item+" ";
}
Console.WriteLine("The concatenated string is: " + contact);
*/
//Hometask-3
/*
List<DateTime> dates=new List<DateTime>
{
   new DateTime(2020,10,1), 
   new DateTime(2022,9,15), 
   new DateTime(2021,4,28), 
};
dates.Sort();
Console.WriteLine("The sorted dates are:");
foreach (var item in dates)
{
    Console.Write(" "+item.ToShortDateString());
}
*/
//Hometask-4
/*
List<double>numbers=new List<double>
{
   3.5,
   2.7,
   6.9,
   1.2,
};
double sum=0;
foreach (var item in numbers)
{
    sum+=item;

}
double avarge=sum/numbers.Count();
Console.WriteLine("The aavarage is "+ avarge);
*/
//Hometask-5
/*
List <int> numbers=new List<int>{1,2,3,4,5};
Console.WriteLine("The filtered numbers are:");
List<int> evennumbers=numbers.FindAll(x=>x%2==0);
foreach (var item in evennumbers)
{
    Console.Write(item+" ");
}
*/
//Hometask-6
/*
List<bool> values=new List<bool>{true,true,true};
bool allTrue=true;
foreach (var item in values)
{
    if (item == false)
    {
        allTrue=false;
        break;
    }
    

}
Console.WriteLine("Are all the values in the list true? " + allTrue);
*/
//Hometask-7
/*
List <int> numbers =new List<int>{2,3,4,5,6,7};
numbers.RemoveAt(3);
foreach (var item in numbers)
{
    Console.Write(item+" ");

}
*/
//Hometask-8
/*
List<string> values=new List<string>{"apple","orange","chery"};
Console.WriteLine(values.Contains("orange"));
*/
/*
//Hometask-9
List<string> values=new List<string>{"apple","orange","chery"};
values.Add("pineaple");
values.Add("watermelon");
foreach (var item in values)
{
    Console.Write(item+" ");
}
*/
//Hometask-10
/*
List<int> numbers=new List<int>();
Console.Write("skolko chislo xotite dobavut ?- ");
int a=Convert.ToInt32(Console.ReadLine());
for(int i = 0; i < a; i++)
{
    Console.Write($"Vedite {i+1}-chislo- ");
    int num=Convert.ToInt32(Console.ReadLine());
    numbers.Add(num);
}
Console.WriteLine("Nash spisok : ");
foreach (var item in numbers)
{
    Console.Write(item+" ");

}
*/





