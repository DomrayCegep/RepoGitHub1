namespace BancDeTestManuel
{
    partial class BancDeTestGDates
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
            label1 = new Label();
            btnLancerLeTest = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtJour = new TextBox();
            txtMois = new TextBox();
            txtAnnee = new TextBox();
            label5 = new Label();
            txtErreur = new TextBox();
            txtReponse = new TextBox();
            label6 = new Label();
            txtAnneeBissextile = new TextBox();
            label7 = new Label();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 34);
            label1.Name = "label1";
            label1.Size = new Size(658, 57);
            label1.TabIndex = 0;
            label1.Text = "Test de la classe gestion des dates";
            // 
            // btnLancerLeTest
            // 
            btnLancerLeTest.Location = new Point(449, 168);
            btnLancerLeTest.Name = "btnLancerLeTest";
            btnLancerLeTest.Size = new Size(156, 29);
            btnLancerLeTest.TabIndex = 1;
            btnLancerLeTest.Text = "Lancer le test";
            btnLancerLeTest.UseVisualStyleBackColor = true;
            btnLancerLeTest.Click += btnLancerLeTest_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(60, 129);
            label2.Name = "label2";
            label2.Size = new Size(53, 28);
            label2.TabIndex = 2;
            label2.Text = "Jour";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(181, 129);
            label3.Name = "label3";
            label3.Size = new Size(58, 28);
            label3.TabIndex = 3;
            label3.Text = "Mois";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.White;
            label4.Location = new Point(312, 129);
            label4.Name = "label4";
            label4.Size = new Size(72, 28);
            label4.TabIndex = 4;
            label4.Text = "Année";
            // 
            // txtJour
            // 
            txtJour.Location = new Point(45, 168);
            txtJour.Name = "txtJour";
            txtJour.Size = new Size(88, 27);
            txtJour.TabIndex = 5;
            // 
            // txtMois
            // 
            txtMois.Location = new Point(167, 170);
            txtMois.Name = "txtMois";
            txtMois.Size = new Size(88, 27);
            txtMois.TabIndex = 6;
            // 
            // txtAnnee
            // 
            txtAnnee.Location = new Point(287, 170);
            txtAnnee.Name = "txtAnnee";
            txtAnnee.Size = new Size(127, 27);
            txtAnnee.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.White;
            label5.Location = new Point(12, 338);
            label5.Name = "label5";
            label5.Size = new Size(189, 28);
            label5.TabIndex = 8;
            label5.Text = "Message d'erreur...";
            // 
            // txtErreur
            // 
            txtErreur.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtErreur.BackColor = Color.Gray;
            txtErreur.Location = new Point(14, 378);
            txtErreur.Multiline = true;
            txtErreur.Name = "txtErreur";
            txtErreur.Size = new Size(675, 131);
            txtErreur.TabIndex = 9;
            // 
            // txtReponse
            // 
            txtReponse.Location = new Point(287, 238);
            txtReponse.Name = "txtReponse";
            txtReponse.ReadOnly = true;
            txtReponse.Size = new Size(127, 27);
            txtReponse.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = Color.White;
            label6.Location = new Point(45, 238);
            label6.Name = "label6";
            label6.Size = new Size(229, 28);
            label6.TabIndex = 10;
            label6.Text = "No du jour de l'année :";
            // 
            // txtAnneeBissextile
            // 
            txtAnneeBissextile.Location = new Point(287, 281);
            txtAnneeBissextile.Name = "txtAnneeBissextile";
            txtAnneeBissextile.ReadOnly = true;
            txtAnneeBissextile.Size = new Size(127, 27);
            txtAnneeBissextile.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.ForeColor = Color.White;
            label7.Location = new Point(45, 281);
            label7.Name = "label7";
            label7.Size = new Size(178, 28);
            label7.TabIndex = 12;
            label7.Text = "Année bissextile :";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // BancDeTestGDates
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(698, 522);
            Controls.Add(txtAnneeBissextile);
            Controls.Add(label7);
            Controls.Add(txtReponse);
            Controls.Add(label6);
            Controls.Add(txtErreur);
            Controls.Add(label5);
            Controls.Add(txtAnnee);
            Controls.Add(txtMois);
            Controls.Add(txtJour);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnLancerLeTest);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "BancDeTestGDates";
            Text = "Banc de test GDate";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnLancerLeTest;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtJour;
        private TextBox txtMois;
        private TextBox txtAnnee;
        private Label label5;
        private TextBox txtErreur;
        private TextBox txtReponse;
        private Label label6;
        private TextBox txtAnneeBissextile;
        private Label label7;
        private ErrorProvider errorProvider1;
    }
}
