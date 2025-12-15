using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WinAppCurvas
{
    public partial class frmBezier : Form
    {
        private BezierCurve curvaBezier;
        private float t = 0.0f;
        private bool animando = false;
        private int direccion = 1;

        private bool mostrarPasos = false;
        private bool mostrarPuntos = true;
        private bool mostrarPoligono = true;
        private bool mostrarPuntoT = true;
        private bool curvaCalculada = false;

        public frmBezier()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            curvaBezier = new BezierCurve();
            InicializarFormulario();
        }

        private void InicializarFormulario()
        {
            lblInfo.Text = "Haga clic para agregar puntos (necesita 4 para Bézier)";
            trackBarT.Value = 0;
            lblT.Text = "t = 0.00";
            btnAnimar.Text = "Animar";
            
            // Configurar tooltips para mejor UX
            var toolTip = new ToolTip();
            toolTip.SetToolTip(btnDibujar, "Ejecuta el algoritmo de De Casteljau y dibuja la curva");
            toolTip.SetToolTip(btnPasoPaso, "Muestra las interpolaciones intermedias del algoritmo");
            toolTip.SetToolTip(trackBarT, "Ajusta el parámetro t (0.0 a 1.0) para ver el punto en la curva");
        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (curvaBezier.NumeroPuntos < 4)
            {
                curvaBezier.AgregarPunto(e.X, e.Y);
                curvaCalculada = false;
                ActualizarInfo();
                pictureBox1.Invalidate();
                
                // Auto-habilitar controles cuando tenemos 4 puntos
                if (curvaBezier.EsCubica)
                {
                    btnDibujar.Enabled = true;
                    btnPasoPaso.Enabled = true;
                    btnAnimar.Enabled = true;
                    trackBarT.Enabled = true;
                }
            }
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Fondo suave
            g.Clear(Color.WhiteSmoke);

            // Visualización según checkboxes
            if (mostrarPuntos) DibujarPuntos(g, curvaBezier.PuntosControl);
            if (mostrarPoligono) DibujarPoligonoControl(g, curvaBezier.PuntosControl);

            // Curva dibujada bajo demanda
            if (curvaCalculada && curvaBezier.EsCubica)
            {
                DibujarCurvaBezier(g);
            }

            // Paso a paso (De Casteljau)
            if (mostrarPasos && curvaBezier.EsCubica)
            {
                DibujarDeCasteljau(g, t);
            }

            // Punto evaluado en t
            if (mostrarPuntoT && curvaBezier.EsCubica && curvaCalculada)
            {
                var p = curvaBezier.CalcularPunto(t);
                // Punto más visible con halo
                g.FillEllipse(new SolidBrush(Color.FromArgb(100, Color.Blue)), p.X - 8, p.Y - 8, 16, 16);
                g.FillEllipse(Brushes.Blue, p.X - 5, p.Y - 5, 10, 10);
                g.DrawEllipse(new Pen(Color.DarkBlue, 2), p.X - 5, p.Y - 5, 10, 10);
                
                // Mostrar coordenadas
                string coords = $"({p.X:F1}, {p.Y:F1})";
                g.DrawString(coords, new Font("Arial", 8), Brushes.DarkBlue, p.X + 10, p.Y - 15);
            }
        }

        private void DibujarPuntos(Graphics g, List<PointF> puntos)
        {
            for (int i = 0; i < puntos.Count; i++)
            {
                var p = puntos[i];
                // Puntos más grandes y visibles
                g.FillEllipse(Brushes.Red, p.X - 6, p.Y - 6, 12, 12);
                g.DrawEllipse(new Pen(Color.DarkRed, 2), p.X - 6, p.Y - 6, 12, 12);
                
                // Etiquetas mejoradas
                using (var font = new Font("Arial", 10, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.White))
                {
                    g.DrawString("P" + i, font, brush, p.X + 10, p.Y - 10);
                    g.DrawString("P" + i, font, Brushes.Black, p.X + 9, p.Y - 11);
                }
            }
        }

        private void DibujarPoligonoControl(Graphics g, List<PointF> puntos)
        {
            if (puntos.Count > 1)
            {
                using (Pen penControl = new Pen(Color.Gray, 1))
                {
                    penControl.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    for (int i = 0; i < puntos.Count - 1; i++)
                    {
                        g.DrawLine(penControl, puntos[i], puntos[i + 1]);
                    }
                }
            }
        }

        private void DibujarCurvaBezier(Graphics g)
        {
            var puntosCurva = curvaBezier.GenerarCurva(150);
            if (puntosCurva.Count > 1)
            {
                using (Pen penCurva = new Pen(Color.DarkBlue, 3))
                {
                    g.DrawCurve(penCurva, puntosCurva.ToArray());
                }
            }
        }

        private void DibujarDeCasteljau(Graphics g, float t)
        {
            var niveles = curvaBezier.CalcularNivelesDeCasteljau(t);
            Color[] colores = { Color.Green, Color.Orange, Color.Purple };
            
            for (int nivel = 1; nivel < niveles.Count; nivel++)
            {
                Color color = colores[(nivel - 1) % colores.Length];
                using (Pen pen = new Pen(color, 2))
                {
                    pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;
                    for (int i = 0; i < niveles[nivel].Count; i++)
                    {
                        g.DrawLine(pen, niveles[nivel - 1][i], niveles[nivel][i]);
                        g.DrawLine(pen, niveles[nivel - 1][i + 1], niveles[nivel][i]);
                    }
                }
                
                // Puntos intermedios más visibles
                foreach (PointF p in niveles[nivel])
                {
                    g.FillEllipse(new SolidBrush(color), p.X - 4, p.Y - 4, 8, 8);
                    g.DrawEllipse(Pens.Black, p.X - 4, p.Y - 4, 8, 8);
                }
            }
        }

        #region Event Handlers

        private void trackBarT_Scroll(object sender, EventArgs e)
        {
            t = trackBarT.Value / 100.0f;
            lblT.Text = $"t = {t:F2}";
            pictureBox1.Invalidate();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            curvaBezier.Limpiar();
            trackBarT.Value = 0;
            t = 0.0f;
            animando = false;
            timer1.Stop();
            btnAnimar.Text = "Animar";
            curvaCalculada = false;
            mostrarPasos = false;
            chkMostrarPasos.Checked = false;
            
            // Deshabilitar controles
            btnDibujar.Enabled = false;
            btnPasoPaso.Enabled = false;
            btnAnimar.Enabled = false;
            trackBarT.Enabled = false;
            
            lblInfo.Text = "Haga clic para agregar puntos (necesita 4 para Bézier)";
            pictureBox1.Invalidate();
        }

        private void btnAnimar_Click(object sender, EventArgs e)
        {
            if (!curvaBezier.EsCubica)
            {
                MessageBox.Show("Necesitas 4 puntos de control para animar.", 
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Asegurar que la curva esté dibujada
            if (!curvaCalculada)
            {
                curvaCalculada = true;
            }

            animando = !animando;
            if (animando)
            {
                btnAnimar.Text = "Detener";
                timer1.Start();
                trackBarT.Enabled = false; // Prevenir cambios manuales durante animación
            }
            else
            {
                btnAnimar.Text = "Animar";
                timer1.Stop();
                trackBarT.Enabled = true;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            trackBarT.Value += direccion * 2; // Incremento más rápido
            
            if (trackBarT.Value >= trackBarT.Maximum)
            {
                trackBarT.Value = trackBarT.Maximum;
                direccion = -1;
            }
            else if (trackBarT.Value <= trackBarT.Minimum)
            {
                trackBarT.Value = trackBarT.Minimum;
                direccion = 1;
            }
            
            t = trackBarT.Value / 100.0f;
            lblT.Text = $"t = {t:F2}";
            pictureBox1.Invalidate();
        }

        private void chkMostrarPasos_CheckedChanged(object sender, EventArgs e)
        {
            mostrarPasos = chkMostrarPasos.Checked;
            pictureBox1.Invalidate();
        }

        private void chkMostrarPuntos_CheckedChanged(object sender, EventArgs e)
        {
            mostrarPuntos = chkMostrarPuntos.Checked;
            pictureBox1.Invalidate();
        }

        private void chkMostrarPoligono_CheckedChanged(object sender, EventArgs e)
        {
            mostrarPoligono = chkMostrarPoligono.Checked;
            pictureBox1.Invalidate();
        }

        private void chkMostrarPuntoT_CheckedChanged(object sender, EventArgs e)
        {
            mostrarPuntoT = chkMostrarPuntoT.Checked;
            pictureBox1.Invalidate();
        }

        private void btnDibujar_Click(object sender, EventArgs e)
        {
            if (!curvaBezier.EsCubica)
            {
                MessageBox.Show("Defina 4 puntos de control antes de dibujar.", 
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            curvaCalculada = true;
            pictureBox1.Invalidate();
            lblInfo.Text = "Curva de Bézier generada. Use la animación o deslice t para explorar.";
        }

        private void btnPasoPaso_Click(object sender, EventArgs e)
        {
            if (!curvaBezier.EsCubica)
            {
                MessageBox.Show("Defina 4 puntos de control para ver pasos del algoritmo.", 
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            mostrarPasos = true;
            chkMostrarPasos.Checked = true;
            if (!curvaCalculada) curvaCalculada = true;
            pictureBox1.Invalidate();
            lblInfo.Text = "Mostrando pasos del algoritmo de De Casteljau. Deslice t para ver la construcción.";
        }

        private void ActualizarInfo()
        {
            if (curvaBezier.NumeroPuntos < 4)
            {
                lblInfo.Text = $"Puntos definidos: {curvaBezier.NumeroPuntos}/4. Haga clic para agregar más.";
            }
            else
            {
                lblInfo.Text = "4 puntos definidos. Presione 'Dibujar' para generar la curva de Bézier.";
            }
        }

        #endregion
    }
}
