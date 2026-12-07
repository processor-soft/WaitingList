using System;
using System.Windows.Forms;

namespace Waiting_List {
    public partial class ReservationData : Form {
        private readonly Timer ClockTimer = new Timer { Interval = 250 };

        public ReservationData() {
            InitializeComponent();
            ClockTimer.Tick += (s, e) => ReservationDateTime.Value = DateTime.Now;
        }

        private void ReservationData_Load(object sender, EventArgs e) {
            ReservationDateTime.Value = DateTime.Now;
            ClockTimer.Start();
            ReservationName.Text        = null;
            ReservationPeopleCount.Text = null;
            ReservationPhoneNumber.Text = null;
        }

        private void ReservationData_FormClosing(object sender, FormClosingEventArgs e) {
            ClockTimer.Stop();
            ClockTimer.Dispose();
        }

        private void _AddButton_Click(object sender, EventArgs e) {
            DialogResult = DialogResult.OK;
        }

        private void _CancelButton_Click(object sender, EventArgs e) {
            DialogResult= DialogResult.Cancel;
        }
    }
}
