using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReactRealTimeTasks.Data
{
    public class TaskItemRepository
    {
        private readonly string _connectionString;
        public TaskItemRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<TaskItem> GetTaskItems()
        {
            using var context = new RealTimeTasksDataContext(_connectionString);
            return context.TaskItems.Include(t => t.User).Where(t => !t.IsCompleted).ToList();
        }

        public void AddTask(TaskItem task)
        {
            using var context = new RealTimeTasksDataContext(_connectionString);
            context.TaskItems.Add(task);
            context.SaveChanges();
        }

        public void ReserveTask(int taskId, int userId)
        {
            using var context = new RealTimeTasksDataContext(_connectionString);
            context.TaskItems.FirstOrDefault(t => t.Id == taskId).HandledBy = userId;
            context.SaveChanges();
        }

        public void CompleteTask(int taskId)
        {
            using var context = new RealTimeTasksDataContext(_connectionString);
            context.TaskItems.FirstOrDefault(t => t.Id == taskId).IsCompleted = true;
            context.SaveChanges();
        }

        public TaskItem GetTaskById(int id)
        {
            using var context = new RealTimeTasksDataContext(_connectionString);
            return context.TaskItems.Include(t => t.User).FirstOrDefault(task => task.Id == id);
        }
    }
}
