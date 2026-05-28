using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices; 
using System.Windows.Forms;

namespace piano
{
    public partial class MainForm : Form
    {
        [DllImport("winmm.dll")]
        private static extern long mciSendString(string lpstrCommand, string lpstrReturnString, int uReturnLength, int hwndCallback);

        
        int rcount = 0;

        public MainForm()
        {
            InitializeComponent();
            
            cbguide.Items.Add(" PICK A SONG ");
            cbguide.Items.Add("Twinkle Twinkle Little Star");
            cbguide.Items.Add("Happy Birthday");
            cbguide.Items.Add("Mary Had a Little Lamb");
           cbguide.Items.Add("Row Row Row Your Boat");
    cbguide.Items.Add("Jingle Bells");
    cbguide.Items.Add("Joy to the World");
   
            cbguide.SelectedIndex = 0;
            cbguide.DropDownStyle = ComboBoxStyle.DropDownList;
            cbguide.KeyPress += new KeyPressEventHandler(CbguideKeyPress);
            
            lblguide.AutoSize = false;                      
    lblguide.Width = this.Width - 40;               
    
        }

        
        

        void Panel1MouseClick(object sender, MouseEventArgs e)
        {
            rcount++; 
            string al = "C_Key" + rcount;
            string path = Path.Combine(Application.StartupPath, @"Z_Music_Notes\Music_Notes\C.wav");
            mciSendString("open \"" + path + "\" type waveaudio alias " + al, null, 0, 0);
            mciSendString("play " + al, null, 0, 0);
        }

        void Panel2MouseClick(object sender, MouseEventArgs e)
        {
            rcount++;
            string al = "D_Key" + rcount;
            string path = Path.Combine(Application.StartupPath, @"Z_Music_Notes\Music_Notes\D.wav");
            mciSendString("open \"" + path + "\" type waveaudio alias " + al, null, 0, 0);
         mciSendString("play " + al, null, 0, 0);
        }

        void Panel4MouseClick(object sender, MouseEventArgs e)
        {
            rcount++;
            string al = "E_Key" + rcount;
      string path = Path.Combine(Application.StartupPath, @"Z_Music_Notes\Music_Notes\E.wav");
            mciSendString("open \"" + path + "\" type waveaudio alias " + al, null, 0, 0);
            mciSendString("play " + al, null, 0, 0);
        }

        void Panel3MouseClick(object sender, MouseEventArgs e)
        {
            rcount++;
            string al = "F_Key" + rcount;
            string path = Path.Combine(Application.StartupPath, @"Z_Music_Notes\Music_Notes\F.wav");
         mciSendString("open \"" + path + "\" type waveaudio alias " + al, null, 0, 0);
            mciSendString("play " + al, null, 0, 0);
        }

        void Panel8MouseClick(object sender, MouseEventArgs e)
        {
            rcount++;
            string al = "G_Key" + rcount;
            string path = Path.Combine(Application.StartupPath, @"Z_Music_Notes\Music_Notes\G.wav");
            mciSendString("open \"" + path + "\" type waveaudio alias " + al, null, 0, 0);
            mciSendString("play " + al, null, 0, 0);
        }

        void Panel9MouseClick(object sender, MouseEventArgs e)
        {
            rcount++;
            string al = "A_Key" + rcount;
            string path = Path.Combine(Application.StartupPath, @"Z_Music_Notes\Music_Notes\A.wav");
            mciSendString("open \"" + path + "\" type waveaudio alias " + al, null, 0, 0);
            mciSendString("play " + al, null, 0, 0);
        }

        void Panel11MouseClick(object sender, MouseEventArgs e)
        {
            rcount++;
            string al = "B_Key" + rcount;
            string path = Path.Combine(Application.StartupPath, @"Z_Music_Notes\Music_Notes\B.wav");
            mciSendString("open \"" + path + "\" type waveaudio alias " + al, null, 0, 0);
         mciSendString("play " + al, null, 0, 0);
        }

        void Panel6MouseClick(object sender, MouseEventArgs e)
        {
            rcount++;
            string al = "C1_Key" + rcount;
      string path = Path.Combine(Application.StartupPath, @"Z_Music_Notes\Music_Notes\C1.wav");
            mciSendString("open \"" + path + "\" type waveaudio alias " + al, null, 0, 0);
            mciSendString("play " + al, null, 0, 0);
        }

        void Panel5MouseClick(object sender, MouseEventArgs e)
        {
            rcount++;
            string al = "D1_Key" + rcount;
            string path = Path.Combine(Application.StartupPath, @"Z_Music_Notes\Music_Notes\D1.wav");
         mciSendString("open \"" + path + "\" type waveaudio alias " + al, null, 0, 0);
            mciSendString("play " + al, null, 0, 0);
        }

        void Panel7MouseClick(object sender, MouseEventArgs e)
        {
            rcount++;
            string al = "E1_Key" + rcount;
            string path = Path.Combine(Application.StartupPath, @"Z_Music_Notes\Music_Notes\E1.wav");
            mciSendString("open \"" + path + "\" type waveaudio alias " + al, null, 0, 0);
            mciSendString("play " + al, null, 0, 0);
        }
        
        
        

        // BLackkkkkk
        

        void Panel10MouseClick(object sender, MouseEventArgs e)
        {
            rcount++;
            string al = "Cs_Key" + rcount;
         string path = Path.Combine(Application.StartupPath, @"Z_Music_Notes\Music_Notes\C_s.wav");
            mciSendString("open \"" + path + "\" type waveaudio alias " + al, null, 0, 0);
            mciSendString("play " + al, null, 0, 0);
        }

        void Panel15MouseClick(object sender, MouseEventArgs e)
        {
            rcount++;
            string al = "Ds_Key" + rcount;
            string path = Path.Combine(Application.StartupPath, @"Z_Music_Notes\Music_Notes\D_s.wav");
            mciSendString("open \"" + path + "\" type waveaudio alias " + al, null, 0, 0);
         mciSendString("play " + al, null, 0, 0);
        }

        void Panel17MouseClick(object sender, MouseEventArgs e)
        {
            rcount++;
            string al = "Fs_Key" + rcount;
      string path = Path.Combine(Application.StartupPath, @"Z_Music_Notes\Music_Notes\F_s.wav");
            mciSendString("open \"" + path + "\" type waveaudio alias " + al, null, 0, 0);
            mciSendString("play " + al, null, 0, 0);
        }

        void Panel16MouseClick(object sender, MouseEventArgs e)
        {
            rcount++;
            string al = "Gs_Key" + rcount;
            string path = Path.Combine(Application.StartupPath, @"Z_Music_Notes\Music_Notes\G_s.wav");
         mciSendString("open \"" + path + "\" type waveaudio alias " + al, null, 0, 0);
            mciSendString("play " + al, null, 0, 0);
        }

        void Panel18MouseClick(object sender, MouseEventArgs e)
        {
            rcount++;
            string al = "Bb_Key" + rcount;
            string path = Path.Combine(Application.StartupPath, @"Z_Music_Notes\Music_Notes\Bb.wav");
            mciSendString("open \"" + path + "\" type waveaudio alias " + al, null, 0, 0);
            mciSendString("play " + al, null, 0, 0);
        }

        void Panel20MouseClick(object sender, MouseEventArgs e)
        {
            rcount++;
            string al = "Cs1_Key" + rcount;
         string path = Path.Combine(Application.StartupPath, @"Z_Music_Notes\Music_Notes\C_s1.wav");
            mciSendString("open \"" + path + "\" type waveaudio alias " + al, null, 0, 0);
            mciSendString("play " + al, null, 0, 0);
        }

        void Panel19MouseClick(object sender, MouseEventArgs e)
        {
            rcount++;
            string al = "Ds1_Key" + rcount;
            string path = Path.Combine(Application.StartupPath, @"Z_Music_Notes\Music_Notes\D_s1.wav");
            mciSendString("open \"" + path + "\" type waveaudio alias " + al, null, 0, 0);
         mciSendString("play " + al, null, 0, 0);
        }

       

        void MainFormKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
              //white kisss
                case Keys.A: 
                    Panel1MouseClick(this, null);
                    break;
                case Keys.S: 
                    Panel2MouseClick(this, null);
                    break;
                case Keys.D: 
                    Panel4MouseClick(this, null);
                    break;
                case Keys.F: 
                    Panel3MouseClick(this, null);
                    break;
                case Keys.G: 
                    Panel8MouseClick(this, null);
                    break;
                case Keys.H: 
                    Panel9MouseClick(this, null);
                    break;
                case Keys.J: 
                    Panel11MouseClick(this, null);
                    break;
                case Keys.K: 
                    Panel6MouseClick(this, null);
                    break;
                case Keys.L: 
                    Panel5MouseClick(this, null);
                    break;
                case Keys.OemSemicolon: 
                    Panel7MouseClick(this, null);
                    break;
                
                // black kisss
                case Keys.W:
                    Panel10MouseClick(this, null);
                    break;
                case Keys.E: 
                    Panel15MouseClick(this, null);
                    break;
                case Keys.T: 
                    Panel17MouseClick(this, null);
                    break;
                case Keys.Y: 
                    Panel16MouseClick(this, null); 
                    break;
                case Keys.U:
                    Panel18MouseClick(this, null);
                    break;
                case Keys.I: 
                    Panel20MouseClick(this, null);
                    break;
                case Keys.O:
                    Panel19MouseClick(this, null); 
                    break;
            }
        }
		void ComboBox1SelectedIndexChanged(object sender, EventArgs e)
		{
	         if (cbguide.Text == "Twinkle Twinkle Little Star")
            {
                lblguide.Text = "  A A G G H H G   F F D D S S A   G G F F D D S   G G F F D D S  ";
            }
            else if (cbguide.Text == "Happy Birthday")
            {
                lblguide.Text = "  A A S A F D   A A S A G F   A A K G F D S   ; ; ; K L K";
            }
            else if (cbguide.Text == "Mary Had a Little Lamb")
            {
                lblguide.Text = " D S A S D D D    S S S   D G G   D S A S D D D   D S S D S A";
            }
            else if (cbguide.Text == "Row Row Row Your Boat")
    {
        lblguide.Text = "  A A A S D   D S D F G   K K K  G G G  D D D  A A A   G F D S A";
    }
    else if (cbguide.Text == "Jingle Bells")
    {
        lblguide.Text = " D D D  -  D D D  -  D G A S D   F F F F F D D D  -  D S S D S G";
    }
    else if (cbguide.Text == "Joy to the World")
    {
        lblguide.Text = "  K J H G  -  F D S A   G H H J J K  ";
    }
   
           
            
            else
            {
                lblguide.Text = "";
            }
            this.Focus();
		}
		void CbguideKeyPress(object sender, KeyPressEventArgs e)
		{
	e.Handled = true;
		}
    }
}