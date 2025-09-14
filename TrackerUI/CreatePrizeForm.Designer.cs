namespace TrackerUI
{
    partial class CreatePrizeForm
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
            CreatePrizeLabel = new Label();
            PrizePercentageValueTextBox = new TextBox();
            PrizePercentageLabel = new Label();
            PlaceNameValueTextBox = new TextBox();
            PrizeAmountLabel = new Label();
            PrizeAmountValueTextBox = new TextBox();
            PlaceNameLabel = new Label();
            PlaceNumberValueTextBox = new TextBox();
            PlaceNumberLabel = new Label();
            CreatePrizetButton = new Button();
            ORlabel = new Label();
            SuspendLayout();
            // 
            // CreatePrizeLabel
            // 
            CreatePrizeLabel.AutoSize = true;
            CreatePrizeLabel.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CreatePrizeLabel.Location = new Point(41, 44);
            CreatePrizeLabel.Name = "CreatePrizeLabel";
            CreatePrizeLabel.Size = new Size(166, 38);
            CreatePrizeLabel.TabIndex = 13;
            CreatePrizeLabel.Text = "Create Prize";
            // 
            // PrizePercentageValueTextBox
            // 
            PrizePercentageValueTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PrizePercentageValueTextBox.Location = new Point(242, 335);
            PrizePercentageValueTextBox.Name = "PrizePercentageValueTextBox";
            PrizePercentageValueTextBox.Size = new Size(233, 34);
            PrizePercentageValueTextBox.TabIndex = 37;
            PrizePercentageValueTextBox.Text = "0";
            // 
            // PrizePercentageLabel
            // 
            PrizePercentageLabel.AutoSize = true;
            PrizePercentageLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PrizePercentageLabel.Location = new Point(81, 338);
            PrizePercentageLabel.Name = "PrizePercentageLabel";
            PrizePercentageLabel.Size = new Size(155, 28);
            PrizePercentageLabel.TabIndex = 36;
            PrizePercentageLabel.Text = "Prize Percentage";
            // 
            // PlaceNameValueTextBox
            // 
            PlaceNameValueTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PlaceNameValueTextBox.Location = new Point(242, 172);
            PlaceNameValueTextBox.Name = "PlaceNameValueTextBox";
            PlaceNameValueTextBox.Size = new Size(233, 34);
            PlaceNameValueTextBox.TabIndex = 35;
            // 
            // PrizeAmountLabel
            // 
            PrizeAmountLabel.AutoSize = true;
            PrizeAmountLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PrizeAmountLabel.Location = new Point(81, 225);
            PrizeAmountLabel.Name = "PrizeAmountLabel";
            PrizeAmountLabel.Size = new Size(130, 28);
            PrizeAmountLabel.TabIndex = 34;
            PrizeAmountLabel.Text = "Prize Amount";
            // 
            // PrizeAmountValueTextBox
            // 
            PrizeAmountValueTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PrizeAmountValueTextBox.Location = new Point(242, 225);
            PrizeAmountValueTextBox.Name = "PrizeAmountValueTextBox";
            PrizeAmountValueTextBox.Size = new Size(233, 34);
            PrizeAmountValueTextBox.TabIndex = 33;
            PrizeAmountValueTextBox.Text = "0";
            // 
            // PlaceNameLabel
            // 
            PlaceNameLabel.AutoSize = true;
            PlaceNameLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PlaceNameLabel.Location = new Point(78, 178);
            PlaceNameLabel.Name = "PlaceNameLabel";
            PlaceNameLabel.Size = new Size(114, 28);
            PlaceNameLabel.TabIndex = 32;
            PlaceNameLabel.Text = "Place Name";
            // 
            // PlaceNumberValueTextBox
            // 
            PlaceNumberValueTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PlaceNumberValueTextBox.Location = new Point(242, 125);
            PlaceNumberValueTextBox.Name = "PlaceNumberValueTextBox";
            PlaceNumberValueTextBox.Size = new Size(233, 34);
            PlaceNumberValueTextBox.TabIndex = 31;
            // 
            // PlaceNumberLabel
            // 
            PlaceNumberLabel.AutoSize = true;
            PlaceNumberLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PlaceNumberLabel.Location = new Point(78, 125);
            PlaceNumberLabel.Name = "PlaceNumberLabel";
            PlaceNumberLabel.Size = new Size(134, 28);
            PlaceNumberLabel.TabIndex = 30;
            PlaceNumberLabel.Text = "Place Number";
            // 
            // CreatePrizetButton
            // 
            CreatePrizetButton.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CreatePrizetButton.Location = new Point(179, 452);
            CreatePrizetButton.Margin = new Padding(3, 4, 3, 4);
            CreatePrizetButton.Name = "CreatePrizetButton";
            CreatePrizetButton.Size = new Size(189, 60);
            CreatePrizetButton.TabIndex = 38;
            CreatePrizetButton.Text = "Create Prize";
            CreatePrizetButton.UseVisualStyleBackColor = true;
            CreatePrizetButton.Click += CreatePrizetButton_Click;
            // 
            // ORlabel
            // 
            ORlabel.AutoSize = true;
            ORlabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ORlabel.Location = new Point(242, 285);
            ORlabel.Name = "ORlabel";
            ORlabel.Size = new Size(55, 28);
            ORlabel.TabIndex = 39;
            ORlabel.Text = "-OR-";
            // 
            // CreatePrizeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(562, 560);
            Controls.Add(ORlabel);
            Controls.Add(CreatePrizetButton);
            Controls.Add(PrizePercentageValueTextBox);
            Controls.Add(PrizePercentageLabel);
            Controls.Add(PlaceNameValueTextBox);
            Controls.Add(PrizeAmountLabel);
            Controls.Add(PrizeAmountValueTextBox);
            Controls.Add(PlaceNameLabel);
            Controls.Add(PlaceNumberValueTextBox);
            Controls.Add(PlaceNumberLabel);
            Controls.Add(CreatePrizeLabel);
            Name = "CreatePrizeForm";
            Text = "CreatePrizeForm";
            Load += CreatePrizeForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label CreatePrizeLabel;
        private TextBox PrizePercentageValueTextBox;
        private Label PrizePercentageLabel;
        private TextBox PlaceNameValueTextBox;
        private Label PrizeAmountLabel;
        private TextBox PrizeAmountValueTextBox;
        private Label PlaceNameLabel;
        private TextBox PlaceNumberValueTextBox;
        private Label PlaceNumberLabel;
        private Button CreatePrizetButton;
        private Label ORlabel;
    }
}