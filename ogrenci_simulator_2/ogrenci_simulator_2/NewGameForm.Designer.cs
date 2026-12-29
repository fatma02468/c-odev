namespace ogrenci_simulator_2
{
    partial class NewGameForm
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
            lblTitle = new Label();
            txtStudentName = new TextBox();
            txtUniversity = new TextBox();
            cmbGrade = new ComboBox();
            btnStartGame = new Button();
            cmbDepartment = new ComboBox();
            lblStudentName = new Label();
            lblUniversity = new Label();
            lblDepartment = new Label();
            lblGrade = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(349, 116);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(392, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "YENİ ÖĞRENCİ OLUŞTUR";
            lblTitle.Click += lblTitle_Click;
            // 
            // txtStudentName
            // 
            txtStudentName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtStudentName.Location = new Point(400, 245);
            txtStudentName.Name = "txtStudentName";
            txtStudentName.Size = new Size(300, 27);
            txtStudentName.TabIndex = 1;
            txtStudentName.TextChanged += txtStudentName_TextChanged;
            // 
            // txtUniversity
            // 
            txtUniversity.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtUniversity.Location = new Point(400, 325);
            txtUniversity.Name = "txtUniversity";
            txtUniversity.Size = new Size(300, 27);
            txtUniversity.TabIndex = 2;
            // 
            // cmbGrade
            // 
            cmbGrade.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGrade.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            cmbGrade.FormattingEnabled = true;
            cmbGrade.Items.AddRange(new object[] { "Hazırlık", "1. Sınıf", "2. Sınıf", "3. Sınıf", "4. Sınıf" });
            cmbGrade.Location = new Point(400, 485);
            cmbGrade.Name = "cmbGrade";
            cmbGrade.Size = new Size(300, 28);
            cmbGrade.TabIndex = 4;
            // 
            // btnStartGame
            // 
            btnStartGame.BackColor = Color.FromArgb(90, 70, 160);
            btnStartGame.FlatStyle = FlatStyle.Flat;
            btnStartGame.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnStartGame.ForeColor = Color.White;
            btnStartGame.Location = new Point(60, 549);
            btnStartGame.Name = "btnStartGame";
            btnStartGame.Size = new Size(961, 50);
            btnStartGame.TabIndex = 5;
            btnStartGame.Text = "ÜNİVERSİTEYE BAŞLA !";
            btnStartGame.UseVisualStyleBackColor = false;
            btnStartGame.Click += btnStartGame_Click;
            // 
            // cmbDepartment
            // 
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            cmbDepartment.FormattingEnabled = true;
            cmbDepartment.Items.AddRange(new object[] { "Yönetim Bilişim Sistemleri", "Gastronomi", "Rekreasyon Yönetimi", "Turizm İşletmeciliği" });
            cmbDepartment.Location = new Point(400, 405);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(300, 28);
            cmbDepartment.TabIndex = 6;
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.BackColor = Color.Transparent;
            lblStudentName.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblStudentName.ForeColor = Color.White;
            lblStudentName.Location = new Point(400, 222);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(91, 20);
            lblStudentName.TabIndex = 7;
            lblStudentName.Text = "Öğrenci Adı";
            // 
            // lblUniversity
            // 
            lblUniversity.AutoSize = true;
            lblUniversity.BackColor = Color.Transparent;
            lblUniversity.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblUniversity.ForeColor = Color.White;
            lblUniversity.Location = new Point(400, 302);
            lblUniversity.Name = "lblUniversity";
            lblUniversity.Size = new Size(80, 20);
            lblUniversity.TabIndex = 8;
            lblUniversity.Text = "Üniversite";
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.BackColor = Color.Transparent;
            lblDepartment.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblDepartment.ForeColor = Color.White;
            lblDepartment.Location = new Point(400, 382);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(55, 20);
            lblDepartment.TabIndex = 9;
            lblDepartment.Text = "Bölüm";
            // 
            // lblGrade
            // 
            lblGrade.AutoSize = true;
            lblGrade.BackColor = Color.Transparent;
            lblGrade.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblGrade.ForeColor = Color.White;
            lblGrade.Location = new Point(400, 462);
            lblGrade.Name = "lblGrade";
            lblGrade.Size = new Size(40, 20);
            lblGrade.TabIndex = 10;
            lblGrade.Text = "Sınıf";
            // 
            // NewGameForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 40);
            ClientSize = new Size(1084, 661);
            Controls.Add(lblGrade);
            Controls.Add(lblDepartment);
            Controls.Add(lblUniversity);
            Controls.Add(lblStudentName);
            Controls.Add(cmbDepartment);
            Controls.Add(btnStartGame);
            Controls.Add(cmbGrade);
            Controls.Add(txtUniversity);
            Controls.Add(txtStudentName);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "NewGameForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yeni Öğrenci Oluştur";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private TextBox txtStudentName;
        private TextBox txtUniversity;
        private ComboBox cmbGrade;
        private Button btnStartGame;
        private ComboBox cmbDepartment;
        private Label lblStudentName;
        private Label lblUniversity;
        private Label lblDepartment;
        private Label lblGrade;
    }
}