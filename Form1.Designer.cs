namespace Tabuada
{
    partial class frmTabuada
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTituloTabuada = new Label();
            lblQualTabuada = new Label();
            txtValorTabuada = new TextBox();
            lblResultadoTitulo = new Label();
            listValoresTabuada = new ListBox();
            btnVerTabuada = new Button();
            btnLimparTela = new Button();
            SuspendLayout();
            // 
            // lblTituloTabuada
            // 
            lblTituloTabuada.AutoSize = true;
            lblTituloTabuada.Font = new Font("Arial", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloTabuada.Location = new Point(187, 24);
            lblTituloTabuada.Name = "lblTituloTabuada";
            lblTituloTabuada.Size = new Size(377, 33);
            lblTituloTabuada.TabIndex = 0;
            lblTituloTabuada.Text = "Tabuada Multiplicação ( x )";
            // 
            // lblQualTabuada
            // 
            lblQualTabuada.AutoSize = true;
            lblQualTabuada.Location = new Point(12, 102);
            lblQualTabuada.Name = "lblQualTabuada";
            lblQualTabuada.Size = new Size(222, 20);
            lblQualTabuada.TabIndex = 1;
            lblQualTabuada.Text = "Digite Qual Tabuada Deseja Ver:";
            // 
            // txtValorTabuada
            // 
            txtValorTabuada.Location = new Point(240, 99);
            txtValorTabuada.Name = "txtValorTabuada";
            txtValorTabuada.Size = new Size(524, 27);
            txtValorTabuada.TabIndex = 2;
            // 
            // lblResultadoTitulo
            // 
            lblResultadoTitulo.AutoSize = true;
            lblResultadoTitulo.Font = new Font("Arial", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultadoTitulo.Location = new Point(289, 218);
            lblResultadoTitulo.Name = "lblResultadoTitulo";
            lblResultadoTitulo.Size = new Size(150, 33);
            lblResultadoTitulo.TabIndex = 3;
            lblResultadoTitulo.Text = "Resultado";
            // 
            // listValoresTabuada
            // 
            listValoresTabuada.FormattingEnabled = true;
            listValoresTabuada.Location = new Point(12, 270);
            listValoresTabuada.Name = "listValoresTabuada";
            listValoresTabuada.Size = new Size(776, 424);
            listValoresTabuada.TabIndex = 4;
            // 
            // btnVerTabuada
            // 
            btnVerTabuada.Font = new Font("Arial", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerTabuada.Location = new Point(187, 143);
            btnVerTabuada.Name = "btnVerTabuada";
            btnVerTabuada.Size = new Size(377, 67);
            btnVerTabuada.TabIndex = 5;
            btnVerTabuada.Text = "Clique Aqui Para Ver a Tabuada";
            btnVerTabuada.UseVisualStyleBackColor = true;
            btnVerTabuada.Click += btnVerTabuada_Click;
            // 
            // btnLimparTela
            // 
            btnLimparTela.Font = new Font("Arial", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimparTela.Location = new Point(187, 708);
            btnLimparTela.Name = "btnLimparTela";
            btnLimparTela.Size = new Size(377, 67);
            btnLimparTela.TabIndex = 6;
            btnLimparTela.Text = "Clique Aqui Para Limpar a Tela";
            btnLimparTela.UseVisualStyleBackColor = true;
            btnLimparTela.Click += btnLimparTela_Click;
            // 
            // frmTabuada
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 787);
            Controls.Add(btnLimparTela);
            Controls.Add(btnVerTabuada);
            Controls.Add(listValoresTabuada);
            Controls.Add(lblResultadoTitulo);
            Controls.Add(txtValorTabuada);
            Controls.Add(lblQualTabuada);
            Controls.Add(lblTituloTabuada);
            Name = "frmTabuada";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tabuada da Multiplicação";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTituloTabuada;
        private Label lblQualTabuada;
        private TextBox txtValorTabuada;
        private Label lblResultadoTitulo;
        private ListBox listValoresTabuada;
        private Button btnVerTabuada;
        private Button btnLimparTela;
    }
}
