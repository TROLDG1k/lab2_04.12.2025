using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using kkkkk.FolderModel;

namespace kkkkk
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Rent_Mall database = new Rent_Mall();
        List<Pavilion> pavilions = new List<Pavilion>();
        List<Pavilion> PavilionsChage = new List<Pavilion>();
        List<string> pavilionsProp = new List<string>();
        private void loadStartData()
        {
            pavilionBindingSource.DataSource = PavilionsChage;
        }
        private void LoadDataCombo()
        {
            pavilionsProp = typeof(Pavilion).GetProperties().Select(x => x.Name).ToList();
            pavilionsProp.RemoveRange(pavilionsProp.Count -2, 2);
            comboBoxOrderBy.DataSource = pavilionsProp;
            comboBoxOrderBy.SelectedIndex = 0;
        }
        private void LoadOrder()
        {
            PavilionsChage = checkBoxDesc.Checked ?
            PavilionsChage.OrderByDescending(p => p.GetType().GetProperties().
            First(x => x.Name == comboBoxOrderBy.SelectedItem.ToString()).GetValue(p)).ToList()
            : PavilionsChage.OrderBy(p => p.GetType().GetProperties().
            First(x => x.Name == comboBoxOrderBy.SelectedItem.ToString()).GetValue(p)).ToList();
            loadStartData();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            PavilionsChage = pavilions = database.Pavilion.ToList();
            loadStartData();
            LoadDataCombo();
        }
        private void Data_changes(object sender, EventArgs e)
        {
            LoadOrder();
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            PavilionsChage = pavilions.Where(x => x.Status.Contains(textBoxStatus.Text)).ToList();
            LoadOrder();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
