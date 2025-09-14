using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TournamentTracker_LIB.Models;

namespace TournamentTracker_LIB
{
    public class TournamentLogic
    {
        public static void CreateRounds(TournamentModel tournament)
        {
            List<TeamModel> teamsAfterRandomizing = RandomizeTeams(tournament.EnteredTeams);
            int NumOfRounds = FindNumberOfRounds(teamsAfterRandomizing.Count);
            int byes = FindNumberOfByes(NumOfRounds, teamsAfterRandomizing.Count);
            tournament.Rounds.Add(CreateFirstRound(teamsAfterRandomizing, byes));
            CreateOtherRounds(tournament, NumOfRounds);
        }

        private static void CreateOtherRounds(TournamentModel tournament, int NumOfRounds)
        {
            int round = 2;
            List<MatchupModel> currRound = new List<MatchupModel>();
            MatchupModel currMatchUp = new MatchupModel();
            List<MatchupModel> previuosRound = tournament.Rounds[0];

            while (round <= NumOfRounds)
            {
                foreach (MatchupModel matchup in previuosRound)
                {
                    currMatchUp.MatchupEntries.Add(new MatchupEntryModel { ParentMatchup = matchup });
                    if (currMatchUp.MatchupEntries.Count > 1)
                    {
                        currMatchUp.MatchupRound = round;
                        currRound.Add(currMatchUp);
                        currMatchUp = new MatchupModel();
                    }
                }
                tournament.Rounds.Add(currRound);
                previuosRound = currRound;
                currRound = new List<MatchupModel>();
                round++;
                

            }
        }
        private static List<MatchupModel> CreateFirstRound(List<TeamModel> teams,int byes)
        {
            List<MatchupModel> round = new List<MatchupModel>();
            MatchupModel currMatchUp = new MatchupModel();
            foreach (TeamModel team in teams)
            {
                currMatchUp.MatchupEntries.Add(new MatchupEntryModel{ TeamCompeting = team });
                if (byes > 0 || currMatchUp.MatchupEntries.Count > 1)
                {
                    currMatchUp.MatchupRound = 1;
                    round.Add(currMatchUp);
                    currMatchUp = new MatchupModel();

                    if (byes > 0)
                    {
                        byes--;
                    }
                }
            }
            return round;
        }
        private static int FindNumberOfByes(int numRounds, int numOfTeams)
        {
            int output = 1;
            for (int i = 0; i < numRounds; i++)
            {
                output *= 2;
            }
            return output - numOfTeams;
        }
        private static int FindNumberOfRounds(int teamCount)
        {
            int val = 2; int output = 1;
            while (val < teamCount)
            {
                output++;
                val *= 2;
            }
            return output;
        }
        private static List<TeamModel> RandomizeTeams(List<TeamModel> teams)
        {
            return teams.OrderBy(x => Guid.NewGuid()).ToList();
        }

        public static List<int> LoadRoundsLogic(TournamentModel TournamentModel)
        {
            List<int> rounds = new List<int>();

            rounds.Add(1);
            int currRound = 1;

            if (TournamentModel != null)
            {
                foreach (List<MatchupModel> matchups in TournamentModel.Rounds)
                {
                    if (matchups.First().MatchupRound > currRound)
                    {
                        currRound = matchups.First().MatchupRound;
                        rounds.Add(currRound);
                    }


                }
            }
            return rounds;
        }
        public static List<MatchupModel> LoadMatchupsLogic(TournamentModel tournament, int round, bool unplayedOnly)
        {
            List<MatchupModel> selectedMatchups = new List<MatchupModel>();

            foreach (List<MatchupModel> matchups in tournament.Rounds)
            {
                if (matchups.First().MatchupRound == round)
                {
                    foreach (MatchupModel matchup in matchups)
                    {
                        if (matchup.Winner.Id == 0 || !unplayedOnly)
                        {
                            selectedMatchups.Add(matchup);
                        }
                    }
                }
            }

            return selectedMatchups;

        }
        public static void LoadMatchupLogic()
        {

        }
    }
}
