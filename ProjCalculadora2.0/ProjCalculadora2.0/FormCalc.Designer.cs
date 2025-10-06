namespace ProjCalculadora2._0
{
    partial class Calculadora
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Calculadora));
            this.Label_1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCaixa1 = new System.Windows.Forms.TextBox();
            this.txtCaixa2 = new System.Windows.Forms.TextBox();
            this.txtResultado = new System.Windows.Forms.TextBox();
            this.Label_Linha = new System.Windows.Forms.Label();
            this.Btn_Mais = new System.Windows.Forms.Button();
            this.Btn_Menos = new System.Windows.Forms.Button();
            this.Btn_Divisao = new System.Windows.Forms.Button();
            this.Btn_Vezes = new System.Windows.Forms.Button();
            this.Btn_Calcular = new System.Windows.Forms.Button();
            this.Btn_Fechar = new System.Windows.Forms.Button();
            this.Btn_Limpar = new System.Windows.Forms.Button();
            this.Label_Operacao = new System.Windows.Forms.Label();
            this.Btn_MaiorMenor = new System.Windows.Forms.Button();
            this.Btn_Parimpar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Label_1
            // 
            this.Label_1.AutoSize = true;
            this.Label_1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_1.Location = new System.Drawing.Point(26, 29);
            this.Label_1.Name = "Label_1";
            this.Label_1.Size = new System.Drawing.Size(170, 31);
            this.Label_1.TabIndex = 0;
            this.Label_1.Text = "Calculadora";
          
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(28, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(434, 21);
            this.label2.TabIndex = 1;
            this.label2.Text = "Informe 2 números e, em seguida, cloque no botão \"=\"";
            // 
            // txtCaixa1
            // 
            this.txtCaixa1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F);
            this.txtCaixa1.Location = new System.Drawing.Point(86, 127);
            this.txtCaixa1.Name = "txtCaixa1";
            this.txtCaixa1.Size = new System.Drawing.Size(152, 53);
            this.txtCaixa1.TabIndex = 2;
            // 
            // txtCaixa2
            // 
            this.txtCaixa2.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F);
            this.txtCaixa2.Location = new System.Drawing.Point(86, 217);
            this.txtCaixa2.Name = "txtCaixa2";
            this.txtCaixa2.Size = new System.Drawing.Size(152, 53);
            this.txtCaixa2.TabIndex = 3;
            // 
            // txtResultado
            // 
            this.txtResultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 35F);
            this.txtResultado.Location = new System.Drawing.Point(86, 303);
            this.txtResultado.Name = "txtResultado";
            this.txtResultado.Size = new System.Drawing.Size(152, 60);
            this.txtResultado.TabIndex = 4;
            // 
            // Label_Linha
            // 
            this.Label_Linha.AutoSize = true;
            this.Label_Linha.Location = new System.Drawing.Point(69, 274);
            this.Label_Linha.Name = "Label_Linha";
            this.Label_Linha.Size = new System.Drawing.Size(193, 13);
            this.Label_Linha.TabIndex = 5;
            this.Label_Linha.Text = "_______________________________";
            // 
            // Btn_Mais
            // 
            this.Btn_Mais.BackColor = System.Drawing.Color.LightCoral;
            this.Btn_Mais.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.Btn_Mais.Location = new System.Drawing.Point(293, 146);
            this.Btn_Mais.Name = "Btn_Mais";
            this.Btn_Mais.Size = new System.Drawing.Size(60, 60);
            this.Btn_Mais.TabIndex = 6;
            this.Btn_Mais.Text = "+";
            this.Btn_Mais.UseVisualStyleBackColor = false;
            this.Btn_Mais.Click += new System.EventHandler(this.Btn_Mais_Click);
            // 
            // Btn_Menos
            // 
            this.Btn_Menos.BackColor = System.Drawing.Color.LightCoral;
            this.Btn_Menos.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.Btn_Menos.Location = new System.Drawing.Point(359, 146);
            this.Btn_Menos.Name = "Btn_Menos";
            this.Btn_Menos.Size = new System.Drawing.Size(60, 60);
            this.Btn_Menos.TabIndex = 7;
            this.Btn_Menos.Text = "-";
            this.Btn_Menos.UseVisualStyleBackColor = false;
            this.Btn_Menos.Click += new System.EventHandler(this.Btn_Menos_Click);
            // 
            // Btn_Divisao
            // 
            this.Btn_Divisao.BackColor = System.Drawing.Color.LightCoral;
            this.Btn_Divisao.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.Btn_Divisao.Location = new System.Drawing.Point(359, 211);
            this.Btn_Divisao.Name = "Btn_Divisao";
            this.Btn_Divisao.Size = new System.Drawing.Size(60, 60);
            this.Btn_Divisao.TabIndex = 9;
            this.Btn_Divisao.Text = "÷";
            this.Btn_Divisao.UseVisualStyleBackColor = false;
            this.Btn_Divisao.Click += new System.EventHandler(this.Btn_Divisao_Click);
            // 
            // Btn_Vezes
            // 
            this.Btn_Vezes.BackColor = System.Drawing.Color.LightCoral;
            this.Btn_Vezes.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.Btn_Vezes.Location = new System.Drawing.Point(293, 211);
            this.Btn_Vezes.Name = "Btn_Vezes";
            this.Btn_Vezes.Size = new System.Drawing.Size(60, 60);
            this.Btn_Vezes.TabIndex = 8;
            this.Btn_Vezes.Text = "x";
            this.Btn_Vezes.UseVisualStyleBackColor = false;
            this.Btn_Vezes.Click += new System.EventHandler(this.Btn_Vezes_Click);
            // 
            // Btn_Calcular
            // 
            this.Btn_Calcular.BackColor = System.Drawing.Color.LightCoral;
            this.Btn_Calcular.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.Btn_Calcular.Location = new System.Drawing.Point(293, 278);
            this.Btn_Calcular.Name = "Btn_Calcular";
            this.Btn_Calcular.Size = new System.Drawing.Size(126, 60);
            this.Btn_Calcular.TabIndex = 10;
            this.Btn_Calcular.Text = "=";
            this.Btn_Calcular.UseVisualStyleBackColor = false;
            this.Btn_Calcular.Click += new System.EventHandler(this.Btn_Calcular_Click);
            // 
            // Btn_Fechar
            // 
            this.Btn_Fechar.BackColor = System.Drawing.Color.LightCoral;
            this.Btn_Fechar.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.Btn_Fechar.Location = new System.Drawing.Point(32, 408);
            this.Btn_Fechar.Name = "Btn_Fechar";
            this.Btn_Fechar.Size = new System.Drawing.Size(126, 41);
            this.Btn_Fechar.TabIndex = 11;
            this.Btn_Fechar.Text = "Fechar";
            this.Btn_Fechar.UseVisualStyleBackColor = false;
            this.Btn_Fechar.Click += new System.EventHandler(this.Btn_Fechar_Click);
            // 
            // Btn_Limpar
            // 
            this.Btn_Limpar.BackColor = System.Drawing.Color.LightCoral;
            this.Btn_Limpar.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.Btn_Limpar.Location = new System.Drawing.Point(164, 408);
            this.Btn_Limpar.Name = "Btn_Limpar";
            this.Btn_Limpar.Size = new System.Drawing.Size(126, 41);
            this.Btn_Limpar.TabIndex = 12;
            this.Btn_Limpar.Text = "Limpar";
            this.Btn_Limpar.UseVisualStyleBackColor = false;
            this.Btn_Limpar.Click += new System.EventHandler(this.Btn_Limpar_Click);
            // 
            // Label_Operacao
            // 
            this.Label_Operacao.AutoSize = true;
            this.Label_Operacao.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.Label_Operacao.Location = new System.Drawing.Point(155, 186);
            this.Label_Operacao.Name = "Label_Operacao";
            this.Label_Operacao.Size = new System.Drawing.Size(0, 26);
            this.Label_Operacao.TabIndex = 13;
            // 
            // Btn_MaiorMenor
            // 
            this.Btn_MaiorMenor.BackColor = System.Drawing.Color.LightCoral;
            this.Btn_MaiorMenor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Btn_MaiorMenor.Location = new System.Drawing.Point(440, 164);
            this.Btn_MaiorMenor.Name = "Btn_MaiorMenor";
            this.Btn_MaiorMenor.Size = new System.Drawing.Size(126, 41);
            this.Btn_MaiorMenor.TabIndex = 14;
            this.Btn_MaiorMenor.Text = "Informe o maior";
            this.Btn_MaiorMenor.UseVisualStyleBackColor = false;
            this.Btn_MaiorMenor.Click += new System.EventHandler(this.Btn_MaiorMenor_Click);
            // 
            // Btn_Parimpar
            // 
            this.Btn_Parimpar.BackColor = System.Drawing.Color.LightCoral;
            this.Btn_Parimpar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Btn_Parimpar.Location = new System.Drawing.Point(439, 212);
            this.Btn_Parimpar.Name = "Btn_Parimpar";
            this.Btn_Parimpar.Size = new System.Drawing.Size(126, 41);
            this.Btn_Parimpar.TabIndex = 15;
            this.Btn_Parimpar.Text = "Par e Ímpar";
            this.Btn_Parimpar.UseVisualStyleBackColor = false;
            this.Btn_Parimpar.Click += new System.EventHandler(this.Btn_Parimpar_Click);
            // 
            // Calculadora
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Pink;
            this.ClientSize = new System.Drawing.Size(584, 461);
            this.Controls.Add(this.Btn_Parimpar);
            this.Controls.Add(this.Btn_MaiorMenor);
            this.Controls.Add(this.Label_Operacao);
            this.Controls.Add(this.Btn_Limpar);
            this.Controls.Add(this.Btn_Fechar);
            this.Controls.Add(this.Btn_Calcular);
            this.Controls.Add(this.Btn_Divisao);
            this.Controls.Add(this.Btn_Vezes);
            this.Controls.Add(this.Btn_Menos);
            this.Controls.Add(this.Btn_Mais);
            this.Controls.Add(this.Label_Linha);
            this.Controls.Add(this.txtResultado);
            this.Controls.Add(this.txtCaixa2);
            this.Controls.Add(this.txtCaixa1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Label_1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Calculadora";
            this.Text = "Calculadora";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Label_1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCaixa1;
        private System.Windows.Forms.TextBox txtCaixa2;
        private System.Windows.Forms.TextBox txtResultado;
        private System.Windows.Forms.Label Label_Linha;
        private System.Windows.Forms.Button Btn_Mais;
        private System.Windows.Forms.Button Btn_Menos;
        private System.Windows.Forms.Button Btn_Divisao;
        private System.Windows.Forms.Button Btn_Vezes;
        private System.Windows.Forms.Button Btn_Calcular;
        private System.Windows.Forms.Button Btn_Fechar;
        private System.Windows.Forms.Button Btn_Limpar;
        private System.Windows.Forms.Label Label_Operacao;
        private System.Windows.Forms.Button Btn_MaiorMenor;
        private System.Windows.Forms.Button Btn_Parimpar;
    }
}

