namespace SafeKeyLogger
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private TextBox txtKeyLog;
        private Button btnStartStop;
        private Button btnClear;
        private Button btnSave;
        private Button btnSendEmail;
        private Label lblStatus;

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            txtKeyLog = new TextBox();
            btnStartStop = new Button();
            btnClear = new Button();
            btnSave = new Button();
            btnSendEmail = new Button();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // txtKeyLog
            // 
            txtKeyLog.Font = new Font("Consolas", 9F);
            txtKeyLog.Location = new Point(12, 80);
            txtKeyLog.Multiline = true;
            txtKeyLog.Name = "txtKeyLog";
            txtKeyLog.ReadOnly = true;
            txtKeyLog.ScrollBars = ScrollBars.Vertical;
            txtKeyLog.Size = new Size(760, 320);
            txtKeyLog.TabIndex = 0;
            // 
            // btnStartStop
            // 
            btnStartStop.Location = new Point(12, 12);
            btnStartStop.Name = "btnStartStop";
            btnStartStop.Size = new Size(100, 30);
            btnStartStop.TabIndex = 1;
            btnStartStop.Text = "Başlat";
            btnStartStop.UseVisualStyleBackColor = true;
            btnStartStop.Click += btnStartStop_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(130, 12);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(80, 30);
            btnClear.TabIndex = 2;
            btnClear.Text = "Temizle";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(230, 12);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(80, 30);
            btnSave.TabIndex = 3;
            btnSave.Text = "Kaydet";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnSendEmail
            // 
            btnSendEmail.Location = new Point(330, 12);
            btnSendEmail.Name = "btnSendEmail";
            btnSendEmail.Size = new Size(100, 30);
            btnSendEmail.TabIndex = 4;
            btnSendEmail.Text = "Email Gönder";
            btnSendEmail.UseVisualStyleBackColor = true;
            btnSendEmail.Click += btnSendEmail_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.Red;
            lblStatus.Location = new Point(12, 50);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(111, 15);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Durum: Durduruldu";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblStatus);
            Controls.Add(btnSendEmail);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(btnStartStop);
            Controls.Add(txtKeyLog);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Safe KeyLogger - Klavye Kaydedici";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
