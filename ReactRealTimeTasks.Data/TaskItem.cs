using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace ReactRealTimeTasks.Data
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public int? HandledBy { get; set; }
        public bool IsCompleted { get; set; }

        [ForeignKey(nameof(HandledBy))]
        public User User { get; set; }
    }
}
