using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjCalculadora2._0

    ///descobrir como consertar o +/-
{
    public partial class FormVisorUnCalc: Form
    {

        public FormVisorUnCalc()
        {
            InitializeComponent();
            this.KeyPreview = true;
        }

        double numeroanterior;
        string operacao;
        bool limpar = false;
        bool botaopressionado = false;

        private void F_numeros(object sender, EventArgs e)
        {
            Button botao = sender as Button;
            if (botao == null) return; 

            string numeroPressionado = botao.Text;

            botaopressionado = true;

            if (Lbl_Visor.Font.Size == 15)
            {
                Lbl_Visor.Font = new Font(Lbl_Visor.Font.FontFamily, Lbl_Visor.Font.Size - 15);
            }

            // confere se precisa limpar o visor
            if (limpar)
            {
                Lbl_Visor.Text = "";
                limpar = false;
            }

            // caso o usuario tente colocar virgula onde nao deve
            if (numeroPressionado == "," && Lbl_Visor.Text.Contains(","))
            {
                return;
            }

            if (Lbl_Visor.Text == "0" && numeroPressionado != ",")
            {
                Lbl_Visor.Text = numeroPressionado;
            }
            else
            {
                Lbl_Visor.Text += numeroPressionado;
            }

            botaopressionado = false;
        }

        private void F_operacoes(object sender, EventArgs e)
        {
            numeroanterior = double.Parse(Lbl_Visor.Text);
            operacao = ((Button)sender).Text;
            limpar = true;

            switch (operacao)
            {
                case "x²":
                    Lbl_Visor.Text = Math.Pow(numeroanterior, 2).ToString();
                    Lbl_historico.Text = $"{numeroanterior}²";
                    break;

                case "1/x":
                    if (numeroanterior == 0)
                    {
                        Lbl_Visor.Text = "Erro";
                        return;
                    }
                    Lbl_Visor.Text = (1 / numeroanterior).ToString();
                    Lbl_historico.Text = $"1/{numeroanterior}";
                    break;

                case "√":
                    Lbl_Visor.Text = Math.Sqrt(numeroanterior).ToString();
                    Lbl_historico.Text = $"√{numeroanterior}";
                    break;

                case "^":
                    Lbl_historico.Text = $"{numeroanterior} ^ ";
                    break;

                default:
                    Lbl_historico.Text = $"{numeroanterior} {operacao} ";
                    break;
            }
        }


        private void Btn_igual_Click(object sender, EventArgs e)
        {
            double numeroatual = double.Parse(Lbl_Visor.Text);
            Lbl_historico.Text += numeroatual.ToString();

            switch (operacao)
            {
                case "+":
                    Lbl_Visor.Text = (numeroanterior + numeroatual).ToString();
                    break;

                case "-":
                    Lbl_Visor.Text = (numeroanterior - numeroatual).ToString();
                    break;

                case "x":
                    Lbl_Visor.Text = (numeroanterior * numeroatual).ToString();
                    break;

                case "÷":
                    if (numeroatual == 0)
                    {
                        Lbl_Visor.Font = new Font(Lbl_Visor.Font.FontFamily, Lbl_Visor.Font.Size - 15);
                        Lbl_Visor.Text = "Não é possivel dividir por 0!";
                        limpar = true;
                    }
                    else
                    {
                        Lbl_Visor.Text = (numeroanterior / numeroatual).ToString();
                    }
                    break;

                case "^":
                    Lbl_Visor.Text = Math.Pow(numeroanterior, numeroatual).ToString();
                    break;

                case "√":
                    double numero = double.Parse(Lbl_Visor.Text);
                    Lbl_Visor.Text = Math.Sqrt(numero).ToString();
                    break;

                case "1/x":
                    Lbl_Visor.Text = (1 / numeroatual).ToString();
                    break;
            }

            limpar = true;
        }

        private void Btn_Backspace_Click(object sender, EventArgs e)
        {
            string numero = Lbl_Visor.Text;

            if (numero.Length == 1)
            {
                Lbl_Visor.Text = "0";
            }

            else
            {
                Lbl_Visor.Text = numero.Substring(0, numero.Length - 1);
            }

        }

        private void FormVisorUnCalc_KeyDown(object sender, KeyEventArgs e)
        {
            string tecla = e.KeyCode.ToString();
            Button botao = new Button();

            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }

            if ((e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9) || (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9 && !e.Shift))
            {
                botao.Text = tecla.Substring(tecla.Length - 1, 1);
                F_numeros(botao, e);
            }

            if (e.KeyCode == Keys.Back)
            {
                Btn_Backspace_Click(sender, e);
            }

            if (e.KeyCode == Keys.Add || e.KeyCode == Keys.Oemplus) 
            {
                botao.Text = "+";
                F_operacoes(botao, e);
            }
            else if (e.KeyCode == Keys.Subtract || e.KeyCode == Keys.OemMinus) 
            {
                botao.Text = "-";
                F_operacoes(botao, e);
            }
            else if (e.KeyCode == Keys.Multiply) 
            {
                botao.Text = "x";
                F_operacoes(botao, e);
            }
            else if (e.KeyCode == Keys.Divide || e.KeyCode == Keys.Oem2) 
            {
                botao.Text = "÷";
                F_operacoes(botao, e);
            }
            else if (e.KeyCode == Keys.D6 && e.Shift) 
            {
                e.SuppressKeyPress = true; //faz com que o 6 nao passe pra operação
                botao.Text = "^";
                F_operacoes(botao, e);
            }

            if (e.KeyCode == Keys.Enter)
            {
                Btn_igual_Click(sender, e);
            }

            Lbl_Visor.Focus();
        }


        private void Btn_Clear_Click(object sender, EventArgs e)
        {
            numeroanterior = 0;
            operacao = "";
            Lbl_Visor.Text = "0";
            Lbl_historico.Text = "";
        }

        private void Btn_Close_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Btn_CE_Click(object sender, EventArgs e)
        {
            Lbl_Visor.Text = "";
        }

        private void FormVisorUnCalc_Load(object sender, EventArgs e)
        {
            Lbl_Visor.Focus();
        }

        /*private void Btn_MaisMenos_Click(object sender, EventArgs e) //chat gpt
        {
            if (Lbl_Visor.Text != "0") // Evita mudar o sinal do zero
            {
                double sinal = double.Parse(Lbl_Visor.Text);
                sinal = -sinal;
                Lbl_Visor.Text = sinal.ToString();
                Lbl_historico.Text = sinal.ToString(); // Atualiza o histórico corretamente
            }
        }*/

        private void Btn_MaisMenos_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Lbl_Visor.Text) || Lbl_Visor.Text == "Erro")
                return;

            if (double.TryParse(Lbl_Visor.Text.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out double valor))
            {
                valor = -valor;

                Lbl_Visor.Text = valor.ToString().Replace('.', ',');

                if (!string.IsNullOrWhiteSpace(Lbl_historico.Text))
                    Lbl_historico.Text = Lbl_historico.Text.Contains("=") ? "" : Lbl_historico.Text;
            }
        }

    }
}
