using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ALPX
{
    public partial class PageForm1 : UserControl, INavigable
    {
        public PageForm1()
        {
            InitializeComponent();
            this.DoubleBuffered = true; // reduce flicker
        }

        public event Action<string> RequestNavigate;

        private void btnIrAForm2_Click(object sender, EventArgs e)
        {
            RequestNavigate?.Invoke("settings");
        }
    }
}
