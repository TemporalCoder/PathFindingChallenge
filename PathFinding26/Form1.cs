using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace PathFinding26
{
    public partial class Form1 : Form
    {

        static int mapSize = 10;
        int offsetX = 30; //for mouse click
        int offsetY = 30;

        int[,] map = new int[20, 20];
        int[,] newMap = new int[20, 20];

        Point start = new Point();
        Point goal = new Point();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            initMap();
        }

        void initMap()
        {
            for (int row = 0; row < mapSize; row++)
            {
                for (int col = 0; col < mapSize; col++)
                {
                    map[row, col] = 0;
                    if (row == 0 || col == 0)
                    {
                        map[row, col] = 0;
                    }
                }
            }

            displayMap();
        }
        void displayMap()
        {
            //use back buffer!!!
            Refresh();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {

            System.Drawing.Graphics graphicsObj;
            //graphicsObj = this.CreateGraphics();

            Pen whitePen = new Pen(System.Drawing.Color.White, 2);
            Pen blackPen = new Pen(System.Drawing.Color.Black, 2);

            System.Drawing.SolidBrush blackBrush = new SolidBrush(System.Drawing.Color.Black);
            System.Drawing.SolidBrush whiteBrush = new SolidBrush(System.Drawing.Color.White);
            System.Drawing.SolidBrush greenBrush = new SolidBrush(System.Drawing.Color.Green);
            System.Drawing.SolidBrush redBrush = new SolidBrush(System.Drawing.Color.Red);

            //draw simple map (clicker map) <--remove and just use main map?
            for (int row = 0; row < mapSize; row++)
            {
                for (int col = 0; col < mapSize; col++)
                {
                    Rectangle myRectangle = new Rectangle((col * 20) + offsetX, (row * 20) + offsetY, 20, 20);
                    if (map[row, col] == 0)
                    {
                        
                        e.Graphics.FillRectangle(whiteBrush, myRectangle);
                        e.Graphics.DrawRectangle(blackPen, myRectangle);
                    }
                    if (map[row, col] == 1)
                    {
                        e.Graphics.DrawRectangle(blackPen, myRectangle);
                        e.Graphics.FillRectangle(blackBrush, myRectangle);
                    }
                    if (map[row, col] == 2)
                    {
                        e.Graphics.DrawRectangle(blackPen, myRectangle);
                        e.Graphics.FillRectangle(greenBrush, myRectangle);
                    }
                    if (map[row, col] == 3)
                    {
                        e.Graphics.DrawRectangle(blackPen, myRectangle);
                        e.Graphics.FillRectangle(redBrush, myRectangle);
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            start = new Point(0, 0);
            goal = new Point(0, 0);
            initMap();  
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            textBox1.Text = e.X.ToString() + " : " + e.Y.ToString();

            int mx = e.X - offsetX;
            int my = e.Y - offsetY;


            if (e.X > offsetX && mx < ((mapSize * 20) + offsetX) && e.Y > offsetY && my < ((mapSize * 20) + offsetY))
            {
                if (comboBox1.Text == "Wall")
                {
                    if (map[(my / 20), mx / 20] == 0)
                    {
                        map[(my / 20), mx / 20] = 1;
                    }
                    else
                    {
                        map[(my / 20), mx / 20] = 0;
                    }
                }
                if (comboBox1.Text == "Start")
                {

                    map[(my / 20), mx / 20] = 2;
                    start.X = mx / 20;
                    start.Y = my / 20;

                }
                if (comboBox1.Text == "Goal")
                {                    
                    map[(my / 20), mx / 20] = 3;
                    goal.X = mx /20;
                    goal.Y = my / 20;
                }

                displayMap();
            }

            textBox1.AppendText("\r\nStart: " + start.X + ":" + start.Y);
            textBox1.AppendText("\r\nGoal: " + goal.X + ":" + goal.Y);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //add pathfinding algorith! 
            MessageBox.Show("add pathfinding algorith here :) ");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("...and here");
        }
    }
}
