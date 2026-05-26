namespace MvcTodoApp.Models{
    public class TaskItem
    {
        public int ID {get; set;}
        public required string Title {get; set;}
        public bool IsComplete {get; set;}
        
    }
}