using Leadtools;
using Leadtools.Dicom;
using Leadtools.MedicalViewer;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace LeadToolsMedViewDemo
{
    /// <summary>
    /// Interaction logic for MedicalViewer.xaml
    /// </summary>
    public partial class MedicalView : Window
    {
        private DicomDataSet _dataSet { get; set; }
        private MedicalViewer _medicalViewer { get; set; }
        private MedicalViewerMultiCell _cell { get; set; }
        private RasterImage _image { get; set; }

        public MedicalView()
        {
            InitializeComponent();
        }

        private void LeadToolsWinForm_Loaded(object sender, RoutedEventArgs e)
        {
            _medicalViewer = new MedicalViewer(1, 1);
            _medicalViewer.Dock = DockStyle.Fill;
            LeadToolsWinForm.Child = _medicalViewer;
            DicomEngine.Startup();
            _dataSet = new DicomDataSet();
        }

    }
}
