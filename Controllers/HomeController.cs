using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MvcTodoApp.Models;

namespace MvcTodoApp.Controllers;

public class HomeController : Controller
{
    public static List<TaskItem> tasks = new List<TaskItem>
    {
        new TaskItem {ID = 1, Title= "Practice MVC Design Pattern", IsComplete = false}, 
        new TaskItem {ID = 2, Title= "Practice N-Tier Architecture", IsComplete = false},
        new TaskItem {ID= 3, Title= "Practice Git", IsComplete= false}
    };
    public IActionResult Index()
    {
        return View(tasks);
    }

    [HttpPost]
    public IActionResult AddTask(string title)
    {
        if (!string.IsNullOrEmpty(title))
        {
            int newId = tasks.Max(t => t.ID) + 1;
            TaskItem newTask = new() { ID = newId, Title=title, IsComplete = false};
            tasks.Add(newTask);
        }
        return RedirectToAction("Index");
    }
    [HttpPost]
    public IActionResult CompleteTask(int id)
    {
        var task = tasks.FirstOrDefault(t => t.ID == id);
        if(task != null)
            task.IsComplete = true;
        return RedirectToAction("Index");
    }
    [HttpPost]
    public IActionResult EditTask(int id, string newTitle)
    {
        Console.WriteLine("hi");
        var task = tasks.FirstOrDefault(t => t.ID == id);
        if(task != null && !string.IsNullOrWhiteSpace(newTitle)){
            task.Title = newTitle;
            Console.WriteLine("reached here");    
        }
        return RedirectToAction("Index");
    }
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
