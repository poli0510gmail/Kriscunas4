using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WarehouseApp
{
    public partial class Form1 : Form
    {
        private List<StockItem> warehouse = new List<StockItem>();
        private List<StockItem> filteredList = new List<StockItem>();

        public Form1()
        {
            InitializeComponent();
        }

        // Загрузка формы — всё настраиваем здесь, а не в конструкторе
        private void Form1_Load(object sender, EventArgs e)
        {
            SetupForm();
            UpdateListBox();
        }

        private void SetupForm()
        {
            numQuantity.Minimum = 1;
            numQuantity.Maximum = 1000;
            numQuantity.Value = 1;

            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;

            lblAlert.ForeColor = Color.Red;
            lblAlert.Visible = false;

            // Placeholder для поиска
            txtSearch.Text = "Поиск по названию...";
            txtSearch.ForeColor = Color.Gray;
        }

        // Когда входят в поле поиска
        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Поиск по названию...")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black;
            }
        }

        // Когда уходят из поля поиска
        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Поиск по названию...";
                txtSearch.ForeColor = Color.Gray;
            }
        }

        // Живой поиск
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string text = txtSearch.Text;
            if (text == "Поиск по названию...")
                text = "";

            ApplyFilter(text);
        }

        private void ApplyFilter(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                filteredList = new List<StockItem>(warehouse);
            else
                filteredList = warehouse
                    .Where(i => i.Name.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();

            UpdateListBox();
        }

        // Обновление списка на экране
        private void UpdateListBox()
        {
            lstItems.Items.Clear();

            foreach (var item in filteredList)
            {
                lstItems.Items.Add($"{item.Name} | {item.Category} | Кол-во: {item.Quantity}");
            }

            UpdateStats();
        }

        // Статистика
        private void UpdateStats()
        {
            int total = warehouse.Sum(i => i.Quantity);
            lblStats.Text = $"Всего: {total} шт. | Стоимость: {total * 100} руб.";
        }

        // Добавление товара
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название!", "Ошибка");
                return;
            }

            string category = cmbCategory.SelectedItem?.ToString() ?? "Без категории";
            int qty = (int)numQuantity.Value;

            warehouse.Add(new StockItem
            {
                Name = name,
                Category = category,
                Quantity = qty
            });

            txtName.Clear();
            numQuantity.Value = 1;

            string search = txtSearch.Text;
            if (search == "Поиск по названию...")
                search = "";

            ApplyFilter(search);
            MessageBox.Show($"Товар \"{name}\" добавлен!", "Готово");
        }

        // Увеличить количество
        private void btnPlus_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedIndex < 0) return;

            int idx = lstItems.SelectedIndex;
            var item = filteredList[idx];
            item.Quantity++;

            UpdateListBox();
            lstItems.SelectedIndex = Math.Min(idx, filteredList.Count - 1);
            ShowAlertForSelected();
        }

        // Уменьшить количество
        private void btnMinus_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedIndex < 0) return;

            int idx = lstItems.SelectedIndex;
            var item = filteredList[idx];

            if (item.Quantity > 0)
                item.Quantity--;

            if (item.Quantity == 0)
            {
                var ans = MessageBox.Show($"Удалить \"{item.Name}\" со склада?",
                    "Остаток 0", MessageBoxButtons.YesNo);
                if (ans == DialogResult.Yes)
                    warehouse.Remove(item);
            }

            UpdateListBox();
            if (idx < filteredList.Count)
                lstItems.SelectedIndex = idx;

            ShowAlertForSelected();
        }

        // Показать дефицит
        private void btnDeficit_Click(object sender, EventArgs e)
        {
            filteredList = warehouse.Where(i => i.Quantity < 3).ToList();
            UpdateListBox();
        }

        // Показать всё
        private void btnShowAll_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text;
            if (search == "Поиск по названию...")
                search = "";

            ApplyFilter(search);
        }

        // При выборе в списке
        private void lstItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowAlertForSelected();
        }

        // Визуальная индикация
        private void ShowAlertForSelected()
        {
            if (lstItems.SelectedIndex < 0 || lstItems.SelectedIndex >= filteredList.Count)
            {
                lblAlert.Visible = false;
                return;
            }

            var item = filteredList[lstItems.SelectedIndex];
            if (item.Quantity < 5)
            {
                lblAlert.Text = "⚠ СРОЧНО ТРЕБУЕТСЯ ЗАКУПКА!";
                lblAlert.Visible = true;
            }
            else
            {
                lblAlert.Visible = false;
            }
        }
    }

    // ===== Класс данных =====
    public class StockItem
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public string Category { get; set; }
    }
}