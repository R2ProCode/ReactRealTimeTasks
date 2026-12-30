using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using ReactRealTimeTasks.Data;
using ReactRealTimeTasks.Web.Models;

namespace ReactRealTimeTasks.Web
{
    [Authorize]
    public class TasksHub : Hub
    {
        private readonly string _connectionString;

        public TasksHub(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConStr");
        }

        public void NewTaskItem(TaskItem taskItem)
        {
            var repo = new TaskItemRepository(_connectionString);
            taskItem.IsCompleted = false;
            repo.AddTask(taskItem);
            Clients.All.SendAsync("newTask", taskItem);
        }

        public void Login()
        {
            var repo = new TaskItemRepository(_connectionString);
            Clients.Caller.SendAsync("currentTasks", repo.GetTaskItems());
        }

        public void ReserveTask(int taskId)
        {
            var repo = new TaskItemRepository(_connectionString);

            var task = repo.GetTaskById(taskId); ;
            if (task == null || task.HandledBy != null)
            {
                return;
            }

            var user = GetCurrentUser();
            repo.ReserveTask(taskId, user.Id);
            Clients.All.SendAsync("currentTasks", repo.GetTaskItems());
        }

        public void CompleteTask(int taskId)
        {
            var repo = new TaskItemRepository(_connectionString);
            var user = GetCurrentUser();
            var task = repo.GetTaskById(taskId); ;

            if (task.HandledBy != user.Id)
            {
                return;
            }

            repo.CompleteTask(taskId);
            Clients.All.SendAsync("currentTasks", repo.GetTaskItems());
        }

        private User GetCurrentUser()
        {
            var userRepo = new UserRepository(_connectionString);
            var user = userRepo.GetByEmail(Context.User.Identity.Name);
            return user;
        }
    }
}
