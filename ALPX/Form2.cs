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
    public partial class Form2 : Form
    {
        private Form1 form1;
        private const string NombreHoja = "Hoja2";

        public Form2(Form1 formularioPrincipal)
        {
            InitializeComponent();
            form1 = formularioPrincipal;

            this.MinimumSize = new Size(800, 450);
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            Color bg_color = ColorTranslator.FromHtml("#050505");
            this.BackColor = bg_color;

            this.Opacity = 0.95;

            Excel.Worksheet hoja2 = ExcelManager.GetSheet("Hoja2");
        }
    }
}
