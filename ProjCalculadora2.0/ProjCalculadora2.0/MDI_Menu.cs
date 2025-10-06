using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjCalculadora2._0
{
    public partial class MDI_Menu : Form
    {
        public MDI_Menu()
        {
            InitializeComponent();
        }

        private void ButtonsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool calcBAberta = false;

            foreach (Form form in MdiChildren)
            {

                if (form is Calculadora)
                {
                    calcBAberta = true;
                    form.Activate(); 
                    MessageBox.Show("Já existe uma instância aberta para esse aplicativo.");
                    break; 
                }
            }

            if (!calcBAberta)
            {
                Calculadora objCalcButton = new Calculadora();
                objCalcButton.MdiParent = this; 
                objCalcButton.Show(); 
            }

            //desafio trazer p semana q vem: como evitar que uma nova instancia de um formulario seja aberta quando ja existe um
        }
        
        private void RadioButtonsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool calcBAberta = false;

            foreach (Form form in MdiChildren)
            {

                if (form is FormRadioCalc)
                {
                    calcBAberta = true;
                    form.Activate();
                    MessageBox.Show("Já existe uma instância aberta para esse aplicativo.");
                    break;
                }
            }

            if (!calcBAberta)
            {
                FormRadioCalc objCalcButton = new FormRadioCalc();
                objCalcButton.MdiParent = this;
                objCalcButton.Show();
            }
        }

        private void VisorUnicoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool calcBAberta = false;

            foreach (Form form in MdiChildren)
            {

                if (form is FormVisorUnCalc)
                {
                    calcBAberta = true;
                    form.Activate();
                    MessageBox.Show("Já existe uma instância aberta para esse aplicativo.");
                    break;
                }
            }

            if (!calcBAberta)
            {
                FormVisorUnCalc objCalcButton = new FormVisorUnCalc();
                objCalcButton.MdiParent = this;
                objCalcButton.Show();
            }
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void desenvolvedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sabina Lago & Felipe Tudela");
        }

        private void versãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Versão 1.0");
        }

        private void toolStripButtonSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void MDI_Menu_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Deseja realmente sair?", 
                "Saindo...", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question, 
                MessageBoxDefaultButton.Button2) == DialogResult.No) 
            {
                e.Cancel = true;
            }

            else
            {
                MessageBox.Show("Você está fechando o aplicativo, obrigado por usar! ");
                e.Cancel = false;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            stlDataHora.Text="Hora: " + DateTime.Now.ToString();
        }

    }
}
