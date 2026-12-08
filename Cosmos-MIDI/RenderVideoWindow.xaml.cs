using Microsoft.Win32;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Cosmos
{
    public sealed class RenderVideoRequest
    {
        public string MidiPath { get; set; }
        public string FfmpegPath { get; set; }
        public string AudioPath { get; set; }
        public string OutputPath { get; set; }
        public int FrameRate { get; set; }
    }

    public sealed class RenderVideoProgress
    {
        public int Percent { get; set; }
        public string Message { get; set; }
    }

    public partial class RenderVideoWindow : Window
    {
        readonly Func<RenderVideoRequest, IProgress<RenderVideoProgress>, CancellationToken, Task> renderHandler;
        CancellationTokenSource cancellation;
        bool isRendering;

        public RenderVideoWindow(string currentMidi, Func<RenderVideoRequest, IProgress<RenderVideoProgress>, CancellationToken, Task> handler)
        {
            InitializeComponent();
            renderHandler = handler;
            midiPath.Text = currentMidi ?? "";
            outputPath.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "Cosmos.mp4");
            Closing += RenderVideoWindow_Closing;
        }

        private void BrowseMidi_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog { Title = "Выберите MIDI-файл", Filter = "MIDI files (*.mid;*.midi)|*.mid;*.midi|All files (*.*)|*.*" };
            if (dialog.ShowDialog(this) == true) midiPath.Text = dialog.FileName;
        }

        private void BrowseFfmpeg_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog { Title = "Выберите ffmpeg.exe", Filter = "ffmpeg.exe|ffmpeg.exe|Applications (*.exe)|*.exe" };
            if (dialog.ShowDialog(this) == true) ffmpegPath.Text = dialog.FileName;
        }

        private void BrowseAudio_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog { Title = "Выберите аудиодорожку", Filter = "Audio files|*.wav;*.mp3;*.flac;*.ogg;*.m4a;*.aac;*.opus|All files (*.*)|*.*" };
            if (dialog.ShowDialog(this) == true) audioPath.Text = dialog.FileName;
        }

        private void BrowseOutput_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Title = "Сохранить видео Cosmos",
                Filter = "MP4 video (*.mp4)|*.mp4",
                DefaultExt = ".mp4",
                AddExtension = true,
                FileName = "Cosmos.mp4",
                OverwritePrompt = true
            };
            if (dialog.ShowDialog(this) == true) outputPath.Text = dialog.FileName;
        }

        private async void Render_Click(object sender, RoutedEventArgs e)
        {
            var request = new RenderVideoRequest
            {
                MidiPath = midiPath.Text.Trim(),
                FfmpegPath = ffmpegPath.Text.Trim(),
                AudioPath = audioPath.Text.Trim(),
                OutputPath = outputPath.Text.Trim(),
                FrameRate = int.Parse(((ComboBoxItem)frameRate.SelectedItem).Tag.ToString())
            };

            if (!File.Exists(request.MidiPath)) { SetError("Укажите существующий MIDI-файл."); return; }
            if (!File.Exists(request.FfmpegPath)) { SetError("Выберите ffmpeg.exe."); return; }
            if (!File.Exists(request.AudioPath)) { SetError("Выберите аудиодорожку, созданную из этого MIDI."); return; }
            if (String.IsNullOrWhiteSpace(request.OutputPath) || !String.Equals(Path.GetExtension(request.OutputPath), ".mp4", StringComparison.OrdinalIgnoreCase))
            { SetError("Укажите путь сохранения с расширением .mp4."); return; }
            if (!Directory.Exists(Path.GetDirectoryName(Path.GetFullPath(request.OutputPath)))) { SetError("Папка для сохранения видео не найдена."); return; }
            if (String.Equals(Path.GetFullPath(request.OutputPath), Path.GetFullPath(request.AudioPath), StringComparison.OrdinalIgnoreCase) ||
                String.Equals(Path.GetFullPath(request.OutputPath), Path.GetFullPath(request.MidiPath), StringComparison.OrdinalIgnoreCase))
            { SetError("Путь видео должен отличаться от MIDI- и аудиофайлов."); return; }
            if (File.Exists(request.OutputPath) && MessageBox.Show(this, "Файл уже существует. Перезаписать его?", "Cosmos — Render to Video", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

            isRendering = true;
            cancellation = new CancellationTokenSource();
            SetInputsEnabled(false);
            renderButton.IsEnabled = false;
            cancelButton.Content = "Отменить";
            statusText.Text = "Подготовка MIDI и видеокадров…";
            statusText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(183, 172, 201));
            renderProgress.Value = 0;

            var progress = new Progress<RenderVideoProgress>(value =>
            {
                renderProgress.Value = value.Percent;
                statusText.Text = value.Message;
                statusText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(183, 172, 201));
            });
            try
            {
                await renderHandler(request, progress, cancellation.Token);
                renderProgress.Value = 100;
                statusText.Text = "Видео Cosmos готово: " + request.OutputPath;
                cancelButton.Content = "Готово";
            }
            catch (OperationCanceledException)
            {
                statusText.Text = "Рендер отменён.";
                cancelButton.Content = "Закрыть";
            }
            catch (Exception ex)
            {
                statusText.Text = "Не удалось создать видео: " + ex.Message;
                cancelButton.Content = "Закрыть";
            }
            finally
            {
                cancellation.Dispose();
                cancellation = null;
                isRendering = false;
                SetInputsEnabled(true);
                renderButton.IsEnabled = true;
                cancelButton.IsEnabled = true;
            }
        }

        void SetInputsEnabled(bool enabled)
        {
            midiPath.IsEnabled = enabled;
            ffmpegPath.IsEnabled = enabled;
            audioPath.IsEnabled = enabled;
            outputPath.IsEnabled = enabled;
            frameRate.IsEnabled = enabled;
        }

        void SetError(string message)
        {
            statusText.Text = message;
            statusText.Foreground = System.Windows.Media.Brushes.Orange;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            if (isRendering)
            {
                cancelButton.IsEnabled = false;
                statusText.Text = "Останавливаю рендер…";
                cancellation.Cancel();
            }
            else Close();
        }

        private void RenderVideoWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (isRendering)
            {
                e.Cancel = true;
                cancellation.Cancel();
            }
        }
    }
}
