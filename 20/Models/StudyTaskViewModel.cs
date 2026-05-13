using System;
using System.ComponentModel.DataAnnotations;

namespace pr19.Models
{
    public class StudyTaskViewModel
    {
        [Required(ErrorMessage = "Введите тему")]
        public string Subject { get; set; } = "";

        [Required(ErrorMessage = "Введите срок сдачи")]
        [DataType(DataType.Date)]
        public DateTime Deadline { get; set; }

        [Required(ErrorMessage = "Введите приоритет")]
        public int Priority { get; set; }
    }
}