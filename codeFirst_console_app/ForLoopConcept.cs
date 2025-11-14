using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codeFirst_console_app
{
    public class ForLoopConcept
    {
        public void ForEachExample()
        {
            //    private string [] strTeamPlayer = { "Gill", "Abhishekh", "Rohit", "Jadeja", "Tilak" };
            //    private int[] intRuns = {24, 104, 88, 45, 56 };

            //    private int[] inputValue = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };


            //    public void GetOutput()
            //    {
            //        for (int i = 0; i < inputValue.Length; i++)
            //        {
            //            if (inputValue[i] != 5)
            //            {
            //                //Console.WriteLine($"{inputValue[i]}");
            //            }
            //        }
            //    }
            string[] StrArray = new string[5] { "Gill", "Abhishekh", "Rohit", "Jadeja", "Tilak" };
            int Index = 0;

            // foreach loop
            foreach (var item in StrArray)
            {
                Console.WriteLine($"The array is =>{item}");

            }

            // while loop
            while (Index < 5)
            {
                Console.WriteLine($"while loop running{StrArray[Index]}");
                Index++;
            };
            // DO while
            int DoIndex = 0;
            do
            {
                Console.WriteLine($"Do while loop running{StrArray[DoIndex]}");
                DoIndex++;

            }
            while (DoIndex < 2);
        }


        /*
         * Assignment 4
        1. Get 3 arrays of type int, string and double add items as per you choice in a array but more than 5 items.
        2. using for loop Print only first 5 items 
        3. using foreach with var cast the items of int, double and string array
        4. Using while loop get a steps of 1 item i.e. skip 1 item
        5. using do while skip a item 2 items
         */

        int[] Runs = new int[11] {66,58,47,4,74,12,47,46,8,36,9};
        double[] Averages = new double[11] {44.55,58.20,47.47,4.3,74.21,12.12,47.44,46.21,8.8,36.25,9.9};
        string[] Players = new string[11] { "Gill", "Abhishekh", "Surya", "Sanju", "Tilak", "Hardik","Shivam","Axar","Kuldeep","Varun","Bumrah" };

        public void GetPlayerRecord()
        {
            // for loop
            for (int i = 0; i <= 4; i++)
            {
                Console.WriteLine($"Asia cup performance palyer wise : {Players[i]} - ( Runs : {Runs[i]} & Averages : {Averages[i]})");
            }

            // foreach
            foreach (var item in Runs)
            {
                Console.WriteLine($"Asia cup palyer wise runs:{item}");
            }

            foreach (var item in Averages)
            {
                Console.WriteLine($"Asia cup palyer wise Averages:{item}");
            }

            foreach (var item in Players)
            {
                Console.WriteLine($"Asia cup palyer wise Players:{item}");
            }

            // while loop
            int inx = 0;
            while(inx < Players.Length)
            {
                Console.WriteLine($"Player list after skipped 1 using while = {Players[inx]}");
                inx = inx + 2;
            }

            //Do while loop
            int Ind = 1;
            do
            {
                Console.WriteLine($"Player list after skipped 2 using Do while = {Players[Ind]}");
                Ind = Ind + 3;
            }
            while (Ind < Players.Length);

        }
    }
}

