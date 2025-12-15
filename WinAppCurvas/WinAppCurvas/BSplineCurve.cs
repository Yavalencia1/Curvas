using System;
using System.Collections.Generic;
using System.Drawing;

namespace WinAppCurvas
{
    public class BSplineCurve
    {
        // Solo variante Open Uniform cúbica
        public List<PointF> PuntosControl { get; private set; } = new List<PointF>();
        public int Grado { get; set; } = 3;

        public int NumeroPuntos => PuntosControl.Count;
        public bool EsValida => PuntosControl.Count >= Grado + 1;

        public void AgregarPunto(PointF p) => PuntosControl.Add(p);
        public void AgregarPunto(float x, float y) => PuntosControl.Add(new PointF(x, y));
        public void Limpiar() => PuntosControl.Clear();

        public List<PointF> GenerarCurva(int numPuntos = 200)
        {
            var puntos = new List<PointF>();
            if (!EsValida) return puntos;
            return GenerarCurvaOpenUniform(numPuntos);
        }

        private List<PointF> GenerarCurvaOpenUniform(int numPuntos)
        {
            var puntos = new List<PointF>();
            var nudos = GenerarVectorNudosOpenUniform();
            var (tMin, tMax) = ObtenerDominioOpenUniform(nudos);

            for (int i = 0; i <= numPuntos; i++)
            {
                float t = tMin + (tMax - tMin) * (i / (float)numPuntos);
                try
                {
                    var punto = EvaluarDeBoorOpenUniform(t, nudos);
                    puntos.Add(punto);
                }
                catch
                {
                    continue;
                }
            }
            return puntos;
        }

        private PointF EvaluarDeBoorOpenUniform(float t, List<float> nudos)
        {
            int span = EncontrarSpan(t, nudos);
            var d = new PointF[Grado + 1];

            for (int j = 0; j <= Grado; j++)
            {
                int idx = span - Grado + j;
                idx = Math.Max(0, Math.Min(PuntosControl.Count - 1, idx));
                d[j] = PuntosControl[idx];
            }

            for (int r = 1; r <= Grado; r++)
            {
                for (int j = Grado; j >= r; j--)
                {
                    int idx = span - Grado + j;
                    float den = nudos[idx + Grado + 1 - r] - nudos[idx];
                    float alpha = (den == 0) ? 0 : (t - nudos[idx]) / den;
                    
                    d[j] = new PointF(
                        (1 - alpha) * d[j - 1].X + alpha * d[j].X,
                        (1 - alpha) * d[j - 1].Y + alpha * d[j].Y
                    );
                }
            }

            return d[Grado];
        }

        private int EncontrarSpan(float t, List<float> nudos)
        {
            int n = PuntosControl.Count - 1;
            int p = Grado;

            if (t >= nudos[n + 1]) return n;
            if (t <= nudos[p]) return p;

            int low = p, high = n + 1, mid = (low + high) / 2;
            while (t < nudos[mid] || t >= nudos[mid + 1])
            {
                if (t < nudos[mid]) high = mid;
                else low = mid;
                mid = (low + high) / 2;
            }
            return mid;
        }

        private (float tMin, float tMax) ObtenerDominioOpenUniform(List<float> nudos)
        {
            int n = PuntosControl.Count - 1;
            return (nudos[Grado], nudos[n + 1]);
        }

        public PointF EvaluarPunto(float t)
        {
            if (!EsValida)
                throw new InvalidOperationException("Se necesitan al menos " + (Grado + 1) + " puntos de control");

            var nudos = GenerarVectorNudosOpenUniform();
            return EvaluarDeBoorOpenUniform(t, nudos);
        }

        public List<float> ObtenerVectorNudos()
        {
            return GenerarVectorNudosOpenUniform();
        }

        public (float tMin, float tMax) ObtenerDominio()
        {
            if (!EsValida) return (0f, 1f);
            var nudos = GenerarVectorNudosOpenUniform();
            return ObtenerDominioOpenUniform(nudos);
        }

        public bool EsParametroValido(float t)
        {
            try
            {
                var (tMin, tMax) = ObtenerDominio();
                return t >= tMin && t <= tMax;
            }
            catch
            {
                return false;
            }
        }

        public string ObtenerInformacion()
        {
            if (!EsValida) return "Curva no valida - necesita al menos " + (Grado + 1) + " puntos";

            var nudos = ObtenerVectorNudos();
            var (tMin, tMax) = ObtenerDominio();

            string info = $"B-Spline Cubica\n" +
                         $"Puntos de control: {NumeroPuntos}\n" +
                         $"Grado: {Grado}\n" +
                         $"Vector de nudos: [{string.Join(", ", nudos.ConvertAll(x => x.ToString("F3")))}]\n" +
                         $"Dominio: [{tMin:F3}, {tMax:F3}]";

            return info;
        }

        private List<float> GenerarVectorNudosOpenUniform()
        {
            int n = PuntosControl.Count - 1;
            int p = Grado;
            var nudos = new List<float>();

            for (int i = 0; i <= p; i++)
                nudos.Add(0f);

            for (int i = p + 1; i <= n; i++)
                nudos.Add((float)(i - p) / (n - p + 1));

            for (int i = n + 1; i <= n + p + 1; i++)
                nudos.Add(1f);

            return nudos;
        }
    }
}
