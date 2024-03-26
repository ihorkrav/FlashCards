using DataAccess.Data;
using DataAccess.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FlashCards.Controllers
{
    public class LearnController : Controller
    {
        private readonly DeckDbContext ctx;
     

        public LearnController(DeckDbContext ctx) // Dependency Injection
        {
            this.ctx = ctx;
        }
        public IActionResult Index(int Id)
        {

            DeckData data = new DeckData();
            data.Deck = ctx.Decks.Find(Id);
            var cards = ctx.Cards;
            data.Cards = ctx.Cards.Where(d => d.DeckID == Id).ToList();
            
            return View(data);
        }
        public IActionResult Next(int id)
        {
            return RedirectToAction("Index", new {Id=id});
        }
        public IActionResult Back()
        {
            return RedirectToAction("Index", "Home");
        }
        
        
        
    }
}
