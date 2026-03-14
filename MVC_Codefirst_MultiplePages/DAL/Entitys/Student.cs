using System.ComponentModel.DataAnnotations;

namespace MVC_Codefirst_MultiplePages.DAL.Entitys
{
    public class Student
    {
        public int Id { get; set; }
        [Required, StringLength(200)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, Phone, StringLength(12)]
        public string Phone { get; set; }

        public bool IsSubscribed { get; set; }

        //Foreign key one-to-one
        public int ScoolId { get; set; }
        
        public virtual School School { get; set; }


        //Foreign key Many-to-many
        public virtual ICollection<Subjects> Subjects { get; set; }
    }
}
