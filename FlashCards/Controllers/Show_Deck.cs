using DataAccess.Data;
using DataAccess.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FlashCards.Controllers
{
    public class Show_Deck : Controller
    { 
        private readonly DeckDbContext ctx;
        public Show_Deck(DeckDbContext ctx) // Dependency Injection
        {
            this.ctx = ctx;
        }
        public IActionResult Index(int Id)
        {
            DeckData data = new DeckData();
            data.Deck = ctx.Decks.Find(Id);
            var cards = ctx.Cards;
            data.Cards = ctx.Cards.Where(d => d.DeckID == Id).ToList();
            if (data.Cards.Count() == 0)
            {
                data.Cards.Add(new Card());
            }
            return View(data);
          
        }
    }
}
