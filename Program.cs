using System.Threading.Channels;

namespace Day01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            /*  int x;
              if (int.TryParse(Console.ReadLine(), out x))
                  Console.WriteLine(x);

              else
                  Console.WriteLine("error");
            */


            //////////////////////////// //2
            /*  int x;
            if (int.TryParse(Console.ReadLine(), out x))
                Console.WriteLine(x);

            else
                Console.WriteLine("error"); //print error
            */


            ////////////////////////// //3
            /* float x = 23.5f;
             float a = 26.5f;
             Console.WriteLine(x + a);
            */


            /////////////////////////4
            /* string x = " c# hello world";
            string[] arr = x.Split(' ');
            Console.WriteLine(arr[1]);
            */


            /////////////////////////5

            /* int x = 10;
             int y = 5;
             x = y;
             x++;

             Console.WriteLine(y); //no change  */

            //////////////////////////6
            /* int[] arr1 = { 0, 1, 2, 3, 4 };
             int[] arr2 = { 5, 6, 7, 8, 9 };
             arr2 = arr1;
             arr2[1] = 10;
             Console.WriteLine (arr1[1]);  // change */



            ////////////////////////////////7
            /* string x = Console.ReadLine();
            string y = Console.ReadLine();
            Console.WriteLine(x+y);
            */


            //////////////////////////////////////8
            //Console.WriteLine("pleas enter the amount ");
            //double.TryParse(Console.ReadLine(), out double principal);
            //Console.WriteLine("enter the rate ");
            //double.TryParse(Console.ReadLine(), out double rate);
            //Console.WriteLine("enter the time ");
            //double.TryParse(Console.ReadLine(), out double time );
            //double interest = (principal * rate * time) / 100;
            //Console.WriteLine(interest);



            /////////////////////////////////9
            //double x = 10;
            //double y = 20;
            //double bmi = x / (y * y);
            //Console.WriteLine(bmi);


            ///////////////////////////////10
            //Console.WriteLine("please enter the temperature");
            //int.TryParse(Console.ReadLine(), out int temperature);
            //if (temperature < 10)
            //    Console.WriteLine("Just cold");
            //else if (temperature >30)
            //    Console.WriteLine("Just Hot");
            //else
            //    Console.WriteLine("Just good");





            //////////////////////////////11


            //    Console.Write(" please enter Day ");
            //    int day = int.Parse(Console.ReadLine());

            //    Console.Write("please enter Month ");
            //    int month = int.Parse(Console.ReadLine());

            //    Console.Write("please enter Year ");
            //    int year = int.Parse(Console.ReadLine());

            //Console.WriteLine($"{day} , {month} , {year}");
            //    Console.WriteLine($"{day} / {month} / {year}");
            //    Console.WriteLine($"{day} - {month} - {year}");



            //////////12
            //The event is on 06/14/2024

            /////////13
            //A value 1 will be assigned to d


            /////////////14
            ///6 1



            ////15
            ///
            //7 7













        }
    }
}
