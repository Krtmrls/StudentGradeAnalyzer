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
using StudentGradeAnalyzer;

namespace StudentGradeAnalyzer
{
    public partial class Form1 : Form
    {
        public string studentNumber;
        public string studentName;
        public double prelim;
        public double midterm;
        public double finalGrade;
        public double average;
        public string remarks;



        public Form1()
        {
            InitializeComponent();
        }

        // Compute average (3 grades)
        public double ComputeAverage(double p, double m, double f)
        {
            return (p + m + f) / 3;
        }

        // Compute average (5 values - optional)
        public double ComputeAverage(double a, double b, double c, double d, double e)
        {
            return (a + b + c + d + e) / 5;
        }

        // Get remarks
        public static string GetRemarks(double avg)
        {
            if (avg >= 75)
                return "Passed";
            else
                return "Failed";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns.Add("col1", "Student No");
            dataGridView1.Columns.Add("col2", "Name");
            dataGridView1.Columns.Add("col3", "Prelim");
            dataGridView1.Columns.Add("col4", "Midterm");
            dataGridView1.Columns.Add("col5", "Final");
            dataGridView1.Columns.Add("col6", "Average");
            dataGridView1.Columns.Add("col7", "Remarks");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 s = new Form1();

            s.studentNumber = textBox1.Text;
            s.studentName = textBox2.Text;
            s.prelim = Convert.ToDouble(textBox3.Text);
            s.midterm = Convert.ToDouble(textBox4.Text);
            s.finalGrade = Convert.ToDouble(textBox5.Text);

            s.average = ComputeAverage(s.prelim, s.midterm, s.finalGrade);
            s.remarks = GetRemarks(s.average);

            dataGridView1.Rows.Add(
                s.studentNumber,
                s.studentName,
                s.prelim,
                s.midterm,
                s.finalGrade,
                s.average,
                s.remarks
            );
        }

        private void button2_Click(object sender, EventArgs e)
        {
            {
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();

                dataGridView1.Rows.Clear();
                textBox1.Focus();
            }
        }
    }

}
    

