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
    public partial class FormRadioCalc : Form
    {
        public FormRadioCalc()
        {
            InitializeComponent();
        }

        private void radioBtnSomar_CheckedChanged(object sender, EventArgs e)
        {
            label_operacao.Text = "+";
        }

        private void radioBtnSubtrair_CheckedChanged(object sender, EventArgs e)
        {
            label_operacao.Text = "-";
        }

        private void radioBtnMultiplicar_CheckedChanged(object sender, EventArgs e)
        {
            label_operacao.Text = "x";
        }

        private void radioBtnDividir_CheckedChanged(object sender, EventArgs e)
        {
            label_operacao.Text = "÷";
        }

        private void radioBtnPotenciar_CheckedChanged(object sender, EventArgs e)
        {
            label_operacao.Text = "^";
        }

        private void Btn_Calcular_MouseClick(object sender, MouseEventArgs e)
        {
            //código para quando o mouse clicar no botão Calcular, se necessário
        }

        private void Btn_Calcular_Click_1(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtCaixa1.Text) || string.IsNullOrEmpty(txtCaixa2.Text))
            {
                MessageBox.Show("Por favor, preencha os dois números!");
                return;
            }

            if (string.IsNullOrEmpty(label_operacao.Text))
            {
                MessageBox.Show("Por favor, selecione uma operação!");
                return;
            }

            double num1 = Convert.ToDouble(txtCaixa1.Text);
            double num2 = Convert.ToDouble(txtCaixa2.Text);
            double resultado = 0;

            switch (label_operacao.Text)
            {
                case "+":
                    resultado = num1 + num2;
                    break;

                case "-":
                    resultado = num1 - num2;
                    break;

                case "x":
                    resultado = num1 * num2;
                    break;

                case "÷":
                    if (num2 == 0)
                    {
                        MessageBox.Show("Divisão por zero não é permitida.");
                        return;
                    }
                    resultado = num1 / num2;
                    break;

                case "^":
                    { 
                        resultado = Math.Pow(num1, num2);
                    }
                    break;

                default:
                    MessageBox.Show("Operação inválida.");
                    return;
            }

            txtResultado.Text = resultado.ToString();

        }

        private void Btn_Fechar_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Você fechou o aplicativo, obrigado por usar! ");
            Close(); //esse fecha só a instância aberta
            // Application.Exit(); esse fecha o programa INTEIRO
        }

        private void Btn_Limpar_Click(object sender, EventArgs e)
        {
            txtCaixa1.Clear();
            txtCaixa2.Clear();
            txtResultado.Clear();
            label_operacao.Text = "";
            txtCaixa1.Focus();
        }
    }
}
