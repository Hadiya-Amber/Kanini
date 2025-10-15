using Microsoft.AspNetCore.Mvc.RazorPages;
using KaniniTrainingTracker.Models;
using KaniniTrainingTracker.Services;

public class IndexModel : PageModel
{
    private readonly ITrainingService _service;
    public List<TrainingSession> Sessions { get; set; }

    public IndexModel(ITrainingService service)
    {
        _service = service;
    }

    public void OnGet()
    {
        Sessions = _service.GetAllSessions();
    }
}
     