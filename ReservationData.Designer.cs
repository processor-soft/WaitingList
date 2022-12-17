namespace Waiting_List {
    partial class ReservationData {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReservationData));
            this.ReservationDateTime = new System.Windows.Forms.DateTimePicker();
            this.DateTimeLabel = new System.Windows.Forms.Label();
            this.DateTimePanel = new System.Windows.Forms.Panel();
            this.NamePanel = new System.Windows.Forms.Panel();
            this.ReservationName = new System.Windows.Forms.TextBox();
            this.NameLabel = new System.Windows.Forms.Label();
            this.NumberOfPeoplePanel = new System.Windows.Forms.Panel();
            this.ReservationPeopleCount = new System.Windows.Forms.MaskedTextBox();
            this.NumberOfPeopleLabel = new System.Windows.Forms.Label();
            this.PhoneNumberPanel = new System.Windows.Forms.Panel();
            this.ReservationPhoneNumber = new System.Windows.Forms.MaskedTextBox();
            this.PhoneNumberLabel = new System.Windows.Forms.Label();
            this._AddButton = new System.Windows.Forms.Button();
            this._CancelButton = new System.Windows.Forms.Button();
            this.DateTimePanel.SuspendLayout();
            this.NamePanel.SuspendLayout();
            this.NumberOfPeoplePanel.SuspendLayout();
            this.PhoneNumberPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // ReservationDateTime
            // 
            this.ReservationDateTime.CustomFormat = "dd/MM/yyyy, HH:mm:ss tt";
            this.ReservationDateTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReservationDateTime.Enabled = false;
            this.ReservationDateTime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReservationDateTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.ReservationDateTime.Location = new System.Drawing.Point(100, 0);
            this.ReservationDateTime.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.ReservationDateTime.Name = "ReservationDateTime";
            this.ReservationDateTime.Size = new System.Drawing.Size(188, 23);
            this.ReservationDateTime.TabIndex = 0;
            this.ReservationDateTime.Value = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            // 
            // DateTimeLabel
            // 
            this.DateTimeLabel.Dock = System.Windows.Forms.DockStyle.Left;
            this.DateTimeLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DateTimeLabel.Location = new System.Drawing.Point(0, 0);
            this.DateTimeLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.DateTimeLabel.Name = "DateTimeLabel";
            this.DateTimeLabel.Size = new System.Drawing.Size(100, 23);
            this.DateTimeLabel.TabIndex = 1;
            this.DateTimeLabel.Text = "Date & Time:";
            this.DateTimeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.DateTimeLabel.UseMnemonic = false;
            // 
            // DateTimePanel
            // 
            this.DateTimePanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DateTimePanel.Controls.Add(this.ReservationDateTime);
            this.DateTimePanel.Controls.Add(this.DateTimeLabel);
            this.DateTimePanel.Location = new System.Drawing.Point(12, 12);
            this.DateTimePanel.Name = "DateTimePanel";
            this.DateTimePanel.Size = new System.Drawing.Size(288, 23);
            this.DateTimePanel.TabIndex = 2;
            // 
            // NamePanel
            // 
            this.NamePanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.NamePanel.Controls.Add(this.ReservationName);
            this.NamePanel.Controls.Add(this.NameLabel);
            this.NamePanel.Location = new System.Drawing.Point(12, 41);
            this.NamePanel.Name = "NamePanel";
            this.NamePanel.Size = new System.Drawing.Size(288, 23);
            this.NamePanel.TabIndex = 3;
            // 
            // ReservationName
            // 
            this.ReservationName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReservationName.Location = new System.Drawing.Point(55, 0);
            this.ReservationName.Name = "ReservationName";
            this.ReservationName.Size = new System.Drawing.Size(233, 23);
            this.ReservationName.TabIndex = 1;
            // 
            // NameLabel
            // 
            this.NameLabel.Dock = System.Windows.Forms.DockStyle.Left;
            this.NameLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NameLabel.Location = new System.Drawing.Point(0, 0);
            this.NameLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.NameLabel.Name = "NameLabel";
            this.NameLabel.Size = new System.Drawing.Size(55, 23);
            this.NameLabel.TabIndex = 1;
            this.NameLabel.Text = "Name:";
            this.NameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.NameLabel.UseMnemonic = false;
            // 
            // NumberOfPeoplePanel
            // 
            this.NumberOfPeoplePanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.NumberOfPeoplePanel.Controls.Add(this.ReservationPeopleCount);
            this.NumberOfPeoplePanel.Controls.Add(this.NumberOfPeopleLabel);
            this.NumberOfPeoplePanel.Location = new System.Drawing.Point(12, 70);
            this.NumberOfPeoplePanel.Name = "NumberOfPeoplePanel";
            this.NumberOfPeoplePanel.Size = new System.Drawing.Size(288, 23);
            this.NumberOfPeoplePanel.TabIndex = 4;
            // 
            // ReservationPeopleCount
            // 
            this.ReservationPeopleCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReservationPeopleCount.Location = new System.Drawing.Point(91, 0);
            this.ReservationPeopleCount.Mask = "00000";
            this.ReservationPeopleCount.Name = "ReservationPeopleCount";
            this.ReservationPeopleCount.Size = new System.Drawing.Size(197, 23);
            this.ReservationPeopleCount.TabIndex = 2;
            this.ReservationPeopleCount.ValidatingType = typeof(int);
            // 
            // NumberOfPeopleLabel
            // 
            this.NumberOfPeopleLabel.Dock = System.Windows.Forms.DockStyle.Left;
            this.NumberOfPeopleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NumberOfPeopleLabel.Location = new System.Drawing.Point(0, 0);
            this.NumberOfPeopleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.NumberOfPeopleLabel.Name = "NumberOfPeopleLabel";
            this.NumberOfPeopleLabel.Size = new System.Drawing.Size(91, 23);
            this.NumberOfPeopleLabel.TabIndex = 1;
            this.NumberOfPeopleLabel.Text = "# of people:";
            this.NumberOfPeopleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.NumberOfPeopleLabel.UseMnemonic = false;
            // 
            // PhoneNumberPanel
            // 
            this.PhoneNumberPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PhoneNumberPanel.Controls.Add(this.ReservationPhoneNumber);
            this.PhoneNumberPanel.Controls.Add(this.PhoneNumberLabel);
            this.PhoneNumberPanel.Location = new System.Drawing.Point(12, 99);
            this.PhoneNumberPanel.Name = "PhoneNumberPanel";
            this.PhoneNumberPanel.Size = new System.Drawing.Size(288, 23);
            this.PhoneNumberPanel.TabIndex = 5;
            // 
            // ReservationPhoneNumber
            // 
            this.ReservationPhoneNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReservationPhoneNumber.Location = new System.Drawing.Point(116, 0);
            this.ReservationPhoneNumber.Mask = "(999) 000-0000";
            this.ReservationPhoneNumber.Name = "ReservationPhoneNumber";
            this.ReservationPhoneNumber.Size = new System.Drawing.Size(172, 23);
            this.ReservationPhoneNumber.TabIndex = 3;
            // 
            // PhoneNumberLabel
            // 
            this.PhoneNumberLabel.Dock = System.Windows.Forms.DockStyle.Left;
            this.PhoneNumberLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PhoneNumberLabel.Location = new System.Drawing.Point(0, 0);
            this.PhoneNumberLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.PhoneNumberLabel.Name = "PhoneNumberLabel";
            this.PhoneNumberLabel.Size = new System.Drawing.Size(116, 23);
            this.PhoneNumberLabel.TabIndex = 1;
            this.PhoneNumberLabel.Text = "Phone number:";
            this.PhoneNumberLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.PhoneNumberLabel.UseMnemonic = false;
            // 
            // _AddButton
            // 
            this._AddButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._AddButton.Location = new System.Drawing.Point(12, 128);
            this._AddButton.Name = "_AddButton";
            this._AddButton.Size = new System.Drawing.Size(288, 23);
            this._AddButton.TabIndex = 6;
            this._AddButton.Text = "Add";
            this._AddButton.UseVisualStyleBackColor = true;
            this._AddButton.Click += new System.EventHandler(this._AddButton_Click);
            // 
            // _CancelButton
            // 
            this._CancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._CancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._CancelButton.Location = new System.Drawing.Point(12, 157);
            this._CancelButton.Name = "_CancelButton";
            this._CancelButton.Size = new System.Drawing.Size(288, 23);
            this._CancelButton.TabIndex = 7;
            this._CancelButton.Text = "Cancel";
            this._CancelButton.UseVisualStyleBackColor = true;
            this._CancelButton.Click += new System.EventHandler(this._CancelButton_Click);
            // 
            // ReservationData
            // 
            this.AcceptButton = this._AddButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this._CancelButton;
            this.ClientSize = new System.Drawing.Size(312, 192);
            this.Controls.Add(this._CancelButton);
            this.Controls.Add(this._AddButton);
            this.Controls.Add(this.PhoneNumberPanel);
            this.Controls.Add(this.NumberOfPeoplePanel);
            this.Controls.Add(this.NamePanel);
            this.Controls.Add(this.DateTimePanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MinimumSize = new System.Drawing.Size(328, 231);
            this.Name = "ReservationData";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reservation Data";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ReservationData_FormClosing);
            this.Load += new System.EventHandler(this.ReservationData_Load);
            this.DateTimePanel.ResumeLayout(false);
            this.NamePanel.ResumeLayout(false);
            this.NamePanel.PerformLayout();
            this.NumberOfPeoplePanel.ResumeLayout(false);
            this.NumberOfPeoplePanel.PerformLayout();
            this.PhoneNumberPanel.ResumeLayout(false);
            this.PhoneNumberPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.DateTimePicker ReservationDateTime;
        public System.Windows.Forms.TextBox        ReservationName;
        public System.Windows.Forms.MaskedTextBox  ReservationPeopleCount;
        public System.Windows.Forms.MaskedTextBox  ReservationPhoneNumber;
        private System.Windows.Forms.Label DateTimeLabel;
        private System.Windows.Forms.Panel DateTimePanel;
        private System.Windows.Forms.Panel NamePanel;
        private System.Windows.Forms.Label NameLabel;
        private System.Windows.Forms.Panel NumberOfPeoplePanel;
        private System.Windows.Forms.Label NumberOfPeopleLabel;
        private System.Windows.Forms.Panel PhoneNumberPanel;
        private System.Windows.Forms.Label PhoneNumberLabel;
        private System.Windows.Forms.Button _AddButton;
        private System.Windows.Forms.Button _CancelButton;
    }
}