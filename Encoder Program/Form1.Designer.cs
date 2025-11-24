namespace Encoder_Program
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.Load_button = new System.Windows.Forms.Button();
            this.Password_textbox = new System.Windows.Forms.TextBox();
            this.Password_Label = new System.Windows.Forms.Label();
            this.Export_button = new System.Windows.Forms.Button();
            this.ProgrssBar = new System.Windows.Forms.ProgressBar();
            this.LoadFileDialogue = new System.Windows.Forms.OpenFileDialog();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Encode = new System.Windows.Forms.RadioButton();
            this.Decode = new System.Windows.Forms.RadioButton();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Load_button
            // 
            this.Load_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Load_button.Location = new System.Drawing.Point(12, 12);
            this.Load_button.Name = "Load_button";
            this.Load_button.Size = new System.Drawing.Size(427, 69);
            this.Load_button.TabIndex = 0;
            this.Load_button.Text = "Загрузить файл";
            this.Load_button.UseVisualStyleBackColor = true;
            this.Load_button.Click += new System.EventHandler(this.Load_button_Click);
            // 
            // Password_textbox
            // 
            this.Password_textbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Password_textbox.Location = new System.Drawing.Point(12, 128);
            this.Password_textbox.Name = "Password_textbox";
            this.Password_textbox.Size = new System.Drawing.Size(427, 31);
            this.Password_textbox.TabIndex = 1;
            // 
            // Password_Label
            // 
            this.Password_Label.AutoSize = true;
            this.Password_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Password_Label.Location = new System.Drawing.Point(12, 100);
            this.Password_Label.Name = "Password_Label";
            this.Password_Label.Size = new System.Drawing.Size(86, 25);
            this.Password_Label.TabIndex = 2;
            this.Password_Label.Text = "Пароль";
            // 
            // Export_button
            // 
            this.Export_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Export_button.Location = new System.Drawing.Point(12, 260);
            this.Export_button.Name = "Export_button";
            this.Export_button.Size = new System.Drawing.Size(427, 69);
            this.Export_button.TabIndex = 4;
            this.Export_button.Text = "Выпонить";
            this.Export_button.UseVisualStyleBackColor = true;
            this.Export_button.Click += new System.EventHandler(this.Export_button_Click);
            // 
            // ProgrssBar
            // 
            this.ProgrssBar.Location = new System.Drawing.Point(13, 336);
            this.ProgrssBar.Name = "ProgrssBar";
            this.ProgrssBar.Size = new System.Drawing.Size(426, 38);
            this.ProgrssBar.TabIndex = 6;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.Decode);
            this.panel1.Controls.Add(this.Encode);
            this.panel1.Location = new System.Drawing.Point(13, 166);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(426, 88);
            this.panel1.TabIndex = 7;
            // 
            // Encode
            // 
            this.Encode.AutoSize = true;
            this.Encode.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Encode.Location = new System.Drawing.Point(4, 16);
            this.Encode.Name = "Encode";
            this.Encode.Size = new System.Drawing.Size(169, 29);
            this.Encode.TabIndex = 0;
            this.Encode.TabStop = true;
            this.Encode.Text = "Зашифровать";
            this.Encode.UseVisualStyleBackColor = true;
            // 
            // Decode
            // 
            this.Decode.AutoSize = true;
            this.Decode.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Decode.Location = new System.Drawing.Point(4, 51);
            this.Decode.Name = "Decode";
            this.Decode.Size = new System.Drawing.Size(181, 29);
            this.Decode.TabIndex = 1;
            this.Decode.TabStop = true;
            this.Decode.Text = "Расшифровать";
            this.Decode.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(451, 386);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ProgrssBar);
            this.Controls.Add(this.Export_button);
            this.Controls.Add(this.Password_Label);
            this.Controls.Add(this.Password_textbox);
            this.Controls.Add(this.Load_button);
            this.Name = "Form1";
            this.Text = "Программа шифрования файлов";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Load_button;
        private System.Windows.Forms.TextBox Password_textbox;
        private System.Windows.Forms.Label Password_Label;
        private System.Windows.Forms.Button Export_button;
        private System.Windows.Forms.ProgressBar ProgrssBar;
        private System.Windows.Forms.OpenFileDialog LoadFileDialogue;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton Decode;
        private System.Windows.Forms.RadioButton Encode;
    }
}

