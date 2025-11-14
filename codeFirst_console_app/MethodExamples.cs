using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codeFirst_console_app
{
    /*Method overloading : =>
    “Method Overloading is having multiple methods with the same name but different parameters within the same class. It is compile-time polymorphism.”*/
    public class MethodExamples
    {
        // field defination

        /* What is a nested class? => class inside another class. Used for logical grouping or special access.
         * Can nested class access outer class members directly? => Only static members. For instance properties, we need an object reference.
         * Why use properties instead of fields? => To encapsulate data and support validation in future.
         * What is encapsulation? => Restricting direct access to data, exposing through properties/methods.*/
        public string Name { get; set; }

        public int Id { get; set; }

        public class Verification
        {
            public void CandidateInfo(MethodExamples obj)
            {
                Console.WriteLine($"Candidate Name: {obj.Name}, Id: {obj.Id}");
            }

            public void CandidateVerification(MethodExamples obj)
            {
                //MethodExamples methodExamples = new MethodExamples();
                if (obj.Id == 1234)
                {
                    Console.WriteLine("verified");
                } else
                {
                    Console.WriteLine("Not verified");
                }
            }
        }
        public void Addition() // method without parameter
        {
            Console.WriteLine($"Addition of two number: {5+6}");
        }

        public string Addition(int a , int b) // method with paramter
        {
            Console.WriteLine($"Addition og two number is : {a+b}");
            return "";
        }

        public void Addition(double a, int b) // method with paramter
        {
            Console.WriteLine($"Addition og two number is : {a + b}");
        }
    }
}
