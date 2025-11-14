using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codeFirst_console_app
{
    /*
     * ✅ Why Do We Need an Abstract Class?

        Abstract classes are used when:

        ✔ We want common functionality for child classes
        ✔ But also need different/forced implementation for some methods
        ✔ We want to provide partial implementation (some methods defined, some not)
        ✔ The class should not be created as an object
     */
    public class AbstractClass
    {
        public abstract class Bank
        {
            public void OpenAccount()
            {
                Console.WriteLine("Open Saving Account");
            }
            public abstract void LaonInterestRate();
        }

        public class SBI : Bank
        {
            public override void LaonInterestRate()
            {
                Console.WriteLine("The loan interest rate is 8%");
            }
        }

        public class HDFC : Bank
        {
            public override void LaonInterestRate()
            {
                Console.WriteLine("The loan interest rate is 9%");
            }
        }
    }
}
