namespace ogrenci_simulator_2
{
    partial class GameForm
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
            lblWelcome = new Label();
            lblStudentInfo = new Label();
            lblEnergy = new Label();
            lblHappiness = new Label();
            lblStress = new Label();
            lblHealth = new Label();
            lblMoney = new Label();
            btnStudy = new Button();
            btnSleep = new Button();
            btnEat = new Button();
            btnSocialize = new Button();
            btnNextDay = new Button();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(300, 30);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(488, 37);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "ÜNİVERSİTE HAYATINA HOŞ GELDİN!";
            // 
            // lblStudentInfo
            // 
            lblStudentInfo.AutoSize = true;
            lblStudentInfo.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblStudentInfo.ForeColor = Color.White;
            lblStudentInfo.Location = new Point(100, 100);
            lblStudentInfo.Name = "lblStudentInfo";
            lblStudentInfo.Size = new Size(154, 25);
            lblStudentInfo.TabIndex = 1;
            lblStudentInfo.Text = "Öğrenci Bilgileri";
            // 
            // lblEnergy
            // 
            lblEnergy.AutoSize = true;
            lblEnergy.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblEnergy.ForeColor = Color.White;
            lblEnergy.Location = new Point(100, 180);
            lblEnergy.Name = "lblEnergy";
            lblEnergy.Size = new Size(105, 25);
            lblEnergy.TabIndex = 2;
            lblEnergy.Text = "Enerji: 100";
            // 
            // lblHappiness
            // 
            lblHappiness.AutoSize = true;
            lblHappiness.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblHappiness.ForeColor = Color.White;
            lblHappiness.Location = new Point(100, 240);
            lblHappiness.Name = "lblHappiness";
            lblHappiness.Size = new Size(138, 25);
            lblHappiness.TabIndex = 3;
            lblHappiness.Text = "Mutluluk: 100";
            // 
            // lblStress
            // 
            lblStress.AutoSize = true;
            lblStress.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblStress.ForeColor = Color.White;
            lblStress.Location = new Point(100, 300);
            lblStress.Name = "lblStress";
            lblStress.Size = new Size(77, 25);
            lblStress.TabIndex = 4;
            lblStress.Text = "Stres: 0";
            // 
            // lblHealth
            // 
            lblHealth.AutoSize = true;
            lblHealth.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblHealth.ForeColor = Color.White;
            lblHealth.Location = new Point(100, 360);
            lblHealth.Name = "lblHealth";
            lblHealth.Size = new Size(110, 25);
            lblHealth.TabIndex = 5;
            lblHealth.Text = "Sağlık: 100";
            // 
            // lblMoney
            // 
            lblMoney.AutoSize = true;
            lblMoney.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblMoney.ForeColor = Color.White;
            lblMoney.Location = new Point(100, 420);
            lblMoney.Name = "lblMoney";
            lblMoney.Size = new Size(127, 25);
            lblMoney.TabIndex = 6;
            lblMoney.Text = "Para: 1000TL";
            // 
            // btnStudy
            // 
            btnStudy.BackColor = Color.FromArgb(90, 70, 160);
            btnStudy.FlatStyle = FlatStyle.Flat;
            btnStudy.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnStudy.ForeColor = Color.White;
            btnStudy.Location = new Point(650, 180);
            btnStudy.Name = "btnStudy";
            btnStudy.Size = new Size(250, 45);
            btnStudy.TabIndex = 7;
            btnStudy.Text = "DERS ÇALIŞ(İşkence zamanı)";
            btnStudy.UseVisualStyleBackColor = false;
            btnStudy.Click += btnStudy_Click;
            // 
            // btnSleep
            // 
            btnSleep.BackColor = Color.FromArgb(90, 70, 160);
            btnSleep.FlatStyle = FlatStyle.Flat;
            btnSleep.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSleep.ForeColor = Color.White;
            btnSleep.Location = new Point(650, 250);
            btnSleep.Name = "btnSleep";
            btnSleep.Size = new Size(250, 45);
            btnSleep.TabIndex = 8;
            btnSleep.Text = "UYU(Hayattan uzaklaş)";
            btnSleep.UseVisualStyleBackColor = false;
            btnSleep.Click += btnSleep_Click;
            // 
            // btnEat
            // 
            btnEat.BackColor = Color.FromArgb(90, 70, 160);
            btnEat.FlatStyle = FlatStyle.Flat;
            btnEat.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnEat.ForeColor = Color.White;
            btnEat.Location = new Point(650, 320);
            btnEat.Name = "btnEat";
            btnEat.Size = new Size(250, 45);
            btnEat.TabIndex = 9;
            btnEat.Text = "YEMEK YE(Cüzdanına darbe )";
            btnEat.UseVisualStyleBackColor = false;
            btnEat.Click += btnEat_Click;
            // 
            // btnSocialize
            // 
            btnSocialize.BackColor = Color.FromArgb(90, 70, 160);
            btnSocialize.FlatStyle = FlatStyle.Flat;
            btnSocialize.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSocialize.ForeColor = Color.White;
            btnSocialize.Location = new Point(650, 390);
            btnSocialize.Name = "btnSocialize";
            btnSocialize.Size = new Size(250, 45);
            btnSocialize.TabIndex = 10;
            btnSocialize.Text = "SOSYALLEŞ(Yaşam kontrolü)";
            btnSocialize.UseVisualStyleBackColor = false;
            btnSocialize.Click += btnSocialize_Click;
            // 
            // btnNextDay
            // 
            btnNextDay.BackColor = Color.FromArgb(90, 70, 160);
            btnNextDay.FlatStyle = FlatStyle.Flat;
            btnNextDay.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnNextDay.ForeColor = Color.White;
            btnNextDay.Location = new Point(650, 460);
            btnNextDay.Name = "btnNextDay";
            btnNextDay.Size = new Size(250, 84);
            btnNextDay.TabIndex = 11;
            btnNextDay.Text = "GÜNÜ İLERLET(Kötü günler geride kaldı,\r\n sırada daha kötü günler var)\r\n";
            btnNextDay.UseVisualStyleBackColor = false;
            btnNextDay.Click += btnNextDay_Click;
            // 
            // GameForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 40);
            ClientSize = new Size(1084, 661);
            Controls.Add(btnNextDay);
            Controls.Add(btnSocialize);
            Controls.Add(btnEat);
            Controls.Add(btnSleep);
            Controls.Add(btnStudy);
            Controls.Add(lblMoney);
            Controls.Add(lblHealth);
            Controls.Add(lblStress);
            Controls.Add(lblHappiness);
            Controls.Add(lblEnergy);
            Controls.Add(lblStudentInfo);
            Controls.Add(lblWelcome);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "GameForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Survival - Oyun";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Label lblStudentInfo;
        private Label lblEnergy;
        private Label lblHappiness;
        private Label lblStress;
        private Label lblHealth;
        private Label lblMoney;
        private Button btnStudy;
        private Button btnSleep;
        private Button btnEat;
        private Button btnSocialize;
        private Button btnNextDay;
    }
}