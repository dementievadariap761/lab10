using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace lab10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitField();
            BindButtons();
        }
        private bool gameOver = false;
        private const int SIZE = 5;
        private CellProxy[,] field = new CellProxy[SIZE, SIZE];

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button00_Click(object sender, EventArgs e)
        {
      
        }
        
        private void InitField()
        {
            Random rnd = new Random();

            for (int x = 0; x < SIZE; x++)
            {
                for (int y = 0; y < SIZE; y++)
                {
                    bool isMine = rnd.Next(5) == 0;

                    if (isMine)
                        field[x, y] = new MineProxy(x, y);
                    else
                        field[x, y] = new EmptyProxy(x, y);
                }
            }
        }

        private void BindButtons()
        {
            for (int x = 0; x < SIZE; x++)
            {
                for (int y = 0; y < SIZE; y++)
                {
                    Button btn = (Button)this.Controls.Find($"btn_{x}_{y}", true)[0];

                    btn.Tag = field[x, y];
                    btn.Click += CellClick;
                }
            }
        }

        private void CellClick(object sender, EventArgs e)
        {
            if (gameOver)
                return;

            Button btn = sender as Button;
            CellProxy proxy = btn.Tag as CellProxy;

            if (proxy is MineProxy)
            {
                btn.BackColor = Color.Red;
                GameOver();
            }
            else
            {
                btn.BackColor = Color.LightGreen;
                btn.Enabled = false;
            }
        }

        private void GameOver()
        {
            gameOver = true;
            for (int x = 0; x < SIZE; x++)
            {
                for (int y = 0; y < SIZE; y++)
                {
                    if (field[x, y] is MineProxy)
                    {
                        Button btn = (Button)this.Controls.Find($"btn_{x}_{y}", true)[0];
                        btn.BackColor = Color.Red;

                    }
                }
            }

            MessageBox.Show("програли");
            btnRestart.Enabled = true;
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            gameOver = false;
            InitField();

            for (int x = 0; x < SIZE; x++)
            {
                for (int y = 0; y < SIZE; y++)
                {
                    Button btn = (Button)this.Controls.Find($"btn_{x}_{y}", true)[0];
                    btn.Enabled = true;
                    btn.BackColor = DefaultBackColor;
                    btn.Text = "";
                    btn.Tag = field[x, y];
                }
            }

            btnRestart.Enabled = false;
        }
    }
}
