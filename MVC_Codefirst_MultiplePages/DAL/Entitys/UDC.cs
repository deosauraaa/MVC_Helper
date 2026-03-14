using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace MVC_Codefirst_MultiplePages.DAL.Entitys
{
    [PrimaryKey(nameof(Id))]
    public class UDC
    {
        public int Id { get; set; }
        [Required, MaxLength(50)]
        public string Value { get; set; }
        [Required, MaxLength(150)]
        public string Description { get; set; }
        [AllowNull]
        public int? ParentId { get; set; }

        public bool IsParent { get; set; }


        // For making relation within same table
        public UDC Parent {  get; set; }
        public ICollection<UDC> Children { get; set; }


        // For making relationsheep Many-To-Many
        public ICollection<Subjects> Subjects { get; set; }

    }
}
