using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Visitor.EcoSystem;
using Visitor.Pattern;

namespace Visitor
{
    public partial class Form1 : Form
    {
        private List<IEcoElement> ecoObjects = new List<IEcoElement>();
        public Form1()
        {
            InitializeComponent();

            ecoObjects.Add(new Forest { Name = "Веселий Ліс", Area = 500, TreeCount = 45000 });
            ecoObjects.Add(new Lake { Name = "Світязь", Clarity = 0.9, PollutionLevel = 0.1 });
            ecoObjects.Add(new NatureReserve { Name = "Асканія-Нова", SpeciesCount = 120, IsFinanced = true });

            UpdateCBList();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void UpdateCBList()
        {
            cbObjects.DataSource = null;
            cbObjects.DataSource = ecoObjects;
            cbObjects.DisplayMember = "Name";
        }

        private void btAnalyze_Click(object sender, EventArgs e)
        {
            if (cbObjects.SelectedItem is IEcoElement selected)
            {
                var assessment = new VEcologist();
                selected.Accept(assessment);

                textBox1.Text += $"Стан: {assessment.Result}{Environment.NewLine}";
            }
        }

        private void btFullReport_Click(object sender, EventArgs e)
        {
            var report = new VReportGen();
            foreach (var obj in ecoObjects)
            {
                obj.Accept(report);
            }

            MessageBox.Show(report.GetFullReport(), "Екологічний Звіт");
        }
    }
}
