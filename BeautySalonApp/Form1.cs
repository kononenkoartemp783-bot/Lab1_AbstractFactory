using System;
using System.Windows.Forms;
using BeautySalonLibrary;

namespace BeautySalonApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cmbSalonType.Items.Add("Економ");
            cmbSalonType.Items.Add("Стандарт");
            cmbSalonType.Items.Add("VIP Преміум");
            cmbSalonType.SelectedIndex = 0;
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            if (!chkHaircut.Checked && !chkManicure.Checked && !chkMassage.Checked)
            {
                MessageBox.Show("Оберіть хоча б одну послугу!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Обираємо потрібну фабрику залежно від вибору користувача
            IBeautySalonFactory factory = GetSelectedFactory();
            CreateOrderSummary(factory);
        }

        private IBeautySalonFactory GetSelectedFactory()
        {
            switch (cmbSalonType.SelectedIndex)
            {
                case 0:
                    return new EconomySalonFactory();
                case 1:
                    return new StandardSalonFactory();
                case 2:
                    return new VipSalonFactory();
                default:
                    return new EconomySalonFactory();
            }
        }

        // Клієнтський код працює тільки з інтерфейсами і не знає про конкретні класи
        private void CreateOrderSummary(IBeautySalonFactory factory)
        {
            rtbReceipt.Clear();
            rtbReceipt.AppendText($"Заклад: {factory.SalonType}\n");
            rtbReceipt.AppendText(new string('-', 45) + "\n");

            decimal totalPrice = 0;

            if (chkHaircut.Checked)
            {
                IHaircut haircut = factory.CreateHaircut();
                rtbReceipt.AppendText($"• Стрижка: {haircut.GetDescription()} — {haircut.GetPrice()} грн\n");
                totalPrice += haircut.GetPrice();
            }

            if (chkManicure.Checked)
            {
                IManicure manicure = factory.CreateManicure();
                rtbReceipt.AppendText($"• Манікюр: {manicure.GetDescription()} — {manicure.GetPrice()} грн\n");
                totalPrice += manicure.GetPrice();
            }

            if (chkMassage.Checked)
            {
                IMassage massage = factory.CreateMassage();
                rtbReceipt.AppendText($"• Масаж: {massage.GetDescription()} — {massage.GetPrice()} грн\n");
                totalPrice += massage.GetPrice();
            }

            rtbReceipt.AppendText(new string('-', 45) + "\n");
            rtbReceipt.AppendText($"Загальна вартість: {totalPrice} грн");
        }
    }
}