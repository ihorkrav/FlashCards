using FluentValidation;
using DataAccess.Data.Entities;
namespace FlashCards.Validators
{
    public class CardValidator : AbstractValidator<Card>
    {
        public CardValidator()
        {
            RuleFor(x => x.FrontData).NotEmpty();
            RuleFor(x => x.BackData).NotEmpty();

        }
    }
}
