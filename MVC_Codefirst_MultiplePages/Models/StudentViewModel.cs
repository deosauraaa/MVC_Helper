using Microsoft.AspNetCore.Mvc.Rendering;

namespace MVC_Codefirst_MultiplePages.Models
{
    public class StudentViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool IsSubscribed { get; set; }
        public string SchoolName { get; set; }  
        public string SubjectsSelected { get; set; }

        public int SchoolId { get; set; }
        public List<SelectListItem> Schools { get; set; }

        public List<int> Subjects { set; get; }
        public List<SelectListItem> SubjectList { get; set; }
    }
}
