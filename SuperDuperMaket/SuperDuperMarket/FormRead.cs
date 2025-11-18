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
    public partial class FormRead : Form
    {
        public FormRead()
        {
            InitializeComponent();
            ConfigurarListView();
            CarregarDados();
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
    }
    public class Produto
    {
        //private static string connString = "Host=localhost;Username=postgres;Password=1307;Database=dbsuperduper";
        private static string connString = Conexao.ConnString;
        public string Nome { get; set; }
        public double Valor { get; set; }
        public int Quantidade { get; set; }
        public Produto(string nome,double valor,int quantidade)
        {
            this.Nome = nome;
            this.Valor = valor;
            this.Quantidade = quantidade;
        }
        public static List<Produto> ListarProduto()
        {
            List<Produto> produtos = new List<Produto>();
            string sql = "SELECT * FROM produtos";
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string nome = reader.GetString(1);
                                double valor = reader.GetDouble(2);
                                int quantidade = reader.GetInt32(3);
                                produtos.Add(new Produto(nome, valor, quantidade));
                            }
                        }
                    }
                }
            }catch(Exception ex)
            {
                MessageBox.Show("Provavelmente você digitou algum desses campos errado: Host,User,Senha ou Database.");
            }
            return produtos;
        }
    }
}
