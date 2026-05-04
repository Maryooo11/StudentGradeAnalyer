using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentGradeAnalyer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public struct Student
        {
            public string studentNumber;
            public string studentName;
            public double prelim;
            public double midterm;
            public double finals;
            public double average;
            public string remarks;
        }
        public double ComputeAverage(double p, double m, double f)
        {
            return (p + m + f) / 3;
        }

        public double ComputeAverage(double p, double m)
        {
            return (p + m) / 2;
        }

        public void DisplayStudent(Student s)
        {
            listBox1.Items.Add("Student No: " + s.studentNumber);
            listBox1.Items.Add("Name: " + s.studentName);
            listBox1.Items.Add("Prelim: " + s.prelim);
            listBox1.Items.Add("Midterm: " + s.midterm);
            listBox1.Items.Add("Final: " + s.finals);
            listBox1.Items.Add("Average: " + s.average);
            listBox1.Items.Add("Remarks: " + s.remarks);
            listBox1.Items.Add("-----------------------------");
        }

        public static string GetRemarks(double avg)
        {
            return avg >= 75 ? "Passed" : "Failed";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPrelim_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMidterm_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFinal_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                Student s = new Student();

                s.studentNumber = txtStudentNumber.Text;
                s.studentName = txtStudentName.Text;
                s.prelim = Convert.ToDouble(txtPrelim.Text);
                s.midterm = Convert.ToDouble(txtMidterm.Text);
                s.finals = Convert.ToDouble(txtFinal.Text);
                s.average = ComputeAverage(s.prelim, s.midterm, s.finals);
                s.remarks = GetRemarks(s.average);

                DisplayStudent(s);
            }
            catch
            {
                MessageBox.Show("Please enter valid numeric grades!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtStudentNumber.Clear();
            txtStudentName.Clear();
            txtPrelim.Clear();
            txtMidterm.Clear();
            txtFinal.Clear();

            listBox1.Items.Clear();

            txtStudentNumber.Focus();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
