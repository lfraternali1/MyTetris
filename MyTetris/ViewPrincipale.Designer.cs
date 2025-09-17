namespace MyTetris.View
{
    partial class ViewPrincipale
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
            this.labelLivello = new System.Windows.Forms.Label();
            this.labelLinee = new System.Windows.Forms.Label();
            this.labelPunteggio = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Successivo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelLivello
            // 
            this.labelLivello.AutoSize = true;
            this.labelLivello.Location = new System.Drawing.Point(240, 330);
            this.labelLivello.Name = "labelLivello";
            this.labelLivello.Size = new System.Drawing.Size(37, 13);
            this.labelLivello.TabIndex = 0;
            this.labelLivello.Text = "Livello";
            
            // 
            // labelLinee
            // 
            this.labelLinee.AutoSize = true;
            this.labelLinee.Location = new System.Drawing.Point(240, 353);
            this.labelLinee.Name = "labelLinee";
            this.labelLinee.Size = new System.Drawing.Size(33, 13);
            this.labelLinee.TabIndex = 1;
            this.labelLinee.Text = "Linee";
            
            // 
            // labelPunteggio
            // 
            this.labelPunteggio.AutoSize = true;
            this.labelPunteggio.Location = new System.Drawing.Point(240, 377);
            this.labelPunteggio.Name = "labelPunteggio";
            this.labelPunteggio.Size = new System.Drawing.Size(55, 13);
            this.labelPunteggio.TabIndex = 2;
            this.labelPunteggio.Text = "Punteggio";
    
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Showcard Gothic", 19F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(230, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(146, 33);
            this.label1.TabIndex = 3;
            this.label1.Text = "MY TETRIS";
            // 
            // Successivo
            // 
            this.Successivo.AutoSize = true;
            this.Successivo.Location = new System.Drawing.Point(238, 139);
            this.Successivo.Name = "Successivo";
            this.Successivo.Size = new System.Drawing.Size(117, 13);
            this.Successivo.TabIndex = 4;
            this.Successivo.Text = "PEZZO SUCCESSIVO:";
            // 
            // ViewPrincipale
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(372, 525);
            this.Controls.Add(this.Successivo);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.labelPunteggio);
            this.Controls.Add(this.labelLinee);
            this.Controls.Add(this.labelLivello);
            this.DoubleBuffered = true;
            this.Name = "ViewPrincipale";
            this.Text = "MyTetris";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label labelLivello;
        private System.Windows.Forms.Label labelLinee;
        private System.Windows.Forms.Label labelPunteggio;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label Successivo;
    }
}