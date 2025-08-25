using Dapper;
using System.Configuration;
using System.Collections.Specialized;
using Microsoft.Data.Sqlite;
using CodingTracker.Model;


namespace CodingTracker.Controller;

public class Controller
{

    static string? ConnectionString;
    static string? CreateProjectsTableCommand;
    static string? CreateCodingSessionsTableCommand;
    static string? SelectCodinsSessionsQuery;
    static string? StartNewCodingSessionCommand;
    static string? GetLastRowIdCommand;


    public Controller()
    {
        LoadDataFromAppConfig();
        ValidateCommands();
        CreateTables();
    }

    private static void LoadDataFromAppConfig()
    {
        ConnectionString = ConfigurationManager.AppSettings.Get("Connection String");
        CreateProjectsTableCommand = ConfigurationManager.AppSettings.Get("CreateProjectsTable");
        CreateCodingSessionsTableCommand = ConfigurationManager.AppSettings.Get("CreateCodingSessionsTable");
        SelectCodinsSessionsQuery = ConfigurationManager.AppSettings.Get("SelectCodingSessions");
        StartNewCodingSessionCommand = ConfigurationManager.AppSettings.Get("StartNewCodingSession");
        GetLastRowIdCommand = ConfigurationManager.AppSettings.Get("GetLastRowId");
    }

    private static void ValidateCommands()
    {
        if (String.IsNullOrWhiteSpace(ConnectionString))
        {
            throw new ArgumentException("Empty Connection string - wrong App.config file.");
        }
        if (String.IsNullOrWhiteSpace(CreateProjectsTableCommand))
        {
            throw new ArgumentException("Empty CreateProjectsTable - wrong App.config file.");
        }
        if (String.IsNullOrWhiteSpace(CreateCodingSessionsTableCommand))
        {
            throw new ArgumentException("Empty CreateCodingSessionsTable - wrong App.config file.");
        }
        if (String.IsNullOrWhiteSpace(SelectCodinsSessionsQuery))
        {
            throw new ArgumentException("Empty SelectCodingSessions - wrong App.config file.");
        }
        if (String.IsNullOrWhiteSpace(StartNewCodingSessionCommand))
        {
            throw new ArgumentException("Empty StartNewCodingSession Query - wrong App.config file.");
        }
        if (String.IsNullOrWhiteSpace(GetLastRowIdCommand))
        {
            throw new ArgumentException("Empty GetLastRowId Query - wrong App.config file.");
        }
    }

    public void CreateTables()
    {
        using var Connection = new SqliteConnection(ConnectionString);
        Connection.Open();
        Connection.Execute(CreateProjectsTableCommand);
        Connection.Execute(CreateCodingSessionsTableCommand);
        Connection.Close();


    }
    public bool StartNewSession(CodingSession SessionToStart)
    {
        bool result = false;
        using var Connection = new SqliteConnection(ConnectionString);
        Connection.Open();

        using var transaction = Connection.BeginTransaction();

        Connection.Execute(StartNewCodingSessionCommand, new
        {
            CodingTask = SessionToStart.CodingTask,
            SessionStarted = SessionToStart.SessionStarted,
            SessionEnded = SessionToStart.SessionEnded,
            Project = SessionToStart.Project,
            CodingTime = SessionToStart.CodingTime

        },
        transaction);

        long taskId = Connection.ExecuteScalar<long>(GetLastRowIdCommand, transaction: transaction);
        SessionToStart.Id = (int)taskId;

        transaction.Commit();

        return result;
    }
}