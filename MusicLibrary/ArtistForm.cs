using MusicLibrary.Data.Context;
using MusicLibrary.Domain.Entities;

namespace MusicLibrary.UI
{
    public partial class ArtistForm : Form
    {
        private readonly string? _artistId;

        public ArtistForm(Artist? artist = null)
        {
            InitializeComponent();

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

            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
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

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            Artist artist;

            if (_artistId == null)
            {
                if (context.Artists.Any(a => a.ArtistId == txtArtistId.Text.Trim()))
                {
                    MessageBox.Show("Виконавець із таким ID вже існує.");
                    return;
                }

                artist = new Artist
                {
                    ArtistId = txtArtistId.Text.Trim()
                };

                context.Artists.Add(artist);
            }
            else
            {
                artist = context.Artists.FirstOrDefault(a => a.ArtistId == _artistId)!;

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

            context.SaveChanges();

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
