using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TournamentTracker_LIB.DataAccess;
using TournamentTracker_LIB.DataAccess.TextConnectorHelper;
using TournamentTracker_LIB.Models;


namespace TournamentTracker_LIB
{

    public static class GlobalConfig // static => no object only call methode bu class name like GlobalConfig.methodname
    {
        //public static List<PersonModel> PeopleCache = GlobalConfig.PersonFile.FullFilePath().LoadFile().ConvertToPrsoneModels();

        //public static List<TeamModel> TeamsCache = GlobalConfig.TeamsFile.FullFilePath().LoadFile().ConvertToTeamModels(GlobalConfig.PersonFile);

        public const string PrizesFile = "PrizeModels.csv";
        public const string PersonFile = "PersonModels.csv";
        public const string TeamsFile = "TeamsModels.csv";
        public const string TournamentFile = "TournamentsModels.csv";
        public const string MatchupsFile = "MatchupModels.csv";
        public const string MatchupEntriesFile = "MatchupEntriesModels.csv";
        public static IDataConnection Connection { get; set; } 

        public static void InitializeConnections(DataBaseType db)
        {
            switch (db)
            {
                case DataBaseType.Sql:
                    SqlConnector sql = new SqlConnector();
                    Connection = sql;
                    break;
                case DataBaseType.TextFile:
                    TextConnector text = new TextConnector();
                    Connection = text;
                    break;
                default:
                    break;
            }

        }
        public static string ConnectionStrings(string name)
        {
            return ConfigurationManager.ConnectionStrings[name].ConnectionString;

        }

        public static string AppKeyLookup(string key)
        {
            return ConfigurationManager.AppSettings[key];
        }
    }
}
