namespace Waiting_List {
    partial class WaitingList {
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WaitingList));
            this.ReservationGrid = new System.Windows.Forms.DataGridView();
            this.DateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ArrivalTimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NumberOfPeopleColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PhoneNumberColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TimeSeatedColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddReservationButton = new System.Windows.Forms.Button();
            this.DeleteReservationButton = new System.Windows.Forms.Button();
            this.ReservationArrivedButton = new System.Windows.Forms.Button();
            this.MenuStrip = new System.Windows.Forms.MenuStrip();
            this.ReservationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.SaveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.LoadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ClearAllToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.OptionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AutosaveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.ReservationGrid)).BeginInit();
            this.MenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // ReservationGrid
            // 
            this.ReservationGrid.BackgroundColor = System.Drawing.SystemColors.Control;
            this.ReservationGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ReservationGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.DateColumn,
            this.NameColumn,
            this.ArrivalTimeColumn,
            this.NumberOfPeopleColumn,
            this.PhoneNumberColumn,
            this.TimeSeatedColumn});
            this.ReservationGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReservationGrid.Location = new System.Drawing.Point(0, 24);
            this.ReservationGrid.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.ReservationGrid.MultiSelect = false;
            this.ReservationGrid.Name = "ReservationGrid";
            this.ReservationGrid.RowTemplate.Height = 28;
            this.ReservationGrid.Size = new System.Drawing.Size(933, 354);
            this.ReservationGrid.TabIndex = 0;
            // 
            // DateColumn
            // 
            this.DateColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.DateColumn.DefaultCellStyle = dataGridViewCellStyle1;
            this.DateColumn.HeaderText = "Date";
            this.DateColumn.Name = "DateColumn";
            this.DateColumn.ReadOnly = true;
            this.DateColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DateColumn.Width = 37;
            // 
            // NameColumn
            // 
            this.NameColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.NameColumn.DefaultCellStyle = dataGridViewCellStyle2;
            this.NameColumn.HeaderText = "Name";
            this.NameColumn.Name = "NameColumn";
            this.NameColumn.ReadOnly = true;
            this.NameColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.NameColumn.Width = 45;
            // 
            // ArrivalTimeColumn
            // 
            this.ArrivalTimeColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.ArrivalTimeColumn.DefaultCellStyle = dataGridViewCellStyle3;
            this.ArrivalTimeColumn.HeaderText = "Arrival Time";
            this.ArrivalTimeColumn.Name = "ArrivalTimeColumn";
            this.ArrivalTimeColumn.ReadOnly = true;
            this.ArrivalTimeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ArrivalTimeColumn.Width = 76;
            // 
            // NumberOfPeopleColumn
            // 
            this.NumberOfPeopleColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.NumberOfPeopleColumn.DefaultCellStyle = dataGridViewCellStyle4;
            this.NumberOfPeopleColumn.HeaderText = "# of people";
            this.NumberOfPeopleColumn.Name = "NumberOfPeopleColumn";
            this.NumberOfPeopleColumn.ReadOnly = true;
            this.NumberOfPeopleColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.NumberOfPeopleColumn.Width = 73;
            // 
            // PhoneNumberColumn
            // 
            this.PhoneNumberColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.PhoneNumberColumn.DefaultCellStyle = dataGridViewCellStyle5;
            this.PhoneNumberColumn.HeaderText = "Phone Number";
            this.PhoneNumberColumn.Name = "PhoneNumberColumn";
            this.PhoneNumberColumn.ReadOnly = true;
            this.PhoneNumberColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PhoneNumberColumn.Width = 94;
            // 
            // TimeSeatedColumn
            // 
            this.TimeSeatedColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.TimeSeatedColumn.DefaultCellStyle = dataGridViewCellStyle6;
            this.TimeSeatedColumn.HeaderText = "Time seated";
            this.TimeSeatedColumn.Name = "TimeSeatedColumn";
            this.TimeSeatedColumn.ReadOnly = true;
            this.TimeSeatedColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TimeSeatedColumn.Width = 76;
            // 
            // AddReservationButton
            // 
            this.AddReservationButton.AutoSize = true;
            this.AddReservationButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.AddReservationButton.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.AddReservationButton.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddReservationButton.Location = new System.Drawing.Point(0, 378);
            this.AddReservationButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.AddReservationButton.Name = "AddReservationButton";
            this.AddReservationButton.Size = new System.Drawing.Size(933, 47);
            this.AddReservationButton.TabIndex = 1;
            this.AddReservationButton.Text = "Add reservation";
            this.AddReservationButton.UseVisualStyleBackColor = true;
            this.AddReservationButton.Click += new System.EventHandler(this.AddReservationButton_Click);
            // 
            // DeleteReservationButton
            // 
            this.DeleteReservationButton.AutoSize = true;
            this.DeleteReservationButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.DeleteReservationButton.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.DeleteReservationButton.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteReservationButton.Location = new System.Drawing.Point(0, 425);
            this.DeleteReservationButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.DeleteReservationButton.Name = "DeleteReservationButton";
            this.DeleteReservationButton.Size = new System.Drawing.Size(933, 47);
            this.DeleteReservationButton.TabIndex = 2;
            this.DeleteReservationButton.Text = "Delete reservation";
            this.DeleteReservationButton.UseVisualStyleBackColor = true;
            this.DeleteReservationButton.Click += new System.EventHandler(this.DeleteReservationButton_Click);
            // 
            // ReservationArrivedButton
            // 
            this.ReservationArrivedButton.AutoSize = true;
            this.ReservationArrivedButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ReservationArrivedButton.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ReservationArrivedButton.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReservationArrivedButton.Location = new System.Drawing.Point(0, 472);
            this.ReservationArrivedButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.ReservationArrivedButton.Name = "ReservationArrivedButton";
            this.ReservationArrivedButton.Size = new System.Drawing.Size(933, 47);
            this.ReservationArrivedButton.TabIndex = 3;
            this.ReservationArrivedButton.Text = "Reservation arrived";
            this.ReservationArrivedButton.UseVisualStyleBackColor = true;
            this.ReservationArrivedButton.Click += new System.EventHandler(this.ReservationArrivedButton_Click);
            // 
            // MenuStrip
            // 
            this.MenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ReservationsToolStripMenuItem,
            this.OptionsToolStripMenuItem});
            this.MenuStrip.Location = new System.Drawing.Point(0, 0);
            this.MenuStrip.Name = "MenuStrip";
            this.MenuStrip.Size = new System.Drawing.Size(933, 24);
            this.MenuStrip.TabIndex = 4;
            this.MenuStrip.Text = "menuStrip1";
            // 
            // ReservationsToolStripMenuItem
            // 
            this.ReservationsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SaveToolStripMenuItem,
            this.LoadToolStripMenuItem,
            this.ClearAllToolStripMenuItem});
            this.ReservationsToolStripMenuItem.Name = "ReservationsToolStripMenuItem";
            this.ReservationsToolStripMenuItem.Size = new System.Drawing.Size(85, 20);
            this.ReservationsToolStripMenuItem.Text = "Reservations";
            // 
            // SaveToolStripMenuItem
            // 
            this.SaveToolStripMenuItem.Name = "SaveToolStripMenuItem";
            this.SaveToolStripMenuItem.Size = new System.Drawing.Size(116, 22);
            this.SaveToolStripMenuItem.Text = "Save";
            this.SaveToolStripMenuItem.Click += new System.EventHandler(this.SaveToolStripMenuItem_Click);
            // 
            // LoadToolStripMenuItem
            // 
            this.LoadToolStripMenuItem.Name = "LoadToolStripMenuItem";
            this.LoadToolStripMenuItem.Size = new System.Drawing.Size(116, 22);
            this.LoadToolStripMenuItem.Text = "Load";
            this.LoadToolStripMenuItem.Click += new System.EventHandler(this.LoadToolStripMenuItem_Click);
            // 
            // ClearAllToolStripMenuItem
            // 
            this.ClearAllToolStripMenuItem.Name = "ClearAllToolStripMenuItem";
            this.ClearAllToolStripMenuItem.Size = new System.Drawing.Size(116, 22);
            this.ClearAllToolStripMenuItem.Text = "Clear all";
            this.ClearAllToolStripMenuItem.Click += new System.EventHandler(this.ClearAllToolStripMenuItem_Click);
            // 
            // OptionsToolStripMenuItem
            // 
            this.OptionsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AutosaveToolStripMenuItem});
            this.OptionsToolStripMenuItem.Name = "OptionsToolStripMenuItem";
            this.OptionsToolStripMenuItem.Size = new System.Drawing.Size(61, 20);
            this.OptionsToolStripMenuItem.Text = "Options";
            // 
            // AutosaveToolStripMenuItem
            // 
            this.AutosaveToolStripMenuItem.Name = "AutosaveToolStripMenuItem";
            this.AutosaveToolStripMenuItem.Size = new System.Drawing.Size(123, 22);
            this.AutosaveToolStripMenuItem.Text = "Autosave";
            this.AutosaveToolStripMenuItem.Click += new System.EventHandler(this.AutoSaveToolStripMenuItem_Click);
            // 
            // WaitingList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(933, 519);
            this.Controls.Add(this.ReservationGrid);
            this.Controls.Add(this.AddReservationButton);
            this.Controls.Add(this.DeleteReservationButton);
            this.Controls.Add(this.ReservationArrivedButton);
            this.Controls.Add(this.MenuStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.MenuStrip;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "WaitingList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Waiting List";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.WaitingList_FormClosing);
            this.Load += new System.EventHandler(this.WaitingList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ReservationGrid)).EndInit();
            this.MenuStrip.ResumeLayout(false);
            this.MenuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView ReservationGrid;
        private System.Windows.Forms.Button AddReservationButton;
        private System.Windows.Forms.Button DeleteReservationButton;
        private System.Windows.Forms.Button ReservationArrivedButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn NameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ArrivalTimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn NumberOfPeopleColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhoneNumberColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TimeSeatedColumn;
        private System.Windows.Forms.MenuStrip MenuStrip;
        private System.Windows.Forms.ToolStripMenuItem ReservationsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem SaveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem LoadToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ClearAllToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem OptionsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem AutosaveToolStripMenuItem;
    }
}

