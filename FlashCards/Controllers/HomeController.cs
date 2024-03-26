using DataAccess.Data;
using FlashCards.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace FlashCards.Controllers
{
    public class HomeController : Controller
    {
        private readonly DeckDbContext dbc;
       
        public HomeController( DeckDbContext dbc)
        {
            this.dbc = dbc;
        }

        public IActionResult Index()
        {
            var decks = dbc.Decks.ToList();
            return View(decks);
        }

        public IActionResult Learn(int id)
        {
           return RedirectToAction("Index", "Learn", new { Id = id });
        }
        public IActionResult Edit(int id)
        {
           return RedirectToAction("Index", "EditDeck", new { Id = id });
        }

        public IActionResult View(int id)
        {
            return RedirectToAction("Index", "Show_Deck", new { Id = id });
        }

        public IActionResult Create()
        {
            int id = dbc.Decks.Last().Id+1;
            return RedirectToAction("Index", "EditDeck", new { Id = id });

        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}