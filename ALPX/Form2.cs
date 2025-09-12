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
    public partial class Form2 : Form
    {
        private readonly Dictionary<string, UserControl> pages = new Dictionary<string, UserControl>();
        private UserControl current = null;

        public Form2()
        {
            InitializeComponent();
            this.MinimumSize = new Size(800, 450);

            PreloadPages();
            this.panelContainer.Resize += PanelContainer_Resize;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            Color bg_color = ColorTranslator.FromHtml("#050505");
            this.BackColor = bg_color;

            this.Opacity = 0.85;
        }

        private void PreloadPages()
        {
            // Crear instancias
            var home = new PageForm1();
            var settings = new PageSettings();

            // Configurarlas y añadirlas
            RegisterPage("home", home);
            RegisterPage("settings", settings);

            // Mostrar la primera
            ShowPageImmediate("home");
        }

        private void RegisterPage(string key, UserControl page)
        {
            page.Visible = false;
            page.Dock = DockStyle.None; // NO usar Dock.Fill si vas a animar posiciones
            page.Bounds = panelContainer.ClientRectangle;
            page.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelContainer.Controls.Add(page);
            pages[key] = page;

            // Suscribimos a eventos de navegación si el page los tiene
            if (page is INavigable nav)
                nav.RequestNavigate += (target) => _ = SwitchToAsync(target);
        }

        private void PanelContainer_Resize(object sender, EventArgs e)
        {
            // Ajustar todas las páginas al nuevo tamaño
            foreach (var pg in pages.Values)
            {
                var left = (pg == current) ? 0 : panelContainer.ClientSize.Width;
                pg.Bounds = new Rectangle(left, 0, panelContainer.ClientSize.Width, panelContainer.ClientSize.Height);
            }
        }

        // Mostrar sin animación (al inicio)
        private void ShowPageImmediate(string key)
        {
            if (!pages.ContainsKey(key)) return;
            current = pages[key];
            current.Bounds = panelContainer.ClientRectangle;
            current.Visible = true;
            current.BringToFront();
        }

        // Método público para cambiar de pantalla con animación tipo slide
        public async Task SwitchToAsync(string key)
        {
            if (!pages.ContainsKey(key)) return;
            var target = pages[key];
            if (current == target) return;

            // Posicionar target a la derecha fuera de pantalla
            target.Visible = true;
            target.Bounds = new Rectangle(panelContainer.ClientSize.Width, 0, panelContainer.ClientSize.Width, panelContainer.ClientSize.Height);
            target.BringToFront();

            if (current == null)
            {
                current = target;
                target.Bounds = panelContainer.ClientRectangle;
                return;
            }

            // Animación: deslizar target desde la derecha y sacar current hacia la izquierda
            int width = panelContainer.ClientSize.Width;
            int step = Math.Max(10, width / 20);

            while (target.Left > 0)
            {
                int tLeft = Math.Max(0, target.Left - step);
                int cLeft = current.Left - step;

                target.Left = tLeft;
                current.Left = cLeft;

                await Task.Delay(12); // UI-friendly
                                      // Nota: cuanto menor el Delay, más fluida; pero más CPU
            }

            // Ajustes finales
            target.Bounds = panelContainer.ClientRectangle;
            current.Visible = false;
            // (opcional) reset current.Left por si acaso
            current.Left = panelContainer.ClientSize.Width;
            current = target;
        }
    }
}
