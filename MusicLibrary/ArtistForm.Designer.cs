namespace MusicLibrary.UI
{
    partial class ArtistForm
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
            txtGenres = new TextBox();
            txtFollowers = new TextBox();
            txtName = new TextBox();
            btnCancel = new Button();
            btnSave = new Button();
            txtArtistId = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtPopularity = new TextBox();
            SuspendLayout();
            // 
            // txtGenres
            // 
            txtGenres.Font = new Font("Segoe UI", 13F);
            txtGenres.Location = new Point(237, 246);
            txtGenres.Multiline = true;
            txtGenres.Name = "txtGenres";
            txtGenres.Size = new Size(220, 36);
            txtGenres.TabIndex = 34;
            // 
            // txtFollowers
            // 
            txtFollowers.Font = new Font("Segoe UI", 13F);
            txtFollowers.Location = new Point(237, 195);
            txtFollowers.Name = "txtFollowers";
            txtFollowers.Size = new Size(220, 36);
            txtFollowers.TabIndex = 35;
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 13F);
            txtName.Location = new Point(237, 101);
            txtName.Name = "txtName";
            txtName.Size = new Size(220, 36);
            txtName.TabIndex = 36;
            // 
            // btnCancel
            // 
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(355, 304);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 30);
            btnCancel.TabIndex = 37;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(237, 304);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 30);
            btnSave.TabIndex = 38;
            btnSave.Text = "Зберегти";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // txtArtistId
            // 
            txtArtistId.Font = new Font("Segoe UI", 13F);
            txtArtistId.Location = new Point(237, 55);
            txtArtistId.Name = "txtArtistId";
            txtArtistId.Size = new Size(220, 36);
            txtArtistId.TabIndex = 39;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13F);
            label5.Location = new Point(29, 246);
            label5.Name = "label5";
            label5.Size = new Size(82, 30);
            label5.TabIndex = 41;
            label5.Text = "Жанри";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13F);
            label4.Location = new Point(29, 198);
            label4.Name = "label4";
            label4.Size = new Size(132, 30);
            label4.TabIndex = 42;
            label4.Text = "Підписники";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13F);
            label3.Location = new Point(29, 151);
            label3.Name = "label3";
            label3.Size = new Size(150, 30);
            label3.TabIndex = 43;
            label3.Text = "Популярність";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F);
            label2.Location = new Point(29, 107);
            label2.Name = "label2";
            label2.Size = new Size(50, 30);
            label2.TabIndex = 44;
            label2.Text = "Ім'я";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13F);
            label1.Location = new Point(29, 61);
            label1.Name = "label1";
            label1.Size = new Size(149, 30);
            label1.TabIndex = 45;
            label1.Text = "ID виконавця";
            // 
            // txtPopularity
            // 
            txtPopularity.Font = new Font("Segoe UI", 13F);
            txtPopularity.Location = new Point(237, 151);
            txtPopularity.Name = "txtPopularity";
            txtPopularity.Size = new Size(220, 36);
            txtPopularity.TabIndex = 46;
            // 
            // ArtistForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 373);
            Controls.Add(txtPopularity);
            Controls.Add(txtGenres);
            Controls.Add(txtFollowers);
            Controls.Add(txtName);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtArtistId);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ArtistForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Дані виконавця";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtGenres;
        private TextBox txtFollowers;
        private TextBox txtName;
        private Button btnCancel;
        private Button btnSave;
        private TextBox txtArtistId;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtPopularity;
    }
}