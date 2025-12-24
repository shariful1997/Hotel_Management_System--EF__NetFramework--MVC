using Hotel_Management_System__EF.Models;
using Hotel_Management_System__EF.Models.ViewModels;
using PagedList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Hotel_Management_System__EF.Controllers
{
    public class GuestsController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();
        [Authorize]
        public ActionResult Index(string searchString, int? page)
        {
            int pageSize = 2;
            int pageNumber = (page ?? 1);

            var guests = db.Guests.Include(c => c.booking.Select(b => b.Room)).OrderByDescending(x => x.GuestId).AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                guests = guests.Where(x => x.GuestName.Contains(searchString));
                ViewBag.SearchString = searchString;
            }
            return View(guests.ToPagedList(pageNumber, pageSize));
        }

        public ActionResult AddNewRoom(int? id)
        {
            ViewBag.Rooms = new SelectList(db.Rooms.ToList(), "RoomId", "RoomType", (id != null) ? id.ToString() : "");
            return PartialView("_addNewRoom");
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GuestViewModel guestVM, int[] RoomId)
        {
            if (ModelState.IsValid)
            {
                Guest guest = new Guest()
                {
                    GuestName = guestVM.GuestName,
                    Phone = guestVM.Phone,
                    Email = guestVM.Email,
                    Address = guestVM.Address,
                    CheckInDate = guestVM.CheckInDate,
                    PaymentMethod = guestVM.PaymentMethod,
                    Status = guestVM.Status,
                    Confirm = guestVM.Confirm
                };

                //For Image
                HttpPostedFileBase file = guestVM.PictureFile;
                if (file != null)
                {
                    string filePath = Path.Combine("/Images/", DateTime.Now.Ticks.ToString() + Path.GetExtension(file.FileName));
                    file.SaveAs(Server.MapPath(filePath));
                    guest.Picture = filePath;
                }

                foreach (var item in RoomId)
                {
                    Booking booking = new Booking()
                    {
                        Guest = guest,
                        GuestId = guest.GuestId,
                        RoomId = item
                    };
                    db.Bookings.Add(booking);
                }
                db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View();
        }

        public ActionResult Edit(int? id)
        {
            Guest guest = db.Guests.First(x => x.GuestId == id);
            var clientRooms = db.Bookings.Where(x => x.GuestId == id).ToList();
            GuestViewModel guestVM = new GuestViewModel()
            {
                GuestId = guest.GuestId,
                GuestName = guest.GuestName,
                Phone = guest.Phone,
                Email = guest.Email,
                Address = guest.Address,
                CheckInDate = guest.CheckInDate,
                PaymentMethod = guest.PaymentMethod,
                Picture = guest.Picture,
                Status = guest.Status,
                Confirm = guest.Confirm
            };
            if (clientRooms.Count() > 0)
            {
                foreach (var item in clientRooms)
                {
                    guestVM.RoomList.Add(item.RoomId);
                }
            }
            return View(guestVM);
        }

        [HttpPost]
        public ActionResult Edit(GuestViewModel guestVM, int[] RoomId)
        {
            if (ModelState.IsValid)
            {
                Guest guest = new Guest()
                {
                    GuestId = guestVM.GuestId,
                    GuestName = guestVM.GuestName,
                    Phone = guestVM.Phone,
                    Email = guestVM.Email,
                    Address = guestVM.Address,
                    CheckInDate = guestVM.CheckInDate,
                    PaymentMethod = guestVM.PaymentMethod,
                    Status = guestVM.Status,
                    Confirm = guestVM.Confirm
                };
                //For Image
                HttpPostedFileBase file = guestVM.PictureFile;
                if (file != null)
                {
                    string filePath = Path.Combine("/Images/", DateTime.Now.Ticks.ToString() + Path.GetExtension(file.FileName));
                    file.SaveAs(Server.MapPath(filePath));
                    guest.Picture = filePath;
                }
                else
                {
                    guest.Picture = guestVM.Picture;
                }

                var existRoomEntry = db.Bookings.Where(x => x.GuestId == guest.GuestId).ToList();
                //for Delete Room
                foreach (var booking in existRoomEntry)
                {
                    db.Bookings.Remove(booking);
                }
                //Add Room
                foreach (var item in RoomId)
                {
                    Booking booking = new Booking()
                    {
                        GuestId = guest.GuestId,
                        RoomId = item
                    };
                    db.Bookings.Add(booking);
                }
                db.Entry(guest).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View();
        }

        public ActionResult Delete(int? id)
        {
            if (id != null)
            {
                var guest = db.Guests.FirstOrDefault(x => x.GuestId == id);
                var bookingInfo = db.Bookings.FirstOrDefault(x => x.GuestId == id);

                db.Bookings.Remove(bookingInfo);
                db.Guests.Remove(guest);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Index");
        }
    }
}
