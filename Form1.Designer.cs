namespace shop_system
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            groupBox1 = new GroupBox();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            showallbutton = new Button();
            searchTxtb = new Button();
            clearTxtb = new Button();
            deletebutton = new Button();
            textBox7 = new TextBox();
            exportamountTxtb = new TextBox();
            importamountTxtb = new TextBox();
            SellamountTxtb = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            itembrandCombx = new ComboBox();
            itemamountTxtb = new TextBox();
            itempriceTxtb = new TextBox();
            itemnameTxtb = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label2 = new Label();
            label3 = new Label();
            dataGridView1 = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(255, 25);
            label1.TabIndex = 0;
            label1.Text = "HoopStep Shop Sell Program";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label13);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(showallbutton);
            groupBox1.Controls.Add(searchTxtb);
            groupBox1.Controls.Add(clearTxtb);
            groupBox1.Controls.Add(deletebutton);
            groupBox1.Controls.Add(textBox7);
            groupBox1.Controls.Add(exportamountTxtb);
            groupBox1.Controls.Add(importamountTxtb);
            groupBox1.Controls.Add(SellamountTxtb);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(itembrandCombx);
            groupBox1.Controls.Add(itemamountTxtb);
            groupBox1.Controls.Add(itempriceTxtb);
            groupBox1.Controls.Add(itemnameTxtb);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label3);
            groupBox1.Location = new Point(12, 51);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(279, 387);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "ข้อมูลสินค้า";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 10F);
            label13.Location = new Point(28, 250);
            label13.Name = "label13";
            label13.Size = new Size(60, 19);
            label13.TabIndex = 24;
            label13.Text = "เพิ่มสินค้า";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10F);
            label12.Location = new Point(28, 221);
            label12.Name = "label12";
            label12.Size = new Size(44, 19);
            label12.TabIndex = 23;
            label12.Text = "ส่งออก";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10F);
            label11.Location = new Point(28, 189);
            label11.Name = "label11";
            label11.Size = new Size(41, 19);
            label11.TabIndex = 22;
            label11.Text = "นำเข้า";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10F);
            label10.Location = new Point(28, 158);
            label10.Name = "label10";
            label10.Size = new Size(30, 19);
            label10.TabIndex = 21;
            label10.Text = "ขาย";
            // 
            // showallbutton
            // 
            showallbutton.Font = new Font("Segoe UI", 10F);
            showallbutton.ForeColor = SystemColors.ControlText;
            showallbutton.Location = new Point(134, 328);
            showallbutton.Name = "showallbutton";
            showallbutton.Size = new Size(121, 29);
            showallbutton.TabIndex = 20;
            showallbutton.Text = "แสดงสินค้าทั้งหมด";
            showallbutton.UseVisualStyleBackColor = true;
            // 
            // searchTxtb
            // 
            searchTxtb.Font = new Font("Segoe UI", 10F);
            searchTxtb.ForeColor = SystemColors.ControlText;
            searchTxtb.Location = new Point(13, 328);
            searchTxtb.Name = "searchTxtb";
            searchTxtb.Size = new Size(115, 29);
            searchTxtb.TabIndex = 19;
            searchTxtb.Text = "ค้นหา";
            searchTxtb.UseVisualStyleBackColor = true;
            searchTxtb.Click += searchTxtb_Click;
            // 
            // clearTxtb
            // 
            clearTxtb.Font = new Font("Segoe UI", 10F);
            clearTxtb.ForeColor = SystemColors.ControlText;
            clearTxtb.Location = new Point(164, 293);
            clearTxtb.Name = "clearTxtb";
            clearTxtb.Size = new Size(75, 29);
            clearTxtb.TabIndex = 18;
            clearTxtb.Text = "ล้าง";
            clearTxtb.UseVisualStyleBackColor = true;
            // 
            // deletebutton
            // 
            deletebutton.Font = new Font("Segoe UI", 10F);
            deletebutton.ForeColor = Color.Black;
            deletebutton.Location = new Point(28, 293);
            deletebutton.Name = "deletebutton";
            deletebutton.Size = new Size(75, 29);
            deletebutton.TabIndex = 17;
            deletebutton.Text = "ลบสินค้า";
            deletebutton.UseVisualStyleBackColor = true;
            deletebutton.Click += deletebutton_Click;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(152, 246);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(103, 23);
            textBox7.TabIndex = 16;
            // 
            // exportamountTxtb
            // 
            exportamountTxtb.Location = new Point(152, 217);
            exportamountTxtb.Name = "exportamountTxtb";
            exportamountTxtb.Size = new Size(103, 23);
            exportamountTxtb.TabIndex = 15;
            // 
            // importamountTxtb
            // 
            importamountTxtb.Location = new Point(152, 188);
            importamountTxtb.Name = "importamountTxtb";
            importamountTxtb.Size = new Size(103, 23);
            importamountTxtb.TabIndex = 14;
            // 
            // SellamountTxtb
            // 
            SellamountTxtb.Location = new Point(152, 157);
            SellamountTxtb.Name = "SellamountTxtb";
            SellamountTxtb.Size = new Size(103, 23);
            SellamountTxtb.TabIndex = 13;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10F);
            label9.Location = new Point(102, 250);
            label9.Name = "label9";
            label9.Size = new Size(44, 19);
            label9.TabIndex = 12;
            label9.Text = "จำนวน";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F);
            label8.Location = new Point(102, 221);
            label8.Name = "label8";
            label8.Size = new Size(44, 19);
            label8.TabIndex = 11;
            label8.Text = "จำนวน";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F);
            label7.Location = new Point(102, 192);
            label7.Name = "label7";
            label7.Size = new Size(44, 19);
            label7.TabIndex = 10;
            label7.Text = "จำนวน";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.Location = new Point(102, 161);
            label6.Name = "label6";
            label6.Size = new Size(44, 19);
            label6.TabIndex = 9;
            label6.Text = "จำนวน";
            // 
            // itembrandCombx
            // 
            itembrandCombx.FormattingEnabled = true;
            itembrandCombx.Items.AddRange(new object[] { "Nike", "Adidas", "Jordan Brand", "Under Armour", "Puma", "Reebok", "New Balance", "Converse", "Anta", "Li-Ning", "Peak", "361°", "ASICS", "AND1", "Fila", "Rigorer", "Xtep", "Warrior", "Skechers" });
            itembrandCombx.Location = new Point(121, 56);
            itembrandCombx.Name = "itembrandCombx";
            itembrandCombx.RightToLeft = RightToLeft.No;
            itembrandCombx.Size = new Size(134, 23);
            itembrandCombx.TabIndex = 2;
            // 
            // itemamountTxtb
            // 
            itemamountTxtb.Location = new Point(121, 117);
            itemamountTxtb.Name = "itemamountTxtb";
            itemamountTxtb.Size = new Size(134, 23);
            itemamountTxtb.TabIndex = 8;
            // 
            // itempriceTxtb
            // 
            itempriceTxtb.Location = new Point(121, 86);
            itempriceTxtb.Name = "itempriceTxtb";
            itempriceTxtb.Size = new Size(134, 23);
            itempriceTxtb.TabIndex = 7;
            // 
            // itemnameTxtb
            // 
            itemnameTxtb.Location = new Point(121, 28);
            itemnameTxtb.Name = "itemnameTxtb";
            itemnameTxtb.Size = new Size(134, 23);
            itemnameTxtb.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(18, 121);
            label5.Name = "label5";
            label5.Size = new Size(74, 19);
            label5.TabIndex = 4;
            label5.Text = "จำนวนสินค้า";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(18, 90);
            label4.Name = "label4";
            label4.Size = new Size(35, 19);
            label4.TabIndex = 3;
            label4.Text = "ราคา";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(18, 32);
            label2.Name = "label2";
            label2.Size = new Size(54, 19);
            label2.TabIndex = 0;
            label2.Text = "ชื่อสินค้า";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(18, 60);
            label3.Name = "label3";
            label3.Size = new Size(46, 19);
            label3.TabIndex = 2;
            label3.Text = "แบรนด์";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(297, 397);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(491, 41);
            dataGridView1.TabIndex = 2;
     // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private TextBox itemamountTxtb;
        private TextBox itempriceTxtb;
        private TextBox itemnameTxtb;
        private Label label5;
        private Label label4;
        private Label label2;
        private Label label3;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private ComboBox itembrandCombx;
        private Button showallbutton;
        private Button searchTxtb;
        private Button clearTxtb;
        private Button deletebutton;
        private TextBox textBox7;
        private TextBox exportamountTxtb;
        private TextBox importamountTxtb;
        private TextBox SellamountTxtb;
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;
        private DataGridView dataGridView1;
    }
}
