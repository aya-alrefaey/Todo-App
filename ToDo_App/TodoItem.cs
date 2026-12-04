using System;
using System.Collections.Generic;
using System.Text;

namespace ToDo_App
{
    public class TodoItem
    {
        public string Title { get; set; } = "";
        public bool IsDone { get; set; }
        public int Priority { get; set; }

        public TodoItem(string title, int Priority = 1)
        {
            this.Title = title;
            this.Priority = Priority;
            IsDone = false;
        }

        public void Complete()
        {
            IsDone = true;
        }
    }


}
