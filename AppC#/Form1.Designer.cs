namespace AppC_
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            button1 = new Button();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            txtUsuario = new TextBox();
            txtPassoword = new TextBox();
            label2 = new Label();
            buttonSesion = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(772, -2);
            button1.Name = "button1";
            button1.Size = new Size(40, 40);
            button1.TabIndex = 0;
            button1.Text = "X";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(249, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(312, 190);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(352, 205);
            label1.Name = "label1";
            label1.Size = new Size(106, 32);
            label1.TabIndex = 2;
            label1.Text = "Acceder";
            // 
            // txtUsuario
            // 
            txtUsuario.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtUsuario.Location = new Point(249, 274);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(312, 34);
            txtUsuario.TabIndex = 3;
            txtUsuario.Tag = "";
            txtUsuario.Text = "Usuario";
            // 
            // txtPassoword
            // 
            txtPassoword.Font = new Font("Segoe UI Light", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassoword.Location = new Point(249, 332);
            txtPassoword.Name = "txtPassoword";
            txtPassoword.PasswordChar = '*';
            txtPassoword.Size = new Size(312, 39);
            txtPassoword.TabIndex = 4;
            txtPassoword.Tag = "";
            txtPassoword.Text = "Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(249, 374);
            label2.Name = "label2";
            label2.Size = new Size(160, 25);
            label2.TabIndex = 5;
            label2.Text = "Ingrese Password";
            // 
            // buttonSesion
            // 
            buttonSesion.BackColor = Color.DodgerBlue;
            buttonSesion.FlatStyle = FlatStyle.Flat;
            buttonSesion.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSesion.ForeColor = SystemColors.ButtonFace;
            buttonSesion.Location = new Point(249, 418);
            buttonSesion.Name = "buttonSesion";
            buttonSesion.Size = new Size(312, 48);
            buttonSesion.TabIndex = 6;
            buttonSesion.Text = "Iniciar Sesion";
            buttonSesion.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(810, 566);
            Controls.Add(buttonSesion);
            Controls.Add(label2);
            Controls.Add(txtPassoword);
            Controls.Add(txtUsuario);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private PictureBox pictureBox1;
        private Label label1;
        private TextBox txtUsuario;
        private TextBox txtPassoword;
        private Label label2;
        private Button buttonSesion;
    }
}
