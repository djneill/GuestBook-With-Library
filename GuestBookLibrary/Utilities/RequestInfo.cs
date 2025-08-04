using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GuestBookLibrary.Utilities
{
    public class RequestInfo
    {
        public static string GetInfoFromConsole(string message)
        {
            Console.Write(message);
            string output = Console.ReadLine();
            return output;
        }
    }
}