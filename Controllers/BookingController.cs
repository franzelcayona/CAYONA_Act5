using Microsoft.AspNetCore.Mvc;
using CAYONA_Act4.Models;
using CAYONA_Act4.Data;

namespace CAYONA_Act4.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Booking()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Submit(Booking booking)
        {
            if (ModelState.IsValid)
            {
                _context.Bookings.Add(booking);
                _context.SaveChanges();

                return View("Success", booking);
            }

            return View("Booking");
        }

        public IActionResult Success(Booking booking)
        {
            return View(booking);
        }

        public IActionResult Admin()
        {
            var bookings = _context.Bookings.ToList();
            return View(bookings);
        }

        public IActionResult Edit(int id)
        {
            var booking = _context.Bookings.Find(id);

            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        [HttpPost]
        public IActionResult Edit(Booking booking)
        {
            if (ModelState.IsValid)
            {
                _context.Bookings.Update(booking);
                _context.SaveChanges();

                return RedirectToAction("Admin");
            }

            return View(booking);
        }

        public IActionResult Delete(int id)
        {
            var booking = _context.Bookings.Find(id);

            if (booking == null)
            {
                return NotFound();
            }

            _context.Bookings.Remove(booking);
            _context.SaveChanges();

            return RedirectToAction("Admin");
        }
    }
}