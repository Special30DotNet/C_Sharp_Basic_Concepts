using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codeFirst_console_app
{
    // ****************************** *Interface* **************************************
    /*
        ✔ Interface only defines WHAT must be done
        ✔ No implementation inside
        ✔ Can be implemented by any class
        ✔ Supports multiple inheritance ✅
     */
    public class InterfaceExamples
    {
        public interface ICRUDOperation 
        {
             string CreateData();
             string ReadData();
             string UpdateData();
             string DelateData();
        }

        public class CodeFirstAccount : ICRUDOperation
        {
            public string CreateData()
            {
                return "Create ABC";
            }

            public string ReadData() 
            {
                return "Read ABC";
            }
            public string UpdateData()
            {
                return "Update ABC";
            }

            public string DelateData()
            {
                return "DelateData ABC";
            }

        }

        public class CodeFirstDevelopment : ICRUDOperation
        {
            public string CreateData()
            {
                return "Create Development ABC";
            }

            public string ReadData()
            {
                return "Read Development ABC";
            }
            public string UpdateData()
            {
                return "Update Development ABC";
            }

            public string DelateData()
            {
                return "DelateData Development ABC";
            }

        }

        //*****************************Example 2***********************************

        public interface IBuyBike
        {
            string CreateData();
            string ReadData();
            string UpdateData();
            string DelateData();

        }

        public interface IBuyCar
        {
            string CreateData();
            string ReadData();
            string UpdateData();
            string DelateData();

        }

        public class SalesOffice : IBuyBike, IBuyCar 
        {
            string IBuyBike.CreateData()
            {
                return "Bike create method being called";
            }
            string IBuyBike.DelateData()
            {
                return "Bike DelateData method being called";
            }
            string IBuyBike.ReadData()
            {
                return "Bike ReadData method being called";
            }
            string IBuyBike.UpdateData()
            {
                return "Bike UpdateData method being called";
            }

            // 
            string IBuyCar.CreateData()
            {
                return "Car create method being called";
            }
            string IBuyCar.DelateData()
            {
                return "Car DelateData method being called";
            }
            string IBuyCar.ReadData()
            {
                return "Car ReadData method being called";
            }
            string IBuyCar.UpdateData()
            {
                return "Car UpdateData method being called";
            }
        }


        //**************************** **Example 3** ***********************************

        /* Abstract class : 
         *  ✔ Contains one abstract method → no body
            ✔ Contains one normal method → has body
            ✔ Cannot create object of abstract class
            ✔ Forces derived class to implement its logic
         * 
         */
        public abstract class BaseClass // Abstract class
        {
            public abstract string CreateData(); // Abstract method

            public string ReadData() // Normal method
            {
                return string.Empty;
            }
        }

        public interface IBuyFlat
        {
            string CreateData();
        }

        public interface IBuyLand
        {
            string CreateData();
        }

        public class RegistraOffice: BaseClass, IBuyFlat, IBuyLand
        {
            string IBuyFlat.CreateData()
            {
                return "registration";
            }

            string IBuyLand.CreateData()
            {
                return "registration";
            }

            public override string CreateData()
            {
                Console.WriteLine("Absctract base class called");
                return "";
            }
        }
    }
}
