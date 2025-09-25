using Newtonsoft.Json;
using Nomina.Clases;
using OfficeOpenXml.Drawing.Chart;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nomina
{
    public partial class FRMDatos : Form
    {
        string direccion = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Datos.json");
        public FRMDatos()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var guardarDatos = cargardatos();
                guardarJson(guardarDatos);
                FRMDatos_Load(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FRMDatos_Load(object sender, EventArgs e)
        {
            if (File.Exists(direccion))
            {
                try
                {
                    string json = File.ReadAllText(direccion);
                    var registros = JsonConvert.DeserializeObject<DatosJson>(json);
                    cargarRegistros(registros);
                    SLFecha.Text = registros.UltimaActualizacion.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ERROR " + ex.Message, "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                try
                {
                    var datos = new DatosJson();
                    guardarJson(datos);
                    FRMDatos_Load(sender, e);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ERROR " + ex.Message, "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cargarRegistros(DatosJson registros)
        {
            var datos = registros.pagos;

            tBHrs.Text = datos.horas.ToString();
            tBHrsExtra.Text = datos.tExtra.ToString();
            tBDT.Text = datos.dTurno.ToString();
        }

        private DatosJson cargardatos()
        {
            var registros = new DatosJson();
            var datos = new Datos();

            datos.horas = Double.Parse(tBHrs.Text ?? "");
            datos.tExtra = Double.Parse(tBHrsExtra.Text ?? "");
            datos.dTurno = Double.Parse(tBDT.Text ?? "");

            registros.pagos = datos;
            return registros;
        }

        private void guardarJson(DatosJson lista)
        {
            var caracteristicas = new JsonSerializerSettings
            {
                Formatting = Newtonsoft.Json.Formatting.Indented,
                DateFormatHandling = Newtonsoft.Json.DateFormatHandling.IsoDateFormat,
                NullValueHandling = NullValueHandling.Ignore,
            };
            string json = JsonConvert.SerializeObject(lista, caracteristicas);
            File.WriteAllText(direccion, json);
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tBHrs.Text = "";
            tBHrsExtra.Text = "";
            tBDT.Text = "";
        }
    }
}
