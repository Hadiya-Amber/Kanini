using KaniniTrainingTracker.Models;

namespace KaniniTrainingTracker.Repository
{

    public interface ITrainingRepository
    {
        List<TrainingSession> GetAllSessions();
        List<Employee> GetEmployeesBySession(string title);
        List<(Employee Employee, int Score, string SessionTitle)> GetTopScorers();
        TrainingSession? GetSessionById(int id);
        List<(Employee Employee, int Score)> GetAttendeesWithScores(int sessionId);

    }
}
