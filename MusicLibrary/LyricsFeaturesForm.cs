using MusicLibrary.Domain.Entities;
using MusicLibrary.Services.Interfaces;
using System.Globalization;

namespace MusicLibrary.UI
{
    public partial class LyricsFeaturesForm : Form
    {
        private ILyricsFeaturesService _lyricsFeaturesService = null!;
        private ITrackService _trackService = null!;
        private string? _trackId;
        private bool _isEdit;

        public LyricsFeaturesForm()
        {
            InitializeComponent();
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        public LyricsFeaturesForm(
            ILyricsFeaturesService lyricsFeaturesService,
            ITrackService trackService,
            string? trackId = null) : this()
        {
            _lyricsFeaturesService = lyricsFeaturesService;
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

        private void LoadFeatures()
        {
            var features = _lyricsFeaturesService.GetByTrackId(_trackId!);

            if (features == null)
            {
                MessageBox.Show("Текстові характеристики не знайдено.");
                Close();
                return;
            }

            txtMeanSyllablesWord.Text = features.MeanSyllablesWord?.ToString(CultureInfo.InvariantCulture);
            txtMeanWordsSentence.Text = features.MeanWordsSentence?.ToString(CultureInfo.InvariantCulture);
            txtNSentences.Text = features.NSentences?.ToString();
            txtNWords.Text = features.NWords?.ToString();
            txtSentenceSimilarity.Text = features.SentenceSimilarity?.ToString(CultureInfo.InvariantCulture);
            txtVocabularyWealth.Text = features.VocabularyWealth?.ToString(CultureInfo.InvariantCulture);
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (cmbTrack.SelectedValue == null)
            {
                MessageBox.Show("Виберіть трек.");
                return;
            }

            double? meanSyllablesWord = null;
            double? meanWordsSentence = null;
            int? nSentences = null;
            int? nWords = null;
            double? sentenceSimilarity = null;
            double? vocabularyWealth = null;

            if (!TryReadDouble(txtMeanSyllablesWord.Text, out meanSyllablesWord) ||
                !TryReadDouble(txtMeanWordsSentence.Text, out meanWordsSentence) ||
                !TryReadInt(txtNSentences.Text, out nSentences) ||
                !TryReadInt(txtNWords.Text, out nWords) ||
                !TryReadDouble(txtSentenceSimilarity.Text, out sentenceSimilarity) ||
                !TryReadDouble(txtVocabularyWealth.Text, out vocabularyWealth))
            {
                MessageBox.Show("Перевірте введені значення. Дробові числа вводьте через крапку, цілі — без дробової частини.");
                return;
            }

            if (nSentences < 0 || nWords < 0)
            {
                MessageBox.Show("Кількість речень і слів не може бути від'ємною.");
                return;
            }

            string trackId = cmbTrack.SelectedValue.ToString()!;

            LyricsFeatures? features = _lyricsFeaturesService.GetByTrackId(trackId);

            if (!_isEdit && features != null)
            {
                MessageBox.Show("Для цього треку текстові характеристики вже існують.");
                return;
            }

            if (_isEdit && features == null)
            {
                MessageBox.Show("Текстові характеристики не знайдено.");
                return;
            }

            if (features == null)
                features = new LyricsFeatures { TrackId = trackId };

            features.MeanSyllablesWord = meanSyllablesWord;
            features.MeanWordsSentence = meanWordsSentence;
            features.NSentences = nSentences;
            features.NWords = nWords;
            features.SentenceSimilarity = sentenceSimilarity;
            features.VocabularyWealth = vocabularyWealth;

            if (_isEdit)
                _lyricsFeaturesService.Update(features);
            else
                _lyricsFeaturesService.Add(features);

            MessageBox.Show("Текстові характеристики збережено.");
            DialogResult = DialogResult.OK;
            Close();
        }

        private bool TryReadDouble(string text, out double? value)
        {
            value = null;

            if (string.IsNullOrWhiteSpace(text))
                return true;

            if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double result))
                return false;

            value = result;
            return true;
        }

        private bool TryReadInt(string text, out int? value)
        {
            value = null;

            if (string.IsNullOrWhiteSpace(text))
                return true;

            if (!int.TryParse(text, out int result))
                return false;

            value = result;
            return true;
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
