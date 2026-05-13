using pr19.Models;
using System.Collections.Generic;
using System.Linq;

namespace pr19.Services
{
    public class StudyTaskService : IStudyTaskService
    {
        private static List<StudyTaskViewModel> tasks =
            new List<StudyTaskViewModel>()
        {
            new StudyTaskViewModel
            {
                Subject = "Математика",
                Deadline = System.DateTime.Now.AddDays(2),
                Priority = 1
            },

            new StudyTaskViewModel
            {
                Subject = "Физика",
                Deadline = System.DateTime.Now.AddDays(5),
                Priority = 2
            }
        };

        public List<StudyTaskViewModel> GetTasks()
        {
            return tasks
                .OrderBy(t => t.Deadline)
                .ThenBy(t => t.Priority)
                .ToList();
        }

        public void AddTask(StudyTaskViewModel task)
        {
            tasks.Add(task);
        }
    }
}