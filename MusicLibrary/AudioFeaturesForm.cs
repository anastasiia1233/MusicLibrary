using MusicLibrary.Domain.Entities;
using MusicLibrary.Services.Interfaces;
using System.Reflection;
using System.Globalization;

namespace MusicLibrary.UI
{
    public partial class AudioFeaturesForm : Form
    {
        private IAudioFeaturesService _audioFeaturesService = null!;
        private ITrackService _trackService = null!;
        private string? _trackId;
        private bool _isEdit;

        public AudioFeaturesForm()
        {
            InitializeComponent();
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        public AudioFeaturesForm(
            IAudioFeaturesService audioFeaturesService,
            ITrackService trackService,
            string? trackId = null) : this()
        {
            _audioFeaturesService = audioFeaturesService;
            _trackService = trackService;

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
            var features = _audioFeaturesService.GetByTrackId(_trackId!);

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

            AudioFeatures? features = _audioFeaturesService.GetByTrackId(trackId);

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
            }

            foreach (DataGridViewRow row in dgvFeatures.Rows)
            {
                string propertyName = row.Cells["FeatureName"].Value?.ToString() ?? "";
                string textValue = row.Cells["FeatureValue"].Value?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(textValue))
                    continue;

                if (!double.TryParse(textValue, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double value))
                {
                    MessageBox.Show($"Некоректне значення для {propertyName}.");
                    return;
                }

                var property = typeof(AudioFeatures).GetProperty(propertyName);
                property?.SetValue(features, value);
            }

            if (_isEdit)
                _audioFeaturesService.Update(features);
            else
                _audioFeaturesService.Add(features);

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
