using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Library_system.Data;
using Library_system.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace Library_system.Controllers
{
    public class LoansController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoansController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Loans
        [Authorize(Roles = "Librarian, Patron, Admin")]
        public async Task<IActionResult> Index()
        {
            var loans = _context.Loan
                .Include(l => l.Book)
                .Include(l => l.Patron);
            return View(await loans.ToListAsync());
        }

        // GET: Loans/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var loan = await _context.Loan
                .Include(l => l.Book)
                .Include(l => l.Patron)
                .FirstOrDefaultAsync(m => m.LoanId == id);

            if (loan == null) return NotFound();

            return View(loan);
        }

        // GET: Loans/LoanBook
        public IActionResult LoanBook()
        {
            ViewData["Books"] = new SelectList(
                _context.Book
                    .Where(b => !_context.Loan.Any(l => l.BookId == b.BookId && l.LoanStatus == Loan_Status.Active)),
                "BookId",
                "Title"
            );

            ViewData["Patrons"] = new SelectList(_context.Patron, "PatronId", "Name");

            return View();
        } 

        // POST: Loans/LoanBook
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoanBook([Bind("BookId,PatronId")] Loan loan)
        {
            if (ModelState.IsValid)
            {
                loan.LoanDate = DateTime.Now;
                loan.DueDate = loan.LoanDate.AddDays(14); // 14 days = 2 weeks 
                loan.LoanStatus = Loan_Status.Active;

                _context.Add(loan);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

        

            ViewData["Books"] = new SelectList(
                _context.Book
                    .Where(b => !_context.Loan.Any(l => l.BookId == b.BookId && l.LoanStatus == Loan_Status.Active)),
                "BookId",
                "Title"
            );
            ViewData["Patrons"] = new SelectList(_context.Patron, "PatronId", "Name");

            return View(loan);
        }

        
        // GET: Loans/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var loan = await _context.Loan.FindAsync(id);

            if (loan == null) return NotFound();

            return View(loan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LoanId,BookId,PatronId,LoanDate,DueDate,ReturnDate,LateFee,LoanStatus")] Loan loan)
        {
            if (id != loan.LoanId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (loan.LoanStatus == Loan_Status.Returned || loan.LoanStatus == Loan_Status.Overdue)
                    {
                        loan.ReturnDate = DateTime.Now;

                        // Calculate late fees if overdue
                        if (loan.DueDate < loan.ReturnDate)
                        {
                            var overdueDays = (loan.ReturnDate.Value - loan.DueDate).Days;
                            loan.LateFee = overdueDays * 2.0m; // $2 per overdue day
                            loan.LoanStatus = Loan_Status.Overdue;
                        }
                        else
                        {
                            loan.LoanStatus = Loan_Status.Returned;
                        }
                    }

                    _context.Update(loan);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LoanExists(loan.LoanId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(loan);
        }


        [HttpGet]
        public async Task<IActionResult> FilterBooks(string searchTerm)
        {
            var books = await _context.Book
                .Where(b => b.Title.Contains(searchTerm) &&
                            !_context.Loan.Any(l => l.BookId == b.BookId && l.LoanStatus == Loan_Status.Active))
                .Select(b => new { bookId = b.BookId, title = b.Title })
                .ToListAsync();

            return Json(books);
        }

        [HttpGet]
        public async Task<IActionResult> FilterPatrons(string searchTerm)
        {
            var patrons = await _context.Patron
                .Where(p => p.Name.Contains(searchTerm))
                .Select(p => new { patronId = p.PatronId, name = p.Name })
                .ToListAsync();

            return Json(patrons);
        }

        // GET: Loans/Search
        [HttpGet]
        public async Task<IActionResult> Search(string searchTerm)
        {
            var loans = await _context.Loan
                .Include(l => l.Book)
                .Include(l => l.Patron)
                .Where(l =>
                    (l.Book.Title.Contains(searchTerm) || l.Patron.Name.Contains(searchTerm))
                )
                .ToListAsync();

            return View("Index", loans);
        }


        // GET: Loans/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var loan = await _context.Loan
                .Include(l => l.Book)
                .Include(l => l.Patron)
                .FirstOrDefaultAsync(m => m.LoanId == id);

            if (loan == null) return NotFound();

            return View(loan);
        }

        // POST: Loans/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var loan = await _context.Loan.FindAsync(id);

            if (loan != null)
            {
                _context.Loan.Remove(loan);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool LoanExists(int id)
        {
            return _context.Loan.Any(e => e.LoanId == id);
        }

        // GET: Loans/FilterByStatus
        [Authorize(Roles = "Librarian, Patron, Admin")]
        public async Task<IActionResult> FilterByStatus(string status)
        {
            if (!Enum.TryParse(status, out Loan_Status loanStatus))
            {
                // Handle invalid status case
                return RedirectToAction("Index");
            }

            var filteredLoans = await _context.Loan
                .Include(l => l.Book) 
                .Include(l => l.Patron) 
                .Where(l => l.LoanStatus == loanStatus)
                .ToListAsync();

            return View("Index", filteredLoans);
        }



    }
}
