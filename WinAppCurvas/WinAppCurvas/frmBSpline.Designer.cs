namespace WinAppCurvas
{
    partial class frmBSpline
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelCanvas = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelControles = new System.Windows.Forms.Panel();
            this.grpVisualizacion = new System.Windows.Forms.GroupBox();
            this.chkMostrarNudos = new System.Windows.Forms.CheckBox();
            this.chkMostrarPuntoT = new System.Windows.Forms.CheckBox();
            this.chkMostrarPoligono = new System.Windows.Forms.CheckBox();
            this.chkMostrarPuntos = new System.Windows.Forms.CheckBox();
            this.grpAcciones = new System.Windows.Forms.GroupBox();
            this.btnEvaluar = new System.Windows.Forms.Button();
            this.btnDibujar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.grpParametros = new System.Windows.Forms.GroupBox();
            this.lblDominio = new System.Windows.Forms.Label();
            this.lblT = new System.Windows.Forms.Label();
            this.trackBarT = new System.Windows.Forms.TrackBar();
            this.btnAnimar = new System.Windows.Forms.Button();
            this.lblInfo = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer();
            this.panelCanvas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelControles.SuspendLayout();
            this.grpVisualizacion.SuspendLayout();
            this.grpAcciones.SuspendLayout();
            this.grpParametros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarT)).BeginInit();
            this.SuspendLayout();
            
            // 
            // panelCanvas
            // 
            this.panelCanvas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCanvas.Controls.Add(this.pictureBox1);
            this.panelCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCanvas.Location = new System.Drawing.Point(0, 0);
            this.panelCanvas.Name = "panelCanvas";
            this.panelCanvas.Padding = new System.Windows.Forms.Padding(5);
            this.panelCanvas.Size = new System.Drawing.Size(1000, 600);
            this.panelCanvas.TabIndex = 0;
            
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Location = new System.Drawing.Point(5, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(988, 588);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox1_Paint);
            this.pictureBox1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseClick);
            
            // 
            // panelControles
            // 
            this.panelControles.BackColor = System.Drawing.SystemColors.Control;
            this.panelControles.Controls.Add(this.lblInfo);
            this.panelControles.Controls.Add(this.grpParametros);
            this.panelControles.Controls.Add(this.grpAcciones);
            this.panelControles.Controls.Add(this.grpVisualizacion);
            this.panelControles.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelControles.Location = new System.Drawing.Point(0, 600);
            this.panelControles.Name = "panelControles";
            this.panelControles.Padding = new System.Windows.Forms.Padding(10);
            this.panelControles.Size = new System.Drawing.Size(1000, 140);
            this.panelControles.TabIndex = 1;
            
            // 
            // grpVisualizacion
            // 
            this.grpVisualizacion.Controls.Add(this.chkMostrarNudos);
            this.grpVisualizacion.Controls.Add(this.chkMostrarPuntoT);
            this.grpVisualizacion.Controls.Add(this.chkMostrarPoligono);
            this.grpVisualizacion.Controls.Add(this.chkMostrarPuntos);
            this.grpVisualizacion.Location = new System.Drawing.Point(15, 15);
            this.grpVisualizacion.Name = "grpVisualizacion";
            this.grpVisualizacion.Size = new System.Drawing.Size(200, 90);
            this.grpVisualizacion.TabIndex = 0;
            this.grpVisualizacion.TabStop = false;
            this.grpVisualizacion.Text = "Visualización";
            
            // 
            // chkMostrarPuntos
            // 
            this.chkMostrarPuntos.AutoSize = true;
            this.chkMostrarPuntos.Checked = true;
            this.chkMostrarPuntos.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMostrarPuntos.Location = new System.Drawing.Point(10, 20);
            this.chkMostrarPuntos.Name = "chkMostrarPuntos";
            this.chkMostrarPuntos.Size = new System.Drawing.Size(63, 17);
            this.chkMostrarPuntos.TabIndex = 0;
            this.chkMostrarPuntos.Text = "Puntos";
            this.chkMostrarPuntos.UseVisualStyleBackColor = true;
            this.chkMostrarPuntos.CheckedChanged += new System.EventHandler(this.chkMostrarPuntos_CheckedChanged);
            
            // 
            // chkMostrarPoligono
            // 
            this.chkMostrarPoligono.AutoSize = true;
            this.chkMostrarPoligono.Checked = true;
            this.chkMostrarPoligono.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMostrarPoligono.Location = new System.Drawing.Point(85, 20);
            this.chkMostrarPoligono.Name = "chkMostrarPoligono";
            this.chkMostrarPoligono.Size = new System.Drawing.Size(69, 17);
            this.chkMostrarPoligono.TabIndex = 1;
            this.chkMostrarPoligono.Text = "Polígono";
            this.chkMostrarPoligono.UseVisualStyleBackColor = true;
            this.chkMostrarPoligono.CheckedChanged += new System.EventHandler(this.chkMostrarPoligono_CheckedChanged);
            
            // 
            // chkMostrarPuntoT
            // 
            this.chkMostrarPuntoT.AutoSize = true;
            this.chkMostrarPuntoT.Checked = true;
            this.chkMostrarPuntoT.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMostrarPuntoT.Location = new System.Drawing.Point(10, 45);
            this.chkMostrarPuntoT.Name = "chkMostrarPuntoT";
            this.chkMostrarPuntoT.Size = new System.Drawing.Size(67, 17);
            this.chkMostrarPuntoT.TabIndex = 2;
            this.chkMostrarPuntoT.Text = "Punto(t)";
            this.chkMostrarPuntoT.UseVisualStyleBackColor = true;
            this.chkMostrarPuntoT.CheckedChanged += new System.EventHandler(this.chkMostrarPuntoT_CheckedChanged);
            
            // 
            // chkMostrarNudos
            // 
            this.chkMostrarNudos.AutoSize = true;
            this.chkMostrarNudos.Location = new System.Drawing.Point(85, 45);
            this.chkMostrarNudos.Name = "chkMostrarNudos";
            this.chkMostrarNudos.Size = new System.Drawing.Size(58, 17);
            this.chkMostrarNudos.TabIndex = 3;
            this.chkMostrarNudos.Text = "Nudos";
            this.chkMostrarNudos.UseVisualStyleBackColor = true;
            this.chkMostrarNudos.CheckedChanged += new System.EventHandler(this.chkMostrarNudos_CheckedChanged);
            
            // 
            // grpAcciones
            // 
            this.grpAcciones.Controls.Add(this.btnLimpiar);
            this.grpAcciones.Controls.Add(this.btnDibujar);
            this.grpAcciones.Controls.Add(this.btnEvaluar);
            this.grpAcciones.Location = new System.Drawing.Point(225, 15);
            this.grpAcciones.Name = "grpAcciones";
            this.grpAcciones.Size = new System.Drawing.Size(340, 90);
            this.grpAcciones.TabIndex = 1;
            this.grpAcciones.TabStop = false;
            this.grpAcciones.Text = "Acciones y Configuración";
            
            // 
            // btnDibujar
            // 
            this.btnDibujar.Location = new System.Drawing.Point(15, 20);
            this.btnDibujar.Name = "btnDibujar";
            this.btnDibujar.Size = new System.Drawing.Size(80, 30);
            this.btnDibujar.TabIndex = 2;
            this.btnDibujar.Text = "Dibujar";
            this.btnDibujar.UseVisualStyleBackColor = true;
            this.btnDibujar.Click += new System.EventHandler(this.btnDibujar_Click);
            
            // 
            // btnEvaluar
            // 
            this.btnEvaluar.Location = new System.Drawing.Point(125, 20);
            this.btnEvaluar.Name = "btnEvaluar";
            this.btnEvaluar.Size = new System.Drawing.Size(80, 30);
            this.btnEvaluar.TabIndex = 3;
            this.btnEvaluar.Text = "Evaluar en t";
            this.btnEvaluar.UseVisualStyleBackColor = true;
            this.btnEvaluar.Click += new System.EventHandler(this.btnEvaluar_Click);
            
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(235, 20);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(80, 30);
            this.btnLimpiar.TabIndex = 4;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            
            // 
            // grpParametros
            // 
            this.grpParametros.Controls.Add(this.lblDominio);
            this.grpParametros.Controls.Add(this.btnAnimar);
            this.grpParametros.Controls.Add(this.trackBarT);
            this.grpParametros.Controls.Add(this.lblT);
            this.grpParametros.Location = new System.Drawing.Point(575, 15);
            this.grpParametros.Name = "grpParametros";
            this.grpParametros.Size = new System.Drawing.Size(350, 90);
            this.grpParametros.TabIndex = 2;
            this.grpParametros.TabStop = false;
            this.grpParametros.Text = "Parámetros";
            
            // 
            // lblT
            // 
            this.lblT.AutoSize = true;
            this.lblT.Location = new System.Drawing.Point(15, 20);
            this.lblT.Name = "lblT";
            this.lblT.Size = new System.Drawing.Size(46, 13);
            this.lblT.TabIndex = 0;
            this.lblT.Text = "t = 0.00";
            
            // 
            // lblDominio
            // 
            this.lblDominio.AutoSize = true;
            this.lblDominio.ForeColor = System.Drawing.Color.Gray;
            this.lblDominio.Location = new System.Drawing.Point(100, 20);
            this.lblDominio.Name = "lblDominio";
            this.lblDominio.Size = new System.Drawing.Size(90, 13);
            this.lblDominio.TabIndex = 1;
            this.lblDominio.Text = "Dominio: [0.0, 1.0]";
            
            // 
            // trackBarT
            // 
            this.trackBarT.Location = new System.Drawing.Point(15, 40);
            this.trackBarT.Maximum = 100;
            this.trackBarT.Name = "trackBarT";
            this.trackBarT.Size = new System.Drawing.Size(240, 45);
            this.trackBarT.TabIndex = 2;
            this.trackBarT.TickFrequency = 10;
            this.trackBarT.Scroll += new System.EventHandler(this.trackBarT_Scroll);
            
            // 
            // btnAnimar
            // 
            this.btnAnimar.Location = new System.Drawing.Point(265, 50);
            this.btnAnimar.Name = "btnAnimar";
            this.btnAnimar.Size = new System.Drawing.Size(75, 25);
            this.btnAnimar.TabIndex = 3;
            this.btnAnimar.Text = "? Animar";
            this.btnAnimar.UseVisualStyleBackColor = true;
            this.btnAnimar.Click += new System.EventHandler(this.btnAnimar_Click);
            
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new System.Drawing.Point(15, 115);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(290, 13);
            this.lblInfo.TabIndex = 3;
            this.lblInfo.Text = "Haga clic para agregar puntos (mínimo 4 para B-Spline cúbica)";
            
            // 
            // timer1
            // 
            this.timer1.Interval = 50;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            
            // 
            // frmBSpline
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 740);
            this.Controls.Add(this.panelCanvas);
            this.Controls.Add(this.panelControles);
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "frmBSpline";
            this.Text = "Curva B-Spline - Algoritmo de De Boor";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelCanvas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelControles.ResumeLayout(false);
            this.panelControles.PerformLayout();
            this.grpVisualizacion.ResumeLayout(false);
            this.grpVisualizacion.PerformLayout();
            this.grpAcciones.ResumeLayout(false);
            this.grpAcciones.PerformLayout();
            this.grpParametros.ResumeLayout(false);
            this.grpParametros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarT)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelCanvas;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panelControles;
        private System.Windows.Forms.GroupBox grpVisualizacion;
        private System.Windows.Forms.CheckBox chkMostrarPuntos;
        private System.Windows.Forms.CheckBox chkMostrarPoligono;
        private System.Windows.Forms.CheckBox chkMostrarPuntoT;
        private System.Windows.Forms.CheckBox chkMostrarNudos;
        private System.Windows.Forms.GroupBox grpAcciones;
        private System.Windows.Forms.Button btnDibujar;
        private System.Windows.Forms.Button btnEvaluar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.GroupBox grpParametros;
        private System.Windows.Forms.Label lblT;
        private System.Windows.Forms.Label lblDominio;
        private System.Windows.Forms.TrackBar trackBarT;
        private System.Windows.Forms.Button btnAnimar;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Timer timer1;
    }
}
