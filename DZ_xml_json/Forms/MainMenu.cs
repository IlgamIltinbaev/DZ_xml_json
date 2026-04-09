using DZ_xml_json.Models;
using DZ_xml_json.Forms;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;
namespace DZ_xml_json
{
    public partial class MainMenu : Form
    {
        private RateOperatorData data;
        private string currentSection = ""; // выбранный раздел
        public MainMenu()
        {
            InitializeComponent();
        }

        private void LoadJSONInfo_Click(object sender, EventArgs e)
        {
            var ofd = new OpenFileDialog();
            ofd.Filter = "JSON files (*.json)|*.json"; // ограничивает выбор только JSONками
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var file = File.ReadAllText(ofd.FileName);
                    data = JsonConvert.DeserializeObject<RateOperatorData>(file);
                    MessageBox.Show("JSON файл загружен");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        private void LoadXMLInfo_Click(object sender, EventArgs e)
        {
            var ofd = new OpenFileDialog();
            ofd.Filter = "XML files (*.xml)|*.xml"; // ограничивает выбор только XMLками
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var serializer = new XmlSerializer(typeof(RateOperatorData));
                    using (FileStream file= new FileStream(ofd.FileName, FileMode.Open))
                    {
                        data = (RateOperatorData)serializer.Deserialize(file);
                    }
                    MessageBox.Show("XML файл загружен");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        private void treeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (data == null)
            {
                MessageBox.Show("Загрузите файл");
                {
                    return;
                }
            }
            currentSection = e.Node.Text; //Текст узла сохраняется в currentSection
            if (currentSection == "Тарифы")
            {
                if (data.Rates == null || data.Rates.Count == 0)
                {
                    MessageBox.Show("Нет данных о тарифах");
                    {
                        return;
                    }
                }
                dataGridView.DataSource = data.Rates.Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.RateType,
                    x.Constituent.GB,
                    x.Constituent.Minuts,
                    x.Constituent.SMS,
                    x.Price.Sum,
                    x.Price.Currency
                }).ToList();
            }
            else if (currentSection == "Клиенты")
            {
                if (data.Clients == null || data.Clients.Count == 0)
                {
                    MessageBox.Show("Нет данных о клиентах");
                    {
                        return;
                    }
                }
                dataGridView.DataSource = data.Clients.Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.SurName,
                    x.Information.Date,
                    x.Information.Contact,
                    x.Rate.RateName,
                    x.Rate.PaymentType
                }).ToList();
            }
            else if (currentSection == "Операторы")
            {
                if (data.Operators == null || data.Operators.Count == 0)
                {
                    MessageBox.Show("Нет данных об операторах");
                    {
                        return;
                    }
                }
                dataGridView.DataSource = data.Operators.Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Location,
                    x.ClientInfo.ClientId,
                    x.ClientInfo.Rate,
                    x.Info.Contact,
                    x.Info.Chart
                }).ToList();
            }
        }
        private void ShowInfo_Btn_Click(object sender, EventArgs e)
        {
            if (data == null)
            {
                MessageBox.Show("загрузите файл");
                {
                    return;
                }
            }
            if (string.IsNullOrEmpty(currentSection))
            {
                MessageBox.Show("Выберите раздел");
                {
                    return;
                }
            }
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись");
                {
                    return;
                }
            }
            var id = Convert.ToInt32(dataGridView.SelectedRows[0].Cells[0].Value);
            var form = new Details();
            if (currentSection == "Тарифы")
            {
                var rate = data.Rates.FirstOrDefault(x => x.Id == id);
                if (rate != null)
                {
                    form.ShowRateInfo(rate);
                }
            }
            else if (currentSection == "Клиенты")
            {
                var client = data.Clients.FirstOrDefault(x => x.Id == id);
                if (client != null)
                {
                    form.ShowClientInfo(client);
                }
            }
            else if (currentSection == "Операторы")
            {
                var rental = data.Operators.FirstOrDefault(x => x.Id == id);
                if (rental != null)
                {
                    form.ShowOperatorInfo(rental);
                }
            }
            form.ShowDialog();
        }
    }
}
