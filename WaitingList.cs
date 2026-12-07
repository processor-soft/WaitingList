// #define DebugXmlSaveLoad

using System;
using System.Text;
using System.Windows.Forms;
using System.Xml;

#if DebugXmlSaveLoad
using System.Diagnostics;
#endif

namespace Waiting_List {
    public partial class WaitingList : Form {
        #region Autosave
        private readonly Timer AutoSaveTimer = new Timer();
        private void ApplyAutoSaveSettings() {
            AutoSaveTimer.Stop();
            if (Properties.Settings.Default.isAutosaveEnabled && Properties.Settings.Default.autosaveInterval > 0) {
                AutoSaveTimer.Interval = Properties.Settings.Default.autosaveInterval * 1000;
                AutoSaveTimer.Start();
            }
        }
        #endregion
        public WaitingList() {
            InitializeComponent();
        }
        private void AddReservationButton_Click(object sender, EventArgs e) {
            using (var reservationForm = new ReservationData()) {
                if (reservationForm.ShowDialog(this) != DialogResult.OK) return;
                DateTime dtp = reservationForm.ReservationDateTime.Value;
                string[] row = {
                    $"{dtp:MMMM dd, yyyy}",
                    reservationForm.ReservationName.Text,
                    $"{dtp:hh:mm tt (HH:mm)}",
                    reservationForm.ReservationPeopleCount.Text,
                    reservationForm.ReservationPhoneNumber.Text,
                    "Not seated"
                };
                ReservationGrid.Rows.Add(row);
            }
        }

        private int GetSelectedReservationIndex() {
            if (ReservationGrid.SelectedCells.Count == 0) return -1;
            int idx = ReservationGrid.SelectedCells[0].RowIndex;
            if (idx < 0 || ReservationGrid.Rows[idx].IsNewRow) return -1;
            return idx;
        }

        private void ShowSelectReservationMessage() {
            MessageBox.Show("Select a reservation first.", "Waiting List", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void DeleteReservationButton_Click(object sender, EventArgs e) {
            int idx = GetSelectedReservationIndex();
            if (idx == -1) {
                ShowSelectReservationMessage();
                return;
            }
            ReservationGrid.Rows.RemoveAt(idx);
        }

        private void ReservationArrivedButton_Click(object sender, EventArgs e) {
            int idx = GetSelectedReservationIndex();
            if (idx == -1) {
                ShowSelectReservationMessage();
                return;
            }
            ReservationGrid.Rows[idx].Cells[ReservationGrid.ColumnCount - 1].Value = $"{DateTime.Now:hh:mm tt (HH:mm)}";
        }
#if DebugXmlSaveLoad
        private static string PrettyXml(string xml) { // https://stackoverflow.com/a/14449850
            var stringBuilder = new StringBuilder();

            var element = System.Xml.Linq.XElement.Parse(xml);

            var settings = new XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            settings.Indent = true;
            settings.NewLineOnAttributes = true;

            using (var xmlWriter = XmlWriter.Create(stringBuilder, settings)) {
                element.Save(xmlWriter);
            }

            return stringBuilder.ToString();
        }
#endif
        #region Save / Load
        private void SaveReservationGrid(bool showSavedMessage = true) {
            XmlDocument xmlDocument = new XmlDocument();
            XmlElement xmlRoot = xmlDocument.CreateElement("root");
            for (int i = 0; i < ReservationGrid.RowCount - 1; i++) {
                XmlElement xmlRow = xmlDocument.CreateElement("row");
                foreach (DataGridViewCell cell in ReservationGrid.Rows[i].Cells) {
                    XmlElement xmlCell = xmlDocument.CreateElement("cell");
                    xmlCell.InnerText = (string)cell.Value;
                    xmlRow.AppendChild(xmlCell);
                }
                xmlRoot.AppendChild(xmlRow);
            }
            xmlDocument.AppendChild(xmlRoot);
#if DebugXmlSaveLoad
            Debug.WriteLine($"Saving the following XML:\n{PrettyXml(xmlDocument.InnerXml)}");
#endif
            Properties.Settings.Default.savedReservations = Encoding.GetEncoding("ISO-8859-1").GetString(CompressDecompressString.Zip(xmlDocument.InnerXml));
            Properties.Settings.Default.Save();
            if (showSavedMessage) {
                MessageBox.Show("Saved!", "Waiting List", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void LoadReservationGrid() {
            string savedReservations = Properties.Settings.Default.savedReservations;
            if (string.IsNullOrEmpty(savedReservations)) {
                MessageBox.Show("There are no saved reservations to load.", "Waiting List", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            ClearReservationGrid();
            string XmlString = CompressDecompressString.Unzip(Encoding.GetEncoding("ISO-8859-1").GetBytes(savedReservations));
#if DebugXmlSaveLoad
            Debug.WriteLine($"Loading the following XML:\n{PrettyXml(XmlString)}");
#endif
            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.LoadXml(XmlString);
            XmlNode xmlRoot = xmlDocument.ChildNodes[0];
            for (int i = 0; i < xmlRoot.ChildNodes.Count; i++) {
                XmlNode xmlRow = xmlRoot.ChildNodes[i];
                string[] row = new string[ReservationGrid.ColumnCount];
                for (int j = 0; j < ReservationGrid.ColumnCount; j++) {
                    row[j] = xmlRow.ChildNodes[j].InnerText;
                }
                ReservationGrid.Rows.Add(row);
            }
        }
        private void ClearReservationGrid() {
            for (int i = ReservationGrid.RowCount - 1; i > 0; i--) { // -1 excludes uncommited new row
                ReservationGrid.Rows.RemoveAt(i - 1);
            }
        }
        private void SaveToolStripMenuItem_Click(object sender, EventArgs e) => SaveReservationGrid();

        private void LoadToolStripMenuItem_Click(object sender, EventArgs e) => LoadReservationGrid();
        #endregion
        private void ClearAllToolStripMenuItem_Click(object sender, EventArgs e) => ClearReservationGrid();

        private void AutoSaveToolStripMenuItem_Click(object sender, EventArgs e) {
            using (var autoSaveForm = new AutoSaveConfig()) {
                if (autoSaveForm.ShowDialog(this) != DialogResult.OK) return;
                bool enabled = autoSaveForm.EnableAutosaveCheckBox.Checked;
                int.TryParse(autoSaveForm.AutosaveIntervalMaskedEditBox.Text.Replace(" ", ""), out int interval);
                if (enabled && interval <= 0) {
                    MessageBox.Show("Enter an autosave interval of at least 1 second.", "Waiting List", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Properties.Settings.Default.isAutosaveEnabled = enabled;
                Properties.Settings.Default.autosaveInterval = interval;
                Properties.Settings.Default.Save();
            }
            ApplyAutoSaveSettings();
        }

        private void WaitingList_FormClosing(object sender, FormClosingEventArgs e) {
            AutoSaveTimer.Stop();
        }

        private void WaitingList_Load(object sender, EventArgs e) {
            AutoSaveTimer.Tick += (s, args) => SaveReservationGrid(showSavedMessage: false);
        }
    }
}
