using System;
using codeFirst_console_app;
using static codeFirst_console_app.InterfaceExamples;
using static codeFirst_console_app.MethodExamples;

namespace codeFirst
{
    public class FoorLoopExample

    //char--> int--> long /string-->float--> double  --Implicitly type cast
    //double-->float-->long/string-->int-->char --Explicitely typ cast 
    {
        public static void Main(string[] args)
        {

            //***********************************Collection Examples *********************
            CollectionExample collectionExp = new CollectionExample();
            collectionExp.PlayerList();
            collectionExp.PlayerData(); // 1. List<T>

            //List<double> menu = new List<double>(); // 1. List<T>
            //menu.Add(5.00);
            //menu.Add(5.55);
            //menu.Add(89.3);
            //collectionExp.GenericListData(menu);

            // Directory : 
            collectionExp.DirectoryUserList();
            collectionExp.PrintUserList();

            //********************* Methods / Functions **********************************
            //MethodExamples methodExamples = new MethodExamples();
            //methodExamples.Addition();
            //methodExamples.Addition(21,11);
            //methodExamples.Addition(1.5,11);

            //methodExamples.Id = 123;
            //methodExamples.Name = "CodeFirst";

            //MethodExamples.Verification verify = new MethodExamples.Verification();
            //verify.CandidateInfo(methodExamples);
            //verify.CandidateVerification(methodExamples);
            //Console.ReadLine();
            //*********************Interface*******************************
            //InterfaceExamples.ICRUDOperation CRUD = new InterfaceExamples.CodeFirstAccount();
            //Console.WriteLine(CRUD.CreateData());
            //Console.WriteLine(CRUD.UpdateData());
            //Console.WriteLine(CRUD.ReadData());
            //Console.WriteLine(CRUD.DelateData());

            //InterfaceExamples.ICRUDOperation CRUDOpt = new InterfaceExamples.CodeFirstDevelopment();  // Two class
            //Console.WriteLine(CRUD.CreateData());
            //Console.WriteLine(CRUD.UpdateData());
            //Console.WriteLine(CRUD.ReadData());
            //Console.WriteLine(CRUD.DelateData());

            //InterfaceExamples.IBuyBike salesOfficeBike = new InterfaceExamples.SalesOffice();
            //Console.WriteLine(salesOfficeBike.CreateData());
            //Console.WriteLine(salesOfficeBike.UpdateData());
            //Console.WriteLine(salesOfficeBike.ReadData());
            //Console.WriteLine(salesOfficeBike.DelateData());

            //InterfaceExamples.IBuyCar salesOfficeCar = new InterfaceExamples.SalesOffice(); //Two interface
            //Console.WriteLine(salesOfficeCar.CreateData());
            //Console.WriteLine(salesOfficeCar.UpdateData());
            //Console.WriteLine(salesOfficeCar.ReadData());
            //Console.WriteLine(salesOfficeCar.DelateData());

            //InterfaceExamples.IBuyFlat buyFlat = new InterfaceExamples.RegistraOffice();
            //Console.WriteLine(buyFlat.CreateData());

            //InterfaceExamples.IBuyLand buyLand = new InterfaceExamples.RegistraOffice();
            //Console.WriteLine(buyLand.CreateData());

            // Abstarct example called
            //AbstractClass.Bank SBIbank = new AbstractClass.SBI();
            //SBIbank.LaonInterestRate();

            //AbstractClass.Bank HDFCbank = new AbstractClass.HDFC();
            //HDFCbank.LaonInterestRate();

            //*********************Inheritance********************************
            // INheritance example

            //inheritanceExamples.BMW myBmw = new inheritanceExamples.BMW(); // single
            //myBmw.Drive();

            //inheritanceExamples.Subject mySubject = new inheritanceExamples.Subject(); // multilevel
            //mySubject.SubjectMethod();
            //mySubject.DepartmentMethod();
            //mySubject.CollegeMethod();

            //inheritanceExamples.Organisation myOrg = new inheritanceExamples.Organisation(); // Hierachical
            //myOrg.OrgMethod();

            //inheritanceExamples.HR hR = new inheritanceExamples.HR();
            //hR.OrgMethod();
            //hR.HrMethod();

            //inheritanceExamples.TataTrust tataTrust = new inheritanceExamples.TataTrust();
            //tataTrust.TataTrustCalled();
            //tataTrust.callTCS();
            //tataTrust.callTataMotors();

            //inheritanceExamples.BankDetails bankDetails = new inheritanceExamples.BankDetails(); // hybrid
            //bankDetails.BankDetailsCalled();
            //bankDetails.callSavingAccount();
            //bankDetails.callCurrentAccount();

            //*********************** For loop ********************************
            //ForLoopConcept FL = new ForLoopConcept();
            //FL.ForEachExample();
            //FL.GetPlayerRecord();  // forloop exmple

            //************************* String ******************************
            // String methods
            //StringMethods SM = new StringMethods();
            //SM.StringOperations();

        }
        //class Example1
        //{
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

        //    public void ArrangePlayer()
        //    {
        //        for (int i = 0; i < intRuns.Length; i++)
        //        {
        //            int maxNum = Convert.ToInt32(Math.Max(i, intRuns[i]));
        //           Console.WriteLine($"Maximum number is => {maxNum}");
        //        }
        //    }

        //     public void GetTeamPerformace()
        //     {
        //        // Forloop
        //        for (int i = 0; i < strTeamPlayer.Length; i++) { 
        //        //Console.WriteLine($"player={strTeamPlayer[i]} & Runs={intRuns[i]}");
        //        }
        //     }
        //}
        //    public static void Main(string[] args)
        //{
        //    Example1 ex = new Example1();
        //    ex.GetTeamPerformace();
        //    ex.GetOutput();

        //}

        //}


        //using System;  // Always include this for Console methods
        //using codeFirst_console_app;
        //namespace HelloWord
        //{

        //    // Data types in C#
        //    class DataTypeClass
        //    {
        //        public DataTypeClass() { } // this is constructor which the name will be same as class.

        //        private string Country = "India is great";
        //        private int Num = 2541;
        //        private bool IsValid = true;
        //        private double Number = 215455668.2584510;
        //        private float Pi = 3.14F;

        //        public void getDataTypeValue()
        //        {
        //            Console.WriteLine($"This is dataTypes{Country + Num + IsValid + Number + Pi}");
        //        }
        //    }
        //    class BaseClass
        //    {
        //        // If_el se and switch condition.
        //        public BaseClass() { } // this is constructor which the name will be same as class.

        //        public void GetUserInput()
        //        {
        //            int bankAccount = 00000;

        //            if (bankAccount == 00000)
        //            {
        //                Console.WriteLine("Your bank account is invalid");
        //                bankAccount = OpenBankAccount();
        //                Console.WriteLine($"Your bank account is {bankAccount}");
        //            } else
        //            {
        //                Console.WriteLine($"Your bank account is {bankAccount}");
        //            }
        //        }

        //        private int OpenBankAccount()
        //        {
        //            return 212000;
        //        }


        //        public void GetDayName()
        //        {
        //            Console.WriteLine("Enter day");
        //            int Day = Convert.ToInt32( Console.ReadLine() );

        //            switch (Day)
        //            {
        //            case 0: 
        //                    Console.WriteLine("Monday");
        //                    break;
        //            case 1: 
        //                    Console.WriteLine("Tuesday");
        //                    break;
        //            case 2: 
        //                    Console.WriteLine("Wensday");
        //                    break;
        //            case 3:
        //                    Console.WriteLine("Thersaday");
        //                    break;
        //            case 4: 
        //                    Console.WriteLine("Friday");
        //                    break;
        //            case 5: 
        //                    Console.WriteLine("Saturday");
        //                    break;
        //            default: 
        //                    Console.WriteLine("Sunday");
        //                    break;
        //            }
        //        }
        //    }

        //    class Program
        //    {
        //        static void Main(string[] args)
        //        {
        //            Console.WriteLine("Hello, World!");

        //            BaseClass obj = new BaseClass();
        //            obj.GetUserInput();
        //            obj.GetDayName();

        //            DataTypeClass obj1 = new DataTypeClass();
        //            obj1.getDataTypeValue();

        //            Batch1.Batch.StartBankPrg();         
        //        }
        //    }
        //}


        //namespace Batch1
        //{
        //    public class Batch
        //    {
        //        class ICICI
        //        {
        //            private int _id;
        //            private string _name;
        //            private string _description;
        //            private string _bankName;

        //            public bool GetUsersInput()
        //            {
        //                int newBankAccount = 0;

        //                Console.WriteLine("Please enter your any Id");
        //                _id = Convert.ToInt32(Console.ReadLine());

        //                Console.WriteLine("Please enter your Name");
        //                _name = Console.ReadLine();

        //                Console.WriteLine("Please enter your Address");
        //                _description = Console.ReadLine();

        //                Console.WriteLine($"Please verify your Name - {_name}, Id -{_id} and Address - {_description}");

        //                bool isVerified = Convert.ToBoolean(Console.ReadLine());

        //                if (isVerified)
        //                {
        //                    newBankAccount = OpenAccount();
        //                } else {
        //                    Console.WriteLine("Please provid valid information");
        //                }

        //                if (newBankAccount == 0)
        //                {
        //                    return false;
        //                } else
        //                {
        //                    return true;
        //                }
        //            }
        //            private int OpenAccount()
        //            {
        //                Console.WriteLine("Thanks for verifying, we are opening your account");
        //                Console.WriteLine("Which bank do you prefered for salary? ICICI or HDFC");
        //                _bankName = Console.ReadLine();
        //                return 0;
        //            }
        //        }
        //        class HDFC
        //        {

        //        }
        //        public static void StartBankPrg()
        //        {
        //            ICICI objIcici = new ICICI();
        //            if (objIcici.GetUsersInput())
        //                Console.WriteLine("Congratulations your account is being created with ICICI bank");
        //            else
        //            {
        //                Console.WriteLine("Please open your account with HDFC");
        //            }

        //        }
        //    }


    }

}