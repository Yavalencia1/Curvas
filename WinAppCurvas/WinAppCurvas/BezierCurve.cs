using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace WinAppCurvas
{
    /// <summary>
    /// Clase que implementa el Algoritmo de De Casteljau para curvas de Bézier
    /// </summary>
    public class BezierCurve
    {
        #region Propiedades

        /// <summary>
        /// Puntos de control de la curva de Bézier
        /// </summary>
        public List<PointF> PuntosControl { get; private set; }

        /// <summary>
        /// Número de puntos de control
        /// </summary>
        public int NumeroPuntos => PuntosControl.Count;

        /// <summary>
        /// Indica si la curva tiene suficientes puntos para ser dibujada (mínimo 2)
        /// </summary>
        public bool EsValida => PuntosControl.Count >= 2;

        /// <summary>
        /// Indica si la curva es cúbica (4 puntos de control)
        /// </summary>
        public bool EsCubica => PuntosControl.Count == 4;

        #endregion

        #region Constructor

        /// <summary>
        /// Constructor de la clase BezierCurve
        /// </summary>
        public BezierCurve()
        {
            PuntosControl = new List<PointF>();
        }

        /// <summary>
        /// Constructor con puntos de control iniciales
        /// </summary>
        /// <param name="puntos">Lista de puntos de control</param>
        public BezierCurve(List<PointF> puntos)
        {
            PuntosControl = new List<PointF>(puntos);
        }

        #endregion

        #region Métodos Públicos

        /// <summary>
        /// Agrega un punto de control a la curva
        /// </summary>
        /// <param name="punto">Punto a agregar</param>
        public void AgregarPunto(PointF punto)
        {
            PuntosControl.Add(punto);
        }

        /// <summary>
        /// Agrega un punto de control a la curva
        /// </summary>
        /// <param name="x">Coordenada X</param>
        /// <param name="y">Coordenada Y</param>
        public void AgregarPunto(float x, float y)
        {
            PuntosControl.Add(new PointF(x, y));
        }

        /// <summary>
        /// Elimina todos los puntos de control
        /// </summary>
        public void Limpiar()
        {
            PuntosControl.Clear();
        }

        /// <summary>
        /// Calcula un punto en la curva de Bézier usando el algoritmo de De Casteljau
        /// </summary>
        /// <param name="t">Parámetro t (0.0 a 1.0)</param>
        /// <returns>Punto en la curva correspondiente al parámetro t</returns>
        public PointF CalcularPunto(float t)
        {
            if (!EsValida)
                throw new InvalidOperationException("Se necesitan al menos 2 puntos de control");

            // Validar que t esté en el rango [0, 1]
            t = Math.Max(0f, Math.Min(1f, t));

            // Crear una copia de los puntos de control
            List<PointF> puntos = new List<PointF>(PuntosControl);

            // Algoritmo de De Casteljau - Interpolación lineal recursiva
            while (puntos.Count > 1)
            {
                List<PointF> nuevosPuntos = new List<PointF>();

                for (int i = 0; i < puntos.Count - 1; i++)
                {
                    float x = (1 - t) * puntos[i].X + t * puntos[i + 1].X;
                    float y = (1 - t) * puntos[i].Y + t * puntos[i + 1].Y;
                    nuevosPuntos.Add(new PointF(x, y));
                }

                puntos = nuevosPuntos;
            }

            return puntos[0];
        }

        /// <summary>
        /// Genera una lista de puntos que forman la curva de Bézier completa
        /// </summary>
        /// <param name="numPuntos">Número de puntos a generar (mayor = más suave)</param>
        /// <returns>Lista de puntos de la curva</returns>
        public List<PointF> GenerarCurva(int numPuntos = 100)
        {
            if (!EsValida)
                return new List<PointF>();

            List<PointF> puntosCurva = new List<PointF>();

            for (int i = 0; i <= numPuntos; i++)
            {
                float t = i / (float)numPuntos;
                puntosCurva.Add(CalcularPunto(t));
            }

            return puntosCurva;
        }

        /// <summary>
        /// Calcula todos los niveles de interpolación del algoritmo de De Casteljau para un valor t
        /// Útil para visualización del proceso
        /// </summary>
        /// <param name="t">Parámetro t (0.0 a 1.0)</param>
        /// <returns>Lista de listas, cada una representando un nivel de interpolación</returns>
        public List<List<PointF>> CalcularNivelesDeCasteljau(float t)
        {
            if (!EsValida)
                return new List<List<PointF>>();

            // Validar que t esté en el rango [0, 1]
            t = Math.Max(0f, Math.Min(1f, t));

            List<List<PointF>> niveles = new List<List<PointF>>();

            // Nivel 0: puntos de control originales
            niveles.Add(new List<PointF>(PuntosControl));

            // Calcular niveles subsecuentes
            List<PointF> puntosActuales = new List<PointF>(PuntosControl);

            while (puntosActuales.Count > 1)
            {
                List<PointF> nuevosPuntos = new List<PointF>();

                for (int i = 0; i < puntosActuales.Count - 1; i++)
                {
                    float x = (1 - t) * puntosActuales[i].X + t * puntosActuales[i + 1].X;
                    float y = (1 - t) * puntosActuales[i].Y + t * puntosActuales[i + 1].Y;
                    nuevosPuntos.Add(new PointF(x, y));
                }

                niveles.Add(nuevosPuntos);
                puntosActuales = nuevosPuntos;
            }

            return niveles;
        }

        /// <summary>
        /// Subdivide la curva de Bézier en dos curvas en el parámetro t
        /// usando el algoritmo de De Casteljau
        /// </summary>
        /// <param name="t">Punto de subdivisión (0.0 a 1.0)</param>
        /// <returns>Tupla con dos curvas de Bézier (izquierda y derecha)</returns>
        public (BezierCurve izquierda, BezierCurve derecha) Subdividir(float t)
        {
            if (!EsValida)
                throw new InvalidOperationException("Se necesitan al menos 2 puntos de control");

            t = Math.Max(0f, Math.Min(1f, t));

            var niveles = CalcularNivelesDeCasteljau(t);

            // Puntos de control de la curva izquierda (de 0 a t)
            List<PointF> puntosIzquierda = new List<PointF>();
            for (int i = 0; i < niveles.Count; i++)
            {
                puntosIzquierda.Add(niveles[i][0]);
            }

            // Puntos de control de la curva derecha (de t a 1)
            List<PointF> puntosDerecha = new List<PointF>();
            for (int i = niveles.Count - 1; i >= 0; i--)
            {
                puntosDerecha.Add(niveles[i][niveles[i].Count - 1]);
            }

            return (new BezierCurve(puntosIzquierda), new BezierCurve(puntosDerecha));
        }

        /// <summary>
        /// Calcula la longitud aproximada de la curva usando la suma de segmentos
        /// </summary>
        /// <param name="numSegmentos">Número de segmentos para la aproximación</param>
        /// <returns>Longitud aproximada de la curva</returns>
        public float CalcularLongitud(int numSegmentos = 100)
        {
            if (!EsValida)
                return 0f;

            float longitud = 0f;
            PointF puntoAnterior = CalcularPunto(0f);

            for (int i = 1; i <= numSegmentos; i++)
            {
                float t = i / (float)numSegmentos;
                PointF puntoActual = CalcularPunto(t);

                float dx = puntoActual.X - puntoAnterior.X;
                float dy = puntoActual.Y - puntoAnterior.Y;
                longitud += (float)Math.Sqrt(dx * dx + dy * dy);

                puntoAnterior = puntoActual;
            }

            return longitud;
        }

        /// <summary>
        /// Calcula el vector tangente en un punto de la curva
        /// </summary>
        /// <param name="t">Parámetro t (0.0 a 1.0)</param>
        /// <returns>Vector tangente (no normalizado)</returns>
        public PointF CalcularTangente(float t)
        {
            if (!EsValida)
                throw new InvalidOperationException("Se necesitan al menos 2 puntos de control");

            float delta = 0.001f;
            t = Math.Max(0f, Math.Min(1f, t));

            PointF p1 = CalcularPunto(Math.Max(0f, t - delta));
            PointF p2 = CalcularPunto(Math.Min(1f, t + delta));

            return new PointF(p2.X - p1.X, p2.Y - p1.Y);
        }

        /// <summary>
        /// Obtiene el rectángulo delimitador (bounding box) de la curva
        /// </summary>
        /// <returns>Rectángulo que contiene todos los puntos de control</returns>
        public RectangleF ObtenerRectanguloDelimitador()
        {
            if (!EsValida)
                return RectangleF.Empty;

            float minX = PuntosControl.Min(p => p.X);
            float maxX = PuntosControl.Max(p => p.X);
            float minY = PuntosControl.Min(p => p.Y);
            float maxY = PuntosControl.Max(p => p.Y);

            return new RectangleF(minX, minY, maxX - minX, maxY - minY);
        }

        #endregion

        #region Métodos Estáticos de Utilidad

        /// <summary>
        /// Interpola linealmente entre dos puntos
        /// </summary>
        /// <param name="p0">Punto inicial</param>
        /// <param name="p1">Punto final</param>
        /// <param name="t">Parámetro de interpolación (0.0 a 1.0)</param>
        /// <returns>Punto interpolado</returns>
        public static PointF InterpolacionLineal(PointF p0, PointF p1, float t)
        {
            float x = (1 - t) * p0.X + t * p1.X;
            float y = (1 - t) * p0.Y + t * p1.Y;
            return new PointF(x, y);
        }

        /// <summary>
        /// Calcula la distancia entre dos puntos
        /// </summary>
        /// <param name="p1">Primer punto</param>
        /// <param name="p2">Segundo punto</param>
        /// <returns>Distancia entre los puntos</returns>
        public static float CalcularDistancia(PointF p1, PointF p2)
        {
            float dx = p2.X - p1.X;
            float dy = p2.Y - p1.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        #endregion
    }
}
