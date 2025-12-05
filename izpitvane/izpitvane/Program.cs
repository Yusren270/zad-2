using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace izpitvane
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<double>nums = new Stack<double>();
            nums.Push(1.45);
            nums.Push(2.34);
            nums.Push(3.55);
            nums.Push(7.67);
            nums.Push(8.34);//do tuk e suzdavaneto,zadachata pochva na sledvashtiq red
            nums.Pop();
            nums.Pop();
            nums.Push(67.3);
            Console.WriteLine(nums.Peek());
            nums.ToArray();
            foreach(var x in nums)
            {
                Console.WriteLine(x);
            } 
            Console.WriteLine();
             nums.Where(x => x > 4.50).OrderByDescending(x=>x).Take(3).ToList().ForEach(Console.WriteLine());
            nums.Average(x => x);
        }
    }
}
