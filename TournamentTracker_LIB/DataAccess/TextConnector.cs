using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using TournamentTracker_LIB.DataAccess.TextConnectorHelper;
using TournamentTracker_LIB.Models;

namespace TournamentTracker_LIB.DataAccess
{
    public class TextConnector : IDataConnection
    {
        private const string PrizesFile = "PrizeModels.csv";
        private const string PersonFile = "PersonModels.csv";
        private const string TeamsFile = "TeamsModels.csv";
        private const string TournamentFile = "TournamentsModels.csv";
        private const string MatchupsFile = "MatchupModels.csv";
        private const string MatchupEntriesFile = "MatchupEntriesModels.csv";

        public void CompleteTournament(TournamentModel model)
        {
            throw new NotImplementedException();
        }

        public PersonModel CreatePerson(PersonModel model)
        {
            List<PersonModel> people = PersonFile.FullFilePath().LoadFile().ConvertToPrsoneModels();

            int currentID = 1;
            if (people.Count > 0)
            {
                currentID = people.OrderByDescending(x => x.Id).First().Id + 1;
            }

            model.Id = currentID;
            people.Add(model);
            people.SaveToPersonFile(PersonFile);
            return model;
        }

        public PrizeModel CreatePrize(PrizeModel model)
        {
            List<PrizeModel> prizes = PrizesFile.FullFilePath().LoadFile().ConvertToPrizeModels();

            int currentID = 1;
            if (prizes.Count > 0)
            {
                currentID = prizes.OrderByDescending(x => x.Id).First().Id + 1;
            }

            model.Id = currentID;
            prizes.Add(model);
            prizes.SaveToPrizeFile(PrizesFile);
            return model;


        }

        public TeamModel CreateTeam(TeamModel model)
        {
            List<TeamModel> teams = TeamsFile.FullFilePath().LoadFile().ConvertToTeamModels(PersonFile);
            int currentID = 1;
            if (teams.Count > 0)
            {
                currentID = teams.OrderByDescending(x => x.Id).First().Id + 1;
            }

            model.Id = currentID;
            teams.Add(model);
            teams.SaveToTeamFile(TeamsFile);
            return model;

        }

        public void CreateTournament(TournamentModel model)
        {
            List<TournamentModel> tournament = TournamentFile.FullFilePath().LoadFile().ConvertToTournamentModels(TeamsFile,PersonFile,PrizesFile,model);
            int currentID = 1;
            if (tournament.Count > 0)
            {
                currentID = tournament.OrderByDescending(x => x.Id).First().Id + 1;
            }
            model.Id = currentID;
            tournament.Add(model);

            model.SaveRoundsToFile(MatchupsFile, MatchupEntriesFile, model); /***********Edited*************/

            tournament.SaveToTournamentFile(TournamentFile);

           // return model;
        }

        public List<PersonModel> GetAllPerson()
        {
            return PersonFile.FullFilePath().LoadFile().ConvertToPrsoneModels();
        }

        public List<TeamModel> GetAllTeams()
        {
            return TeamsFile.FullFilePath().LoadFile().ConvertToTeamModels(PersonFile);
        }

        public List<TournamentModel> GetAllTournaments()
        {
            return TournamentFile.FullFilePath().LoadFile().ConvertToTournamentModels(TeamsFile, PersonFile, PrizesFile,null);
        }

        public void UpdateMatchups(MatchupModel model)
        {
            throw new NotImplementedException();
        }

        //private void SaveToPrizeFile(List<PrizeModel> prizes, object fileName)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
