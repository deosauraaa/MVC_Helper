using Microsoft.EntityFrameworkCore;

namespace MVC_Codefirst_MultiplePages.DAL.Entitys
{
    [PrimaryKey(nameof(Id))]
    public class Subjects
    {
        public int Id { get; set; }

        //for many-to-many
        public int StudentId { get; set; }
        public int SubjectId { get; set; }

        // For many-to-many relationship
        public virtual Student Student { get; set; }
        public virtual UDC UDC {  get; set; }
    }
}
