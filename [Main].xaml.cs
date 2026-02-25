using Leadtools;
using LeadToolsMedViewDemo;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace LeadToolsDemoWPF
{
    /// <summary>
    /// Interaction logic for _Initial_.xaml
    /// </summary>
    public partial class _Main_ : Window
    {
        public _Main_()
        {
            InitializeComponent();
            LicenseConfig.SetLicense();
        }

        private void UILaunchMedical_Click(object sender, RoutedEventArgs e)
        {
            if (!RasterSupport.IsLocked(RasterSupportType.Medical))
            {
                MedicalView theUI = new MedicalView();
                theUI.ShowDialog();
            }
            else
                System.Windows.MessageBox.Show("Medical Viewer is feature-locked, atm");
        }
    }
}
