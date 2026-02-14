namespace HealthPlus.Forms
{
    partial class Appoinment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Appoinment));
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtDoctor = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.PatientNameSugessions = new System.Windows.Forms.ListBox();
            this.label9 = new System.Windows.Forms.Label();
            this.btnAppointmentsAvailability = new System.Windows.Forms.Button();
            this.btnDoctorAvailability = new System.Windows.Forms.Button();
            this.dtViewDoctor = new System.Windows.Forms.DataGridView();
            this.txtFee = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnReschedule = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.cmbChanellingArea = new System.Windows.Forms.ComboBox();
            this.AppointmentDate = new System.Windows.Forms.DateTimePicker();
            this.txtAppointmentAvailability = new System.Windows.Forms.TextBox();
            this.txtDoctorAvailability = new System.Windows.Forms.TextBox();
            this.txtPatientName = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtViewDoctor)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label1.Location = new System.Drawing.Point(78, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(231, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Appoinment Management";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.txtDoctor);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.PatientNameSugessions);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.btnAppointmentsAvailability);
            this.groupBox1.Controls.Add(this.btnDoctorAvailability);
            this.groupBox1.Controls.Add(this.dtViewDoctor);
            this.groupBox1.Controls.Add(this.txtFee);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.btnCancel);
            this.groupBox1.Controls.Add(this.btnReschedule);
            this.groupBox1.Controls.Add(this.btnSave);
            this.groupBox1.Controls.Add(this.cmbChanellingArea);
            this.groupBox1.Controls.Add(this.AppointmentDate);
            this.groupBox1.Controls.Add(this.txtAppointmentAvailability);
            this.groupBox1.Controls.Add(this.txtDoctorAvailability);
            this.groupBox1.Controls.Add(this.txtPatientName);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.groupBox1.Location = new System.Drawing.Point(67, 63);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(705, 660);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Book an Appointment";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // txtDoctor
            // 
            this.txtDoctor.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDoctor.ForeColor = System.Drawing.SystemColors.Highlight;
            this.txtDoctor.Location = new System.Drawing.Point(211, 378);
            this.txtDoctor.Name = "txtDoctor";
            this.txtDoctor.Size = new System.Drawing.Size(200, 22);
            this.txtDoctor.TabIndex = 24;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(12, 386);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(134, 14);
            this.label10.TabIndex = 23;
            this.label10.Text = "Specialized Doctors";
            // 
            // PatientNameSugessions
            // 
            this.PatientNameSugessions.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PatientNameSugessions.ForeColor = System.Drawing.SystemColors.Highlight;
            this.PatientNameSugessions.FormattingEnabled = true;
            this.PatientNameSugessions.ItemHeight = 14;
            this.PatientNameSugessions.Location = new System.Drawing.Point(209, 79);
            this.PatientNameSugessions.Name = "PatientNameSugessions";
            this.PatientNameSugessions.Size = new System.Drawing.Size(266, 74);
            this.PatientNameSugessions.TabIndex = 22;
            this.PatientNameSugessions.SelectedIndexChanged += new System.EventHandler(this.PatientNameSugessions_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(12, 89);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(77, 14);
            this.label9.TabIndex = 21;
            this.label9.Text = "Sugessions";
            // 
            // btnAppointmentsAvailability
            // 
            this.btnAppointmentsAvailability.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAppointmentsAvailability.Location = new System.Drawing.Point(430, 527);
            this.btnAppointmentsAvailability.Name = "btnAppointmentsAvailability";
            this.btnAppointmentsAvailability.Size = new System.Drawing.Size(139, 43);
            this.btnAppointmentsAvailability.TabIndex = 20;
            this.btnAppointmentsAvailability.Text = "Appointment Availability";
            this.btnAppointmentsAvailability.UseVisualStyleBackColor = true;
            this.btnAppointmentsAvailability.Click += new System.EventHandler(this.btnAppointmentsAvailability_Click);
            // 
            // btnDoctorAvailability
            // 
            this.btnDoctorAvailability.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDoctorAvailability.Location = new System.Drawing.Point(430, 471);
            this.btnDoctorAvailability.Name = "btnDoctorAvailability";
            this.btnDoctorAvailability.Size = new System.Drawing.Size(139, 38);
            this.btnDoctorAvailability.TabIndex = 19;
            this.btnDoctorAvailability.Text = "Doctor Availability";
            this.btnDoctorAvailability.UseVisualStyleBackColor = true;
            this.btnDoctorAvailability.Click += new System.EventHandler(this.btnDoctorAvailability_Click);
            // 
            // dtViewDoctor
            // 
            this.dtViewDoctor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtViewDoctor.Location = new System.Drawing.Point(211, 205);
            this.dtViewDoctor.Name = "dtViewDoctor";
            this.dtViewDoctor.Size = new System.Drawing.Size(377, 150);
            this.dtViewDoctor.TabIndex = 18;
            this.dtViewDoctor.SelectionChanged += new System.EventHandler(this.dtViewDoctor_SelectionChanged);
            // 
            // txtFee
            // 
            this.txtFee.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFee.ForeColor = System.Drawing.SystemColors.Highlight;
            this.txtFee.Location = new System.Drawing.Point(211, 569);
            this.txtFee.Name = "txtFee";
            this.txtFee.Size = new System.Drawing.Size(200, 22);
            this.txtFee.TabIndex = 17;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 577);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 14);
            this.label3.TabIndex = 16;
            this.label3.Text = "Channeling Fee";
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(534, 606);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(104, 29);
            this.btnCancel.TabIndex = 15;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnReschedule
            // 
            this.btnReschedule.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReschedule.Location = new System.Drawing.Point(320, 606);
            this.btnReschedule.Name = "btnReschedule";
            this.btnReschedule.Size = new System.Drawing.Size(104, 29);
            this.btnReschedule.TabIndex = 14;
            this.btnReschedule.Text = "Re-Schedule";
            this.btnReschedule.UseVisualStyleBackColor = true;
            this.btnReschedule.Click += new System.EventHandler(this.btnReschedule_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(212, 606);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(104, 29);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "Schedule";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.button1_Click);
            // 
            // cmbChanellingArea
            // 
            this.cmbChanellingArea.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbChanellingArea.ForeColor = System.Drawing.SystemColors.Highlight;
            this.cmbChanellingArea.FormattingEnabled = true;
            this.cmbChanellingArea.Items.AddRange(new object[] {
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
            this.cmbChanellingArea.Location = new System.Drawing.Point(211, 165);
            this.cmbChanellingArea.Name = "cmbChanellingArea";
            this.cmbChanellingArea.Size = new System.Drawing.Size(264, 22);
            this.cmbChanellingArea.TabIndex = 11;
            this.cmbChanellingArea.SelectedIndexChanged += new System.EventHandler(this.cmbChanellingArea_SelectedIndexChanged);
            // 
            // AppointmentDate
            // 
            this.AppointmentDate.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AppointmentDate.Location = new System.Drawing.Point(211, 422);
            this.AppointmentDate.Name = "AppointmentDate";
            this.AppointmentDate.Size = new System.Drawing.Size(200, 23);
            this.AppointmentDate.TabIndex = 10;
            // 
            // txtAppointmentAvailability
            // 
            this.txtAppointmentAvailability.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAppointmentAvailability.ForeColor = System.Drawing.SystemColors.Highlight;
            this.txtAppointmentAvailability.Location = new System.Drawing.Point(211, 527);
            this.txtAppointmentAvailability.Name = "txtAppointmentAvailability";
            this.txtAppointmentAvailability.Size = new System.Drawing.Size(200, 22);
            this.txtAppointmentAvailability.TabIndex = 8;
            // 
            // txtDoctorAvailability
            // 
            this.txtDoctorAvailability.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDoctorAvailability.ForeColor = System.Drawing.SystemColors.Highlight;
            this.txtDoctorAvailability.Location = new System.Drawing.Point(211, 475);
            this.txtDoctorAvailability.Name = "txtDoctorAvailability";
            this.txtDoctorAvailability.Size = new System.Drawing.Size(200, 22);
            this.txtDoctorAvailability.TabIndex = 7;
            this.txtDoctorAvailability.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtPatientName
            // 
            this.txtPatientName.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPatientName.ForeColor = System.Drawing.SystemColors.Highlight;
            this.txtPatientName.Location = new System.Drawing.Point(211, 37);
            this.txtPatientName.Name = "txtPatientName";
            this.txtPatientName.Size = new System.Drawing.Size(264, 22);
            this.txtPatientName.TabIndex = 6;
            this.txtPatientName.TextChanged += new System.EventHandler(this.txtPatientName_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(12, 530);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(195, 14);
            this.label8.TabIndex = 5;
            this.label8.Text = "Availability of Appointments";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(12, 431);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(123, 14);
            this.label7.TabIndex = 5;
            this.label7.Text = "Appointment Date";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 483);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(149, 14);
            this.label6.TabIndex = 4;
            this.label6.Text = "Availability of Doctor";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 212);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 14);
            this.label5.TabIndex = 3;
            this.label5.Text = "Specialized Doctors";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 173);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(111, 14);
            this.label4.TabIndex = 2;
            this.label4.Text = "Chanelling Area";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 14);
            this.label2.TabIndex = 0;
            this.label2.Text = "Patient Name";
            // 
            // btnLogout
            // 
            this.btnLogout.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnLogout.BackgroundImage")));
            this.btnLogout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLogout.Location = new System.Drawing.Point(725, 12);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(47, 47);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnHome
            // 
            this.btnHome.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnHome.BackgroundImage")));
            this.btnHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnHome.Location = new System.Drawing.Point(672, 12);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(47, 47);
            this.btnHome.TabIndex = 3;
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(427, 606);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(104, 29);
            this.btnDelete.TabIndex = 25;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lblWelcome.Location = new System.Drawing.Point(451, 29);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(77, 14);
            this.lblWelcome.TabIndex = 4;
            this.lblWelcome.Text = "Logged as:";
            // 
            // Appoinment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 749);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.btnHome);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "Appoinment";
            this.Text = "Appointment Management";
            this.Load += new System.EventHandler(this.Appoinment_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtViewDoctor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtDoctorAvailability;
        private System.Windows.Forms.TextBox txtPatientName;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtAppointmentAvailability;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnReschedule;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cmbChanellingArea;
        private System.Windows.Forms.DateTimePicker AppointmentDate;
        private System.Windows.Forms.TextBox txtFee;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox PatientNameSugessions;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnAppointmentsAvailability;
        private System.Windows.Forms.Button btnDoctorAvailability;
        private System.Windows.Forms.DataGridView dtViewDoctor;
        private System.Windows.Forms.TextBox txtDoctor;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblWelcome;
    }
}