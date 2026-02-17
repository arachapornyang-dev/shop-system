using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Data.SQLite;

namespace shop_system
{
    public partial class Form1 : Form
    {
        string connStr = @"Data Source=C:\MyFolder\shop_db.sqlite;Version=3;";
        private int productId = 0;

        public Form1()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts(string keyword = "")
        {
            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            {
                string query = @"
            SELECT id, item_name, brand, price, amount
            FROM products
            WHERE is_deleted = 0
            AND (@keyword = '' OR item_name LIKE @kw OR brand LIKE @kw)";

                SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@keyword", keyword);
                adapter.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                // ⭐ เชื่อม DataGridView
                dataGridView1.DataSource = dt;
            }
        }




        private void addbutton_Click(object sender, EventArgs e)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            {
                string sql = @"
                    INSERT INTO products (item_name, brand, price, amount, is_deleted)
                    VALUES (@name, @brand, @price, @amount, 0)";

                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", itemnameTxtb.Text);
                cmd.Parameters.AddWithValue("@brand", itembrandCombx.Text);
                cmd.Parameters.AddWithValue("@price", decimal.Parse(itempriceTxtb.Text));
                cmd.Parameters.AddWithValue("@amount", int.Parse(itemamountTxtb.Text));

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadProducts();
            ClearInput();
            MessageBox.Show("เพิ่มสินค้าเรียบร้อยแล้ว");
        }

        private void editbutton_Click(object sender, EventArgs e)
        {
            if (productId <= 0)
            {
                MessageBox.Show("กรุณาเลือกสินค้าก่อนแก้ไข");
                return;
            }

            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            {
                string sql = @"
                    UPDATE products
                    SET item_name = @name,
                        brand = @brand,
                        price = @price,
                        amount = @amount
                    WHERE id = @id";

                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", itemnameTxtb.Text);
                cmd.Parameters.AddWithValue("@brand", itembrandCombx.Text);
                cmd.Parameters.AddWithValue("@price", decimal.Parse(itempriceTxtb.Text));
                cmd.Parameters.AddWithValue("@amount", int.Parse(itemamountTxtb.Text));
                cmd.Parameters.AddWithValue("@id", productId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadProducts();
            ClearInput();
            MessageBox.Show("แก้ไขสินค้าเรียบร้อยแล้ว");
        }

        private void deletebutton_Click(object sender, EventArgs e)
        {
            if (productId <= 0)
            {
                MessageBox.Show("กรุณาเลือกสินค้าก่อนลบ");
                return;
            }

            DialogResult result = MessageBox.Show(
                "คุณต้องการลบสินค้านี้หรือไม่?",
                "ยืนยันการลบ",
                MessageBoxButtons.YesNo);

            if (result != DialogResult.Yes) return;

            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            {
                string sql = "UPDATE products SET is_deleted = 1 WHERE id = @id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", productId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadProducts();
            ClearInput();
            MessageBox.Show("ลบสินค้าเรียบร้อยแล้ว");
        }

        private void ClearInput()
        {
            productId = 0;
            itemnameTxtb.Clear();
            itembrandCombx.SelectedIndex = -1;
            itempriceTxtb.Clear();
            itemamountTxtb.Clear();
        }

        private void searchTxtb_Click(object sender, EventArgs e)
        {
            LoadProducts(searchTxtb.Text.Trim());
        }
    }
}
