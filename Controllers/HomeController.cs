using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using Microsoft.AspNetCore.Mvc;
using SpendSmart.Models;

namespace SpendSmart.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly SpendSmartDbContext _context;
        

        

        public HomeController(ILogger<HomeController> logger , SpendSmartDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Expenses()
        {
            var AllExpenses = _context.Expenses.ToList();

            var totalExpenses = AllExpenses.Sum(x => x.Value);
            ViewBag.Expenses = totalExpenses;
            return View(AllExpenses);
        }
        public IActionResult CreateEditExpense(int? id )
            
        {
            if( id != null)
            {
                var expenseDb = _context.Expenses.SingleOrDefault(expenses => expenses.Id == id);
                return View(expenseDb);
            }
               
            return View();
        }
        public IActionResult DeleteExpense(int id)
        {
            var expenseDb = _context.Expenses.SingleOrDefault( expenses => expenses.Id == id);
            _context.Expenses.Remove (expenseDb);
            _context.SaveChanges();
            return RedirectToAction("Expenses");
        }
        public IActionResult CreateEditExpenseForm( Expense model)
        {

          
            if (model.Id == 0)
            {
                _context.Expenses.Add(model);
            }
           
            else
            {
                _context.Expenses.Update(model);
            }

                _context.SaveChanges();

            return RedirectToAction("Expenses");
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
