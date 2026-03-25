using System;
using System.Drawing;
using System.Linq; // Necessário para validação de caracteres
using System.Windows.Forms;

namespace ValidadorSenha
{
    public class FormPrincipal : Form
    {
        private TextBox txtSenha1;
        private TextBox txtSenha2;
        private Label lblForcaSenha; // Nova label para o feedback visual
        private Button btnValidar;
        private Button btnToggle1;
        private Button btnToggle2;

        public FormPrincipal()
        {
            ConfigurarInterface();
        }

        private void ConfigurarInterface()
        {
            this.Text = "Validação de Senha Profissional";
            this.Size = new Size(420, 420); // Aumentei um pouco a altura
            this.BackColor = ColorTranslator.FromHtml("#F0F8FF");
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10);

            Label lblTitulo = new Label()
            {
                Text = "Validador de Senha",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#2F4F4F"),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 60
            };

            // Campo Senha 1
            Label lblSenha1 = new Label() { Text = "Digite a senha:", Location = new Point(40, 70), AutoSize = true };
            txtSenha1 = new TextBox() { Location = new Point(40, 95), Width = 250, UseSystemPasswordChar = true, Font = new Font("Arial", 12) };
            txtSenha1.TextChanged += TxtSenha1_TextChanged; // Evento de monitoramento

            btnToggle1 = new Button() { Text = "👁️", Location = new Point(300, 94), Width = 40, Height = 28, FlatStyle = FlatStyle.Flat };
            btnToggle1.Click += (s, e) => TogglePassword(txtSenha1, btnToggle1);

            // Label de Força da Senha (Abaixo do primeiro campo)
            lblForcaSenha = new Label()
            {
                Text = "Força: ---",
                Location = new Point(40, 125),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Gray
            };

            // Campo Senha 2
            Label lblSenha2 = new Label() { Text = "Confirme a senha:", Location = new Point(40, 160), AutoSize = true };
            txtSenha2 = new TextBox() { Location = new Point(40, 185), Width = 250, UseSystemPasswordChar = true, Font = new Font("Arial", 12) };
            btnToggle2 = new Button() { Text = "👁️", Location = new Point(300, 184), Width = 40, Height = 28, FlatStyle = FlatStyle.Flat };
            btnToggle2.Click += (s, e) => TogglePassword(txtSenha2, btnToggle2);

            // Botão Confirmar
            btnValidar = new Button()
            {
                Text = "CONFIRMAR",
                Location = new Point(40, 260),
                Width = 320,
                Height = 50,
                BackColor = ColorTranslator.FromHtml("#4682B4"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            btnValidar.FlatAppearance.BorderSize = 0;
            btnValidar.Click += ValidarSenhas;

            this.Controls.AddRange(new Control[] { lblTitulo, lblSenha1, txtSenha1, btnToggle1, lblForcaSenha, lblSenha2, txtSenha2, btnToggle2, btnValidar });
        }

        private void TxtSenha1_TextChanged(object sender, EventArgs e)
        {
            string senha = txtSenha1.Text;

            if (string.IsNullOrEmpty(senha))
            {
                lblForcaSenha.Text = "Força: ---";
                lblForcaSenha.ForeColor = Color.Gray;
                return;
            }

            int score = CalcularForca(senha);

            if (score <= 1)
            {
                lblForcaSenha.Text = "Força: FRACA ❌";
                lblForcaSenha.ForeColor = Color.Red;
            }
            else if (score == 2)
            {
                lblForcaSenha.Text = "Força: MÉDIA ⚠️";
                lblForcaSenha.ForeColor = Color.DarkGoldenrod; // Amarelo escuro legível
            }
            else
            {
                lblForcaSenha.Text = "Força: FORTE ✅";
                lblForcaSenha.ForeColor = Color.DarkGreen;
            }
        }

        private int CalcularForca(string senha)
        {
            int score = 0;
            if (senha.Length >= 6) score++;
            if (senha.Any(char.IsDigit) && senha.Any(char.IsLetter)) score++;
            if (senha.Length >= 8 && senha.Any(ch => !char.IsLetterOrDigit(ch))) score++;
            return score;
        }

        private void ValidarSenhas(object sender, EventArgs e)
        {
            if (txtSenha1.Text == txtSenha2.Text && !string.IsNullOrEmpty(txtSenha1.Text))
            {
                MessageBox.Show("Cadastro realizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("As senhas não coincidem!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TogglePassword(TextBox box, Button btn)
        {
            box.UseSystemPasswordChar = !box.UseSystemPasswordChar;
            btn.Text = box.UseSystemPasswordChar ? "👁️" : "🙈";
        }
    }
}