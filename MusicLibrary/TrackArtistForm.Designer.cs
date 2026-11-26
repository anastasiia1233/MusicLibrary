namespace MusicLibrary.UI
{
    partial class TrackArtistForm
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
            label1 = new Label();
            cmbTrack = new ComboBox();
            label2 = new Label();
            cmbArtist = new ComboBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13F);
            label1.Location = new Point(67, 108);
            label1.Name = "label1";
            label1.Size = new Size(61, 30);
            label1.TabIndex = 0;
            label1.Text = "Трек";
            // 
            // cmbTrack
            // 
            cmbTrack.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTrack.Font = new Font("Segoe UI", 13F);
            cmbTrack.FormattingEnabled = true;
            cmbTrack.Location = new Point(243, 108);
            cmbTrack.Name = "cmbTrack";
            cmbTrack.Size = new Size(151, 38);
            cmbTrack.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F);
            label2.Location = new Point(67, 149);
            label2.Name = "label2";
            label2.Size = new Size(135, 30);
            label2.TabIndex = 2;
            label2.Text = "Виконавець";
            // 
            // cmbArtist
            // 
            cmbArtist.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbArtist.Font = new Font("Segoe UI", 13F);
            cmbArtist.FormattingEnabled = true;
            cmbArtist.Location = new Point(243, 151);
            cmbArtist.Name = "cmbArtist";
            cmbArtist.Size = new Size(151, 38);
            cmbArtist.TabIndex = 3;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(243, 292);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 4;
            btnSave.Text = "Зберегти";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(361, 292);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // TrackArtistForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 353);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(cmbArtist);
            Controls.Add(label2);
            Controls.Add(cmbTrack);
            Controls.Add(label1);
            Name = "TrackArtistForm";
            Text = "TrackArtistForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbTrack;
        private Label label2;
        private ComboBox cmbArtist;
        private Button btnSave;
        private Button btnCancel;
    }
}