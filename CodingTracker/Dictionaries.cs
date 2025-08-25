using static CodingTracker.Enums;
namespace CodingTracker;

internal static class Dictionaries
{
    internal static Dictionary<MenuOption, string> MenuLabels = new()
    {
       {MenuOption.ShowAllTasks, "Show All Tasks" },
       {MenuOption.ShowOpenTasks, "Show Open Tasks"},
       {MenuOption.ShowLastWeek, "Show Last Week"},
       {MenuOption.ShowProjects, "Show Projects"},
       {MenuOption.StartCodingSession, "Start Coding Session"},
       {MenuOption.FinishCodingSession, "Finish Coding Session"},
       {MenuOption.UpdateCodingSession, "Update Coding Session"},
       {MenuOption.Exit, "Exit"}
    };

} 
