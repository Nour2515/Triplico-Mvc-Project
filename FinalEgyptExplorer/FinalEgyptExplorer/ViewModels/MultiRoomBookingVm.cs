using System;
using System.Collections.Generic;

namespace FinalEgyptExplorer.ViewModels
{
    public class MultiRoomBookingVm
    {
        public DateTime CheckInDate { get; set; } = DateTime.Today;

        public List<RoomBookingDetail> Rooms { get; set; } = new List<RoomBookingDetail>();

        public decimal TotalPrice
        {
            get
            {
                decimal total = 0;
                if (Rooms != null)
                {
                    foreach (var room in Rooms)
                    {
                        total += room.PricePerNight * room.NumberOfNights;
                    }
                }
                return total;
            }
        }
    }

    public class RoomBookingDetail
    {
        public int RoomId { get; set; }
        public string RoomType { get; set; }
        public decimal PricePerNight { get; set; }
        public int Capacity { get; set; }
        public int NumberOfNights { get; set; } 
        public int NumberOfPersons { get; set; }
    }
}
