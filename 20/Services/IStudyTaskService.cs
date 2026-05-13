using pr19.Models;
using System.Collections.Generic;

namespace pr19.Services
{
    public interface IStudyTaskService
    {
        List<StudyTaskViewModel> GetTasks();
        void AddTask(StudyTaskViewModel task);
    }
}