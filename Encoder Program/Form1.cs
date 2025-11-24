using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Encoder_Program
{
    public partial class Form1 : Form
    {
        public string text = "";
        public Form1()
        {
            InitializeComponent();
            Encode.Checked = true;
        }

        private void Load_button_Click(object sender, EventArgs e)
        {
            if (LoadFileDialogue.ShowDialog() == DialogResult.OK)
            {
                text = File.ReadAllText(LoadFileDialogue.FileName);                
                Load_button.Text = $"Загружен файл {LoadFileDialogue.SafeFileName}";
                ProgrssBar.Value = 10;
            }
        }

        private string EncodeFile(string text, string password)
        {
            int code = 0;
            for (int i = 0; i < password.Length; i++)
            {
                if (int.TryParse(Convert.ToString(password[i]), out int num))
                {
                    code += num;
                }
                else
                {
                    code += (int)password[i];
                }
            }
            ProgrssBar.Value = 50;
            string result = "";
            for (int i = 0; i < text.Length; i++)
            {
                int encodedsym = (int)text[i] * code;
                result += Convert.ToString(encodedsym) +"!";
            }
            ProgrssBar.Value = 70;
            return result;
        }
        private string DecodeFile(string text, string password)
        {
            int code = 0;
            for (int i = 0; i < password.Length; i++)
            {
                if (int.TryParse(Convert.ToString(password[i]), out int num))
                {
                    code += num;
                }
                else
                {
                    code += (int)password[i];
                }
            }
            ProgrssBar.Value = 30;

            string[] splited_text = text.Split('!');
            string result = "";
            foreach (string part in splited_text)
            {
                if (part != "")
                {
                    int int_part = Convert.ToInt32(part) / code;
                    char decoded_part = (char)int_part;
                    result += decoded_part;
                }
            }
            ProgrssBar.Value = 70;

            return result;
        }

        private void Save_File(string text, bool IsEncode)
        {
            if (IsEncode)
            {
                File.WriteAllText(LoadFileDialogue.FileName + " - Зашифрованный файл.txt", text);
                ProgrssBar.Value = 100;
                MessageBox.Show($"Экспортировано в: {LoadFileDialogue.FileName + " - Зашифрованный файл.txt"}");
            }
            else
            {
                File.WriteAllText(LoadFileDialogue.FileName + " - Расшифрованный файл.txt", text);
                ProgrssBar.Value = 100;
                MessageBox.Show($"Экспортировано в: {LoadFileDialogue.FileName + " - Расшифрованный файл.txt"}");
            }
            ProgrssBar.Value = 0;
        }

        private void Export_button_Click(object sender, EventArgs e)
        {
            if (Password_textbox.Text != "")
            {
                if (Encode.Checked)
                {
                    ProgrssBar.Value = 30;
                    string result = EncodeFile(text, Password_textbox.Text);
                    Save_File(result, true);
                }
                else
                {
                    ProgrssBar.Value = 30;
                    string result = DecodeFile(text, Password_textbox.Text);
                    Save_File(result, false);
                }
            }
            else
            {
                MessageBox.Show("Введите пароль!");
            }
        }
    }
}
