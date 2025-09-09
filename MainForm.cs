using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace WeatherWinForms
{
    public class MainForm : Form
    {
        private Label lblCity;
        private TextBox txtCity;
        private Button btnGet;
        private RichTextBox rtbOutput;
        private PictureBox pictureBox;

        public MainForm()
        {
            Text = "Weather App (WinForms)";
            Width = 520;
            Height = 420;
            StartPosition = FormStartPosition.CenterScreen;

            lblCity = new Label() { Text = "Enter city name:", Left = 12, Top = 15, Width = 100 };
            txtCity = new TextBox() { Left = 120, Top = 12, Width = 240 };
            btnGet = new Button() { Text = "Get Weather", Left = 370, Top = 10, Width = 100 };
            btnGet.Click += BtnGet_Click;

            rtbOutput = new RichTextBox() { Left = 12, Top = 50, Width = 480, Height = 280, ReadOnly = true };

            pictureBox = new PictureBox() { Left = 12, Top = 340, Width = 48, Height = 48, SizeMode = PictureBoxSizeMode.StretchImage };
            try
            {
                pictureBox.Image = Image.FromFile("button.png");
            }
            catch { /* ignore if missing */ }

            Controls.Add(lblCity);
            Controls.Add(txtCity);
            Controls.Add(btnGet);
            Controls.Add(rtbOutput);
            Controls.Add(pictureBox);
        }

        private async void BtnGet_Click(object sender, EventArgs e)
        {
            var city = txtCity.Text.Trim();
            if (string.IsNullOrEmpty(city))
            {
                MessageBox.Show("Please enter a city name.", "Input required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnGet.Enabled = false;
            rtbOutput.Text = "Fetching weather...";
            try
            {
                // Read API key from environment variable WEATHERSTACK_KEY
                var apiKey = Environment.GetEnvironmentVariable("WEATHERSTACK_KEY");
                if (string.IsNullOrEmpty(apiKey))
                {
                    MessageBox.Show("Please set the environment variable WEATHERSTACK_KEY with your Weatherstack API key.", "API Key Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    rtbOutput.Text = "API key missing. Set WEATHERSTACK_KEY environment variable and restart.";
                    return;
                }

                var data = await WeatherService.GetWeatherAsync(city, apiKey);
                if (data == null)
                {
                    rtbOutput.Text = "No data returned.";
                    return;
                }

                // Build display output
                string output = $"City: {data.LocationName}, {data.Country}\n" +
                                $"Time: {data.LocalTime}\n" +
                                $"Temperature: {data.Temperature} °F\n" +
                                $"Condition: {data.WeatherDescription}\n" +
                                $"Feels like: {data.FeelsLike} °F\n" +
                                $"UV Index: {data.UvIndex}\n";
                rtbOutput.Text = output;

                CsvSaver.SaveToCsv(data, "weather.csv");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to get weather data:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                rtbOutput.Text = "Error: " + ex.Message;
            }
            finally
            {
                btnGet.Enabled = true;
            }
        }
    }
}
