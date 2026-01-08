using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QualquerCoisaAi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void paresEImparesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PAReIMPAR pAReIMPAR = new PAReIMPAR();
            pAReIMPAR.Show();
        }

        private void lbltabuada_Click(object sender, EventArgs e)
        {
        }

        private void btnExecutar_Click(object sender, EventArgs e)
        {

            if (int.TryParse(txtCT.Text, out int inicio) &&
                int.TryParse(txtFT.Text, out int fim))
            {
                if (inicio > fim)
                {
                    MessageBox.Show("A tabuada inicial deve ser menor ou igual à final.", "Erro");
                    return; 
                }

                Resultado.Items.Clear();

                int i = inicio;

                while (i <= fim)
                {
                    Resultado.Items.Add("Tabuada do " + i + ":");

                    int j = 0;
                    while (j <= 10)
                    {
                        Resultado.Items.Add(i + " x " + j + " = " + (i * j));
                        j = j + 1; 
                    }

                    Resultado.Items.Add("");

                    i = i + 1;
                }
            }
            else
            {
                MessageBox.Show("Por favor, insira números válidos.", "Erro");
            }
        }
        private void btnclean_Click(object sender, EventArgs e)
        {
            Resultado.Items.Clear();
            txtCT.Text = "";
            txtFT.Text = "";
        }
        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void regraDeFenoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Fibonacchi fibonacchi = new Fibonacchi();
            fibonacchi.Show();
        }

        private void fatorialToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Fatorial fatorial = new Fatorial();
            fatorial.Show();
        }
    }
}
