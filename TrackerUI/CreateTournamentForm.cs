using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TournamentTracker_LIB;
using TournamentTracker_LIB.Models;

namespace TrackerUI
{
    public partial class CreateTournamentForm : Form, ICreatePrizeRequester, ICreateTeamRequester
    {
        List<TeamModel> availableTeams = GlobalConfig.Connection.GetAllTeams();
        List<TeamModel> selectedTeams = new List<TeamModel>();

        List<PrizeModel> selectedPrizes = new List<PrizeModel>();
        public CreateTournamentForm()
        {
            InitializeComponent();
            WireUpLists();
        }
        private void WireUpLists()
        {
            SelectTeamDropDown.DataSource = null;
            SelectTeamDropDown.DataSource = availableTeams;
            SelectTeamDropDown.DisplayMember = "TeamName";

            TournamentTeamsListBox.DataSource = null;
            TournamentTeamsListBox.DataSource = selectedTeams;
            TournamentTeamsListBox.DisplayMember = "TeamName";


            //selectedPrizes
            PrizesListBox.DataSource = null;
            PrizesListBox.DataSource = selectedPrizes;
            PrizesListBox.DisplayMember = "PlaceName";
        }

        private void HeaderLabel_Click(object sender, EventArgs e)
        {

        }

        private void TeamOneScoreLabel_Click(object sender, EventArgs e)
        {

        }

        private void RoundDropDown_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void AddTeamButton_Click(object sender, EventArgs e)
        {
            TeamModel model = (TeamModel)SelectTeamDropDown.SelectedItem;
            if (model != null)
            {
                availableTeams.Remove(model);
                selectedTeams.Add(model);

                WireUpLists();
            }
        }

        private void DeleteSelectedPlayersButton_Click(object sender, EventArgs e)
        {
            TeamModel model = (TeamModel)TournamentTeamsListBox.SelectedItem;
            if (model != null)
            {
                selectedTeams.Remove(model);
                availableTeams.Add(model);
                WireUpLists();
            }
        }

        private void CreatePrizeButton_Click(object sender, EventArgs e)
        {
            CreatePrizeForm frm = new CreatePrizeForm(this);
            frm.Show();
        }

        public void CreatePrizeDone(PrizeModel prize)
        {
            selectedPrizes.Add(prize);
            WireUpLists();

        }

        private void CreateNewTeamLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            CreateTeamForm frm = new CreateTeamForm(this);
            frm.Show();
        }

        public void CreateTeamDone(TeamModel team)
        {
            selectedTeams.Add(team);
            WireUpLists();

        }

        private void DeleteSelectedPrizesButton_Click(object sender, EventArgs e)
        {
            PrizeModel model = (PrizeModel)PrizesListBox.SelectedItem;
            if (model != null)
            {
                selectedPrizes.Remove(model);
                WireUpLists();
            }
        }

        private void CreateTournamentButton_Click(object sender, EventArgs e)
        {
            TournamentModel tm = new TournamentModel();
            tm.TournamentName = TournamentValueTextBox.Text;
            tm.EntryFee = decimal.Parse(EntreyFeeValueTextBox.Text);
            tm.EnteredTeams = selectedTeams;
            tm.Prizes = selectedPrizes;




            //tm.Rounds = ??????????
            TournamentLogic.CreateRounds(tm);

            GlobalConfig.Connection.CreateTournament(tm);

            TournamentViewerForm.AlertUsersToNewRound(tm);
            this.Close();
        }
    }
}
