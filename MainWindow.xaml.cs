using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Windows;

namespace LinkArrowHandler
{
    /// <summary>
    /// Logica di interazione per MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private const string regPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Shell Icons";

        // --- RIMUOVI FRECCIA ---
        private void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                RegistryKey key = Registry.LocalMachine.CreateSubKey(regPath);
                key.SetValue("29", @"%windir%\System32\shell32.dll,-50", RegistryValueKind.String);
                key.Close();

                MessageBox.Show("Freccia rimossa. Riavvia Explorer per vedere l'effetto.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore: " + ex.Message);
            }
        }

        // --- RIPRISTINA FRECCIA ---
        private void BtnRestore_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Registry.LocalMachine.DeleteSubKeyTree(regPath, false);
                MessageBox.Show("Freccia ripristinata. Riavvia Explorer per vedere l'effetto.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore: " + ex.Message);
            }
        }

        // --- RIAVVIA EXPLORER ---
        private void BtnRestartExplorer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                foreach (var proc in Process.GetProcessesByName("explorer"))
                    proc.Kill();

                Process.Start("explorer.exe");

                MessageBox.Show("Explorer riavviato.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore: " + ex.Message);
            }
        }
    }
}
