namespace BiometricAttendanceApplication
{
    partial class frmBioMatericDevice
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
            this.btnConnectDevice = new System.Windows.Forms.Button();
            this.txtIPAddress = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button8 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.txtIpAddressFive = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btnCopy = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.txtIPAddressFour = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtIPAddressThree = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtIPAddressTwo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dtAttendanceDatePicker = new System.Windows.Forms.DateTimePicker();
            this.btnUploadUserData = new System.Windows.Forms.Button();
            this.btnUserData = new System.Windows.Forms.Button();
            this.txtMachineNo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnClearData = new System.Windows.Forms.Button();
            this.btnGetData = new System.Windows.Forms.Button();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgdData = new System.Windows.Forms.DataGridView();
            this.btnSaveData = new System.Windows.Forms.Button();
            this.btnProcessAttendance = new System.Windows.Forms.Button();
            this.btnProcessAttendanceRawing = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgdData)).BeginInit();
            this.SuspendLayout();
            // 
            // btnConnectDevice
            // 
            this.btnConnectDevice.Location = new System.Drawing.Point(1063, 17);
            this.btnConnectDevice.Name = "btnConnectDevice";
            this.btnConnectDevice.Size = new System.Drawing.Size(165, 40);
            this.btnConnectDevice.TabIndex = 0;
            this.btnConnectDevice.Text = "Connect Device";
            this.btnConnectDevice.UseVisualStyleBackColor = true;
            this.btnConnectDevice.Click += new System.EventHandler(this.btnConnectDevice_Click);
            // 
            // txtIPAddress
            // 
            this.txtIPAddress.Location = new System.Drawing.Point(174, 65);
            this.txtIPAddress.Name = "txtIPAddress";
            this.txtIPAddress.Size = new System.Drawing.Size(221, 26);
            this.txtIPAddress.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(14, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(131, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "M 1 IP Address";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button8);
            this.groupBox1.Controls.Add(this.button7);
            this.groupBox1.Controls.Add(this.txtIpAddressFive);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.btnCopy);
            this.groupBox1.Controls.Add(this.button6);
            this.groupBox1.Controls.Add(this.button5);
            this.groupBox1.Controls.Add(this.button4);
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.txtIPAddressFour);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txtIPAddressThree);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtIPAddressTwo);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.dtAttendanceDatePicker);
            this.groupBox1.Controls.Add(this.btnUploadUserData);
            this.groupBox1.Controls.Add(this.btnUserData);
            this.groupBox1.Controls.Add(this.txtMachineNo);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.btnClearData);
            this.groupBox1.Controls.Add(this.btnGetData);
            this.groupBox1.Controls.Add(this.txtPort);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtIPAddress);
            this.groupBox1.Controls.Add(this.btnConnectDevice);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1337, 299);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(636, 247);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(137, 36);
            this.button8.TabIndex = 29;
            this.button8.Text = "Get User Data";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(421, 243);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(157, 32);
            this.button7.TabIndex = 28;
            this.button7.Text = "Get Data";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // txtIpAddressFive
            // 
            this.txtIpAddressFive.Location = new System.Drawing.Point(174, 246);
            this.txtIpAddressFive.Name = "txtIpAddressFive";
            this.txtIpAddressFive.Size = new System.Drawing.Size(221, 26);
            this.txtIpAddressFive.TabIndex = 26;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(14, 249);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(131, 20);
            this.label8.TabIndex = 27;
            this.label8.Text = "M 5 IP Address";
            // 
            // btnCopy
            // 
            this.btnCopy.Location = new System.Drawing.Point(791, 57);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(137, 36);
            this.btnCopy.TabIndex = 25;
            this.btnCopy.Text = "Copy";
            this.btnCopy.UseVisualStyleBackColor = true;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(635, 202);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(137, 36);
            this.button6.TabIndex = 24;
            this.button6.Text = "Get User Data";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(635, 150);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(137, 36);
            this.button5.TabIndex = 23;
            this.button5.Text = "Get User Data";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(635, 104);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(137, 36);
            this.button4.TabIndex = 22;
            this.button4.Text = "Get User Data";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(421, 200);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(157, 32);
            this.button3.TabIndex = 21;
            this.button3.Text = "Get Data";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(421, 154);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(157, 32);
            this.button2.TabIndex = 20;
            this.button2.Text = "Get Data";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(421, 108);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(157, 32);
            this.button1.TabIndex = 19;
            this.button1.Text = "Get Data";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtIPAddressFour
            // 
            this.txtIPAddressFour.Location = new System.Drawing.Point(174, 203);
            this.txtIPAddressFour.Name = "txtIPAddressFour";
            this.txtIPAddressFour.Size = new System.Drawing.Size(221, 26);
            this.txtIPAddressFour.TabIndex = 17;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(14, 206);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(131, 20);
            this.label7.TabIndex = 18;
            this.label7.Text = "M 4 IP Address";
            // 
            // txtIPAddressThree
            // 
            this.txtIPAddressThree.Location = new System.Drawing.Point(174, 160);
            this.txtIPAddressThree.Name = "txtIPAddressThree";
            this.txtIPAddressThree.Size = new System.Drawing.Size(221, 26);
            this.txtIPAddressThree.TabIndex = 15;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(14, 163);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(131, 20);
            this.label6.TabIndex = 16;
            this.label6.Text = "M 3 IP Address";
            // 
            // txtIPAddressTwo
            // 
            this.txtIPAddressTwo.Location = new System.Drawing.Point(174, 114);
            this.txtIPAddressTwo.Name = "txtIPAddressTwo";
            this.txtIPAddressTwo.Size = new System.Drawing.Size(221, 26);
            this.txtIPAddressTwo.TabIndex = 13;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(14, 117);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(131, 20);
            this.label5.TabIndex = 14;
            this.label5.Text = "M 2 IP Address";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(14, 23);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(146, 20);
            this.label4.TabIndex = 12;
            this.label4.Text = "Attendance Date";
            // 
            // dtAttendanceDatePicker
            // 
            this.dtAttendanceDatePicker.Location = new System.Drawing.Point(174, 18);
            this.dtAttendanceDatePicker.Name = "dtAttendanceDatePicker";
            this.dtAttendanceDatePicker.Size = new System.Drawing.Size(200, 26);
            this.dtAttendanceDatePicker.TabIndex = 11;
            // 
            // btnUploadUserData
            // 
            this.btnUploadUserData.Location = new System.Drawing.Point(906, 160);
            this.btnUploadUserData.Name = "btnUploadUserData";
            this.btnUploadUserData.Size = new System.Drawing.Size(165, 40);
            this.btnUploadUserData.TabIndex = 10;
            this.btnUploadUserData.Text = "Upload User Data";
            this.btnUploadUserData.UseVisualStyleBackColor = true;
            this.btnUploadUserData.Visible = false;
            this.btnUploadUserData.Click += new System.EventHandler(this.btnUploadUserData_Click);
            // 
            // btnUserData
            // 
            this.btnUserData.Location = new System.Drawing.Point(635, 57);
            this.btnUserData.Name = "btnUserData";
            this.btnUserData.Size = new System.Drawing.Size(137, 36);
            this.btnUserData.TabIndex = 9;
            this.btnUserData.Text = "Get User Data";
            this.btnUserData.UseVisualStyleBackColor = true;
            this.btnUserData.Click += new System.EventHandler(this.btnUserData_Click);
            // 
            // txtMachineNo
            // 
            this.txtMachineNo.Location = new System.Drawing.Point(669, 20);
            this.txtMachineNo.Name = "txtMachineNo";
            this.txtMachineNo.Size = new System.Drawing.Size(103, 26);
            this.txtMachineNo.TabIndex = 7;
            this.txtMachineNo.Text = "4370";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(560, 23);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 20);
            this.label3.TabIndex = 8;
            this.label3.Text = "Machine No";
            // 
            // btnClearData
            // 
            this.btnClearData.Location = new System.Drawing.Point(1095, 114);
            this.btnClearData.Name = "btnClearData";
            this.btnClearData.Size = new System.Drawing.Size(165, 40);
            this.btnClearData.TabIndex = 6;
            this.btnClearData.Text = "Clear Data";
            this.btnClearData.UseVisualStyleBackColor = true;
            this.btnClearData.Visible = false;
            this.btnClearData.Click += new System.EventHandler(this.btnClearData_Click);
            // 
            // btnGetData
            // 
            this.btnGetData.Location = new System.Drawing.Point(421, 61);
            this.btnGetData.Name = "btnGetData";
            this.btnGetData.Size = new System.Drawing.Size(157, 32);
            this.btnGetData.TabIndex = 5;
            this.btnGetData.Text = "Get Data";
            this.btnGetData.UseVisualStyleBackColor = true;
            this.btnGetData.Click += new System.EventHandler(this.btnGetData_Click);
            // 
            // txtPort
            // 
            this.txtPort.Location = new System.Drawing.Point(451, 17);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(103, 26);
            this.txtPort.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(391, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "Port";
            // 
            // dgdData
            // 
            this.dgdData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgdData.Location = new System.Drawing.Point(12, 317);
            this.dgdData.Name = "dgdData";
            this.dgdData.RowTemplate.Height = 28;
            this.dgdData.Size = new System.Drawing.Size(1337, 232);
            this.dgdData.TabIndex = 4;
            // 
            // btnSaveData
            // 
            this.btnSaveData.Location = new System.Drawing.Point(448, 554);
            this.btnSaveData.Name = "btnSaveData";
            this.btnSaveData.Size = new System.Drawing.Size(165, 58);
            this.btnSaveData.TabIndex = 6;
            this.btnSaveData.Text = "Send Data to Server";
            this.btnSaveData.UseVisualStyleBackColor = true;
            this.btnSaveData.Click += new System.EventHandler(this.btnSaveData_Click);
            // 
            // btnProcessAttendance
            // 
            this.btnProcessAttendance.Location = new System.Drawing.Point(619, 554);
            this.btnProcessAttendance.Name = "btnProcessAttendance";
            this.btnProcessAttendance.Size = new System.Drawing.Size(165, 58);
            this.btnProcessAttendance.TabIndex = 7;
            this.btnProcessAttendance.Text = "Process Attendance";
            this.btnProcessAttendance.UseVisualStyleBackColor = true;
            this.btnProcessAttendance.Click += new System.EventHandler(this.btnProcessAttendance_Click);
            // 
            // btnProcessAttendanceRawing
            // 
            this.btnProcessAttendanceRawing.Location = new System.Drawing.Point(790, 555);
            this.btnProcessAttendanceRawing.Name = "btnProcessAttendanceRawing";
            this.btnProcessAttendanceRawing.Size = new System.Drawing.Size(165, 58);
            this.btnProcessAttendanceRawing.TabIndex = 8;
            this.btnProcessAttendanceRawing.Text = "Process Attendance Rawind";
            this.btnProcessAttendanceRawing.UseVisualStyleBackColor = true;
            this.btnProcessAttendanceRawing.Visible = false;
            this.btnProcessAttendanceRawing.Click += new System.EventHandler(this.btnProcessAttendanceRawing_Click);
            // 
            // button9
            // 
            this.button9.Location = new System.Drawing.Point(961, 555);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(165, 58);
            this.button9.TabIndex = 9;
            this.button9.Text = "Process Attendance Shop";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Visible = false;
            this.button9.Click += new System.EventHandler(this.button9_Click);
            // 
            // frmBioMatericDevice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1377, 624);
            this.Controls.Add(this.button9);
            this.Controls.Add(this.btnProcessAttendanceRawing);
            this.Controls.Add(this.btnProcessAttendance);
            this.Controls.Add(this.btnSaveData);
            this.Controls.Add(this.dgdData);
            this.Controls.Add(this.groupBox1);
            this.Name = "frmBioMatericDevice";
            this.Text = "Bio Materic Device";
            this.Load += new System.EventHandler(this.frmBioMatericDevice_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgdData)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnConnectDevice;
        private System.Windows.Forms.TextBox txtIPAddress;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnGetData;
        private System.Windows.Forms.DataGridView dgdData;
        private System.Windows.Forms.Button btnSaveData;
        private System.Windows.Forms.Button btnClearData;
        private System.Windows.Forms.TextBox txtMachineNo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnUserData;
        private System.Windows.Forms.Button btnUploadUserData;
        private System.Windows.Forms.TextBox txtIPAddressFour;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtIPAddressThree;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtIPAddressTwo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtAttendanceDatePicker;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.TextBox txtIpAddressFive;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button btnProcessAttendance;
        private System.Windows.Forms.Button btnProcessAttendanceRawing;
        private System.Windows.Forms.Button button9;
    }
}

