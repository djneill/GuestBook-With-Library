using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GuestBookLibrary.Models;
using GuestBookLibrary.Utilities;
namespace GuestBookLibrary.Services
{
    public class GuestInfo
    {
        public static void GetGuestInfo(List<GuestModel> guests)
        {
            string moreGuestComing = "";
            do
            {
                GuestModel guest = new GuestModel();

                guest.FirstName = GuestBookLibrary.Utilities.RequestInfo.GetInfoFromConsole("What is your first name? ");

                guest.LastName = GuestBookLibrary.Utilities.RequestInfo.GetInfoFromConsole("What is your last name? ");

                guest.MessageToHost = GuestBookLibrary.Utilities.RequestInfo.GetInfoFromConsole("What is your message to the host? ");

                moreGuestComing = GuestBookLibrary.Utilities.RequestInfo.GetInfoFromConsole("Are there more guest coming? (yes/no)");

                guests.Add(guest);
                Console.Clear();

            } while (
            moreGuestComing.ToLower() == "yes" ||
            moreGuestComing.ToLower() == "y"
            );
        }

        public static void ReturnGuestInfo(List<GuestModel> guests)
        {
            foreach (GuestModel guest in guests)
            {
                Console.WriteLine(guest.GuestInfo);
            }
        }


    }
}