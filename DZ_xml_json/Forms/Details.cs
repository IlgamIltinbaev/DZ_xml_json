using ClientModel;
using OperatorModel;
using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using RateModel;

namespace DZ_xml_json.Forms
{
    public partial class Details : Form
    {
        Point LastPoint;
        public Details()
        {
            InitializeComponent();
        }
        public void ShowRateInfo(Rate rate)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Тариф");
            sb.AppendLine($"Id: {rate.Id}");
            sb.AppendLine($"Название: {rate.Name}");
            sb.AppendLine($"Тип: {rate.RateType}");
            textBox.Text = sb.ToString();
        }
        public void ShowClientInfo(Client client)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Клиент");
            sb.AppendLine($"Id: {client.Id}");
            sb.AppendLine($"ФИО: {client.Name}");
            sb.AppendLine($"Телефон: {client.SurName}");
            textBox.Text = sb.ToString();
        }
        public void ShowOperatorInfo(Operator operatr)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Оператор");
            sb.AppendLine($"Id: {operatr.Id}");
            sb.AppendLine($"Id лодки: {operatr.Name}");
            sb.AppendLine($"Id клиента: {operatr.Location}");
            textBox.Text = sb.ToString();
        }
        private void CloseButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void DetailsForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - LastPoint.X;
                this.Top += e.Y - LastPoint.Y;
            }
        }
        private void DetailsForm_MouseDown(object sender, MouseEventArgs e)
        {
            LastPoint = new Point(e.X, e.Y);
        }
    }
}

