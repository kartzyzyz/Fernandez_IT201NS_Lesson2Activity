using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Fernandez_IT201NS_Lesson2Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Programs.Items.Add("BS Computer Engineering");
            Programs.Items.Add("BS Civil Engineering");
            Programs.Items.Add("BS Electrical Engineering");
            Programs.Items.Add("BS Mechanical Engineering");
            Programs.Items.Add("BS Industrial Engineering");
            Programs.Items.Add("BS Computer Science");
            Programs.Items.Add("BS Information Technology");

        }

        private void label24_Click(object sender, EventArgs e)
        {

        }

        private void Programs_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Browse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Select an Image";
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(ofd.FileName);
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void newcancel_Click(object sender, EventArgs e)
        {
            StudName.Clear(); StudNum.Clear(); YrLevel.Clear(); Scholar.Clear(); CoNum.Clear(); CoCode.Clear(); CoCode.Clear(); CoDesc.Clear(); 
            UnLab.Clear(); UnitLab1.Clear(); Time.Clear(); Day.Clear(); CreditUnits.Clear(); TotalNumUnits.Clear(); LabFees.Clear(); TotalTuition.Clear(); TotalMiscFee.Clear();
            CiscoFee.Clear(); TTF.Clear(); ExamBookletFee.Clear(); TotalTuition2.Clear(); TotalMiscFee2.Clear(); LabFees2.Clear();
            CiscoFee2.Clear(); TTF2.Clear(); ExamBookletFee2.Clear(); TotalNumUnits2.Clear(); TotalOtherSchoolFees.Clear();

        }

        private void Lb1_SelectedIndexChanged(object sender, EventArgs e)
        {
           

        }

        private void Lb7_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void submit_Click(object sender, EventArgs e)
        {
            decimal tuition = 0, miscellaneous = 0, labFee = 0, cisco = 0, exam = 0;
            decimal units = 0, unitRate = 1500;

            decimal.TryParse(TotalTuition.Text, out tuition);
            decimal.TryParse(TotalMiscFee.Text, out miscellaneous);
            decimal.TryParse(TotalNumUnits.Text, out units);
            decimal.TryParse(LabFees.Text, out labFee);
            decimal.TryParse(CiscoFee.Text, out cisco);
            decimal.TryParse(ExamBookletFee.Text, out exam);

            decimal unitFee = units * unitRate;
            decimal totalOthers = labFee + cisco + exam;
            decimal totalTuitionAndFees = tuition + miscellaneous + unitFee + totalOthers;

            TTF.Text = tuition.ToString();
            TotalMiscFee2.Text = miscellaneous.ToString();
            TotalNumUnits2.Text = units.ToString();
            TotalTuition2.Text = totalTuitionAndFees.ToString();
            LabFees2.Text = labFee.ToString();
            CiscoFee2.Text = cisco.ToString();
            ExamBookletFee2.Text = exam.ToString();
            TotalOtherSchoolFees.Text = totalOthers.ToString();

            Lb1.Items.Add(CoNum.Text);
            Lb2.Items.Add(CoCode.Text);
            Lb3.Items.Add(CoDesc.Text);
            Lb4.Items.Add(UnLab.Text);
            Lb5.Items.Add(UnitLab1.Text);
            Lb6.Items.Add(CreditUnits.Text);
            Lb7.Items.Add(Time.Text);
            Lb8.Items.Add(Day.Text);



        }

        private void TotalMiscFee_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

