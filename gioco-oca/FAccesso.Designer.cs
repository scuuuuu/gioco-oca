namespace gioco_oca
{
    partial class FAccesso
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_giocatore1 = new System.Windows.Forms.TextBox();
            this.txt_giocatore2 = new System.Windows.Forms.TextBox();
            this.btn_gioca = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(106, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "PLAYER 1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(445, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "PLAYER 2";
            // 
            // txt_giocatore1
            // 
            this.txt_giocatore1.Location = new System.Drawing.Point(111, 130);
            this.txt_giocatore1.Name = "txt_giocatore1";
            this.txt_giocatore1.Size = new System.Drawing.Size(147, 22);
            this.txt_giocatore1.TabIndex = 2;
            // 
            // txt_giocatore2
            // 
            this.txt_giocatore2.Location = new System.Drawing.Point(450, 130);
            this.txt_giocatore2.Name = "txt_giocatore2";
            this.txt_giocatore2.Size = new System.Drawing.Size(136, 22);
            this.txt_giocatore2.TabIndex = 3;
            // 
            // btn_gioca
            // 
            this.btn_gioca.Location = new System.Drawing.Point(282, 214);
            this.btn_gioca.Name = "btn_gioca";
            this.btn_gioca.Size = new System.Drawing.Size(135, 56);
            this.btn_gioca.TabIndex = 4;
            this.btn_gioca.Text = "GIOCA";
            this.btn_gioca.UseVisualStyleBackColor = true;
            this.btn_gioca.Click += new System.EventHandler(this.btn_gioca_Click_1);
            // 
            // FAccesso
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(710, 314);
            this.Controls.Add(this.btn_gioca);
            this.Controls.Add(this.txt_giocatore2);
            this.Controls.Add(this.txt_giocatore1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FAccesso";
            this.Text = "FAccesso";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_giocatore1;
        private System.Windows.Forms.TextBox txt_giocatore2;
        private System.Windows.Forms.Button btn_gioca;
    }
}