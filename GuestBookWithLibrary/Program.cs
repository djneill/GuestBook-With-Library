

using System.Runtime.CompilerServices;
using GuestBookLibrary.Models;
using GuestBookLibrary.Utilities;
using GuestBookLibrary.Services;

List<GuestModel> guests = new List<GuestModel>();


GuestBookLibrary.Services.GuestInfo.GetGuestInfo(guests);

GuestBookLibrary.Services.GuestInfo.ReturnGuestInfo(guests);

