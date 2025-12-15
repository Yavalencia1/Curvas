using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WinAppCurvas
{
    public partial class frmBSpline : Form
    {
        private BSplineCurve curva;
        private float t = 0.0f;
        private bool animando = false;
        private int direccion = 1;

        private bool mostrarPuntos = true;
        private bool mostrarPoligono = true;
        private bool mostrarPuntoT = true;
        private bool mostrarNudos = false;
        private bool curvaCalculada = false;

        // Específico para B-Spline
        private List<float> vectorNudos = new List<float>();
        private float tMin = 0.0f;
        private float tMax = 1.0f;

        public frmBSpline()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            curva = new BSplineCurve();
            InicializarFormulario();
        }

        private void InicializarFormulario()
        {
            lblInfo.Text = "Haga clic para agregar puntos (mínimo 4 para B-Spline cúbica)";
            trackBarT.Value = 0;
            lblT.Text = "t = 0.00";
            lblDominio.Text = "Dominio: [0.0, 1.0]";
            btnAnimar.Text = "Animar";
            
            // Asegurar que el timer esté detenido
            timer1.Stop();
            animando = false;
            direccion = 1;
            
            // Configurar tooltips para mejor UX
            var toolTip = new ToolTip();
            toolTip.SetToolTip(btnDibujar, "Genera la curva B-Spline usando el algoritmo de De Boor");
            toolTip.SetToolTip(btnEvaluar, "Evalúa un punto específico en la curva usando el parámetro t");
            toolTip.SetToolTip(chkMostrarNudos, "Muestra la posición de los nudos en el dominio paramétrico");
            toolTip.SetToolTip(btnAnimar, "Anima el parámetro t a lo largo del dominio de la curva");
            
            // Deshabilitar controles hasta tener suficientes puntos
            DeshabilitarControles();
        }

        private void DeshabilitarControles()
        {
            btnDibujar.Enabled = false;
            btnEvaluar.Enabled = false;
            btnAnimar.Enabled = false;
            trackBarT.Enabled = false;
        }

        private void HabilitarControles()
        {
            btnDibujar.Enabled = true;
            btnEvaluar.Enabled = true;
            btnAnimar.Enabled = true;
            trackBarT.Enabled = !animando; // Solo habilitar si no estamos animando
        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            curva.AgregarPunto(e.X, e.Y);
            curvaCalculada = false;
            ActualizarInfo();
            ActualizarDominio();
            pictureBox1.Invalidate();
            
            // Habilitar controles cuando tenemos suficientes puntos
            if (curva.EsValida)
            {
                HabilitarControles();
            }
        }

        private void ActualizarDominio()
        {
            if (curva.EsValida)
            {
                try
                {
                    var (tMin, tMax) = curva.ObtenerDominio();
                    this.tMin = tMin;
                    this.tMax = tMax;
                    lblDominio.Text = $"Dominio: [{tMin:F3}, {tMax:F3}]";
                }
                catch
                {
                    lblDominio.Text = "Dominio: Error";
                    this.tMin = 0f;
                    this.tMax = 1f;
                }
            }
            else
            {
                lblDominio.Text = "Dominio: [0.0, 1.0]";
                this.tMin = 0f;
                this.tMax = 1f;
            }
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Fondo suave
            g.Clear(Color.WhiteSmoke);

            // Visualización según checkboxes
            if (mostrarPuntos) DibujarPuntos(g, curva.PuntosControl);
            if (mostrarPoligono) DibujarPoligonoControl(g, curva.PuntosControl);

            // Curva dibujada bajo demanda
            if (curvaCalculada && curva.EsValida)
            {
                DibujarCurvaBSpline(g);
            }

            // Punto evaluado en t
            if (mostrarPuntoT && curva.EsValida && curvaCalculada)
            {
                DibujarPuntoEvaluado(g, t);
            }

            // Visualización de nudos
            if (mostrarNudos && curva.EsValida)
            {
                DibujarNudos(g);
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

        private void DibujarCurvaBSpline(Graphics g)
        {
            var puntosCurva = curva.GenerarCurva(200);
            if (puntosCurva.Count > 1)
            {
                using (Pen penCurva = new Pen(Color.DarkCyan, 3))
                {
                    g.DrawLines(penCurva, puntosCurva.ToArray());
                }
            }
        }

        private void DibujarPuntoEvaluado(Graphics g, float t)
        {
            try
            {
                // Obtener dominio real de la B-Spline
                var (tMin, tMax) = curva.ObtenerDominio();
                
                // Mapear t del slider [0,1] al dominio real de la B-Spline
                float tReal = tMin + t * (tMax - tMin);
                
                // Evaluar punto usando el método corregido
                if (curva.EsParametroValido(tReal))
                {
                    var p = curva.EvaluarPunto(tReal);
                    
                    // Punto más visible con halo
                    g.FillEllipse(new SolidBrush(Color.FromArgb(100, Color.DarkCyan)), p.X - 8, p.Y - 8, 16, 16);
                    g.FillEllipse(Brushes.DarkCyan, p.X - 5, p.Y - 5, 10, 10);
                    g.DrawEllipse(new Pen(Color.Teal, 2), p.X - 5, p.Y - 5, 10, 10);
                    
                    // Mostrar coordenadas y parámetro real
                    string info = $"t={tReal:F3}\n({p.X:F1}, {p.Y:F1})";
                    using (var font = new Font("Arial", 8))
                    {
                        g.DrawString(info, font, Brushes.Teal, p.X + 10, p.Y - 25);
                    }
                }
            }
            catch (Exception ex)
            {
                // Mostrar error de evaluación
                using (var font = new Font("Arial", 8))
                {
                    g.DrawString("Error evaluando punto", font, Brushes.Red, 10, 10);
                }
            }
        }

        private void DibujarNudos(Graphics g)
        {
            if (!curva.EsValida) return;

            try
            {
                var nudos = curva.ObtenerVectorNudos();
                var (tMin, tMax) = curva.ObtenerDominio();

                // Dibujar nudos en la parte inferior del canvas
                float yPos = pictureBox1.Height - 50;
                float xStart = 50;
                float xEnd = pictureBox1.Width - 50;
                
                // Línea base para nudos
                g.DrawLine(Pens.Black, xStart, yPos, xEnd, yPos);
                
                // Dibujar cada nudo
                for (int i = 0; i < nudos.Count; i++)
                {
                    float valorNudo = nudos[i];
                    float x = xStart + valorNudo * (xEnd - xStart);
                    
                    // Color diferente para nudos del dominio válido
                    Pen penNudo = (valorNudo >= tMin && valorNudo <= tMax) ? 
                        new Pen(Color.Red, 2) : Pens.Gray;
                    
                    // Línea del nudo
                    g.DrawLine(penNudo, x, yPos - 5, x, yPos + 5);
                    
                    // Etiqueta del nudo
                    string etiqueta = $"u{i}";
                    using (var font = new Font("Arial", 7))
                    {
                        var tamaño = g.MeasureString(etiqueta, font);
                        Color colorTexto = (valorNudo >= tMin && valorNudo <= tMax) ? Color.Red : Color.Black;
                        using (var brush = new SolidBrush(colorTexto))
                        {
                            g.DrawString(etiqueta, font, brush, x - tamaño.Width / 2, yPos + 8);
                            
                            // Valor del nudo
                            string valor = valorNudo.ToString("F3");
                            var tamañoValor = g.MeasureString(valor, font);
                            g.DrawString(valor, font, brush, x - tamañoValor.Width / 2, yPos + 20);
                        }
                    }
                }
                
                // Título y información
                using (var font = new Font("Arial", 9, FontStyle.Bold))
                {
                    g.DrawString($"Vector de Nudos", font, Brushes.Black, xStart, yPos - 25);
                }
                
                // Mostrar dominio válido
                using (var font = new Font("Arial", 8))
                {
                    string dominioInfo = $"Dominio válido: [{tMin:F3}, {tMax:F3}] (nudos rojos)";
                    g.DrawString(dominioInfo, font, Brushes.Red, xStart, yPos - 40);
                }
            }
            catch (Exception ex)
            {
                using (var font = new Font("Arial", 8))
                {
                    g.DrawString("Error generando nudos", font, Brushes.Red, 50, pictureBox1.Height - 30);
                }
            }
        }

        #region Event Handlers

        private void btnAnimar_Click(object sender, EventArgs e)
        {
            if (!curva.EsValida)
            {
                MessageBox.Show("Necesitas al menos 4 puntos de control para animar.", 
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Asegurar que la curva esté dibujada antes de animar
            if (!curvaCalculada)
            {
                curvaCalculada = true;
                pictureBox1.Invalidate(); // Redibujar para mostrar la curva
            }

            animando = !animando;
            if (animando)
            {
                btnAnimar.Text = "Detener";
                timer1.Start();
                trackBarT.Enabled = false; // Prevenir cambios manuales durante animación
                
                // Mostrar información de animación
                var (tMin, tMax) = curva.ObtenerDominio();
                lblInfo.Text = $"Animando B-Spline en dominio [{tMin:F3}, {tMax:F3}]...";
            }
            else
            {
                btnAnimar.Text = "Animar";
                timer1.Stop();
                trackBarT.Enabled = true;
                
                // Restaurar información normal
                lblInfo.Text = "Curva B-Spline generada. Use la animación o deslice t para explorar.";
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                // Asegurar que seguimos animando
                if (!animando)
                {
                    timer1.Stop();
                    return;
                }

                // Actualizar valor del trackbar
                trackBarT.Value += direccion * 2;
                
                // Verificar límites y cambiar dirección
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
                
                // Actualizar t y label
                t = trackBarT.Value / 100.0f;
                
                // Calcular t real en el dominio de la B-Spline
                if (curva.EsValida)
                {
                    var (tMin, tMax) = curva.ObtenerDominio();
                    float tReal = tMin + t * (tMax - tMin);
                    lblT.Text = $"t = {tReal:F3}";
                }
                else
                {
                    lblT.Text = $"t = {t:F2}";
                }
                
                // Redibujar solo si la curva está calculada
                if (curvaCalculada)
                {
                    pictureBox1.Invalidate();
                }
            }
            catch (Exception ex)
            {
                // Detener animación en caso de error
                animando = false;
                timer1.Stop();
                btnAnimar.Text = "Animar";
                trackBarT.Enabled = true;
                
                lblInfo.Text = "Error durante la animación. Inténtelo de nuevo.";
                
                #if DEBUG
                System.Diagnostics.Debug.WriteLine($"Error en timer: {ex.Message}");
                #endif
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Detener animación si está ejecutándose
            if (animando)
            {
                animando = false;
                timer1.Stop();
            }
            
            curva.Limpiar();
            trackBarT.Value = 0;
            t = 0.0f;
            btnAnimar.Text = "Animar";
            curvaCalculada = false;
            mostrarNudos = false;
            chkMostrarNudos.Checked = false;
            direccion = 1; // Resetear dirección
            
            DeshabilitarControles();
            ActualizarDominio();
            
            lblInfo.Text = "Haga clic para agregar puntos (mínimo 4 para B-Spline cúbica)";
            pictureBox1.Invalidate();
        }

        private void trackBarT_Scroll(object sender, EventArgs e)
        {
            // Solo procesar si no estamos animando
            if (!animando)
            {
                t = trackBarT.Value / 100.0f;
                
                try
                {
                    if (curva.EsValida)
                    {
                        var (tMin, tMax) = curva.ObtenerDominio();
                        float tReal = tMin + t * (tMax - tMin);
                        lblT.Text = $"t = {tReal:F3}";
                    }
                    else
                    {
                        lblT.Text = $"t = {t:F2}";
                    }
                    
                    pictureBox1.Invalidate();
                }
                catch (Exception ex)
                {
                    lblT.Text = "t = Error";
                    
                    #if DEBUG
                    System.Diagnostics.Debug.WriteLine($"Error en trackbar: {ex.Message}");
                    #endif
                }
            }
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

        private void chkMostrarNudos_CheckedChanged(object sender, EventArgs e)
        {
            mostrarNudos = chkMostrarNudos.Checked;
            pictureBox1.Invalidate();
        }

        private void btnDibujar_Click(object sender, EventArgs e)
        {
            if (!curva.EsValida)
            {
                MessageBox.Show("Defina al menos 4 puntos de control antes de dibujar.", 
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            try
            {
                curvaCalculada = true;
                pictureBox1.Invalidate();
                lblInfo.Text = "Curva B-Spline Open Uniform generada. Use la animación o deslice t para explorar.";
                #if DEBUG
                string info = curva.ObtenerInformacion();
                System.Diagnostics.Debug.WriteLine(info);
                #endif
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar la curva: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEvaluar_Click(object sender, EventArgs e)
        {
            if (!curva.EsValida)
            {
                MessageBox.Show("Defina al menos 4 puntos de control para evaluar.", 
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            try
            {
                if (!curvaCalculada) curvaCalculada = true;
                mostrarPuntoT = true;
                chkMostrarPuntoT.Checked = true;
                pictureBox1.Invalidate();
                
                var (tMin, tMax) = curva.ObtenerDominio();
                float tReal = tMin + t * (tMax - tMin);
                lblInfo.Text = $"Evaluando B-Spline en t = {tReal:F3}. Use el slider para cambiar el parámetro.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al evaluar: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarInfo()
        {
            if (!curva.EsValida)
            {
                lblInfo.Text = $"Puntos definidos: {curva.NumeroPuntos}/4+. Agregue más puntos.";
            }
            else
            {
                lblInfo.Text = $"{curva.NumeroPuntos} puntos definidos. Presione 'Dibujar' para generar la B-Spline.";
            }
        }

        // Método para detener animación de forma segura
        private void DetenerAnimacion()
        {
            if (animando)
            {
                animando = false;
                timer1.Stop();
                btnAnimar.Text = "Animar";
                trackBarT.Enabled = curva.EsValida; // Habilitar solo si tenemos curva válida
            }
        }

        // Sobrescribir método FormClosing para limpiar recursos
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            DetenerAnimacion();
            base.OnFormClosing(e);
        }

        #endregion
    }
}
