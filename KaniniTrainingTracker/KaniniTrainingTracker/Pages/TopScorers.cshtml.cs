using KaniniTrainingTracker.Models;
using KaniniTrainingTracker.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KaniniTrainingTracker.Pages
{
    public class TopScorersModel : PageModel
    {
        private readonly ITrainingService _service;

        public List<(Employee Employee, int Score, string SessionTitle)> TopScorers { get; set; }

        public TopScorersModel(ITrainingService service)
        {
            _service = service;
        }

        public void OnGet()
        {
            TopScorers = _service.GetTopScorers();
        }
    }

}
