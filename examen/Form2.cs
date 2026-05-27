using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace examen
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int nota1 = int.Parse(tecla1.Text);//aqui estamos guardando una variable utilizando nuestro Texbox
            int nota2 = int.Parse(tecla2.Text);//aqui estamos guardando una variable utilizando nuestro Texbox
            int nota3 = int.Parse(tecla3.Text);//aqui estamos guardando una variable utilizando nuestro Texbox
            int nota4 = int.Parse(tecla4.Text);//aqui estamos guardando una variable utilizando nuestro Texbox
            float Promedio = ((nota1+nota2+nota3+nota4)/4);// esta es la formua de nuestro promedio
            MessageBox.Show("El resultado es" + Promedio); //mostramos el resultado en pantalla
        }
    }
}
