using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MemberClassPartOne
{
    internal class PlaneTicket
    {
        private string origin;
        private string destination;
        private int cost;
        private string currency;

        public string Origin
        {
            get { return origin; }
            set { origin = value; }
        }
        public string Destination
        {
            get { return destination; }
            set { destination = value; }
        }
        public int Cost
        {
            get { return cost; }
            set { cost = value; }
        }
        public string Currency
        {
            get { return currency; }
            set { currency = value; }
        }
        public void PrintSummary()
        {
            if (currency == "USD")
            {
                Console.WriteLine($"Origin\t\t: {origin}\nDestination\t: {destination}\nCost\t\t: {cost} ({currency})");
                Console.WriteLine($"Convert to Rupiah : {cost * 15000}");
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine($"Origin\t\t: {origin}\nDestination\t: {destination}\nCost\t\t: {cost} ({currency})");
                Console.WriteLine($"Convert to Dollar : {cost / 15000}");
                Console.WriteLine();
            }
        }
    }
}
