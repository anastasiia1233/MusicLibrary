
using MusicLibrary.Data.Context;
using MusicLibrary.Domain.Entities;
using System.Globalization;
using System.Xml.Linq;

namespace MusicLibrary.UI
{
    public partial class TrackForm : Form
    {
        private readonly string? _trackId;

        public TrackForm(Track? track = null)
        {
            InitializeComponent();
            LoadAlbums();

            _trackId = track?.TrackId;

            if (track != null)
            {
                txtTrackId.Text = track.TrackId;
                txtTrackId.ReadOnly = true;
                txtName.Text = track.Name;
                cmbAlbum.SelectedValue = track.AlbumId;
                txtPopularity.Text = track.Popularity?.ToString();
                txtDurationMs.Text = track.DurationMs?.ToString();
                txtDanceability.Text = track.Danceability?.ToString(CultureInfo.CurrentCulture);
                txtEnergy.Text = track.Energy?.ToString(CultureInfo.CurrentCulture);
            }

            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private void LoadAlbums()
        {
            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            var albums = context.Albums
                .OrderBy(a => a.Name)
                .Select(a => new
                {
                    a.AlbumId,
                    a.Name
                })
                .ToList();

            cmbAlbum.DataSource = albums;
            cmbAlbum.DisplayMember = "Name";
            cmbAlbum.ValueMember = "AlbumId";
            cmbAlbum.SelectedIndex = -1;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTrackId.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Заповніть ID треку та назву.");
                return;
            }

            if (cmbAlbum.SelectedValue == null)
            {
                MessageBox.Show("Виберіть альбом.");
                return;
            }

            int? popularity = null;
            int? durationMs = null;
            double? danceability = null;
            double? energy = null;

            if (!string.IsNullOrWhiteSpace(txtPopularity.Text))
            {
                if (!int.TryParse(txtPopularity.Text, out int value) || value < 0 || value > 100)
                {
                    MessageBox.Show("Популярність повинна бути числом від 0 до 100.");
                    return;
                }

                popularity = value;
            }

            if (!string.IsNullOrWhiteSpace(txtDurationMs.Text))
            {
                if (!int.TryParse(txtDurationMs.Text, out int value) || value < 0)
                {
                    MessageBox.Show("Тривалість повинна бути невід'ємним цілим числом.");
                    return;
                }

                durationMs = value;
            }

            if (!string.IsNullOrWhiteSpace(txtDanceability.Text))
            {
                if (!double.TryParse(txtDanceability.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double value) || value < 0 || value > 1)
                {
                    MessageBox.Show("Танцювальність повинна бути числом від 0 до 1.");
                    return;
                }

                danceability = value;
            }

            if (!string.IsNullOrWhiteSpace(txtEnergy.Text))
            {
                if (!double.TryParse(txtEnergy.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double value) || value < 0 || value > 1)
                {
                    MessageBox.Show("Енергійність повинна бути числом від 0 до 1.");
                    return;
                }

                energy = value;
            }

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            string albumId = cmbAlbum.SelectedValue.ToString()!;

            Track track;

            if (_trackId == null)
            {
                if (context.Tracks.Any(t => t.TrackId == txtTrackId.Text.Trim()))
                {
                    MessageBox.Show("Трек із таким ID вже існує.");
                    return;
                }

                track = new Track
                {
                    TrackId = txtTrackId.Text.Trim()
                };

                context.Tracks.Add(track);
            }
            else
            {
                track = context.Tracks.First(t => t.TrackId == _trackId);
            }

            track.Name = txtName.Text.Trim();
            track.AlbumId = albumId;
            track.Popularity = popularity;
            track.DurationMs = durationMs;
            track.Danceability = danceability;
            track.Energy = energy;

            context.SaveChanges();

            MessageBox.Show("Дані треку збережено.");
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
