using System.ComponentModel.DataAnnotations;

namespace DataAccess.Data.Entities
{
    public class Card
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Please enter front data")]
        public string? FrontData { get; set; }
        public string? FrontImg { get; set; }
        [Required(ErrorMessage = "Please enter backdata")]
        public string? BackData { get; set; }
        public string? BackImg { get; set; }
        public int Priority { get; set; }
        public int DeckID { get; set; }
    }
}
