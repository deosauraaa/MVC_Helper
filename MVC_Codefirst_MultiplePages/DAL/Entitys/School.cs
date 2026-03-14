using Microsoft.AspNetCore.Antiforgery;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MVC_Codefirst_MultiplePages.DAL.Entitys
{
    [PrimaryKey(nameof(Id))]
    public class School
    {
        public int Id { get; set; }
        [Required, MaxLength(30)]
        public string Name { get; set; }
        [Required, MaxLength(120)]
        public string Description { get; set; }


         public virtual ICollection<Student> Student { get; set; }

    }
}
