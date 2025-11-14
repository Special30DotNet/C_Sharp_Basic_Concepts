using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codeFirst_console_app
{
    internal class StringMethods
    {
        /*
         Concat
         UpperCase
         Length
         Replace
         Substring
         trim
            
        */
        public void StringOperations()
        {
            string Fname = "CodeFirst";
            string Lname = "Techology";

            Console.WriteLine($"Concatination : {Fname + " " + Lname}");
            Console.WriteLine($"Concatination : {Fname.Concat(Lname)}");

            string strValue  = string.Concat( Fname, Lname );
            Console.WriteLine($"concat : {strValue}");
        }
    }
}
