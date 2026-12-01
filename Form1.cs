using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace YMH219_ImageClassifier
{
    public partial class Form1 : Form
    {
        private readonly ImageClassifierService _classifierService;

        public Form1()
        {
            InitializeComponent();
            _classifierService = new ImageClassifierService();

            if (_classifierService.IsModelLoaded)
            {
                lblStatus.Text = "Durum: Eğitilmiş model yüklendi. Görüntü seçip tahmin yapabilirsiniz.";
            }
            else
            {
                lblStatus.Text = "Durum: Henüz eğitilmiş model yok. Lütfen önce veri seti seçip modeli eğitin.";
            }
        }

        private async void btnTrainModel_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "İçinde kategori klasörlerinin bulunduğu ana Dataset klasörünü seçin";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    string selectedFolder = fbd.SelectedPath;

                    btnTrainModel.Enabled = false;
                    btnSelectImage.Enabled = false;
                    progressBar.Visible = true;
                    lblStatus.Text = "Durum: Model eğitiliyor, lütfen bekleyin (CPU)...";

                    try
                    {
                        await Task.Run(() => _classifierService.TrainAndSaveModel(selectedFolder));

                        lblStatus.Text = "Durum: Model eğitimi başarıyla tamamlandı ve kaydedildi!";
                        MessageBox.Show("Model eğitimi tamamlandı! Artık görüntü seçerek sınıflandırma yapabilirsiniz.",
                            "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        lblStatus.Text = "Durum: Eğitim sırasında hata oluştu.";
                        MessageBox.Show("Model eğitilirken hata oluştu:\n" + ex.Message,
                            "Eğitim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        progressBar.Visible = false;
                        btnTrainModel.Enabled = true;
                        btnSelectImage.Enabled = true;
                    }
                }
            }
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            if (!_classifierService.IsModelLoaded)
            {
                MessageBox.Show("Önce modeli eğitmeniz gerekmektedir!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                ofd.Title = "Sınıflandırılacak Görüntüyü Seçin";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Resmi PictureBox'ta göster
                        var oldImg = picBox.Image;
                        using (var temp = Image.FromFile(ofd.FileName))
                        {
                            picBox.Image = new Bitmap(temp);
                        }
                        oldImg?.Dispose();

                        // ML.NET ile tahmin yap
                        var result = _classifierService.Predict(ofd.FileName);

                        lblPrediction.Text = $"Tahmin: {result.PredictedCategory}";
                        lblConfidence.Text = $"Güven Skoru: %{result.Confidence:F2}";

                        lstAllScores.Items.Clear();
                        foreach (var item in result.AllScores)
                        {
                            lstAllScores.Items.Add($"{item.Key}: %{item.Value:F2}");
                        }

                        lblStatus.Text = $"Durum: '{Path.GetFileName(ofd.FileName)}' başarıyla sınıflandırıldı.";
                    }
                    catch (Exception ex)
                    {
                        lblStatus.Text = "Durum: Görüntü işlenirken hata oluştu.";
                        MessageBox.Show("Tahmin sırasında hata oluştu:\n" + ex.Message,
                            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}