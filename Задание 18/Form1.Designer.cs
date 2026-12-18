namespace Задание_18
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.TaskOne = new System.Windows.Forms.GroupBox();
            this.InitialData = new System.Windows.Forms.GroupBox();
            this.Result = new System.Windows.Forms.GroupBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.Conclusion = new System.Windows.Forms.Button();
            this.Exit = new System.Windows.Forms.Button();
            this.Xdata = new System.Windows.Forms.Label();
            this.Ydata = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.файлToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.справкаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.вычислитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.очиститьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выходToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.оПрограммеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.Zdata = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.TaskOne.SuspendLayout();
            this.InitialData.SuspendLayout();
            this.Result.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // TaskOne
            // 
            this.TaskOne.Controls.Add(this.pictureBox1);
            this.TaskOne.Location = new System.Drawing.Point(17, 27);
            this.TaskOne.Name = "TaskOne";
            this.TaskOne.Size = new System.Drawing.Size(767, 174);
            this.TaskOne.TabIndex = 0;
            this.TaskOne.TabStop = false;
            this.TaskOne.Text = "Task";
            // 
            // InitialData
            // 
            this.InitialData.Controls.Add(this.textBox2);
            this.InitialData.Controls.Add(this.textBox1);
            this.InitialData.Controls.Add(this.Ydata);
            this.InitialData.Controls.Add(this.Xdata);
            this.InitialData.Location = new System.Drawing.Point(18, 197);
            this.InitialData.Name = "InitialData";
            this.InitialData.Size = new System.Drawing.Size(323, 162);
            this.InitialData.TabIndex = 1;
            this.InitialData.TabStop = false;
            this.InitialData.Text = "Исходные данные";
            // 
            // Result
            // 
            this.Result.Controls.Add(this.textBox3);
            this.Result.Controls.Add(this.Zdata);
            this.Result.Location = new System.Drawing.Point(461, 197);
            this.Result.Name = "Result";
            this.Result.Size = new System.Drawing.Size(323, 162);
            this.Result.TabIndex = 2;
            this.Result.TabStop = false;
            this.Result.Text = "Результат";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::Задание_18.Properties.Resources.Снимок_экрана_2026_12_18_163643;
            this.pictureBox1.Location = new System.Drawing.Point(193, 67);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(398, 54);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // Conclusion
            // 
            this.Conclusion.Location = new System.Drawing.Point(100, 365);
            this.Conclusion.Name = "Conclusion";
            this.Conclusion.Size = new System.Drawing.Size(115, 47);
            this.Conclusion.TabIndex = 3;
            this.Conclusion.Text = "Вычислить";
            this.Conclusion.UseVisualStyleBackColor = true;
            // 
            // Exit
            // 
            this.Exit.Location = new System.Drawing.Point(580, 365);
            this.Exit.Name = "Exit";
            this.Exit.Size = new System.Drawing.Size(115, 47);
            this.Exit.TabIndex = 4;
            this.Exit.Text = "Выход";
            this.Exit.UseVisualStyleBackColor = true;
            this.Exit.Click += new System.EventHandler(this.Exit_Click);
            // 
            // Xdata
            // 
            this.Xdata.AutoSize = true;
            this.Xdata.Location = new System.Drawing.Point(62, 50);
            this.Xdata.Name = "Xdata";
            this.Xdata.Size = new System.Drawing.Size(14, 13);
            this.Xdata.TabIndex = 0;
            this.Xdata.Text = "X";
            // 
            // Ydata
            // 
            this.Ydata.AutoSize = true;
            this.Ydata.Location = new System.Drawing.Point(62, 96);
            this.Ydata.Name = "Ydata";
            this.Ydata.Size = new System.Drawing.Size(14, 13);
            this.Ydata.TabIndex = 1;
            this.Ydata.Text = "Y";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.файлToolStripMenuItem,
            this.справкаToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 5;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            this.файлToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.вычислитьToolStripMenuItem,
            this.toolStripMenuItem1,
            this.очиститьToolStripMenuItem,
            this.выходToolStripMenuItem});
            this.файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            this.файлToolStripMenuItem.Size = new System.Drawing.Size(48, 20);
            this.файлToolStripMenuItem.Text = "Файл";
            // 
            // справкаToolStripMenuItem
            // 
            this.справкаToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.оПрограммеToolStripMenuItem});
            this.справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            this.справкаToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.справкаToolStripMenuItem.Text = "Справка";
            // 
            // вычислитьToolStripMenuItem
            // 
            this.вычислитьToolStripMenuItem.Name = "вычислитьToolStripMenuItem";
            this.вычислитьToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.вычислитьToolStripMenuItem.Text = "Вычислить";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(177, 6);
            // 
            // очиститьToolStripMenuItem
            // 
            this.очиститьToolStripMenuItem.Name = "очиститьToolStripMenuItem";
            this.очиститьToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.очиститьToolStripMenuItem.Text = "Очистить";
            this.очиститьToolStripMenuItem.Click += new System.EventHandler(this.очиститьToolStripMenuItem_Click);
            // 
            // выходToolStripMenuItem
            // 
            this.выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            this.выходToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.выходToolStripMenuItem.Text = "Выход";
            // 
            // оПрограммеToolStripMenuItem
            // 
            this.оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            this.оПрограммеToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.оПрограммеToolStripMenuItem.Text = "О программе";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(82, 47);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(171, 20);
            this.textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(82, 93);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(171, 20);
            this.textBox2.TabIndex = 3;
            // 
            // Zdata
            // 
            this.Zdata.AutoSize = true;
            this.Zdata.Location = new System.Drawing.Point(56, 65);
            this.Zdata.Name = "Zdata";
            this.Zdata.Size = new System.Drawing.Size(14, 13);
            this.Zdata.TabIndex = 0;
            this.Zdata.Text = "Z";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(76, 62);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(171, 20);
            this.textBox3.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Exit);
            this.Controls.Add(this.Conclusion);
            this.Controls.Add(this.Result);
            this.Controls.Add(this.InitialData);
            this.Controls.Add(this.TaskOne);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.TaskOne.ResumeLayout(false);
            this.InitialData.ResumeLayout(false);
            this.InitialData.PerformLayout();
            this.Result.ResumeLayout(false);
            this.Result.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox TaskOne;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox InitialData;
        private System.Windows.Forms.GroupBox Result;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label Ydata;
        private System.Windows.Forms.Label Xdata;
        private System.Windows.Forms.Button Conclusion;
        private System.Windows.Forms.Button Exit;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem файлToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem вычислитьToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem очиститьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem справкаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem выходToolStripMenuItem;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label Zdata;
        private System.Windows.Forms.ToolStripMenuItem оПрограммеToolStripMenuItem;
    }
}

