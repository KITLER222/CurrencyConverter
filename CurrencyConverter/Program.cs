using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ввведите название валюты");
            string fromStr = Console.ReadLine();

            Console.WriteLine("Введите валюту, в которую нужно перевести");
            string toStr = Console.ReadLine();

            Console.WriteLine("Введите сумму для конвертации");
            string amtStr = Console.ReadLine();

            try
            {
                var from = MapCurrency(fromStr);
                var to = MapCurrency(toStr);

                var ci = CultureInfo.InvariantCulture;
                double amount = double.Parse(amtStr, ci);

                double result = Convert(from, to, amount);
                Console.WriteLine(result.ToString(ci));
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Unknown currency");
            }
        }

        static Currency1 MapCurrency(string s)
        {
            switch (s) 
            {
                case "USD":
                    return Currency1.USD;
                case "EUR":
                    return Currency1.EUR;
                case "GBR":
                    return Currency1.USD;
                default:
                    throw new ArgumentException("Unknown currency");
            }
        }

        static double Convert(Currency1 from, Currency1 to, double amount)
        {
            if (from == to)
                return amount;

            switch (from) 
            {
                case Currency1.USD:
                    return to == Currency1.USD ? amount * 0.9
                        :to == Currency1.GBP ? amount * 0.78
                        :amount;

                case Currency1.EUR:
                    return to == Currency1.USD ? amount * 1.11
                        :to == Currency1.GBP ? amount * 0.86
                        :amount;

                case Currency1.GBP:
                    return to == Currency1.USD ? amount * 1.28
                        :to == Currency1.USD ? amount * 1.28
                        :to  == Currency1.EUR ? amount * 1.16
                        :amount;

                default:
                    return amount;
            }
        }
    }
}
