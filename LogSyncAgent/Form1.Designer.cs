namespace LogSyncAgent
{
    partial class FormLogSyncAgent
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            txtSource = new TextBox();
            btnChoseLogLocal = new Button();
            btnChoseLogServer = new Button();
            txtServer = new TextBox();
            numMinute = new NumericUpDown();
            btnStart = new Button();
            btnStop = new Button();
            lblStatus = new Label();
            timerSync = new System.Windows.Forms.Timer(components);
            lblPCName = new Label();
            lblCountDown = new Label();
            btnSync = new Button();
            lblFileCount = new Label();
            ((System.ComponentModel.ISupportInitialize)numMinute).BeginInit();
            SuspendLayout();
            // 
            // txtSource
            // 
            txtSource.Location = new Point(127, 1);
            txtSource.Name = "txtSource";
            txtSource.Size = new Size(359, 23);
            txtSource.TabIndex = 0;
            // 
            // btnChoseLogLocal
            // 
            btnChoseLogLocal.Location = new Point(12, 0);
            btnChoseLogLocal.Name = "btnChoseLogLocal";
            btnChoseLogLocal.Size = new Size(94, 23);
            btnChoseLogLocal.TabIndex = 1;
            btnChoseLogLocal.Text = "Chọn LOG PC";
            btnChoseLogLocal.UseVisualStyleBackColor = true;
            btnChoseLogLocal.Click += btnChoseLogLocal_Click;
            // 
            // btnChoseLogServer
            // 
            btnChoseLogServer.Location = new Point(12, 29);
            btnChoseLogServer.Name = "btnChoseLogServer";
            btnChoseLogServer.Size = new Size(94, 23);
            btnChoseLogServer.TabIndex = 3;
            btnChoseLogServer.Text = "Chọn Server";
            btnChoseLogServer.UseVisualStyleBackColor = true;
            // 
            // txtServer
            // 
            txtServer.Location = new Point(127, 30);
            txtServer.Name = "txtServer";
            txtServer.Size = new Size(359, 23);
            txtServer.TabIndex = 2;
            // 
            // numMinute
            // 
            numMinute.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            numMinute.Location = new Point(12, 88);
            numMinute.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            numMinute.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMinute.Name = "numMinute";
            numMinute.Size = new Size(48, 23);
            numMinute.TabIndex = 4;
            numMinute.Value = new decimal(new int[] { 60, 0, 0, 0 });
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.Chartreuse;
            btnStart.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStart.ForeColor = SystemColors.ControlText;
            btnStart.Location = new Point(154, 59);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(88, 43);
            btnStart.TabIndex = 5;
            btnStart.Text = "START";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.BackColor = Color.Red;
            btnStop.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStop.ForeColor = SystemColors.ControlText;
            btnStop.Location = new Point(289, 59);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(88, 43);
            btnStop.TabIndex = 6;
            btnStop.Text = "STOP";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(101, 105);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(61, 15);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Waiting ...";
            lblStatus.TextAlign = ContentAlignment.BottomRight;
            // 
            // timerSync
            // 
            timerSync.Tick += timerSync_Tick;
            // 
            // lblPCName
            // 
            lblPCName.AutoSize = true;
            lblPCName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPCName.Location = new Point(12, 59);
            lblPCName.Name = "lblPCName";
            lblPCName.Size = new Size(96, 21);
            lblPCName.TabIndex = 9;
            lblPCName.Text = "lblPCName";
            lblPCName.Click += lblPCName_Click;
            // 
            // lblCountDown
            // 
            lblCountDown.AutoSize = true;
            lblCountDown.Location = new Point(66, 90);
            lblCountDown.Name = "lblCountDown";
            lblCountDown.Size = new Size(30, 15);
            lblCountDown.TabIndex = 10;
            lblCountDown.Text = "--:--";
            // 
            // btnSync
            // 
            btnSync.BackColor = Color.RosyBrown;
            btnSync.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSync.ForeColor = SystemColors.ControlText;
            btnSync.Location = new Point(407, 59);
            btnSync.Name = "btnSync";
            btnSync.Size = new Size(79, 43);
            btnSync.TabIndex = 11;
            btnSync.Text = "SYNC";
            btnSync.UseVisualStyleBackColor = false;
            btnSync.Click += btnSync_Click;
            // 
            // lblFileCount
            // 
            lblFileCount.AutoSize = true;
            lblFileCount.Location = new Point(289, 105);
            lblFileCount.Name = "lblFileCount";
            lblFileCount.Size = new Size(52, 15);
            lblFileCount.TabIndex = 14;
            lblFileCount.Text = "File Syns";
            // 
            // FormLogSyncAgent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(498, 127);
            Controls.Add(lblFileCount);
            Controls.Add(btnSync);
            Controls.Add(lblCountDown);
            Controls.Add(lblPCName);
            Controls.Add(lblStatus);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(numMinute);
            Controls.Add(btnChoseLogServer);
            Controls.Add(txtServer);
            Controls.Add(btnChoseLogLocal);
            Controls.Add(txtSource);
            Name = "FormLogSyncAgent";
            Text = "LogSyncAgent 26.03";
            FormClosing += FormLogSyncAgent_FormClosing;
            Load += FormLogSyncAgent_Load;
            ((System.ComponentModel.ISupportInitialize)numMinute).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSource;
        private Button btnChoseLogLocal;
        private Button btnChoseLogServer;
        private TextBox txtServer;
        private NumericUpDown numMinute;
        private Button btnStart;
        private Button btnStop;
        private Label lblStatus;
        private System.Windows.Forms.Timer timerSync;
        private Label lblPCName;
        private Label lblCountDown;
        private Button btnSync;
        private Label lblFileCount;
    }
}
