using FluentValidation;
using DataAccess.Data.Entities;
namespace FlashCards.Validators
{
    public class DeckValidator : AbstractValidator<Deck>
    {
        public DeckValidator()
        {
            RuleFor(x => x.Title).NotEmpty();
        }
    }
}
