
using System;
using System.Windows.Forms;

namespace ogrenci_simulator_2
{
    public partial class NewGameForm : Form
    {
        public NewGameForm()
        {
            InitializeComponent();
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentName.Text))
            {
                MessageBox.Show("Öğrenci adını girmeyi unuttun!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUniversity.Text))
            {
                MessageBox.Show("Üniversite adını girmelisin!");
                return;
            }

            if (cmbDepartment.SelectedIndex == -1)
            {
                MessageBox.Show("Bir bölüm seçmelisin!");
                return;
            }

            if (cmbGrade.SelectedIndex == -1)
            {
                MessageBox.Show("Kaçıncı sınıfta olduğunu seçmelisin!");
                return;
            }

            Student student = new Student(
                txtStudentName.Text,
                txtUniversity.Text,
                cmbDepartment.Text,
                cmbGrade.Text
            );

            // Öğrenciyi kayıt dosyasına ekle
            StudentStorage.AddStudent(student);

            MessageBox.Show("Öğrenci başarıyla kaydedildi! 🎓");

            GameForm game = new GameForm(student);

            this.Hide();
            game.ShowDialog();
            this.Close();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
        }

        private void txtStudentName_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
