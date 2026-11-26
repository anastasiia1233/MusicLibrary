namespace MusicLibrary
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnImportArtists = new Button();
            btnImportAlbums = new Button();
            btnImportTracks = new Button();
            btnImportTrackArtists = new Button();
            btnImportLyricsFeatures = new Button();
            tabControlMain = new TabControl();
            tabPage1 = new TabPage();
            panel2 = new Panel();
            btnEditTrack = new Button();
            btnAddTrack = new Button();
            btnClearSearchTrack = new Button();
            btnDeleteTrack = new Button();
            btnRefreshTracks = new Button();
            txtSearchTrack = new TextBox();
            dgvTracks = new DataGridView();
            tabPage2 = new TabPage();
            dgvAlbums = new DataGridView();
            panel3 = new Panel();
            btnEditAlbum = new Button();
            btnAddAlbum = new Button();
            btnClearSearchAlbum = new Button();
            btnDeleteAlbum = new Button();
            button3 = new Button();
            txtSearchAlbum = new TextBox();
            tabPage3 = new TabPage();
            dgvArtists = new DataGridView();
            panel4 = new Panel();
            btnEditArtist = new Button();
            btnAddArtist = new Button();
            btnClearSearchArtist = new Button();
            btnDeleteArtist = new Button();
            button6 = new Button();
            txtSearchArtist = new TextBox();
            tabPage4 = new TabPage();
            dgvTrackArtists = new DataGridView();
            panel5 = new Panel();
            btnEditTrackArtist = new Button();
            btnAddTrackArtist = new Button();
            btnClearSearchTrackArtist = new Button();
            btnDeleteTrackArtist = new Button();
            button9 = new Button();
            txtSearchTrackArtist = new TextBox();
            tabPage5 = new TabPage();
            dgvAudioFeatures = new DataGridView();
            panel6 = new Panel();
            btnEditAudioFeatures = new Button();
            btnAddAudioFeatures = new Button();
            btnClearAudioFeatures = new Button();
            btnDeleteAudioFeatures = new Button();
            btnImportAudioFeatures = new Button();
            button12 = new Button();
            txtSearchAudioFeatures = new TextBox();
            tabPage6 = new TabPage();
            dgvLyricsFeatures = new DataGridView();
            panel1 = new Panel();
            btnClearLyricsFeatures = new Button();
            btnDeleteLyricsFeatures = new Button();
            button15 = new Button();
            txtSearchLyricsFeatures = new TextBox();
            btnEditLyricsFeatures = new Button();
            btnAddLyricsFeatures = new Button();
            tabControlMain.SuspendLayout();
            tabPage1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTracks).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlbums).BeginInit();
            panel3.SuspendLayout();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvArtists).BeginInit();
            panel4.SuspendLayout();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrackArtists).BeginInit();
            panel5.SuspendLayout();
            tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAudioFeatures).BeginInit();
            panel6.SuspendLayout();
            tabPage6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLyricsFeatures).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnImportArtists
            // 
            btnImportArtists.Location = new Point(6, 15);
            btnImportArtists.Name = "btnImportArtists";
            btnImportArtists.Size = new Size(157, 29);
            btnImportArtists.TabIndex = 0;
            btnImportArtists.Text = "Імпорт виконавців";
            btnImportArtists.UseVisualStyleBackColor = true;
            btnImportArtists.Click += btnImportArtists_Click;
            // 
            // btnImportAlbums
            // 
            btnImportAlbums.Location = new Point(19, 18);
            btnImportAlbums.Name = "btnImportAlbums";
            btnImportAlbums.Size = new Size(138, 29);
            btnImportAlbums.TabIndex = 1;
            btnImportAlbums.Text = "Імпорт альбомів";
            btnImportAlbums.UseVisualStyleBackColor = true;
            btnImportAlbums.Click += btnImportAlbums_Click;
            // 
            // btnImportTracks
            // 
            btnImportTracks.Location = new Point(6, 15);
            btnImportTracks.Name = "btnImportTracks";
            btnImportTracks.Size = new Size(137, 29);
            btnImportTracks.TabIndex = 2;
            btnImportTracks.Text = "Імпорт треків";
            btnImportTracks.UseVisualStyleBackColor = true;
            btnImportTracks.Click += btnImportTracks_Click;
            // 
            // btnImportTrackArtists
            // 
            btnImportTrackArtists.Location = new Point(6, 18);
            btnImportTrackArtists.Name = "btnImportTrackArtists";
            btnImportTrackArtists.Size = new Size(275, 29);
            btnImportTrackArtists.TabIndex = 3;
            btnImportTrackArtists.Text = "Створити зв'язки треків і виконавців";
            btnImportTrackArtists.UseVisualStyleBackColor = true;
            btnImportTrackArtists.Click += btnImportTrackArtists_Click;
            // 
            // btnImportLyricsFeatures
            // 
            btnImportLyricsFeatures.Location = new Point(6, 16);
            btnImportLyricsFeatures.Name = "btnImportLyricsFeatures";
            btnImportLyricsFeatures.Size = new Size(172, 29);
            btnImportLyricsFeatures.TabIndex = 5;
            btnImportLyricsFeatures.Text = "Імпорт Lyrics Features";
            btnImportLyricsFeatures.UseVisualStyleBackColor = true;
            btnImportLyricsFeatures.Click += btnImportLyricsFeatures_Click;
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(tabPage1);
            tabControlMain.Controls.Add(tabPage2);
            tabControlMain.Controls.Add(tabPage3);
            tabControlMain.Controls.Add(tabPage4);
            tabControlMain.Controls.Add(tabPage5);
            tabControlMain.Controls.Add(tabPage6);
            tabControlMain.Location = new Point(-1, -1);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(806, 453);
            tabControlMain.TabIndex = 6;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(panel2);
            tabPage1.Controls.Add(dgvTracks);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(798, 420);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Треки";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnEditTrack);
            panel2.Controls.Add(btnAddTrack);
            panel2.Controls.Add(btnClearSearchTrack);
            panel2.Controls.Add(btnDeleteTrack);
            panel2.Controls.Add(btnRefreshTracks);
            panel2.Controls.Add(txtSearchTrack);
            panel2.Controls.Add(btnImportTracks);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(792, 93);
            panel2.TabIndex = 8;
            // 
            // btnEditTrack
            // 
            btnEditTrack.Location = new Point(106, 50);
            btnEditTrack.Name = "btnEditTrack";
            btnEditTrack.Size = new Size(94, 29);
            btnEditTrack.TabIndex = 9;
            btnEditTrack.Text = "Редагувати";
            btnEditTrack.UseVisualStyleBackColor = true;
            btnEditTrack.Click += btnEditTrack_Click;
            // 
            // btnAddTrack
            // 
            btnAddTrack.Location = new Point(6, 50);
            btnAddTrack.Name = "btnAddTrack";
            btnAddTrack.Size = new Size(94, 29);
            btnAddTrack.TabIndex = 8;
            btnAddTrack.Text = "Додати";
            btnAddTrack.UseVisualStyleBackColor = true;
            btnAddTrack.Click += btnAddTrack_Click;
            // 
            // btnClearSearchTrack
            // 
            btnClearSearchTrack.Location = new Point(353, 20);
            btnClearSearchTrack.Name = "btnClearSearchTrack";
            btnClearSearchTrack.Size = new Size(94, 27);
            btnClearSearchTrack.TabIndex = 7;
            btnClearSearchTrack.Text = "Очистити";
            btnClearSearchTrack.UseVisualStyleBackColor = true;
            btnClearSearchTrack.Click += btnClearSearchTrack_Click;
            // 
            // btnDeleteTrack
            // 
            btnDeleteTrack.Location = new Point(553, 20);
            btnDeleteTrack.Name = "btnDeleteTrack";
            btnDeleteTrack.Size = new Size(94, 29);
            btnDeleteTrack.TabIndex = 6;
            btnDeleteTrack.Text = "Видалити";
            btnDeleteTrack.UseVisualStyleBackColor = true;
            btnDeleteTrack.Click += btnDeleteTrack_Click;
            // 
            // btnRefreshTracks
            // 
            btnRefreshTracks.Location = new Point(453, 20);
            btnRefreshTracks.Name = "btnRefreshTracks";
            btnRefreshTracks.Size = new Size(94, 29);
            btnRefreshTracks.TabIndex = 5;
            btnRefreshTracks.Text = "Оновити";
            btnRefreshTracks.UseVisualStyleBackColor = true;
            btnRefreshTracks.Click += btnRefreshTracks_Click;
            // 
            // txtSearchTrack
            // 
            txtSearchTrack.Location = new Point(163, 17);
            txtSearchTrack.Name = "txtSearchTrack";
            txtSearchTrack.PlaceholderText = "Введіть назву треку...";
            txtSearchTrack.Size = new Size(162, 27);
            txtSearchTrack.TabIndex = 3;
            txtSearchTrack.TextChanged += txtSearchTrack_TextChanged;
            // 
            // dgvTracks
            // 
            dgvTracks.AllowUserToAddRows = false;
            dgvTracks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTracks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTracks.Location = new Point(3, 102);
            dgvTracks.MultiSelect = false;
            dgvTracks.Name = "dgvTracks";
            dgvTracks.ReadOnly = true;
            dgvTracks.RowHeadersWidth = 51;
            dgvTracks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTracks.Size = new Size(792, 315);
            dgvTracks.TabIndex = 7;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgvAlbums);
            tabPage2.Controls.Add(panel3);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(798, 420);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Альбоми";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvAlbums
            // 
            dgvAlbums.AllowUserToAddRows = false;
            dgvAlbums.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAlbums.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlbums.Dock = DockStyle.Fill;
            dgvAlbums.Location = new Point(3, 96);
            dgvAlbums.MultiSelect = false;
            dgvAlbums.Name = "dgvAlbums";
            dgvAlbums.ReadOnly = true;
            dgvAlbums.RowHeadersWidth = 51;
            dgvAlbums.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAlbums.Size = new Size(792, 321);
            dgvAlbums.TabIndex = 8;
            // 
            // panel3
            // 
            panel3.Controls.Add(btnEditAlbum);
            panel3.Controls.Add(btnAddAlbum);
            panel3.Controls.Add(btnClearSearchAlbum);
            panel3.Controls.Add(btnDeleteAlbum);
            panel3.Controls.Add(btnImportAlbums);
            panel3.Controls.Add(button3);
            panel3.Controls.Add(txtSearchAlbum);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(3, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(792, 93);
            panel3.TabIndex = 9;
            // 
            // btnEditAlbum
            // 
            btnEditAlbum.Location = new Point(119, 53);
            btnEditAlbum.Name = "btnEditAlbum";
            btnEditAlbum.Size = new Size(94, 29);
            btnEditAlbum.TabIndex = 11;
            btnEditAlbum.Text = "Редагувати";
            btnEditAlbum.UseVisualStyleBackColor = true;
            btnEditAlbum.Click += btnEditAlbum_Click;
            // 
            // btnAddAlbum
            // 
            btnAddAlbum.Location = new Point(19, 53);
            btnAddAlbum.Name = "btnAddAlbum";
            btnAddAlbum.Size = new Size(94, 29);
            btnAddAlbum.TabIndex = 10;
            btnAddAlbum.Text = "Додати";
            btnAddAlbum.UseVisualStyleBackColor = true;
            btnAddAlbum.Click += btnAddAlbum_Click;
            // 
            // btnClearSearchAlbum
            // 
            btnClearSearchAlbum.Location = new Point(353, 20);
            btnClearSearchAlbum.Name = "btnClearSearchAlbum";
            btnClearSearchAlbum.Size = new Size(94, 27);
            btnClearSearchAlbum.TabIndex = 7;
            btnClearSearchAlbum.Text = "Очистити";
            btnClearSearchAlbum.UseVisualStyleBackColor = true;
            btnClearSearchAlbum.Click += btnClearSearchAlbum_Click;
            // 
            // btnDeleteAlbum
            // 
            btnDeleteAlbum.Location = new Point(553, 20);
            btnDeleteAlbum.Name = "btnDeleteAlbum";
            btnDeleteAlbum.Size = new Size(94, 29);
            btnDeleteAlbum.TabIndex = 6;
            btnDeleteAlbum.Text = "Видалити";
            btnDeleteAlbum.UseVisualStyleBackColor = true;
            btnDeleteAlbum.Click += btnDeleteAlbum_Click;
            // 
            // button3
            // 
            button3.Location = new Point(453, 20);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 5;
            button3.Text = "Оновити";
            button3.UseVisualStyleBackColor = true;
            // 
            // txtSearchAlbum
            // 
            txtSearchAlbum.Location = new Point(163, 17);
            txtSearchAlbum.Name = "txtSearchAlbum";
            txtSearchAlbum.PlaceholderText = "Введіть назву альбому...";
            txtSearchAlbum.Size = new Size(162, 27);
            txtSearchAlbum.TabIndex = 3;
            txtSearchAlbum.TextChanged += txtSearchAlbum_TextChanged;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(dgvArtists);
            tabPage3.Controls.Add(panel4);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(798, 420);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Виконавці";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // dgvArtists
            // 
            dgvArtists.AllowUserToAddRows = false;
            dgvArtists.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvArtists.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvArtists.Dock = DockStyle.Fill;
            dgvArtists.Location = new Point(3, 96);
            dgvArtists.MultiSelect = false;
            dgvArtists.Name = "dgvArtists";
            dgvArtists.ReadOnly = true;
            dgvArtists.RowHeadersWidth = 51;
            dgvArtists.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvArtists.Size = new Size(792, 321);
            dgvArtists.TabIndex = 8;
            // 
            // panel4
            // 
            panel4.Controls.Add(btnEditArtist);
            panel4.Controls.Add(btnAddArtist);
            panel4.Controls.Add(btnClearSearchArtist);
            panel4.Controls.Add(btnDeleteArtist);
            panel4.Controls.Add(btnImportArtists);
            panel4.Controls.Add(button6);
            panel4.Controls.Add(txtSearchArtist);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(3, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(792, 93);
            panel4.TabIndex = 9;
            // 
            // btnEditArtist
            // 
            btnEditArtist.Location = new Point(106, 50);
            btnEditArtist.Name = "btnEditArtist";
            btnEditArtist.Size = new Size(94, 29);
            btnEditArtist.TabIndex = 13;
            btnEditArtist.Text = "Редагувати";
            btnEditArtist.UseVisualStyleBackColor = true;
            btnEditArtist.Click += btnEditArtist_Click;
            // 
            // btnAddArtist
            // 
            btnAddArtist.Location = new Point(6, 50);
            btnAddArtist.Name = "btnAddArtist";
            btnAddArtist.Size = new Size(94, 29);
            btnAddArtist.TabIndex = 12;
            btnAddArtist.Text = "Додати";
            btnAddArtist.UseVisualStyleBackColor = true;
            btnAddArtist.Click += btnAddArtist_Click;
            // 
            // btnClearSearchArtist
            // 
            btnClearSearchArtist.Location = new Point(353, 20);
            btnClearSearchArtist.Name = "btnClearSearchArtist";
            btnClearSearchArtist.Size = new Size(94, 27);
            btnClearSearchArtist.TabIndex = 7;
            btnClearSearchArtist.Text = "Очистити";
            btnClearSearchArtist.UseVisualStyleBackColor = true;
            btnClearSearchArtist.Click += btnClearSearchArtist_Click;
            // 
            // btnDeleteArtist
            // 
            btnDeleteArtist.Location = new Point(553, 20);
            btnDeleteArtist.Name = "btnDeleteArtist";
            btnDeleteArtist.Size = new Size(94, 29);
            btnDeleteArtist.TabIndex = 6;
            btnDeleteArtist.Text = "Видалити";
            btnDeleteArtist.UseVisualStyleBackColor = true;
            btnDeleteArtist.Click += btnDeleteArtist_Click;
            // 
            // button6
            // 
            button6.Location = new Point(453, 20);
            button6.Name = "button6";
            button6.Size = new Size(94, 29);
            button6.TabIndex = 5;
            button6.Text = "Оновити";
            button6.UseVisualStyleBackColor = true;
            // 
            // txtSearchArtist
            // 
            txtSearchArtist.Location = new Point(169, 17);
            txtSearchArtist.Name = "txtSearchArtist";
            txtSearchArtist.PlaceholderText = "Введіть ім'я виконавця...";
            txtSearchArtist.Size = new Size(162, 27);
            txtSearchArtist.TabIndex = 3;
            txtSearchArtist.TextChanged += txtSearchArtist_TextChanged;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(dgvTrackArtists);
            tabPage4.Controls.Add(panel5);
            tabPage4.Location = new Point(4, 29);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(798, 420);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Зв'язки треків";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // dgvTrackArtists
            // 
            dgvTrackArtists.AllowUserToAddRows = false;
            dgvTrackArtists.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTrackArtists.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTrackArtists.Dock = DockStyle.Fill;
            dgvTrackArtists.Location = new Point(3, 96);
            dgvTrackArtists.MultiSelect = false;
            dgvTrackArtists.Name = "dgvTrackArtists";
            dgvTrackArtists.ReadOnly = true;
            dgvTrackArtists.RowHeadersWidth = 51;
            dgvTrackArtists.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTrackArtists.Size = new Size(792, 321);
            dgvTrackArtists.TabIndex = 8;
            // 
            // panel5
            // 
            panel5.Controls.Add(btnEditTrackArtist);
            panel5.Controls.Add(btnAddTrackArtist);
            panel5.Controls.Add(btnClearSearchTrackArtist);
            panel5.Controls.Add(btnDeleteTrackArtist);
            panel5.Controls.Add(btnImportTrackArtists);
            panel5.Controls.Add(button9);
            panel5.Controls.Add(txtSearchTrackArtist);
            panel5.Dock = DockStyle.Top;
            panel5.Location = new Point(3, 3);
            panel5.Name = "panel5";
            panel5.Size = new Size(792, 93);
            panel5.TabIndex = 9;
            // 
            // btnEditTrackArtist
            // 
            btnEditTrackArtist.Location = new Point(106, 53);
            btnEditTrackArtist.Name = "btnEditTrackArtist";
            btnEditTrackArtist.Size = new Size(94, 29);
            btnEditTrackArtist.TabIndex = 15;
            btnEditTrackArtist.Text = "Редагувати";
            btnEditTrackArtist.UseVisualStyleBackColor = true;
            this.btnEditTrackArtist.Click += new System.EventHandler(this.btnEditTrackArtist_Click);
            // 
            // btnAddTrackArtist
            // 
            btnAddTrackArtist.Location = new Point(6, 53);
            btnAddTrackArtist.Name = "btnAddTrackArtist";
            btnAddTrackArtist.Size = new Size(94, 29);
            btnAddTrackArtist.TabIndex = 14;
            btnAddTrackArtist.Text = "Додати";
            btnAddTrackArtist.UseVisualStyleBackColor = true;
            this.btnAddTrackArtist.Click += new System.EventHandler(this.btnAddTrackArtist_Click);
            // 
            // btnClearSearchTrackArtist
            // 
            btnClearSearchTrackArtist.Location = new Point(528, 19);
            btnClearSearchTrackArtist.Name = "btnClearSearchTrackArtist";
            btnClearSearchTrackArtist.Size = new Size(83, 27);
            btnClearSearchTrackArtist.TabIndex = 7;
            btnClearSearchTrackArtist.Text = "Очистити";
            btnClearSearchTrackArtist.UseVisualStyleBackColor = true;
            btnClearSearchTrackArtist.Click += btnClearSearchTrackArtist_Click;
            // 
            // btnDeleteTrackArtist
            // 
            btnDeleteTrackArtist.Location = new Point(706, 17);
            btnDeleteTrackArtist.Name = "btnDeleteTrackArtist";
            btnDeleteTrackArtist.Size = new Size(83, 29);
            btnDeleteTrackArtist.TabIndex = 6;
            btnDeleteTrackArtist.Text = "Видалити";
            btnDeleteTrackArtist.UseVisualStyleBackColor = true;
            this.btnDeleteTrackArtist.Click += new System.EventHandler(this.btnDeleteTrackArtist_Click);
            // 
            // button9
            // 
            button9.Location = new Point(617, 17);
            button9.Name = "button9";
            button9.Size = new Size(83, 29);
            button9.TabIndex = 5;
            button9.Text = "Оновити";
            button9.UseVisualStyleBackColor = true;
            // 
            // txtSearchTrackArtist
            // 
            txtSearchTrackArtist.Location = new Point(287, 19);
            txtSearchTrackArtist.Name = "txtSearchTrackArtist";
            txtSearchTrackArtist.PlaceholderText = "Введіть ID треку або виконавця...";
            txtSearchTrackArtist.Size = new Size(235, 27);
            txtSearchTrackArtist.TabIndex = 3;
            txtSearchTrackArtist.TextChanged += txtSearchTrackArtist_TextChanged;
            // 
            // tabPage5
            // 
            tabPage5.Controls.Add(dgvAudioFeatures);
            tabPage5.Controls.Add(panel6);
            tabPage5.Location = new Point(4, 29);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(3);
            tabPage5.Size = new Size(798, 420);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Audio Features";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // dgvAudioFeatures
            // 
            dgvAudioFeatures.AllowUserToAddRows = false;
            dgvAudioFeatures.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAudioFeatures.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAudioFeatures.Dock = DockStyle.Fill;
            dgvAudioFeatures.Location = new Point(3, 96);
            dgvAudioFeatures.MultiSelect = false;
            dgvAudioFeatures.Name = "dgvAudioFeatures";
            dgvAudioFeatures.ReadOnly = true;
            dgvAudioFeatures.RowHeadersWidth = 51;
            dgvAudioFeatures.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAudioFeatures.Size = new Size(792, 321);
            dgvAudioFeatures.TabIndex = 8;
            // 
            // panel6
            // 
            panel6.Controls.Add(btnEditAudioFeatures);
            panel6.Controls.Add(btnAddAudioFeatures);
            panel6.Controls.Add(btnClearAudioFeatures);
            panel6.Controls.Add(btnDeleteAudioFeatures);
            panel6.Controls.Add(btnImportAudioFeatures);
            panel6.Controls.Add(button12);
            panel6.Controls.Add(txtSearchAudioFeatures);
            panel6.Dock = DockStyle.Top;
            panel6.Location = new Point(3, 3);
            panel6.Name = "panel6";
            panel6.Size = new Size(792, 93);
            panel6.TabIndex = 9;
            // 
            // btnEditAudioFeatures
            // 
            btnEditAudioFeatures.Location = new Point(106, 53);
            btnEditAudioFeatures.Name = "btnEditAudioFeatures";
            btnEditAudioFeatures.Size = new Size(94, 29);
            btnEditAudioFeatures.TabIndex = 17;
            btnEditAudioFeatures.Text = "Редагувати";
            btnEditAudioFeatures.UseVisualStyleBackColor = true;
            btnEditAudioFeatures.Click += btnEditAudioFeatures_Click;
            // 
            // btnAddAudioFeatures
            // 
            btnAddAudioFeatures.Location = new Point(6, 53);
            btnAddAudioFeatures.Name = "btnAddAudioFeatures";
            btnAddAudioFeatures.Size = new Size(94, 29);
            btnAddAudioFeatures.TabIndex = 16;
            btnAddAudioFeatures.Text = "Додати";
            btnAddAudioFeatures.UseVisualStyleBackColor = true;
            btnAddAudioFeatures.Click += btnAddAudioFeatures_Click;
            // 
            // btnClearAudioFeatures
            // 
            btnClearAudioFeatures.Location = new Point(349, 18);
            btnClearAudioFeatures.Name = "btnClearAudioFeatures";
            btnClearAudioFeatures.Size = new Size(94, 27);
            btnClearAudioFeatures.TabIndex = 7;
            btnClearAudioFeatures.Text = "Очистити";
            btnClearAudioFeatures.UseVisualStyleBackColor = true;
            btnClearAudioFeatures.Click += btnClearAudioFeatures_Click;
            // 
            // btnDeleteAudioFeatures
            // 
            btnDeleteAudioFeatures.Location = new Point(549, 18);
            btnDeleteAudioFeatures.Name = "btnDeleteAudioFeatures";
            btnDeleteAudioFeatures.Size = new Size(94, 29);
            btnDeleteAudioFeatures.TabIndex = 6;
            btnDeleteAudioFeatures.Text = "Видалити";
            btnDeleteAudioFeatures.UseVisualStyleBackColor = true;
            btnDeleteAudioFeatures.Click += btnDeleteAudioFeatures_Click;
            // 
            // btnImportAudioFeatures
            // 
            btnImportAudioFeatures.Location = new Point(6, 18);
            btnImportAudioFeatures.Name = "btnImportAudioFeatures";
            btnImportAudioFeatures.Size = new Size(186, 29);
            btnImportAudioFeatures.TabIndex = 4;
            btnImportAudioFeatures.Text = "Імпорт Audio Features";
            btnImportAudioFeatures.UseVisualStyleBackColor = true;
            btnImportAudioFeatures.Click += btnImportAudioFeatures_Click;
            // 
            // button12
            // 
            button12.Location = new Point(449, 18);
            button12.Name = "button12";
            button12.Size = new Size(94, 29);
            button12.TabIndex = 5;
            button12.Text = "Оновити";
            button12.UseVisualStyleBackColor = true;
            // 
            // txtSearchAudioFeatures
            // 
            txtSearchAudioFeatures.Location = new Point(198, 18);
            txtSearchAudioFeatures.Name = "txtSearchAudioFeatures";
            txtSearchAudioFeatures.PlaceholderText = "Введіть ID треку...";
            txtSearchAudioFeatures.Size = new Size(132, 27);
            txtSearchAudioFeatures.TabIndex = 3;
            txtSearchAudioFeatures.TextChanged += txtSearchAudioFeatures_TextChanged;
            // 
            // tabPage6
            // 
            tabPage6.Controls.Add(dgvLyricsFeatures);
            tabPage6.Controls.Add(panel1);
            tabPage6.Location = new Point(4, 29);
            tabPage6.Name = "tabPage6";
            tabPage6.Padding = new Padding(3);
            tabPage6.Size = new Size(798, 420);
            tabPage6.TabIndex = 5;
            tabPage6.Text = "Lyrics Features";
            tabPage6.UseVisualStyleBackColor = true;
            // 
            // dgvLyricsFeatures
            // 
            dgvLyricsFeatures.AllowUserToAddRows = false;
            dgvLyricsFeatures.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLyricsFeatures.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLyricsFeatures.Dock = DockStyle.Fill;
            dgvLyricsFeatures.Location = new Point(3, 96);
            dgvLyricsFeatures.MultiSelect = false;
            dgvLyricsFeatures.Name = "dgvLyricsFeatures";
            dgvLyricsFeatures.ReadOnly = true;
            dgvLyricsFeatures.RowHeadersWidth = 51;
            dgvLyricsFeatures.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLyricsFeatures.Size = new Size(792, 321);
            dgvLyricsFeatures.TabIndex = 8;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnEditLyricsFeatures);
            panel1.Controls.Add(btnAddLyricsFeatures);
            panel1.Controls.Add(btnClearLyricsFeatures);
            panel1.Controls.Add(btnDeleteLyricsFeatures);
            panel1.Controls.Add(btnImportLyricsFeatures);
            panel1.Controls.Add(button15);
            panel1.Controls.Add(txtSearchLyricsFeatures);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(792, 93);
            panel1.TabIndex = 9;
            // 
            // btnClearLyricsFeatures
            // 
            btnClearLyricsFeatures.Location = new Point(353, 16);
            btnClearLyricsFeatures.Name = "btnClearLyricsFeatures";
            btnClearLyricsFeatures.Size = new Size(94, 27);
            btnClearLyricsFeatures.TabIndex = 7;
            btnClearLyricsFeatures.Text = "Очистити";
            btnClearLyricsFeatures.UseVisualStyleBackColor = true;
            btnClearLyricsFeatures.Click += btnClearLyricsFeatures_Click;
            // 
            // btnDeleteLyricsFeatures
            // 
            btnDeleteLyricsFeatures.Location = new Point(553, 14);
            btnDeleteLyricsFeatures.Name = "btnDeleteLyricsFeatures";
            btnDeleteLyricsFeatures.Size = new Size(94, 29);
            btnDeleteLyricsFeatures.TabIndex = 6;
            btnDeleteLyricsFeatures.Text = "Видалити";
            btnDeleteLyricsFeatures.UseVisualStyleBackColor = true;
            btnDeleteLyricsFeatures.Click += btnDeleteLyricsFeatures_Click;
            // 
            // button15
            // 
            button15.Location = new Point(453, 14);
            button15.Name = "button15";
            button15.Size = new Size(94, 29);
            button15.TabIndex = 5;
            button15.Text = "Оновити";
            button15.UseVisualStyleBackColor = true;
            // 
            // txtSearchLyricsFeatures
            // 
            txtSearchLyricsFeatures.Location = new Point(184, 16);
            txtSearchLyricsFeatures.Name = "txtSearchLyricsFeatures";
            txtSearchLyricsFeatures.PlaceholderText = "Введіть ID треку...";
            txtSearchLyricsFeatures.Size = new Size(162, 27);
            txtSearchLyricsFeatures.TabIndex = 3;
            txtSearchLyricsFeatures.TextChanged += txtSearchLyricsFeatures_TextChanged;
            // 
            // btnEditLyricsFeatures
            // 
            btnEditLyricsFeatures.Location = new Point(108, 51);
            btnEditLyricsFeatures.Name = "btnEditLyricsFeatures";
            btnEditLyricsFeatures.Size = new Size(94, 29);
            btnEditLyricsFeatures.TabIndex = 19;
            btnEditLyricsFeatures.Text = "Редагувати";
            btnEditLyricsFeatures.UseVisualStyleBackColor = true;
            btnEditLyricsFeatures.Click += btnEditLyricsFeatures_Click;
            // 
            // btnAddLyricsFeatures
            // 
            btnAddLyricsFeatures.Location = new Point(8, 51);
            btnAddLyricsFeatures.Name = "btnAddLyricsFeatures";
            btnAddLyricsFeatures.Size = new Size(94, 29);
            btnAddLyricsFeatures.TabIndex = 18;
            btnAddLyricsFeatures.Text = "Додати";
            btnAddLyricsFeatures.UseVisualStyleBackColor = true;
            btnAddLyricsFeatures.Click += btnAddLyricsFeatures_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControlMain);
            Name = "Form1";
            Text = "MusicLibrary";
            tabControlMain.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTracks).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAlbums).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvArtists).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTrackArtists).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            tabPage5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAudioFeatures).EndInit();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            tabPage6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLyricsFeatures).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnImportArtists;
        private Button btnImportAlbums;
        private Button btnImportTracks;
        private Button btnImportTrackArtists;
        private Button btnImportLyricsFeatures;
        private TabControl tabControlMain;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private TabPage tabPage5;
        private TabPage tabPage6;
        private DataGridView dgvTracks;
        private Panel panel2;
        private Button btnDeleteTrack;
        private Button btnRefreshTracks;
        private TextBox txtSearchTrack;
        private Button btnClearSearchTrack;
        private Panel panel3;
        private Button btnClearSearchAlbum;
        private Button btnDeleteAlbum;
        private Button button3;
        private TextBox txtSearchAlbum;
        private Panel panel4;
        private Button btnClearSearchArtist;
        private Button btnDeleteArtist;
        private Button button6;
        private TextBox txtSearchArtist;
        private Panel panel5;
        private Button btnClearSearchTrackArtist;
        private Button btnDeleteTrackArtist;
        private Button button9;
        private TextBox txtSearchTrackArtist;
        private DataGridView dataGridView5;
        private Panel panel1;
        private Button btnClearLyricsFeatures;
        private Button btnDeleteLyricsFeatures;
        private Button button15;
        private TextBox txtSearchLyricsFeatures;
        private DataGridView dgvAlbums;
        private DataGridView dgvArtists;
        private DataGridView dgvTrackArtists;
        private DataGridView dgvAudioFeatures;
        private Panel panel6;
        private Button btnClearAudioFeatures;
        private Button btnDeleteAudioFeatures;
        private Button btnImportAudioFeatures;
        private Button button12;
        private TextBox txtSearchAudioFeatures;
        private DataGridView dgvLyricsFeatures;
        private Button btnEditTrack;
        private Button btnAddTrack;
        private Button btnEditAlbum;
        private Button btnAddAlbum;
        private Button btnEditArtist;
        private Button btnAddArtist;
        private Button btnEditTrackArtist;
        private Button btnAddTrackArtist;
        private Button btnEditAudioFeatures;
        private Button btnAddAudioFeatures;
        private Button btnEditLyricsFeatures;
        private Button btnAddLyricsFeatures;
    }
}
