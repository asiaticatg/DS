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
    public partial class Calculadora : Form
    {
        public Calculadora()
        {
            InitializeComponent();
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
            Label_Operacao.Text = "";
            txtCaixa1.Focus();
        }

        private void Btn_Mais_Click(object sender, EventArgs e)
        {
            Label_Operacao.Text = "+";
        }

        private void Btn_Vezes_Click(object sender, EventArgs e)
        {
            Label_Operacao.Text = "x";
        }

        private void Btn_Menos_Click(object sender, EventArgs e)
        {

            Label_Operacao.Text = "-";
        }

        private void Btn_Divisao_Click(object sender, EventArgs e)
        {
            Label_Operacao.Text = "÷";
        }

        private void Btn_Calcular_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrEmpty(txtCaixa1.Text) || string.IsNullOrEmpty(txtCaixa2.Text))
            {
                MessageBox.Show("Por favor, preencha os dois números!");
                return;
            }

            if (string.IsNullOrEmpty(Label_Operacao.Text))
            {
                MessageBox.Show("Por favor, selecione uma operação!");
                return;
            }

            double num1 = Convert.ToDouble(txtCaixa1.Text);
            double num2 = Convert.ToDouble(txtCaixa2.Text);
            double resultado = 0;

            switch (Label_Operacao.Text)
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
                default:
                    MessageBox.Show("Operação inválida.");
                    return;
            }

            txtResultado.Text = resultado.ToString();

            Label_Operacao.Text = "";
        }
        private void Btn_Calcular_MouseClick(object sender, MouseEventArgs e)
        {
            //código para quando o mouse clicar no botão Calcular, se necessário
        }

        private void Btn_MaiorMenor_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCaixa1.Text) || string.IsNullOrEmpty(txtCaixa2.Text))
            {
                MessageBox.Show("Por favor, preencha os dois números!");
                return;
            }

            double num1 = Convert.ToDouble(txtCaixa1.Text);
            double num2 = Convert.ToDouble(txtCaixa2.Text);

            if (num1 > num2)
            {
                MessageBox.Show($"O número {num1} é maior que o número {num2}.");
            }
            else if (num1 < num2)
            {
                MessageBox.Show($"O número {num2} é maior que o número {num1}.");
            }
            else
            {
                MessageBox.Show("Os dois números são iguais.");
            }
        }

        private void Btn_Parimpar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCaixa1.Text) || string.IsNullOrEmpty(txtCaixa2.Text))
            {
                MessageBox.Show("Por favor, preencha os dois números!");
                return;
            }

            double num1 = Convert.ToDouble(txtCaixa1.Text);
            double num2 = Convert.ToDouble(txtCaixa2.Text);

            //METODO 3
            if (num1 % 2 == 0)
            {
                MessageBox.Show($"O número {num1} é par. \nPressione OK para continuar.");
            }
            else
            {
                MessageBox.Show($"O número {num1} é ímpar. \nPressione OK para continuar.");
            }

            // Verificar se num2 é par ou ímpar
            if (num2 % 2 == 0)
            {
                MessageBox.Show($"O número {num2} é par.");
            }
            else
            {
                MessageBox.Show($"O número {num2} é ímpar.");
            }

        }
    }
}
