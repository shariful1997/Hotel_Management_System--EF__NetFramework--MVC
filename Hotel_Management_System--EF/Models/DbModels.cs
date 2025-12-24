using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Hotel_Management_System__EF.Models
{
    public class Room
    {
        public Room()
        {
            this.booking = new List<Booking>();
        }
        public int RoomId { get; set; }
        [Required, StringLength(50), Display(Name = "Room Types")]
        public string RoomType { get; set; }
        public bool IsAvailable { get; set; }

        public virtual ICollection<Booking> booking { get; set; }
    }
    public class Guest
    {
        public Guest()
        {
            this.booking = new List<Booking>();
        }
        public int GuestId { get; set; }

        [Required, StringLength(50), Display(Name = "Guest Name")]
        public string GuestName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        [Required, Display(Name = "Check_In_Date"), DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime CheckInDate { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }
        public bool Confirm { get; set; }
        public string Picture { get; set; }

        public virtual ICollection<Booking> booking { get; set; }
    }
    public class Booking
    {
        public int BookingId { get; set; }

        [ForeignKey("Guest")]
        public int GuestId { get; set; }

        [ForeignKey("Room")]
        public int RoomId { get; set; }
        //navigation property
        public virtual Guest Guest { get; set; }
        public virtual Room Room { get; set; }
    }
   
}