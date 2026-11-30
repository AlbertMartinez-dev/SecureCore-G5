
namespace SWControls
{
    partial class SWClose
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblclose = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblclose
            // 
            this.lblclose.AutoSize = true;
            this.lblclose.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblclose.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblclose.ForeColor = System.Drawing.Color.Firebrick;
            this.lblclose.Location = new System.Drawing.Point(0, 0);
            this.lblclose.Name = "lblclose";
            this.lblclose.Size = new System.Drawing.Size(31, 29);
            this.lblclose.TabIndex = 0;
            this.lblclose.Text = "X";
            this.lblclose.MouseLeave += new System.EventHandler(this.lblclose_MouseLeave);
            this.lblclose.MouseHover += new System.EventHandler(this.lblclose_MouseHover);
            // 
            // SWClose
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblclose);
            this.Name = "SWClose";
            this.Size = new System.Drawing.Size(29, 31);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblclose;
    }
}
