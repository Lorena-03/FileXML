namespace FileXML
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
            components = new System.ComponentModel.Container();
            dgvDatos = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            imageList1 = new ImageList(components);
            label4 = new Label();
            txtMatricula = new TextBox();
            txtEdad = new TextBox();
            txtBuscar = new TextBox();
            txtNombre = new TextBox();
            btnAgregar = new Button();
            bindingSource1 = new BindingSource(components);
            btnEditar = new Button();
            btnEliminar = new Button();
            bindingSource2 = new BindingSource(components);
            btnBuscar = new Button();
            btnGuardarExplorador = new Button();
            btnCragar = new Button();
            btnExportar = new Button();
            btnExportarWord = new Button();
            btnExportarPPT = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource2).BeginInit();
            SuspendLayout();
            // 
            // dgvDatos
            // 
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(32, 177);
            dgvDatos.MultiSelect = false;
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersWidth = 62;
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatos.Size = new Size(702, 408);
            dgvDatos.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 121);
            label1.Name = "label1";
            label1.Size = new Size(84, 25);
            label1.TabIndex = 1;
            label1.Text = "Matricula";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 61);
            label2.Name = "label2";
            label2.Size = new Size(78, 25);
            label2.TabIndex = 2;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(396, 58);
            label3.Name = "label3";
            label3.Size = new Size(52, 25);
            label3.TabIndex = 3;
            label3.Text = "Edad";
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(396, 115);
            label4.Name = "label4";
            label4.Size = new Size(63, 25);
            label4.TabIndex = 4;
            label4.Text = "Buscar";
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(141, 115);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(184, 31);
            txtMatricula.TabIndex = 5;
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(487, 52);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(183, 31);
            txtEdad.TabIndex = 6;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(487, 109);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(183, 31);
            txtBuscar.TabIndex = 7;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(141, 58);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(184, 31);
            txtNombre.TabIndex = 8;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(808, 207);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(112, 34);
            btnAgregar.TabIndex = 9;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(958, 207);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(112, 34);
            btnEditar.TabIndex = 10;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(808, 294);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(112, 34);
            btnEliminar.TabIndex = 11;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(958, 294);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(112, 34);
            btnBuscar.TabIndex = 12;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnGuardarExplorador
            // 
            btnGuardarExplorador.Location = new Point(808, 391);
            btnGuardarExplorador.Name = "btnGuardarExplorador";
            btnGuardarExplorador.Size = new Size(112, 34);
            btnGuardarExplorador.TabIndex = 13;
            btnGuardarExplorador.Text = "Guardar";
            btnGuardarExplorador.UseVisualStyleBackColor = true;
            btnGuardarExplorador.Click += btnGuardarExplorador_Click;
            // 
            // btnCragar
            // 
            btnCragar.Location = new Point(958, 391);
            btnCragar.Name = "btnCragar";
            btnCragar.Size = new Size(112, 34);
            btnCragar.TabIndex = 14;
            btnCragar.Text = "Cargar";
            btnCragar.UseVisualStyleBackColor = true;
            btnCragar.Click += btnCargar_Click;
            // 
            // btnExportar
            // 
            btnExportar.Location = new Point(763, 481);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(157, 34);
            btnExportar.TabIndex = 15;
            btnExportar.Text = "Exportar Excel";
            btnExportar.UseVisualStyleBackColor = true;
            btnExportar.Click += btnExportar_Click;
            // 
            // btnExportarWord
            // 
            btnExportarWord.Location = new Point(958, 481);
            btnExportarWord.Name = "btnExportarWord";
            btnExportarWord.Size = new Size(148, 34);
            btnExportarWord.TabIndex = 16;
            btnExportarWord.Text = "Exportar Word";
            btnExportarWord.UseVisualStyleBackColor = true;
            btnExportarWord.Click += btnExportarWord_Click;
            // 
            // btnExportarPPT
            // 
            btnExportarPPT.Location = new Point(832, 551);
            btnExportarPPT.Name = "btnExportarPPT";
            btnExportarPPT.Size = new Size(218, 34);
            btnExportarPPT.TabIndex = 17;
            btnExportarPPT.Text = "Exportar PowerPoint";
            btnExportarPPT.UseVisualStyleBackColor = true;
            btnExportarPPT.Click += btnExportarPPT_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1177, 630);
            Controls.Add(btnExportarPPT);
            Controls.Add(btnExportarWord);
            Controls.Add(btnExportar);
            Controls.Add(btnCragar);
            Controls.Add(btnGuardarExplorador);
            Controls.Add(btnBuscar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnAgregar);
            Controls.Add(txtNombre);
            Controls.Add(txtBuscar);
            Controls.Add(txtEdad);
            Controls.Add(txtMatricula);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvDatos);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvDatos;
        private Label label1;
        private Label label2;
        private Label label3;
        private ImageList imageList1;
        private Label label4;
        private TextBox txtMatricula;
        private TextBox txtEdad;
        private TextBox txtBuscar;
        private TextBox txtNombre;
        private Button btnAgregar;
        private BindingSource bindingSource1;
        private Button btnEditar;
        private Button btnEliminar;
        private BindingSource bindingSource2;
        private Button btnBuscar;
        private Button btnGuardarExplorador;
        private Button btnCragar;
        private Button btnExportar;
        private Button btnExportarWord;
        private Button btnExportarPPT;
    }
}
