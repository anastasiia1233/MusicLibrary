namespace MusicLibrary.UI
{
    partial class AudioFeaturesForm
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
            dgvFeatures = new DataGridView();
            btnCancel = new Button();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvFeatures).BeginInit();
            SuspendLayout();
            // 
            // cmbTrack
            // 
            cmbTrack.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTrack.FormattingEnabled = true;
            cmbTrack.Location = new Point(12, 26);
            cmbTrack.Name = "cmbTrack";
            cmbTrack.Size = new Size(151, 28);
            cmbTrack.TabIndex = 0;
            // 
            // dgvFeatures
            // 
            dgvFeatures.AllowUserToAddRows = false;
            dgvFeatures.AllowUserToDeleteRows = false;
            dgvFeatures.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFeatures.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFeatures.Location = new Point(12, 73);
            dgvFeatures.Name = "dgvFeatures";
            dgvFeatures.RowHeadersWidth = 51;
            dgvFeatures.Size = new Size(453, 214);
            dgvFeatures.TabIndex = 1;
            // 
            // btnCancel
            // 
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(370, 302);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 30);
            btnCancel.TabIndex = 39;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(252, 302);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 30);
            btnSave.TabIndex = 40;
            btnSave.Text = "Зберегти";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // AudioFeaturesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 353);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(dgvFeatures);
            Controls.Add(cmbTrack);
            Name = "AudioFeaturesForm";
            Text = "AudioFeaturesForm";
            ((System.ComponentModel.ISupportInitialize)dgvFeatures).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbTrack;
        private DataGridView dgvFeatures;
        private Button btnCancel;
        private Button btnSave;
    }
}