using System;
using System.Drawing;
using System.Windows.Forms;

namespace P3OLIDTS_karlaovando_02c_IA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            // Configuración principal del formulario
            this.Text = "Form1";
            this.Size = new Size(350, 200);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Etiqueta "Nombre:"
            Label lblNombre = new Label();
            lblNombre.Text = "Nombre:";
            lblNombre.Location = new Point(30, 30);
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);

            // Cuadro de texto
            TextBox txtNombre = new TextBox();
            txtNombre.Text = "Michelle Ovando";
            txtNombre.Location = new Point(100, 28);
            txtNombre.Size = new Size(200, 25);
            txtNombre.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);

            // Botón Aceptar
            Button btnAceptar = new Button();
            btnAceptar.Text = "Aceptar";
            btnAceptar.Location = new Point(100, 70);
            btnAceptar.Size = new Size(90, 30);
            btnAceptar.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular);

            // Botón Cancelar
            Button btnCancelar = new Button();
            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new Point(210, 70);
            btnCancelar.Size = new Size(90, 30);
            btnCancelar.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular);

            // Agregar controles al formulario
            this.Controls.Add(lblNombre);
            this.Controls.Add(txtNombre);
            this.Controls.Add(btnAceptar);
            this.Controls.Add(btnCancelar);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Código de carga si es necesario
        }
    }
}