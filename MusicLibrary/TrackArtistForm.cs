using MusicLibrary.Domain.Entities;
using MusicLibrary.Services.Interfaces;

namespace MusicLibrary.UI
{
    public partial class TrackArtistForm : Form
    {
        private ITrackArtistService _trackArtistService = null!;
        private ITrackService _trackService = null!;
        private IArtistService _artistService = null!;
        private string? _oldTrackId;
        private string? _oldArtistId;

        public TrackArtistForm()
        {
            InitializeComponent();
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        public TrackArtistForm(
            ITrackArtistService trackArtistService,
            ITrackService trackService,
            IArtistService artistService,
            string? trackId = null,
            string? artistId = null) : this()
        {
            _trackArtistService = trackArtistService;
            _trackService = trackService;
            _artistService = artistService;

            _oldTrackId = trackId;
            _oldArtistId = artistId;

            LoadTracks();
            LoadArtists();

            if (_oldTrackId != null && _oldArtistId != null)
            {
                cmbTrack.SelectedValue = _oldTrackId;
                cmbArtist.SelectedValue = _oldArtistId;
            }
        }

        private void LoadTracks()
        {
            var tracks = _trackService.GetAllTracks()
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
            var artists = _artistService.GetAllArtists()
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

            try
            {
                if (_oldTrackId != null && _oldArtistId != null)
                {
                    _trackArtistService.UpdateRelation(
                        _oldTrackId,
                        _oldArtistId,
                        trackId,
                        artistId);
                }
                else
                {
                    bool alreadyExists = _trackArtistService.GetAll()
                        .Any(ta => ta.TrackId == trackId && ta.ArtistId == artistId);

                    if (alreadyExists)
                    {
                        MessageBox.Show("Такий зв'язок між треком і виконавцем уже існує.");
                        return;
                    }

                    _trackArtistService.Add(new TrackArtist
                    {
                        TrackId = trackId,
                        ArtistId = artistId
                    });
                }

                MessageBox.Show("Зв'язок успішно збережено.");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося зберегти зв'язок: " + ex.Message);
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
