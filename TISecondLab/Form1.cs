using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace TISecondLab
{
    public partial class Form1 : Form
    {
        private TextBox txtKey;
        private RichTextBox rtbOriginal;
        private RichTextBox rtbEncrypted;
        private RichTextBox rtbKeyStream;
        private Button btnLoad;
        private Button btnEncrypt;
        private Button btnDecrypt;
        private Button btnSave;
        private Label lblOriginal;
        private Label lblEncrypted;
        private Label lblKeyStream;

        private byte[] originalData;
        private byte[] processedData;
        private string currentPath;
        private string currentFileName;

        public Form1()
        {
            InitializeComponent();
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Потоковое шифрование LFSR";
            this.Width = 1000;
            this.Height = 650;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;

            Label lblKey = new Label()
            {
                Text = "Начальное состояние (23 бита):",
                Top = 10,
                Left = 10,
                Width = 300,
                Font = new System.Drawing.Font("Microsoft Sans Serif", 10, System.Drawing.FontStyle.Bold)
            };

            txtKey = new TextBox()
            {
                Top = 30,
                Left = 10,
                Width = 300,
                MaxLength = 23,
                Font = new System.Drawing.Font("Consolas", 10)
            };

            txtKey.KeyPress += TxtKey_KeyPress;
            txtKey.TextChanged += TxtKey_TextChanged;

            btnLoad = new Button()
            {
                Text = "Загрузить файл",
                Top = 70,
                Left = 10,
                Width = 120
            };
            btnLoad.Click += BtnLoad_Click;

            btnEncrypt = new Button()
            {
                Text = "Зашифровать",
                Top = 70,
                Left = 140,
                Width = 120
            };
            btnEncrypt.Click += BtnEncrypt_Click;

            btnDecrypt = new Button()
            {
                Text = "Расшифровать",
                Top = 70,
                Left = 270,
                Width = 120
            };
            btnDecrypt.Click += BtnDecrypt_Click;

            btnSave = new Button()
            {
                Text = "Сохранить как...",
                Top = 70,
                Left = 400,
                Width = 120
            };
            btnSave.Click += BtnSave_Click;

            lblKeyStream = new Label()
            {
                Text = "Ключевой поток (биты):",
                Top = 105,
                Left = 10,
                Width = 300,
                Font = new System.Drawing.Font("Microsoft Sans Serif", 9, System.Drawing.FontStyle.Bold)
            };

            rtbKeyStream = new RichTextBox()
            {
                Top = 125,
                Left = 10,
                Width = 960,
                Height = 100,
                Font = new System.Drawing.Font("Consolas", 9),
                WordWrap = true
            };

            lblOriginal = new Label()
            {
                Text = "Исходные данные (биты):",
                Top = 235,
                Left = 10,
                Width = 300,
                Font = new System.Drawing.Font("Microsoft Sans Serif", 9, System.Drawing.FontStyle.Bold)
            };

            rtbOriginal = new RichTextBox()
            {
                Top = 255,
                Left = 10,
                Width = 960,
                Height = 150,
                Font = new System.Drawing.Font("Consolas", 9),
                WordWrap = true
            };

            lblEncrypted = new Label()
            {
                Text = "Результат обработки (биты):",
                Top = 415,
                Left = 10,
                Width = 300,
                Font = new System.Drawing.Font("Microsoft Sans Serif", 9, System.Drawing.FontStyle.Bold)
            };

            rtbEncrypted = new RichTextBox()
            {
                Top = 435,
                Left = 10,
                Width = 960,
                Height = 150,
                Font = new System.Drawing.Font("Consolas", 9),
                WordWrap = true
            };

            this.Controls.AddRange(new Control[] {
                lblKey, txtKey, btnLoad, btnEncrypt, btnDecrypt, btnSave,
                lblKeyStream, rtbKeyStream,
                lblOriginal, rtbOriginal,
                lblEncrypted, rtbEncrypted
            });
        }

        private void TxtKey_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '0' && e.KeyChar != '1' && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }

        private void TxtKey_TextChanged(object sender, EventArgs e)
        {
            string filtered = "";

            foreach (char c in txtKey.Text)
                if (c == '0' || c == '1')
                    filtered += c;

            if (filtered != txtKey.Text)
            {
                txtKey.Text = filtered;
                txtKey.SelectionStart = filtered.Length;
            }
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Выберите файл для загрузки";
            ofd.Filter = "Все файлы|*.*|Текстовые файлы|*.txt|Бинарные файлы|*.bin";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    currentPath = ofd.FileName;
                    currentFileName = Path.GetFileNameWithoutExtension(currentPath);
                    originalData = File.ReadAllBytes(currentPath);

                    rtbOriginal.Text = BytesToBinary(originalData);
                    rtbEncrypted.Clear();
                    rtbKeyStream.Clear();

                    MessageBox.Show($"Файл успешно загружен!\nРазмер: {originalData.Length} байт",
                        "Загрузка файла", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке файла: {ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEncrypt_Click(object sender, EventArgs e)
        {
            ProcessFile(true);
        }

        private void BtnDecrypt_Click(object sender, EventArgs e)
        {
            ProcessFile(false);
        }

        private void ProcessFile(bool isEncrypt)
        {
            if (originalData == null)
            {
                MessageBox.Show("Сначала загрузите файл!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtKey.Text.Length != 23)
            {
                MessageBox.Show("Ключ должен содержать ровно 23 бита!", "Ошибка ключа",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                uint seed = Convert.ToUInt32(txtKey.Text, 2);

                processedData = LFSR.ProcessDataWithKeyStream(originalData, seed, out string keyStream);
                rtbKeyStream.Text = FormatBitString(keyStream, 8);
                rtbEncrypted.Text = BytesToBinary(processedData);

                string operation = isEncrypt ? "Шифрование" : "Дешифрование";
                MessageBox.Show($"{operation} успешно выполнено!", operation,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обработке файла: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (processedData == null)
            {
                MessageBox.Show("Нет данных для сохранения!\nСначала выполните шифрование или дешифрование.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Title = "Сохранить обработанный файл";
            sfd.Filter = "Все файлы|*.*|Текстовые файлы|*.txt|Бинарные файлы|*.bin";

            if (!string.IsNullOrEmpty(currentFileName))
            {
                sfd.FileName = $"{currentFileName}_processed";
            }
            else
            {
                sfd.FileName = "processed_file";
            }

            sfd.DefaultExt = "bin";
            sfd.AddExtension = true;

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllBytes(sfd.FileName, processedData);
                    MessageBox.Show($"Файл успешно сохранён!\nПуть: {sfd.FileName}",
                        "Сохранение файла", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string FormatBitString(string bitString, int groupSize)
        {
            if (string.IsNullOrEmpty(bitString))
                return string.Empty;

            StringBuilder sb = new StringBuilder(); 

            for (int i = 0; i < bitString.Length; i += groupSize)
            {
                int length = Math.Min(groupSize, bitString.Length - i);
                sb.Append(bitString.Substring(i, length));

                sb.Append(' ');
            }

            return sb.ToString().TrimEnd();
        }

        private string BytesToBinary(byte[] data)
        {
            if (data == null || data.Length == 0)
                return string.Empty;

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < data.Length; i++)
            {
                sb.Append(Convert.ToString(data[i], 2).PadLeft(8, '0'));
                sb.Append(' ');
            }

            return sb.ToString().TrimEnd();
        }
    }
}