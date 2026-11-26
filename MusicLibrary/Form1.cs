using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MusicLibrary.Data.Context;
using MusicLibrary.Data.Import;
using MusicLibrary.UI;

namespace MusicLibrary
{
    public partial class Form1 : Form
    {
        private readonly HashSet<string> _loadedTabs = new HashSet<string>();

        public Form1()
        {
            InitializeComponent();
            ApplySpotifyStyle();
            tabControlMain.SelectedIndexChanged += tabControlMain_SelectedIndexChanged;
            LoadSelectedTab();
        }

        private void tabControlMain_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadSelectedTab();
        }

        private void LoadSelectedTab()
        {
            if (tabControlMain.SelectedTab == null)
                return;

            string tabName = tabControlMain.SelectedTab.Name;

            if (_loadedTabs.Contains(tabName))
                return;

            switch (tabName)
            {
                case "tabPage1":
                    LoadTracks();
                    break;
                case "tabPage2":
                    LoadAlbums();
                    break;
                case "tabPage3":
                    LoadArtists();
                    break;
                case "tabPage4":
                    LoadTrackArtists();
                    break;
                case "tabPage5":
                    LoadAudioFeatures();
                    break;
                case "tabPage6":
                    LoadLyricsFeatures();
                    break;
            }

            _loadedTabs.Add(tabName);
        }

        private string? SelectCsvFile()
        {
            using var dialog = new OpenFileDialog();
            dialog.Filter = "CSV files (*.csv)|*.csv";
            dialog.Title = "Виберіть CSV-файл";

            if (dialog.ShowDialog() == DialogResult.OK)
                return dialog.FileName;

            return null;
        }

        private void btnImportArtists_Click(object sender, EventArgs e)
        {
            string? filePath = SelectCsvFile();

            if (filePath == null)
                return;

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var importer = new MusicDataImporter();
            importer.ImportArtists(context, filePath);

            LoadArtists();
            _loadedTabs.Add("tabPage3");
            MessageBox.Show("Виконавців успішно імпортовано!");
        }

        private void btnImportAlbums_Click(object sender, EventArgs e)
        {
            string? filePath = SelectCsvFile();

            if (filePath == null)
                return;

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var importer = new MusicDataImporter();
            importer.ImportAlbums(context, filePath);

            LoadAlbums();
            _loadedTabs.Add("tabPage2");
            MessageBox.Show("Альбоми успішно імпортовано!");
        }

        private void btnImportTracks_Click(object sender, EventArgs e)
        {
            string? filePath = SelectCsvFile();

            if (filePath == null)
                return;

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var importer = new MusicDataImporter();
            importer.ImportTracks(context, filePath);

            LoadTracks();
            _loadedTabs.Add("tabPage1");
            MessageBox.Show("Треки успішно імпортовано!");
        }

        private void btnImportTrackArtists_Click(object sender, EventArgs e)
        {
            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var importer = new MusicDataImporter();
            importer.ImportTrackArtists(context);

            LoadTrackArtists();
            _loadedTabs.Add("tabPage4");
            MessageBox.Show("Зв'язки між треками та виконавцями успішно створено!");
        }


        private void btnImportAudioFeatures_Click(object sender, EventArgs e)
        {
            string? filePath = SelectCsvFile();

            if (filePath == null)
                return;

            btnImportAudioFeatures.Enabled = false;
            btnImportAudioFeatures.Text = "Імпорт триває...";

            try
            {
                using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
                var importer = new MusicDataImporter();

                importer.ImportAudioFeatures(context, filePath);

                LoadAudioFeatures();
                _loadedTabs.Add("tabPage5");

                MessageBox.Show("Аудіохарактеристики успішно імпортовано!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка імпорту аудіохарактеристик:\n" + ex.Message);
            }
            finally
            {
                btnImportAudioFeatures.Enabled = true;
                btnImportAudioFeatures.Text = "Імпорт";
            }
        }


        private void btnImportLyricsFeatures_Click(object sender, EventArgs e)
        {
            string? filePath = SelectCsvFile();

            if (filePath == null)
                return;

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var importer = new MusicDataImporter();
            importer.ImportLyricsFeatures(context, filePath);

            LoadLyricsFeatures();
            _loadedTabs.Add("tabPage6");
            MessageBox.Show("Імпорт Lyrics Features завершено!");
        }

        private void LoadTracks()
        {
            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            var tracks = context.Tracks
                .Select(t => new
                {
                    t.TrackId,
                    t.Name,
                    t.AlbumId,
                    t.Popularity,
                    t.DurationMs,
                    t.Danceability,
                    t.Energy
                })
                .ToList();

            dgvTracks.DataSource = tracks;
        }

        private void SearchTracks(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                LoadTracks();
                return;
            }

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            var search = searchText.Trim().ToLower();

            var tracks = context.Tracks
                .Where(t => t.Name != null && t.Name.ToLower().Contains(search))
                .AsEnumerable()
                .OrderBy(t => t.Name!.ToLower() == search ? 0 : t.Name!.ToLower().StartsWith(search) ? 1 : 2)
                .Select(t => new
                {
                    t.TrackId,
                    t.Name,
                    t.AlbumId,
                    t.Popularity,
                    t.DurationMs,
                    t.Danceability,
                    t.Energy
                })
                .ToList();

            dgvTracks.DataSource = tracks;
        }

        private void btnRefreshTracks_Click(object sender, EventArgs e)
        {
            LoadTracks();
            txtSearchTrack.Clear();
        }

        private void btnClearSearchTrack_Click(object sender, EventArgs e)
        {
            txtSearchTrack.Clear();
        }

        private void txtSearchTrack_TextChanged(object sender, EventArgs e)
        {
            SearchTracks(txtSearchTrack.Text);
        }

        private void LoadAlbums()
        {
            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            var albums = context.Albums
                .Select(a => new
                {
                    a.AlbumId,
                    a.Name,
                    a.AlbumType,
                    a.ReleaseDate,
                    a.TotalTracks,
                    a.ArtistId
                })
                .ToList();

            dgvAlbums.DataSource = albums;
        }

        private void SearchAlbums(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                LoadAlbums();
                return;
            }

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            var search = searchText.Trim().ToLower();

            var albums = context.Albums
                .Where(a => a.Name.ToLower().Contains(search))
                .AsEnumerable()
                .OrderBy(a => a.Name.ToLower() == search ? 0 : a.Name.ToLower().StartsWith(search) ? 1 : 2)
                .Select(a => new
                {
                    a.AlbumId,
                    a.Name,
                    a.AlbumType,
                    a.ReleaseDate,
                    a.TotalTracks,
                    a.ArtistId
                })
                .ToList();

            dgvAlbums.DataSource = albums;
        }

        private void txtSearchAlbum_TextChanged(object sender, EventArgs e)
        {
            SearchAlbums(txtSearchAlbum.Text);
        }

        private void btnClearSearchAlbum_Click(object sender, EventArgs e)
        {
            txtSearchAlbum.Clear();
        }

        private void LoadArtists()
        {
            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            var artists = context.Artists
                .Select(a => new
                {
                    a.ArtistId,
                    a.Name,
                    a.ArtistPopularity,
                    a.Followers,
                    a.Genres
                })
                .ToList();

            dgvArtists.DataSource = artists;
        }

        private void SearchArtists(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                LoadArtists();
                return;
            }

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            var search = searchText.Trim().ToLower();

            var artists = context.Artists
                .Where(a => a.Name != null && a.Name.ToLower().Contains(search))
                .AsEnumerable()
                .OrderBy(a => a.Name!.ToLower() == search ? 0 : a.Name!.ToLower().StartsWith(search) ? 1 : 2)
                .Select(a => new
                {
                    a.ArtistId,
                    a.Name,
                    a.ArtistPopularity,
                    a.Followers,
                    a.Genres
                })
                .ToList();

            dgvArtists.DataSource = artists;
        }

        private void txtSearchArtist_TextChanged(object sender, EventArgs e)
        {
            SearchArtists(txtSearchArtist.Text);
        }

        private void btnClearSearchArtist_Click(object sender, EventArgs e)
        {
            txtSearchArtist.Clear();
        }

        private void LoadTrackArtists()
        {
            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            var trackArtists = context.TrackArtists
                .Select(ta => new
                {
                    ta.TrackId,
                    ta.ArtistId
                })
                .ToList();

            dgvTrackArtists.DataSource = trackArtists;
        }

        private void SearchTrackArtists(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                LoadTrackArtists();
                return;
            }

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            var search = searchText.Trim().ToLower();

            var trackArtists = context.TrackArtists
                .Where(ta => ta.TrackId.ToLower().Contains(search) || ta.ArtistId.ToLower().Contains(search))
                .Select(ta => new
                {
                    ta.TrackId,
                    ta.ArtistId
                })
                .ToList();

            dgvTrackArtists.DataSource = trackArtists;
        }

        private void txtSearchTrackArtist_TextChanged(object sender, EventArgs e)
        {
            SearchTrackArtists(txtSearchTrackArtist.Text);
        }

        private void btnClearSearchTrackArtist_Click(object sender, EventArgs e)
        {
            txtSearchTrackArtist.Clear();
        }

        private void LoadAudioFeatures()
        {
            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            var features = context.AudioFeatures
                .Select(f => new
                {
                    f.TrackId,
                    f.Chroma_1,
                    f.MEL_1,
                    f.MFCC_1,
                    f.ZCR,
                    f.entropy_energy,
                    f.spectral_centroid,
                    f.spectral_bandwith,
                    f.spectral_rollOff_max,
                    f.spectral_rollOff_min
                })
                .ToList();

            dgvAudioFeatures.DataSource = features;
        }

        private void SearchAudioFeatures(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                LoadAudioFeatures();
                return;
            }

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            var search = searchText.Trim().ToLower();

            var features = context.AudioFeatures
                .Where(f => f.TrackId.ToLower().Contains(search))
                .Select(f => new
                {
                    f.TrackId,
                    f.Chroma_1,
                    f.MEL_1,
                    f.MFCC_1,
                    f.ZCR,
                    f.entropy_energy,
                    f.spectral_centroid,
                    f.spectral_bandwith,
                    f.spectral_rollOff_max,
                    f.spectral_rollOff_min
                })
                .ToList();

            dgvAudioFeatures.DataSource = features;
        }

        private void txtSearchAudioFeatures_TextChanged(object sender, EventArgs e)
        {
            SearchAudioFeatures(txtSearchAudioFeatures.Text);
        }

        private void btnClearAudioFeatures_Click(object sender, EventArgs e)
        {
            txtSearchAudioFeatures.Clear();
        }

        private void LoadLyricsFeatures()
        {
            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            var features = context.LyricsFeatures
                .Select(f => new
                {
                    f.TrackId,
                    f.MeanSyllablesWord,
                    f.MeanWordsSentence,
                    f.NSentences,
                    f.NWords,
                    f.SentenceSimilarity,
                    f.VocabularyWealth
                })
                .ToList();

            dgvLyricsFeatures.DataSource = features;
        }

        private void SearchLyricsFeatures(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                LoadLyricsFeatures();
                return;
            }

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            var search = searchText.Trim().ToLower();

            var features = context.LyricsFeatures
                .Where(f => f.TrackId.ToLower().Contains(search))
                .Select(f => new
                {
                    f.TrackId,
                    f.MeanSyllablesWord,
                    f.MeanWordsSentence,
                    f.NSentences,
                    f.NWords,
                    f.SentenceSimilarity,
                    f.VocabularyWealth
                })
                .ToList();

            dgvLyricsFeatures.DataSource = features;
        }

        private void txtSearchLyricsFeatures_TextChanged(object sender, EventArgs e)
        {
            SearchLyricsFeatures(txtSearchLyricsFeatures.Text);
        }

        private void btnClearLyricsFeatures_Click(object sender, EventArgs e)
        {
            txtSearchLyricsFeatures.Clear();
        }

        private void btnAddTrack_Click(object sender, EventArgs e)
        {
            using var form = new TrackForm();

            if (form.ShowDialog(this) == DialogResult.OK)
                SearchTracks(txtSearchTrack.Text);
        }

        private void btnEditTrack_Click(object sender, EventArgs e)
        {
            if (dgvTracks.CurrentRow == null)
            {
                MessageBox.Show("Виберіть трек для редагування.");
                return;
            }

            var trackId = dgvTracks.CurrentRow.Cells["TrackId"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(trackId))
            {
                MessageBox.Show("Не вдалося отримати ID треку.");
                return;
            }

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var track = context.Tracks.FirstOrDefault(t => t.TrackId == trackId);

            if (track == null)
            {
                MessageBox.Show("Трек не знайдено.");
                return;
            }

            using var form = new TrackForm(track);

            if (form.ShowDialog(this) == DialogResult.OK)
                SearchTracks(txtSearchTrack.Text);
        }

        private void btnDeleteTrack_Click(object sender, EventArgs e)
        {
            if (dgvTracks.CurrentRow == null)
            {
                MessageBox.Show("Виберіть трек для видалення.");
                return;
            }

            var trackId = dgvTracks.CurrentRow.Cells["TrackId"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(trackId))
            {
                MessageBox.Show("Не вдалося отримати ID треку.");
                return;
            }

            var result = MessageBox.Show(
                "Ви дійсно хочете видалити цей трек?",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var track = context.Tracks.FirstOrDefault(t => t.TrackId == trackId);

            if (track == null)
            {
                MessageBox.Show("Трек не знайдено.");
                return;
            }

            context.Tracks.Remove(track);
            context.SaveChanges();

            SearchTracks(txtSearchTrack.Text);
            MessageBox.Show("Трек успішно видалено.");
        }

        private void btnAddAlbum_Click(object sender, EventArgs e)
        {
            using var form = new AlbumForm();

            if (form.ShowDialog(this) == DialogResult.OK)
                SearchAlbums(txtSearchAlbum.Text);
        }

        private void btnEditAlbum_Click(object sender, EventArgs e)
        {
            if (dgvAlbums.CurrentRow == null)
            {
                MessageBox.Show("Виберіть альбом для редагування.");
                return;
            }

            var albumId = dgvAlbums.CurrentRow.Cells["AlbumId"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(albumId))
            {
                MessageBox.Show("Не вдалося отримати ID альбому.");
                return;
            }

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var album = context.Albums.FirstOrDefault(a => a.AlbumId == albumId);

            if (album == null)
            {
                MessageBox.Show("Альбом не знайдено.");
                return;
            }

            using var form = new AlbumForm(album);

            if (form.ShowDialog(this) == DialogResult.OK)
                SearchAlbums(txtSearchAlbum.Text);
        }

        private void btnDeleteAlbum_Click(object sender, EventArgs e)
        {
            if (dgvAlbums.CurrentRow == null)
            {
                MessageBox.Show("Виберіть альбом для видалення.");
                return;
            }

            var albumId = dgvAlbums.CurrentRow.Cells["AlbumId"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(albumId))
            {
                MessageBox.Show("Не вдалося отримати ID альбому.");
                return;
            }

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var album = context.Albums.FirstOrDefault(a => a.AlbumId == albumId);

            if (album == null)
            {
                MessageBox.Show("Альбом не знайдено.");
                return;
            }

            bool hasTracks = context.Tracks.Any(t => t.AlbumId == albumId);

            if (hasTracks)
            {
                MessageBox.Show(
                    "Неможливо видалити цей альбом, оскільки до нього прив'язані треки.\nСпочатку потрібно змінити альбом для цих треків або видалити їх.",
                    "Видалення неможливе",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                "Ви дійсно хочете видалити цей альбом?",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            context.Albums.Remove(album);
            context.SaveChanges();

            SearchAlbums(txtSearchAlbum.Text);
            MessageBox.Show("Альбом успішно видалено.");
        }

        private void btnAddArtist_Click(object sender, EventArgs e)
        {
            using var form = new ArtistForm();

            if (form.ShowDialog(this) == DialogResult.OK)
                SearchArtists(txtSearchArtist.Text);
        }

        private void btnEditArtist_Click(object sender, EventArgs e)
        {
            if (dgvArtists.CurrentRow == null)
            {
                MessageBox.Show("Виберіть виконавця для редагування.");
                return;
            }

            var artistId = dgvArtists.CurrentRow.Cells["ArtistId"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(artistId))
            {
                MessageBox.Show("Не вдалося отримати ID виконавця.");
                return;
            }

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var artist = context.Artists.FirstOrDefault(a => a.ArtistId == artistId);

            if (artist == null)
            {
                MessageBox.Show("Виконавця не знайдено.");
                return;
            }

            using var form = new ArtistForm(artist);

            if (form.ShowDialog(this) == DialogResult.OK)
                SearchArtists(txtSearchArtist.Text);
        }

        private void btnDeleteArtist_Click(object sender, EventArgs e)
        {
            if (dgvArtists.CurrentRow == null)
            {
                MessageBox.Show("Виберіть виконавця для видалення.");
                return;
            }

            var artistId = dgvArtists.CurrentRow.Cells["ArtistId"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(artistId))
            {
                MessageBox.Show("Не вдалося отримати ID виконавця.");
                return;
            }

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var artist = context.Artists.FirstOrDefault(a => a.ArtistId == artistId);

            if (artist == null)
            {
                MessageBox.Show("Виконавця не знайдено.");
                return;
            }

            bool hasAlbums = context.Albums.Any(a => a.ArtistId == artistId);
            bool hasTrackLinks = context.TrackArtists.Any(ta => ta.ArtistId == artistId);

            if (hasAlbums || hasTrackLinks)
            {
                MessageBox.Show(
                    "Неможливо видалити виконавця, оскільки з ним пов'язані альбоми або треки.",
                    "Видалення неможливе",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                "Ви дійсно хочете видалити цього виконавця?",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            context.Artists.Remove(artist);
            context.SaveChanges();

            SearchArtists(txtSearchArtist.Text);
            MessageBox.Show("Виконавця успішно видалено.");
        }

        private void btnAddTrackArtist_Click(object sender, EventArgs e)
        {
            using var form = new TrackArtistForm();

            if (form.ShowDialog(this) == DialogResult.OK)
                LoadTrackArtists();
        }

        private void btnEditTrackArtist_Click(object sender, EventArgs e)
        {
            if (dgvTrackArtists.CurrentRow == null)
            {
                MessageBox.Show("Виберіть зв'язок для редагування.");
                return;
            }

            string? trackId = dgvTrackArtists.CurrentRow.Cells["TrackId"].Value?.ToString();
            string? artistId = dgvTrackArtists.CurrentRow.Cells["ArtistId"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(trackId) || string.IsNullOrWhiteSpace(artistId))
            {
                MessageBox.Show("Не вдалося отримати дані зв'язку.");
                return;
            }

            using var form = new TrackArtistForm(trackId, artistId);

            if (form.ShowDialog(this) == DialogResult.OK)
                LoadTrackArtists();
        }

        private void btnDeleteTrackArtist_Click(object sender, EventArgs e)
        {
            if (dgvTrackArtists.CurrentRow == null)
            {
                MessageBox.Show("Виберіть зв'язок для видалення.");
                return;
            }

            string? trackId = dgvTrackArtists.CurrentRow.Cells["TrackId"].Value?.ToString();
            string? artistId = dgvTrackArtists.CurrentRow.Cells["ArtistId"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(trackId) || string.IsNullOrWhiteSpace(artistId))
            {
                MessageBox.Show("Не вдалося отримати дані зв'язку.");
                return;
            }

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var trackArtist = context.TrackArtists.FirstOrDefault(ta =>
                ta.TrackId == trackId && ta.ArtistId == artistId);

            if (trackArtist == null)
            {
                MessageBox.Show("Зв'язок не знайдено.");
                return;
            }

            var result = MessageBox.Show(
                "Ви дійсно хочете видалити цей зв'язок?",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            context.TrackArtists.Remove(trackArtist);
            context.SaveChanges();

            LoadTrackArtists();
            MessageBox.Show("Зв'язок успішно видалено.");
        }

        private void btnAddAudioFeatures_Click(object sender, EventArgs e)
        {
            using var form = new AudioFeaturesForm();

            if (form.ShowDialog(this) == DialogResult.OK)
                LoadAudioFeatures();
        }

        private void btnEditAudioFeatures_Click(object sender, EventArgs e)
        {
            if (dgvAudioFeatures.CurrentRow == null)
            {
                MessageBox.Show("Виберіть аудіохарактеристики для редагування.");
                return;
            }

            string? trackId = dgvAudioFeatures.CurrentRow.Cells["TrackId"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(trackId))
            {
                MessageBox.Show("Не вдалося отримати ID треку.");
                return;
            }

            using var form = new AudioFeaturesForm(trackId);

            if (form.ShowDialog(this) == DialogResult.OK)
                LoadAudioFeatures();
        }

        private void btnDeleteAudioFeatures_Click(object sender, EventArgs e)
        {
            if (dgvAudioFeatures.CurrentRow == null)
            {
                MessageBox.Show("Виберіть аудіохарактеристики для видалення.");
                return;
            }

            string? trackId = dgvAudioFeatures.CurrentRow.Cells["TrackId"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(trackId))
            {
                MessageBox.Show("Не вдалося отримати ID треку.");
                return;
            }

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var features = context.AudioFeatures.FirstOrDefault(a => a.TrackId == trackId);

            if (features == null)
            {
                MessageBox.Show("Аудіохарактеристики не знайдено.");
                return;
            }

            var result = MessageBox.Show(
                "Ви дійсно хочете видалити аудіохарактеристики цього треку?",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            context.AudioFeatures.Remove(features);
            context.SaveChanges();

            LoadAudioFeatures();
            MessageBox.Show("Аудіохарактеристики успішно видалено.");
        }

        private void btnAddLyricsFeatures_Click(object sender, EventArgs e)
        {
            using var form = new LyricsFeaturesForm();

            if (form.ShowDialog(this) == DialogResult.OK)
                LoadLyricsFeatures();
        }

        private void btnEditLyricsFeatures_Click(object sender, EventArgs e)
        {
            if (dgvLyricsFeatures.CurrentRow == null)
            {
                MessageBox.Show("Виберіть текстові характеристики для редагування.");
                return;
            }

            string? trackId = dgvLyricsFeatures.CurrentRow.Cells["TrackId"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(trackId))
            {
                MessageBox.Show("Не вдалося отримати ID треку.");
                return;
            }

            using var form = new LyricsFeaturesForm(trackId);

            if (form.ShowDialog(this) == DialogResult.OK)
                LoadLyricsFeatures();
        }

        private void btnDeleteLyricsFeatures_Click(object sender, EventArgs e)
        {
            if (dgvLyricsFeatures.CurrentRow == null)
            {
                MessageBox.Show("Виберіть текстові характеристики для видалення.");
                return;
            }

            string? trackId = dgvLyricsFeatures.CurrentRow.Cells["TrackId"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(trackId))
            {
                MessageBox.Show("Не вдалося отримати ID треку.");
                return;
            }

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());
            var features = context.LyricsFeatures.FirstOrDefault(a => a.TrackId == trackId);

            if (features == null)
            {
                MessageBox.Show("Текстові характеристики не знайдено.");
                return;
            }

            var result = MessageBox.Show(
                "Ви дійсно хочете видалити текстові характеристики цього треку?",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            context.LyricsFeatures.Remove(features);
            context.SaveChanges();

            LoadLyricsFeatures();
            MessageBox.Show("Текстові характеристики успішно видалено.");
        }

        private void ApplySpotifyStyle()
        {
            Color background = Color.FromArgb(18, 18, 18);
            Color panelColor = Color.FromArgb(24, 24, 24);
            Color elementColor = Color.FromArgb(40, 40, 40);
            Color green = Color.FromArgb(30, 215, 96);
            Color white = Color.FromArgb(245, 245, 245);
            Color gray = Color.FromArgb(170, 170, 170);

            BackColor = background;
            ForeColor = white;
            Font = new Font("Segoe UI", 9F);
            Text = "MusicLibrary";

            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(900, 600);
            Size = new Size(1050, 700);

            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.DrawMode = TabDrawMode.Normal;
            tabControlMain.SizeMode = TabSizeMode.Normal;

            dgvTracks.Dock = DockStyle.Fill;

            foreach (TabPage page in tabControlMain.TabPages)
            {
                page.BackColor = background;
                page.ForeColor = white;
            }

            Panel[] panels = { panel1, panel2, panel3, panel4, panel5, panel6 };

            foreach (Panel panel in panels)
            {
                panel.BackColor = panelColor;
            }


            Button[] buttons = {
    btnImportArtists, btnImportAlbums, btnImportTracks,
    btnImportTrackArtists, btnImportLyricsFeatures, btnImportAudioFeatures,
    btnAddTrack, btnEditTrack, btnDeleteTrack, btnRefreshTracks,
    btnAddAlbum, btnEditAlbum, btnDeleteAlbum,
    btnAddArtist, btnEditArtist, btnDeleteArtist,
    btnAddTrackArtist, btnEditTrackArtist, btnDeleteTrackArtist,
    btnAddAudioFeatures, btnEditAudioFeatures, btnDeleteAudioFeatures,
    btnAddLyricsFeatures, btnEditLyricsFeatures, btnDeleteLyricsFeatures,
    btnClearSearchTrack, btnClearSearchAlbum,
    btnClearSearchArtist, btnClearSearchTrackArtist,
    btnClearAudioFeatures, btnClearLyricsFeatures,
    button3, button6, button9, button12, button15
};

            foreach (Button button in buttons)
            {
                button.FlatStyle = FlatStyle.Standard;
                button.UseVisualStyleBackColor = true;
                button.ForeColor = SystemColors.ControlText;
                button.Font = new Font("Segoe UI", 9F);
                button.Cursor = Cursors.Hand;
            }

            TextBox[] textBoxes =
            {
        txtSearchTrack, txtSearchAlbum, txtSearchArtist,
        txtSearchTrackArtist, txtSearchAudioFeatures,
        txtSearchLyricsFeatures
    };

            foreach (TextBox textBox in textBoxes)
            {
                textBox.BackColor = elementColor;
                textBox.ForeColor = white;
                textBox.BorderStyle = BorderStyle.FixedSingle;
                textBox.Font = new Font("Segoe UI", 9F);
            }

            DataGridView[] grids =
            {
        dgvTracks, dgvAlbums, dgvArtists,
        dgvTrackArtists, dgvAudioFeatures, dgvLyricsFeatures
    };

            foreach (DataGridView grid in grids)
            {
                grid.BackgroundColor = background;
                grid.BorderStyle = BorderStyle.None;
                grid.GridColor = Color.FromArgb(55, 55, 55);
                grid.EnableHeadersVisualStyles = false;
                grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                grid.RowHeadersVisible = false;
                grid.ColumnHeadersHeight = 42;
                grid.RowTemplate.Height = 34;

                grid.ColumnHeadersDefaultCellStyle.BackColor = panelColor;
                grid.ColumnHeadersDefaultCellStyle.ForeColor = green;
                grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = panelColor;
                grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = green;

                grid.DefaultCellStyle.BackColor = background;
                grid.DefaultCellStyle.ForeColor = white;
                grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(35, 90, 55);
                grid.DefaultCellStyle.SelectionForeColor = white;
                grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
                grid.DefaultCellStyle.Padding = new Padding(5);

                grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(28, 28, 28);
                grid.AlternatingRowsDefaultCellStyle.ForeColor = white;
            }
        }

        private void tabControlMain_DrawItem(object? sender, DrawItemEventArgs e)
        {
            TabPage page = tabControlMain.TabPages[e.Index];
            bool selected = e.Index == tabControlMain.SelectedIndex;

            Color backColor = selected
                ? Color.FromArgb(30, 215, 96)
                : Color.FromArgb(24, 24, 24);

            Color textColor = selected
                ? Color.FromArgb(18, 18, 18)
                : Color.FromArgb(190, 190, 190);

            using SolidBrush brush = new SolidBrush(backColor);
            e.Graphics.FillRectangle(brush, e.Bounds);

            TextRenderer.DrawText(
                e.Graphics,
                page.Text,
                new Font("Segoe UI", 9F, FontStyle.Bold),
                e.Bounds,
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            );
        }
    }
}
