using ToDo_App;

Console.WriteLine("---------- To Do App ----------");
bool isLoaded = TodoList.LoadTasks();
if (!isLoaded)
{
    Console.WriteLine("Data can't be loaded");
    return;
}
int choice = -1;
while (choice != 4)
{
    Console.WriteLine(" 1- Add Task \n 2- Complete Task\n 3- Show All Tasks \n 4- Quit");
    int.TryParse(Console.ReadLine(),out choice);
  
       
    switch (choice)
    {
        case 1:
            Console.WriteLine("Enter New Task Name : ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Invalid Name, name can't be empty");
                continue;
            }
            Console.WriteLine("Enter Task Priority (Press Enter for default):");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                TodoList.Add(name);
                Console.WriteLine("Task Added Successfully .... ");
            }
            else
            {
               if(int.TryParse(input, out int priority) && priority > 0)
                {
                    TodoList.Add(name, priority);
                    Console.WriteLine("Task Added Successfully .... ");
                }
               
               else
                    Console.WriteLine("invalid priority");
            }
            
            break;
        case 2:
            Console.WriteLine("All Tasks : ");
            TodoList.Show();
            Console.WriteLine("Enter the number of task you want to complete : ");
            bool no = int.TryParse(Console.ReadLine(), out int n);
            if (no)
            {
                TodoList.Complete(n);
                Console.WriteLine("Task Completed Successfully ... ");
            }
            
            else
                Console.WriteLine("please enter a valid number ");
            break;
        case 3:
            Console.WriteLine("----- All Tasks -----");
            TodoList.Show();
            Console.WriteLine("------------------------\n");
            break;
        case 4:
            choice = 4;
            break;
        default:
            Console.WriteLine("Invalid Choice");
            break;
    }

}
