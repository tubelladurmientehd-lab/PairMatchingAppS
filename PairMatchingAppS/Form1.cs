using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using UITimer = System.Windows.Forms.Timer;

namespace PairMatchingApp
{
    public class Form1 : Form
    {
        private readonly UITimer flipTimer;
        private TableLayoutPanel panel;
        private Button firstCard = null;
        private Button secondCard = null;

        private int pairsFound = 0;
        private const int TotalPairs = 8;

        public Form1()
        {
            flipTimer = new UITimer { Interval = 700 };
            flipTimer.Tick += FlipTimer_Tick;

            BuildUI();
        }

        private void BuildUI()
        {
            Text = "Memory Game";
            Size = new Size(500, 550);
            StartPosition = FormStartPosition.CenterScreen;
            // CAMBIO SUTIL: Fondo de la ventana un poco más oscuro
            BackColor = Color.FromArgb(40, 40, 40);

            panel = new TableLayoutPanel { RowCount = 4, ColumnCount = 4, Dock = DockStyle.Fill };
            for (int i = 0; i < 4; i++)
            {
                panel.RowStyles.Add(new RowStyle(SizeType.Percent, 25f));
                panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            }

            var vals = Enumerable.Range(1, TotalPairs)
                                 .SelectMany(x => new[] { x, x })
                                 .OrderBy(_ => Guid.NewGuid())
                                 .ToArray();

            int k = 0;
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                {
                    var b = new Button
                    {
                        Font = new Font("Segoe UI", 18, FontStyle.Bold), // Negrita
                        Dock = DockStyle.Fill,
                        Tag = vals[k++],
                        Text = "",

                        // --- CAMBIO DE DISEÑO VISUAL ---
                        FlatStyle = FlatStyle.Flat,    // Estilo plano moderno
                        BackColor = Color.SteelBlue,   // Color de "reverso" de la carta
                        ForeColor = Color.White        // Números en blanco
                        // -------------------------------
                    };
                    b.Click += Btn_Click;
                    panel.Controls.Add(b, c, r);
                }

            Controls.Add(panel);
        }

        private void Btn_Click(object s, EventArgs e)
        {
            var b = s as Button;

            if (b == firstCard || b == secondCard || b.Text != "" || flipTimer.Enabled) return;

            b.Text = b.Tag.ToString();
            // CAMBIO: Al voltear, cambiamos el fondo para resaltar que está activa
            b.BackColor = Color.White;
            b.ForeColor = Color.Black;

            if (firstCard == null)
            {
                firstCard = b;
            }
            else
            {
                secondCard = b;
                flipTimer.Start();
            }
        }

        private void FlipTimer_Tick(object? s, EventArgs e)
        {
            flipTimer.Stop();

            if (firstCard != null && secondCard != null)
            {
                if (firstCard.Tag.Equals(secondCard.Tag))
                {
                    firstCard.Enabled = false;
                    secondCard.Enabled = false;

                    
                    firstCard.BackColor = Color.Gold;
                    secondCard.BackColor = Color.Gold;
                    firstCard.ForeColor = Color.Black;
                    secondCard.ForeColor = Color.Black;

                    pairsFound++;
                    CheckForWin();
                }
                else
                {
                    firstCard.Text = "";
                    secondCard.Text = "";

                    
                    firstCard.BackColor = Color.SteelBlue;
                    secondCard.BackColor = Color.SteelBlue;
                    firstCard.ForeColor = Color.White;
                    secondCard.ForeColor = Color.White;
                }

                firstCard = null;
                secondCard = null;
            }
        }

        private void CheckForWin()
        {
            if (pairsFound == TotalPairs)
            {
                MessageBox.Show("¡Felicidades, has ganado!", "Juego Terminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}