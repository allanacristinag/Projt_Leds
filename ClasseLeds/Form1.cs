using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClasseLeds
{
    public partial class Form1 : Form
    {
        private Leds leds;
        public Form1()
        {
            InitializeComponent();
            leds = new Leds();
            atualizaInterface();
        }
        private void atualizaInterface()
        {
            txtDadoDec.Text = leds.getDado().ToString();
            txtDadoBin.Text = Convert.ToString(leds.getDado(), 2);
            txtDadoHex.Text = Convert.ToString(leds.getDado(), 16).ToUpper();
            bntLed1.Text = (leds.getLed(1) ? "Off" : "On");
            bntLed2.Text = (leds.getLed(2) ? "Off" : "On");
            bntLed3.Text = (leds.getLed(3) ? "Off" : "On");
            bntLed4.Text = (leds.getLed(4) ? "Off" : "On");
            bntLed5.Text = (leds.getLed(5) ? "Off" : "On");
            bntLed6.Text = (leds.getLed(6) ? "Off" : "On");
            bntLed7.Text = (leds.getLed(7) ? "Off" : "On");
            bntLed8.Text = (leds.getLed(8) ? "Off" : "On");
            picLed1.Image = (leds.getLed(1) ? Properties.Resources.lamp_acesa : Properties.Resources.lamp_apagada);
            picLed2.Image = (leds.getLed(2) ? Properties.Resources.lamp_acesa : Properties.Resources.lamp_apagada);
            picLed3.Image = (leds.getLed(3) ? Properties.Resources.lamp_acesa : Properties.Resources.lamp_apagada);
            picLed4.Image = (leds.getLed(4) ? Properties.Resources.lamp_acesa : Properties.Resources.lamp_apagada);
            picLed5.Image = (leds.getLed(5) ? Properties.Resources.lamp_acesa : Properties.Resources.lamp_apagada);
            picLed6.Image = (leds.getLed(6) ? Properties.Resources.lamp_acesa : Properties.Resources.lamp_apagada);
            picLed7.Image = (leds.getLed(7) ? Properties.Resources.lamp_acesa : Properties.Resources.lamp_apagada);
            picLed8.Image = (leds.getLed(8) ? Properties.Resources.lamp_acesa : Properties.Resources.lamp_apagada);
        }

        private void bntLed1_Click(object sender, EventArgs e)
        {
            if (leds.getLed(1))
            {
                leds.apagar(1);
            }
            else
            {
                leds.acender(1);
            }
            atualizaInterface();

        }

        private void bntLed2_Click(object sender, EventArgs e)
        {
            if (leds.getLed(2))
            {
                leds.apagar(2);
            }
            else
            {
                leds.acender(2);
            }
            atualizaInterface();
        }

        private void bntLed3_Click(object sender, EventArgs e)
        {
            if (leds.getLed(3))
            {
                leds.apagar(3);
            }
            else
            {
                leds.acender(3);
            }
            atualizaInterface();
        }

        private void bntLed4_Click(object sender, EventArgs e)
        {
            if (leds.getLed(4))
            {
                leds.apagar(4);
            }
            else
            {
                leds.acender(4);
            }
            atualizaInterface();
        }

        private void bntLed5_Click(object sender, EventArgs e)
        {
            if (leds.getLed(5))
            {
                leds.apagar(5);
            }
            else
            {
                leds.acender(5);
            }
            atualizaInterface();
        }

        private void bntLed6_Click(object sender, EventArgs e)
        {

            if (leds.getLed(6))
            {
                leds.apagar(6);
            }
            else
            {
                leds.acender(6);
            }
            atualizaInterface();
        }

        private void bntLed7_Click(object sender, EventArgs e)
        {
            if (leds.getLed(7))
            {
                leds.apagar(7);
            }
            else
            {
                leds.acender(7);
            }
            atualizaInterface();
        }

        private void bntLed8_Click(object sender, EventArgs e)
        {
            if (leds.getLed(8))
            {
                leds.apagar(8);
            }
            else
            {
                leds.acender(8);
            }
            atualizaInterface();
        }
    }
}
