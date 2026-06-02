using SistemaBecasWeb.Models;

namespace SistemaBecasWeb.Services
{
    public class BecaService
    {
        public void EvaluarSolicitud(SolicitudBeca solicitud)
        {
            int puntaje = 0;

            // Puntaje por promedio
            if (solicitud.PromedioNotas >= 6.0m)
                puntaje += 40;
            else if (solicitud.PromedioNotas >= 5.0m)
                puntaje += 30;
            else if (solicitud.PromedioNotas >= 4.0m)
                puntaje += 15;

            // Puntaje por ingreso per cápita
            decimal ingresoPerCapita =
                solicitud.IngresoFamiliar / (decimal)solicitud.IntegrantesFamilia;

            if (ingresoPerCapita <= 200000)
                puntaje += 40;
            else if (ingresoPerCapita <= 400000)
                puntaje += 25;
            else
                puntaje += 10;

            // Situación laboral
            if (solicitud.SituacionLaboral == "No trabaja")
                puntaje += 20;
            else
                puntaje += 10;

            solicitud.Puntaje = puntaje;

            // Resultado preliminar
            if (puntaje >= 70)
                solicitud.Resultado = "Recomendada";
            else if (puntaje >= 50)
                solicitud.Resultado = "En revisión";
            else
                solicitud.Resultado = "No recomendada";
        }
    }
}