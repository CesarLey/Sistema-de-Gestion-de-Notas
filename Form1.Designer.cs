namespace DiccionarioAppGUI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.groupBoxAgregar = new System.Windows.Forms.GroupBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.txtNotaAgregar = new System.Windows.Forms.TextBox();
            this.txtNombreAgregar = new System.Windows.Forms.TextBox();
            this.lblNotaAgregar = new System.Windows.Forms.Label();
            this.lblNombreAgregar = new System.Windows.Forms.Label();
            this.groupBoxModificar = new System.Windows.Forms.GroupBox();
            this.btnModificar = new System.Windows.Forms.Button();
            this.txtNotaModificar = new System.Windows.Forms.TextBox();
            this.txtNombreModificar = new System.Windows.Forms.TextBox();
            this.lblNotaModificar = new System.Windows.Forms.Label();
            this.lblNombreModificar = new System.Windows.Forms.Label();
            this.groupBoxEliminar = new System.Windows.Forms.GroupBox();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.txtNombreEliminar = new System.Windows.Forms.TextBox();
            this.lblNombreEliminar = new System.Windows.Forms.Label();
            this.groupBoxBuscar = new System.Windows.Forms.GroupBox();
            this.lblResultadoBusqueda = new System.Windows.Forms.Label();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.txtNombreBuscar = new System.Windows.Forms.TextBox();
            this.lblNombreBuscar = new System.Windows.Forms.Label();
            this.groupBoxMostrar = new System.Windows.Forms.GroupBox();
            this.dataGridViewAlumnos = new System.Windows.Forms.DataGridView();
            this.btnMostrarTodos = new System.Windows.Forms.Button();
            this.btnOrdenarNombre = new System.Windows.Forms.Button();
            this.btnOrdenarNota = new System.Windows.Forms.Button();
            this.groupBoxEstadisticas = new System.Windows.Forms.GroupBox();
            this.lblEstadisticas = new System.Windows.Forms.Label();
            this.btnCalcularEstadisticas = new System.Windows.Forms.Button();
            this.btnContar = new System.Windows.Forms.Button();
            this.lblContador = new System.Windows.Forms.Label();
            this.groupBoxAgregar.SuspendLayout();
            this.groupBoxModificar.SuspendLayout();
            this.groupBoxEliminar.SuspendLayout();
            this.groupBoxBuscar.SuspendLayout();
            this.groupBoxMostrar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAlumnos)).BeginInit();
            this.groupBoxEstadisticas.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.lblTitulo.Location = new System.Drawing.Point(200, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(500, 30);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "📚 SISTEMA DE GESTIÓN DE NOTAS - DICCIONARIO";
            // 
            // groupBoxAgregar
            // 
            this.groupBoxAgregar.Controls.Add(this.btnAgregar);
            this.groupBoxAgregar.Controls.Add(this.txtNotaAgregar);
            this.groupBoxAgregar.Controls.Add(this.txtNombreAgregar);
            this.groupBoxAgregar.Controls.Add(this.lblNotaAgregar);
            this.groupBoxAgregar.Controls.Add(this.lblNombreAgregar);
            this.groupBoxAgregar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBoxAgregar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.groupBoxAgregar.Location = new System.Drawing.Point(20, 70);
            this.groupBoxAgregar.Name = "groupBoxAgregar";
            this.groupBoxAgregar.Size = new System.Drawing.Size(280, 150);
            this.groupBoxAgregar.TabIndex = 1;
            this.groupBoxAgregar.TabStop = false;
            this.groupBoxAgregar.Text = "➕ Agregar Alumno";
            // 
            // btnAgregar
            // 
            this.btnAgregar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregar.ForeColor = System.Drawing.Color.White;
            this.btnAgregar.Location = new System.Drawing.Point(15, 110);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(250, 30);
            this.btnAgregar.TabIndex = 4;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // txtNotaAgregar
            // 
            this.txtNotaAgregar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNotaAgregar.Location = new System.Drawing.Point(80, 75);
            this.txtNotaAgregar.Name = "txtNotaAgregar";
            this.txtNotaAgregar.Size = new System.Drawing.Size(185, 23);
            this.txtNotaAgregar.TabIndex = 3;
            // 
            // txtNombreAgregar
            // 
            this.txtNombreAgregar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNombreAgregar.Location = new System.Drawing.Point(80, 40);
            this.txtNombreAgregar.Name = "txtNombreAgregar";
            this.txtNombreAgregar.Size = new System.Drawing.Size(185, 23);
            this.txtNombreAgregar.TabIndex = 2;
            // 
            // lblNotaAgregar
            // 
            this.lblNotaAgregar.AutoSize = true;
            this.lblNotaAgregar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNotaAgregar.ForeColor = System.Drawing.Color.Black;
            this.lblNotaAgregar.Location = new System.Drawing.Point(15, 78);
            this.lblNotaAgregar.Name = "lblNotaAgregar";
            this.lblNotaAgregar.Size = new System.Drawing.Size(36, 15);
            this.lblNotaAgregar.TabIndex = 1;
            this.lblNotaAgregar.Text = "Nota:";
            // 
            // lblNombreAgregar
            // 
            this.lblNombreAgregar.AutoSize = true;
            this.lblNombreAgregar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNombreAgregar.ForeColor = System.Drawing.Color.Black;
            this.lblNombreAgregar.Location = new System.Drawing.Point(15, 43);
            this.lblNombreAgregar.Name = "lblNombreAgregar";
            this.lblNombreAgregar.Size = new System.Drawing.Size(54, 15);
            this.lblNombreAgregar.TabIndex = 0;
            this.lblNombreAgregar.Text = "Nombre:";
            // 
            // groupBoxModificar
            // 
            this.groupBoxModificar.Controls.Add(this.btnModificar);
            this.groupBoxModificar.Controls.Add(this.txtNotaModificar);
            this.groupBoxModificar.Controls.Add(this.txtNombreModificar);
            this.groupBoxModificar.Controls.Add(this.lblNotaModificar);
            this.groupBoxModificar.Controls.Add(this.lblNombreModificar);
            this.groupBoxModificar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBoxModificar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.groupBoxModificar.Location = new System.Drawing.Point(320, 70);
            this.groupBoxModificar.Name = "groupBoxModificar";
            this.groupBoxModificar.Size = new System.Drawing.Size(280, 150);
            this.groupBoxModificar.TabIndex = 2;
            this.groupBoxModificar.TabStop = false;
            this.groupBoxModificar.Text = "✏️ Modificar Nota";
            // 
            // btnModificar
            // 
            this.btnModificar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnModificar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModificar.ForeColor = System.Drawing.Color.White;
            this.btnModificar.Location = new System.Drawing.Point(15, 110);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(250, 30);
            this.btnModificar.TabIndex = 4;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = false;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // txtNotaModificar
            // 
            this.txtNotaModificar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNotaModificar.Location = new System.Drawing.Point(100, 75);
            this.txtNotaModificar.Name = "txtNotaModificar";
            this.txtNotaModificar.Size = new System.Drawing.Size(165, 23);
            this.txtNotaModificar.TabIndex = 3;
            // 
            // txtNombreModificar
            // 
            this.txtNombreModificar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNombreModificar.Location = new System.Drawing.Point(100, 40);
            this.txtNombreModificar.Name = "txtNombreModificar";
            this.txtNombreModificar.Size = new System.Drawing.Size(165, 23);
            this.txtNombreModificar.TabIndex = 2;
            // 
            // lblNotaModificar
            // 
            this.lblNotaModificar.AutoSize = true;
            this.lblNotaModificar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNotaModificar.ForeColor = System.Drawing.Color.Black;
            this.lblNotaModificar.Location = new System.Drawing.Point(15, 78);
            this.lblNotaModificar.Name = "lblNotaModificar";
            this.lblNotaModificar.Size = new System.Drawing.Size(72, 15);
            this.lblNotaModificar.TabIndex = 1;
            this.lblNotaModificar.Text = "Nueva Nota:";
            // 
            // lblNombreModificar
            // 
            this.lblNombreModificar.AutoSize = true;
            this.lblNombreModificar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNombreModificar.ForeColor = System.Drawing.Color.Black;
            this.lblNombreModificar.Location = new System.Drawing.Point(15, 43);
            this.lblNombreModificar.Name = "lblNombreModificar";
            this.lblNombreModificar.Size = new System.Drawing.Size(54, 15);
            this.lblNombreModificar.TabIndex = 0;
            this.lblNombreModificar.Text = "Nombre:";
            // 
            // groupBoxEliminar
            // 
            this.groupBoxEliminar.Controls.Add(this.btnEliminar);
            this.groupBoxEliminar.Controls.Add(this.txtNombreEliminar);
            this.groupBoxEliminar.Controls.Add(this.lblNombreEliminar);
            this.groupBoxEliminar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBoxEliminar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.groupBoxEliminar.Location = new System.Drawing.Point(620, 70);
            this.groupBoxEliminar.Name = "groupBoxEliminar";
            this.groupBoxEliminar.Size = new System.Drawing.Size(280, 150);
            this.groupBoxEliminar.TabIndex = 3;
            this.groupBoxEliminar.TabStop = false;
            this.groupBoxEliminar.Text = "🗑️ Eliminar Alumno";
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(15, 85);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(250, 30);
            this.btnEliminar.TabIndex = 2;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // txtNombreEliminar
            // 
            this.txtNombreEliminar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNombreEliminar.Location = new System.Drawing.Point(80, 40);
            this.txtNombreEliminar.Name = "txtNombreEliminar";
            this.txtNombreEliminar.Size = new System.Drawing.Size(185, 23);
            this.txtNombreEliminar.TabIndex = 1;
            // 
            // lblNombreEliminar
            // 
            this.lblNombreEliminar.AutoSize = true;
            this.lblNombreEliminar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNombreEliminar.ForeColor = System.Drawing.Color.Black;
            this.lblNombreEliminar.Location = new System.Drawing.Point(15, 43);
            this.lblNombreEliminar.Name = "lblNombreEliminar";
            this.lblNombreEliminar.Size = new System.Drawing.Size(54, 15);
            this.lblNombreEliminar.TabIndex = 0;
            this.lblNombreEliminar.Text = "Nombre:";
            // 
            // groupBoxBuscar
            // 
            this.groupBoxBuscar.Controls.Add(this.lblResultadoBusqueda);
            this.groupBoxBuscar.Controls.Add(this.btnBuscar);
            this.groupBoxBuscar.Controls.Add(this.txtNombreBuscar);
            this.groupBoxBuscar.Controls.Add(this.lblNombreBuscar);
            this.groupBoxBuscar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBoxBuscar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.groupBoxBuscar.Location = new System.Drawing.Point(20, 240);
            this.groupBoxBuscar.Name = "groupBoxBuscar";
            this.groupBoxBuscar.Size = new System.Drawing.Size(280, 180);
            this.groupBoxBuscar.TabIndex = 4;
            this.groupBoxBuscar.TabStop = false;
            this.groupBoxBuscar.Text = "🔍 Buscar Alumno";
            // 
            // lblResultadoBusqueda
            // 
            this.lblResultadoBusqueda.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultadoBusqueda.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.lblResultadoBusqueda.Location = new System.Drawing.Point(15, 120);
            this.lblResultadoBusqueda.Name = "lblResultadoBusqueda";
            this.lblResultadoBusqueda.Size = new System.Drawing.Size(250, 50);
            this.lblResultadoBusqueda.TabIndex = 3;
            this.lblResultadoBusqueda.Text = "";
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.ForeColor = System.Drawing.Color.White;
            this.btnBuscar.Location = new System.Drawing.Point(15, 80);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(250, 30);
            this.btnBuscar.TabIndex = 2;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // txtNombreBuscar
            // 
            this.txtNombreBuscar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNombreBuscar.Location = new System.Drawing.Point(80, 40);
            this.txtNombreBuscar.Name = "txtNombreBuscar";
            this.txtNombreBuscar.Size = new System.Drawing.Size(185, 23);
            this.txtNombreBuscar.TabIndex = 1;
            // 
            // lblNombreBuscar
            // 
            this.lblNombreBuscar.AutoSize = true;
            this.lblNombreBuscar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNombreBuscar.ForeColor = System.Drawing.Color.Black;
            this.lblNombreBuscar.Location = new System.Drawing.Point(15, 43);
            this.lblNombreBuscar.Name = "lblNombreBuscar";
            this.lblNombreBuscar.Size = new System.Drawing.Size(54, 15);
            this.lblNombreBuscar.TabIndex = 0;
            this.lblNombreBuscar.Text = "Nombre:";
            // 
            // groupBoxMostrar
            // 
            this.groupBoxMostrar.Controls.Add(this.dataGridViewAlumnos);
            this.groupBoxMostrar.Controls.Add(this.btnMostrarTodos);
            this.groupBoxMostrar.Controls.Add(this.btnOrdenarNombre);
            this.groupBoxMostrar.Controls.Add(this.btnOrdenarNota);
            this.groupBoxMostrar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBoxMostrar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(66)))), ((int)(((byte)(193)))));
            this.groupBoxMostrar.Location = new System.Drawing.Point(320, 240);
            this.groupBoxMostrar.Name = "groupBoxMostrar";
            this.groupBoxMostrar.Size = new System.Drawing.Size(580, 300);
            this.groupBoxMostrar.TabIndex = 5;
            this.groupBoxMostrar.TabStop = false;
            this.groupBoxMostrar.Text = "📋 Lista de Alumnos";
            // 
            // dataGridViewAlumnos
            // 
            this.dataGridViewAlumnos.AllowUserToAddRows = false;
            this.dataGridViewAlumnos.AllowUserToDeleteRows = false;
            this.dataGridViewAlumnos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewAlumnos.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewAlumnos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewAlumnos.Location = new System.Drawing.Point(15, 30);
            this.dataGridViewAlumnos.Name = "dataGridViewAlumnos";
            this.dataGridViewAlumnos.ReadOnly = true;
            this.dataGridViewAlumnos.RowHeadersWidth = 51;
            this.dataGridViewAlumnos.Size = new System.Drawing.Size(550, 210);
            this.dataGridViewAlumnos.TabIndex = 0;
            // 
            // btnMostrarTodos
            // 
            this.btnMostrarTodos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(66)))), ((int)(((byte)(193)))));
            this.btnMostrarTodos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMostrarTodos.ForeColor = System.Drawing.Color.White;
            this.btnMostrarTodos.Location = new System.Drawing.Point(15, 255);
            this.btnMostrarTodos.Name = "btnMostrarTodos";
            this.btnMostrarTodos.Size = new System.Drawing.Size(170, 30);
            this.btnMostrarTodos.TabIndex = 1;
            this.btnMostrarTodos.Text = "Mostrar Todos";
            this.btnMostrarTodos.UseVisualStyleBackColor = false;
            this.btnMostrarTodos.Click += new System.EventHandler(this.btnMostrarTodos_Click);
            // 
            // btnOrdenarNombre
            // 
            this.btnOrdenarNombre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(66)))), ((int)(((byte)(193)))));
            this.btnOrdenarNombre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrdenarNombre.ForeColor = System.Drawing.Color.White;
            this.btnOrdenarNombre.Location = new System.Drawing.Point(200, 255);
            this.btnOrdenarNombre.Name = "btnOrdenarNombre";
            this.btnOrdenarNombre.Size = new System.Drawing.Size(180, 30);
            this.btnOrdenarNombre.TabIndex = 2;
            this.btnOrdenarNombre.Text = "Ordenar por Nombre";
            this.btnOrdenarNombre.UseVisualStyleBackColor = false;
            this.btnOrdenarNombre.Click += new System.EventHandler(this.btnOrdenarNombre_Click);
            // 
            // btnOrdenarNota
            // 
            this.btnOrdenarNota.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(66)))), ((int)(((byte)(193)))));
            this.btnOrdenarNota.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrdenarNota.ForeColor = System.Drawing.Color.White;
            this.btnOrdenarNota.Location = new System.Drawing.Point(395, 255);
            this.btnOrdenarNota.Name = "btnOrdenarNota";
            this.btnOrdenarNota.Size = new System.Drawing.Size(170, 30);
            this.btnOrdenarNota.TabIndex = 3;
            this.btnOrdenarNota.Text = "Ordenar por Nota";
            this.btnOrdenarNota.UseVisualStyleBackColor = false;
            this.btnOrdenarNota.Click += new System.EventHandler(this.btnOrdenarNota_Click);
            // 
            // groupBoxEstadisticas
            // 
            this.groupBoxEstadisticas.Controls.Add(this.lblEstadisticas);
            this.groupBoxEstadisticas.Controls.Add(this.btnCalcularEstadisticas);
            this.groupBoxEstadisticas.Controls.Add(this.btnContar);
            this.groupBoxEstadisticas.Controls.Add(this.lblContador);
            this.groupBoxEstadisticas.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBoxEstadisticas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(126)))), ((int)(((byte)(20)))));
            this.groupBoxEstadisticas.Location = new System.Drawing.Point(20, 440);
            this.groupBoxEstadisticas.Name = "groupBoxEstadisticas";
            this.groupBoxEstadisticas.Size = new System.Drawing.Size(280, 200);
            this.groupBoxEstadisticas.TabIndex = 6;
            this.groupBoxEstadisticas.TabStop = false;
            this.groupBoxEstadisticas.Text = "📊 Estadísticas";
            // 
            // lblEstadisticas
            // 
            this.lblEstadisticas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEstadisticas.ForeColor = System.Drawing.Color.Black;
            this.lblEstadisticas.Location = new System.Drawing.Point(15, 100);
            this.lblEstadisticas.Name = "lblEstadisticas";
            this.lblEstadisticas.Size = new System.Drawing.Size(250, 90);
            this.lblEstadisticas.TabIndex = 3;
            this.lblEstadisticas.Text = "";
            // 
            // btnCalcularEstadisticas
            // 
            this.btnCalcularEstadisticas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(126)))), ((int)(((byte)(20)))));
            this.btnCalcularEstadisticas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalcularEstadisticas.ForeColor = System.Drawing.Color.White;
            this.btnCalcularEstadisticas.Location = new System.Drawing.Point(15, 60);
            this.btnCalcularEstadisticas.Name = "btnCalcularEstadisticas";
            this.btnCalcularEstadisticas.Size = new System.Drawing.Size(250, 30);
            this.btnCalcularEstadisticas.TabIndex = 2;
            this.btnCalcularEstadisticas.Text = "Calcular Estadísticas";
            this.btnCalcularEstadisticas.UseVisualStyleBackColor = false;
            this.btnCalcularEstadisticas.Click += new System.EventHandler(this.btnCalcularEstadisticas_Click);
            // 
            // btnContar
            // 
            this.btnContar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(126)))), ((int)(((byte)(20)))));
            this.btnContar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnContar.ForeColor = System.Drawing.Color.White;
            this.btnContar.Location = new System.Drawing.Point(140, 25);
            this.btnContar.Name = "btnContar";
            this.btnContar.Size = new System.Drawing.Size(125, 25);
            this.btnContar.TabIndex = 1;
            this.btnContar.Text = "Contar";
            this.btnContar.UseVisualStyleBackColor = false;
            this.btnContar.Click += new System.EventHandler(this.btnContar_Click);
            // 
            // lblContador
            // 
            this.lblContador.AutoSize = true;
            this.lblContador.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblContador.ForeColor = System.Drawing.Color.Black;
            this.lblContador.Location = new System.Drawing.Point(15, 30);
            this.lblContador.Name = "lblContador";
            this.lblContador.Size = new System.Drawing.Size(100, 15);
            this.lblContador.TabIndex = 0;
            this.lblContador.Text = "Total alumnos: 0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(920, 660);
            this.Controls.Add(this.groupBoxEstadisticas);
            this.Controls.Add(this.groupBoxMostrar);
            this.Controls.Add(this.groupBoxBuscar);
            this.Controls.Add(this.groupBoxEliminar);
            this.Controls.Add(this.groupBoxModificar);
            this.Controls.Add(this.groupBoxAgregar);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Gestión de Notas - Diccionario";
            this.groupBoxAgregar.ResumeLayout(false);
            this.groupBoxAgregar.PerformLayout();
            this.groupBoxModificar.ResumeLayout(false);
            this.groupBoxModificar.PerformLayout();
            this.groupBoxEliminar.ResumeLayout(false);
            this.groupBoxEliminar.PerformLayout();
            this.groupBoxBuscar.ResumeLayout(false);
            this.groupBoxBuscar.PerformLayout();
            this.groupBoxMostrar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAlumnos)).EndInit();
            this.groupBoxEstadisticas.ResumeLayout(false);
            this.groupBoxEstadisticas.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox groupBoxAgregar;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.TextBox txtNotaAgregar;
        private System.Windows.Forms.TextBox txtNombreAgregar;
        private System.Windows.Forms.Label lblNotaAgregar;
        private System.Windows.Forms.Label lblNombreAgregar;
        private System.Windows.Forms.GroupBox groupBoxModificar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.TextBox txtNotaModificar;
        private System.Windows.Forms.TextBox txtNombreModificar;
        private System.Windows.Forms.Label lblNotaModificar;
        private System.Windows.Forms.Label lblNombreModificar;
        private System.Windows.Forms.GroupBox groupBoxEliminar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.TextBox txtNombreEliminar;
        private System.Windows.Forms.Label lblNombreEliminar;
        private System.Windows.Forms.GroupBox groupBoxBuscar;
        private System.Windows.Forms.Label lblResultadoBusqueda;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.TextBox txtNombreBuscar;
        private System.Windows.Forms.Label lblNombreBuscar;
        private System.Windows.Forms.GroupBox groupBoxMostrar;
        private System.Windows.Forms.DataGridView dataGridViewAlumnos;
        private System.Windows.Forms.Button btnMostrarTodos;
        private System.Windows.Forms.Button btnOrdenarNombre;
        private System.Windows.Forms.Button btnOrdenarNota;
        private System.Windows.Forms.GroupBox groupBoxEstadisticas;
        private System.Windows.Forms.Label lblEstadisticas;
        private System.Windows.Forms.Button btnCalcularEstadisticas;
        private System.Windows.Forms.Button btnContar;
        private System.Windows.Forms.Label lblContador;
    }
}
