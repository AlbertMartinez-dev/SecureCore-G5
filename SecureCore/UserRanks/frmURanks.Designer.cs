
namespace UserRanks
{
    partial class frmURanks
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

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.swTextbox1 = new SWControls.SWTextbox();
            this.swTextbox2 = new SWControls.SWTextbox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // swTextbox1
            // 
            this.swTextbox1.CampDB = "";
            this.swTextbox1.ClauForana = false;
            this.swTextbox1.DadaPermesa = SWControls.SWTextbox.TipusDada.Text;
            this.swTextbox1.Location = new System.Drawing.Point(24, 77);
            this.swTextbox1.Name = "swTextbox1";
            this.swTextbox1.Requerit = false;
            this.swTextbox1.Size = new System.Drawing.Size(100, 22);
            this.swTextbox1.TabIndex = 5;
            // 
            // swTextbox2
            // 
            this.swTextbox2.CampDB = "";
            this.swTextbox2.ClauForana = false;
            this.swTextbox2.DadaPermesa = SWControls.SWTextbox.TipusDada.Text;
            this.swTextbox2.Location = new System.Drawing.Point(181, 77);
            this.swTextbox2.Name = "swTextbox2";
            this.swTextbox2.Requerit = false;
            this.swTextbox2.Size = new System.Drawing.Size(100, 22);
            this.swTextbox2.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 17);
            this.label1.TabIndex = 7;
            this.label1.Text = "label1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(178, 57);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 17);
            this.label2.TabIndex = 8;
            this.label2.Text = "label2";
            // 
            // frmURanks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.swTextbox2);
            this.Controls.Add(this.swTextbox1);
            this.Name = "frmURanks";
            this.nomTaula = "UserRanks";
            this.Controls.SetChildIndex(this.swTextbox1, 0);
            this.Controls.SetChildIndex(this.swTextbox2, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private SWControls.SWTextbox swTextbox1;
        private SWControls.SWTextbox swTextbox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}
