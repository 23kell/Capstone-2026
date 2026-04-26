using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    public class SectionUserViewModel
    {
        [Display(Name = "Section")]
        public string SectionID { get; set; }
        public string UserID { get; set; }
        public string GivenName { get; set; }
        public string FamilyName { get; set; }
        [Display(Name = "Grade")]
        public char LetterGrade { get; set; }
        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; }
        [Display(Name = "Updated At")]
        public DateTime UpdatedAt { get; set; }
        public bool Active { get; set; }

    }
}
