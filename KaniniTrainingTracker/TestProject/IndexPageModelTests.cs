using Xunit;
using Moq;
using KaniniTrainingTracker.Models;
using KaniniTrainingTracker.Pages;
using KaniniTrainingTracker.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

public class IndexPageModelTests
{
    [Fact]
    public void OnGet_PopulatesSessions()
    {
        // Arrange
        var mockService = new Mock<ITrainingService>();
        mockService.Setup(s => s.GetAllSessions()).Returns(new List<TrainingSession>
        {
            new TrainingSession { Title = "Leadership 101", Category = "Soft Skills" }
        });

        var pageModel = new IndexModel(mockService.Object);

        // Act
        pageModel.OnGet();

        // Assert
        Assert.Single(pageModel.Sessions);
        Assert.Equal("Leadership 101", pageModel.Sessions[0].Title);
    }
}
