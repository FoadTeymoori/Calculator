using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        decimal num, ans;
        int count;




        public void disable()
        {
            textBox1.Enabled = false;
            button16.Show();
            button20.Hide();

            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;
            button6.Enabled = false;
            button7.Enabled = false;
            button8.Enabled = false;
            button9.Enabled = false;
            button10.Enabled = false;
            button11.Enabled = false;
            button12.Enabled = false;
            button13.Enabled = false;
            button14.Enabled = false;
            button15.Enabled = false;
            button21.Enabled = false;
            button17.Enabled = false;
            button18.Enabled = false;
            button19.Enabled = false;

        }
        public void enable()
        {
            textBox1.Enabled = true;
            button16.Hide();
            button20.Show();
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;
            button5.Enabled = true;
            button6.Enabled = true;
            button7.Enabled = true;
            button8.Enabled = true;
            button9.Enabled = true;
            button10.Enabled = true;
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true;
            button14.Enabled = true;
            button15.Enabled = true;
            button21.Enabled = true;
            button20.Enabled = true;
            button18.Enabled = true; button19.Enabled = true;
            button17.Enabled = true;

        }



















        private void button1_MouseHover(object sender, EventArgs e)
        {
            button1.BackColor = Color.Gold;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.BackColor = Color.White;

        }

        private void button2_MouseHover(object sender, EventArgs e)
        {
            button2.BackColor = Color.Gold;
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            button2.BackColor = Color.White;
        }

        private void button3_MouseHover(object sender, EventArgs e)
        {
            button3.BackColor = Color.Gold;
        }

        private void button3_MouseLeave(object sender, EventArgs e)
        {
            button3.BackColor = Color.White;
        }

        private void button4_MouseHover(object sender, EventArgs e)
        {
            button4.BackColor = Color.Gold;
        }

        private void button4_MouseLeave(object sender, EventArgs e)
        {
            button4.BackColor = Color.White;
        }

        private void button5_MouseHover(object sender, EventArgs e)
        {
            button5.BackColor = Color.Gold;
        }

        private void button5_MouseLeave(object sender, EventArgs e)
        {
            button5.BackColor = Color.White;
        }

        private void button6_MouseHover(object sender, EventArgs e)
        {
            button6.BackColor = Color.Gold;
        }

        private void button6_MouseLeave(object sender, EventArgs e)
        {
            button6.BackColor = Color.White;
        }

        private void button7_MouseHover(object sender, EventArgs e)
        {
            button7.BackColor = Color.Gold;
        }

        private void button7_MouseLeave(object sender, EventArgs e)
        {
            button7.BackColor = Color.White;
        }

        private void button8_MouseHover(object sender, EventArgs e)
        {
            button8.BackColor = Color.Gold;
        }

        private void button8_MouseLeave(object sender, EventArgs e)
        {
            button8.BackColor = Color.White;
        }

        private void button9_MouseHover(object sender, EventArgs e)
        {
            button9.BackColor = Color.Gold;
        }

        private void button9_MouseLeave(object sender, EventArgs e)
        {
            button9.BackColor = Color.White;
        }

        private void button10_MouseHover(object sender, EventArgs e)
        {
            button10.BackColor = Color.Gold;
        }

        private void button19_Click(object sender, EventArgs e)
        {
            textBox1.ForeColor = Color.Red;
            if (textBox1.Text == "")
                textBox1.Text = "0.";
            if (textBox1.Text.IndexOf(".") < 0)
                textBox1.Text += ".";
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true;
            button14.Enabled = true;
            button15.Enabled = true;
        }

        private void button20_Click(object sender, EventArgs e)
        {
            disable();
        }



        private void button16_Click(object sender, EventArgs e)
        {
            enable();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            num = decimal.Parse(textBox1.Text);
            textBox1.Clear();
            textBox1.Focus();
            count = 1;
            label1.Text = num.ToString() + "+"; button17.Enabled = false;
            button11.Enabled = false;
            button12.Enabled = false;
            button13.Enabled = false;
            button14.Enabled = false;
            button15.Enabled = false;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            num = decimal.Parse(textBox1.Text);
            textBox1.Clear();
            textBox1.Focus();
            count = 2;
            label1.Text = num.ToString() + "-"; button17.Enabled = false;
            button11.Enabled = false;
            button12.Enabled = false;
            button13.Enabled = false;
            button14.Enabled = false;
            button15.Enabled = false;
        }

        private void button15_Click(object sender, EventArgs e)
        {
            num = decimal.Parse(textBox1.Text);
            textBox1.Clear();
            textBox1.Focus();
            count = 3;
            button11.Enabled = false;
            button12.Enabled = false;
            button13.Enabled = false;
            button14.Enabled = false;
            button15.Enabled = false;
            label1.Text = num.ToString() + "*"; button17.Enabled = false;
        }

        private void button14_Click(object sender, EventArgs e)
        {
            num = decimal.Parse(textBox1.Text);
            textBox1.Clear();
            textBox1.Focus();
            count = 4;
            label1.Text = num.ToString() + "/"; button17.Enabled = false;
            button11.Enabled = false;
            button12.Enabled = false;
            button13.Enabled = false;
            button14.Enabled = false;
            button15.Enabled = false;

        }

        private void button12_Click(object sender, EventArgs e)
        {
            compute();
            label1.Text = "";
          
        }

        private void button18_Click(object sender, EventArgs e)
        {
            textBox1.Text = ""; label1.Text = "";
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true;
            button14.Enabled = true;
            button15.Enabled = true; button17.Enabled = true;
        }

        private void button17_Click_1(object sender, EventArgs e)
        {
          
           
            textBox1.Text = textBox1.Text.Remove(textBox1.TextLength - 1);
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true;
            button14.Enabled = true;
            button15.Enabled = true;
        }

        private void button10_MouseLeave(object sender, EventArgs e)
        {
            button10.BackColor = Color.White;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text += 1; button17.Enabled = true;
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true; textBox1.ForeColor = Color.Black;
            button14.Enabled = true;
            button15.Enabled = true;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            textBox1.Text += 0; button17.Enabled = true;
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true;
            button14.Enabled = true;
            button15.Enabled = true; textBox1.ForeColor = Color.Black;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true;
            button14.Enabled = true;
            button15.Enabled = true; textBox1.ForeColor = Color.Black;

            textBox1.Text += 2; button17.Enabled = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text += 3; button17.Enabled = true;
            button11.Enabled = true;
            button12.Enabled = true; textBox1.ForeColor = Color.Black;
            button13.Enabled = true;
            button14.Enabled = true;
            button15.Enabled = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text += 4; button17.Enabled = true;
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true;
            button14.Enabled = true; textBox1.ForeColor = Color.Black;
            button15.Enabled = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text += 5; button17.Enabled = true;
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true; textBox1.ForeColor = Color.Black;
            button14.Enabled = true;
            button15.Enabled = true;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text += 6; button17.Enabled = true;
            button11.Enabled = true;
            button12.Enabled = true; textBox1.ForeColor = Color.Black;
            button13.Enabled = true;
            button14.Enabled = true;
            button15.Enabled = true;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text += 7; button17.Enabled = true;
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true; textBox1.ForeColor = Color.Black;
            button14.Enabled = true;
            button15.Enabled = true;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text += 8; button17.Enabled = true;
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true;
            button14.Enabled = true; textBox1.ForeColor = Color.Black;
            button15.Enabled = true;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox1.Text += 9; button17.Enabled = true;
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true; textBox1.ForeColor = Color.Black;
            button14.Enabled = true;
            button15.Enabled = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button12_MouseLeave(object sender, EventArgs e)
        {
            button12.BackColor = Color.White;
        }

        private void button12_MouseHover(object sender, EventArgs e)
        {
            button12.BackColor = Color.Violet;
        }

        private void button11_MouseHover(object sender, EventArgs e)
        {
            button11.BackColor = Color.Violet;
        }

        private void button13_MouseHover(object sender, EventArgs e)
        {
            button13.BackColor = Color.Violet;
        }

        private void button15_MouseLeave(object sender, EventArgs e)
        {
            button15.BackColor = Color.White;
        }

        private void button14_MouseHover(object sender, EventArgs e)
        {
            button14.BackColor = Color.Violet;
        }

        private void button21_MouseHover(object sender, EventArgs e)
        {
            button21.BackColor = Color.Violet;
        }

        private void button11_MouseLeave(object sender, EventArgs e)
        {
            button11.BackColor = Color.White;
        }

        private void button13_MouseLeave(object sender, EventArgs e)
        {
            button13.BackColor = Color.White;
        }

        private void button14_MouseLeave(object sender, EventArgs e)
        {
            button14.BackColor = Color.White;
        }

        private void button21_MouseLeave(object sender, EventArgs e)
        {
            button21.BackColor = Color.White;
        }

        private void button15_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void button15_MouseHover(object sender, EventArgs e)
        {
            button15.BackColor = Color.Violet;
        }

        private void button17_MouseHover(object sender, EventArgs e)
        {
            button17.BackColor = Color.Wheat;
        }

        private void button17_MouseLeave(object sender, EventArgs e)
        {
            button17.BackColor = Color.White;
        }

        private void button18_MouseLeave(object sender, EventArgs e)
        {
            button18.BackColor = Color.White;
        }

        private void button18_MouseHover(object sender, EventArgs e)
        {
            button18.BackColor = Color.Azure;
        }

        private void button20_MouseLeave(object sender, EventArgs e)
        {
            button20.BackColor = Color.White;
        }

        private void button20_MouseMove(object sender, MouseEventArgs e)
        {
            button20.BackColor = Color.Red;
        }

        private void button16_MouseLeave(object sender, EventArgs e)
        {
            button16.BackColor = Color.White;
        }

        private void button16_MouseHover(object sender, EventArgs e)
        {
            button16.BackColor = Color.GreenYellow;
        }

        public void compute()
        {
            switch (count)
            {
                case 1:
                    ans = num + decimal.Parse(textBox1.Text);
                    textBox1.Text = ans.ToString();
                    break;

                case 2:
                    ans = num - decimal.Parse(textBox1.Text);
                    textBox1.Text = ans.ToString();
                    break;

                case 3:
                    ans = num * decimal.Parse(textBox1.Text);
                    textBox1.Text = ans.ToString();
                    break;

                case 4:
                    ans = num / decimal.Parse(textBox1.Text);
                    textBox1.Text = ans.ToString();
                    break;

                default:
                    break;
            }




        } 
        }
    }

