using Project_Traffic_Light_Background.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_Traffic_Light_Background
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();


            ChangeRedImage();
        }
        private int counter = 0;

        enum enColor
        {
            Red=12,
            Yellow=5,
            Green=7

        }


        private void ChangeRedImage()
        {

            pictureBox1.Image = Resources.Red;
            pictureBox2.Image = null;

            pictureBox3.Image = null;
            counter = 0;
            Lbl_Go.Text = "Stop";
            Lbl_Go.ForeColor = Color.Red;

        }

        private void ChangeGreenImage()
        {
            pictureBox1.Image = null;
            pictureBox2.Image = null;

            pictureBox3.Image = Resources.icons8_circle_50;
            Lbl_Go.Text = "Go";
            Lbl_Go.ForeColor = Color.Green;

        }

        private void ChangeYellowImage()
        {


            pictureBox1.Image = null;
            pictureBox3.Image = null;

            pictureBox2.Image = Resources.circle_yellow;
            Lbl_Go.Text = "Wait";
            Lbl_Go.ForeColor = Color.Yellow;

        }
        private void UpdateTrafficLight()
        {
            switch ((enColor)counter)
            {
                case enColor.Red:
                    {
                        ChangeRedImage();

                        break;
                    }


                case enColor.Yellow:
                    {

                        ChangeYellowImage();
                        break;
                    }

                case enColor.Green:
                    {

                        ChangeGreenImage();
                        break;

                    }

            }




        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            counter++;
            UpdateTrafficLight();
          
            Lbl_Secondes.Text = counter.ToString("00");

        }

        private void btn_Start_Click(object sender, EventArgs e)
        {
           
            timer1.Enabled = true;
           
        }

        private void btn_Stop_Click(object sender, EventArgs e)
        {



            timer1.Enabled = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Lbl_Secondes.Text = "00";
            timer1.Enabled = false;
            ChangeRedImage();
        }
    }
}
