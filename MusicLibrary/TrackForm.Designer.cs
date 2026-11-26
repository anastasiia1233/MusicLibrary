namespace MusicLibrary.UI
{
    partial class TrackForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtTrackId = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            txtName = new TextBox();
            txtPopularity = new TextBox();
            txtDurationMs = new TextBox();
            txtDanceability = new TextBox();
            txtEnergy = new TextBox();
            cmbAlbum = new ComboBox();
            SuspendLayout();

            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13F);
            label1.Location = new Point(23, 20);
            label1.Name = "label1";
            label1.Size = new Size(96, 30);
            label1.Text = "ID треку";

            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F);
            label2.Location = new Point(23, 66);
            label2.Name = "label2";
            label2.Size = new Size(73, 30);
            label2.Text = "Назва";

            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13F);
            label3.Location = new Point(23, 116);
            label3.Name = "label3";
            label3.Size = new Size(91, 30);
            label3.Text = "Альбом";

            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13F);
            label4.Location = new Point(23, 163);
            label4.Name = "label4";
            label4.Size = new Size(150, 30);
            label4.Text = "Популярність";

            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13F);
            label5.Location = new Point(23, 211);
            label5.Name = "label5";
            label5.Size = new Size(166, 30);
            label5.Text = "Тривалість (мс)";

            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 13F);
            label6.Location = new Point(23, 262);
            label6.Name = "label6";
            label6.Size = new Size(174, 30);
            label6.Text = "Танцювальність";

            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 13F);
            label7.Location = new Point(23, 316);
            label7.Name = "label7";
            label7.Size = new Size(136, 30);
            label7.Text = "Енергійність";

            txtTrackId.Font = new Font("Segoe UI", 13F);
            txtTrackId.Location = new Point(231, 20);
            txtTrackId.Name = "txtTrackId";
            txtTrackId.Size = new Size(239, 36);

            txtName.Font = new Font("Segoe UI", 13F);
            txtName.Location = new Point(231, 66);
            txtName.Name = "txtName";
            txtName.Size = new Size(239, 36);

            cmbAlbum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAlbum.Font = new Font("Segoe UI", 12F);
            cmbAlbum.Location = new Point(231, 116);
            cmbAlbum.Name = "cmbAlbum";
            cmbAlbum.Size = new Size(239, 36);

            txtPopularity.Font = new Font("Segoe UI", 13F);
            txtPopularity.Location = new Point(231, 160);
            txtPopularity.Name = "txtPopularity";
            txtPopularity.Size = new Size(239, 36);

            txtDurationMs.Font = new Font("Segoe UI", 13F);
            txtDurationMs.Location = new Point(231, 211);
            txtDurationMs.Name = "txtDurationMs";
            txtDurationMs.Size = new Size(239, 36);

            txtDanceability.Font = new Font("Segoe UI", 13F);
            txtDanceability.Location = new Point(231, 262);
            txtDanceability.Name = "txtDanceability";
            txtDanceability.Size = new Size(239, 36);

            txtEnergy.Font = new Font("Segoe UI", 13F);
            txtEnergy.Location = new Point(231, 310);
            txtEnergy.Name = "txtEnergy";
            txtEnergy.Size = new Size(239, 36);

            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(250, 373);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 35);
            btnSave.Text = "Зберегти";
            btnSave.UseVisualStyleBackColor = true;

            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(368, 373);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 35);
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = true;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 423);
            Controls.Add(cmbAlbum);
            Controls.Add(txtEnergy);
            Controls.Add(txtDanceability);
            Controls.Add(txtDurationMs);
            Controls.Add(txtPopularity);
            Controls.Add(txtName);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtTrackId);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "TrackForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Інформація про трек";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtTrackId;
        private Button btnSave;
        private Button btnCancel;
        private TextBox txtName;
        private TextBox txtPopularity;
        private TextBox txtDurationMs;
        private TextBox txtDanceability;
        private TextBox txtEnergy;
        private ComboBox cmbAlbum;
    }
}
