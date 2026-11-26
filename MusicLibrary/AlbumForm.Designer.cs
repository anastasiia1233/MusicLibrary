namespace MusicLibrary.UI
{
    partial class AlbumForm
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
            cmbArtist = new ComboBox();
            txtTotalTracks = new TextBox();
            txtReleaseDate = new TextBox();
            txtAlbumType = new TextBox();
            txtName = new TextBox();
            btnCancel = new Button();
            btnSave = new Button();
            txtAlbumId = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // cmbArtist
            // 
            cmbArtist.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbArtist.Font = new Font("Segoe UI", 12F);
            cmbArtist.Location = new Point(225, 119);
            cmbArtist.Name = "cmbArtist";
            cmbArtist.Size = new Size(220, 36);
            cmbArtist.TabIndex = 16;
            // 
            // txtTotalTracks
            // 
            txtTotalTracks.Font = new Font("Segoe UI", 13F);
            txtTotalTracks.Location = new Point(225, 265);
            txtTotalTracks.Name = "txtTotalTracks";
            txtTotalTracks.Size = new Size(220, 36);
            txtTotalTracks.TabIndex = 18;
            // 
            // txtReleaseDate
            // 
            txtReleaseDate.Font = new Font("Segoe UI", 13F);
            txtReleaseDate.Location = new Point(225, 214);
            txtReleaseDate.Name = "txtReleaseDate";
            txtReleaseDate.Size = new Size(220, 36);
            txtReleaseDate.TabIndex = 19;
            // 
            // txtAlbumType
            // 
            txtAlbumType.Font = new Font("Segoe UI", 13F);
            txtAlbumType.Location = new Point(225, 163);
            txtAlbumType.Name = "txtAlbumType";
            txtAlbumType.Size = new Size(220, 36);
            txtAlbumType.TabIndex = 20;
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 13F);
            txtName.Location = new Point(225, 69);
            txtName.Name = "txtName";
            txtName.Size = new Size(220, 36);
            txtName.TabIndex = 21;
            // 
            // btnCancel
            // 
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(345, 321);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 30);
            btnCancel.TabIndex = 22;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(227, 321);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 30);
            btnSave.TabIndex = 23;
            btnSave.Text = "Зберегти";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // txtAlbumId
            // 
            txtAlbumId.Font = new Font("Segoe UI", 13F);
            txtAlbumId.Location = new Point(225, 23);
            txtAlbumId.Name = "txtAlbumId";
            txtAlbumId.Size = new Size(220, 36);
            txtAlbumId.TabIndex = 24;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 13F);
            label6.Location = new Point(17, 265);
            label6.Name = "label6";
            label6.Size = new Size(168, 30);
            label6.TabIndex = 26;
            label6.Text = "Кількість треків";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13F);
            label5.Location = new Point(17, 214);
            label5.Name = "label5";
            label5.Size = new Size(146, 30);
            label5.TabIndex = 27;
            label5.Text = "Дата випуску";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13F);
            label4.Location = new Point(17, 166);
            label4.Name = "label4";
            label4.Size = new Size(143, 30);
            label4.TabIndex = 28;
            label4.Text = "Тип альбому";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13F);
            label3.Location = new Point(17, 119);
            label3.Name = "label3";
            label3.Size = new Size(135, 30);
            label3.TabIndex = 29;
            label3.Text = "Виконавець";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F);
            label2.Location = new Point(17, 69);
            label2.Name = "label2";
            label2.Size = new Size(73, 30);
            label2.TabIndex = 30;
            label2.Text = "Назва";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13F);
            label1.Location = new Point(17, 29);
            label1.Name = "label1";
            label1.Size = new Size(126, 30);
            label1.TabIndex = 31;
            label1.Text = "ID альбому";
            // 
            // AlbumForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 373);
            Controls.Add(cmbArtist);
            Controls.Add(txtTotalTracks);
            Controls.Add(txtReleaseDate);
            Controls.Add(txtAlbumType);
            Controls.Add(txtName);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtAlbumId);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AlbumForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Дані альбому";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbArtist;
        private TextBox txtTotalTracks;
        private TextBox txtReleaseDate;
        private TextBox txtAlbumType;
        private TextBox txtName;
        private Button btnCancel;
        private Button btnSave;
        private TextBox txtAlbumId;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}