using System;
using System.Globalization;
using System.Windows.Forms;

namespace _3OLIDTS_DavidVelasco_03C
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(tbCelsius.Text))
                {
                    double celsius = double.Parse(tbCelsius.Text, CultureInfo.InvariantCulture);
                    double fahrenheit = (celsius * 9.0 / 5.0) + 32;
                    double kelvin = celsius + 273.15;

                    tbFahrenheit.Text = fahrenheit.ToString("F2");
                    tbKelvin.Text = kelvin.ToString("F2");
                }
                else if (!string.IsNullOrWhiteSpace(tbFahrenheit.Text))
                {
                    double fahrenheit = double.Parse(tbFahrenheit.Text, CultureInfo.InvariantCulture);
                    double celsius = (fahrenheit - 32) * 5.0 / 9.0;
                    double kelvin = celsius + 273.15;

                    tbCelsius.Text = celsius.ToString("F2");
                    tbKelvin.Text = kelvin.ToString("F2");
                }
                else if (!string.IsNullOrWhiteSpace(tbKelvin.Text))
                {
                    double kelvin = double.Parse(tbKelvin.Text, CultureInfo.InvariantCulture);
                    double celsius = kelvin - 273.15;
                    double fahrenheit = (celsius * 9.0 / 5.0) + 32;

                    tbCelsius.Text = celsius.ToString("F2");
                    tbFahrenheit.Text = fahrenheit.ToString("F2");
                }
                else
                {
                    MessageBox.Show("Por favor, ingrese un valor en uno de los campos.", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Entrada inválida. Por favor ingrese solo números.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            tbCelsius.Clear();
            tbFahrenheit.Clear();
            tbKelvin.Clear();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
