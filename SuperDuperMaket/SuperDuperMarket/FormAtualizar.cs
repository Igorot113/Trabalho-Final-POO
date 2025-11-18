using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperDuperMarket
{
    public partial class FormAtualizar : Form
    {
        //private string connString = "Host=localhost;Username=postgres;Password=1307;Database=dbsuperduper";
        static string connString = Conexao.ConnString;
        string nomeParaModif;
        double valorParaModif;
        int quantidadeParaModif;
        public FormAtualizar()
        {
            InitializeComponent();
            CarregarDados();
            ConfigurarListView();
        }
        private void CarregarDados()
        {
            listView1.Items.Clear();
            List<Produto> produtos = Produto.ListarProduto();
            foreach (Produto produto in produtos)
            {
                var item = new ListViewItem(produto.Nome);
                item.SubItems.Add(produto.Valor.ToString());
                item.SubItems.Add(produto.Quantidade.ToString());
                listView1.Items.Add(item);
            }
        }
        private void ConfigurarListView()
        {
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Columns.Clear();
            listView1.Columns.Add("Nome", 90);
            listView1.Columns.Add("Valor", 90, HorizontalAlignment.Right);
            listView1.Columns.Add("Quantidade", 90, HorizontalAlignment.Right);
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedNome = listView1.SelectedItems[0].Text;
            string selectedValor = listView1.SelectedItems[0].SubItems[1].Text;
            string selectedQuantidade = listView1.SelectedItems[0].SubItems[2].Text;
            double valor = double.Parse(selectedValor);
            int quantidade = int.Parse(selectedQuantidade);
            nomeParaModif = selectedNome;
            valorParaModif = valor;
            quantidadeParaModif = quantidade;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    string novoNome = textNome.Text;
                    double novoValor = double.Parse(textValor.Text);
                    int novaQuantidade = int.Parse(textQuantidade.Text);
                    conn.Open();
                    string sql = "UPDATE produtos SET nome = @novoNome, valor = @novoValor, quantidade = @novoQuantidade WHERE nome = @nomeParaModif";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@novoNome", novoNome);
                        cmd.Parameters.AddWithValue("@novoValor", novoValor);
                        cmd.Parameters.AddWithValue("@novoQuantidade", novaQuantidade);
                        cmd.Parameters.AddWithValue("nomeParaModif", nomeParaModif);
                        cmd.ExecuteNonQuery();
                        CarregarDados();
                    }
                }
            }catch(Exception error)
            {
                MessageBox.Show("Nenhum campo preenchido ou erro na conexão.");
                return;
            }
        }
    }
}