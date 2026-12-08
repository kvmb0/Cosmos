using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Cosmos.Settings.Views
{
    /// <summary>
    /// Interaction logic for AdvancedSettings.xaml
    /// </summary>
    public partial class AdvancedSettings : UserControl
    {
        private CosmosSettings settings;

        public CosmosSettings Settings
        {
            get => settings; set
            {
                settings = value;
                SetValues();
            }
        }

        public AdvancedSettings()
        {
            InitializeComponent();
        }

        bool valuesSet = false;

        public void SetValues()
        {
            threadCount.Maximum = Environment.ProcessorCount;
            threadCount.Value = settings.General.MaxRenderThreads;
            forceSingleThread.IsChecked = !settings.General.MultiThreadedRendering;
            disableTransparency.IsChecked = settings.General.DisableTransparency;
            overdrawLimit.Value = settings.General.OverdrawLimit;
            particleMode.IsChecked = settings.General.ParticleMode;
            glowNeonMode.IsChecked = settings.General.GlowNeonMode;
            hideZeroVelocityNotes.IsChecked = settings.General.HideZeroVelocityNotes;
            valuesSet = true;
        }

        private void disableTransparency_CheckToggled(object sender, RoutedPropertyChangedEventArgs<bool> e)
        {
            if (!valuesSet) return;
            settings.General.DisableTransparency = disableTransparency.IsChecked;
        }

        private void forceSingleThread_CheckToggled(object sender, RoutedPropertyChangedEventArgs<bool> e)
        {
            if (!valuesSet) return;
            settings.General.MultiThreadedRendering = !forceSingleThread.IsChecked;
        }

        private void threadCount_ValueChanged(object sender, RoutedPropertyChangedEventArgs<decimal> e)
        {
            if (!valuesSet) return;
            settings.General.MaxRenderThreads = (int)threadCount.Value;
        }

        private void overdrawLimit_ValueChanged(object sender, RoutedPropertyChangedEventArgs<decimal> e)
        {
            if (valuesSet && settings != null)
                settings.General.OverdrawLimit = Math.Max(1000, (int)overdrawLimit.Value);
        }

        private void particleMode_CheckToggled(object sender, RoutedPropertyChangedEventArgs<bool> e)
        {
            if (valuesSet && settings != null) settings.General.ParticleMode = particleMode.IsChecked;
        }

        private void glowNeonMode_CheckToggled(object sender, RoutedPropertyChangedEventArgs<bool> e)
        {
            if (valuesSet && settings != null) settings.General.GlowNeonMode = glowNeonMode.IsChecked;
        }

        private void hideZeroVelocityNotes_CheckToggled(object sender, RoutedPropertyChangedEventArgs<bool> e)
        {
            if (valuesSet && settings != null) settings.General.HideZeroVelocityNotes = hideZeroVelocityNotes.IsChecked;
        }

        private void editHlslShader_Click(object sender, RoutedEventArgs e)
        {
            string shaderPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Notes.fx");
            if (File.Exists(shaderPath))
                Process.Start(new ProcessStartInfo("notepad.exe", "\"" + shaderPath + "\"") { UseShellExecute = false });
        }
    }
}
