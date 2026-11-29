using MusicLibrary.Domain.Entities;
using MusicLibrary.Services.Interfaces;
using System.Globalization;
using System.Linq;

namespace MusicLibrary.UI
{
    public partial class TrackForm : Form
    {
        private ITrackService _trackService = null!;
        private IAlbumService _albumService = null!;
        private string? _trackId;

        public TrackForm()
        {
            InitializeComponent();
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        public TrackForm(ITrackService trackService, IAlbumService albumService, Track? track = null) : this()
        {
            _trackService = trackService;
            _albumService = albumService;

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
        }

        private void LoadAlbums()
        {
            var albums = _albumService.GetAllAlbums()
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

            string albumId = cmbAlbum.SelectedValue.ToString()!;

            Track track;

            if (_trackId == null)
            {
                string newTrackId = txtTrackId.Text.Trim();

                if (_trackService.GetTrackById(newTrackId) != null)
                {
                    MessageBox.Show("Трек із таким ID вже існує.");
                    return;
                }

                track = new Track
                {
                    TrackId = newTrackId
                };
            }
            else
            {
                track = _trackService.GetTrackById(_trackId)!;

                if (track == null)
                {
                    MessageBox.Show("Трек не знайдено.");
                    return;
                }
            }

            track.Name = txtName.Text.Trim();
            track.AlbumId = albumId;
            track.Popularity = popularity;
            track.DurationMs = durationMs;
            track.Danceability = danceability;
            track.Energy = energy;

            if (_trackId == null)
                _trackService.AddTrack(track);
            else
                _trackService.UpdateTrack(track);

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
