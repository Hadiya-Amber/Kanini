using KaniniTrainingTracker.Models;

namespace KaniniTrainingTracker.Services
{

    public interface ITrainingService
    {
        List<TrainingSession> GetAllSessions();
        List<Employee> GetEmployeesForSession(string sessionTitle);
        List<(Employee Employee, int Score, string SessionTitle)> GetTopScorers();
        TrainingSession? GetSessionById(int id);
        List<(Employee Employee, int Score)> GetAttendeesWithScores(int sessionId);

    }
}