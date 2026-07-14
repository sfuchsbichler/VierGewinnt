namespace Vier_Gewinnt
{
    partial class frm_Vier_Gewinnt
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tmr_Fall = new System.Windows.Forms.Timer(this.components);
            this.lbl_Text = new System.Windows.Forms.Label();
            this.lbl_PunkteGelb = new System.Windows.Forms.Label();
            this.lbl_PunkteRot = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // tmr_Fall
            // 
            this.tmr_Fall.Tick += new System.EventHandler(this.tmr_Fall_Tick);
            // 
            // lbl_Text
            // 
            this.lbl_Text.AutoSize = true;
            this.lbl_Text.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Text.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Text.Location = new System.Drawing.Point(167, 19);
            this.lbl_Text.Name = "lbl_Text";
            this.lbl_Text.Size = new System.Drawing.Size(0, 22);
            this.lbl_Text.TabIndex = 0;
            // 
            // lbl_PunkteGelb
            // 
            this.lbl_PunkteGelb.AutoSize = true;
            this.lbl_PunkteGelb.BackColor = System.Drawing.Color.Transparent;
            this.lbl_PunkteGelb.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_PunkteGelb.Location = new System.Drawing.Point(15, 19);
            this.lbl_PunkteGelb.Name = "lbl_PunkteGelb";
            this.lbl_PunkteGelb.Size = new System.Drawing.Size(97, 29);
            this.lbl_PunkteGelb.TabIndex = 1;
            this.lbl_PunkteGelb.Text = "Gelb: 0";
            // 
            // lbl_PunkteRot
            // 
            this.lbl_PunkteRot.AutoSize = true;
            this.lbl_PunkteRot.BackColor = System.Drawing.Color.Transparent;
            this.lbl_PunkteRot.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_PunkteRot.Location = new System.Drawing.Point(15, 43);
            this.lbl_PunkteRot.Name = "lbl_PunkteRot";
            this.lbl_PunkteRot.Size = new System.Drawing.Size(81, 29);
            this.lbl_PunkteRot.TabIndex = 2;
            this.lbl_PunkteRot.Text = "Rot: 0";
            // 
            // frm_Vier_Gewinnt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(601, 563);
            this.Controls.Add(this.lbl_PunkteRot);
            this.Controls.Add(this.lbl_PunkteGelb);
            this.Controls.Add(this.lbl_Text);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frm_Vier_Gewinnt";
            this.Text = "Vier Gewinnt";
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.frm_Vier_Gewinnt_Paint);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_Vier_Gewinnt_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer tmr_Fall;
        private System.Windows.Forms.Label lbl_Text;
        private System.Windows.Forms.Label lbl_PunkteGelb;
        private System.Windows.Forms.Label lbl_PunkteRot;
    }
}

