using MusicLibrary.Data.Context;
using MusicLibrary.Domain.Entities;
using System.Reflection;

namespace MusicLibrary.UI
{
    public partial class AudioFeaturesForm : Form
    {
        private readonly string? _trackId;
        private readonly bool _isEdit;

        public AudioFeaturesForm(string? trackId = null)
        {
            InitializeComponent();

            _trackId = trackId;
            _isEdit = trackId != null;

            LoadTracks();

            if (_isEdit)
            {
                cmbTrack.SelectedValue = _trackId;
                cmbTrack.Enabled = false;
                LoadFeatures();
            }
            else
            {
                LoadEmptyFeatures();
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

        private void LoadEmptyFeatures()
        {
            var properties = typeof(AudioFeatures).GetProperties()
                .Where(p => p.Name != nameof(AudioFeatures.TrackId) &&
                            p.Name != nameof(AudioFeatures.Track) &&
                            p.PropertyType == typeof(double?))
                .OrderBy(p => p.Name)
                .ToList();

            dgvFeatures.Columns.Clear();
            dgvFeatures.Rows.Clear();

            dgvFeatures.Columns.Add("FeatureName", "Характеристика");
            dgvFeatures.Columns.Add("FeatureValue", "Значення");

            foreach (var property in properties)
            {
                dgvFeatures.Rows.Add(property.Name, "");
            }

            dgvFeatures.Columns["FeatureName"]!.ReadOnly = true;
            dgvFeatures.Columns["FeatureName"]!.Width = 200;
        }

        private void LoadFeatures()
        {
            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            var features = context.AudioFeatures.FirstOrDefault(a => a.TrackId == _trackId);

            if (features == null)
            {
                LoadEmptyFeatures();
                return;
            }

            var properties = typeof(AudioFeatures).GetProperties()
                .Where(p => p.Name != nameof(AudioFeatures.TrackId) &&
                            p.Name != nameof(AudioFeatures.Track) &&
                            p.PropertyType == typeof(double?))
                .OrderBy(p => p.Name)
                .ToList();

            dgvFeatures.Columns.Clear();
            dgvFeatures.Rows.Clear();

            dgvFeatures.Columns.Add("FeatureName", "Характеристика");
            dgvFeatures.Columns.Add("FeatureValue", "Значення");

            foreach (var property in properties)
            {
                var value = property.GetValue(features);
                dgvFeatures.Rows.Add(property.Name, value?.ToString());
            }

            dgvFeatures.Columns["FeatureName"]!.ReadOnly = true;
            dgvFeatures.Columns["FeatureName"]!.Width = 200;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (cmbTrack.SelectedValue == null)
            {
                MessageBox.Show("Виберіть трек.");
                return;
            }

            string trackId = cmbTrack.SelectedValue.ToString()!;

            using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

            AudioFeatures? features = context.AudioFeatures.FirstOrDefault(a => a.TrackId == trackId);

            if (!_isEdit && features != null)
            {
                MessageBox.Show("Для цього треку характеристики вже існують.");
                return;
            }

            if (_isEdit && features == null)
            {
                MessageBox.Show("Характеристики не знайдено.");
                return;
            }

            if (features == null)
            {
                features = new AudioFeatures { TrackId = trackId };
                context.AudioFeatures.Add(features);
            }

            foreach (DataGridViewRow row in dgvFeatures.Rows)
            {
                string propertyName = row.Cells["FeatureName"].Value?.ToString() ?? "";
                string textValue = row.Cells["FeatureValue"].Value?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(textValue))
                {
                    continue;
                }

                if (!double.TryParse(textValue, System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out double value))
                {
                    MessageBox.Show($"Некоректне значення для {propertyName}.");
                    return;
                }

                var property = typeof(AudioFeatures).GetProperty(propertyName);

                property?.SetValue(features, value);
            }

            context.SaveChanges();

            MessageBox.Show("Аудіохарактеристики збережено.");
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
