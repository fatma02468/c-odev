
using System;
using System.Windows.Forms;

namespace ogrenci_simulator_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            NewGameForm yeniOyun = new NewGameForm();
            yeniOyun.ShowDialog();
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            StudentListForm liste = new StudentListForm();
            liste.ShowDialog();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            StudentListForm liste = new StudentListForm();
            liste.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Oyundan çıkmak istediğine emin misin?",
                "Çıkış",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (answer == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // Tasarım dosyasındaki eski buton bağlantısı için
        private void button1_Click(object sender, EventArgs e)
        {
            StudentListForm liste = new StudentListForm();
            liste.ShowDialog();
        }
    }
}
