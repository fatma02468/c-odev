namespace ogrenci_simulator_2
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            btnNewGame = new Button();
            btnContinue = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(367, 109);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(356, 47);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "STUDENT SURVIVAL";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblSubtitle.ForeColor = Color.Gainsboro;
            lblSubtitle.Location = new Point(398, 171);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(296, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Üniversite hayatı bir hayatta kalma mücadelesidir!";
            lblSubtitle.Click += lblSubtitle_Click;
            // 
            // btnNewGame
            // 
            btnNewGame.BackColor = Color.FromArgb(90, 70, 160);
            btnNewGame.FlatStyle = FlatStyle.Flat;
            btnNewGame.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnNewGame.ForeColor = Color.White;
            btnNewGame.Location = new Point(60, 315);
            btnNewGame.Name = "btnNewGame";
            btnNewGame.Size = new Size(972, 50);
            btnNewGame.TabIndex = 2;
            btnNewGame.Text = "YENİ OYUNA BAŞLA";
            btnNewGame.UseVisualStyleBackColor = false;
            btnNewGame.Click += btnNewGame_Click;
            // 
            // btnContinue
            // 
            btnContinue.BackColor = Color.FromArgb(90, 70, 160);
            btnContinue.FlatStyle = FlatStyle.Flat;
            btnContinue.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnContinue.ForeColor = Color.White;
            btnContinue.Location = new Point(60, 382);
            btnContinue.Name = "btnContinue";
            btnContinue.Size = new Size(972, 50);
            btnContinue.TabIndex = 3;
            btnContinue.Text = "KAYITLI ÖĞRENCİLER";
            btnContinue.UseVisualStyleBackColor = false;
            btnContinue.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 40);
            ClientSize = new Size(1084, 661);
            Controls.Add(btnContinue);
            Controls.Add(btnNewGame);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Survival Simulator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnNewGame;
        private Button btnContinue;
    }
}
