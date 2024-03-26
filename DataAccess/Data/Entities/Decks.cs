using System.ComponentModel.DataAnnotations;

namespace DataAccess.Data.Entities
{
    public class Deck
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Please enter Title")]
        public string Title { get; set; }
        public int AmountOfCards { get; set; }
    }
}
