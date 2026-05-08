namespace MedicoreHMS3
{
    partial class DoctorDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.pnlAppointments = new System.Windows.Forms.Panel();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.colID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActions = new System.Windows.Forms.DataGridViewButtonColumn();
            this.lblAppointmentsTitle = new System.Windows.Forms.Label();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblFilterIcon = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlStats = new System.Windows.Forms.Panel();
            this.pnlStatTotalPatients = new System.Windows.Forms.Panel();
            this.lblStatTotalPatientsTitle = new System.Windows.Forms.Label();
            this.lblStatTotalPatientsVal = new System.Windows.Forms.Label();
            this.lblStatTotalPatientsIcon = new System.Windows.Forms.Label();
            this.pnlStatCompleted = new System.Windows.Forms.Panel();
            this.lblStatCompletedTitle = new System.Windows.Forms.Label();
            this.lblStatCompletedVal = new System.Windows.Forms.Label();
            this.lblStatCompletedIcon = new System.Windows.Forms.Label();
            this.pnlStatPending = new System.Windows.Forms.Panel();
            this.lblStatPendingTitle = new System.Windows.Forms.Label();
            this.lblStatPendingVal = new System.Windows.Forms.Label();
            this.lblStatPendingIcon = new System.Windows.Forms.Label();
            this.pnlStatToday = new System.Windows.Forms.Panel();
            this.lblStatTodayTitle = new System.Windows.Forms.Label();
            this.lblStatTodayVal = new System.Windows.Forms.Label();
            this.lblStatTodayIcon = new System.Windows.Forms.Label();
            this.pnlWelcome = new System.Windows.Forms.Panel();
            this.lblWelcomeSub = new System.Windows.Forms.Label();
            this.lblWelcomeTitle = new System.Windows.Forms.Label();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblTopBarDate = new System.Windows.Forms.Label();
            this.lblTopBarTitle = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnMyProfile = new System.Windows.Forms.Button();
            this.btnPatients = new System.Windows.Forms.Button();
            this.btnMySchedule = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.pnlDoctorInfo = new System.Windows.Forms.Panel();
            this.lblDoctorDept = new System.Windows.Forms.Label();
            this.lblDoctorName = new System.Windows.Forms.Label();
            this.picDoctor = new System.Windows.Forms.PictureBox();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.lblHMSSub = new System.Windows.Forms.Label();
            this.lblHMSTitle = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.pnlMain.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.pnlAppointments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            this.pnlFilter.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.pnlStatTotalPatients.SuspendLayout();
            this.pnlStatCompleted.SuspendLayout();
            this.pnlStatPending.SuspendLayout();
            this.pnlStatToday.SuspendLayout();
            this.pnlWelcome.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlDoctorInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDoctor)).BeginInit();
            this.pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.pnlContent);
            this.pnlMain.Controls.Add(this.pnlSidebar);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1282, 759);
            this.pnlMain.TabIndex = 0;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlContent.Controls.Add(this.pnlBody);
            this.pnlContent.Controls.Add(this.pnlTopBar);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(260, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1022, 759);
            this.pnlContent.TabIndex = 1;
            // 
            // pnlBody
            // 
            this.pnlBody.AutoScroll = true;
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlBody.Controls.Add(this.pnlAppointments);
            this.pnlBody.Controls.Add(this.pnlFilter);
            this.pnlBody.Controls.Add(this.pnlStats);
            this.pnlBody.Controls.Add(this.pnlWelcome);
            this.pnlBody.Location = new System.Drawing.Point(0, 60);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(1020, 740);
            this.pnlBody.TabIndex = 1;
            // 
            // pnlAppointments
            // 
            this.pnlAppointments.BackColor = System.Drawing.Color.White;
            this.pnlAppointments.Controls.Add(this.dgvAppointments);
            this.pnlAppointments.Controls.Add(this.lblAppointmentsTitle);
            this.pnlAppointments.Location = new System.Drawing.Point(20, 300);
            this.pnlAppointments.Name = "pnlAppointments";
            this.pnlAppointments.Size = new System.Drawing.Size(970, 420);
            this.pnlAppointments.TabIndex = 3;
            // 
            // dgvAppointments
            // 
            this.dgvAppointments.AllowUserToAddRows = false;
            this.dgvAppointments.AllowUserToDeleteRows = false;
            this.dgvAppointments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAppointments.BackgroundColor = System.Drawing.Color.White;
            this.dgvAppointments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAppointments.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAppointments.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(130)))), ((int)(((byte)(150)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(130)))), ((int)(((byte)(150)))));
            this.dgvAppointments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvAppointments.ColumnHeadersHeight = 36;
            this.dgvAppointments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colID,
            this.colPatient,
            this.colDate,
            this.colTime,
            this.colStatus,
            this.colActions});
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAppointments.DefaultCellStyle = dataGridViewCellStyle10;
            this.dgvAppointments.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(235)))), ((int)(((byte)(245)))));
            this.dgvAppointments.Location = new System.Drawing.Point(0, 50);
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.ReadOnly = true;
            this.dgvAppointments.RowHeadersVisible = false;
            this.dgvAppointments.RowHeadersWidth = 51;
            this.dgvAppointments.RowTemplate.Height = 56;
            this.dgvAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAppointments.Size = new System.Drawing.Size(970, 360);
            this.dgvAppointments.TabIndex = 1;
            // 
            // colID
            // 
            this.colID.FillWeight = 50F;
            this.colID.HeaderText = "ID";
            this.colID.MinimumWidth = 6;
            this.colID.Name = "colID";
            this.colID.ReadOnly = true;
            // 
            // colPatient
            // 
            this.colPatient.FillWeight = 200F;
            this.colPatient.HeaderText = "PATIENT";
            this.colPatient.MinimumWidth = 6;
            this.colPatient.Name = "colPatient";
            this.colPatient.ReadOnly = true;
            // 
            // colDate
            // 
            this.colDate.FillWeight = 120F;
            this.colDate.HeaderText = "DATE";
            this.colDate.MinimumWidth = 6;
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // colTime
            // 
            this.colTime.FillWeight = 80F;
            this.colTime.HeaderText = "TIME";
            this.colTime.MinimumWidth = 6;
            this.colTime.Name = "colTime";
            this.colTime.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "STATUS";
            this.colStatus.MinimumWidth = 6;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // colActions
            // 
            this.colActions.FillWeight = 80F;
            this.colActions.HeaderText = "ACTIONS";
            this.colActions.MinimumWidth = 6;
            this.colActions.Name = "colActions";
            this.colActions.ReadOnly = true;
            this.colActions.Text = "View";
            this.colActions.UseColumnTextForButtonValue = true;
            // 
            // lblAppointmentsTitle
            // 
            this.lblAppointmentsTitle.AutoSize = true;
            this.lblAppointmentsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAppointmentsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblAppointmentsTitle.Location = new System.Drawing.Point(15, 14);
            this.lblAppointmentsTitle.Name = "lblAppointmentsTitle";
            this.lblAppointmentsTitle.Size = new System.Drawing.Size(272, 28);
            this.lblAppointmentsTitle.TabIndex = 0;
            this.lblAppointmentsTitle.Text = "Appointments  (10 records)";
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.Controls.Add(this.dtpDate);
            this.pnlFilter.Controls.Add(this.cmbStatus);
            this.pnlFilter.Controls.Add(this.lblFilterIcon);
            this.pnlFilter.Controls.Add(this.txtSearch);
            this.pnlFilter.Location = new System.Drawing.Point(20, 225);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(970, 60);
            this.pnlFilter.TabIndex = 2;
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "mm/dd/yyyy";
            this.dtpDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(755, 14);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(190, 30);
            this.dtpDate.TabIndex = 3;
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbStatus.Items.AddRange(new object[] {
            "All Status",
            "Pending",
            "Completed",
            "Cancelled"});
            this.cmbStatus.Location = new System.Drawing.Point(560, 14);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(180, 31);
            this.cmbStatus.TabIndex = 2;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            // 
            // lblFilterIcon
            // 
            this.lblFilterIcon.AutoSize = true;
            this.lblFilterIcon.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblFilterIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblFilterIcon.Location = new System.Drawing.Point(12, 14);
            this.lblFilterIcon.Name = "lblFilterIcon";
            this.lblFilterIcon.Size = new System.Drawing.Size(43, 30);
            this.lblFilterIcon.TabIndex = 1;
            this.lblFilterIcon.Text = "🔍";
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.txtSearch.Location = new System.Drawing.Point(45, 18);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(480, 23);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.Text = "Search by patient name, ID, or date...";
            // 
            // pnlStats
            // 
            this.pnlStats.BackColor = System.Drawing.Color.Transparent;
            this.pnlStats.Controls.Add(this.pnlStatTotalPatients);
            this.pnlStats.Controls.Add(this.pnlStatCompleted);
            this.pnlStats.Controls.Add(this.pnlStatPending);
            this.pnlStats.Controls.Add(this.pnlStatToday);
            this.pnlStats.Location = new System.Drawing.Point(20, 110);
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Size = new System.Drawing.Size(970, 100);
            this.pnlStats.TabIndex = 1;
            // 
            // pnlStatTotalPatients
            // 
            this.pnlStatTotalPatients.BackColor = System.Drawing.Color.White;
            this.pnlStatTotalPatients.Controls.Add(this.lblStatTotalPatientsTitle);
            this.pnlStatTotalPatients.Controls.Add(this.lblStatTotalPatientsVal);
            this.pnlStatTotalPatients.Controls.Add(this.lblStatTotalPatientsIcon);
            this.pnlStatTotalPatients.Location = new System.Drawing.Point(738, 0);
            this.pnlStatTotalPatients.Name = "pnlStatTotalPatients";
            this.pnlStatTotalPatients.Size = new System.Drawing.Size(228, 90);
            this.pnlStatTotalPatients.TabIndex = 3;
            // 
            // lblStatTotalPatientsTitle
            // 
            this.lblStatTotalPatientsTitle.AutoSize = true;
            this.lblStatTotalPatientsTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStatTotalPatientsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(130)))), ((int)(((byte)(150)))));
            this.lblStatTotalPatientsTitle.Location = new System.Drawing.Point(14, 12);
            this.lblStatTotalPatientsTitle.Name = "lblStatTotalPatientsTitle";
            this.lblStatTotalPatientsTitle.Size = new System.Drawing.Size(97, 20);
            this.lblStatTotalPatientsTitle.TabIndex = 0;
            this.lblStatTotalPatientsTitle.Text = "Total Patients";
            // 
            // lblStatTotalPatientsVal
            // 
            this.lblStatTotalPatientsVal.AutoSize = true;
            this.lblStatTotalPatientsVal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblStatTotalPatientsVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(80)))), ((int)(((byte)(200)))));
            this.lblStatTotalPatientsVal.Location = new System.Drawing.Point(12, 38);
            this.lblStatTotalPatientsVal.Name = "lblStatTotalPatientsVal";
            this.lblStatTotalPatientsVal.Size = new System.Drawing.Size(43, 50);
            this.lblStatTotalPatientsVal.TabIndex = 1;
            this.lblStatTotalPatientsVal.Text = "6";
            // 
            // lblStatTotalPatientsIcon
            // 
            this.lblStatTotalPatientsIcon.AutoSize = true;
            this.lblStatTotalPatientsIcon.Font = new System.Drawing.Font("Segoe UI", 20F);
            this.lblStatTotalPatientsIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(80)))), ((int)(((byte)(200)))));
            this.lblStatTotalPatientsIcon.Location = new System.Drawing.Point(180, 30);
            this.lblStatTotalPatientsIcon.Name = "lblStatTotalPatientsIcon";
            this.lblStatTotalPatientsIcon.Size = new System.Drawing.Size(67, 46);
            this.lblStatTotalPatientsIcon.TabIndex = 2;
            this.lblStatTotalPatientsIcon.Text = "👤";
            // 
            // pnlStatCompleted
            // 
            this.pnlStatCompleted.BackColor = System.Drawing.Color.White;
            this.pnlStatCompleted.Controls.Add(this.lblStatCompletedTitle);
            this.pnlStatCompleted.Controls.Add(this.lblStatCompletedVal);
            this.pnlStatCompleted.Controls.Add(this.lblStatCompletedIcon);
            this.pnlStatCompleted.Location = new System.Drawing.Point(492, 0);
            this.pnlStatCompleted.Name = "pnlStatCompleted";
            this.pnlStatCompleted.Size = new System.Drawing.Size(228, 90);
            this.pnlStatCompleted.TabIndex = 2;
            // 
            // lblStatCompletedTitle
            // 
            this.lblStatCompletedTitle.AutoSize = true;
            this.lblStatCompletedTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStatCompletedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(130)))), ((int)(((byte)(150)))));
            this.lblStatCompletedTitle.Location = new System.Drawing.Point(14, 12);
            this.lblStatCompletedTitle.Name = "lblStatCompletedTitle";
            this.lblStatCompletedTitle.Size = new System.Drawing.Size(83, 20);
            this.lblStatCompletedTitle.TabIndex = 0;
            this.lblStatCompletedTitle.Text = "Completed";
            // 
            // lblStatCompletedVal
            // 
            this.lblStatCompletedVal.AutoSize = true;
            this.lblStatCompletedVal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblStatCompletedVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(160)))), ((int)(((byte)(80)))));
            this.lblStatCompletedVal.Location = new System.Drawing.Point(12, 38);
            this.lblStatCompletedVal.Name = "lblStatCompletedVal";
            this.lblStatCompletedVal.Size = new System.Drawing.Size(43, 50);
            this.lblStatCompletedVal.TabIndex = 1;
            this.lblStatCompletedVal.Text = "3";
            // 
            // lblStatCompletedIcon
            // 
            this.lblStatCompletedIcon.AutoSize = true;
            this.lblStatCompletedIcon.Font = new System.Drawing.Font("Segoe UI", 20F);
            this.lblStatCompletedIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(160)))), ((int)(((byte)(80)))));
            this.lblStatCompletedIcon.Location = new System.Drawing.Point(180, 30);
            this.lblStatCompletedIcon.Name = "lblStatCompletedIcon";
            this.lblStatCompletedIcon.Size = new System.Drawing.Size(67, 46);
            this.lblStatCompletedIcon.TabIndex = 2;
            this.lblStatCompletedIcon.Text = "✅";
            // 
            // pnlStatPending
            // 
            this.pnlStatPending.BackColor = System.Drawing.Color.White;
            this.pnlStatPending.Controls.Add(this.lblStatPendingTitle);
            this.pnlStatPending.Controls.Add(this.lblStatPendingVal);
            this.pnlStatPending.Controls.Add(this.lblStatPendingIcon);
            this.pnlStatPending.Location = new System.Drawing.Point(246, 0);
            this.pnlStatPending.Name = "pnlStatPending";
            this.pnlStatPending.Size = new System.Drawing.Size(228, 90);
            this.pnlStatPending.TabIndex = 1;
            // 
            // lblStatPendingTitle
            // 
            this.lblStatPendingTitle.AutoSize = true;
            this.lblStatPendingTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStatPendingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(130)))), ((int)(((byte)(150)))));
            this.lblStatPendingTitle.Location = new System.Drawing.Point(14, 12);
            this.lblStatPendingTitle.Name = "lblStatPendingTitle";
            this.lblStatPendingTitle.Size = new System.Drawing.Size(62, 20);
            this.lblStatPendingTitle.TabIndex = 0;
            this.lblStatPendingTitle.Text = "Pending";
            // 
            // lblStatPendingVal
            // 
            this.lblStatPendingVal.AutoSize = true;
            this.lblStatPendingVal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblStatPendingVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(150)))), ((int)(((byte)(0)))));
            this.lblStatPendingVal.Location = new System.Drawing.Point(12, 38);
            this.lblStatPendingVal.Name = "lblStatPendingVal";
            this.lblStatPendingVal.Size = new System.Drawing.Size(43, 50);
            this.lblStatPendingVal.TabIndex = 1;
            this.lblStatPendingVal.Text = "6";
            // 
            // lblStatPendingIcon
            // 
            this.lblStatPendingIcon.AutoSize = true;
            this.lblStatPendingIcon.Font = new System.Drawing.Font("Segoe UI", 20F);
            this.lblStatPendingIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(150)))), ((int)(((byte)(0)))));
            this.lblStatPendingIcon.Location = new System.Drawing.Point(180, 30);
            this.lblStatPendingIcon.Name = "lblStatPendingIcon";
            this.lblStatPendingIcon.Size = new System.Drawing.Size(67, 46);
            this.lblStatPendingIcon.TabIndex = 2;
            this.lblStatPendingIcon.Text = "⏱";
            // 
            // pnlStatToday
            // 
            this.pnlStatToday.BackColor = System.Drawing.Color.White;
            this.pnlStatToday.Controls.Add(this.lblStatTodayTitle);
            this.pnlStatToday.Controls.Add(this.lblStatTodayVal);
            this.pnlStatToday.Controls.Add(this.lblStatTodayIcon);
            this.pnlStatToday.Location = new System.Drawing.Point(0, 0);
            this.pnlStatToday.Name = "pnlStatToday";
            this.pnlStatToday.Size = new System.Drawing.Size(228, 90);
            this.pnlStatToday.TabIndex = 0;
            // 
            // lblStatTodayTitle
            // 
            this.lblStatTodayTitle.AutoSize = true;
            this.lblStatTodayTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStatTodayTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(130)))), ((int)(((byte)(150)))));
            this.lblStatTodayTitle.Location = new System.Drawing.Point(14, 12);
            this.lblStatTodayTitle.Name = "lblStatTodayTitle";
            this.lblStatTodayTitle.Size = new System.Drawing.Size(156, 20);
            this.lblStatTodayTitle.TabIndex = 0;
            this.lblStatTodayTitle.Text = "Today\'s Appointments";
            // 
            // lblStatTodayVal
            // 
            this.lblStatTodayVal.AutoSize = true;
            this.lblStatTodayVal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblStatTodayVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(200)))));
            this.lblStatTodayVal.Location = new System.Drawing.Point(12, 38);
            this.lblStatTodayVal.Name = "lblStatTodayVal";
            this.lblStatTodayVal.Size = new System.Drawing.Size(43, 50);
            this.lblStatTodayVal.TabIndex = 1;
            this.lblStatTodayVal.Text = "3";
            // 
            // lblStatTodayIcon
            // 
            this.lblStatTodayIcon.AutoSize = true;
            this.lblStatTodayIcon.Font = new System.Drawing.Font("Segoe UI", 20F);
            this.lblStatTodayIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(150)))), ((int)(((byte)(220)))));
            this.lblStatTodayIcon.Location = new System.Drawing.Point(180, 30);
            this.lblStatTodayIcon.Name = "lblStatTodayIcon";
            this.lblStatTodayIcon.Size = new System.Drawing.Size(67, 46);
            this.lblStatTodayIcon.TabIndex = 2;
            this.lblStatTodayIcon.Text = "📆";
            // 
            // pnlWelcome
            // 
            this.pnlWelcome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.pnlWelcome.Controls.Add(this.lblWelcomeSub);
            this.pnlWelcome.Controls.Add(this.lblWelcomeTitle);
            this.pnlWelcome.Location = new System.Drawing.Point(20, 15);
            this.pnlWelcome.Name = "pnlWelcome";
            this.pnlWelcome.Size = new System.Drawing.Size(970, 80);
            this.pnlWelcome.TabIndex = 0;
            // 
            // lblWelcomeSub
            // 
            this.lblWelcomeSub.AutoSize = true;
            this.lblWelcomeSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblWelcomeSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(225)))), ((int)(((byte)(255)))));
            this.lblWelcomeSub.Location = new System.Drawing.Point(21, 44);
            this.lblWelcomeSub.Name = "lblWelcomeSub";
            this.lblWelcomeSub.Size = new System.Drawing.Size(329, 21);
            this.lblWelcomeSub.TabIndex = 1;
            this.lblWelcomeSub.Text = "Cardiology · Today is Wednesday, May 6, 2026";
            // 
            // lblWelcomeTitle
            // 
            this.lblWelcomeTitle.AutoSize = true;
            this.lblWelcomeTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblWelcomeTitle.ForeColor = System.Drawing.Color.White;
            this.lblWelcomeTitle.Location = new System.Drawing.Point(20, 12);
            this.lblWelcomeTitle.Name = "lblWelcomeTitle";
            this.lblWelcomeTitle.Size = new System.Drawing.Size(415, 32);
            this.lblWelcomeTitle.TabIndex = 0;
            this.lblWelcomeTitle.Text = "Welcome back, Dr. Emily Carter 👋";
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.White;
            this.pnlTopBar.Controls.Add(this.lblTopBarDate);
            this.pnlTopBar.Controls.Add(this.lblTopBarTitle);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1022, 60);
            this.pnlTopBar.TabIndex = 0;
            // 
            // lblTopBarDate
            // 
            this.lblTopBarDate.AutoSize = true;
            this.lblTopBarDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTopBarDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(130)))), ((int)(((byte)(150)))));
            this.lblTopBarDate.Location = new System.Drawing.Point(820, 20);
            this.lblTopBarDate.Name = "lblTopBarDate";
            this.lblTopBarDate.Size = new System.Drawing.Size(183, 21);
            this.lblTopBarDate.TabIndex = 1;
            this.lblTopBarDate.Text = "Wednesday, May 6, 2026";
            // 
            // lblTopBarTitle
            // 
            this.lblTopBarTitle.AutoSize = true;
            this.lblTopBarTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTopBarTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lblTopBarTitle.Location = new System.Drawing.Point(20, 14);
            this.lblTopBarTitle.Name = "lblTopBarTitle";
            this.lblTopBarTitle.Size = new System.Drawing.Size(253, 37);
            this.lblTopBarTitle.TabIndex = 0;
            this.lblTopBarTitle.Text = "Doctor Dashboard";
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(42)))), ((int)(((byte)(66)))));
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnMyProfile);
            this.pnlSidebar.Controls.Add(this.btnPatients);
            this.pnlSidebar.Controls.Add(this.btnMySchedule);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.pnlDoctorInfo);
            this.pnlSidebar.Controls.Add(this.pnlLogo);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(260, 759);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Transparent;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(190)))), ((int)(((byte)(210)))));
            this.btnLogout.Location = new System.Drawing.Point(10, 740);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnLogout.Size = new System.Drawing.Size(240, 46);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "  →  Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnMyProfile
            // 
            this.btnMyProfile.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnMyProfile.BackColor = System.Drawing.Color.Transparent;
            this.btnMyProfile.FlatAppearance.BorderSize = 0;
            this.btnMyProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMyProfile.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnMyProfile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(190)))), ((int)(((byte)(210)))));
            this.btnMyProfile.Location = new System.Drawing.Point(10, 320);
            this.btnMyProfile.Name = "btnMyProfile";
            this.btnMyProfile.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnMyProfile.Size = new System.Drawing.Size(240, 46);
            this.btnMyProfile.TabIndex = 5;
            this.btnMyProfile.Text = "  👤  My Profile";
            this.btnMyProfile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMyProfile.UseVisualStyleBackColor = false;
            // 
            // btnPatients
            // 
            this.btnPatients.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnPatients.BackColor = System.Drawing.Color.Transparent;
            this.btnPatients.FlatAppearance.BorderSize = 0;
            this.btnPatients.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPatients.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPatients.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(190)))), ((int)(((byte)(210)))));
            this.btnPatients.Location = new System.Drawing.Point(10, 270);
            this.btnPatients.Name = "btnPatients";
            this.btnPatients.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnPatients.Size = new System.Drawing.Size(240, 46);
            this.btnPatients.TabIndex = 4;
            this.btnPatients.Text = "  👤  Patients";
            this.btnPatients.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPatients.UseVisualStyleBackColor = false;
            // 
            // btnMySchedule
            // 
            this.btnMySchedule.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnMySchedule.BackColor = System.Drawing.Color.Transparent;
            this.btnMySchedule.FlatAppearance.BorderSize = 0;
            this.btnMySchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMySchedule.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnMySchedule.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(190)))), ((int)(((byte)(210)))));
            this.btnMySchedule.Location = new System.Drawing.Point(10, 220);
            this.btnMySchedule.Name = "btnMySchedule";
            this.btnMySchedule.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnMySchedule.Size = new System.Drawing.Size(240, 46);
            this.btnMySchedule.TabIndex = 3;
            this.btnMySchedule.Text = "  📅  My Schedule";
            this.btnMySchedule.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMySchedule.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.btnMySchedule.UseVisualStyleBackColor = false;
            this.btnMySchedule.Click += new System.EventHandler(this.btnMySchedule_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnDashboard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.Location = new System.Drawing.Point(10, 170);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(240, 46);
            this.btnDashboard.TabIndex = 2;
            this.btnDashboard.Text = "  ⧉  Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            // 
            // pnlDoctorInfo
            // 
            this.pnlDoctorInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(42)))), ((int)(((byte)(66)))));
            this.pnlDoctorInfo.Controls.Add(this.lblDoctorDept);
            this.pnlDoctorInfo.Controls.Add(this.lblDoctorName);
            this.pnlDoctorInfo.Controls.Add(this.picDoctor);
            this.pnlDoctorInfo.Location = new System.Drawing.Point(0, 75);
            this.pnlDoctorInfo.Name = "pnlDoctorInfo";
            this.pnlDoctorInfo.Size = new System.Drawing.Size(260, 80);
            this.pnlDoctorInfo.TabIndex = 1;
            // 
            // lblDoctorDept
            // 
            this.lblDoctorDept.AutoSize = true;
            this.lblDoctorDept.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDoctorDept.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(190)))), ((int)(((byte)(210)))));
            this.lblDoctorDept.Location = new System.Drawing.Point(69, 43);
            this.lblDoctorDept.Name = "lblDoctorDept";
            this.lblDoctorDept.Size = new System.Drawing.Size(82, 20);
            this.lblDoctorDept.TabIndex = 2;
            this.lblDoctorDept.Text = "Cardiology";
            // 
            // lblDoctorName
            // 
            this.lblDoctorName.AutoSize = true;
            this.lblDoctorName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDoctorName.ForeColor = System.Drawing.Color.White;
            this.lblDoctorName.Location = new System.Drawing.Point(68, 22);
            this.lblDoctorName.Name = "lblDoctorName";
            this.lblDoctorName.Size = new System.Drawing.Size(138, 23);
            this.lblDoctorName.TabIndex = 1;
            this.lblDoctorName.Text = "Dr. Emily Carter";
            // 
            // picDoctor
            // 
            this.picDoctor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(160)))));
            this.picDoctor.Location = new System.Drawing.Point(18, 20);
            this.picDoctor.Name = "picDoctor";
            this.picDoctor.Size = new System.Drawing.Size(42, 42);
            this.picDoctor.TabIndex = 0;
            this.picDoctor.TabStop = false;
            // 
            // pnlLogo
            // 
            this.pnlLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(42)))), ((int)(((byte)(66)))));
            this.pnlLogo.Controls.Add(this.lblHMSSub);
            this.pnlLogo.Controls.Add(this.lblHMSTitle);
            this.pnlLogo.Controls.Add(this.picLogo);
            this.pnlLogo.Location = new System.Drawing.Point(0, 0);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(260, 70);
            this.pnlLogo.TabIndex = 0;
            // 
            // lblHMSSub
            // 
            this.lblHMSSub.AutoSize = true;
            this.lblHMSSub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblHMSSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(190)))), ((int)(((byte)(210)))));
            this.lblHMSSub.Location = new System.Drawing.Point(63, 40);
            this.lblHMSSub.Name = "lblHMSSub";
            this.lblHMSSub.Size = new System.Drawing.Size(107, 19);
            this.lblHMSSub.TabIndex = 2;
            this.lblHMSSub.Text = "Hospital System";
            // 
            // lblHMSTitle
            // 
            this.lblHMSTitle.AutoSize = true;
            this.lblHMSTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblHMSTitle.ForeColor = System.Drawing.Color.White;
            this.lblHMSTitle.Location = new System.Drawing.Point(62, 15);
            this.lblHMSTitle.Name = "lblHMSTitle";
            this.lblHMSTitle.Size = new System.Drawing.Size(63, 30);
            this.lblHMSTitle.TabIndex = 1;
            this.lblHMSTitle.Text = "HMS";
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.picLogo.Location = new System.Drawing.Point(18, 18);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(36, 36);
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // DoctorDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1282, 759);
            this.Controls.Add(this.pnlMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1280, 800);
            this.Name = "DoctorDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Doctor Dashboard - HMS";
            this.Load += new System.EventHandler(this.DoctorDashboard_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlBody.ResumeLayout(false);
            this.pnlAppointments.ResumeLayout(false);
            this.pnlAppointments.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlStats.ResumeLayout(false);
            this.pnlStatTotalPatients.ResumeLayout(false);
            this.pnlStatTotalPatients.PerformLayout();
            this.pnlStatCompleted.ResumeLayout(false);
            this.pnlStatCompleted.PerformLayout();
            this.pnlStatPending.ResumeLayout(false);
            this.pnlStatPending.PerformLayout();
            this.pnlStatToday.ResumeLayout(false);
            this.pnlStatToday.PerformLayout();
            this.pnlWelcome.ResumeLayout(false);
            this.pnlWelcome.PerformLayout();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlDoctorInfo.ResumeLayout(false);
            this.pnlDoctorInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDoctor)).EndInit();
            this.pnlLogo.ResumeLayout(false);
            this.pnlLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.Label lblHMSSub;
        private System.Windows.Forms.Label lblHMSTitle;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Panel pnlDoctorInfo;
        private System.Windows.Forms.Label lblDoctorDept;
        private System.Windows.Forms.Label lblDoctorName;
        private System.Windows.Forms.PictureBox picDoctor;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnMySchedule;
        private System.Windows.Forms.Button btnPatients;
        private System.Windows.Forms.Button btnMyProfile;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblTopBarTitle;
        private System.Windows.Forms.Label lblTopBarDate;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlWelcome;
        private System.Windows.Forms.Label lblWelcomeSub;
        private System.Windows.Forms.Label lblWelcomeTitle;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Panel pnlStatTotalPatients;
        private System.Windows.Forms.Label lblStatTotalPatientsIcon;
        private System.Windows.Forms.Label lblStatTotalPatientsVal;
        private System.Windows.Forms.Label lblStatTotalPatientsTitle;
        private System.Windows.Forms.Panel pnlStatCompleted;
        private System.Windows.Forms.Label lblStatCompletedIcon;
        private System.Windows.Forms.Label lblStatCompletedVal;
        private System.Windows.Forms.Label lblStatCompletedTitle;
        private System.Windows.Forms.Panel pnlStatPending;
        private System.Windows.Forms.Label lblStatPendingIcon;
        private System.Windows.Forms.Label lblStatPendingVal;
        private System.Windows.Forms.Label lblStatPendingTitle;
        private System.Windows.Forms.Panel pnlStatToday;
        private System.Windows.Forms.Label lblStatTodayIcon;
        private System.Windows.Forms.Label lblStatTodayVal;
        private System.Windows.Forms.Label lblStatTodayTitle;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblFilterIcon;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Panel pnlAppointments;
        private System.Windows.Forms.Label lblAppointmentsTitle;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.DataGridViewTextBoxColumn colID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewButtonColumn colActions;
    }
}