using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperDuperMarket
{
    public partial class FormCreate : Form
    {
        //private string connString = "Host=localhost;Username=postgres;Password=1307;Database=dbsuperduper";
        private static string connString = Conexao.ConnString;
        public FormCreate()
        {
            InitializeComponent();
        }
        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            string nome = NomeProduto.Text;
            string valor = ValorProduto.Text;
            string quantidade = QuantidadeProduto.Text;
            double valorDouble;
            int quantidadeInt;
            if (string.IsNullOrWhiteSpace(nome) && string.IsNullOrWhiteSpace(valor) && string.IsNullOrWhiteSpace(quantidade))
            {
                MessageBox.Show("Digite nome,valor e quantidade.");
                return;
            }
            try
            {
                valorDouble = double.Parse(valor);
                quantidadeInt = int.Parse(quantidade);
            }
            catch (Exception exception)
            {
                MessageBox.Show("Nos campos valor e quantidade porfavor digite somente números.");
                NomeProduto.Clear();
                ValorProduto.Clear();
                QuantidadeProduto.Clear();
                return;
            }
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    string sql = "INSERT INTO produtos (nome,valor,quantidade) VALUES (@nome,@valor,@quantidade)";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("nome", nome);
                        cmd.Parameters.AddWithValue("valor", valorDouble);
                        cmd.Parameters.AddWithValue("quantidade", quantidadeInt);
                        cmd.ExecuteNonQuery();
                    }
                }
            }catch(Exception conexaoErro)
            {
                MessageBox.Show("Provavelmente você digitou algum desses campos errado: Host,User,Senha ou Database.");
                return;
            }
            MessageBox.Show("Item criado com sucesso.");
            NomeProduto.Clear();
            ValorProduto.Clear();
            QuantidadeProduto.Clear();
        }
    }
}
