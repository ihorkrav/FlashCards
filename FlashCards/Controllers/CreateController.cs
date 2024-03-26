using DataAccess.Data;
using DataAccess.Data.Entities;
using FlashCards.Migrations;
using FlashCards.Validators;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.ComponentModel;
using System.Data;
using System.Reflection.Metadata;

namespace FlashCards.Controllers
{

    public class CreateController : Controller
    {
        private readonly DeckDbContext ctx;

        public CreateController(DeckDbContext ctx) // Dependency Injection
        {
            this.ctx = ctx;
        }
        public IActionResult Index()
        {
            DeckData data = new DeckData();  
            data.Cards.Add(new Card());
            
            return View(data.Deck);
        }
       
        //Adding new deck to the database and redirectiong to Edit View
        [HttpPost]
        public IActionResult CreateDeck(string title)
        {
                Deck deck = new Deck();
            try
            { 
                deck.Title = title;
                if (deck.Title != null)
                {
                    ctx.Decks.Add(deck);
                    ctx.SaveChanges();
                    return RedirectToAction("Index", "Home");
                }
                else throw new Exception();

            }
            catch (Exception)
            {
                DeckValidator validationRules = new DeckValidator(deck);
                return RedirectToAction("Index");
            }
        }
       
    }
}
