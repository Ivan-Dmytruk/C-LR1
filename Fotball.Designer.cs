namespace lr1_3
{
    partial class Fotball
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            button1 = new Button();
            dataGridView1 = new DataGridView();
            Surname = new DataGridViewTextBoxColumn();
            NameColumn = new DataGridViewTextBoxColumn();
            Position = new DataGridViewTextBoxColumn();
            Salary = new DataGridViewTextBoxColumn();
            Salarytext = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            menuStrip1 = new MenuStrip();
            роботаЗПолямиToolStripMenuItem = new ToolStripMenuItem();
            роботаЗФайламиToolStripMenuItem = new ToolStripMenuItem();
            tabPage2 = new TabPage();
            menuStrip2 = new MenuStrip();
            додатиПерсонуToolStripMenuItem = new ToolStripMenuItem();
            видалитиПерсонуToolStripMenuItem = new ToolStripMenuItem();
            видалитиВсіхToolStripMenuItem = new ToolStripMenuItem();
            змінитиПосадуПерсониToolStripMenuItem = new ToolStripMenuItem();
            загрузитиЗФайлаToolStripMenuItem = new ToolStripMenuItem();
            зберегтиУФайлToolStripMenuItem = new ToolStripMenuItem();
            пошукЗаКритеріямиToolStripMenuItem = new ToolStripMenuItem();
            заПрізвищемToolStripMenuItem = new ToolStripMenuItem();
            посадоюToolStripMenuItem = new ToolStripMenuItem();
            заОкладомToolStripMenuItem = new ToolStripMenuItem();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridView2 = new DataGridView();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            файлToolStripMenuItem = new ToolStripMenuItem();
            читанняЗФайлуToolStripMenuItem = new ToolStripMenuItem();
            записУФайлToolStripMenuItem = new ToolStripMenuItem();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            menuStrip1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 27);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 1;
            label1.Text = "Прізвище";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(30, 61);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(87, 27);
            textBox1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 102);
            label2.Name = "label2";
            label2.Size = new Size(35, 20);
            label2.TabIndex = 3;
            label2.Text = "Ім'я";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 166);
            label3.Name = "label3";
            label3.Size = new Size(60, 20);
            label3.TabIndex = 4;
            label3.Text = "Посада";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 227);
            label4.Name = "label4";
            label4.Size = new Size(51, 20);
            label4.TabIndex = 5;
            label4.Text = "Оклад";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(12, 6);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(918, 454);
            tabControl1.TabIndex = 6;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(button1);
            tabPage1.Controls.Add(dataGridView1);
            tabPage1.Controls.Add(Salarytext);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(textBox3);
            tabPage1.Controls.Add(textBox1);
            tabPage1.Controls.Add(textBox2);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(menuStrip1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(910, 421);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Загальна інформація";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(27, 303);
            button1.Name = "button1";
            button1.Size = new Size(124, 33);
            button1.TabIndex = 12;
            button1.Text = "Ввести";
            button1.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Surname, NameColumn, Position, Salary });
            dataGridView1.Location = new Point(305, 15);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(602, 370);
            dataGridView1.TabIndex = 10;
            // 
            // Surname
            // 
            Surname.HeaderText = "Прізвище";
            Surname.MinimumWidth = 6;
            Surname.Name = "Surname";
            Surname.Width = 175;
            // 
            // NameColumn
            // 
            NameColumn.HeaderText = "Ім'я";
            NameColumn.MinimumWidth = 6;
            NameColumn.Name = "NameColumn";
            NameColumn.Width = 125;
            // 
            // Position
            // 
            Position.HeaderText = "Посада";
            Position.MinimumWidth = 6;
            Position.Name = "Position";
            Position.Width = 125;
            // 
            // Salary
            // 
            Salary.HeaderText = "Оклад";
            Salary.MinimumWidth = 6;
            Salary.Name = "Salary";
            Salary.Width = 125;
            // 
            // Salarytext
            // 
            Salarytext.Location = new Point(30, 250);
            Salarytext.Name = "Salarytext";
            Salarytext.Size = new Size(87, 27);
            Salarytext.TabIndex = 9;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(30, 197);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(87, 27);
            textBox3.TabIndex = 8;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(30, 125);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(87, 27);
            textBox2.TabIndex = 7;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { роботаЗПолямиToolStripMenuItem, роботаЗФайламиToolStripMenuItem, файлToolStripMenuItem });
            menuStrip1.Location = new Point(3, 3);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(904, 28);
            menuStrip1.TabIndex = 11;
            menuStrip1.Text = "menuStrip1";
            // 
            // роботаЗПолямиToolStripMenuItem
            // 
            роботаЗПолямиToolStripMenuItem.Name = "роботаЗПолямиToolStripMenuItem";
            роботаЗПолямиToolStripMenuItem.Size = new Size(14, 24);
            // 
            // роботаЗФайламиToolStripMenuItem
            // 
            роботаЗФайламиToolStripMenuItem.Name = "роботаЗФайламиToolStripMenuItem";
            роботаЗФайламиToolStripMenuItem.Size = new Size(14, 24);
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dataGridView2);
            tabPage2.Controls.Add(menuStrip2);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(910, 421);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Вибірка";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // menuStrip2
            // 
            menuStrip2.ImageScalingSize = new Size(20, 20);
            menuStrip2.Location = new Point(3, 3);
            menuStrip2.Name = "menuStrip2";
            menuStrip2.Size = new Size(904, 24);
            menuStrip2.TabIndex = 1;
            // 
            // додатиПерсонуToolStripMenuItem
            // 
            додатиПерсонуToolStripMenuItem.Name = "додатиПерсонуToolStripMenuItem";
            додатиПерсонуToolStripMenuItem.Size = new Size(32, 19);
            // 
            // видалитиПерсонуToolStripMenuItem
            // 
            видалитиПерсонуToolStripMenuItem.Name = "видалитиПерсонуToolStripMenuItem";
            видалитиПерсонуToolStripMenuItem.Size = new Size(32, 19);
            // 
            // видалитиВсіхToolStripMenuItem
            // 
            видалитиВсіхToolStripMenuItem.Name = "видалитиВсіхToolStripMenuItem";
            видалитиВсіхToolStripMenuItem.Size = new Size(32, 19);
            // 
            // змінитиПосадуПерсониToolStripMenuItem
            // 
            змінитиПосадуПерсониToolStripMenuItem.Name = "змінитиПосадуПерсониToolStripMenuItem";
            змінитиПосадуПерсониToolStripMenuItem.Size = new Size(32, 19);
            // 
            // загрузитиЗФайлаToolStripMenuItem
            // 
            загрузитиЗФайлаToolStripMenuItem.Name = "загрузитиЗФайлаToolStripMenuItem";
            загрузитиЗФайлаToolStripMenuItem.Size = new Size(32, 19);
            // 
            // зберегтиУФайлToolStripMenuItem
            // 
            зберегтиУФайлToolStripMenuItem.Name = "зберегтиУФайлToolStripMenuItem";
            зберегтиУФайлToolStripMenuItem.Size = new Size(32, 19);
            // 
            // пошукЗаКритеріямиToolStripMenuItem
            // 
            пошукЗаКритеріямиToolStripMenuItem.Name = "пошукЗаКритеріямиToolStripMenuItem";
            пошукЗаКритеріямиToolStripMenuItem.Size = new Size(32, 19);
            // 
            // заПрізвищемToolStripMenuItem
            // 
            заПрізвищемToolStripMenuItem.Name = "заПрізвищемToolStripMenuItem";
            заПрізвищемToolStripMenuItem.Size = new Size(32, 19);
            // 
            // посадоюToolStripMenuItem
            // 
            посадоюToolStripMenuItem.Name = "посадоюToolStripMenuItem";
            посадоюToolStripMenuItem.Size = new Size(32, 19);
            // 
            // заОкладомToolStripMenuItem
            // 
            заОкладомToolStripMenuItem.Name = "заОкладомToolStripMenuItem";
            заОкладомToolStripMenuItem.Size = new Size(32, 19);
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.Width = 125;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.Width = 125;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.Width = 125;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.Width = 125;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8 });
            dataGridView2.Location = new Point(293, 30);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(602, 370);
            dataGridView2.TabIndex = 11;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Прізвище";
            dataGridViewTextBoxColumn5.MinimumWidth = 6;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.Width = 175;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Ім'я";
            dataGridViewTextBoxColumn6.MinimumWidth = 6;
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.Width = 125;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.HeaderText = "Посада";
            dataGridViewTextBoxColumn7.MinimumWidth = 6;
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.Width = 125;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.HeaderText = "Оклад";
            dataGridViewTextBoxColumn8.MinimumWidth = 6;
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.Width = 125;
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { читанняЗФайлуToolStripMenuItem, записУФайлToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(59, 24);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // читанняЗФайлуToolStripMenuItem
            // 
            читанняЗФайлуToolStripMenuItem.Name = "читанняЗФайлуToolStripMenuItem";
            читанняЗФайлуToolStripMenuItem.Size = new Size(224, 26);
            читанняЗФайлуToolStripMenuItem.Text = "Читання з файлу";
            // 
            // записУФайлToolStripMenuItem
            // 
            записУФайлToolStripMenuItem.Name = "записУФайлToolStripMenuItem";
            записУФайлToolStripMenuItem.Size = new Size(224, 26);
            записУФайлToolStripMenuItem.Text = "Запис у файл";
            // 
            // Fotball
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(974, 488);
            Controls.Add(tabControl1);
            MainMenuStrip = menuStrip1;
            Name = "Fotball";
            Text = "Fotball";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TextBox Salarytext;
        private TextBox textBox3;
        private TextBox textBox2;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Surname;
        private DataGridViewTextBoxColumn NameColumn;
        private DataGridViewTextBoxColumn Position;
        private DataGridViewTextBoxColumn Salary;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem роботаЗПолямиToolStripMenuItem;
        private ToolStripMenuItem додатиПерсонуToolStripMenuItem;
        private ToolStripMenuItem видалитиПерсонуToolStripMenuItem;
        private ToolStripMenuItem видалитиВсіхToolStripMenuItem;
        private ToolStripMenuItem змінитиПосадуПерсониToolStripMenuItem;
        private ToolStripMenuItem роботаЗФайламиToolStripMenuItem;
        private ToolStripMenuItem загрузитиЗФайлаToolStripMenuItem;
        private ToolStripMenuItem зберегтиУФайлToolStripMenuItem;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private MenuStrip menuStrip2;
        private ToolStripMenuItem пошукЗаКритеріямиToolStripMenuItem;
        private ToolStripMenuItem заПрізвищемToolStripMenuItem;
        private ToolStripMenuItem посадоюToolStripMenuItem;
        private ToolStripMenuItem заОкладомToolStripMenuItem;
        private Button button1;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem читанняЗФайлуToolStripMenuItem;
        private ToolStripMenuItem записУФайлToolStripMenuItem;
        private DataGridView dataGridView2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
    }
}
