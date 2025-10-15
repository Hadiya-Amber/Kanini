using KaniniTrainingTracker.Models;
using KaniniTrainingTracker.Repository;
using KaniniTrainingTracker.Services;
using Moq;

public class TrainingServiceTests
{
    [Fact]
    public void GetAllSessions_Returns_ListOfTrainingSessions()
    {
        var mockRepo = new Mock<ITrainingRepository>();
        mockRepo.Setup(r => r.GetAllSessions()).Returns(new List<TrainingSession>
        {
            new TrainingSession { SessionID = 1, Title = "C# Basics", Category = "Technical" }
        });

        var service = new TrainingService(mockRepo.Object);

        var result = service.GetAllSessions();

        Assert.Single(result);
        Assert.Equal("C# Basics", result[0].Title);
    }

    [Fact]
    public void GetEmployeesForSession_Returns_ListOfEmployees()
    {
        var mockRepo = new Mock<ITrainingRepository>();
        mockRepo.Setup(r => r.GetEmployeesBySession("C# Basics"))
            .Returns(new List<Employee>
            {
                new Employee { EmployeeID = 1, Name = "Amit Kumar", Department = "Software" },
                new Employee { EmployeeID = 2, Name = "Rahul Mehta", Department = "Software" }
            });

        var service = new TrainingService(mockRepo.Object);

        var result = service.GetEmployeesForSession("C# Basics");

        Assert.Equal(2, result.Count);
        Assert.Equal("Amit Kumar", result[0].Name);
        Assert.Equal("Rahul Mehta", result[1].Name);
    }
    [Fact]
    public void GetTopScorers_ReturnsTop3()
    {
        var mockRepo = new Mock<ITrainingRepository>();
        mockRepo.Setup(r => r.GetTopScorers())
            .Returns(new List<(Employee, int, string)>
            {
            (new Employee { Name = "Amit", Department = "Software" }, 95, "C# Advanced"),
            (new Employee { Name = "Neha", Department = "HR" }, 90, "Leadership"),
            (new Employee { Name = "Rahul", Department = "Software" }, 88, "SQL Basics"),
            });

        var service = new TrainingService(mockRepo.Object);
        var result = service.GetTopScorers();

        Assert.Equal(3, result.Count);
        Assert.Equal("Amit", result[0].Employee.Name);
        Assert.Equal(95, result[0].Score);
    }

}
