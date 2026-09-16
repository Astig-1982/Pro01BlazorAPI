using DatabaseManagement.Entities;
using Microsoft.AspNetCore.Components;
using ServerManagement.API;
using ServerManagement.DatabaseServices;

namespace ServerManagement.Components.Features.CompetitionsRetrieval;

/// <summary>
/// Manages retrieving football competitions from the API and saving them to the database.
/// </summary>
public partial class CompetitionsRetrievalPage
{
    [Inject]
    public FootballAPIService ApiService { get; set; } = null!;

    [Inject]
    public FootballPointsDatabaseService DatabaseService { get; set; } = null!;

    private List<Competition> _competitions = [];
    
    /// <summary>
    /// Indicates whether the current competitions have been saved successfully.
    /// </summary>
    private bool _competitionsSaved;

    /// <summary>
    /// Retrieves competitions from the API and refreshes the component state.
    /// </summary>
    private async Task GetCompetitions()
    {
        try
        {
            var response = await ApiService.GetCompetitionsAsync();
            _competitions = response.Competitions;
            _competitionsSaved = false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching competitions: {ex.Message}");
        }
    }

    /// <summary>
    /// Saves the currently displayed competitions to the database.
    /// </summary>
    private async Task SaveCompetitions()
    {
        try
        {
            await DatabaseService.SaveCompetitionsAsync(_competitions.Take(10).ToList());
            _competitionsSaved = true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving competitions: {ex.Message}");
        }
    }
}
