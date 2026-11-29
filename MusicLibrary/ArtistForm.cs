using MusicLibrary.Domain.Entities;
using MusicLibrary.Services.Interfaces;

namespace MusicLibrary.UI
{
    public partial class ArtistForm : Form
    {
        private IArtistService _artistService = null!;
        private string? _artistId;

        public ArtistForm()
        {
            InitializeComponent();
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        public ArtistForm(IArtistService artistService, Artist? artist = null) : this()
        {
            _artistService = artistService;

            _artistId = artist?.ArtistId;

            if (artist != null)
            {
                txtArtistId.Text = artist.ArtistId;
                txtArtistId.ReadOnly = true;
                txtName.Text = artist.Name;
                txtPopularity.Text = artist.ArtistPopularity?.ToString();
                txtFollowers.Text = artist.Followers?.ToString();
                txtGenres.Text = artist.Genres;
            }
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtArtistId.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Заповніть ID виконавця та ім'я.");
                return;
            }

            int? popularity = null;
            long? followers = null;

            if (!string.IsNullOrWhiteSpace(txtPopularity.Text))
            {
                if (!int.TryParse(txtPopularity.Text, out int value) || value < 0 || value > 100)
                {
                    MessageBox.Show("Популярність повинна бути числом від 0 до 100.");
                    return;
                }

                popularity = value;
            }

            if (!string.IsNullOrWhiteSpace(txtFollowers.Text))
            {
                if (!long.TryParse(txtFollowers.Text, out long value) || value < 0)
                {
                    MessageBox.Show("Кількість підписників повинна бути невід'ємним цілим числом.");
                    return;
                }

                followers = value;
            }

            Artist artist;

            if (_artistId == null)
            {
                string newArtistId = txtArtistId.Text.Trim();

                if (_artistService.GetArtistById(newArtistId) != null)
                {
                    MessageBox.Show("Виконавець із таким ID вже існує.");
                    return;
                }

                artist = new Artist
                {
                    ArtistId = newArtistId
                };
            }
            else
            {
                artist = _artistService.GetArtistById(_artistId)!;

                if (artist == null)
                {
                    MessageBox.Show("Виконавця не знайдено.");
                    return;
                }
            }

            artist.Name = txtName.Text.Trim();
            artist.ArtistPopularity = popularity;
            artist.Followers = followers;
            artist.Genres = string.IsNullOrWhiteSpace(txtGenres.Text) ? null : txtGenres.Text.Trim();

            if (_artistId == null)
                _artistService.AddArtist(artist);
            else
                _artistService.UpdateArtist(artist);

            MessageBox.Show("Дані виконавця збережено.");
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
