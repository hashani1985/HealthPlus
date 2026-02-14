namespace HealthPlus.Forms
{
    partial class AppointmentScheduling
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AppointmentScheduling));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnRoomCheck = new System.Windows.Forms.Button();
            this.txtDoctorFee = new System.Windows.Forms.TextBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtSelectedDoctor = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.dtgViewDoctor = new System.Windows.Forms.DataGridView();
            this.cmbFloor = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtNumberofAppointments = new System.Windows.Forms.TextBox();
            this.cmbTimeFrom = new System.Windows.Forms.ComboBox();
            this.AppDate = new System.Windows.Forms.DateTimePicker();
            this.cmbRoom = new System.Windows.Forms.ComboBox();
            this.cmbSpeciality = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtgViewSchedule = new System.Windows.Forms.DataGridView();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgViewDoctor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgViewSchedule)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnClear);
            this.groupBox1.Controls.Add(this.btnRoomCheck);
            this.groupBox1.Controls.Add(this.txtDoctorFee);
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.btnUpdate);
            this.groupBox1.Controls.Add(this.btnSave);
            this.groupBox1.Controls.Add(this.txtSelectedDoctor);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.dtgViewDoctor);
            this.groupBox1.Controls.Add(this.cmbFloor);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txtNumberofAppointments);
            this.groupBox1.Controls.Add(this.cmbTimeFrom);
            this.groupBox1.Controls.Add(this.AppDate);
            this.groupBox1.Controls.Add(this.cmbRoom);
            this.groupBox1.Controls.Add(this.cmbSpeciality);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Mongolian Baiti", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.groupBox1.Location = new System.Drawing.Point(61, 37);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(727, 599);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Appointment Scheduling";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.SystemColors.Highlight;
            this.btnClear.Location = new System.Drawing.Point(477, 515);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(64, 25);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnRoomCheck
            // 
            this.btnRoomCheck.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRoomCheck.Location = new System.Drawing.Point(451, 400);
            this.btnRoomCheck.Name = "btnRoomCheck";
            this.btnRoomCheck.Size = new System.Drawing.Size(191, 23);
            this.btnRoomCheck.TabIndex = 19;
            this.btnRoomCheck.Text = "Check Room Availability";
            this.btnRoomCheck.UseVisualStyleBackColor = true;
            this.btnRoomCheck.Click += new System.EventHandler(this.btnRoomCheck_Click);
            // 
            // txtDoctorFee
            // 
            this.txtDoctorFee.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDoctorFee.ForeColor = System.Drawing.SystemColors.Highlight;
            this.txtDoctorFee.Location = new System.Drawing.Point(194, 442);
            this.txtDoctorFee.Name = "txtDoctorFee";
            this.txtDoctorFee.Size = new System.Drawing.Size(221, 22);
            this.txtDoctorFee.TabIndex = 17;
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.SystemColors.Highlight;
            this.btnDelete.Location = new System.Drawing.Point(407, 515);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(64, 25);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(20, 443);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(76, 14);
            this.label10.TabIndex = 16;
            this.label10.Text = "Doctor Fee";
            // 
            // btnUpdate
            // 
            this.btnUpdate.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.SystemColors.Highlight;
            this.btnUpdate.Location = new System.Drawing.Point(300, 515);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(101, 25);
            this.btnUpdate.TabIndex = 2;
            this.btnUpdate.Text = "Re-Schedule";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.SystemColors.Highlight;
            this.btnSave.Location = new System.Drawing.Point(193, 515);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(101, 25);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Schedule";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtSelectedDoctor
            // 
            this.txtSelectedDoctor.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSelectedDoctor.ForeColor = System.Drawing.SystemColors.Highlight;
            this.txtSelectedDoctor.Location = new System.Drawing.Point(194, 198);
            this.txtSelectedDoctor.Name = "txtSelectedDoctor";
            this.txtSelectedDoctor.Size = new System.Drawing.Size(221, 22);
            this.txtSelectedDoctor.TabIndex = 15;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(20, 210);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(108, 14);
            this.label9.TabIndex = 14;
            this.label9.Text = "Selected Doctor";
            // 
            // dtgViewDoctor
            // 
            this.dtgViewDoctor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgViewDoctor.Location = new System.Drawing.Point(201, 97);
            this.dtgViewDoctor.Name = "dtgViewDoctor";
            this.dtgViewDoctor.Size = new System.Drawing.Size(404, 78);
            this.dtgViewDoctor.TabIndex = 10;
            this.dtgViewDoctor.SelectionChanged += new System.EventHandler(this.dtgViewDoctor_SelectionChanged);
            // 
            // cmbFloor
            // 
            this.cmbFloor.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFloor.ForeColor = System.Drawing.SystemColors.Highlight;
            this.cmbFloor.FormattingEnabled = true;
            this.cmbFloor.Items.AddRange(new object[] {
            "Ground",
            "First",
            "Second",
            "Third"});
            this.cmbFloor.Location = new System.Drawing.Point(194, 361);
            this.cmbFloor.Name = "cmbFloor";
            this.cmbFloor.Size = new System.Drawing.Size(221, 22);
            this.cmbFloor.TabIndex = 12;
            this.cmbFloor.SelectedIndexChanged += new System.EventHandler(this.cmbFloor_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(20, 369);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 14);
            this.label7.TabIndex = 11;
            this.label7.Text = "Floor";
            // 
            // txtNumberofAppointments
            // 
            this.txtNumberofAppointments.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumberofAppointments.ForeColor = System.Drawing.SystemColors.Highlight;
            this.txtNumberofAppointments.Location = new System.Drawing.Point(194, 328);
            this.txtNumberofAppointments.Name = "txtNumberofAppointments";
            this.txtNumberofAppointments.Size = new System.Drawing.Size(221, 22);
            this.txtNumberofAppointments.TabIndex = 10;
            // 
            // cmbTimeFrom
            // 
            this.cmbTimeFrom.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTimeFrom.ForeColor = System.Drawing.SystemColors.Highlight;
            this.cmbTimeFrom.FormattingEnabled = true;
            this.cmbTimeFrom.Items.AddRange(new object[] {
            "06.00 A.M. - 08.00 A.M.",
            "08.00 A.M. - 10.00 A.M.",
            "10.00 A.M. - 12.00 P.M.",
            "12.00 P.M. - 02.00 P.M.",
            "02.00 P.M. - 04.00 P.M.",
            "04.00 P.M. - 06.00 P.M.",
            "06.00 P.M. - 08.00 P.M.",
            "08.00 P.M. - 10.00 P.M."});
            this.cmbTimeFrom.Location = new System.Drawing.Point(194, 283);
            this.cmbTimeFrom.Name = "cmbTimeFrom";
            this.cmbTimeFrom.Size = new System.Drawing.Size(221, 22);
            this.cmbTimeFrom.TabIndex = 9;
            // 
            // AppDate
            // 
            this.AppDate.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AppDate.Location = new System.Drawing.Point(194, 244);
            this.AppDate.Name = "AppDate";
            this.AppDate.Size = new System.Drawing.Size(221, 22);
            this.AppDate.TabIndex = 8;
            // 
            // cmbRoom
            // 
            this.cmbRoom.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRoom.ForeColor = System.Drawing.SystemColors.Highlight;
            this.cmbRoom.FormattingEnabled = true;
            this.cmbRoom.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.cmbRoom.Location = new System.Drawing.Point(194, 400);
            this.cmbRoom.Name = "cmbRoom";
            this.cmbRoom.Size = new System.Drawing.Size(221, 22);
            this.cmbRoom.TabIndex = 7;
            // 
            // cmbSpeciality
            // 
            this.cmbSpeciality.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSpeciality.ForeColor = System.Drawing.SystemColors.Highlight;
            this.cmbSpeciality.FormattingEnabled = true;
            this.cmbSpeciality.Items.AddRange(new object[] {
            "Family medicine",
            "Internal Medicine",
            "Pediatrician",
            "Obstetricians/gynecologist (OBGYNs)",
            "Cardiologist",
            "Oncologist",
            "Gastroenterologist",
            "Pulmonologist",
            "Infectious disease",
            "Nephrologist",
            "Endocrinologist",
            "Ophthalmologist",
            "Otolaryngologist",
            "Dermatologist",
            "Psychiatrist",
            "Neurologist",
            "Radiologist",
            "Anesthesiologist",
            "Surgeon",
            "Physician executive"});
            this.cmbSpeciality.Location = new System.Drawing.Point(194, 42);
            this.cmbSpeciality.Name = "cmbSpeciality";
            this.cmbSpeciality.Size = new System.Drawing.Size(221, 22);
            this.cmbSpeciality.TabIndex = 6;
            this.cmbSpeciality.SelectedIndexChanged += new System.EventHandler(this.cmbSpeciality_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(20, 403);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(44, 14);
            this.label6.TabIndex = 5;
            this.label6.Text = "Room";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(20, 329);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(166, 14);
            this.label5.TabIndex = 4;
            this.label5.Text = "Number of Appointments";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(20, 291);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 14);
            this.label4.TabIndex = 3;
            this.label4.Text = "Session Time";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(20, 95);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(50, 14);
            this.label8.TabIndex = 0;
            this.label8.Text = "Doctor";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(20, 252);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 14);
            this.label2.TabIndex = 1;
            this.label2.Text = "Date";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 14);
            this.label1.TabIndex = 0;
            this.label1.Text = "Speciality";
            // 
            // dtgViewSchedule
            // 
            this.dtgViewSchedule.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgViewSchedule.Location = new System.Drawing.Point(807, 57);
            this.dtgViewSchedule.Name = "dtgViewSchedule";
            this.dtgViewSchedule.Size = new System.Drawing.Size(551, 437);
            this.dtgViewSchedule.TabIndex = 10;
            this.dtgViewSchedule.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgViewSchedule_CellContentClick);
            this.dtgViewSchedule.SelectionChanged += new System.EventHandler(this.dtgViewSchedule_SelectionChanged);
            // 
            // btnLogout
            // 
            this.btnLogout.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnLogout.BackgroundImage")));
            this.btnLogout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLogout.Location = new System.Drawing.Point(1313, 12);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(45, 39);
            this.btnLogout.TabIndex = 11;
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnHome
            // 
            this.btnHome.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnHome.BackgroundImage")));
            this.btnHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnHome.Location = new System.Drawing.Point(1254, 13);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(53, 38);
            this.btnHome.TabIndex = 12;
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lblWelcome.Location = new System.Drawing.Point(1029, 26);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(77, 14);
            this.lblWelcome.TabIndex = 13;
            this.lblWelcome.Text = "Logged as:";
            // 
            // AppointmentScheduling
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1370, 749);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.btnHome);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.dtgViewSchedule);
            this.Controls.Add(this.groupBox1);
            this.Name = "AppointmentScheduling";
            this.Text = "AppointmentScheduling";
            this.Load += new System.EventHandler(this.AppointmentScheduling_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgViewDoctor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgViewSchedule)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtNumberofAppointments;
        private System.Windows.Forms.ComboBox cmbTimeFrom;
        private System.Windows.Forms.DateTimePicker AppDate;
        private System.Windows.Forms.ComboBox cmbRoom;
        private System.Windows.Forms.ComboBox cmbSpeciality;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbFloor;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dtgViewDoctor;
        private System.Windows.Forms.TextBox txtSelectedDoctor;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.TextBox txtDoctorFee;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataGridView dtgViewSchedule;
        private System.Windows.Forms.Button btnRoomCheck;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Label lblWelcome;
    }
}