// #define DebugXmlSaveLoad

using System;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Threading;

#if DebugXmlSaveLoad
using System.Diagnostics;
#endif

namespace Waiting_List {
    public partial class WaitingList : Form {
        private ReservationData ReservationDataForm = new ReservationData();
        private AutoSaveConfig AutoSaveConfigForm = new AutoSaveConfig();
        #region Autosave
        private Thread AutoSaveThread;
        private bool AutoSaveThreadIsSuspended;
        private void AutoSave() {
            int delay = Properties.Settings.Default.autosaveInterval * 1000;
            while (true) {
                while (AutoSaveThreadIsSuspended) { Thread.Sleep(250); }
                SaveReservationGrid();
                Thread.Sleep(delay);
            }
        }
        #endregion
        public WaitingList() {
            InitializeComponent();
        }
        private void AddReservationButton_Click(object sender, EventArgs e) {
            if (ReservationDataForm.ShowDialog() != DialogResult.OK) return;
            DateTime dtp = ReservationDataForm.ReservationDateTime.Value;
            string[] row = {
                $"{dtp:MMMM dd, yyyy}",
                ReservationDataForm.ReservationName.Text,
                $"{dtp:hh:mm tt (HH:mm)}",
                ReservationDataForm.ReservationPeopleCount.Text,
                ReservationDataForm.ReservationPhoneNumber.Text,
                "Not seated"
            };
            ReservationGrid.Rows.Add(row);
        }

        private void DeleteReservationButton_Click(object sender, EventArgs e) {
            int idx = ReservationGrid.SelectedCells[0].RowIndex;
            if ((idx == -1) || (idx >= ReservationGrid.RowCount - 1)) MessageBox.Show("You cannot do that.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            ReservationGrid.Rows.RemoveAt(idx);
        }

        private void ReservationArrivedButton_Click(object sender, EventArgs e) {
            int idx = ReservationGrid.SelectedCells[0].RowIndex;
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
            ClearReservationGrid();
            string XmlString = CompressDecompressString.Unzip(Encoding.GetEncoding("ISO-8859-1").GetBytes(Properties.Settings.Default.savedReservations));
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
            AutoSaveThreadIsSuspended = true;
            if (AutoSaveConfigForm.ShowDialog() != DialogResult.OK) return;
            Properties.Settings.Default.isAutosaveEnabled = AutoSaveConfigForm.EnableAutosaveCheckBox.Checked;
            Properties.Settings.Default.autosaveInterval = int.Parse(AutoSaveConfigForm.AutosaveIntervalMaskedEditBox.Text);
            Properties.Settings.Default.Save();
            if (Properties.Settings.Default.isAutosaveEnabled) {
                AutoSaveThreadIsSuspended = false;
                if (AutoSaveThread.ThreadState == ThreadState.Unstarted) AutoSaveThread.Start();
            }
        }

        private void WaitingList_FormClosing(object sender, FormClosingEventArgs e) {
            if (AutoSaveThread.ThreadState == ThreadState.Running) {
                AutoSaveThread.Abort();
            }
        }

        private void WaitingList_Load(object sender, EventArgs e) {
            AutoSaveThreadIsSuspended = true;
            AutoSaveThread = new Thread(AutoSave);
        }
    }
}
