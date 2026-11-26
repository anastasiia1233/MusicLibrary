
using MusicLibrary.Data.Context;
using MusicLibrary.Domain.Entities;
using System.Globalization;

namespace MusicLibrary.UI
{
    public partial class AlbumForm : Form
    {
        private readonly string? _albumId;

        public AlbumForm(Album? album = null)
        {
            InitializeComponent();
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

            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private void LoadArtists()
        {
            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            var artists = context.Artists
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

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            string artistId = cmbArtist.SelectedValue.ToString()!;

            Album album;

            if (_albumId == null)
            {
                if (context.Albums.Any(a => a.AlbumId == txtAlbumId.Text.Trim()))
                {
                    MessageBox.Show("Альбом із таким ID вже існує.");
                    return;
                }

                album = new Album
                {
                    AlbumId = txtAlbumId.Text.Trim()
                };

                context.Albums.Add(album);
            }
            else
            {
                album = context.Albums.First(a => a.AlbumId == _albumId);
            }

            album.Name = txtName.Text.Trim();
            album.ArtistId = artistId;
            album.AlbumType = txtAlbumType.Text.Trim();
            album.ReleaseDate = txtReleaseDate.Text.Trim();
            album.TotalTracks = totalTracks;

            context.SaveChanges();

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
