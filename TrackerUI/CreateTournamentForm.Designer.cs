namespace TrackerUI
{
    partial class CreateTournamentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            CreateTournamentLabel = new Label();
            TournamentValueTextBox = new TextBox();
            TournamentNameLabel = new Label();
            EntreyFeeValueTextBox = new TextBox();
            EntryFeeLabel = new Label();
            SelectTeamDropDown = new ComboBox();
            SelectTeamLabel = new Label();
            CreateNewTeamLinkLabel = new LinkLabel();
            AddTeamButton = new Button();
            CreatePrizeButton = new Button();
            TournamentTeamsListBox = new ListBox();
            PlayersLabel = new Label();
            DeleteSelectedPlayersButton = new Button();
            DeleteSelectedPrizesButton = new Button();
            PrizesLabel = new Label();
            PrizesListBox = new ListBox();
            CreateTournamentButton = new Button();
            SuspendLayout();
            // 
            // CreateTournamentLabel
            // 
            CreateTournamentLabel.AutoSize = true;
            CreateTournamentLabel.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CreateTournamentLabel.Location = new Point(37, 36);
            CreateTournamentLabel.Name = "CreateTournamentLabel";
            CreateTournamentLabel.Size = new Size(253, 38);
            CreateTournamentLabel.TabIndex = 1;
            CreateTournamentLabel.Text = "Create Tournament";
            CreateTournamentLabel.Click += HeaderLabel_Click;
            // 
            // TournamentValueTextBox
            // 
            TournamentValueTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TournamentValueTextBox.Location = new Point(58, 131);
            TournamentValueTextBox.Margin = new Padding(3, 4, 3, 4);
            TournamentValueTextBox.Name = "TournamentValueTextBox";
            TournamentValueTextBox.Size = new Size(253, 34);
            TournamentValueTextBox.TabIndex = 10;
            // 
            // TournamentNameLabel
            // 
            TournamentNameLabel.AutoSize = true;
            TournamentNameLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TournamentNameLabel.Location = new Point(58, 100);
            TournamentNameLabel.Name = "TournamentNameLabel";
            TournamentNameLabel.Size = new Size(173, 28);
            TournamentNameLabel.TabIndex = 9;
            TournamentNameLabel.Text = "Tournament Name";
            TournamentNameLabel.Click += TeamOneScoreLabel_Click;
            // 
            // EntreyFeeValueTextBox
            // 
            EntreyFeeValueTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            EntreyFeeValueTextBox.Location = new Point(58, 224);
            EntreyFeeValueTextBox.Margin = new Padding(3, 4, 3, 4);
            EntreyFeeValueTextBox.Name = "EntreyFeeValueTextBox";
            EntreyFeeValueTextBox.Size = new Size(129, 34);
            EntreyFeeValueTextBox.TabIndex = 12;
            EntreyFeeValueTextBox.Text = "0";
            // 
            // EntryFeeLabel
            // 
            EntryFeeLabel.AutoSize = true;
            EntryFeeLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            EntryFeeLabel.Location = new Point(58, 193);
            EntryFeeLabel.Name = "EntryFeeLabel";
            EntryFeeLabel.Size = new Size(92, 28);
            EntryFeeLabel.TabIndex = 11;
            EntryFeeLabel.Text = "Entry Fee";
            // 
            // SelectTeamDropDown
            // 
            SelectTeamDropDown.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SelectTeamDropDown.FormattingEnabled = true;
            SelectTeamDropDown.Location = new Point(58, 322);
            SelectTeamDropDown.Margin = new Padding(3, 4, 3, 4);
            SelectTeamDropDown.Name = "SelectTeamDropDown";
            SelectTeamDropDown.Size = new Size(253, 36);
            SelectTeamDropDown.TabIndex = 14;
            SelectTeamDropDown.SelectedIndexChanged += RoundDropDown_SelectedIndexChanged;
            // 
            // SelectTeamLabel
            // 
            SelectTeamLabel.AutoSize = true;
            SelectTeamLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SelectTeamLabel.Location = new Point(58, 291);
            SelectTeamLabel.Name = "SelectTeamLabel";
            SelectTeamLabel.Size = new Size(114, 28);
            SelectTeamLabel.TabIndex = 13;
            SelectTeamLabel.Text = "Select Team";
            // 
            // CreateNewTeamLinkLabel
            // 
            CreateNewTeamLinkLabel.AutoSize = true;
            CreateNewTeamLinkLabel.Location = new Point(185, 298);
            CreateNewTeamLinkLabel.Name = "CreateNewTeamLinkLabel";
            CreateNewTeamLinkLabel.Size = new Size(126, 20);
            CreateNewTeamLinkLabel.TabIndex = 15;
            CreateNewTeamLinkLabel.TabStop = true;
            CreateNewTeamLinkLabel.Text = "Create New Team";
            CreateNewTeamLinkLabel.LinkClicked += CreateNewTeamLinkLabel_LinkClicked;
            // 
            // AddTeamButton
            // 
            AddTeamButton.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AddTeamButton.Location = new Point(83, 384);
            AddTeamButton.Margin = new Padding(3, 4, 3, 4);
            AddTeamButton.Name = "AddTeamButton";
            AddTeamButton.Size = new Size(189, 60);
            AddTeamButton.TabIndex = 16;
            AddTeamButton.Text = "Add Team";
            AddTeamButton.UseVisualStyleBackColor = true;
            AddTeamButton.Click += AddTeamButton_Click;
            // 
            // CreatePrizeButton
            // 
            CreatePrizeButton.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CreatePrizeButton.Location = new Point(83, 474);
            CreatePrizeButton.Margin = new Padding(3, 4, 3, 4);
            CreatePrizeButton.Name = "CreatePrizeButton";
            CreatePrizeButton.Size = new Size(189, 60);
            CreatePrizeButton.TabIndex = 17;
            CreatePrizeButton.Text = "Create Prize";
            CreatePrizeButton.UseVisualStyleBackColor = true;
            CreatePrizeButton.Click += CreatePrizeButton_Click;
            // 
            // TournamentTeamsListBox
            // 
            TournamentTeamsListBox.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TournamentTeamsListBox.FormattingEnabled = true;
            TournamentTeamsListBox.Location = new Point(335, 131);
            TournamentTeamsListBox.Name = "TournamentTeamsListBox";
            TournamentTeamsListBox.Size = new Size(296, 179);
            TournamentTeamsListBox.TabIndex = 18;
            // 
            // PlayersLabel
            // 
            PlayersLabel.AutoSize = true;
            PlayersLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PlayersLabel.Location = new Point(335, 100);
            PlayersLabel.Name = "PlayersLabel";
            PlayersLabel.Size = new Size(144, 28);
            PlayersLabel.TabIndex = 19;
            PlayersLabel.Text = "Teams / Players";
            // 
            // DeleteSelectedPlayersButton
            // 
            DeleteSelectedPlayersButton.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DeleteSelectedPlayersButton.Location = new Point(654, 171);
            DeleteSelectedPlayersButton.Margin = new Padding(3, 4, 3, 4);
            DeleteSelectedPlayersButton.Name = "DeleteSelectedPlayersButton";
            DeleteSelectedPlayersButton.Size = new Size(121, 87);
            DeleteSelectedPlayersButton.TabIndex = 20;
            DeleteSelectedPlayersButton.Text = "Delete Selected";
            DeleteSelectedPlayersButton.UseVisualStyleBackColor = true;
            DeleteSelectedPlayersButton.Click += DeleteSelectedPlayersButton_Click;
            // 
            // DeleteSelectedPrizesButton
            // 
            DeleteSelectedPrizesButton.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DeleteSelectedPrizesButton.Location = new Point(653, 395);
            DeleteSelectedPrizesButton.Margin = new Padding(3, 4, 3, 4);
            DeleteSelectedPrizesButton.Name = "DeleteSelectedPrizesButton";
            DeleteSelectedPrizesButton.Size = new Size(121, 87);
            DeleteSelectedPrizesButton.TabIndex = 23;
            DeleteSelectedPrizesButton.Text = "Delete Selected";
            DeleteSelectedPrizesButton.UseVisualStyleBackColor = true;
            DeleteSelectedPrizesButton.Click += DeleteSelectedPrizesButton_Click;
            // 
            // PrizesLabel
            // 
            PrizesLabel.AutoSize = true;
            PrizesLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PrizesLabel.Location = new Point(335, 324);
            PrizesLabel.Name = "PrizesLabel";
            PrizesLabel.Size = new Size(62, 28);
            PrizesLabel.TabIndex = 22;
            PrizesLabel.Text = "Prizes";
            // 
            // PrizesListBox
            // 
            PrizesListBox.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PrizesListBox.FormattingEnabled = true;
            PrizesListBox.Location = new Point(335, 355);
            PrizesListBox.Name = "PrizesListBox";
            PrizesListBox.Size = new Size(296, 179);
            PrizesListBox.TabIndex = 21;
            // 
            // CreateTournamentButton
            // 
            CreateTournamentButton.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CreateTournamentButton.Location = new Point(280, 583);
            CreateTournamentButton.Margin = new Padding(3, 4, 3, 4);
            CreateTournamentButton.Name = "CreateTournamentButton";
            CreateTournamentButton.Size = new Size(189, 60);
            CreateTournamentButton.TabIndex = 24;
            CreateTournamentButton.Text = "Create Tournament";
            CreateTournamentButton.UseVisualStyleBackColor = true;
            CreateTournamentButton.Click += CreateTournamentButton_Click;
            // 
            // CreateTournamentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(800, 677);
            Controls.Add(CreateTournamentButton);
            Controls.Add(DeleteSelectedPrizesButton);
            Controls.Add(PrizesLabel);
            Controls.Add(PrizesListBox);
            Controls.Add(DeleteSelectedPlayersButton);
            Controls.Add(PlayersLabel);
            Controls.Add(TournamentTeamsListBox);
            Controls.Add(CreatePrizeButton);
            Controls.Add(AddTeamButton);
            Controls.Add(CreateNewTeamLinkLabel);
            Controls.Add(SelectTeamDropDown);
            Controls.Add(SelectTeamLabel);
            Controls.Add(EntreyFeeValueTextBox);
            Controls.Add(EntryFeeLabel);
            Controls.Add(TournamentValueTextBox);
            Controls.Add(TournamentNameLabel);
            Controls.Add(CreateTournamentLabel);
            Margin = new Padding(3, 4, 3, 4);
            Name = "CreateTournamentForm";
            Text = "Create Tournament";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label CreateTournamentLabel;
        private TextBox TournamentValueTextBox;
        private Label TournamentNameLabel;
        private TextBox EntreyFeeValueTextBox;
        private Label EntryFeeLabel;
        private ComboBox SelectTeamDropDown;
        private Label SelectTeamLabel;
        private LinkLabel CreateNewTeamLinkLabel;
        private Button AddTeamButton;
        private Button CreatePrizeButton;
        private ListBox TournamentTeamsListBox;
        private Label PlayersLabel;
        private Button DeleteSelectedPlayersButton;
        private Button DeleteSelectedPrizesButton;
        private Label PrizesLabel;
        private ListBox PrizesListBox;
        private Button CreateTournamentButton;
    }
}