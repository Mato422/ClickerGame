using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Clicker : Form
    {
        private readonly Random rng = new Random();
        private int puntuacion = 0;
        
        public Clicker()
        {
            InitializeComponent();
            label1.Text = $"Puntuacion: {puntuacion}";
            //label1.AutoSize = false;
            CentrarBoton();
        }

        private void CentrarBoton()
        {
            int x = (ClientSize.Width - boton1.Width) / 2;
            int y = (ClientSize.Height - boton1.Height) / 2;
            boton1.Location = new Point(x, y);
        }


        private void button1_Click(object sender, EventArgs e)
        {
            puntuacion++;
            label1.Text = $"Puntuacion: {puntuacion}";
            progressBar1.Value = 10 * puntuacion;

            int maxX = Math.Max(0, ClientSize.Width - boton1.Width);
            int maxY = Math.Max(0, ClientSize.Height - boton1.Height);

            int newX = rng.Next(0, maxX + 1);
            int newY = rng.Next(0, maxY + 1);

            boton1.Location = new Point(newX, newY);

            if(puntuacion == 10)
            {
                MessageBox.Show("Ganaste!!!", "" );
                this.Close();
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            mantenerBoton();
        }

        private void mantenerBoton()
        {
            int maxX = Math.Max(0, ClientSize.Width - boton1.Width);
            int maxY = Math.Max(0, ClientSize.Height - boton1.Height);

            int fijarX = Math.Max(0, Math.Min(boton1.Left, maxX));
            int fijarY = Math.Max(0, Math.Min(boton1.Top, maxY));

            boton1.Location = new Point(fijarX, fijarY);

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            int maxX = Math.Max(0, ClientSize.Width - boton1.Width);
            int maxY = Math.Max(0, ClientSize.Height - boton1.Height);

            boton1.Location = new Point(rng.Next(0, maxX + 1), rng.Next(0, maxY + 1));
        }

        private void label1_Click_1(object sender, EventArgs e)
        {


        }
    }
}
