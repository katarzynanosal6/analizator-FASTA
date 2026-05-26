using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
using CsvHelper;
using System.Globalization;
using Newtonsoft.Json;

namespace Analizator_FASTA
{
    public partial class Form1 : Form
    {
        private List<FastaSequence> _sequences = new List<FastaSequence>();

        public Form1()
        {
            InitializeComponent();

            btnLoadFiles.Click += BtnLoadFiles_Click;
            lstSequences.SelectedIndexChanged += LstSequences_SelectedIndexChanged;
            btnExportCsv.Click += BtnExportCsv_Click;
            btnExportJson.Click += BtnExportJson_Click;
        }

        private void BtnLoadFiles_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Pliki FASTA (*.fasta;*.fa)|*.fasta;*.fa|Wszystkie pliki (*.*)|*.*";
                ofd.Multiselect = true; 

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _sequences.Clear();
                    lstSequences.Items.Clear();

                    foreach (string file in ofd.FileNames)
                    {
                        ParseFastaFile(file);
                    }

                    UpdateChart();
                }
            }
        }

        private void ParseFastaFile(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);
            FastaSequence currentSeq = null;
            StringBuilder sb = new StringBuilder();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                if (line.StartsWith(">")) 
                {
                    if (currentSeq != null)
                    {
                        currentSeq.Sequence = sb.ToString();
                        _sequences.Add(currentSeq);
                        lstSequences.Items.Add(currentSeq);
                    }

                    currentSeq = new FastaSequence { Header = line.Substring(1).Trim() };
                    sb.Clear();
                }
                else
                {
                    sb.Append(line.Trim().Replace(" ", ""));
                }
            }

            if (currentSeq != null)
            {
                currentSeq.Sequence = sb.ToString();
                _sequences.Add(currentSeq);
                lstSequences.Items.Add(currentSeq);
            }
        }

        private void LstSequences_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstSequences.SelectedItem is FastaSequence seq)
            {
                lblStats.Text = $"Nazwa: {seq.Header}\n" +
                                $"Długość: {seq.Length}\n" +
                                $"Zawartość GC: {seq.GCContent}%\n" + 
                                $"Liczba kodonów: {seq.Codons}\n" +   
                                $"A: {seq.A}, T: {seq.T}, G: {seq.G}, C: {seq.C}"; 
            }
        }

        private void UpdateChart()
        {
            var model = new PlotModel { Title = "Długości sekwencji" };
            var categoryAxis = new CategoryAxis { Position = AxisPosition.Left };
            var barSeries = new BarSeries { Title = "Długość", StrokeColor = OxyColors.Black, StrokeThickness = 1 };

            foreach (var seq in _sequences)
            {
                string shortName = seq.Header.Length > 15 ? seq.Header.Substring(0, 15) + "..." : seq.Header;
                categoryAxis.Labels.Add(shortName);
                barSeries.Items.Add(new BarItem { Value = seq.Length });
            }

            model.Axes.Add(categoryAxis);
            model.Series.Add(barSeries);

            plotViewLengths.Model = model;
        }

        private void BtnExportCsv_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Plik CSV|*.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var writer = new StreamWriter(sfd.FileName))
                    using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                    {
                        csv.WriteRecords(_sequences);
                    }
                    MessageBox.Show("Eksport do CSV zakończony.");
                }
            }
        }

        private void BtnExportJson_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Plik JSON|*.json" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string json = JsonConvert.SerializeObject(_sequences, Formatting.Indented);
                    File.WriteAllText(sfd.FileName, json);
                    MessageBox.Show("Eksport do JSON zakończony.");
                }
            }
        }
    }
}