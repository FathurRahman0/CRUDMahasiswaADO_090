using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUDMahasiswaaADO
{
    public partial class Form3 : Form
    {
        static string connectionString = "Data Source=FATHUR-RAHMAN\\FATHUR;Initial Catalog=DBAkademikADO;User ID=sa;Password=12345678;TrustServerCertificate=True";

        SqlConnection conn = new SqlConnection(connectionString);
        SqlDataAdapter da;
        DataTable dtMahasiswa;

        RekapDataMahasiswa rekapDataMahasiswa = new RekapDataMahasiswa ();
        DAL dbLogic = new DAL();

        string prodi { get; set; }
        DateTime tglmasuk { get; set; }
        public Form3(string Prodi, DateTime TglMasuk)
        {
            InitializeComponent();

            prodi = Prodi;
            tglmasuk = TglMasuk;

            try
            {
                DataTable dtMahasiswa = dbLogic.getDataRekap(prodi, tglmasuk);

                rekapDataMahasiswa.SetDataSource(dtMahasiswa);
                crystalReportViewer1.ReportSource = rekapDataMahasiswa;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                //simpanLog(ex.Message);
                MessageBox.Show("Gagal load data: " + ex.Message);
            }
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
