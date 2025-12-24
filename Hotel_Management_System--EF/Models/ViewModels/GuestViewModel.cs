using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Hotel_Management_System__EF.Models.ViewModels
{
    public class GuestViewModel
    {
        public GuestViewModel()
        {
            this.RoomList = new List<int>();
        }
        public int GuestId { get; set; }

        [Required, StringLength(50), Display(Name = "Guest Name")]
        public string GuestName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        [Required, Display(Name = "Check_In_Date"), DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }
        public bool Confirm { get; set; }
        public string Picture { get; set; }

        [Display(Name = "Picture File")]
        public HttpPostedFileBase PictureFile { get; set; }

        public List<int> RoomList { get; set; }
    }
   
}