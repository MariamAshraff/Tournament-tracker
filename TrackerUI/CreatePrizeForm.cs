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
using TournamentTracker_LIB.DataAccess;
using TournamentTracker_LIB.Models;

namespace TrackerUI
{
    public partial class CreatePrizeForm : Form
    {
        ICreatePrizeRequester caller; // Aggregation relationship
        public CreatePrizeForm(ICreatePrizeRequester c)
        {
            InitializeComponent();
            caller = c;
        }

        //private void button1_Click(object sender, EventArgs e)
        //{

        //}

        private void CreatePrizeForm_Load(object sender, EventArgs e)
        {

        }

        private void CreatePrizetButton_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                PrizeModel prizeModel = new PrizeModel(PlaceNumberValueTextBox.Text,PlaceNameValueTextBox.Text,PrizeAmountValueTextBox.Text,PrizePercentageValueTextBox.Text);

                GlobalConfig.Connection.CreatePrize(prizeModel);
                caller.CreatePrizeDone(prizeModel);
                this.Close();
                
                //PlaceNumberValueTextBox.Text = "";
                //PlaceNameValueTextBox.Text = "";
                //PrizeAmountValueTextBox.Text = "0";
                //PrizePercentageValueTextBox.Text = "0";
            }
            else
            {
                MessageBox.Show("Invalid Inputs");
            }

        }
        private bool ValidateForm()
        {
            bool result = true;

            int placeNember = 0;
            bool placeNumberValidation=int.TryParse(PlaceNumberValueTextBox.Text ,out placeNember);

            if (!placeNumberValidation)
            {
                result = false;
            }
            if (placeNember < 1)
            {
                result = false;
            }


            if (PlaceNameValueTextBox.Text.Length == 0)
            {
                result = false;
            }

            decimal prizeAmount = 0;
            bool prizeAmountValidation = decimal.TryParse(PrizeAmountValueTextBox.Text, out prizeAmount);

            double prizePercentage = 0;
            bool prizePercentageValidation = double.TryParse(PrizePercentageValueTextBox.Text, out prizePercentage);

            if (!prizeAmountValidation || !prizePercentageValidation)
            {
                result = false;
            }
            if (prizeAmount <= 0 && prizePercentage <=0)
            {
                result = false;
            }
            if (prizePercentage < 0 || prizePercentage > 100)
            {
                result = false;
            }



            return result;
        }
    }
}
