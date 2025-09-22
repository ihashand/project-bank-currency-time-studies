using System;

namespace zad2
{
    public partial class Bank
    {
        /// <summary>
        /// Just display info about options in menu.
        /// </summary>
        /// <param name="balance">Balance of our account</param>
        /// <returns></returns>
        public string MenuOptions(ref decimal balance)
        {
            Console.WriteLine("Stan konta: " + balance);
            Console.WriteLine("Wpisz co chcesz zrobić:");
            Console.WriteLine("a - uznanie na koncie");
            Console.WriteLine("b - potrącenie na koncie");
            Console.WriteLine("c - przelew walutowy");
            Console.WriteLine("d - aby wyjść");
            string a = Console.ReadLine();
            Console.Clear();
            return a;
        }

        /// <summary>
        /// All bank operations in one with veriables
        /// </summary>
        /// <param name="operationValue">Amount adding to account</param>
        /// <param name="operationType">Choice of operation, add, minus or exit</param>
        /// <param name="debetLimit">Set debet limit</param>
        /// <param name="balance">Balance of our account</param>
        /// <returns></returns>
        public bool BankOperation(decimal operationValue, string operationType, int dayOfMonth, ref decimal debetLimit, ref decimal balance)
        {
            switch (operationType)
            {
                case "a":

                    balance += operationValue;
                    break;

                case "b":

                    if (balance >= operationValue)
                    {
                        balance -= operationValue;
                    }
                    else
                    {
                        if (debetLimit == 0)
                        {
                            Console.WriteLine("\r\nError - nie ma możliwości debetu\r\n");
                        }
                        else
                        {
                            if (operationValue > debetLimit)
                            {
                                Console.WriteLine("\r\nError - nie ma możliwości debetu\r\n");
                            }
                            else
                            {
                                balance -= operationValue;
                                debetLimit -= operationValue;
                                DisplayInfo(debetLimit, balance, operationValue);
                            }
                        }
                    }
                    break;

                case "c":

                    Kantor kantor = new Kantor();
                    Console.WriteLine("Podaj rodzaj przelewu: \r\n1 - przelew wychodzący \r\n2 - przelew przychodzący");
                    string transferType = Console.ReadLine();

                    if (transferType == "1")
                    {
                        OutgoingTransfer(operationValue, kantor, ref balance, debetLimit, dayOfMonth - 1);
                    }
                    else
                    {
                        IncomingTransfer(operationValue, kantor, ref balance, dayOfMonth - 1);
                    }
                    break;

                case "d":

                    System.Environment.Exit(0);
                    break;

                default:

                    Console.WriteLine("błędny wybór!");
                    break;
            }

            return true;
        }

        private static void OutgoingTransfer(decimal addAmount, Kantor kantor, ref decimal balance, decimal debetLimit, int dayOfMonth)
        {
            Console.WriteLine("Proszę wybrać walute przelewu: \r\nDolar - 1\r\nEuro - 2\r\nFunt - 3\r\n");
            string currencyType = Console.ReadLine();
            if (currencyType == "1")
            {
                decimal actualDolarCurrency = kantor.getDolar(dayOfMonth);
                decimal afterKantorBalance = addAmount / actualDolarCurrency;
                if (balance - addAmount < 0 - debetLimit)
                {
                    Console.WriteLine("\r\nError - nie ma możliwości debetu\r\n");
                }
                else
                {
                    DisplayCurrencyInfo(addAmount, actualDolarCurrency, afterKantorBalance);
                    balance -= addAmount;
                }
            }
            else if (currencyType == "2")
            {
                decimal actualEuroCurrency = kantor.getEuro(dayOfMonth);
                decimal afterKantorBalance = addAmount / actualEuroCurrency;
                if (balance - addAmount < 0 - debetLimit)
                {
                    Console.WriteLine("\r\nError - nie ma możliwości debetu\r\n");
                }
                else
                {
                    DisplayCurrencyInfo(addAmount, actualEuroCurrency, afterKantorBalance);
                    balance -= addAmount;
                }
            }
            else if (currencyType == "3")
            {
                decimal actualFuntCurrency = kantor.getFunt(dayOfMonth);
                decimal afterKantorBalance = addAmount / actualFuntCurrency;
                if (balance - addAmount < 0 - debetLimit)
                {
                    Console.WriteLine("\r\nError - nie ma możliwości debetu\r\n");
                }
                else
                {
                    DisplayCurrencyInfo(addAmount, actualFuntCurrency, afterKantorBalance);
                    balance -= addAmount;
                } 
            }
            else
            {
                Console.WriteLine("\r\nError - nie ma możliwości debetu\r\n");
            }
        }

        private static void IncomingTransfer(decimal addAmount, Kantor kantor, ref decimal balance, int dayOfMonth)
        {
            Console.WriteLine("Proszę wybrać walute przelewu: \r\nDolar - 1\r\nEuro - 2\r\nFunt - 3\r\n");
            string currencyType = Console.ReadLine();
            if (currencyType == "1")
            {
                decimal actualDolarCurrency = kantor.getDolar(dayOfMonth);
                decimal afterKantorBalance = addAmount / actualDolarCurrency;
                DisplayCurrencyInfo(addAmount, actualDolarCurrency, afterKantorBalance);
                balance += afterKantorBalance;
            }
            else if (currencyType == "2")
            {
                decimal actualEuroCurrency = kantor.getEuro(dayOfMonth);
                decimal afterKantorBalance = addAmount / actualEuroCurrency;
                DisplayCurrencyInfo(addAmount, actualEuroCurrency, afterKantorBalance);
                balance += addAmount;
            }
            else if (currencyType == "3")
            {
                decimal actualFuntCurrency = kantor.getFunt(dayOfMonth);
                decimal afterKantorBalance = addAmount / actualFuntCurrency;
                DisplayCurrencyInfo(addAmount, actualFuntCurrency, afterKantorBalance);
                balance += addAmount;
            }
            else
            {
                Console.WriteLine("\r\nError - nie ma możliwości debetu\r\n");
            }
        }

        private static void DisplayCurrencyInfo(decimal addAmount, decimal actualDolarCurrency, decimal afterKantorBalance)
        {
            Console.Clear();
            Console.WriteLine("\r\nAktualny kurs: " + actualDolarCurrency +
                "\r\nKwota do przewalutowania: " + addAmount + "\r\nKwota po przewalutowywaniu: " + afterKantorBalance + "\r\n\r\n");
        }

        private void DisplayInfo(decimal debetLimit, decimal amount, decimal b)
        {
            Console.WriteLine("\r\n\r\nLimit debetu: " + debetLimit + " PLN");
            Console.WriteLine("Stan konta: " + amount + " PLN");
            Console.WriteLine("Kwota która miała zostać potrącona: " + b + " PLN\r\n\r\n");
        }
    }
}