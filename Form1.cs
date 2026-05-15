using System;
using System.Windows.Forms;

namespace lab4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Заповнюємо наш випадаючий список
            cbHouseType.Items.Add("Звичайний будинок");
            cbHouseType.Items.Add("Будинок з гаражем");
            cbHouseType.Items.Add("Люкс (Балкон + Мансарда)");
            cbHouseType.SelectedIndex = 0;
        }

        private void btnBuild_Click(object sender, EventArgs e)
        {
            HouseBuilder builder;

            switch (cbHouseType.SelectedIndex)
            {
                case 1: builder = new GarageHouse(); break;
                case 2: builder = new LuxuryHouse(); break;
                default: builder = new SimpleHouse(); break;
            }

            // Запускаємо шаблонний метод 
            rtbLog.Text = builder.BuildHouse();
        }
    }
}