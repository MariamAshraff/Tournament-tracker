using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TournamentTracker_LIB;
using TournamentTracker_LIB.Models;

namespace TrackerUI
{
   
    public partial class CreateTeamForm : Form
    {
        ICreateTeamRequester caller; // Aggregation relationship
        private List<PersonModel> availableTeamMembers = GlobalConfig.Connection.GetAllPerson();
        private List<PersonModel> selectedTeamMembers = new List<PersonModel>();

        private void WireUpLists()
        {
            SelectMemberDropDown.DataSource = null;
            SelectMemberDropDown.DataSource = availableTeamMembers;
            SelectMemberDropDown.DisplayMember = "FullName";

            TeamMembersListBox.DataSource = null;
            TeamMembersListBox.DataSource = selectedTeamMembers;
            TeamMembersListBox.DisplayMember = "FullName";
        }
        public CreateTeamForm(ICreateTeamRequester c)
        {
            InitializeComponent();
            caller = c;
            WireUpLists();
        }

        private void AddNewMembergroupBox_Enter(object sender, EventArgs e)
        {

        }

        private void TeamMembersListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CreateMermberButton_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                PersonModel person = new PersonModel();
                person.FirstName = FirstNameValueTextBox.Text;
                person.LastName = LastNameValueTextBox.Text;
                person.EmailAddress = EmailValueTextBox.Text;
                person.PhoneNumber = PhoneValueTextBox.Text;



                person = GlobalConfig.Connection.CreatePerson(person);
                selectedTeamMembers.Add(person);
                WireUpLists();

                FirstNameValueTextBox.Text = "";
                LastNameValueTextBox.Text = "";
                EmailValueTextBox.Text = "";
                PhoneValueTextBox.Text = "";
            }
            else
            {
                MessageBox.Show("Invalid Inputs");
            }

        }
        private bool ValidateForm()
        {
            bool result = true;
            if (FirstNameValueTextBox.Text.Length == 0)
            {
                result = false;
            }
            if (LastNameValueTextBox.Text.Length == 0)
            {
                result = false;
            }
            if (EmailValueTextBox.Text.Length == 0)
            {
                result = false;
            }
            if (PhoneValueTextBox.Text.Length == 0)
            {
                result = false;
            }
            return result;
        }

        private void AddMemberButton_Click(object sender, EventArgs e)
        {
            PersonModel model = (PersonModel)SelectMemberDropDown.SelectedItem;
            if (model != null)
            {
                availableTeamMembers.Remove(model);
                selectedTeamMembers.Add(model);

                WireUpLists();
            }
        }

        private void DeleteSelectedMembersButton_Click(object sender, EventArgs e)
        {
            PersonModel model = (PersonModel)TeamMembersListBox.SelectedItem;
            if (model != null)
            {
                selectedTeamMembers.Remove(model);
                availableTeamMembers.Add(model);

                WireUpLists();
            }
        }

        private void CreateTeamtButton_Click(object sender, EventArgs e)
        {
            
            if (ValidateTeamForm())
            {
                TeamModel model = new TeamModel();
                model.TeamName = TeamNameValueTextBox.Text;
                model.TeamMembers = selectedTeamMembers;
                model = GlobalConfig.Connection.CreateTeam(model);
                caller.CreateTeamDone(model);
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid Inputs");
            }
            
        }
        private bool ValidateTeamForm()
        {
            bool result = true;
            if (TeamNameValueTextBox.Text.Length == 0)
            {
                result = false;
            }
            if (selectedTeamMembers == null)
            {
                result = false;
            }
            return result;
        }
    }
}
