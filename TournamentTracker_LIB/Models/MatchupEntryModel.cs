using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TournamentTracker_LIB.Models
{
    public class MatchupEntryModel
    {
        public int Id { get; set; }

        public int TeamCompetingId { get; set; }
        public TeamModel TeamCompeting { get; set; } = new TeamModel();
        public double Score { get; set; }

        public int ParentMatchupId { get; set; }
        public MatchupModel ParentMatchup { get; set; } = new MatchupModel();
    }
}
