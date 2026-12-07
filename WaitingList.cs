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
        public WaitingList() {
            InitializeComponent();
        }

        private void WaitingList_Load(object sender, EventArgs e) {
            LoadReservationGrid();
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

            SaveReservationGrid();
        }

        private int GetSelectedReservationIndex() {
            if (ReservationGrid.SelectedCells.Count == 0) {
                return -1;
            }

            int idx = ReservationGrid.SelectedCells[0].RowIndex;

            if (idx < 0 || ReservationGrid.Rows[idx].IsNewRow) {
                return -1;
            }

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

            SaveReservationGrid();
        }

        private void ReservationArrivedButton_Click(object sender, EventArgs e) {
            int idx = GetSelectedReservationIndex();

            if (idx == -1) {
                ShowSelectReservationMessage();
                return;
            }

            ReservationGrid.Rows[idx].Cells[ReservationGrid.ColumnCount - 1].Value = $"{DateTime.Now:hh:mm tt (HH:mm)}";

            SaveReservationGrid();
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
        private void SaveReservationGrid() {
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
        }
        private void LoadReservationGrid() {
            string savedReservations = Properties.Settings.Default.savedReservations;

            if (string.IsNullOrEmpty(savedReservations)) {
                // there is no reservation data available, this is the first time the app has run or the data has been lost.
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
        #endregion
        private void ClearAllToolStripMenuItem_Click(object sender, EventArgs e) {
            if (MessageBox.Show("Delete all reservations?", "Waiting List", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) {
                return;
            }

            ClearReservationGrid();
            SaveReservationGrid();
        }
    }
}
