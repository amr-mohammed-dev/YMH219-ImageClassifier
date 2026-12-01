namespace YMH219_ImageClassifier
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox picBox;
        private System.Windows.Forms.Button btnTrainModel;
        private System.Windows.Forms.Button btnSelectImage;
        private System.Windows.Forms.Label lblPrediction;
        private System.Windows.Forms.Label lblConfidence;
        private System.Windows.Forms.ListBox lstAllScores;
        private System.Windows.Forms.Label lblScoresTitle;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ProgressBar progressBar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.picBox = new System.Windows.Forms.PictureBox();
            this.btnTrainModel = new System.Windows.Forms.Button();
            this.btnSelectImage = new System.Windows.Forms.Button();
            this.lblPrediction = new System.Windows.Forms.Label();
            this.lblConfidence = new System.Windows.Forms.Label();
            this.lstAllScores = new System.Windows.Forms.ListBox();
            this.lblScoresTitle = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            ((System.ComponentModel.ISupportInitialize)(this.picBox)).BeginInit();
            this.SuspendLayout();

            // picBox
            this.picBox.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.picBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picBox.Location = new System.Drawing.Point(20, 20);
            this.picBox.Name = "picBox";
            this.picBox.Size = new System.Drawing.Size(480, 420);
            this.picBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBox.TabStop = false;

            // btnTrainModel
            this.btnTrainModel.BackColor = System.Drawing.Color.DarkOrange;
            this.btnTrainModel.ForeColor = System.Drawing.Color.White;
            this.btnTrainModel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTrainModel.Location = new System.Drawing.Point(520, 20);
            this.btnTrainModel.Size = new System.Drawing.Size(260, 45);
            this.btnTrainModel.Text = "1. Veri Seti Seç ve Modeli Eğit";
            this.btnTrainModel.UseVisualStyleBackColor = false;
            this.btnTrainModel.Click += new System.EventHandler(this.btnTrainModel_Click);

            // btnSelectImage
            this.btnSelectImage.BackColor = System.Drawing.Color.SeaGreen;
            this.btnSelectImage.ForeColor = System.Drawing.Color.White;
            this.btnSelectImage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSelectImage.Location = new System.Drawing.Point(520, 75);
            this.btnSelectImage.Size = new System.Drawing.Size(260, 45);
            this.btnSelectImage.Text = "2. Görüntü Seç ve Sınıflandır";
            this.btnSelectImage.UseVisualStyleBackColor = false;
            this.btnSelectImage.Click += new System.EventHandler(this.btnSelectImage_Click);

            // lblPrediction
            this.lblPrediction.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPrediction.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblPrediction.Location = new System.Drawing.Point(520, 140);
            this.lblPrediction.Size = new System.Drawing.Size(260, 30);
            this.lblPrediction.Text = "Tahmin: -";

            // lblConfidence
            this.lblConfidence.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblConfidence.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblConfidence.Location = new System.Drawing.Point(520, 175);
            this.lblConfidence.Size = new System.Drawing.Size(260, 30);
            this.lblConfidence.Text = "Güven Skoru: -";

            // lblScoresTitle
            this.lblScoresTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblScoresTitle.Location = new System.Drawing.Point(520, 220);
            this.lblScoresTitle.Size = new System.Drawing.Size(260, 22);
            this.lblScoresTitle.Text = "Tüm Sınıfların Olasılık Dağılımı:";

            // lstAllScores
            this.lstAllScores.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstAllScores.Location = new System.Drawing.Point(520, 245);
            this.lstAllScores.Size = new System.Drawing.Size(260, 195);

            // progressBar
            this.progressBar.Location = new System.Drawing.Point(20, 452);
            this.progressBar.Size = new System.Drawing.Size(760, 18);
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBar.Visible = false;

            // lblStatus
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatus.Location = new System.Drawing.Point(20, 478);
            this.lblStatus.Size = new System.Drawing.Size(760, 25);
            this.lblStatus.Text = "Durum: Hazır.";

            // Form1
            this.ClientSize = new System.Drawing.Size(800, 515);
            this.Controls.Add(this.picBox);
            this.Controls.Add(this.btnTrainModel);
            this.Controls.Add(this.btnSelectImage);
            this.Controls.Add(this.lblPrediction);
            this.Controls.Add(this.lblConfidence);
            this.Controls.Add(this.lblScoresTitle);
            this.Controls.Add(this.lstAllScores);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.lblStatus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH 219 - ML.NET ile Görüntü Sınıflandırma";
            ((System.ComponentModel.ISupportInitialize)(this.picBox)).EndInit();
            this.ResumeLayout(false);
        }
    }
}