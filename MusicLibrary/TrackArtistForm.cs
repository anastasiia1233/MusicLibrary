using MusicLibrary.Data.Context;
using MusicLibrary.Domain.Entities;

namespace MusicLibrary.UI
{
    public partial class TrackArtistForm : Form
    {
        private readonly string? _oldTrackId;
        private readonly string? _oldArtistId;

        public TrackArtistForm(string? trackId = null, string? artistId = null)
        {
            InitializeComponent();

            _oldTrackId = trackId;
            _oldArtistId = artistId;

            LoadTracks();
            LoadArtists();

            if (_oldTrackId != null && _oldArtistId != null)
            {
                cmbTrack.SelectedValue = _oldTrackId;
                cmbArtist.SelectedValue = _oldArtistId;
            }

            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private void LoadTracks()
        {
            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            var tracks = context.Tracks
                .OrderBy(t => t.Name)
                .Select(t => new { t.TrackId, t.Name })
                .ToList();

            cmbTrack.DataSource = tracks;
            cmbTrack.DisplayMember = "Name";
            cmbTrack.ValueMember = "TrackId";
            cmbTrack.SelectedIndex = -1;
        }

        private void LoadArtists()
        {
            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            var artists = context.Artists
                .OrderBy(a => a.Name)
                .Select(a => new { a.ArtistId, a.Name })
                .ToList();

            cmbArtist.DataSource = artists;
            cmbArtist.DisplayMember = "Name";
            cmbArtist.ValueMember = "ArtistId";
            cmbArtist.SelectedIndex = -1;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (cmbTrack.SelectedValue == null || cmbArtist.SelectedValue == null)
            {
                MessageBox.Show("Виберіть трек та виконавця.");
                return;
            }

            string trackId = cmbTrack.SelectedValue.ToString()!;
            string artistId = cmbArtist.SelectedValue.ToString()!;

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            bool alreadyExists = context.TrackArtists.Any(ta =>
                ta.TrackId == trackId &&
                ta.ArtistId == artistId &&
                (ta.TrackId != _oldTrackId || ta.ArtistId != _oldArtistId));

            if (alreadyExists)
            {
                MessageBox.Show("Такий зв'язок між треком і виконавцем уже існує.");
                return;
            }

            if (_oldTrackId != null && _oldArtistId != null)
            {
                var oldRelation = context.TrackArtists.FirstOrDefault(ta =>
                    ta.TrackId == _oldTrackId && ta.ArtistId == _oldArtistId);

                if (oldRelation == null)
                {
                    MessageBox.Show("Зв'язок не знайдено.");
                    return;
                }

                context.TrackArtists.Remove(oldRelation);
            }

            context.TrackArtists.Add(new TrackArtist
            {
                TrackId = trackId,
                ArtistId = artistId
            });

            context.SaveChanges();

            MessageBox.Show("Зв'язок успішно збережено.");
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
