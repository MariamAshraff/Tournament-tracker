namespace TrackerUI
{
    partial class CreateTeamForm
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
            TeamNameValueTextBox = new TextBox();
            TeamNameLabel = new Label();
            CreateTeamLabel = new Label();
            AddMemberButton = new Button();
            SelectMemberDropDown = new ComboBox();
            SelectMemberLabel = new Label();
            AddNewMembergroupBox = new GroupBox();
            CreateMermberButton = new Button();
            PhoneValueTextBox = new TextBox();
            PhoneLabel = new Label();
            LastNameValueTextBox = new TextBox();
            EmailLabel = new Label();
            EmailValueTextBox = new TextBox();
            LastNameLabel = new Label();
            FirstNameValueTextBox = new TextBox();
            FirstNameLabel = new Label();
            TeamMembersListBox = new ListBox();
            DeleteSelectedMembersButton = new Button();
            CreateTeamtButton = new Button();
            AddNewMembergroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // TeamNameValueTextBox
            // 
            TeamNameValueTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TeamNameValueTextBox.Location = new Point(24, 108);
            TeamNameValueTextBox.Margin = new Padding(3, 4, 3, 4);
            TeamNameValueTextBox.Name = "TeamNameValueTextBox";
            TeamNameValueTextBox.Size = new Size(253, 34);
            TeamNameValueTextBox.TabIndex = 14;
            // 
            // TeamNameLabel
            // 
            TeamNameLabel.AutoSize = true;
            TeamNameLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TeamNameLabel.Location = new Point(24, 77);
            TeamNameLabel.Name = "TeamNameLabel";
            TeamNameLabel.Size = new Size(114, 28);
            TeamNameLabel.TabIndex = 13;
            TeamNameLabel.Text = "Team Name";
            // 
            // CreateTeamLabel
            // 
            CreateTeamLabel.AutoSize = true;
            CreateTeamLabel.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CreateTeamLabel.Location = new Point(24, 22);
            CreateTeamLabel.Name = "CreateTeamLabel";
            CreateTeamLabel.Size = new Size(170, 38);
            CreateTeamLabel.TabIndex = 12;
            CreateTeamLabel.Text = "Create Team";
            // 
            // AddMemberButton
            // 
            AddMemberButton.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AddMemberButton.Location = new Point(58, 245);
            AddMemberButton.Margin = new Padding(3, 4, 3, 4);
            AddMemberButton.Name = "AddMemberButton";
            AddMemberButton.Size = new Size(168, 53);
            AddMemberButton.TabIndex = 19;
            AddMemberButton.Text = "Add Member";
            AddMemberButton.UseVisualStyleBackColor = true;
            AddMemberButton.Click += AddMemberButton_Click;
            // 
            // SelectMemberDropDown
            // 
            SelectMemberDropDown.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SelectMemberDropDown.FormattingEnabled = true;
            SelectMemberDropDown.Location = new Point(24, 201);
            SelectMemberDropDown.Margin = new Padding(3, 4, 3, 4);
            SelectMemberDropDown.Name = "SelectMemberDropDown";
            SelectMemberDropDown.Size = new Size(253, 36);
            SelectMemberDropDown.TabIndex = 18;
            // 
            // SelectMemberLabel
            // 
            SelectMemberLabel.AutoSize = true;
            SelectMemberLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SelectMemberLabel.Location = new Point(24, 170);
            SelectMemberLabel.Name = "SelectMemberLabel";
            SelectMemberLabel.Size = new Size(143, 28);
            SelectMemberLabel.TabIndex = 17;
            SelectMemberLabel.Text = "Select Member";
            // 
            // AddNewMembergroupBox
            // 
            AddNewMembergroupBox.BackColor = SystemColors.ControlLight;
            AddNewMembergroupBox.Controls.Add(CreateMermberButton);
            AddNewMembergroupBox.Controls.Add(PhoneValueTextBox);
            AddNewMembergroupBox.Controls.Add(PhoneLabel);
            AddNewMembergroupBox.Controls.Add(LastNameValueTextBox);
            AddNewMembergroupBox.Controls.Add(EmailLabel);
            AddNewMembergroupBox.Controls.Add(EmailValueTextBox);
            AddNewMembergroupBox.Controls.Add(LastNameLabel);
            AddNewMembergroupBox.Controls.Add(FirstNameValueTextBox);
            AddNewMembergroupBox.Controls.Add(FirstNameLabel);
            AddNewMembergroupBox.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AddNewMembergroupBox.Location = new Point(24, 321);
            AddNewMembergroupBox.Name = "AddNewMembergroupBox";
            AddNewMembergroupBox.Size = new Size(396, 318);
            AddNewMembergroupBox.TabIndex = 20;
            AddNewMembergroupBox.TabStop = false;
            AddNewMembergroupBox.Text = "Add New Member";
            AddNewMembergroupBox.Enter += AddNewMembergroupBox_Enter;
            // 
            // CreateMermberButton
            // 
            CreateMermberButton.BackColor = SystemColors.Control;
            CreateMermberButton.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CreateMermberButton.Location = new Point(102, 253);
            CreateMermberButton.Margin = new Padding(3, 4, 3, 4);
            CreateMermberButton.Name = "CreateMermberButton";
            CreateMermberButton.Size = new Size(151, 46);
            CreateMermberButton.TabIndex = 29;
            CreateMermberButton.Text = "Create Mermber";
            CreateMermberButton.UseVisualStyleBackColor = false;
            CreateMermberButton.Click += CreateMermberButton_Click;
            // 
            // PhoneValueTextBox
            // 
            PhoneValueTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PhoneValueTextBox.Location = new Point(134, 192);
            PhoneValueTextBox.Name = "PhoneValueTextBox";
            PhoneValueTextBox.Size = new Size(209, 34);
            PhoneValueTextBox.TabIndex = 28;
            // 
            // PhoneLabel
            // 
            PhoneLabel.AutoSize = true;
            PhoneLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PhoneLabel.Location = new Point(25, 195);
            PhoneLabel.Name = "PhoneLabel";
            PhoneLabel.Size = new Size(67, 28);
            PhoneLabel.TabIndex = 27;
            PhoneLabel.Text = "Phone";
            // 
            // LastNameValueTextBox
            // 
            LastNameValueTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LastNameValueTextBox.Location = new Point(134, 91);
            LastNameValueTextBox.Name = "LastNameValueTextBox";
            LastNameValueTextBox.Size = new Size(209, 34);
            LastNameValueTextBox.TabIndex = 26;
            // 
            // EmailLabel
            // 
            EmailLabel.AutoSize = true;
            EmailLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            EmailLabel.Location = new Point(25, 141);
            EmailLabel.Name = "EmailLabel";
            EmailLabel.Size = new Size(59, 28);
            EmailLabel.TabIndex = 25;
            EmailLabel.Text = "Email";
            // 
            // EmailValueTextBox
            // 
            EmailValueTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            EmailValueTextBox.Location = new Point(134, 141);
            EmailValueTextBox.Name = "EmailValueTextBox";
            EmailValueTextBox.Size = new Size(209, 34);
            EmailValueTextBox.TabIndex = 24;
            // 
            // LastNameLabel
            // 
            LastNameLabel.AutoSize = true;
            LastNameLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LastNameLabel.Location = new Point(22, 94);
            LastNameLabel.Name = "LastNameLabel";
            LastNameLabel.Size = new Size(103, 28);
            LastNameLabel.TabIndex = 23;
            LastNameLabel.Text = "Last Name";
            // 
            // FirstNameValueTextBox
            // 
            FirstNameValueTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FirstNameValueTextBox.Location = new Point(134, 41);
            FirstNameValueTextBox.Name = "FirstNameValueTextBox";
            FirstNameValueTextBox.Size = new Size(209, 34);
            FirstNameValueTextBox.TabIndex = 22;
            // 
            // FirstNameLabel
            // 
            FirstNameLabel.AutoSize = true;
            FirstNameLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FirstNameLabel.Location = new Point(22, 41);
            FirstNameLabel.Name = "FirstNameLabel";
            FirstNameLabel.Size = new Size(106, 28);
            FirstNameLabel.TabIndex = 21;
            FirstNameLabel.Text = "First Name";
            // 
            // TeamMembersListBox
            // 
            TeamMembersListBox.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TeamMembersListBox.FormattingEnabled = true;
            TeamMembersListBox.Location = new Point(465, 108);
            TeamMembersListBox.Name = "TeamMembersListBox";
            TeamMembersListBox.Size = new Size(374, 531);
            TeamMembersListBox.TabIndex = 21;
            TeamMembersListBox.SelectedIndexChanged += TeamMembersListBox_SelectedIndexChanged;
            // 
            // DeleteSelectedMembersButton
            // 
            DeleteSelectedMembersButton.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DeleteSelectedMembersButton.Location = new Point(865, 335);
            DeleteSelectedMembersButton.Margin = new Padding(3, 4, 3, 4);
            DeleteSelectedMembersButton.Name = "DeleteSelectedMembersButton";
            DeleteSelectedMembersButton.Size = new Size(121, 87);
            DeleteSelectedMembersButton.TabIndex = 22;
            DeleteSelectedMembersButton.Text = "Delete Selected";
            DeleteSelectedMembersButton.UseVisualStyleBackColor = true;
            DeleteSelectedMembersButton.Click += DeleteSelectedMembersButton_Click;
            // 
            // CreateTeamtButton
            // 
            CreateTeamtButton.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CreateTeamtButton.Location = new Point(431, 671);
            CreateTeamtButton.Margin = new Padding(3, 4, 3, 4);
            CreateTeamtButton.Name = "CreateTeamtButton";
            CreateTeamtButton.Size = new Size(189, 60);
            CreateTeamtButton.TabIndex = 25;
            CreateTeamtButton.Text = "Create Team";
            CreateTeamtButton.UseVisualStyleBackColor = true;
            CreateTeamtButton.Click += CreateTeamtButton_Click;
            // 
            // CreateTeamForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1009, 744);
            Controls.Add(CreateTeamtButton);
            Controls.Add(DeleteSelectedMembersButton);
            Controls.Add(TeamMembersListBox);
            Controls.Add(AddNewMembergroupBox);
            Controls.Add(AddMemberButton);
            Controls.Add(SelectMemberDropDown);
            Controls.Add(SelectMemberLabel);
            Controls.Add(TeamNameValueTextBox);
            Controls.Add(TeamNameLabel);
            Controls.Add(CreateTeamLabel);
            Name = "CreateTeamForm";
            Text = "Create Team";
            AddNewMembergroupBox.ResumeLayout(false);
            AddNewMembergroupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TeamNameValueTextBox;
        private Label TeamNameLabel;
        private Label CreateTeamLabel;
        private Button AddMemberButton;
        private ComboBox SelectMemberDropDown;
        private Label SelectMemberLabel;
        private GroupBox AddNewMembergroupBox;
        private TextBox PhoneValueTextBox;
        private Label PhoneLabel;
        private TextBox LastNameValueTextBox;
        private Label EmailLabel;
        private TextBox EmailValueTextBox;
        private Label LastNameLabel;
        private TextBox FirstNameValueTextBox;
        private Label FirstNameLabel;
        private Button CreateMermberButton;
        private ListBox TeamMembersListBox;
        private Button DeleteSelectedMembersButton;
        private Button CreateTeamtButton;
    }
}