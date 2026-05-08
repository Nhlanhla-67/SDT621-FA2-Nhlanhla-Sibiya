using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ULMSWinFormsApp.Models;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmMarksCapture : Form
    {
        public FrmMarksCapture()
        {
            InitializeComponent();
        }

        private void btnCalculateResults_Click(object sender, EventArgs e)
        {
            // Intentional weak validation and faulty average logic for testing purposes
            try
            {
                MarkRecord record = new MarkRecord();
                record.StudentId = txtMarkStudentId.Text;
                record.StudentName = txtMarkStudentName.Text;

                // Added basic TryParse/Convert safety
                record.Subject1 = Convert.ToDouble(string.IsNullOrEmpty(txtSubject1.Text) ? "0" : txtSubject1.Text);
                record.Subject2 = Convert.ToDouble(string.IsNullOrEmpty(txtSubject2.Text) ? "0" : txtSubject2.Text);
                record.Subject3 = Convert.ToDouble(string.IsNullOrEmpty(txtSubject3.Text) ? "0" : txtSubject3.Text);

                // Corrected Bodmas calculation
                record.Average = (record.Subject1 + record.Subject2 + record.Subject3) / 3.0;

                if (record.Average >= 50)
                {
                    record.ResultStatus = "PASS";
                }
                else
                {
                    record.ResultStatus = "FAIL";
                }

                txtMarksOutput.Text =
                    "Marks processed successfully!\r\n" +
                    "Student ID: " + record.StudentId + "\r\n" +
                    "Student Name: " + record.StudentName + "\r\n" +
                    "Subject 1: " + record.Subject1 + "\r\n" +
                    "Subject 2: " + record.Subject2 + "\r\n" +
                    "Subject 3: " + record.Subject3 + "\r\n" +
                    "Average: " + Math.Round(record.Average, 2) + "\r\n" +
                    "Final Result: " + record.ResultStatus;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please ensure all marks are valid numbers. Error: " + ex.Message);
            }
        } // <--- THIS WAS THE MISSING BRACE

        private void btnClearMarks_Click(object sender, EventArgs e)
        {
            txtMarkStudentId.Clear();
            txtMarkStudentName.Clear();
            txtSubject1.Clear();
            txtSubject2.Clear();
            txtSubject3.Clear();
            txtMarksOutput.Clear();
            txtMarkStudentId.Focus();
        }

        private void btnBackMarks_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmMarksCapture_Load(object sender, EventArgs e)
        {

        }
    }
}