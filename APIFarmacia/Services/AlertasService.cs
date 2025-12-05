using System;
using System.Linq;
using System.Threading.Tasks;
using APIFarmacia.Data;
using APIFarmacia.Models;
using Microsoft.EntityFrameworkCore;

namespace APIFarmacia.Services
{
    public static class AlertasService
    {
        /// <summary>
        /// Evalúa automáticamente todas las alertas posibles para un medicamento:
        /// - Stock cercano al mínimo
        /// - Stock mínimo alcanzado
        /// - Sin stock
        /// - Próximo a vencer (y opcionalmente vencido si existe ese tipo)
        /// 
        /// NO hace SaveChanges. Lo debe hacer el controlador.
        /// </summary>
        public static async Task EvaluarAlertasDeMedicamentoAsync(ApplicationDbContext context, Medicamento med)
        {
            if (med == null) return;

            // Cargamos todos los tipos de alerta una sola vez
            var tipos = await context.Tipo_Alertas.AsNoTracking().ToListAsync();

            var tipoCercanoMinimo = tipos.FirstOrDefault(t => t.Nombre == "Stock cercano al mínimo");
            var tipoMinimo = tipos.FirstOrDefault(t => t.Nombre == "Stock mínimo alcanzado");
            var tipoSinStock = tipos.FirstOrDefault(t => t.Nombre == "Sin stock");
            var tipoProxVencer = tipos.FirstOrDefault(t => t.Nombre == "Próximo a vencer");
            var tipoVencido = tipos.FirstOrDefault(t => t.Nombre == "Medicamento vencido");
            // 👆 si no existe, simplemente no se usará

            // ======================
            // ALERTAS POR STOCK
            // ======================
            int stock = med.Stock_Actual;
            int minimo = med.Stock_Minimo;

            bool sinStock = stock <= 0;
            bool minimoAlcanzado = !sinStock && stock <= minimo;
            // "Cercano" = un pequeño colchón encima del mínimo (por ejemplo +5 unidades)
            bool cercanoMinimo = !sinStock && !minimoAlcanzado && stock <= minimo + 5;

            // Solo una de estas tres puede ser verdadera a la vez:
            await CrearOActualizarAlertaAsync(context, med.Id, tipoSinStock, sinStock);
            await CrearOActualizarAlertaAsync(context, med.Id, tipoMinimo, minimoAlcanzado);
            await CrearOActualizarAlertaAsync(context, med.Id, tipoCercanoMinimo, cercanoMinimo);

            // ======================
            // ALERTAS POR FECHA VENCIMIENTO
            // ======================
            DateTime hoy = DateTime.Today;
            DateTime fv = med.Fecha_Vencimiento.Date;
            double dias = (fv - hoy).TotalDays;

            bool vencido = dias < 0;
            bool proximoVencer = !vencido && dias <= 30; // dentro de 30 días

            // "Próximo a vencer"
            await CrearOActualizarAlertaAsync(context, med.Id, tipoProxVencer, proximoVencer);

            // "Medicamento vencido" (solo si existe ese tipo de alerta en la BD)
            await CrearOActualizarAlertaAsync(context, med.Id, tipoVencido, vencido);
        }

        /// <summary>
        /// Crea una alerta si la condición está activa y no existe una alerta abierta,
        /// o marca como resuelta la alerta si la condición dejó de cumplirse.
        /// </summary>
        private static async Task CrearOActualizarAlertaAsync(
            ApplicationDbContext context,
            int medicamentoId,
            Tipo_Alerta? tipo,
            bool condicionActiva)
        {
            if (tipo == null)
            {
                // Si ese tipo de alerta no está definido en la BD, no hacemos nada.
                return;
            }

            var alertaActiva = await context.Alertas
                .FirstOrDefaultAsync(a =>
                    a.Medicamento_Id == medicamentoId &&
                    a.Tipo_Alerta_Id == tipo.Id &&
                    a.Resuelto == false);

            if (condicionActiva)
            {
                // Si la condición está activa y aún no hay alerta abierta → crear
                if (alertaActiva == null)
                {
                    var nueva = new Alerta
                    {
                        Medicamento_Id = medicamentoId,
                        Tipo_Alerta_Id = tipo.Id,
                        Fecha_Generacion = DateTime.Now,
                        Resuelto = false
                    };

                    context.Alertas.Add(nueva);
                }
            }
            else
            {
                // Si la condición ya no se cumple, pero hay una alerta abierta → cerrarla
                if (alertaActiva != null)
                {
                    alertaActiva.Resuelto = true;
                    alertaActiva.Fecha_Generacion = DateTime.Now;
                }
            }
        }
    }
}
