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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SuperDuperMarket
{
    public partial class FormDeletar : Form
    {
        private string itemSelecionado;
        //private string connString = "Host=localhost;Username=postgres;Password=1307;Database=dbsuperduper";
        static string connString = Conexao.ConnString;
        public FormDeletar()
        {
            InitializeComponent();
            ConfigurarListView();
            CarregarDados();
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
            listView1.Columns.Add("Nome", 200);
            listView1.Columns.Add("Valor", 200, HorizontalAlignment.Right);
            listView1.Columns.Add("Quantidade", 200, HorizontalAlignment.Right);
        }
        private void btnDeletar_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    string sql = "DELETE FROM produtos WHERE nome = @nome";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("nome", itemSelecionado);
                        cmd.ExecuteNonQuery();
                        CarregarDados();
                    }
                }
            }catch (Exception ex)
            {
                MessageBox.Show("Provavelmente você digitou algum desses campos errado: Host,User,Senha ou Database.");
                return;
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(listView1.SelectedItems.Count > 0)
            {
                string selectItems = listView1.SelectedItems[0].Text;
                itemSelecionado = selectItems;
            }
        }
    }
}