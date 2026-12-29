
using System;
using System.Windows.Forms;

namespace ogrenci_simulator_2
{
    public partial class GameForm : Form
    {
        private Student student = null!;
        private int day = 1;
        private Random random = new Random();

        private int lastStudyMessage = -1;
        private int lastEatMessage = -1;
        private int lastSleepMessage = -1;
        private int lastSocialMessage = -1;
        private int lastDayMessage = -1;

        private string[] studyMessages =
        {
            "Ders çalıştın. Beynin istifa dilekçesi verdi. 💀",
            "Hocanın slaytlarını okudun. Slaytlar seni okudu mu bilinmiyor.",
            "3 saat çalıştın, öğrendiğin tek şey kahvenin tadı oldu. ☕",
            "Bir konu bitti, arkasından 17 yeni konu çıktı. Tebrikler!",
            "Sınava hazırlandın. Sınavın bundan haberi yok.",
            "Notlarını düzenledin. Artık düzenli bir şekilde hiçbir şey bilmiyorsun.",
            "Kitabı açtın. Kitap da sana boş boş baktı.",
            "Çalışma masasına oturdun. Motivasyonun evden kaçtı.",
            "Bir soru çözdün. Soru senden intikam almaya yemin etti.",
            "Bugün akademik olarak biraz daha yoruldun. 🎓"
        };

        private string[] eatMessages =
        {
            "Karnın doydu, cüzdanın senden ayrılmak istiyor. 🍔",
            "Kantinde yemek yedin. Fiyatları görünce iştahın kaçtı.",
            "Bir tost aldın. Artık finansal olarak tost seviyesindesin.",
            "Yemek güzeldi ama banka hesabın ağlıyor. 😭",
            "Bugün lüks yaşadın: Çorbana ekmek banabildin.",
            "Karnın doydu. Ay sonuna kadar hayatta kalabilecek misin?",
            "Yemek yedin. Garson seni öğrenci olduğun için teselli etti.",
            "Bir öğün daha atlattın. Ekonomik krizle aranda kişisel bir bağ oluştu.",
            "Patates kızartması söyledin. Kredi notun düştü.",
            "Miden mutlu, banka hesabın cenaze töreninde. 💀"
        };

        private string[] sleepMessages =
        {
            "Uyudun. Sorunların da seninle uyumadı.",
            "8 saat uyudun ama hâlâ yorgunsun. Üniversite etkisi.",
            "Alarmı kapattın. Geleceğini de kapatmış olabilirsin.",
            "Rüyanda mezun olduğunu gördün. Uyandın, gerçekler başladı.",
            "Güzel bir uyku. Keşke sorumluluklar da uyusa.",
            "Biraz dinlendin. Hayata karşı yeniden %2 hazırsın.",
            "Yatağın seni bırakmak istemiyor. Haklı olabilir.",
            "Uyudun ve hiçbir şey çözülmedi. Ama en azından dinlendin."
        };

        private string[] socialMessages =
        {
            "Arkadaşlarınla buluştun. Dedikodular akademik başarıdan daha hızlı yayıldı.",
            "Sosyalleştin. Artık 3 kişinin daha sınav stresini biliyorsun.",
            "Bir kahve içtin. Kahve senden daha pahalı çıktı.",
            "Arkadaşlarınla güldün. Cüzdanın bu şakaya gülmedi.",
            "Biraz sohbet ettin. Konu yine sınavlara geldi. Kaçış yok.",
            "Yeni arkadaş edindin. Artık birlikte ağlayabileceğin biri var.",
            "Dışarı çıktın. Eve dönünce yapılacak ödevleri hatırladın.",
            "Sosyalleşmek güzeldi. Şimdi hepinizin yetişmeyen ödevleri var."
        };

        private string[] dayMessages =
        {
            "Bir gün daha geçti. Mezuniyet hâlâ bir hayal. 😂",
            "Yeni gün, yeni dert, aynı öğrenci.",
            "Üniversite seni değil, sabrını geliştiriyor.",
            "Bugün de hayatta kalmayı başardın. Büyük başarı!",
            "Takvim ilerliyor ama ödevler azalmıyor. 💀"
        };

        public GameForm()
        {
            InitializeComponent();
        }

        public GameForm(Student student)
        {
            InitializeComponent();
            this.student = student;
            UpdateScreen();
        }

        private string GetRandomMessage(string[] messages, ref int lastIndex)
        {
            int newIndex;

            do
            {
                newIndex = random.Next(messages.Length);
            }
            while (messages.Length > 1 && newIndex == lastIndex);

            lastIndex = newIndex;
            return messages[newIndex];
        }

        private void SaveCurrentStudent()
        {
            StudentStorage.UpdateStudent(student);
        }

        private void UpdateScreen()
        {
            lblWelcome.Text = "ÜNİVERSİTE HAYATINA HOŞ GELDİN! - " + day + ". GÜN";
            lblStudentInfo.Text = student.Name + " | " + student.University;

            lblEnergy.Text = "Enerji: " + student.Energy;
            lblHappiness.Text = "Mutluluk: " + student.Happiness;
            lblStress.Text = "Stres: " + student.Stress;
            lblHealth.Text = "Sağlık: " + student.Health;
            lblMoney.Text = "Para: " + student.Money + " TL";
        }

        private void btnStudy_Click(object sender, EventArgs e)
        {
            student.Energy = Math.Max(0, student.Energy - 20);
            student.Stress = Math.Min(100, student.Stress + 15);

            SaveCurrentStudent();
            MessageBox.Show(GetRandomMessage(studyMessages, ref lastStudyMessage));
            UpdateScreen();
        }

        private void btnSleep_Click(object sender, EventArgs e)
        {
            student.Energy = Math.Min(100, student.Energy + 30);
            student.Stress = Math.Max(0, student.Stress - 10);

            SaveCurrentStudent();
            MessageBox.Show(GetRandomMessage(sleepMessages, ref lastSleepMessage));
            UpdateScreen();
        }

        private void btnEat_Click(object sender, EventArgs e)
        {
            if (student.Money < 50)
            {
                MessageBox.Show("Paran yetmiyor! Açlıkla mücadele başlasın. 💀");
                return;
            }

            student.Money -= 50;
            student.Energy = Math.Min(100, student.Energy + 15);
            student.Happiness = Math.Min(100, student.Happiness + 5);

            SaveCurrentStudent();
            MessageBox.Show(GetRandomMessage(eatMessages, ref lastEatMessage));
            UpdateScreen();
        }

        private void btnSocialize_Click(object sender, EventArgs e)
        {
            student.Happiness = Math.Min(100, student.Happiness + 20);
            student.Money = Math.Max(0, student.Money - 30);
            student.Energy = Math.Max(0, student.Energy - 10);

            SaveCurrentStudent();
            MessageBox.Show(GetRandomMessage(socialMessages, ref lastSocialMessage));
            UpdateScreen();
        }

        private void FinishGame()
        {
            SaveCurrentStudent();

            string endingTitle;
            string endingMessage;

            if (student.Happiness >= 70 &&
                student.Energy >= 40 &&
                student.Stress <= 50 &&
                student.Money >= 100 &&
                student.Health >= 50)
            {
                endingTitle = "🎓 EFSANEVİ MEZUNİYET!";
                endingMessage =
                    "Tebrikler " + student.Name + "!\n\n" +
                    "Üniversite hayatını başarıyla atlattın.\n" +
                    "Diplomanı aldın, psikoloğunla vedalaştın.\n" +
                    "Ailen seninle gurur duyuyor!\n\n" +
                    "SONUÇ: ÜNİVERSİTENİN EFSANESİ 🏆";
            }
            else if (student.Health >= 40 &&
                     student.Happiness >= 30 &&
                     student.Stress < 90)
            {
                endingTitle = "😎 KIL PAYI KURTULUŞ!";
                endingMessage =
                    "Başardın " + student.Name + "!\n\n" +
                    "Biraz yıprandın, biraz ağladın.\n" +
                    "Cüzdanın hâlâ toparlanamadı.\n" +
                    "Ama en azından hayattasın!\n\n" +
                    "SONUÇ: ÜNİVERSİTE SAVAŞÇISI";
            }
            else
            {
                endingTitle = "💀 AKADEMİK ÇÖKÜŞ!";
                endingMessage =
                    "Maalesef " + student.Name + "...\n\n" +
                    "Üniversite seni biraz fazla yordu.\n" +
                    "Kitaplar kazandı, sen kaybettin.\n" +
                    "Biraz dinlenip tekrar denemelisin.\n\n" +
                    "SONUÇ: ÜNİVERSİTE TARAFINDAN YENİLDİN.";
            }

            MessageBox.Show(
                endingMessage,
                endingTitle,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            this.Close();
        }

        private void btnNextDay_Click(object sender, EventArgs e)
        {
            if (day >= 5)
            {
                FinishGame();
                return;
            }

            day++;

            student.Energy = Math.Max(0, student.Energy - 10);
            student.Stress = Math.Min(100, student.Stress + 5);

            if (student.Stress >= 70)
                student.Health = Math.Max(0, student.Health - 10);

            if (student.Energy == 0)
                student.Health = Math.Max(0, student.Health - 5);

            if (day == 3)
            {
                student.Stress = Math.Min(100, student.Stress + 15);

                MessageBox.Show(
                    "🚨 SÜRPRİZ SINAV!\n\n" +
                    "Hoca: Arkadaşlar, küçük bir sınav yapacağız.\n" +
                    "Sen: Hocam küçük dediğiniz kaç soru?\n" +
                    "Hoca: 40.\n\n" +
                    "Psikoloğun aranıyor..."
                );
            }
            else
            {
                MessageBox.Show(
                    GetRandomMessage(dayMessages, ref lastDayMessage)
                );
            }

            SaveCurrentStudent();
            UpdateScreen();
        }
    }
}
