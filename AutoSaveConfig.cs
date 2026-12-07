using System;
using System.Windows.Forms;

namespace Waiting_List {
    public partial class AutoSaveConfig : Form {
        public AutoSaveConfig() {
            InitializeComponent();
        }

        private void _UseNewSettingsButton_Click(object sender, EventArgs e) {
            DialogResult = DialogResult.OK;
        }

        private void _DiscardChangesButton_Click(object sender, EventArgs e) {
            DialogResult = DialogResult.Cancel;
        }

        private void EnableAutosaveCheckBox_CheckedChanged(object sender, EventArgs e) {
            OptionsGroupBox.Enabled = EnableAutosaveCheckBox.Checked;
        }

        private void AutoSaveConfig_Load(object sender, EventArgs e) {
            EnableAutosaveCheckBox.Checked = Properties.Settings.Default.isAutosaveEnabled;
            EnableAutosaveCheckBox_CheckedChanged(null, null);
            AutosaveIntervalMaskedEditBox.Text = Properties.Settings.Default.autosaveInterval.ToString();
        }
    }
}
