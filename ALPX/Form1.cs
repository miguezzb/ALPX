using Microsoft.Office.Interop.Excel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ALPX.ExcelManager;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Excel = Microsoft.Office.Interop.Excel;

namespace ALPX
{
    public partial class Form1 : Form
    {
        private Form2 form2;
        private const string NombreHoja = "Hoja1";

        [DllImport("user32.dll")]

        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out int lpdwProcessId);

        public static int fila = 2;
        public static int columna = 1;
        private bool hayCambios = false;

        private static readonly string DocsDirectory =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "docs");

        private static readonly string FilePathCmbEmisor =
            Path.Combine(DocsDirectory, "CmbEmisor.txt");

        private static readonly string FilePathCmbGasto =
            Path.Combine(DocsDirectory, "CmbGasto.txt");

        private static readonly string FilePathCmbConce =
            Path.Combine(DocsDirectory, "CmbConce.txt");

        private static readonly string FilePathCmbRancho =
            Path.Combine(DocsDirectory, "CmbRancho.txt");

        public Form1()
        {
            InitializeComponent();
            CmbEmisorLoadItems();
            CmbGastoLoadItems();
            CmbConceLoadItems();
            TextChangedElements();
            this.Activated += Form1_Activated;
            this.Deactivate += Form1_Deactivate;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Color bg_color = ColorTranslator.FromHtml("#050505");
            this.BackColor = bg_color;

            this.Opacity = 0.95;

            // Crear directorio si no existe
            Directory.CreateDirectory(DocsDirectory);

            // Autocompletado de los ComboBoxes
            CmbEmisor.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            CmbEmisor.AutoCompleteSource = AutoCompleteSource.ListItems;
            CmbEmisor.DropDownStyle = ComboBoxStyle.DropDown;

            CmbRancho.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            CmbRancho.AutoCompleteSource = AutoCompleteSource.ListItems;
            CmbRancho.DropDownStyle = ComboBoxStyle.DropDown;

            CmbGasto.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            CmbGasto.AutoCompleteSource = AutoCompleteSource.ListItems;
            CmbGasto.DropDownStyle = ComboBoxStyle.DropDown;

            CmbConce.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            CmbConce.AutoCompleteSource = AutoCompleteSource.ListItems;
            CmbConce.DropDownStyle = ComboBoxStyle.DropDown;

            // Cargar elementos desde los TXT
            CmbEmisorLoadItems();
            CmbRanchoLoadItems();
            CmbGastoLoadItems();
            CmbConceLoadItems();

            // Inicializar Excel
            ExcelManager.InitializeExcelObjects();            

            // ToolTips
            toolTip1.SetToolTip(BtnGuardar, "Guarda el registro actual en Excel");
            toolTip2.SetToolTip(BtnLimpia, "Limpia todos los campos");
            toolTip3.SetToolTip(BtnVerDatos, "Ver registros guardados");
            toolTip4.SetToolTip(BtnCargaArchivo, "Carga un Excel para seguir capturando");
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (hayCambios)
            {
                DialogResult result = MessageBox.Show(
                    "Hay cambios no guardados. ¿Deseas guardar antes de salir?",
                    "Guardar cambios",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }

                if (result == DialogResult.Yes)
                {
                    bool guardado = ExcelManager.GuardarExcel();

                    if (!guardado)
                    {
                        e.Cancel = true;
                        return;
                    }
                }

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                    return;
                }
            }

            ChecarCamposVacios();

            // Cerrar y liberar Excel
            ExcelManager.ReleaseExcelObjects();
        }

        #region [ COMBOBOX ]
        private void CmbEmisorLoadItems()
        {
            CmbEmisor.Items.Clear();
            if (File.Exists(FilePathCmbEmisor))
            {
                var items = File.ReadAllLines(FilePathCmbEmisor);
                CmbEmisor.Items.AddRange(items);
            }
        }
        private void CmbGastoLoadItems()
        {
            CmbGasto.Items.Clear();
            if (File.Exists(FilePathCmbGasto))
            {
                var items = File.ReadAllLines(FilePathCmbGasto);
                CmbGasto.Items.AddRange(items);
            }
        }
        private void CmbConceLoadItems()
        {
            CmbConce.Items.Clear();
            if (File.Exists(FilePathCmbConce))
            {
                var items = File.ReadAllLines(FilePathCmbConce);
                CmbConce.Items.AddRange(items);
            }
        }
        private void CmbRanchoLoadItems()
        {
            CmbRancho.Items.Clear();
            if (File.Exists(FilePathCmbRancho))
            {
                var items = File.ReadAllLines(FilePathCmbRancho);
                CmbRancho.Items.AddRange(items);
            }
        }

        private void BtnMasEmisor_Click(object sender, EventArgs e)
        {
            var newItem = CmbEmisor.Text.Trim();
            if (!string.IsNullOrEmpty(newItem) && !CmbEmisor.Items.Contains(newItem))
            {
                CmbEmisor.Items.Add(newItem);
                SaveItemsCmbEmisor();
            }
        }
        private void BtnMasGasto_Click(object sender, EventArgs e)
        {
            var newItem2 = CmbGasto.Text.Trim();
            if (!string.IsNullOrEmpty(newItem2) && !CmbGasto.Items.Contains(newItem2))
            {
                CmbGasto.Items.Add(newItem2);
                SaveItemsCmbGasto();
            }
        }
        private void BtnMasConce_Click(object sender, EventArgs e)
        {
            var newItem3 = CmbConce.Text.Trim();
            if (!string.IsNullOrEmpty(newItem3) && !CmbConce.Items.Contains(newItem3))
            {
                CmbConce.Items.Add(newItem3);
                SaveItemsCmbConce();
            }
        }
        private void BtnMasRancho_Click(object sender, EventArgs e)
        {
            var newItem4 = CmbRancho.Text.Trim();
            if (!string.IsNullOrEmpty(newItem4) && !CmbRancho.Items.Contains(newItem4))
            {
                CmbRancho.Items.Add(newItem4);
                SaveItemsCmbRancho();
            }
        }
        private void SaveItemsCmbEmisor()
        {
            var items = CmbEmisor.Items.Cast<string>().ToArray();
            File.WriteAllLines(FilePathCmbEmisor, items);
        }
        private void SaveItemsCmbGasto()
        {
            var items2 = CmbGasto.Items.Cast<string>().ToArray();
            File.WriteAllLines(FilePathCmbGasto, items2);
        }
        private void SaveItemsCmbConce()
        {
            var items3 = CmbConce.Items.Cast<string>().ToArray();
            File.WriteAllLines(FilePathCmbConce, items3);
        }
        private void SaveItemsCmbRancho()
        {
            var items = CmbRancho.Items.Cast<string>().ToArray();
            File.WriteAllLines(FilePathCmbRancho, items);
        }
        private void BtnMenEmisor_Click(object sender, EventArgs e)
        {
            var selectedItem = CmbEmisor.SelectedItem;
            if (selectedItem != null)
            {
                CmbEmisor.Items.Remove(selectedItem);
                SaveItemsCmbEmisor();
            }
        }
        private void BtnMenGasto_Click(object sender, EventArgs e)
        {
            var selectedItem2 = CmbGasto.SelectedItem;
            if (selectedItem2 != null)
            {
                CmbGasto.Items.Remove(selectedItem2);
                CmbGasto.Text = "";
                SaveItemsCmbGasto();
            }
        }
        private void BtnMenConce_Click(object sender, EventArgs e)
        {
            var selectedItem3 = CmbConce.SelectedItem;
            if (selectedItem3 != null)
            {
                CmbConce.Items.Remove(selectedItem3);
                CmbConce.Text = "";
                SaveItemsCmbConce();
            }
        }
        private void BtnMenosRancho_Click(object sender, EventArgs e)
        {
            var selectedItem4 = CmbRancho.SelectedItem;
            if (selectedItem4 != null)
            {
                CmbRancho.Items.Remove(selectedItem4);
                CmbRancho.Text = "";
                SaveItemsCmbRancho();
            }
        }
        #endregion

        #region Lógica: Guardar/Nuevo
        private void TxtSuma_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verificar si el carácter no es un número (dígitos del 0 al 9) ni la tecla de retroceso
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                // Si no es un número o tecla de retroceso, cancelar el evento para bloquear la entrada
                e.Handled = true;
            }
        }
        private void TxtDocto_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verificar si el carácter no es un número (dígitos del 0 al 9) ni la tecla de retroceso
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                // Si no es un número o tecla de retroceso, cancelar el evento para bloquear la entrada
                e.Handled = true;
            }
        }
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            // Obtener fecha
            DateTime selectedDate = dateTimePicker1.Value;

            int year = selectedDate.Year;
            int month = selectedDate.Month;
            int day = selectedDate.Day;

            // Obtener valores de ComboBox
            string CmbEmisorText = CmbEmisor.SelectedItem != null
                ? CmbEmisor.SelectedItem.ToString()
                : CmbEmisor.Text;

            string CmbRanchoText = CmbRancho.SelectedItem != null
                ? CmbRancho.SelectedItem.ToString()
                : CmbRancho.Text;

            string CmbGastoText = CmbGasto.SelectedItem != null
                ? CmbGasto.SelectedItem.ToString()
                : CmbGasto.Text;

            string CmbConceText = CmbConce.SelectedItem != null
                ? CmbConce.SelectedItem.ToString()
                : CmbConce.Text;

            // Validar importe
            decimal? sumaValue = null;

            if (!string.IsNullOrWhiteSpace(TxtSuma.Text))
            {
                decimal suma;

                if (!decimal.TryParse(
                    TxtSuma.Text,
                    NumberStyles.Number,
                    new CultureInfo("es-ES"),
                    out suma))
                {
                    MessageBox.Show(
                        "Por favor, introduce un importe válido.",
                        "Error de formato",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    return;
                }

                sumaValue = suma;
            }

            // Validar número de documento
            int? documento = null;

            if (!string.IsNullOrWhiteSpace(TxtDocto.Text))
            {
                int numeroDocumento;

                if (!int.TryParse(TxtDocto.Text, out numeroDocumento))
                {
                    MessageBox.Show(
                        "Introduce un número de documento válido.",
                        "Error de formato",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    return;
                }

                documento = numeroDocumento;
            }

            // Crear arreglo con los datos
            object[] datos_array = new object[]
            {
                year,
                month,
                day,
                CmbEmisorText,
                sumaValue,
                documento,
                CmbRanchoText,
                CmbGastoText,
                CmbConceText,
                TxtCombustible.Text
            };

            // Comprobar que exista al menos un dato
            bool hayDatos = false;

            foreach (object dato in datos_array)
            {
                if (!string.IsNullOrWhiteSpace(dato?.ToString()))
                {
                    hayDatos = true;
                    break;
                }
            }

            if (!hayDatos)
            {
                MessageBox.Show(
                    "Por favor, ingresa algún dato.",
                    "Cajas vacías",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Insertar registro mediante ExcelManager
            bool insertado = ExcelManager.InsertarRegistro(
                NombreHoja,
                fila,
                1,
                datos_array
            );

            if (!insertado)
            {
                return;
            }

            // Actualizar estado del programa
            hayCambios = true;

            // Limpiar formulario
            LimpiarTodo();

            // Preparar siguiente fila
            fila++;
            columna = 1;
        }
        #endregion

        #region Lógica: Checar campos vacíos
        private void ChecarCamposVacios() 
        {
            if (CmbEmisor.SelectedIndex != -1)
                hayCambios = true;
            if (TxtSuma.Text != "")
                hayCambios = true;
            if (TxtDocto.Text != "")
                hayCambios = true;
            if (CmbRancho.SelectedIndex != -1)
                hayCambios = true;
            if (CmbGasto.SelectedIndex != -1)
                hayCambios = true;
            if (CmbConce.SelectedIndex != -1)
                hayCambios = true;
            if (TxtCombustible.Text != "")
                hayCambios = true;
        }
        #endregion

        #region [ BTN LIMPIAR ]
        private void BtnLimpia_Click(object sender, EventArgs e)
        {
            LimpiarTodo();
        }

        private void LimpiarComboBox(System.Windows.Forms.ComboBox comboBox)
        {
            comboBox.SelectedIndex = -1;
            comboBox.Text = "";
        }

        private void LimpiarTodo()
        {
            dateTimePicker1.Value = DateTime.Now;

            LimpiarComboBox(CmbEmisor);
            LimpiarComboBox(CmbRancho);
            LimpiarComboBox(CmbGasto);
            LimpiarComboBox(CmbConce);

            TxtSuma.Clear();
            TxtDocto.Clear();
            TxtCombustible.Clear();
        }
        #endregion

        #region [ BTN VER DATOS ]
        private void BtnVerDatos_Click(object sender, EventArgs e)
        {
            ExcelManager.ExcelApp.Visible = true;
            BtnVerDatos.Visible = false;
            BtnOcultarDatos.Visible = true;
        }
        private void BtnCargaArchivo_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Excel Files|*.xls;*.xlsx;*.xlsm";
            openFileDialog.Title = "Seleccionar archivo de Excel";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                int siguienteFila;

                bool cargado = ExcelManager.CargarArchivo(
                    openFileDialog.FileName,
                    out siguienteFila
                );

                if (!cargado)
                    return;

                fila = siguienteFila;
                columna = 1;

                MessageBox.Show(
                    "Archivo cargado exitosamente.",
                    "Información",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
        #endregion

        #region [ BTN'S NAVEGACIÓN ]
        private void BtnForm2_Click(object sender, EventArgs e)
        {
            if (form2 == null || form2.IsDisposed)
            {
                form2 = new Form2(this);
            }

            form2.Show();
            this.Hide();
        }
        private void BtnOcultarDatos_Click(object sender, EventArgs e)
        {
            ExcelManager.ExcelApp.Visible = false;
            BtnOcultarDatos.Visible = false;
            BtnVerDatos.Visible = true;
        }
        #endregion

        #region UI: Animaciones
        private void Form1_Activated(object sender, EventArgs e)
        {
            // Cuando el Form1 está activo
            BtnForm1.BackColor = ColorTranslator.FromHtml("#9389d2"); // Elige el color que quieras
            BtnForm1.Enabled = false;
        }
        private void Form1_Deactivate(object sender, EventArgs e)
        {
            // Cuando Form1 pierde el foco (por ejemplo, otro formulario o ventana externa)
            BtnForm1.BackColor = Color.Transparent;  // Color por defecto o el que prefieras
            BtnForm1.Enabled = true;
        }

        private void BtnMasEmisor_MouseEnter(object sender, EventArgs e)
        {
            BtnMasEmisor.BackColor = ColorTranslator.FromHtml("#cef17b");
            BtnMasEmisor.ForeColor = Color.Black;
        }
        private void BtnMasEmisor_MouseLeave(object sender, EventArgs e)
        {
            BtnMasEmisor.FlatStyle = FlatStyle.Flat;
            BtnMasEmisor.FlatAppearance.BorderSize = 0;
            BtnMasEmisor.BackColor = Color.Transparent;
            BtnMasEmisor.ForeColor = Color.White;
        }
        private void BtnMenEmisor_MouseEnter(object sender, EventArgs e)
        {
            BtnMenEmisor.BackColor = ColorTranslator.FromHtml("#e61421");
        }
        private void BtnMenEmisor_MouseLeave(object sender, EventArgs e)
        {
            BtnMenEmisor.FlatStyle = FlatStyle.Flat;
            BtnMenEmisor.FlatAppearance.BorderSize = 0;
            BtnMenEmisor.BackColor = Color.Transparent;
        }
        private void BtnMasRancho_MouseEnter(object sender, EventArgs e)
        {
            BtnMasRancho.BackColor = ColorTranslator.FromHtml("#cef17b");
            BtnMasRancho.ForeColor = Color.Black;
        }
        private void BtnMasRancho_MouseLeave(object sender, EventArgs e)
        {
            BtnMasRancho.FlatStyle = FlatStyle.Flat;
            BtnMasRancho.FlatAppearance.BorderSize = 0;
            BtnMasRancho.BackColor = Color.Transparent;
            BtnMasRancho.ForeColor = Color.White;
        }
        private void BtnMenosRancho_MouseEnter(object sender, EventArgs e)
        {
            BtnMenosRancho.BackColor = ColorTranslator.FromHtml("#e61421");
        }
        private void BtnMenosRancho_MouseLeave(object sender, EventArgs e)
        {
            BtnMenosRancho.FlatStyle = FlatStyle.Flat;
            BtnMenosRancho.FlatAppearance.BorderSize = 0;
            BtnMenosRancho.BackColor = Color.Transparent;
        }
        private void BtnMasGasto_MouseEnter(object sender, EventArgs e)
        {
            BtnMasGasto.BackColor = ColorTranslator.FromHtml("#cef17b");
            BtnMasGasto.ForeColor = Color.Black;
        }
        private void BtnMasGasto_MouseLeave(object sender, EventArgs e)
        {
            BtnMasGasto.FlatStyle = FlatStyle.Flat;
            BtnMasGasto.FlatAppearance.BorderSize = 0;
            BtnMasGasto.BackColor = Color.Transparent;
            BtnMasGasto.ForeColor = Color.White;
        }
        private void BtnMenGasto_MouseEnter(object sender, EventArgs e)
        {
            BtnMenGasto.BackColor = ColorTranslator.FromHtml("#e61421");
        }
        private void BtnMenGasto_MouseLeave(object sender, EventArgs e)
        {
            BtnMenGasto.FlatStyle = FlatStyle.Flat;
            BtnMenGasto.FlatAppearance.BorderSize = 0;
            BtnMenGasto.BackColor = Color.Transparent;
        }
        private void BtnMasConce_MouseEnter(object sender, EventArgs e)
        {
            BtnMasConce.BackColor = ColorTranslator.FromHtml("#cef17b");
            BtnMasConce.ForeColor = Color.Black;
        }
        private void BtnMasConce_MouseLeave(object sender, EventArgs e)
        {
            BtnMasConce.FlatStyle = FlatStyle.Flat;
            BtnMasConce.FlatAppearance.BorderSize = 0;
            BtnMasConce.BackColor = Color.Transparent;
            BtnMasConce.ForeColor = Color.White;
        }
        private void BtnMenConce_MouseEnter(object sender, EventArgs e)
        {
            BtnMenConce.BackColor = ColorTranslator.FromHtml("#e61421");
        }
        private void BtnMenConce_MouseLeave(object sender, EventArgs e)
        {
            BtnMenConce.FlatStyle = FlatStyle.Flat;
            BtnMenConce.FlatAppearance.BorderSize = 0;
            BtnMenConce.BackColor = Color.Transparent;
        }

        private void BtnGuardar_MouseEnter(object sender, EventArgs e)
        {
            BtnGuardar.BackColor = ColorTranslator.FromHtml("#000000");
        }
        private void BtnGuardar_MouseLeave(object sender, EventArgs e)
        {
            BtnGuardar.BackColor = Color.Transparent;
        }
        private void BtnLimpia_MouseEnter(object sender, EventArgs e)
        {
            BtnLimpia.BackColor = ColorTranslator.FromHtml("#000000");
        }
        private void BtnLimpia_MouseLeave(object sender, EventArgs e)
        {
            BtnLimpia.BackColor = Color.Transparent;
        }
        private void BtnVerDatos_MouseEnter(object sender, EventArgs e)
        {
            BtnVerDatos.BackColor = ColorTranslator.FromHtml("#000000");
        }
        private void BtnVerDatos_MouseLeave(object sender, EventArgs e)
        {
            BtnVerDatos.BackColor = Color.Transparent;
        }
        private void BtnCargaArchivo_MouseEnter(object sender, EventArgs e)
        {
            BtnCargaArchivo.BackColor = ColorTranslator.FromHtml("#000000");
        }
        private void BtnCargaArchivo_MouseLeave(object sender, EventArgs e)
        {
            BtnCargaArchivo.BackColor = Color.Transparent;
        }
        #endregion

        #region  / TEXTCHANGED /
        private void CambiosRealizados_Event(object sender, EventArgs e)
        {
            hayCambios = true;
        }
        private void TextChangedElements()
        {
            // Asignamos los eventos a las cajas de texto
            TxtSuma.TextChanged += new EventHandler(CambiosRealizados_Event);
            CmbEmisor.SelectedIndexChanged += new EventHandler(CambiosRealizados_Event);
            CmbRancho.SelectedIndexChanged += new EventHandler(CambiosRealizados_Event);

            // Asignamos el evento click a los botones
            BtnGuardar.Click += new EventHandler(CambiosRealizados_Event);
            BtnVerDatos.Click += new EventHandler(CambiosRealizados_Event);
            BtnCargaArchivo.Click += new EventHandler(CambiosRealizados_Event);
        }
        #endregion
    }
}