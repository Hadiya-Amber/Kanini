using KaniniTrainingTracker.Models;
using KaniniTrainingTracker.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class ViewEmployeesModel : PageModel
{
    private readonly ITrainingService _service;
    public List<Employee> Employees { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Title { get; set; }

    public ViewEmployeesModel(ITrainingService service)
    {
        _service = service;
    }

    public void OnGet()
    {
        if (!string.IsNullOrEmpty(Title))
        {
            Employees = _service.GetEmployeesForSession(Title);
        }
        else
        {
            Employees = new List<Employee>();
        }
    }
}
