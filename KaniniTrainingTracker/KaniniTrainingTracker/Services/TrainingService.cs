using KaniniTrainingTracker.Models;
using KaniniTrainingTracker.Repository;
namespace KaniniTrainingTracker.Services
{
    public class TrainingService : ITrainingService
    {
        private readonly ITrainingRepository _repo;

        public TrainingService(ITrainingRepository repo)
        {
            _repo = repo;
        }

        public List<TrainingSession> GetAllSessions()
        {
            return _repo.GetAllSessions();
        }

        public List<Employee> GetEmployeesForSession(string sessionTitle)
        {
            return _repo.GetEmployeesBySession(sessionTitle);
        }
        public List<(Employee Employee, int Score, string SessionTitle)> GetTopScorers()
        {
            return _repo.GetTopScorers();
        }
        public TrainingSession? GetSessionById(int id)
        {
            return _repo.GetSessionById(id);
        }

        public List<(Employee Employee, int Score)> GetAttendeesWithScores(int sessionId)
        {
            return _repo.GetAttendeesWithScores(sessionId);
        }

    }
}