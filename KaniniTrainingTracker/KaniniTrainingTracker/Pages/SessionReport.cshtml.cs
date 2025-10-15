using KaniniTrainingTracker.Models;
using KaniniTrainingTracker.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KaniniTrainingTracker.Pages
{
    public class SessionReportModel : PageModel
    {
        private readonly ITrainingService _service;

        public SessionReportModel(ITrainingService service)
        {
            _service = service;
        }

        public TrainingSession? Session { get; set; }

        public List<(Employee Employee, int Score)> Attendees { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public int SessionID { get; set; }

        public void OnGet()
        {
            Session = _service.GetSessionById(SessionID);
            Attendees = _service.GetAttendeesWithScores(SessionID);
        }
    }

}
