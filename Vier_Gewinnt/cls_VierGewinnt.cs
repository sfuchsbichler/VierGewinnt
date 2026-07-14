using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Windows.Forms;

namespace Vier_Gewinnt
{
    class cls_VierGewinnt
    { 
        Rectangle[,] Spielfeld = new Rectangle[7, 6];
        public Rectangle Zeiger;
        int[] hoehe = { 5, 5, 5, 5, 5, 5, 5 };
        int m_X = 0;
        int m_Y = 0;
        Color ZeigerFarbe;
        Color[,] SpielfeldFarbe = new Color[7,6];
        Brush Farbe;
        const int RASTER = 50;
        bool RotBeginnt = true;

        public int PunkteRot
        {
            get;
            set;
        }
        public int PunkteGelb
        {
            get;
            set;
        }
        public bool Unentschieden
        {
            get;
            set;
        }

        public bool Rot
        {
            get;
            private set;
        } = true;

        public cls_VierGewinnt()
        {
            for (int X = 0; X < 7; X++)
            {
                for (int Y = 0; Y < 6; Y++)
                {
                    Spielfeld[X, Y].Location = new System.Drawing.Point((X + 1) * RASTER, (Y + 3) * RASTER);
                    Spielfeld[X, Y].Size = new System.Drawing.Size(RASTER, RASTER);
                    SpielfeldFarbe[X, Y] = Color.WhiteSmoke;
                }
            }
            Zeiger.Location = new Point(RASTER * 4, RASTER + 40);
            Zeiger.Size = new Size(RASTER, RASTER);
            ZeigerFarbe = Color.Red;
        }

        public void Zeichne(Graphics graphics)
        {
            for (int X = 0; X < 7; X++)
            {
                for (int Y = 0; Y < 6; Y++)
                {
                    Farbe = new SolidBrush(SpielfeldFarbe[X, Y]);
                    graphics.FillEllipse(Farbe, Spielfeld[X, Y]);
                }
            }
            Farbe = new SolidBrush(ZeigerFarbe);
            graphics.FillEllipse(Farbe, Zeiger);
        }

        public void Fall()
        {
            m_X = Zeiger.Location.X / RASTER - 1;
            m_Y = hoehe[m_X]--;
            if (m_Y >= 0)
            {
                Rot = Rot ? false : true;
                ZeigerFarbe = Rot ? Color.Red : Color.Gold;
                SpielfeldFarbe[m_X, m_Y] = Rot ? Color.Gold : Color.Red;
            }
        }

        public bool Gewonnen()
        {
            if (m_Y >= 0)
            {
                for (int x = 0; x <= 3; x++)
                {
                    if (inReihe(x, m_Y, x + 1, m_Y, x + 2, m_Y, x + 3, m_Y))
                        return true;
                }
                for (int y = 0; y <= 2; y++)
                {
                    if (inReihe(m_X, y, m_X, y + 1, m_X, y + 2, m_X, y + 3))
                        return true;
                }
                for (int x = 0; x <= 3; x++)
                {
                    for (int y = 0; y <= 2; y++)
                    {
                        if (inReihe(x, y, x + 1, y + 1, x + 2, y + 2, x + 3, y + 3))
                            return true;
                    }
                }
                for (int x = 0; x <= 3; x++)
                {
                    for (int y = 5; y >= 3; y--)
                    {
                        if (inReihe(x, y, x + 1, y - 1, x + 2, y - 2, x + 3, y - 3))
                            return true;
                    }
                }
            }
            if (hoehe[0] < 0 &&
                hoehe[1] < 0 &&
                hoehe[2] < 0 &&
                hoehe[3] < 0 &&
                hoehe[4] < 0 &&
                hoehe[5] < 0 &&
                hoehe[6] < 0)
                Unentschieden = true;
            return false;
        }

        public bool inReihe(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4)
        {
            if (SpielfeldFarbe[x1, y1] == SpielfeldFarbe[x2, y2] &&
                SpielfeldFarbe[x1, y1] == SpielfeldFarbe[x3, y3] &&
                SpielfeldFarbe[x1, y1] == SpielfeldFarbe[x4, y4] &&
                SpielfeldFarbe[x1, y1] != Color.WhiteSmoke)
                return true;
            return false;
        }

        public void NeuesSpiel()
        {
            for (int X = 0; X < 7; X++)
            {
                hoehe[X] = 5;
                for (int Y = 0; Y < 6; Y++)
                {
                    SpielfeldFarbe[X, Y] = Color.WhiteSmoke;
                }
            }
            Zeiger.Location = new Point(RASTER * 4, RASTER + 40);
            RotBeginnt = RotBeginnt ? false : true;
            Rot = RotBeginnt ? true : false;
            ZeigerFarbe = RotBeginnt ? Color.Red : Color.Gold;
            Unentschieden = false;

        }
    }
}
