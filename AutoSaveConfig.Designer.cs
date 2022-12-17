namespace Waiting_List {
    partial class AutoSaveConfig {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AutoSaveConfig));
            this.EnableAutosaveCheckBox = new System.Windows.Forms.CheckBox();
            this.OptionsGroupBox = new System.Windows.Forms.GroupBox();
            this.AutosaveIntervalMaskedEditBox = new System.Windows.Forms.MaskedTextBox();
            this.AutosaveIntervalLabel = new System.Windows.Forms.Label();
            this._UseNewSettingsButton = new System.Windows.Forms.Button();
            this._DiscardChangesButton = new System.Windows.Forms.Button();
            this.OptionsGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // EnableAutosaveCheckBox
            // 
            this.EnableAutosaveCheckBox.AutoSize = true;
            this.EnableAutosaveCheckBox.Location = new System.Drawing.Point(13, 12);
            this.EnableAutosaveCheckBox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.EnableAutosaveCheckBox.Name = "EnableAutosaveCheckBox";
            this.EnableAutosaveCheckBox.Size = new System.Drawing.Size(113, 19);
            this.EnableAutosaveCheckBox.TabIndex = 0;
            this.EnableAutosaveCheckBox.Text = "Enable Autosave";
            this.EnableAutosaveCheckBox.UseVisualStyleBackColor = true;
            this.EnableAutosaveCheckBox.CheckedChanged += new System.EventHandler(this.EnableAutosaveCheckBox_CheckedChanged);
            // 
            // OptionsGroupBox
            // 
            this.OptionsGroupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.OptionsGroupBox.Controls.Add(this.AutosaveIntervalMaskedEditBox);
            this.OptionsGroupBox.Controls.Add(this.AutosaveIntervalLabel);
            this.OptionsGroupBox.Location = new System.Drawing.Point(12, 37);
            this.OptionsGroupBox.Name = "OptionsGroupBox";
            this.OptionsGroupBox.Size = new System.Drawing.Size(298, 51);
            this.OptionsGroupBox.TabIndex = 1;
            this.OptionsGroupBox.TabStop = false;
            this.OptionsGroupBox.Text = "Options";
            // 
            // AutosaveIntervalMaskedEditBox
            // 
            this.AutosaveIntervalMaskedEditBox.Location = new System.Drawing.Point(167, 22);
            this.AutosaveIntervalMaskedEditBox.Mask = "00000";
            this.AutosaveIntervalMaskedEditBox.Name = "AutosaveIntervalMaskedEditBox";
            this.AutosaveIntervalMaskedEditBox.Size = new System.Drawing.Size(125, 23);
            this.AutosaveIntervalMaskedEditBox.TabIndex = 3;
            this.AutosaveIntervalMaskedEditBox.ValidatingType = typeof(int);
            // 
            // AutosaveIntervalLabel
            // 
            this.AutosaveIntervalLabel.AutoSize = true;
            this.AutosaveIntervalLabel.Location = new System.Drawing.Point(6, 25);
            this.AutosaveIntervalLabel.Name = "AutosaveIntervalLabel";
            this.AutosaveIntervalLabel.Size = new System.Drawing.Size(155, 15);
            this.AutosaveIntervalLabel.TabIndex = 1;
            this.AutosaveIntervalLabel.Text = "Autosave Interval (seconds):";
            // 
            // _UseNewSettingsButton
            // 
            this._UseNewSettingsButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._UseNewSettingsButton.Location = new System.Drawing.Point(12, 94);
            this._UseNewSettingsButton.Name = "_UseNewSettingsButton";
            this._UseNewSettingsButton.Size = new System.Drawing.Size(298, 23);
            this._UseNewSettingsButton.TabIndex = 2;
            this._UseNewSettingsButton.Text = "Use new settings";
            this._UseNewSettingsButton.UseVisualStyleBackColor = true;
            this._UseNewSettingsButton.Click += new System.EventHandler(this._UseNewSettingsButton_Click);
            // 
            // _DiscardChangesButton
            // 
            this._DiscardChangesButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._DiscardChangesButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._DiscardChangesButton.Location = new System.Drawing.Point(12, 123);
            this._DiscardChangesButton.Name = "_DiscardChangesButton";
            this._DiscardChangesButton.Size = new System.Drawing.Size(298, 23);
            this._DiscardChangesButton.TabIndex = 3;
            this._DiscardChangesButton.Text = "Discard changes";
            this._DiscardChangesButton.UseVisualStyleBackColor = true;
            this._DiscardChangesButton.Click += new System.EventHandler(this._DiscardChangesButton_Click);
            // 
            // AutoSaveConfig
            // 
            this.AcceptButton = this._UseNewSettingsButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this._DiscardChangesButton;
            this.ClientSize = new System.Drawing.Size(322, 158);
            this.Controls.Add(this._DiscardChangesButton);
            this.Controls.Add(this._UseNewSettingsButton);
            this.Controls.Add(this.OptionsGroupBox);
            this.Controls.Add(this.EnableAutosaveCheckBox);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MinimumSize = new System.Drawing.Size(338, 197);
            this.Name = "AutoSaveConfig";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Configure Autosave Feature";
            this.Load += new System.EventHandler(this.AutoSaveConfig_Load);
            this.OptionsGroupBox.ResumeLayout(false);
            this.OptionsGroupBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.CheckBox EnableAutosaveCheckBox;
        public System.Windows.Forms.MaskedTextBox AutosaveIntervalMaskedEditBox;
        private System.Windows.Forms.GroupBox OptionsGroupBox;
        private System.Windows.Forms.Label AutosaveIntervalLabel;
        private System.Windows.Forms.Button _UseNewSettingsButton;
        private System.Windows.Forms.Button _DiscardChangesButton;
    }
}