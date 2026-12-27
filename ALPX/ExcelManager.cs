using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace ALPX
{
    public static class ExcelManager
    {
        private static Excel.Application excelApp;
        private static Excel.Workbook workbook;
        private static Excel.Worksheet worksheet;

        public static Excel.Application ExcelApp
        {
            get
            {
                if (excelApp == null)
                    InitializeExcelObjects();

                return excelApp;
            }
        }
        public static Excel.Workbook Workbook
        {
            get
            {
                if (workbook == null)
                    InitializeExcelObjects();

                return workbook;
            }
        }
        public static Excel.Worksheet Worksheet
        {
            get
            {
                if (worksheet == null)
                    InitializeExcelObjects();

                return worksheet;
            }
        }

        public static void InitializeExcelObjects()
        {
            if (excelApp != null && workbook != null && worksheet != null)
                return;

            excelApp = new Excel.Application();
            excelApp.Visible = false;

            workbook = excelApp.Workbooks.Add(Type.Missing);
            worksheet = (Excel.Worksheet)workbook.Sheets[1];

            worksheet.Cells[1, 1] = "AÑO";
            worksheet.Cells[1, 2] = "MES";
            worksheet.Cells[1, 3] = "DÍA";
            worksheet.Cells[1, 4] = "NOMBRE EMISOR";
            worksheet.Cells[1, 5] = "SUMA";
            worksheet.Cells[1, 6] = "DCTO. Y CTA. DE PAGO REF";
            worksheet.Cells[1, 7] = "# RANCHO";
            worksheet.Cells[1, 8] = "TIPO DE GASTO";
            worksheet.Cells[1, 9] = "CONCEPTOS";
            worksheet.Cells[1, 10] = "COMBUSTIBLE";
        }

        #region Lógico: Insertar registros Excel
        public static bool InsertarRegistro(int fila, int columna, object[] datos)
        {
            Excel.Range cell = null;
            Excel.Range cells = null;

            try
            {
                if (worksheet == null)
                {
                    MessageBox.Show("No hay una hoja de Excel seleccionada.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return false;
                }

                // Obtener la colección de celdas
                cells = worksheet.Cells as Excel.Range;

                for (int i = 0; i < datos.Length; i++)
                {
                    int columnaActual = columna + i;

                    cell = cells[fila, columnaActual] as Excel.Range;

                    // Aplicar formato de moneda a la columna 5
                    if (columnaActual == 5 && datos[i] != null)
                    {
                        cell.NumberFormat = "$#,##0.00";
                    }

                    // Escribir el dato en su columna correspondiente
                    cell.Value2 = datos[i];

                    Marshal.ReleaseComObject(cell);
                    cell = null;
                }

                return true;
            }
            catch (COMException ex)
            {
                MessageBox.Show(
                    "Error escribiendo en Excel: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }
            finally
            {
                if (cell != null)
                    Marshal.ReleaseComObject(cell);

                if (cells != null)
                    Marshal.ReleaseComObject(cells);
            }
        }
        #endregion

        #region Lógica: Cargar archivo Excel
        public static bool CargarArchivo(string filePath, out int siguienteFila)
        {
            siguienteFila = 2;

            try
            {
                // Liberar la instancia anterior, si existe.
                ReleaseExcelObjects();

                // Crear una nueva instancia de Excel.
                excelApp = new Excel.Application();
                excelApp.Visible = false;

                // Abrir el archivo seleccionado.
                workbook = excelApp.Workbooks.Open(filePath);
                worksheet = (Excel.Worksheet)workbook.Sheets[1];

                // Encontrar la última fila con datos.
                Excel.Range lastCell = worksheet.Cells.SpecialCells(
                    Excel.XlCellType.xlCellTypeLastCell,
                    Type.Missing
                );

                siguienteFila = lastCell.Row + 1;

                Marshal.ReleaseComObject(lastCell);
                lastCell = null;

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar el archivo: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                ReleaseExcelObjects();
                return false;
            }
        }
        #endregion

        #region Lógica: Obtener hoja por nombre
        public static Excel.Worksheet GetSheet(string nombreHoja)
        {
            if (workbook == null)
                InitializeExcelObjects();

            return (Excel.Worksheet)workbook.Worksheets[nombreHoja];
        }
        #endregion

        #region Logica: Guardar/Cerrar Excel
        public static void ReleaseExcelObjects()
        {
            try
            {
                // Cerrar el Workbook sin guardar
                if (workbook != null)
                {
                    workbook.Close(false);
                }
            }
            catch (COMException ex)
            {
                MessageBox.Show("Error cerrando Workbook: " + ex.Message);
            }
            finally
            {
                // Liberar Worksheet
                if (worksheet != null)
                {
                    Marshal.ReleaseComObject(worksheet);
                    worksheet = null;
                }

                // Liberar Workbook
                if (workbook != null)
                {
                    Marshal.ReleaseComObject(workbook);
                    workbook = null;
                }

                // Cerrar Excel
                if (excelApp != null)
                {
                    try
                    {
                        excelApp.Quit();
                    }
                    finally
                    {
                        Marshal.ReleaseComObject(excelApp);
                        excelApp = null;
                    }
                }

                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public static bool GuardarExcel()
        {
            try
            {
                if (excelApp == null || workbook == null)
                {
                    MessageBox.Show(
                        "No hay ningún libro de Excel abierto.",
                        "Advertencia",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return false;
                }

                string desktopPath = Environment.GetFolderPath(
                    Environment.SpecialFolder.Desktop
                );

                string fileName = "programaALPX.xlsx";
                string filePath = System.IO.Path.Combine(desktopPath, fileName);

                // Guardar el archivo en el escritorio
                workbook.SaveAs(
                    filePath,
                    Excel.XlFileFormat.xlOpenXMLWorkbook
                );

                MessageBox.Show(
                    "Archivo guardado con éxito.",
                    "Información",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return true;
            }
            catch (COMException ex)
            {
                MessageBox.Show(
                    "Error guardando el archivo de Excel: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error inesperado: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }
        }
        #endregion 
    }
}