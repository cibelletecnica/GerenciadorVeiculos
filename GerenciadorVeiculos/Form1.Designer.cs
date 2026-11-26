namespace GerenciadorVeiculos
{
    partial class Form1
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
            txtModelo = new TextBox();
            txtDiaria = new TextBox();
            txtEspecifico = new TextBox();
            cmbTipo = new ComboBox();
            modelo = new Label();
            diaria = new Label();
            lblEspecifico = new Label();
            label3 = new Label();
            label1 = new Label();
            btnLimpar = new Button();
            btnSalvar = new Button();
            btnExcluir = new Button();
            btnEditar = new Button();
            dgvVeiculos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvVeiculos).BeginInit();
            SuspendLayout();
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(229, 101);
            txtModelo.Margin = new Padding(3, 4, 3, 4);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(214, 27);
            txtModelo.TabIndex = 0;
            // 
            // txtDiaria
            // 
            txtDiaria.Location = new Point(229, 197);
            txtDiaria.Margin = new Padding(3, 4, 3, 4);
            txtDiaria.Name = "txtDiaria";
            txtDiaria.Size = new Size(214, 27);
            txtDiaria.TabIndex = 1;
            // 
            // txtEspecifico
            // 
            txtEspecifico.Location = new Point(229, 296);
            txtEspecifico.Margin = new Padding(3, 4, 3, 4);
            txtEspecifico.Name = "txtEspecifico";
            txtEspecifico.Size = new Size(214, 27);
            txtEspecifico.TabIndex = 2;
            // 
            // cmbTipo
            // 
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Carro", "Moto" });
            cmbTipo.Location = new Point(229, 379);
            cmbTipo.Margin = new Padding(3, 4, 3, 4);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(214, 28);
            cmbTipo.TabIndex = 3;
            cmbTipo.SelectedIndexChanged += cmbTipo_SelectedIndexChanged;
            // 
            // modelo
            // 
            modelo.Location = new Point(0, 0);
            modelo.Name = "modelo";
            modelo.Size = new Size(114, 31);
            modelo.TabIndex = 8;
            // 
            // diaria
            // 
            diaria.AutoSize = true;
            diaria.Location = new Point(86, 208);
            diaria.Name = "diaria";
            diaria.Size = new Size(49, 20);
            diaria.TabIndex = 5;
            diaria.Text = "Diaria";
            // 
            // lblEspecifico
            // 
            lblEspecifico.AutoSize = true;
            lblEspecifico.Location = new Point(86, 307);
            lblEspecifico.Name = "lblEspecifico";
            lblEspecifico.Size = new Size(49, 20);
            lblEspecifico.TabIndex = 6;
            lblEspecifico.Text = "Portas";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(86, 383);
            label3.Name = "label3";
            label3.Size = new Size(39, 20);
            label3.TabIndex = 7;
            label3.Text = "Tipo";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(87, 105);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 9;
            label1.Text = "Modelo";
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(70, 512);
            btnLimpar.Margin = new Padding(3, 4, 3, 4);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(149, 68);
            btnLimpar.TabIndex = 11;
            btnLimpar.Text = "Novo / Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(295, 512);
            btnSalvar.Margin = new Padding(3, 4, 3, 4);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(149, 68);
            btnSalvar.TabIndex = 12;
            btnSalvar.Text = "Cadastrar Veículo";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(294, 610);
            btnExcluir.Margin = new Padding(3, 4, 3, 4);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(149, 68);
            btnExcluir.TabIndex = 13;
            btnExcluir.Text = "Excluir Veículo";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(70, 610);
            btnEditar.Margin = new Padding(3, 4, 3, 4);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(149, 68);
            btnEditar.TabIndex = 14;
            btnEditar.Text = "Salvar Alterações";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // dgvVeiculos
            // 
            dgvVeiculos.AllowUserToAddRows = false;
            dgvVeiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVeiculos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVeiculos.Location = new Point(70, 703);
            dgvVeiculos.MultiSelect = false;
            dgvVeiculos.Name = "dgvVeiculos";
            dgvVeiculos.ReadOnly = true;
            dgvVeiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVeiculos.Size = new Size(373, 192);
            dgvVeiculos.TabIndex = 15;
            dgvVeiculos.CellClick += dgvVeiculos_CellClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1371, 907);
            Controls.Add(dgvVeiculos);
            Controls.Add(btnEditar);
            Controls.Add(btnExcluir);
            Controls.Add(btnSalvar);
            Controls.Add(btnLimpar);
            Controls.Add(label1);
            Controls.Add(label3);
            Controls.Add(lblEspecifico);
            Controls.Add(diaria);
            Controls.Add(modelo);
            Controls.Add(cmbTipo);
            Controls.Add(txtEspecifico);
            Controls.Add(txtDiaria);
            Controls.Add(txtModelo);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvVeiculos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtModelo;
        private TextBox txtDiaria;
        private TextBox txtEspecifico;
        private ComboBox cmbTipo;
        private Label modelo;
        private Label diaria;
        private Label lblEspecifico;
        private Label label3;
        private Label label1;
        private Button btnLimpar;
        private Button btnSalvar;
        private Button btnExcluir;
        private Button btnEditar;
        private DataGridView dgvVeiculos;
    }
}
