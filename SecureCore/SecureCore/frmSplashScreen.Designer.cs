
namespace SecureCore
{
    partial class frmSplashScreen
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
            this.components = new System.ComponentModel.Container();
            this.pgbSplash = new System.Windows.Forms.ProgressBar();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblTitol = new System.Windows.Forms.Label();
            this.lblPercentatge = new System.Windows.Forms.Label();
            this.lblEstat = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pgbSplash
            // 
            this.pgbSplash.Location = new System.Drawing.Point(25, 259);
            this.pgbSplash.Name = "pgbSplash";
            this.pgbSplash.Size = new System.Drawing.Size(576, 10);
            this.pgbSplash.TabIndex = 1;
            // 
            // timer1
            // 
            this.timer1.Interval = 300;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick_1);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::SecureCore.Properties.Resources.SecureCoreSplashScreen;
            this.pictureBox1.Location = new System.Drawing.Point(1, -77);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(623, 321);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // lblTitol
            // 
            this.lblTitol.AutoSize = true;
            this.lblTitol.BackColor = System.Drawing.Color.Transparent;
            this.lblTitol.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitol.ForeColor = System.Drawing.Color.White;
            this.lblTitol.Location = new System.Drawing.Point(99, 212);
            this.lblTitol.Name = "lblTitol";
            this.lblTitol.Size = new System.Drawing.Size(429, 32);
            this.lblTitol.TabIndex = 4;
            this.lblTitol.Text = "PADAWANS PROGRAMMERS";
            // 
            // lblPercentatge
            // 
            this.lblPercentatge.AutoSize = true;
            this.lblPercentatge.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPercentatge.ForeColor = System.Drawing.Color.White;
            this.lblPercentatge.Location = new System.Drawing.Point(535, 283);
            this.lblPercentatge.Name = "lblPercentatge";
            this.lblPercentatge.Size = new System.Drawing.Size(59, 20);
            this.lblPercentatge.TabIndex = 5;
            this.lblPercentatge.Text = "label1";
            // 
            // lblEstat
            // 
            this.lblEstat.AutoSize = true;
            this.lblEstat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstat.ForeColor = System.Drawing.Color.White;
            this.lblEstat.Location = new System.Drawing.Point(21, 283);
            this.lblEstat.Name = "lblEstat";
            this.lblEstat.Size = new System.Drawing.Size(59, 20);
            this.lblEstat.TabIndex = 6;
            this.lblEstat.Text = "label1";
            // 
            // frmSplashScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(623, 321);
            this.ControlBox = false;
            this.Controls.Add(this.lblEstat);
            this.Controls.Add(this.lblPercentatge);
            this.Controls.Add(this.lblTitol);
            this.Controls.Add(this.pgbSplash);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSplashScreen";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SplashScreen";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ProgressBar pgbSplash;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblTitol;
        private System.Windows.Forms.Label lblPercentatge;
        private System.Windows.Forms.Label lblEstat;
    }
}