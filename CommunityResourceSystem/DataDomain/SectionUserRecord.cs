using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    public class SectionUserRecord
    {
        public string SectionID { get; set; }
        public string UserID { get; set; }
        [Required]
        public char LetterGrade { get; set; }
        public DateOnly FinishedOn { get; set; }
        [Required]
        public string Result { get; set; }
    }
}
