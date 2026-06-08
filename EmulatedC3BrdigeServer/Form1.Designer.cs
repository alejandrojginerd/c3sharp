namespace EmulatedC3BrdigeServer
{
    partial class Form1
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
            this.grpBoxAppRequest = new System.Windows.Forms.GroupBox();
            this.rdBtnICP = new System.Windows.Forms.RadioButton();
            this.rdBtnRecording = new System.Windows.Forms.RadioButton();
            this.rdBtnIdle = new System.Windows.Forms.RadioButton();
            this.txtLaserTCP = new System.Windows.Forms.TextBox();
            this.chkBoxLogPt = new System.Windows.Forms.CheckBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.grpBoxAppRequest.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpBoxAppRequest
            // 
            this.grpBoxAppRequest.Controls.Add(this.rdBtnICP);
            this.grpBoxAppRequest.Controls.Add(this.rdBtnRecording);
            this.grpBoxAppRequest.Controls.Add(this.rdBtnIdle);
            this.grpBoxAppRequest.Location = new System.Drawing.Point(12, 12);
            this.grpBoxAppRequest.Name = "grpBoxAppRequest";
            this.grpBoxAppRequest.Size = new System.Drawing.Size(200, 100);
            this.grpBoxAppRequest.TabIndex = 3;
            this.grpBoxAppRequest.TabStop = false;
            this.grpBoxAppRequest.Text = "AppRequest";
            // 
            // rdBtnICP
            // 
            this.rdBtnICP.AutoSize = true;
            this.rdBtnICP.Location = new System.Drawing.Point(6, 65);
            this.rdBtnICP.Name = "rdBtnICP";
            this.rdBtnICP.Size = new System.Drawing.Size(42, 17);
            this.rdBtnICP.TabIndex = 2;
            this.rdBtnICP.TabStop = true;
            this.rdBtnICP.Text = "ICP";
            this.rdBtnICP.UseVisualStyleBackColor = true;
            this.rdBtnICP.CheckedChanged += new System.EventHandler(this.rdBtnICP_CheckedChanged);
            // 
            // rdBtnRecording
            // 
            this.rdBtnRecording.AutoSize = true;
            this.rdBtnRecording.Location = new System.Drawing.Point(6, 42);
            this.rdBtnRecording.Name = "rdBtnRecording";
            this.rdBtnRecording.Size = new System.Drawing.Size(74, 17);
            this.rdBtnRecording.TabIndex = 1;
            this.rdBtnRecording.TabStop = true;
            this.rdBtnRecording.Text = "Recording";
            this.rdBtnRecording.UseVisualStyleBackColor = true;
            this.rdBtnRecording.CheckedChanged += new System.EventHandler(this.rdBtnRecording_CheckedChanged);
            // 
            // rdBtnIdle
            // 
            this.rdBtnIdle.AutoSize = true;
            this.rdBtnIdle.Location = new System.Drawing.Point(6, 19);
            this.rdBtnIdle.Name = "rdBtnIdle";
            this.rdBtnIdle.Size = new System.Drawing.Size(42, 17);
            this.rdBtnIdle.TabIndex = 0;
            this.rdBtnIdle.TabStop = true;
            this.rdBtnIdle.Text = "Idle";
            this.rdBtnIdle.UseVisualStyleBackColor = true;
            this.rdBtnIdle.CheckedChanged += new System.EventHandler(this.rdBtnIdle_CheckedChanged);
            // 
            // txtLaserTCP
            // 
            this.txtLaserTCP.Location = new System.Drawing.Point(12, 147);
            this.txtLaserTCP.Name = "txtLaserTCP";
            this.txtLaserTCP.Size = new System.Drawing.Size(568, 20);
            this.txtLaserTCP.TabIndex = 5;
            this.txtLaserTCP.Text = "{X 1000, Y 2000, Z 3000, A 0, B 45, C 0, E1 0, E2 0, E3 0, E4 0, E5 0, E6 0, S 0," +
    " T 0}";
            this.txtLaserTCP.Leave += new System.EventHandler(this.txtLaserTCP_Leave);
            // 
            // chkBoxLogPt
            // 
            this.chkBoxLogPt.AutoSize = true;
            this.chkBoxLogPt.Location = new System.Drawing.Point(586, 149);
            this.chkBoxLogPt.Name = "chkBoxLogPt";
            this.chkBoxLogPt.Size = new System.Drawing.Size(54, 17);
            this.chkBoxLogPt.TabIndex = 6;
            this.chkBoxLogPt.Text = "LogPt";
            this.chkBoxLogPt.UseVisualStyleBackColor = true;
            this.chkBoxLogPt.CheckedChanged += new System.EventHandler(this.chkBoxLogPt_CheckedChanged);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(12, 189);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(568, 20);
            this.textBox1.TabIndex = 7;
            this.textBox1.Text = "{X 1000, Y 2000, Z 3000, A 0, B 45, C 0, E1 0, E2 0, E3 0, E4 0, E5 0, E6 0, S 0," +
    " T 0}";
            this.textBox1.Leave += new System.EventHandler(this.textBox1_Leave);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.chkBoxLogPt);
            this.Controls.Add(this.txtLaserTCP);
            this.Controls.Add(this.grpBoxAppRequest);
            this.Name = "Form1";
            this.Text = "Form1";
            this.grpBoxAppRequest.ResumeLayout(false);
            this.grpBoxAppRequest.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox grpBoxAppRequest;
        private System.Windows.Forms.RadioButton rdBtnICP;
        private System.Windows.Forms.RadioButton rdBtnRecording;
        private System.Windows.Forms.RadioButton rdBtnIdle;
        private System.Windows.Forms.TextBox txtLaserTCP;
        private System.Windows.Forms.CheckBox chkBoxLogPt;
        private System.Windows.Forms.TextBox textBox1;
    }
}

