using Npgsql;

namespace SuperDuperMarket
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            string connString;
            string host = textBoxHost.Text;
            string user = textBoxUser.Text;
            string password = textBoxPassword.Text;
            string database = textBoxDatabase.Text;
            if (string.IsNullOrWhiteSpace(host) && string.IsNullOrWhiteSpace(user) && string.IsNullOrWhiteSpace(password) && string.IsNullOrWhiteSpace(database))
            {
                MessageBox.Show("Preencha todos os campos porfavor.");
                return;
            }
            else
            {
                connString = $"Host={host};Username={user};Password={password};Database={database}";
                Conexao.ConnString = connString;
                MessageBox.Show("Conexão criada com sucesso.");
                textBoxHost.Clear();
                textBoxUser.Clear();
                textBoxPassword.Clear();
                textBoxDatabase.Clear();
            }
        }
        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (Verif())
            {
                AbrirFormulario<FormCreate>();
            }
            else
            {
                MessageBox.Show("Campos de dados necessarios não está preenchido.");
                return;
            }
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            if (Verif())
            {
                AbrirFormulario<FormRead>();
            }
            else
            {
                MessageBox.Show("Campos de dados necessarios não está preenchido.");
                return;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (Verif())
            {
                AbrirFormulario<FormAtualizar>();
            }
            else
            {
                MessageBox.Show("Campos de dados necessarios não está preenchido.");
                return;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (Verif())
            {
                AbrirFormulario<FormDeletar>();
            }
            else
            {
                MessageBox.Show("Campos de dados necessarios não está preenchido.");
                return;
            }
        }
        private void AbrirFormulario<Forms>() where Forms : Form, new()
        {
            Form formulario = new Forms();
            formulario.Show();
        }
        public static bool Verif()
        {
            if (string.IsNullOrWhiteSpace(Conexao.ConnString))
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }
    public static class Conexao
    {
        public static string ConnString { get; set; }
    }
}
