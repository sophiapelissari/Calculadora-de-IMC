namespace sophia.IMC_atv
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Métodos vazios de evento, se apagar pode ocasionar ao erro do programa inteiro.
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)  
        {

        }
        private void txtPeso_Enter(object sender, EventArgs e)
        {
            // Limpa o texto de txtPeso
            txtPeso.BackColor = Color.Red;
            // Limpa o texto de txtAltura
            txtAltura.BackColor = Color.White;
        }

        private void addNumber(object sender, EventArgs e)
        {
            // Configuração da vírgula para ela aparece apenas uma vez.
            if (txtPeso.BackColor == Color.Red)
            {
                if ((sender as Button).Text != "," || !txtPeso.Text.Contains(","))
                {
                    txtPeso.Text += (sender as Button).Text;
                }
            }
            else
            {
                if ((sender as Button).Text != "," || !txtAltura.Text.Contains(","))
                {
                    txtAltura.Text += (sender as Button).Text;
                }
            }
        }

        private void txtAltura_Enter(object sender, EventArgs e)
        {
            // Transforma em vermelho quem está em Color.Red
            txtAltura.BackColor = Color.Red;
            txtPeso.BackColor = Color.White;
        }

        private void btnD_Click(object sender, EventArgs e)
        {
            // Transforma em vermelho o campo Peso que será peenchidos com as informações.
            if (txtPeso.BackColor == Color.Red)
            {
                txtPeso.ResetText();
            }
            // Transforma em vermelho o campo Altura que será peenchidos com as informações.
            if (txtAltura.BackColor == Color.Red)
            {
                txtAltura.ResetText();
            }
        }

        private void btnE_Click(object sender, EventArgs e)
        {
            // Converte os valores de peso e altura dos campos de texto para números de ponto flutuante
            float peso, altura, IMC;
            peso = float.Parse(txtPeso.Text);
            altura = float.Parse(txtAltura.Text);
            // Calcula o IMC: IMC = peso / (altura * altura)
            IMC = peso / (float)(Math.Pow(altura, 2));

            // Exibe o IMC calculado no controle txtIMC com 2 casas decimais
            txtIMC.Text = IMC.ToString("N2");

            txtIMC.Text = IMC.ToString("n2");
            string situacao;
            if (IMC < 19.1)
            {
                situacao = "Abaixo do Peso";
            }
            else if (IMC >= 19.1 && IMC < 25.8)
            {
                situacao = "Peso Normal";
            }
            else if (IMC >= 25.8 && IMC < 32.8)
            {
                situacao = "Acima do Peso";
            }
            else
            {
                situacao = "Obeso";
            }
            Situacao1.Text = situacao;
        }

    }
}
