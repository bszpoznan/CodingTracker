using Spectre.Console;
using static CodingTracker.Enums;

namespace CodingTracker.Model;

internal class UserInterface
{
    internal void MainMenu()
    {
        bool continueLoop = true;
        while (continueLoop)
        {
            Console.Clear();

            var actionChoice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                .Title("What do you want to do next?")
                .AddChoices(Dictionaries.MenuLabels.Values));

            var actionChoiceEnum = Dictionaries.MenuLabels.First(x => x.Value == actionChoice).Key;

            switch (actionChoiceEnum)
            {
                case MenuOption.ShowAllTasks:
                    ShowAllTask();
                    break;
                case MenuOption.ShowOpenTasks:
                    ShowOpenTasks();
                    break;
                case MenuOption.ShowLastWeek:
                    ShowLastWeek();
                    break;
                case MenuOption.ShowProjects:
                    ShowProjects();
                    break;
                case MenuOption.StartCodingSession:
                    StartCodingSession();
                    break;
                case MenuOption.FinishCodingSession:
                    FinishCodingSession();
                    break;
                case MenuOption.UpdateCodingSession:
                    UpdateCodingSession();
                    break;
                case MenuOption.Exit:
                    continueLoop = false;                    
                    break;
                default:
                    break;
            }

        }


    }

    private void UpdateCodingSession()
    {
        throw new NotImplementedException();
    }

    private void FinishCodingSession()
    {
        throw new NotImplementedException();
    }

    private void StartCodingSession()
    {
        throw new NotImplementedException();
    }

    private void ShowProjects()
    {
        throw new NotImplementedException();
    }

    private void ShowLastWeek()
    {
        throw new NotImplementedException();
    }

    private void ShowOpenTasks()
    {
        throw new NotImplementedException();
    }

    private void ShowAllTask()
    {
        throw new NotImplementedException();
    }
}