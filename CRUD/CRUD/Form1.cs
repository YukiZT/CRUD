using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace CRUD
{
    public partial class Form1 : Form
    {
        MySqlConnection Conexao;
        string connString = "datasource=localhost;username=root;" +
                            "password=;database=agenda";

        public Form1()
        {
            InitializeComponent();
            lstContatos.View = View.Details;
            lstContatos.Columns.Add("ID", 50);
            lstContatos.Columns.Add("Nome", 150);
            lstContatos.Columns.Add("Email", 150);
            lstContatos.Columns.Add("Telefone", 100);
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new MySqlConnection(connString))
                using (var cmd = new MySqlCommand("INSERT INTO contatos (nome, email, telefone) VALUES (@nome, @email, @telefone)", conn))
                {
                    cmd.Parameters.AddWithValue("@nome", txtNome.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@telefone", txtTelefone.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Contato salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Atualiza lista após salvar
                CarregarContatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar contato: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarContatos()
        {
            try
            {
                using (var conn = new MySqlConnection(connString))
                using (var cmd = new MySqlCommand("SELECT * FROM contatos", conn))
                {
                    conn.Open();
                    MySqlDataReader reader = cmd.ExecuteReader();
                    lstContatos.Items.Clear();

                    while (reader.Read())
                    {
                        string[] row =
                        {
                    reader["id"].ToString(),
                    reader["nome"].ToString(),
                    reader["email"].ToString(),
                    reader["telefone"].ToString()
                };
                        lstContatos.Items.Add(new ListViewItem(row));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar contatos: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            try
            {
                Conexao = new MySqlConnection(connString);

                string sql = "SELECT * FROM contatos " +
                             "WHERE nome LIKE @query OR email LIKE @query";

                MySqlCommand comando = new MySqlCommand(sql, Conexao);
                comando.Parameters.AddWithValue("@query", "%" + txtLocalizar.Text + "%");

                Conexao.Open();
                MySqlDataReader reader = comando.ExecuteReader();

                lstContatos.Items.Clear();

                while (reader.Read())
                {
                    string[] row =
                    {
                        reader["id"].ToString(),
                        reader["nome"].ToString(),
                        reader["email"].ToString(),
                        reader["telefone"].ToString()
                    };

                    var linha_listview = new ListViewItem(row);
                    lstContatos.Items.Add(linha_listview);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao consultar registro no banco: " + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (Conexao != null)
                    Conexao.Close();
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            try
            {
                Conexao = new MySqlConnection(connString);

                string sql = "UPDATE contatos SET nome = @nome, email = @email, telefone = @telefone WHERE id = @id";

                MySqlCommand comando = new MySqlCommand(sql, Conexao);

                comando.Parameters.AddWithValue("@nome", txtNome.Text);
                comando.Parameters.AddWithValue("@email", txtEmail.Text);
                comando.Parameters.AddWithValue("@telefone", txtTelefone.Text);
                comando.Parameters.AddWithValue("@id", txtID.Text);

                Conexao.Open();

                comando.ExecuteNonQuery();

                MessageBox.Show("Contato atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar o contato!" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (Conexao != null)
                    Conexao.Close();
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Informe o ID do contato que deseja excluir.",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(connString))
                using (var cmd = new MySqlCommand("DELETE FROM contatos WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtID.Text.Trim()));

                    conn.Open();
                    int linhasAfetadas = cmd.ExecuteNonQuery();

                    if (linhasAfetadas > 0)
                    {
                        MessageBox.Show("Contato excluído com sucesso!",
                            "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CarregarContatos();

                        txtID.Clear();
                        txtNome.Clear();
                        txtEmail.Clear();
                        txtTelefone.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Nenhum contato encontrado com este ID.",
                            "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir contato: " + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
