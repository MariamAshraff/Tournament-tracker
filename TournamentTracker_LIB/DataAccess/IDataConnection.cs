using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TournamentTracker_LIB.Models;

namespace TournamentTracker_LIB.DataAccess
{
    public interface IDataConnection
    {
        PrizeModel CreatePrize(PrizeModel model);
        PersonModel CreatePerson(PersonModel model);
        TeamModel CreateTeam(TeamModel model);

        //make it TournamentModel not void
        void CreateTournament(TournamentModel model);

        void CompleteTournament(TournamentModel model);

        void UpdateMatchups(MatchupModel model);
        List<PersonModel> GetAllPerson();
        List<TeamModel> GetAllTeams();
        List<TournamentModel> GetAllTournaments();
    }
}
