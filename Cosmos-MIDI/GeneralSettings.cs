using Cosmos.Audio.APIs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace Cosmos
{
    public enum KeyRangeTypes
    {
        Key88,
        Key128,
        Key256,
        KeyMIDI,
        KeyDynamic,
        Custom
    }

    public enum KeyboardStyle
    {
        None,
        Big,
        Small,
    }

    public enum AudioEngine
    {
        KDMAPI,
        WinMM,
        PreRender
    }

    public enum CardParams
    {
        FPS = 1,
        NoteCount = 2,
        NPS = 4,
        Polyphony = 8,
        Time = 16,
        RenderedNotes = 32,
        AudioBuffer = 64,
        FakeFps = 128
    }

    public class GeneralSettings : INotifyPropertyChanged
    {
        public KeyRangeTypes KeyRange { get; set; } = KeyRangeTypes.KeyDynamic;
        public int CustomFirstKey { get; set; } = 0;
        public int CustomLastKey { get; set; } = 127;

        public KeyboardStyle KeyboardStyle { get; set; } = KeyboardStyle.Big;

        public int FPSLock { get; set; } = 60;
        public bool CompatibilityFPS { get; set; } = false;
        public bool SyncFPS { get; set; } = true;

        public Color BackgroundColor { get; set; } = Color.FromArgb(255, 18, 10, 38);
        public Color ForegroundColor { get; set; } = Color.FromArgb(255, 18, 10, 38);
        public Color BarColor { get; set; } = Color.FromArgb(255, 138, 43, 226);

        public string PaletteName { get; set; } = "Milky Way.png";
        public bool PaletteRandomized { get; set; } = true;

        public bool VerticalPianoAboveDefault { get; set; } = false;
        public bool ParticleMode { get; set; } = false;
        public bool GlowNeonMode { get; set; } = false;
        public bool HideZeroVelocityNotes { get; set; } = true;
        public int OverdrawLimit { get; set; } = 100000;
        public int MaxAudioBufferLength { get; set; } = 120;

        public bool HideInfoCard { get; set; } = false;
        public CardParams InfoCardParams { get; set; } = CardParams.AudioBuffer | CardParams.FPS | CardParams.NoteCount | CardParams.NPS | CardParams.Polyphony | CardParams.RenderedNotes | CardParams.Time;
        public bool SkipLoadSettings { get; set; } = false;

        public bool MainWindowTopmost { get; set; } = false;

        public AudioEngine SelectedAudioEngine { get; set; } = AudioEngine.PreRender;

        public int RenderBufferLength { get; set; } = 60;
        public int RenderVoices { get; set; } = 1000;
        public bool RenderNoFx { get; set; } = false;
        public double RenderSimulateLag { get; set; } = 0;

        public bool DiscordRP { get; set; } = false;

        public int SelectedMIDIDevice { get; set; } = -1;
        public string SelectedMIDIDeviceName { get; set; } = "";

        public bool MultiThreadedRendering { get; set; } = true;
        public int MaxRenderThreads { get; set; } = 0;

        public bool DisableTransparency { get; set; } = false;

        public event PropertyChangedEventHandler PropertyChanged;

        public GeneralSettings()
        {
            try
            {
                SelectedMIDIDevice = KDMAPI.IsKDMAPIAvailable() ? -1 : 0;
            }
            catch { SelectedMIDIDevice = 0; }
            if (MaxRenderThreads <= 0) MaxRenderThreads = Environment.ProcessorCount;
            if (MaxRenderThreads > Environment.ProcessorCount) MaxRenderThreads = Environment.ProcessorCount;
        }
    }
}
