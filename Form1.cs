using System.Net;
using System.Net.Sockets;
using System.Text;

namespace WinFormsApp9
{
    public partial class Form1 : Form
    {
        private TextBox txtPlate = null!;
        private Button btnSearch = null!;
        private Label lblResult = null!;

        private const string serverIp = "127.0.0.1";
        private const int serverPort = 8888;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Пошук області за номером авто (UDP)";
            this.Size = new Size(420, 220);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblPrompt = new Label
            {
                Text = "Введіть номер авто (наприклад, BK1234AA):",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            txtPlate = new TextBox
            {
                Location = new Point(20, 50),
                Width = 230,
                Font = new Font("Segoe UI", 11)
            };

            btnSearch = new Button
            {
                Text = "Знайти",
                Location = new Point(260, 49),
                Width = 110,
                Height = 30,
                Font = new Font("Segoe UI", 10)
            };
            btnSearch.Click += BtnSearch_Click;

            lblResult = new Label
            {
                Text = "Результат: очікування вводу...",
                Location = new Point(20, 105),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            this.Controls.Add(lblPrompt);
            this.Controls.Add(txtPlate);
            this.Controls.Add(btnSearch);
            this.Controls.Add(lblResult);
        }

        private async void BtnSearch_Click(object? sender, EventArgs e)
        {
            string input = txtPlate.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                lblResult.Text = "Введіть номер автомобіля!";
                return;
            }

            btnSearch.Enabled = false;
            lblResult.Text = "Запит до сервера...";

            try
            {
                using UdpClient udpClient = new UdpClient();
                udpClient.Client.ReceiveTimeout = 3000;

                byte[] requestBytes = Encoding.UTF8.GetBytes(input);
                await udpClient.SendAsync(requestBytes, requestBytes.Length, serverIp, serverPort);

                var receiveTask = udpClient.ReceiveAsync();
                if (await Task.WhenAny(receiveTask, Task.Delay(3000)) == receiveTask)
                {
                    UdpReceiveResult result = await receiveTask;
                    string response = Encoding.UTF8.GetString(result.Buffer);
                    lblResult.Text = $"Результат: {response}";
                }
                else
                {
                    lblResult.Text = "Помилка: сервер не відповідає.";
                }
            }
            catch (Exception ex)
            {
                lblResult.Text = $"Помилка: {ex.Message}";
            }
            finally
            {
                btnSearch.Enabled = true;
            }
        }
    }
}
