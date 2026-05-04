using System;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Linq;

namespace ModnationPatcher
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
            LoadConfiguration();
        }

        private void LoadConfiguration()
        {
            string iniPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.ini");

            if (File.Exists(iniPath))
            {
                foreach (var line in File.ReadAllLines(iniPath))
                {
                    string trimmedLine = line.Trim();
                    if (string.IsNullOrEmpty(trimmedLine) || trimmedLine.StartsWith("[")) continue;

                    var parts = trimmedLine.Split(new[] { '=' }, 2);
                    if (parts.Length < 2) continue;

                    string key = parts[0].Trim().ToLower();
                    string value = parts[1].Trim().Trim('"');

                    switch (key)
                    {
                        case "rpcs3": rpcs3.Text = value; break;
                        case "mnr": mnrserial.Text = value; break;
                        case "bombd": bombd.Text = value; break;
                        case "connect": server.Text = value; break;
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string filePath = Path.Combine(rpcs3.Text, "game", mnrserial.Text, "USRDIR", "USEROPTIONS.XML");

            if (string.IsNullOrWhiteSpace(rpcs3.Text) || string.IsNullOrWhiteSpace(mnrserial.Text))
            {
                MessageBox.Show("Please fill in the RPCS3 path and Game Serial.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!File.Exists(filePath))
            {
                MessageBox.Show($"Could not find the file at:\n{filePath}\n\nPlease check your path and serial.", "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                XDocument doc = XDocument.Load(filePath);

                var playerConnect = doc.Descendants("PlayerConnectServerIP").FirstOrDefault();
                if (playerConnect != null)
                {
                    playerConnect.Value = server.Text;
                }

                var bombdServer = doc.Descendants("BombdServerIP").FirstOrDefault();
                if (bombdServer != null)
                {
                    bombdServer.Value = bombd.Text;
                }

                doc.Save(filePath);

                MessageBox.Show("Patching successful! Modnation Racers has been patched.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while patching: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("pls play rework server on https://github.com/rmcvxzz/rework");
        }
    }
}