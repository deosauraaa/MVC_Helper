using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace MVC_Codefirst_MultiplePages.Models
{
    public class UDCViewModel
    {
        public int Id { get; set; }
        [Required, MaxLength(50)]
        public string Value { get; set; }
        [Required, MaxLength(150)]
        public string Description { get; set; }
        [AllowNull]
        public int? ParentId { get; set; }
        public string Parent { get; set; }
        public bool IsParent { get; set; }

        public List<SelectListItem> Parents { get; set; }
    }
}
