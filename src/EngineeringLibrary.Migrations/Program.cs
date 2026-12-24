using System;
using System.IO;
using DbUp;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EngineeringLibrary.Migrations;

public class Program
{
    public static int Main(string[] args)
    {
        var connectionString = string.Empty;
        var dbUser = string.Empty;
        var dbPassword = string.Empty;
        var scriptsPath = string.Empty;
        var sqlUsersGroupName = string.Empty;

        var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? "Production";
        Console.WriteLine($"Environment: {env}.");
        var builder = new ConfigurationBuilder()
            .AddJsonFile($"appsettings.json", true, true)
            .AddJsonFile($"appsettings.{env}.json", true, true)
            .AddEnvironmentVariables();

        var config = builder.Build();
        InitializeParameters();
        var connectionStringBuilderEngineeringLibrary = new SqlConnectionStringBuilder(connectionString);
        if (env.Equals("Development"))
        {
            connectionStringBuilderEngineeringLibrary.UserID = dbUser;
            connectionStringBuilderEngineeringLibrary.Password = dbPassword;
        }
        else
        {
            connectionStringBuilderEngineeringLibrary.UserID = dbUser;
            connectionStringBuilderEngineeringLibrary.Password = dbPassword;
            connectionStringBuilderEngineeringLibrary.Authentication = SqlAuthenticationMethod.ActiveDirectoryPassword;
        }
        var upgraderEngineeringLibrary =
            DeployChanges.To
                .SqlDatabase(connectionStringBuilderEngineeringLibrary.ConnectionString)
                .WithVariable("SqlUsersGroupNameVariable", sqlUsersGroupName)    // This is necessary to perform template variable replacement in the scripts.
                .WithScriptsFromFileSystem(
                    !string.IsNullOrWhiteSpace(scriptsPath)
                            ? Path.Combine(scriptsPath, "EngineeringLibraryScripts")
                        : Path.Combine(Environment.CurrentDirectory, "EngineeringLibraryScripts"))
                .LogToConsole()
                .Build();
        Console.WriteLine($"Now upgrading EngineeringLibrary.");
        if (env == "Development")
        {
            upgraderEngineeringLibrary.MarkAsExecuted("0000_AzureSqlContainedUser.sql");
        }
        var resultEngineeringLibrary = upgraderEngineeringLibrary.PerformUpgrade();

        if (!resultEngineeringLibrary.Successful)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"EngineeringLibrary upgrade error: {resultEngineeringLibrary.Error}");
            Console.ResetColor();
            return -1;
        }

        // Uncomment the below sections if you also have an Identity Server project in the solution.
        /*
        var connectionStringEngineeringLibraryIdentity = string.IsNullOrWhiteSpace(args.FirstOrDefault())
            ? config["ConnectionStrings:EngineeringLibraryIdentityDb"]
            : args.FirstOrDefault();

        var upgraderEngineeringLibraryIdentity =
            DeployChanges.To
                .SqlDatabase(connectionStringEngineeringLibraryIdentity)
                .WithScriptsFromFileSystem(
                    scriptsPath != null
                        ? Path.Combine(scriptsPath, "EngineeringLibraryIdentityScripts")
                        : Path.Combine(Environment.CurrentDirectory, "EngineeringLibraryIdentityScripts"))
                .LogToConsole()
                .Build();
        Console.WriteLine($"Now upgrading EngineeringLibrary Identity.");
        if (env != "Development")
        {
            upgraderEngineeringLibraryIdentity.MarkAsExecuted("0004_InitialData.sql");
            Console.WriteLine($"Skipping 0004_InitialData.sql since we are not in Development environment.");
            upgraderEngineeringLibraryIdentity.MarkAsExecuted("0005_Initial_Configuration_Data.sql");
            Console.WriteLine($"Skipping 0005_Initial_Configuration_Data.sql since we are not in Development environment.");
        }
        var resultEngineeringLibraryIdentity = upgraderEngineeringLibraryIdentity.PerformUpgrade();

        if (!resultEngineeringLibraryIdentity.Successful)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"EngineeringLibrary Identity upgrade error: {resultEngineeringLibraryIdentity.Error}");
            Console.ResetColor();
            return -1;
        }
        */

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Success!");
        Console.ResetColor();
        return 0;

        void InitializeParameters()
        {
            // Local database, populated from .env file.
            if (args.Length == 0)
            {
                connectionString = config["EngineeringLibraryDb_Migrations_Connection"];
                dbUser = config["DbUser"];
                dbPassword = config["DbPassword"];
            }

            // Deployed database
            else if (args.Length == 5)
            {
                connectionString = args[0];
                dbUser = args[1];
                dbPassword = args[2];
                scriptsPath = args[3];
                sqlUsersGroupName = args[4];
            }
        }
    }
}
