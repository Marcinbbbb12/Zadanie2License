using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            checkSpeed(50);
            checkSpeed(70);
            checkSpeed(74);
            checkSpeed(75);
            checkSpeed(77);
            checkSpeed(80);
            checkSpeed(130);
            Console.ReadKey();
        }
        static void checkSpeed(int speed)
        {
            const int speedLimit = 70;
            const int kmPerPoint = 5;

            int excessSpeed = speed - speedLimit;

            
          if(speed <= speedLimit + kmPerPoint)
            {
                Console.WriteLine("OK");
                return;
            }

          
            int points = (int)Math.Floor((double)(speed - speedLimit) / kmPerPoint);

            if (points >= 12)
            {
                Console.WriteLine("License suspended");
            }
            else
            {
                
                Console.WriteLine($"Points {points}");
            }
        }
    }
}