using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codeFirst_console_app
{
    /* ---------- ** collections : collections are specialized classes used to manage groups of related objects.*******
     * They offer more flexibility than arrays, particularly in their ability to dynamically resize as elements are added or removed
     * Collections are categorized into two main types : 
     * 1) Generic Collection (found in System.Collections.Generic namespace) : 
     * 2) Non-generic collection (found in System.Collections namespace) : These collections predate generics and are less commonly used in modern C# development due to their lack of type safety, which can lead to runtime errors and require explicit type casting. Examples include ArrayList, Hashtable, Queue, and Stack
     */
    public class CollectionExample
    {
        // 1. List<T>
        // A dynamic, strongly typed list of objects that can be accessed by index. It allows duplicate elements and maintains insertion orde
        List<string> name = new List <string> ();
        List <int> runs = new List <int> ();
        List <double> avg = new List <double> ();
        public void PlayerList()
        {
            name.Add("Virat");
            name.Add("Rohit");
            name.Add("Bumrah");

            runs.Add(100);
            runs.Add(98);
            runs.Add(22);

            avg.Add(22.5);
            avg.Add(22);
            avg.Add(49.55);

        }


        public void PlayerData() 
        {
            foreach (string item in name) 
            {
                Console.WriteLine ($"Player name is - {item}");
            }
            
            foreach (int run in runs) 
            {
                Console.WriteLine ($"Player runs is - {run}");
            }
            
            foreach (double avr in avg) 
            {
                Console.WriteLine ($"Player average is - {avr}");
            }
        }

        public void GenericListData<T>(List<T> menu)
        {
            if(menu != null)
            {
                foreach(var item in menu)  // Ask this var or T is allowed
                Console.WriteLine($"General list = {item}");
            }
        }

        //***********************************************************************************************************
        // 2. Dictionary<TKey, TValue>
        // Stores key-value pairs, providing fast access to values using their associated keys. Keys must be unique.
        Dictionary<int, string> users = new Dictionary<int, string> ();
        
        public void DirectoryUserList()
        {
            users.Add(22, "Rahul");
            users.Add(66, "Shyam");
            users.Add(25, "Ram");
        }

        public void PrintUserList()
        {
            foreach(var item in users)
            {
                Console.WriteLine($"User List = {item}");
            }
        }

    }
}
