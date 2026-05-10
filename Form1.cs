using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Gato_CodexYolpaki
{
    public partial class Form1 : Form
    {
        #region Variables
        private Button[] botones;

        private Image imagenY;
        private Image imagenZ;
        
        private char[] Tablero = new char[9];
        private char Jugador = 'Y';
        private char IA = 'Z';
        private bool juegoTerminado = false;

        #endregion

        public Form1()
        {
            InitializeComponent();
            CargarRecursos();
            VincularControles();
            IniciarJuego();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void IniciarJuego()
        {
            juegoTerminado = false;
            lblEstado.Text = "Inicia el juego";
            for (int i = 0; i < 9; i++)
            {
                Tablero[i] = ' ';
                botones[i].Text = "";
                botones[i].Enabled = true;
                botones[i].BackColor = SystemColors.Control;
                botones[i].Image = null;
            }
        }

        private void CargarRecursos()
        {
            if (File.Exists("Gato.png") && File.Exists("Raton.png"))
            {
                imagenY = Image.FromFile("Gato.png");
                imagenZ = Image.FromFile("Raton.png");
            }
        }


        private void Boton_Click(object sender, EventArgs e)
        {
            if (juegoTerminado) return;

            Button btn = (Button)sender;
            int indice = (int)btn.Tag;

            if (Tablero[indice] == ' ')
            {
                HacerMovimiento(indice, Jugador);

                if (!ComprobarEstado())
                {
                    lblEstado.Text = "Turno de la IA";
                    this.Refresh();
                    TurnoIA();
                    ComprobarEstado();
                }
                this.ActiveControl = null;
            }
        }


        private void VincularControles()
        {
            botones = new Button[9]
            {
                A1, B1, C1,
                A2, B2, C2,
                A3, B3, C3
            };

            for (int i = 0; i < botones.Length; i++)
            {
                botones[i].Tag = i;
                botones[i].Click += new EventHandler(Boton_Click);
            }
            BtnReiniciar.Click += new EventHandler(BtnReiniciar_Click);
        }

        private void BtnReiniciar_Click(object sender, EventArgs e)
        {
            IniciarJuego();
        }

        private void HacerMovimiento(int indice, char jugadorActual)
        {
            Tablero[indice] = jugadorActual;

            if (jugadorActual == 'Y')
            {
                if (imagenY != null) botones[indice].Image = RedimensionarImagen(imagenY, botones[indice].Width - 10, botones[indice].Height - 10);
                else botones[indice].Text = "Y";
            }
            else
            {
                if (imagenZ != null) botones[indice].Image = RedimensionarImagen(imagenZ, botones[indice].Width - 10, botones[indice].Height - 10);
                else botones[indice].Text = "Z"; 
            }

            // Esto provocaba que se hiceira gris por que los desactivava y mejor lo quite pq a malpica no le gusta
            // botones[indice].Enabled = false; 
        }

        private Image RedimensionarImagen(Image img, int ancho, int alto)
        {
            if (ancho <= 0 || alto <= 0) return img; 
            var b = new Bitmap(ancho, alto);
            using (var g = Graphics.FromImage(b))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img, 0, 0, ancho, alto);
            }
            return b;
        }

        private void TurnoIA()
        {
            int mejorPuntaje = int.MinValue;
            int mejorMovimiento =  - 1;

            for (int i = 0; i < 9; i++)
            {
                if (Tablero[i] == ' ')
                {
                    Tablero[i] = IA; 
                    int puntaje = Minimax(Tablero, 0, false);
                    Tablero[i] = ' ';
                    if (puntaje > mejorPuntaje)
                    {
                        mejorPuntaje = puntaje;
                        mejorMovimiento = i;
                    }
                }
            }

            if (mejorMovimiento != -1)
            {
                HacerMovimiento(mejorMovimiento, IA);
            }
        }

        private int Minimax(char[] tab, int profundidad, bool esMaximizador)
        {
            int puntaje = EvaluarTablero();
            if (puntaje == 10) return puntaje - profundidad; 
            if (puntaje == -10) return puntaje + profundidad; 
            if (!QuedanMovimientos()) return 0; 

            if (esMaximizador)
            {
                int mejor = int.MinValue;
                for (int i = 0; i < 9; i++)
                {
                    if (tab[i] == ' ')
                    {
                        tab[i] = IA;
                        mejor = Math.Max(mejor, Minimax(tab, profundidad + 1, false));
                        tab[i] = ' ';
                    }
                }
                return mejor;
            }
            else
            {
                int mejor = int.MaxValue;
                for (int i = 0; i < 9; i++)
                {
                    if (tab[i] == ' ')
                    {
                        tab[i] = Jugador;
                        mejor = Math.Min(mejor, Minimax(tab, profundidad + 1, true));
                        tab[i] = ' ';
                    }
                }
                return mejor;
            }
        }

        private int EvaluarTablero()
        {
            int[,] lineas = { { 0, 1, 2 }, { 3, 4, 5 }, { 6, 7, 8 }, { 0, 3, 6 }, { 1, 4, 7 }, { 2, 5, 8 }, { 0, 4, 8 }, { 2, 4, 6 } };
            for (int i = 0; i < 8; i++)
            {
                if (Tablero[lineas[i, 0]] != ' ' &&
                    Tablero[lineas[i, 0]] == Tablero[lineas[i, 1]] &&
                    Tablero[lineas[i, 1]] == Tablero[lineas[i, 2]])
                {
                    return Tablero[lineas[i, 0]] == IA ? 10 : -10;
                }
            }
            return 0;
        }

        private bool QuedanMovimientos()
        {
            foreach (char c in Tablero)
            {
                if (c == ' ') return true;
            }
            return false;
        }

        private bool ComprobarEstado()
        {
            int p = EvaluarTablero();
            if (p == 10) { lblEstado.Text = "¡La IA Gana!"; TerminarJuego(); return true; }
            if (p == -10) { lblEstado.Text = "¡Ganas tú!"; TerminarJuego(); return true; }
            if (!QuedanMovimientos()) { lblEstado.Text = "¡Empate!"; TerminarJuego(); return true; }

            lblEstado.Text = "Tu turno";
            return false;
        }

        private void TerminarJuego()
        {
            juegoTerminado = true;
            foreach (var b in botones)
            {
                b.Enabled = false;
            }
        }

      
    }
}
