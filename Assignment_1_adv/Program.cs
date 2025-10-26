using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_1_adv
{

    internal class Program
    {
            static void ReverseArrayList(ArrayList list)
            {
                int left = 0;
                int right = list.Count - 1;

                while (left < right)
                {
                    object temp = list[left];
                    list[left] = list[right];
                    list[right] = temp;

                    left++;
                    right--;
                }
            }
        static List<int> GetEvenNumbers(List<int> numbers)
        {
            List<int> evenList = new List<int>();

            foreach (int n in numbers)
            {
                if (n % 2 == 0)
                    evenList.Add(n);
            }

            return evenList;
        }
        static int FirstNonRepeatedChar(string text)
        {
            Dictionary<char, int> count = new Dictionary<char, int>();

            foreach (char c in text)
            {
                if (count.ContainsKey(c))
                    count[c]++;
                else
                    count[c] = 1;
            }

            for (int i = 0; i < text.Length; i++)
            {
                if (count[text[i]] == 1)
                    return i;
            }

            return -1; 
        }

        static void Main(string[] args)
        {

            #region Reverse ArrayList 
            ArrayList arr = new ArrayList() { 1, 2, 3, 4, 5 };
            ReverseArrayList(arr);

            foreach (var item in arr)
                Console.Write(item + " ");
            #endregion
            #region Filter
            List<int> nums = new List<int> { 1, 2, 3, 4, 5, 6 };
            var evens = GetEvenNumbers(nums);

            Console.WriteLine(string.Join(", ", evens));
            #endregion
            #region
            string s = "swiss";
            Console.WriteLine(FirstNonRepeatedChar(s));
            #endregion
        }
    }
}
