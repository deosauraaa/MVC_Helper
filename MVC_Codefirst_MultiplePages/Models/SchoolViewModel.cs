using System.ComponentModel.DataAnnotations;

namespace MVC_Codefirst_MultiplePages.Models
{
    public class SchoolViewModel
    {
        public int Id { get; set; }
        [Required, MaxLength(30)]
        public string Name { get; set; }
        [Required, MaxLength(120)]
        public string Description { get; set; }
    }
}
