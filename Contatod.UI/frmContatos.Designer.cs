namespace Contatos.UI;

partial class frmContatos
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblId = new Label();
        lblNome = new Label();
        txtNome = new TextBox();
        lblTelefone = new Label();
        txtTelefone = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        btnNovo = new Button();
        btnCadastrar = new Button();
        btnAtualizar = new Button();
        btnExcluir = new Button();
        btnRecarregar = new Button();
        dgvContatos = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)dgvContatos).BeginInit();
        SuspendLayout();
        //
        // lblId
        //
        lblId.AutoSize = true;
        lblId.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblId.ForeColor = Color.FromArgb(0, 71, 139);
        lblId.Location = new Point(20, 15);
        lblId.Name = "lblId";
        lblId.Size = new Size(48, 19);
        lblId.TabIndex = 0;
        lblId.Text = "ID: -";
        //
        // lblNome
        //
        lblNome.AutoSize = true;
        lblNome.Location = new Point(20, 45);
        lblNome.Name = "lblNome";
        lblNome.Size = new Size(40, 15);
        lblNome.TabIndex = 1;
        lblNome.Text = "Nome";
        //
        // txtNome
        //
        txtNome.Location = new Point(20, 65);
        txtNome.MaxLength = 100;
        txtNome.Name = "txtNome";
        txtNome.Size = new Size(380, 23);
        txtNome.TabIndex = 2;
        //
        // lblTelefone
        //
        lblTelefone.AutoSize = true;
        lblTelefone.Location = new Point(420, 45);
        lblTelefone.Name = "lblTelefone";
        lblTelefone.Size = new Size(51, 15);
        lblTelefone.TabIndex = 3;
        lblTelefone.Text = "Telefone";
        //
        // txtTelefone
        //
        txtTelefone.Location = new Point(420, 65);
        txtTelefone.MaxLength = 20;
        txtTelefone.Name = "txtTelefone";
        txtTelefone.Size = new Size(240, 23);
        txtTelefone.TabIndex = 4;
        //
        // lblEmail
        //
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(20, 100);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(41, 15);
        lblEmail.TabIndex = 5;
        lblEmail.Text = "E-mail";
        //
        // txtEmail
        //
        txtEmail.Location = new Point(20, 120);
        txtEmail.MaxLength = 150;
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(640, 23);
        txtEmail.TabIndex = 6;
        //
        // btnNovo
        //
        btnNovo.Location = new Point(20, 160);
        btnNovo.Name = "btnNovo";
        btnNovo.Size = new Size(120, 34);
        btnNovo.TabIndex = 7;
        btnNovo.Text = "Novo / Limpar";
        btnNovo.UseVisualStyleBackColor = true;
        btnNovo.Click += btnNovo_Click;
        //
        // btnCadastrar
        //
        btnCadastrar.BackColor = Color.FromArgb(46, 139, 87);
        btnCadastrar.FlatStyle = FlatStyle.Flat;
        btnCadastrar.ForeColor = Color.White;
        btnCadastrar.Location = new Point(150, 160);
        btnCadastrar.Name = "btnCadastrar";
        btnCadastrar.Size = new Size(110, 34);
        btnCadastrar.TabIndex = 8;
        btnCadastrar.Text = "Cadastrar";
        btnCadastrar.UseVisualStyleBackColor = false;
        btnCadastrar.Click += btnCadastrar_Click;
        //
        // btnAtualizar
        //
        btnAtualizar.BackColor = Color.FromArgb(0, 71, 139);
        btnAtualizar.FlatStyle = FlatStyle.Flat;
        btnAtualizar.ForeColor = Color.White;
        btnAtualizar.Location = new Point(270, 160);
        btnAtualizar.Name = "btnAtualizar";
        btnAtualizar.Size = new Size(110, 34);
        btnAtualizar.TabIndex = 9;
        btnAtualizar.Text = "Atualizar";
        btnAtualizar.UseVisualStyleBackColor = false;
        btnAtualizar.Click += btnAtualizar_Click;
        //
        // btnExcluir
        //
        btnExcluir.BackColor = Color.FromArgb(192, 57, 43);
        btnExcluir.FlatStyle = FlatStyle.Flat;
        btnExcluir.ForeColor = Color.White;
        btnExcluir.Location = new Point(390, 160);
        btnExcluir.Name = "btnExcluir";
        btnExcluir.Size = new Size(110, 34);
        btnExcluir.TabIndex = 10;
        btnExcluir.Text = "Excluir";
        btnExcluir.UseVisualStyleBackColor = false;
        btnExcluir.Click += btnExcluir_Click;
        //
        // btnRecarregar
        //
        btnRecarregar.Location = new Point(510, 160);
        btnRecarregar.Name = "btnRecarregar";
        btnRecarregar.Size = new Size(110, 34);
        btnRecarregar.TabIndex = 11;
        btnRecarregar.Text = "Recarregar";
        btnRecarregar.UseVisualStyleBackColor = true;
        btnRecarregar.Click += btnRecarregar_Click;
        //
        // dgvContatos
        //
        dgvContatos.AllowUserToAddRows = false;
        dgvContatos.AllowUserToDeleteRows = false;
        dgvContatos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvContatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvContatos.BackgroundColor = Color.White;
        dgvContatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvContatos.Location = new Point(20, 210);
        dgvContatos.MultiSelect = false;
        dgvContatos.Name = "dgvContatos";
        dgvContatos.ReadOnly = true;
        dgvContatos.RowHeadersVisible = false;
        dgvContatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvContatos.Size = new Size(640, 280);
        dgvContatos.TabIndex = 12;
        dgvContatos.CellClick += dgvContatos_CellClick;
        //
        // frmContatos
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(243, 245, 249);
        ClientSize = new Size(680, 510);
        Controls.Add(dgvContatos);
        Controls.Add(btnRecarregar);
        Controls.Add(btnExcluir);
        Controls.Add(btnAtualizar);
        Controls.Add(btnCadastrar);
        Controls.Add(btnNovo);
        Controls.Add(txtEmail);
        Controls.Add(lblEmail);
        Controls.Add(txtTelefone);
        Controls.Add(lblTelefone);
        Controls.Add(txtNome);
        Controls.Add(lblNome);
        Controls.Add(lblId);
        MinimumSize = new Size(696, 400);
        Name = "frmContatos";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Agenda Telefônica";
        Load += frmContatos_Load;
        ((System.ComponentModel.ISupportInitialize)dgvContatos).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblId;
    private Label lblNome;
    private TextBox txtNome;
    private Label lblTelefone;
    private TextBox txtTelefone;
    private Label lblEmail;
    private TextBox txtEmail;
    private Button btnNovo;
    private Button btnCadastrar;
    private Button btnAtualizar;
    private Button btnExcluir;
    private Button btnRecarregar;
    private DataGridView dgvContatos;
}
