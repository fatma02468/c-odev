
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ogrenci_simulator_2
{
    public class StudentListForm : Form
    {
        private ListBox lstStudents;
        private Label lblDetails;
        private Button btnDelete;
        private Button btnClose;

        private List<Student> students = new List<Student>();

        public StudentListForm()
        {
            Text = "Kayıtlı Öğrenciler";
            Size = new Size(600, 430);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(242, 238, 250);

            Label lblTitle = new Label();
            lblTitle.Text = "KAYITLI ÖĞRENCİLER";
            lblTitle.Font = new Font("Arial", 17, FontStyle.Bold);
            lblTitle.Location = new Point(25, 20);
            lblTitle.Size = new Size(520, 35);
            Controls.Add(lblTitle);

            lstStudents = new ListBox();
            lstStudents.Location = new Point(25, 75);
            lstStudents.Size = new Size(245, 245);
            lstStudents.Font = new Font("Arial", 11);
            lstStudents.SelectedIndexChanged += lstStudents_SelectedIndexChanged;
            Controls.Add(lstStudents);

            lblDetails = new Label();
            lblDetails.Text = "Profilini görmek için bir öğrenci seç.";
            lblDetails.Location = new Point(295, 75);
            lblDetails.Size = new Size(260, 220);
            lblDetails.Font = new Font("Arial", 11);
            Controls.Add(lblDetails);

            btnDelete = new Button();
            btnDelete.Text = "SEÇİLİ ÖĞRENCİYİ SİL";
            btnDelete.Location = new Point(295, 300);
            btnDelete.Size = new Size(180, 40);
            btnDelete.Click += btnDelete_Click;
            Controls.Add(btnDelete);

            btnClose = new Button();
            btnClose.Text = "KAPAT";
            btnClose.Location = new Point(25, 340);
            btnClose.Size = new Size(120, 35);
            btnClose.Click += (s, e) => Close();
            Controls.Add(btnClose);

            LoadStudentList();
        }

        private void LoadStudentList()
        {
            students = StudentStorage.LoadStudents();

            lstStudents.Items.Clear();

            foreach (Student student in students)
            {
                lstStudents.Items.Add(student.Name);
            }

            lblDetails.Text = students.Count == 0
                ? "Henüz kayıtlı öğrenci yok."
                : "Profilini görmek için bir öğrenci seç.";
        }

        private void lstStudents_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = lstStudents.SelectedIndex;

            if (index < 0 || index >= students.Count)
                return;

            Student student = students[index];

            lblDetails.Text =
                "ÖĞRENCİ PROFİLİ\n\n" +
                "Ad: " + student.Name + "\n" +
                "Üniversite: " + student.University + "\n" +
                "Bölüm: " + student.Department + "\n" +
                "Sınıf: " + student.Grade + "\n\n" +
                "Enerji: " + student.Energy + "\n" +
                "Mutluluk: " + student.Happiness + "\n" +
                "Stres: " + student.Stress + "\n" +
                "Sağlık: " + student.Health + "\n" +
                "Para: " + student.Money + " TL";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int index = lstStudents.SelectedIndex;

            if (index < 0 || index >= students.Count)
            {
                MessageBox.Show("Önce silmek istediğin öğrenciyi seç!");
                return;
            }

            Student selectedStudent = students[index];

            DialogResult answer = MessageBox.Show(
                selectedStudent.Name + " adlı öğrenciyi silmek istediğine emin misin?",
                "Öğrenci Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (answer == DialogResult.Yes)
            {
                StudentStorage.DeleteStudent(selectedStudent);

                MessageBox.Show("Öğrenci başarıyla silindi.");
                LoadStudentList();
            }
        }
    }
}
