using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Media3D;

namespace MonuCare_Aplicatia
{
    public class MarginiPanel : Panel
    {
        public int CornerRadius { get; set; } = 20; // Setează raza colțurilor

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = new GraphicsPath())
            {
                int arcSize = CornerRadius * 2;
                path.AddArc(0, 0, arcSize, arcSize, 180, 90); // Stânga sus
                path.AddArc(Width - arcSize, 0, arcSize, arcSize, 270, 90); // Dreapta sus
                path.AddArc(Width - arcSize, Height - arcSize, arcSize, arcSize, 0, 90); // Dreapta jos
                path.AddArc(0, Height - arcSize, arcSize, arcSize, 90, 90); // Stânga jos
                path.CloseFigure();

                this.Region = new Region(path);
                g.FillPath(new SolidBrush(this.BackColor), path);
            }
        }
    }
}
