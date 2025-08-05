# Sistema de Gestión de Ventas y Gastos

 

## Descripción

Aplicación de escritorio WinForms desarrollada en C# y Entity Framework Core para gestionar:

* **Ventas**: registro y filtrado de ventas.
* **Productos**: alta, edición y stock de productos.
* **Gastos**: registro de gastos por tipo.
* **Reportes Gráficos**: análisis visual de datos (ventas diarias, comparativa ingresos/gastos, ranking de productos y distribución de gastos por tipo).

Ideal para comercios que necesitan un sistema ligero, con base de datos SQL Server y gráficos interactivos implementados con LiveCharts2.

## Características principales

1. **Módulo de Ventas**

   * Crear nueva venta.
   * Historial y filtros por fecha.
2. **Módulo de Productos**

   * Agregar, editar y eliminar productos.
   * Gestión de stock (inicial se carga en 1, futura funcionalidad de ajuste automático).
3. **Módulo de Gastos**

   * Registrar gastos con fecha, monto y tipo.
   * Catálogo de tipos de gastos.
4. **Reportes Gráficos**

   * Ventas por día/mes (gráfico de columnas).
   * Ingresos vs Gastos (gráfico comparativo de columnas).
   * Ranking de productos más vendidos (PieChart).
   * Distribución de gastos por tipo (PieChart).

## Tecnologías y librerías

* **.NET 6+** (o .NET Framework compatible)
* **WinForms**
* **Entity Framework Core** (Code First + migraciones)
* **SQL Server**
* **LiveChartsCore.SkiaSharpView\.WinForms** para gráficos.

## Prerrequisitos

1. **Visual Studio 2022+** con carga de trabajo de `.NET desktop development`.
2. **SQL Server** (Express o instancia accesible).
3. **.NET 6 Runtime** (si usas publicación framework-dependent).

## Configuración inicial

1. Clona el repositorio:

   ```bash
   git clone https://github.com/FranBover/SistemaGestion.git
   cd SistemaGestion
   ```
2. Ajusta la cadena de conexión en `App.config` / `InitFront.exe.config`:

   ```xml
   <connectionStrings>
     <add name="DefaultConnection"
          connectionString="Server=TU_SERVIDOR;Database=SistemaGestion;Trusted_Connection=True;"
          providerName="Microsoft.EntityFrameworkCore.SqlServer" />
   </connectionStrings>
   ```
3. Aplica las migraciones en tu SQL Server:

   ```powershell
   Update-Database
   ```

   o bien, ejecuta el script `migraciones.sql` que encontrarás en la carpeta raíz.

## Compilar y ejecutar

1. Abre la solución `AppCarripollo.sln` en Visual Studio.
2. Selecciona el proyecto `InitFront` como inicio.
3. Presiona **F5** o **Debug → Start** para compilar y ejecutar.

## Publicación

Para generar un único ejecutable:

1. Clic derecho en `InitFront` → **Publish…**
2. Elige **Folder** y configura:

   * Deployment mode: *Self-contained* o *Framework-dependent*.
   * Opción **Produce single file**.
3. Haz **Publish** y obtendrás `InitFront.exe` en la carpeta seleccionada.

## Contribuciones

1. Haz un *fork* del proyecto.
2. Crea una rama (`git checkout -b feature/nueva-funcionalidad`).
3. Haz tus cambios y haz commit (`git commit -m "Añadir X feature"`).
4. Haz push a tu rama (`git push origin feature/nueva-funcionalidad`).
5. Abre un *Pull Request*.

## Autor

**Francisco Bover** — [francisbover3@gmail.com](mailto:francisbover3@gmail.com)

## Licencia

Este proyecto está bajo la licencia [MIT](LICENSE).
