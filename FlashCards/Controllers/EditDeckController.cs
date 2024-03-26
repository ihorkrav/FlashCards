using DataAccess.Data;
using DataAccess.Data.Entities;
using FlashCards.Migrations;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Reflection.Metadata;

namespace FlashCards.Controllers
{
    
    public class EditDeckController : Controller
    {
        private readonly DeckDbContext ctx;

        public EditDeckController( DeckDbContext ctx) // Dependency Injection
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
        [HttpPost]
        public IActionResult Add(string FrontData, string BackData, int DeckID)
        {            
            Card card = new Card();
            card.FrontData = FrontData;             
            card.BackData = BackData;
            card.DeckID = DeckID;
            ctx.Cards.Add(card);
            Deck deck = ctx.Decks.Find(DeckID);
            deck.AmountOfCards++;
            ctx.Update(deck);
            ctx.SaveChanges();
            return RedirectToAction("Index", new { Id = DeckID });
        }
        public IActionResult Delete(int id )
        {
            ctx.Cards.Remove(ctx.Cards.Where(c=>c.Id == id).FirstOrDefault());
            int deckId = ctx.Cards.Where(c => c.Id == id).FirstOrDefault().DeckID;
            Deck deck = ctx.Decks.Find(deckId);
            deck.AmountOfCards--;
            ctx.Update(deck);
            ctx.SaveChanges();
            return RedirectToAction("Index", new { Id =  deckId});
        }

        [HttpPost]
        //Saving Changes in the card
        public IActionResult Save(int Deck_id, int Card_id, string front, string back)
        {
            Card card = ctx.Cards.Where(c => c.Id == Card_id).First();
            card.FrontData = front;
            card.BackData= back;
            ctx.Update(card);
            ctx.SaveChanges();
            return RedirectToAction("Index", new { Id = Deck_id });
            
        }
        [HttpPost]
        //Saving changes in the title
        public IActionResult SaveTitle(int id, string title)
        {
            ctx.Decks.Find(id).Title = title;
            ctx.SaveChanges();
            return RedirectToAction("Index", new { Id = id });
        }
      
    }
}
