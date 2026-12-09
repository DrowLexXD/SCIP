using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Gestordeprestamo
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
            dgvPrestamos.Rows.Add("001", "Patricio", "ESP32", "Activo");
            dgvPrestamos.Rows.Add("002", "Issela", "Multímet", "Atraso");
        }

        private void groupTrabajo_Enter(object sender, EventArgs e)
        {

        }
    }
}
