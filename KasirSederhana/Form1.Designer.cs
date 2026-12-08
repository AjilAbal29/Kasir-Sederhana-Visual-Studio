namespace KasirSederhana
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            label3 = new Label();
            textBoxNama = new TextBox();
            textBoxHarga = new TextBox();
            textBoxJumlah = new TextBox();
            button2 = new Button();
            listBox1 = new ListBox();
            labelTotal = new Label();
            button3 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(278, 133);
            label1.Name = "label1";
            label1.Size = new Size(82, 15);
            label1.TabIndex = 0;
            label1.Text = "Nama Barang:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(278, 173);
            label2.Name = "label2";
            label2.Size = new Size(82, 15);
            label2.TabIndex = 1;
            label2.Text = "Harga Barang:";
            // 
            // button1
            // 
            button1.Location = new Point(360, 243);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 3;
            button1.Text = "Tambah";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(272, 208);
            label3.Name = "label3";
            label3.Size = new Size(88, 15);
            label3.TabIndex = 4;
            label3.Text = "Jumlah Barang:";
            // 
            // textBoxNama
            // 
            textBoxNama.Location = new Point(360, 133);
            textBoxNama.Name = "textBoxNama";
            textBoxNama.Size = new Size(100, 23);
            textBoxNama.TabIndex = 5;
            // 
            // textBoxHarga
            // 
            textBoxHarga.Location = new Point(360, 170);
            textBoxHarga.Name = "textBoxHarga";
            textBoxHarga.Size = new Size(100, 23);
            textBoxHarga.TabIndex = 6;
            // 
            // textBoxJumlah
            // 
            textBoxJumlah.Location = new Point(360, 205);
            textBoxJumlah.Name = "textBoxJumlah";
            textBoxJumlah.Size = new Size(100, 23);
            textBoxJumlah.TabIndex = 7;
            // 
            // button2
            // 
            button2.Location = new Point(525, 243);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 8;
            button2.Text = "Total";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(278, 283);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(202, 94);
            listBox1.TabIndex = 10;
            // 
            // labelTotal
            // 
            labelTotal.AutoSize = true;
            labelTotal.Location = new Point(490, 290);
            labelTotal.Name = "labelTotal";
            labelTotal.Size = new Size(0, 15);
            labelTotal.TabIndex = 11;
            // 
            // button3
            // 
            button3.Location = new Point(441, 243);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 12;
            button3.Text = "Reset";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button3);
            Controls.Add(labelTotal);
            Controls.Add(listBox1);
            Controls.Add(button2);
            Controls.Add(textBoxJumlah);
            Controls.Add(textBoxHarga);
            Controls.Add(textBoxNama);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button button1;
        private Label label3;
        private TextBox textBoxNama;
        private TextBox textBoxHarga;
        private TextBox textBoxJumlah;
        private Button button2;
        private ListBox listBox1;
        private Label labelTotal;
        private Button button3;
    }
}
