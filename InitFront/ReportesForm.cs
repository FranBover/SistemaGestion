using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaEF;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore;

namespace InitFront
{
    public partial class ReportesForm : Form
    {
        public ReportesForm()
        {
            InitializeComponent();

            dtpDesde.Value = DateTime.Today.AddMonths(-1);
            dtpHasta.Value = DateTime.Today;

            btnActualizar.Click += (_, __) =>
            {
                CargarVentasDiarias();
                CargarIngresosVsGastos();
                CargarGastosPorTipo();
            };

            Load += (_, __) =>
            {
                CargarVentasDiarias();
                CargarIngresosVsGastos();
                CargarGastosPorTipo();
            };

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void CargarVentasDiarias()
        {
            var desde = dtpDesde.Value.Date;
            var hasta = dtpHasta.Value.Date.AddDays(1).AddTicks(-1);

            using var db = new AppDbContext();  // ← tu contexto EF

            // 1) Consulto y agrupo
            var datos = db.Ventas
                .Where(v => v.Fecha >= desde && v.Fecha <= hasta)
                .GroupBy(v => v.Fecha.Date)
                .Select(g => new { Fecha = g.Key, Total = g.Sum(v => v.Total) })
                .OrderBy(x => x.Fecha)
                .ToList();

            // 2) Creo la serie de columnas
            var serie = new ColumnSeries<decimal>
            {
                Name = "Ventas",
                Values = datos.Select(x => x.Total).ToArray()
            };

            // 3) Asigno series y ejes
            cartesianVentas.Series = new ISeries[] { serie };
            cartesianVentas.XAxes = new[]
            {
                new Axis
                {
                    Labels         = datos.Select(x => x.Fecha.ToString("dd/MM")).ToArray(),
                    LabelsRotation = 45,
                    Name            = "Día"
                }
            };
            cartesianVentas.YAxes = new[] { new Axis { Name = "Total $" } };
        }

        private void CargarIngresosVsGastos()
        {
            // Rango de fechas
            var desde = dtpDesde.Value.Date;
            var hasta = dtpHasta.Value.Date.AddDays(1).AddTicks(-1);

            using var db = new AppDbContext();

            // 📈 Ingresos por día
            var ingresos = db.Ventas
                .Where(v => v.Fecha >= desde && v.Fecha <= hasta)
                .GroupBy(v => v.Fecha.Date)
                .Select(g => new { Fecha = g.Key, Total = g.Sum(v => v.Total) })
                .ToList();

            // 📉 Gastos por día
            var gastos = db.Gastos
                .Where(g => g.Fecha >= desde && g.Fecha <= hasta)
                .GroupBy(g => g.Fecha.Date)
                .Select(g => new { Fecha = g.Key, Total = g.Sum(x => x.Monto) })
                .ToList();

            // Unificamos fechas
            var todasFechas = ingresos.Select(x => x.Fecha)
                              .Union(gastos.Select(x => x.Fecha))
                              .OrderBy(d => d)
                              .ToList();

            // Vector de valores alineados
            var valoresIngresos = todasFechas
                .Select(d => ingresos.FirstOrDefault(x => x.Fecha == d)?.Total ?? 0m)
                .ToArray();
            var valoresGastos = todasFechas
                .Select(d => gastos.FirstOrDefault(x => x.Fecha == d)?.Total ?? 0m)
                .ToArray();
            var etiquetasFechas = todasFechas
                .Select(d => d.ToString("dd/MM"))
                .ToArray();

            // Totales
            var totalIngresos = valoresIngresos.Sum();
            var totalGastos = valoresGastos.Sum();

            // Series con legend que incluye los totales
            cartesianIngresosVsGastos.Series = new ISeries[]
            {
        new ColumnSeries<decimal>
        {
            Name   = $"Ingresos (Total: {totalIngresos:C0})",
            Values = valoresIngresos
        },
        new ColumnSeries<decimal>
        {
            Name   = $"Gastos   (Total: {totalGastos:C0})",
            Values = valoresGastos
        }
            };

            // Ejes
            cartesianIngresosVsGastos.XAxes = new[]
            {
        new Axis
        {
            Labels         = etiquetasFechas,
            LabelsRotation = 45,
            Name            = "Día"
        }
    };
            cartesianIngresosVsGastos.YAxes = new[] { new Axis { Name = "Monto $" } };

            // Leyenda arriba
            cartesianIngresosVsGastos.LegendPosition = LiveChartsCore.Measure.LegendPosition.Top;
        }


        private void CargarGastosPorTipo()
        {
            var desde = dtpDesde.Value.Date;
            var hasta = dtpHasta.Value.Date.AddDays(1).AddTicks(-1);

            using var db = new AppDbContext();

            var datos = db.Gastos
                .Where(g => g.Fecha >= desde && g.Fecha <= hasta)
                .GroupBy(g => g.TipoGasto.Nombre)
                .Select(g => new { Tipo = g.Key, Total = g.Sum(x => x.Monto) })
                .OrderByDescending(x => x.Total)
                .ToList();

            pieGastosPorTipo.Series = datos
                .Select(x => new PieSeries<decimal>
                {
                    Name = $"{x.Tipo} ({x.Total:C0})",
                    Values = new[] { x.Total },
                    DataLabelsSize = 12,
                    DataLabelsFormatter = point => point.PrimaryValue.ToString("C0")
                })
                .Cast<ISeries>()
                .ToArray();

            pieGastosPorTipo.LegendPosition = LiveChartsCore.Measure.LegendPosition.Right;
        }




    }
}
