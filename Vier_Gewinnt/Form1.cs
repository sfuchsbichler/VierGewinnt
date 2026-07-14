using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace Vier_Gewinnt
{
    public partial class frm_Vier_Gewinnt : Form
    {
        cls_VierGewinnt m_VierGewinnt;
        const int breite = 50;
        public frm_Vier_Gewinnt()
        {
            InitializeComponent();
            m_VierGewinnt = new cls_VierGewinnt();
        }

        private void frm_Vier_Gewinnt_KeyDown(object sender, KeyEventArgs e)
        {
            if (m_VierGewinnt.Gewonnen() == false && m_VierGewinnt.Unentschieden == false)
            {
                switch (e.KeyCode)
                {
                    case Keys.Left:
                        if (m_VierGewinnt.Zeiger.Location.X > 50)
                        {
                            m_VierGewinnt.Zeiger.Location = new Point(m_VierGewinnt.Zeiger.Location.X - 50, m_VierGewinnt.Zeiger.Location.Y);
                        }
                        break;
                    case Keys.A:
                        if (m_VierGewinnt.Zeiger.Location.X > 50)
                        {
                            m_VierGewinnt.Zeiger.Location = new Point(m_VierGewinnt.Zeiger.Location.X - 50, m_VierGewinnt.Zeiger.Location.Y);
                        }
                        break;
                    case Keys.Right:
                        if (m_VierGewinnt.Zeiger.Location.X < 350)
                        {
                            m_VierGewinnt.Zeiger.Location = new Point(m_VierGewinnt.Zeiger.Location.X + 50, m_VierGewinnt.Zeiger.Location.Y);
                        }
                        break;
                    case Keys.D:
                        if (m_VierGewinnt.Zeiger.Location.X < 350)
                        {
                            m_VierGewinnt.Zeiger.Location = new Point(m_VierGewinnt.Zeiger.Location.X + 50, m_VierGewinnt.Zeiger.Location.Y);
                        }
                        break;
                    case Keys.Space:
                        tmr_Fall.Start();
                        break;
                }
                
            }
            else if (m_VierGewinnt.Gewonnen() == true && e.KeyCode == Keys.R || m_VierGewinnt.Unentschieden == true && e.KeyCode == Keys.R)
            {
                m_VierGewinnt.NeuesSpiel();
                lbl_Text.Text = "";
            }
            this.Invalidate();
        }
        private void tmr_Fall_Tick(object sender, EventArgs e)
        {
            m_VierGewinnt.Fall();
            tmr_Fall.Stop();
            this.Invalidate();
            if (m_VierGewinnt.Gewonnen() == true)
            {
                MessageBox.Show(m_VierGewinnt.Rot ? "Gelb hat gewonnen" : "Rot hat gewonnen");
                if (m_VierGewinnt.Rot == true)
                    m_VierGewinnt.PunkteGelb += 1;
                else
                    m_VierGewinnt.PunkteRot += 1;
                lbl_PunkteGelb.Text = "Gelb: " + m_VierGewinnt.PunkteGelb;
                lbl_PunkteRot.Text = "Rot: " + m_VierGewinnt.PunkteRot;
                lbl_Text.Text = "Drücke R um ein neues Spiel zu starten";
            }

            if (m_VierGewinnt.Unentschieden == true)
            {
                MessageBox.Show("Unentschieden");
                lbl_Text.Text = "Drücke R um ein neues Spiel zu starten";
            }
        } 

        private void frm_Vier_Gewinnt_Paint(object sender, PaintEventArgs e)
        {
            m_VierGewinnt.Zeichne(e.Graphics);
        }
    }
}
