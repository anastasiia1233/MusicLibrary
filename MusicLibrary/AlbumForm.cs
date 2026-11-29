using MusicLibrary.Domain.Entities;
using MusicLibrary.Services.Interfaces;
using System.Linq;

namespace MusicLibrary.UI
{
    public partial class AlbumForm : Form
    {
        private IAlbumService _albumService = null!;
        private IArtistService _artistService = null!;
        private string? _albumId;

        public AlbumForm()
        {
            InitializeComponent();
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        public AlbumForm(IAlbumService albumService, IArtistService artistService, Album? album = null) : this()
        {
            _albumService = albumService;
            _artistService = artistService;

            LoadArtists();

            _albumId = album?.AlbumId;

            if (album != null)
            {
                txtAlbumId.Text = album.AlbumId;
                txtAlbumId.ReadOnly = true;
                txtName.Text = album.Name;
                cmbArtist.SelectedValue = album.ArtistId;
                txtAlbumType.Text = album.AlbumType;
                txtReleaseDate.Text = album.ReleaseDate;
                txtTotalTracks.Text = album.TotalTracks?.ToString();
            }
        }

        private void LoadArtists()
        {
            var artists = _artistService.GetAllArtists()
                .OrderBy(a => a.Name)
                .Select(a => new
                {
                    a.ArtistId,
                    a.Name
                })
                .ToList();

            cmbArtist.DataSource = artists;
            cmbArtist.DisplayMember = "Name";
            cmbArtist.ValueMember = "ArtistId";
            cmbArtist.SelectedIndex = -1;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAlbumId.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Заповніть ID альбому та назву.");
                return;
            }

            if (cmbArtist.SelectedValue == null)
            {
                MessageBox.Show("Виберіть виконавця.");
                return;
            }

            int? totalTracks = null;

            if (!string.IsNullOrWhiteSpace(txtTotalTracks.Text))
            {
                if (!int.TryParse(txtTotalTracks.Text, out int value) || value < 0)
                {
                    MessageBox.Show("Кількість треків повинна бути невід'ємним цілим числом.");
                    return;
                }

                totalTracks = value;
            }

            string artistId = cmbArtist.SelectedValue.ToString()!;

            Album album;

            if (_albumId == null)
            {
                string newAlbumId = txtAlbumId.Text.Trim();

                if (_albumService.GetAlbumById(newAlbumId) != null)
                {
                    MessageBox.Show("Альбом із таким ID вже існує.");
                    return;
                }

                album = new Album
                {
                    AlbumId = newAlbumId
                };
            }
            else
            {
                album = _albumService.GetAlbumById(_albumId)!;

                if (album == null)
                {
                    MessageBox.Show("Альбом не знайдено.");
                    return;
                }
            }

            album.Name = txtName.Text.Trim();
            album.ArtistId = artistId;
            album.AlbumType = txtAlbumType.Text.Trim();
            album.ReleaseDate = txtReleaseDate.Text.Trim();
            album.TotalTracks = totalTracks;

            if (_albumId == null)
                _albumService.AddAlbum(album);
            else
                _albumService.UpdateAlbum(album);

            MessageBox.Show("Дані альбому збережено.");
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
