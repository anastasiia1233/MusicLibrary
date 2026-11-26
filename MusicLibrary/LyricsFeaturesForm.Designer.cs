namespace MusicLibrary.UI
{
    partial class LyricsFeaturesForm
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
            cmbTrack = new ComboBox();
            txtMeanSyllablesWord = new TextBox();
            txtVocabularyWealth = new TextBox();
            txtSentenceSimilarity = new TextBox();
            txtNWords = new TextBox();
            txtNSentences = new TextBox();
            txtMeanWordsSentence = new TextBox();
            btnCancel = new Button();
            btnSave = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            SuspendLayout();
            // 
            // cmbTrack
            // 
            cmbTrack.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTrack.Font = new Font("Segoe UI", 10F);
            cmbTrack.FormattingEnabled = true;
            cmbTrack.Location = new Point(278, 12);
            cmbTrack.Name = "cmbTrack";
            cmbTrack.Size = new Size(188, 31);
            cmbTrack.TabIndex = 0;
            // 
            // txtMeanSyllablesWord
            // 
            txtMeanSyllablesWord.Font = new Font("Segoe UI", 10F);
            txtMeanSyllablesWord.Location = new Point(278, 54);
            txtMeanSyllablesWord.Name = "txtMeanSyllablesWord";
            txtMeanSyllablesWord.Size = new Size(182, 30);
            txtMeanSyllablesWord.TabIndex = 1;
            // 
            // txtVocabularyWealth
            // 
            txtVocabularyWealth.Font = new Font("Segoe UI", 10F);
            txtVocabularyWealth.Location = new Point(278, 237);
            txtVocabularyWealth.Name = "txtVocabularyWealth";
            txtVocabularyWealth.Size = new Size(182, 30);
            txtVocabularyWealth.TabIndex = 2;
            // 
            // txtSentenceSimilarity
            // 
            txtSentenceSimilarity.Font = new Font("Segoe UI", 10F);
            txtSentenceSimilarity.Location = new Point(278, 201);
            txtSentenceSimilarity.Name = "txtSentenceSimilarity";
            txtSentenceSimilarity.Size = new Size(182, 30);
            txtSentenceSimilarity.TabIndex = 3;
            // 
            // txtNWords
            // 
            txtNWords.Font = new Font("Segoe UI", 10F);
            txtNWords.Location = new Point(278, 162);
            txtNWords.Name = "txtNWords";
            txtNWords.Size = new Size(182, 30);
            txtNWords.TabIndex = 4;
            // 
            // txtNSentences
            // 
            txtNSentences.Font = new Font("Segoe UI", 10F);
            txtNSentences.Location = new Point(278, 126);
            txtNSentences.Name = "txtNSentences";
            txtNSentences.Size = new Size(182, 30);
            txtNSentences.TabIndex = 5;
            // 
            // txtMeanWordsSentence
            // 
            txtMeanWordsSentence.Font = new Font("Segoe UI", 10F);
            txtMeanWordsSentence.Location = new Point(278, 90);
            txtMeanWordsSentence.Name = "txtMeanWordsSentence";
            txtMeanWordsSentence.Size = new Size(182, 30);
            txtMeanWordsSentence.TabIndex = 6;
            // 
            // btnCancel
            // 
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(366, 299);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 30);
            btnCancel.TabIndex = 24;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(248, 299);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 30);
            btnSave.TabIndex = 25;
            btnSave.Text = "Зберегти";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(12, 15);
            label1.Name = "label1";
            label1.Size = new Size(46, 23);
            label1.TabIndex = 26;
            label1.Text = "Трек";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(12, 201);
            label2.Name = "label2";
            label2.Size = new Size(142, 23);
            label2.TabIndex = 27;
            label2.Text = "Схожість речень";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(12, 162);
            label3.Name = "label3";
            label3.Size = new Size(113, 23);
            label3.TabIndex = 28;
            label3.Text = "Кількість слів";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(14, 126);
            label4.Name = "label4";
            label4.Size = new Size(140, 23);
            label4.TabIndex = 29;
            label4.Text = "Кількість речень";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(12, 90);
            label5.Name = "label5";
            label5.Size = new Size(241, 23);
            label5.TabIndex = 30;
            label5.Text = "Середня кількість слів у слові";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.Location = new Point(12, 57);
            label6.Name = "label6";
            label6.Size = new Size(267, 23);
            label6.TabIndex = 31;
            label6.Text = "Середня кількість складів у слові";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F);
            label7.Location = new Point(14, 237);
            label7.Name = "label7";
            label7.Size = new Size(164, 23);
            label7.TabIndex = 32;
            label7.Text = "Багатство словника";
            // 
            // LyricsFeaturesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 353);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtMeanWordsSentence);
            Controls.Add(txtNSentences);
            Controls.Add(txtNWords);
            Controls.Add(txtSentenceSimilarity);
            Controls.Add(txtVocabularyWealth);
            Controls.Add(txtMeanSyllablesWord);
            Controls.Add(cmbTrack);
            Name = "LyricsFeaturesForm";
            Text = "LyricsFeaturesForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbTrack;
        private TextBox txtMeanSyllablesWord;
        private TextBox txtVocabularyWealth;
        private TextBox txtSentenceSimilarity;
        private TextBox txtNWords;
        private TextBox txtNSentences;
        private TextBox txtMeanWordsSentence;
        private Button btnCancel;
        private Button btnSave;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}