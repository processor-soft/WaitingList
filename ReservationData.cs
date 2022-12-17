using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Waiting_List {
    public partial class ReservationData : Form {
        public ReservationData() {
            InitializeComponent();
        }
        private Thread UpdateDateTimeThread;
        private void UpdateDateTime() {
            ReservationDateTime.Invoke((MethodInvoker)delegate {
                ReservationDateTime.Value = DateTime.Now;
            });
            Thread.Sleep(1000 - DateTime.Now.Millisecond);
            while (true) {
                ReservationDateTime.Invoke((MethodInvoker)(delegate {
                    ReservationDateTime.Value = DateTime.Now;
                }));
                Thread.Sleep(1000 - DateTime.Now.Millisecond);
            }
        }
    private void ReservationData_Load(object sender, EventArgs e) {
            UpdateDateTimeThread = new Thread(UpdateDateTime);
            UpdateDateTimeThread.Start();
            ReservationName.Text        = null;
            ReservationPeopleCount.Text = null;
            ReservationPhoneNumber.Text = null;
        }

        private void ReservationData_FormClosing(object sender, FormClosingEventArgs e) {
            UpdateDateTimeThread.Abort();
        }

        private void _AddButton_Click(object sender, EventArgs e) {
            DialogResult = DialogResult.OK;
        }

        private void _CancelButton_Click(object sender, EventArgs e) {
            DialogResult= DialogResult.Cancel;
        }
    }
}
