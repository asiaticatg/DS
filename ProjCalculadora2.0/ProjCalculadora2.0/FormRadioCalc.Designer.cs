namespace ProjCalculadora2._0
{
    partial class FormRadioCalc
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRadioCalc));
            this.radioBtnSomar = new System.Windows.Forms.RadioButton();
            this.radioBtnSubtrair = new System.Windows.Forms.RadioButton();
            this.radioBtnMultiplicar = new System.Windows.Forms.RadioButton();
            this.radioBtnDividir = new System.Windows.Forms.RadioButton();
            this.radioBtnPotenciar = new System.Windows.Forms.RadioButton();
            this.txtCaixa1 = new System.Windows.Forms.TextBox();
            this.txtCaixa2 = new System.Windows.Forms.TextBox();
            this.label_operacao = new System.Windows.Forms.Label();
            this.txtResultado = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Btn_Calcular = new System.Windows.Forms.Button();
            this.Btn_Limpar = new System.Windows.Forms.Button();
            this.Btn_Fechar = new System.Windows.Forms.Button();
            this.pageSetupDialog1 = new System.Windows.Forms.PageSetupDialog();
            this.SuspendLayout();
            // 
            // radioBtnSomar
            // 
            this.radioBtnSomar.AutoSize = true;
            this.radioBtnSomar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtnSomar.ForeColor = System.Drawing.Color.Black;
            this.radioBtnSomar.Location = new System.Drawing.Point(41, 109);
            this.radioBtnSomar.Margin = new System.Windows.Forms.Padding(2);
            this.radioBtnSomar.Name = "radioBtnSomar";
            this.radioBtnSomar.Size = new System.Drawing.Size(67, 21);
            this.radioBtnSomar.TabIndex = 0;
            this.radioBtnSomar.Text = "Somar";
            this.radioBtnSomar.UseVisualStyleBackColor = true;
            this.radioBtnSomar.CheckedChanged += new System.EventHandler(this.radioBtnSomar_CheckedChanged);
            // 
            // radioBtnSubtrair
            // 
            this.radioBtnSubtrair.AutoSize = true;
            this.radioBtnSubtrair.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtnSubtrair.Location = new System.Drawing.Point(41, 136);
            this.radioBtnSubtrair.Margin = new System.Windows.Forms.Padding(2);
            this.radioBtnSubtrair.Name = "radioBtnSubtrair";
            this.radioBtnSubtrair.Size = new System.Drawing.Size(76, 21);
            this.radioBtnSubtrair.TabIndex = 1;
            this.radioBtnSubtrair.Text = "Subtrair";
            this.radioBtnSubtrair.UseVisualStyleBackColor = true;
            this.radioBtnSubtrair.CheckedChanged += new System.EventHandler(this.radioBtnSubtrair_CheckedChanged);
            // 
            // radioBtnMultiplicar
            // 
            this.radioBtnMultiplicar.AutoSize = true;
            this.radioBtnMultiplicar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtnMultiplicar.Location = new System.Drawing.Point(41, 163);
            this.radioBtnMultiplicar.Margin = new System.Windows.Forms.Padding(2);
            this.radioBtnMultiplicar.Name = "radioBtnMultiplicar";
            this.radioBtnMultiplicar.Size = new System.Drawing.Size(89, 21);
            this.radioBtnMultiplicar.TabIndex = 2;
            this.radioBtnMultiplicar.Text = "Multiplicar";
            this.radioBtnMultiplicar.UseVisualStyleBackColor = true;
            this.radioBtnMultiplicar.CheckedChanged += new System.EventHandler(this.radioBtnMultiplicar_CheckedChanged);
            // 
            // radioBtnDividir
            // 
            this.radioBtnDividir.AutoSize = true;
            this.radioBtnDividir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtnDividir.Location = new System.Drawing.Point(41, 190);
            this.radioBtnDividir.Margin = new System.Windows.Forms.Padding(2);
            this.radioBtnDividir.Name = "radioBtnDividir";
            this.radioBtnDividir.Size = new System.Drawing.Size(65, 21);
            this.radioBtnDividir.TabIndex = 3;
            this.radioBtnDividir.Text = "Dividir";
            this.radioBtnDividir.UseVisualStyleBackColor = true;
            this.radioBtnDividir.CheckedChanged += new System.EventHandler(this.radioBtnDividir_CheckedChanged);
            // 
            // radioBtnPotenciar
            // 
            this.radioBtnPotenciar.AutoSize = true;
            this.radioBtnPotenciar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtnPotenciar.Location = new System.Drawing.Point(41, 217);
            this.radioBtnPotenciar.Margin = new System.Windows.Forms.Padding(2);
            this.radioBtnPotenciar.Name = "radioBtnPotenciar";
            this.radioBtnPotenciar.Size = new System.Drawing.Size(104, 21);
            this.radioBtnPotenciar.TabIndex = 4;
            this.radioBtnPotenciar.Text = "Potenciação";
            this.radioBtnPotenciar.UseVisualStyleBackColor = true;
            this.radioBtnPotenciar.CheckedChanged += new System.EventHandler(this.radioBtnPotenciar_CheckedChanged);
            // 
            // txtCaixa1
            // 
            this.txtCaixa1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCaixa1.Location = new System.Drawing.Point(193, 112);
            this.txtCaixa1.Margin = new System.Windows.Forms.Padding(2);
            this.txtCaixa1.Name = "txtCaixa1";
            this.txtCaixa1.Size = new System.Drawing.Size(110, 29);
            this.txtCaixa1.TabIndex = 5;
            // 
            // txtCaixa2
            // 
            this.txtCaixa2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCaixa2.Location = new System.Drawing.Point(193, 151);
            this.txtCaixa2.Margin = new System.Windows.Forms.Padding(2);
            this.txtCaixa2.Name = "txtCaixa2";
            this.txtCaixa2.Size = new System.Drawing.Size(110, 29);
            this.txtCaixa2.TabIndex = 6;
            // 
            // label_operacao
            // 
            this.label_operacao.AutoSize = true;
            this.label_operacao.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_operacao.Location = new System.Drawing.Point(161, 140);
            this.label_operacao.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_operacao.Name = "label_operacao";
            this.label_operacao.Size = new System.Drawing.Size(16, 17);
            this.label_operacao.TabIndex = 7;
            this.label_operacao.Text = "?";
            // 
            // txtResultado
            // 
            this.txtResultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtResultado.Location = new System.Drawing.Point(193, 204);
            this.txtResultado.Margin = new System.Windows.Forms.Padding(2);
            this.txtResultado.Name = "txtResultado";
            this.txtResultado.Size = new System.Drawing.Size(110, 29);
            this.txtResultado.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Berlin Sans FB", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(37, 46);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 21);
            this.label2.TabIndex = 9;
            this.label2.Text = "Calculadora";
            // 
            // Btn_Calcular
            // 
            this.Btn_Calcular.Location = new System.Drawing.Point(25, 301);
            this.Btn_Calcular.Margin = new System.Windows.Forms.Padding(2);
            this.Btn_Calcular.Name = "Btn_Calcular";
            this.Btn_Calcular.Size = new System.Drawing.Size(68, 25);
            this.Btn_Calcular.TabIndex = 10;
            this.Btn_Calcular.Text = "Calcular";
            this.Btn_Calcular.UseVisualStyleBackColor = true;
            this.Btn_Calcular.Click += new System.EventHandler(this.Btn_Calcular_Click_1);
            // 
            // Btn_Limpar
            // 
            this.Btn_Limpar.Location = new System.Drawing.Point(131, 301);
            this.Btn_Limpar.Margin = new System.Windows.Forms.Padding(2);
            this.Btn_Limpar.Name = "Btn_Limpar";
            this.Btn_Limpar.Size = new System.Drawing.Size(68, 25);
            this.Btn_Limpar.TabIndex = 11;
            this.Btn_Limpar.Text = "Limpar";
            this.Btn_Limpar.UseVisualStyleBackColor = true;
            this.Btn_Limpar.Click += new System.EventHandler(this.Btn_Limpar_Click);
            // 
            // Btn_Fechar
            // 
            this.Btn_Fechar.Location = new System.Drawing.Point(234, 301);
            this.Btn_Fechar.Margin = new System.Windows.Forms.Padding(2);
            this.Btn_Fechar.Name = "Btn_Fechar";
            this.Btn_Fechar.Size = new System.Drawing.Size(68, 25);
            this.Btn_Fechar.TabIndex = 12;
            this.Btn_Fechar.Text = "Fechar";
            this.Btn_Fechar.UseVisualStyleBackColor = true;
            this.Btn_Fechar.Click += new System.EventHandler(this.Btn_Fechar_Click);
            // 
            // FormRadioCalc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PowderBlue;
            this.ClientSize = new System.Drawing.Size(349, 359);
            this.Controls.Add(this.Btn_Fechar);
            this.Controls.Add(this.Btn_Limpar);
            this.Controls.Add(this.Btn_Calcular);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtResultado);
            this.Controls.Add(this.label_operacao);
            this.Controls.Add(this.txtCaixa2);
            this.Controls.Add(this.txtCaixa1);
            this.Controls.Add(this.radioBtnPotenciar);
            this.Controls.Add(this.radioBtnDividir);
            this.Controls.Add(this.radioBtnMultiplicar);
            this.Controls.Add(this.radioBtnSubtrair);
            this.Controls.Add(this.radioBtnSomar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormRadioCalc";
            this.Text = "Calculadora com radio buttons";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton radioBtnSomar;
        private System.Windows.Forms.RadioButton radioBtnSubtrair;
        private System.Windows.Forms.RadioButton radioBtnMultiplicar;
        private System.Windows.Forms.RadioButton radioBtnDividir;
        private System.Windows.Forms.RadioButton radioBtnPotenciar;
        protected internal System.Windows.Forms.TextBox txtCaixa1;
        protected internal System.Windows.Forms.TextBox txtCaixa2;
        private System.Windows.Forms.Label label_operacao;
        protected internal System.Windows.Forms.TextBox txtResultado;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button Btn_Calcular;
        private System.Windows.Forms.Button Btn_Limpar;
        private System.Windows.Forms.Button Btn_Fechar;
        private System.Windows.Forms.PageSetupDialog pageSetupDialog1;
    }
}