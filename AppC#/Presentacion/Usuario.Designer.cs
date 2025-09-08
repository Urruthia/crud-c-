namespace AppC_.Presentacion
{
    partial class Usuario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Usuario));
            panel1 = new Panel();
            button1 = new Button();
            panel2 = new Panel();
            Usuarios = new Label();
            panel3 = new Panel();
            button2 = new Button();
            btnNuevo = new Button();
            btnElimnar = new Button();
            panel4 = new Panel();
            txtBusca = new TextBox();
            dataGridView1 = new DataGridView();
            Eliminar = new DataGridViewImageColumn();
            label1 = new Label();
            label2 = new Label();
            txtLogin = new TextBox();
            txtpassword = new TextBox();
            panel5 = new Panel();
            btnGuardar = new Button();
            btnActualizar = new Button();
            Icono = new PictureBox();
            label3 = new Label();
            dlg = new OpenFileDialog();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Icono).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(button1);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(Usuarios);
            resources.ApplyResources(panel1, "panel1");
            panel1.Name = "panel1";
            panel1.Paint += panel1_Paint;
            // 
            // button1
            // 
            button1.BackColor = Color.IndianRed;
            resources.ApplyResources(button1, "button1");
            button1.Name = "button1";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Highlight;
            resources.ApplyResources(panel2, "panel2");
            panel2.Name = "panel2";
            // 
            // Usuarios
            // 
            resources.ApplyResources(Usuarios, "Usuarios");
            Usuarios.ForeColor = SystemColors.Highlight;
            Usuarios.Name = "Usuarios";
            Usuarios.Click += Usuarios_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(button2);
            panel3.Controls.Add(btnNuevo);
            panel3.Controls.Add(btnElimnar);
            panel3.Controls.Add(panel4);
            panel3.Controls.Add(txtBusca);
            resources.ApplyResources(panel3, "panel3");
            panel3.Name = "panel3";
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            resources.ApplyResources(button2, "button2");
            button2.ForeColor = Color.Transparent;
            button2.Name = "button2";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.ForestGreen;
            resources.ApplyResources(btnNuevo, "btnNuevo");
            btnNuevo.ForeColor = Color.Transparent;
            btnNuevo.Name = "btnNuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnElimnar
            // 
            btnElimnar.BackColor = Color.Firebrick;
            resources.ApplyResources(btnElimnar, "btnElimnar");
            btnElimnar.ForeColor = Color.Transparent;
            btnElimnar.Name = "btnElimnar";
            btnElimnar.UseVisualStyleBackColor = false;
            // 
            // panel4
            // 
            resources.ApplyResources(panel4, "panel4");
            panel4.Name = "panel4";
            // 
            // txtBusca
            // 
            resources.ApplyResources(txtBusca, "txtBusca");
            txtBusca.Name = "txtBusca";
            txtBusca.TextChanged += txtBusca_TextChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Eliminar });
            resources.ApplyResources(dataGridView1, "dataGridView1");
            dataGridView1.Name = "dataGridView1";
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Eliminar
            // 
            resources.ApplyResources(Eliminar, "Eliminar");
            Eliminar.Image = (Image)resources.GetObject("Eliminar.Image");
            Eliminar.ImageLayout = DataGridViewImageCellLayout.Zoom;
            Eliminar.Name = "Eliminar";
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.Name = "label2";
            // 
            // txtLogin
            // 
            resources.ApplyResources(txtLogin, "txtLogin");
            txtLogin.Name = "txtLogin";
            // 
            // txtpassword
            // 
            resources.ApplyResources(txtpassword, "txtpassword");
            txtpassword.Name = "txtpassword";
            // 
            // panel5
            // 
            panel5.Controls.Add(btnGuardar);
            panel5.Controls.Add(btnActualizar);
            panel5.Controls.Add(Icono);
            panel5.Controls.Add(label3);
            panel5.Controls.Add(txtpassword);
            panel5.Controls.Add(txtLogin);
            panel5.Controls.Add(label2);
            panel5.Controls.Add(label1);
            resources.ApplyResources(panel5, "panel5");
            panel5.Name = "panel5";
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.DodgerBlue;
            resources.ApplyResources(btnGuardar, "btnGuardar");
            btnGuardar.ForeColor = Color.Transparent;
            btnGuardar.Name = "btnGuardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.DodgerBlue;
            resources.ApplyResources(btnActualizar, "btnActualizar");
            btnActualizar.ForeColor = Color.Transparent;
            btnActualizar.Name = "btnActualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // Icono
            // 
            resources.ApplyResources(Icono, "Icono");
            Icono.Name = "Icono";
            Icono.TabStop = false;
            Icono.Click += Icono_Click;
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.Name = "label3";
            // 
            // dlg
            // 
            dlg.FileName = "openFileDialog1";
            // 
            // Usuario
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel5);
            Controls.Add(dataGridView1);
            Controls.Add(panel3);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Usuario";
            Load += Usuario_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Icono).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label Usuarios;
        private Panel panel2;
        private Panel panel3;
        private TextBox txtBusca;
        private Panel panel4;
        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private TextBox txtLogin;
        private TextBox txtpassword;
        private Panel panel5;
        private Button button1;
        private Label label3;
        internal PictureBox Icono;
        private Button btnNuevo;
        private Button btnElimnar;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button button2;
        private OpenFileDialog dlg;
        private DataGridViewImageColumn Eliminar;
    }
}