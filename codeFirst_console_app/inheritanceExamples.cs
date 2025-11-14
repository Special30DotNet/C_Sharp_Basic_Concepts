using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codeFirst_console_app
{
    internal class inheritanceExamples
    {
        //************** single Inheritance example.******************
        public class Car // Parent class or Base class
        {
            public void Drive()
            {
                Console.WriteLine("Car is driving from base class");
            }
        }

        public class BMW: Car // child class or Derived class
        {
            public void LuxuryFeature()
            {
                Console.WriteLine("BMW has luxury features");
            }
        }

        //********************** Multilevel Inheritance **********************************

        public class College
        {
            public void CollegeMethod()
            {
                Console.WriteLine("College method called");
            }
        }

        public class Department : College
        {
            public void DepartmentMethod() 
            {
                Console.WriteLine("Department method");
            }
        }

        public class Subject : Department
        {
            public void SubjectMethod() 
            {
                Console.WriteLine("Subject method");
            }
        }

        //********************Hierachecal Inheritance*******************

        public class Organisation
        {
            public void OrgMethod() 
            {
                Console.WriteLine("Organisation method called");
            }
        }

        public class IT : Organisation
        {
            public void ItMethod()
            {
                Console.WriteLine("IT department method called");
            }
        }

        public class HR : Organisation
        {
            public void HrMethod()
            {
                Console.WriteLine("HR department method called");
            }
        }

        public class Account : Organisation
        {
            public void AccountMethod()
            {
                Console.WriteLine("Account department method called");
            }
        }

        // ************************ Multiple Base class and one derived class *************************

        public class TataSons()
        {
            public void callTataSons()
            {
                Console.WriteLine("Basr class- Tata sons called");
            }
        }

        public interface ITSC 
                {
            public void callTCS()
            {
                Console.WriteLine("TCS called");
            }
        }

        public interface ITataMotors
        { 
            // function/method declartion
            public void callTataMotors()
            {
                Console.WriteLine("TataMotors called");
            }
        }

        public class TataTrust : ITSC, ITataMotors
        {
            // function/method defination
            public void callTCS() { Console.WriteLine("callTCS in calling"); }

            public void callTataMotors() { Console.WriteLine("callTataMotors in calling"); }
            public void TataTrustCalled()
            {
                Console.WriteLine("TataTrustCalled in calling");
            }
        }

        //***************** Hybrid Inheritance **************************
        /*
         * Hybrid inheritance = Combination of more than one type of inheritance
             (e.g., Multiple + Multilevel + Hierarchical)
         */

        public class HDFCBank // Base class
        {
            public void callHDFCBank()
            {
                Console.WriteLine("HDFC bank method called");
            }
        }

        public class Customer:HDFCBank // Derived class.
        { 
            public void CustomerMethod()
            {
                Console.WriteLine("Customer method called");
            }
        }

        public interface ISavingAccount // Interface 1
        {
            void callSavingAccount() { }
        }

        public interface ICurrentAccount // Interface 2
        {
            public void callCurrentAccount() {}
        }

        // Hybrid: Class inherits from base class + multiple interface
        public class BankDetails : Customer,ISavingAccount,ICurrentAccount
        {
            public void callSavingAccount() 
            {
                Console.WriteLine("HDFC Bank having 2000 Saving accounts");
            }

            public void callCurrentAccount() 
            {
                Console.WriteLine("HDFC Bank having 1000 Current accounts");
            }

            public void BankDetailsCalled()
            {
                Console.WriteLine("Bank details method called");
            }
        }
    }
}
