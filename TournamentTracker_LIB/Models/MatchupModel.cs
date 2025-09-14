using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TournamentTracker_LIB.Models
{
    public class MatchupModel
    {
        public int Id { get; set; }
        public List<MatchupEntryModel> MatchupEntries { get; set; } = new List<MatchupEntryModel>();

        public int WinnerId { get; set; }
        public TeamModel Winner { get; set; } = new TeamModel();
        public int MatchupRound { get; set; }


        public string DisplayName
        {
            get
            {
                string output = "";
                //if (MatchupEntries.Count == 0)
                //{
                //    return "No matchups yet in this round";
                //}

                foreach (MatchupEntryModel me in MatchupEntries)
                {
                    if (me.TeamCompetingId != 0)
                    {
                        if (output.Length == 0)
                        {
                            output = me.TeamCompeting.TeamName;
                           
                        }
                        else
                        {
                            output += $" vs. {me.TeamCompeting.TeamName}";
                          
                        }
                    }
                    else
                    {
                        output = "Matchup Not Yet Determined";
                        break;
                    }
                }

                return output;
            }
        }

    }
}
