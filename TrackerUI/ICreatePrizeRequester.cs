using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TournamentTracker_LIB.Models;

namespace TrackerUI
{
    public interface ICreatePrizeRequester
    {
        void CreatePrizeDone(PrizeModel prize);
    }
}
