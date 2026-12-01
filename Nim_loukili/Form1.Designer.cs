namespace Nim_loukili
{
    partial class Form1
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
            btnNehmen1 = new Button();
            lblAnzahl = new Label();
            btnNehmen2 = new Button();
            btnNehmen3 = new Button();
            lblSpieler = new Label();
            btnNeuesSpiel = new Button();
            SuspendLayout();
            // 
            // btnNehmen1
            // 
            btnNehmen1.Location = new Point(37, 12);
            btnNehmen1.Name = "btnNehmen1";
            btnNehmen1.Size = new Size(75, 23);
            btnNehmen1.TabIndex = 0;
            btnNehmen1.Text = "1 nehmen";
            btnNehmen1.UseVisualStyleBackColor = true;
            btnNehmen1.Click += btnNehmen1_Click;
            // 
            // lblAnzahl
            // 
            lblAnzahl.AutoSize = true;
            lblAnzahl.Location = new Point(66, 96);
            lblAnzahl.Name = "lblAnzahl";
            lblAnzahl.Size = new Size(46, 15);
            lblAnzahl.TabIndex = 1;
            lblAnzahl.Text = "Anzahl ";
            // 
            // btnNehmen2
            // 
            btnNehmen2.Location = new Point(37, 41);
            btnNehmen2.Name = "btnNehmen2";
            btnNehmen2.Size = new Size(75, 23);
            btnNehmen2.TabIndex = 3;
            btnNehmen2.Text = "2 nehmen";
            btnNehmen2.UseVisualStyleBackColor = true;
            btnNehmen2.Click += btnNehmen2_Click;
            // 
            // btnNehmen3
            // 
            btnNehmen3.Location = new Point(37, 70);
            btnNehmen3.Name = "btnNehmen3";
            btnNehmen3.Size = new Size(75, 23);
            btnNehmen3.TabIndex = 4;
            btnNehmen3.Text = "3 nehmen";
            btnNehmen3.UseVisualStyleBackColor = true;
            btnNehmen3.Click += btnNehmen3_Click;
            // 
            // lblSpieler
            // 
            lblSpieler.AutoSize = true;
            lblSpieler.Location = new Point(66, 111);
            lblSpieler.Name = "lblSpieler";
            lblSpieler.Size = new Size(42, 15);
            lblSpieler.TabIndex = 5;
            lblSpieler.Text = "Spieler";
            // 
            // btnNeuesSpiel
            // 
            btnNeuesSpiel.Location = new Point(37, 129);
            btnNeuesSpiel.Name = "btnNeuesSpiel";
            btnNeuesSpiel.Size = new Size(75, 23);
            btnNeuesSpiel.TabIndex = 6;
            btnNeuesSpiel.Text = "NeuesSpiel";
            btnNeuesSpiel.UseVisualStyleBackColor = true;
            btnNeuesSpiel.Click += btnNeuesSpiel_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnNeuesSpiel);
            Controls.Add(lblSpieler);
            Controls.Add(btnNehmen3);
            Controls.Add(btnNehmen2);
            Controls.Add(lblAnzahl);
            Controls.Add(btnNehmen1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnNehmen1;
        private Label lblAnzahl;
        private Button btnNehmen2;
        private Button btnNehmen3;
        private Label lblSpieler;
        private Button btnNeuesSpiel;
    }
}

