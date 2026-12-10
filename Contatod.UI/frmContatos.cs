// Arquivo: Contatos.UI\frmContatos.cs
// Propósito: a tela da agenda — lista, seleciona, cadastra, atualiza e exclui contatos.

using Contatos.Application.Interfaces;
using Contatos.Domain.Entities;
using Contatos.Infrastructure.Services;

namespace Contatos.UI;

public partial class frmContatos : Form
{
    private readonly IContatoService _service;
    private int? _idSelecionado; // null = nenhum contato selecionado

    public frmContatos(IContatoService service)
    {
        InitializeComponent();
        _service = service;
    }

    // ---------- LISTAR (GET /api/contatos) ----------
    private async void frmContatos_Load(object sender, EventArgs e)
    {
        Limpar();
        await CarregarListaAsync();
    }

    private async Task CarregarListaAsync()
    {
        DefinirOcupado(true);
        try
        {
            dgvContatos.DataSource = await _service.ObterTodosAsync();
        }
        catch (ApiException ex)
        {
            MostrarErro(ex.Message);
        }
        finally
        {
            DefinirOcupado(false);
        }
    }

    private async void btnRecarregar_Click(object sender, EventArgs e)
    {
        await CarregarListaAsync();
    }

    // ---------- SELECIONAR (GET /api/contatos/{id}) ----------
    private async void dgvContatos_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return; // clicou no cabeçalho

        var linha = dgvContatos.Rows[e.RowIndex];
        int id = Convert.ToInt32(linha.Cells["Id"].Value);

        try
        {
            var contato = await _service.ObterPorIdAsync(id);
            if (contato == null)
            {
                MostrarErro("Contato não encontrado.");
                return;
            }

            _idSelecionado = contato.Id;
            lblId.Text = $"ID: {contato.Id}";
            txtNome.Text = contato.Nome;
            txtTelefone.Text = contato.Telefone;
            txtEmail.Text = contato.Email ?? "";
        }
        catch (ApiException ex)
        {
            MostrarErro(ex.Message);
        }
    }

    // ---------- CADASTRAR (POST /api/contatos) ----------
    private async void btnCadastrar_Click(object sender, EventArgs e)
    {
        if (!CamposValidos()) return;

        DefinirOcupado(true);
        try
        {
            await _service.CriarAsync(LerCampos());
            MessageBox.Show("Contato cadastrado!", "Sucesso");
            Limpar();
            await CarregarListaAsync();
        }
        catch (ApiException ex)
        {
            MostrarErro(ex.Message);
        }
        finally
        {
            DefinirOcupado(false);
        }
    }

    // ---------- ATUALIZAR (PUT /api/contatos/{id}) ----------
    private async void btnAtualizar_Click(object sender, EventArgs e)
    {
        if (_idSelecionado == null)
        {
            MostrarErro("Selecione um contato na lista.");
            return;
        }
        if (!CamposValidos()) return;

        DefinirOcupado(true);
        try
        {
            await _service.AtualizarAsync(LerCampos());
            MessageBox.Show("Contato atualizado!", "Sucesso");
            await CarregarListaAsync();
        }
        catch (ApiException ex)
        {
            MostrarErro(ex.Message);
        }
        finally
        {
            DefinirOcupado(false);
        }
    }

    // ---------- EXCLUIR (DELETE /api/contatos/{id}) ----------
    private async void btnExcluir_Click(object sender, EventArgs e)
    {
        if (_idSelecionado == null)
        {
            MostrarErro("Selecione um contato na lista.");
            return;
        }

        var resposta = MessageBox.Show($"Deseja excluir {txtNome.Text}?", "Confirmar",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (resposta != DialogResult.Yes) return;

        DefinirOcupado(true);
        try
        {
            await _service.DeletarAsync(_idSelecionado.Value);
            Limpar();
            await CarregarListaAsync();
        }
        catch (ApiException ex)
        {
            MostrarErro(ex.Message);
        }
        finally
        {
            DefinirOcupado(false);
        }
    }

    // ---------- AUXILIARES ----------
    private void btnNovo_Click(object sender, EventArgs e)
    {
        Limpar();
    }

    private Contato LerCampos()
    {
        return new Contato
        {
            Id = _idSelecionado ?? 0,
            Nome = txtNome.Text.Trim(),
            Telefone = txtTelefone.Text.Trim(),
            Email = string.IsNullOrWhiteSpace(txtEmail.Text)
                ? null                    // e-mail vazio vira null: é opcional na API
                : txtEmail.Text.Trim()
        };
    }

    // Exercício 2: valida na tela antes de chamar a API
    private bool CamposValidos()
    {
        if (string.IsNullOrWhiteSpace(txtNome.Text))
        {
            MostrarErro("O nome é obrigatório.");
            txtNome.Focus();
            return false;
        }
        if (string.IsNullOrWhiteSpace(txtTelefone.Text))
        {
            MostrarErro("O telefone é obrigatório.");
            txtTelefone.Focus();
            return false;
        }
        return true;
    }

    // Exercício 3: desabilita os botões enquanto a API responde (evita clique duplo)
    private void DefinirOcupado(bool ocupado)
    {
        btnNovo.Enabled = !ocupado;
        btnCadastrar.Enabled = !ocupado;
        btnAtualizar.Enabled = !ocupado;
        btnExcluir.Enabled = !ocupado;
        btnRecarregar.Enabled = !ocupado;
        UseWaitCursor = ocupado;
    }

    private void Limpar()
    {
        _idSelecionado = null;
        lblId.Text = "ID: -";
        txtNome.Clear();
        txtTelefone.Clear();
        txtEmail.Clear();
        txtNome.Focus();
    }

    private static void MostrarErro(string mensagem)
    {
        MessageBox.Show(mensagem, "Erro",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
} // fim da classe frmContatos
