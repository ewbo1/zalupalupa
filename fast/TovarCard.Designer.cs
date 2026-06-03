namespace fast
{
    partial class TovarCard
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelSkidka = new System.Windows.Forms.Panel();
            this.labelSkidka = new System.Windows.Forms.Label();
            this.pictureBoxImage = new System.Windows.Forms.PictureBox();
            this.labelName = new System.Windows.Forms.Label();
            this.labelArt = new System.Windows.Forms.Label();
            this.labelCount = new System.Windows.Forms.Label();
            this.labelDesc = new System.Windows.Forms.Label();
            this.panelSkidka.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxImage)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSkidka
            // 
            this.panelSkidka.Controls.Add(this.labelSkidka);
            this.panelSkidka.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelSkidka.Location = new System.Drawing.Point(398, 0);
            this.panelSkidka.Name = "panelSkidka";
            this.panelSkidka.Size = new System.Drawing.Size(100, 223);
            this.panelSkidka.TabIndex = 0;
            // 
            // labelSkidka
            // 
            this.labelSkidka.AutoSize = true;
            this.labelSkidka.Location = new System.Drawing.Point(11, 6);
            this.labelSkidka.Name = "labelSkidka";
            this.labelSkidka.Size = new System.Drawing.Size(44, 13);
            this.labelSkidka.TabIndex = 0;
            this.labelSkidka.Text = "Скидка";
            // 
            // pictureBoxImage
            // 
            this.pictureBoxImage.Dock = System.Windows.Forms.DockStyle.Left;
            this.pictureBoxImage.Location = new System.Drawing.Point(0, 0);
            this.pictureBoxImage.Name = "pictureBoxImage";
            this.pictureBoxImage.Size = new System.Drawing.Size(100, 223);
            this.pictureBoxImage.TabIndex = 1;
            this.pictureBoxImage.TabStop = false;
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(106, 6);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(57, 13);
            this.labelName.TabIndex = 1;
            this.labelName.Text = "Название";
            // 
            // labelArt
            // 
            this.labelArt.AutoSize = true;
            this.labelArt.Location = new System.Drawing.Point(106, 30);
            this.labelArt.Name = "labelArt";
            this.labelArt.Size = new System.Drawing.Size(48, 13);
            this.labelArt.TabIndex = 2;
            this.labelArt.Text = "Артикул";
            // 
            // labelCount
            // 
            this.labelCount.AutoSize = true;
            this.labelCount.Location = new System.Drawing.Point(106, 58);
            this.labelCount.Name = "labelCount";
            this.labelCount.Size = new System.Drawing.Size(33, 13);
            this.labelCount.TabIndex = 3;
            this.labelCount.Text = "Цена";
            // 
            // labelDesc
            // 
            this.labelDesc.AutoSize = true;
            this.labelDesc.Location = new System.Drawing.Point(106, 82);
            this.labelDesc.Name = "labelDesc";
            this.labelDesc.Size = new System.Drawing.Size(57, 13);
            this.labelDesc.TabIndex = 4;
            this.labelDesc.Text = "Описание";
            // 
            // TovarCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.labelDesc);
            this.Controls.Add(this.labelCount);
            this.Controls.Add(this.labelArt);
            this.Controls.Add(this.labelName);
            this.Controls.Add(this.pictureBoxImage);
            this.Controls.Add(this.panelSkidka);
            this.Name = "TovarCard";
            this.Size = new System.Drawing.Size(498, 223);
            this.Load += new System.EventHandler(this.TovarCard_Load);
            this.panelSkidka.ResumeLayout(false);
            this.panelSkidka.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelSkidka;
        private System.Windows.Forms.Label labelSkidka;
        private System.Windows.Forms.PictureBox pictureBoxImage;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label labelArt;
        private System.Windows.Forms.Label labelCount;
        private System.Windows.Forms.Label labelDesc;
    }
}
