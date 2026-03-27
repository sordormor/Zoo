namespace Sem8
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
            this.Animal_list = new System.Windows.Forms.ListBox();
            this.NameBox = new System.Windows.Forms.TextBox();
            this.MassBox = new System.Windows.Forms.TextBox();
            this.SalaryBox = new System.Windows.Forms.TextBox();
            this.Createb = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.Species_list = new System.Windows.Forms.ListBox();
            this.Profession_list = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // Animal_list
            // 
            this.Animal_list.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Animal_list.FormattingEnabled = true;
            this.Animal_list.ItemHeight = 31;
            this.Animal_list.Location = new System.Drawing.Point(301, 12);
            this.Animal_list.Name = "Animal_list";
            this.Animal_list.Size = new System.Drawing.Size(1611, 283);
            this.Animal_list.TabIndex = 0;
            // 
            // NameBox
            // 
            this.NameBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.NameBox.Location = new System.Drawing.Point(12, 12);
            this.NameBox.Name = "NameBox";
            this.NameBox.Size = new System.Drawing.Size(198, 38);
            this.NameBox.TabIndex = 1;
            this.NameBox.Text = "Имя";
            // 
            // MassBox
            // 
            this.MassBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MassBox.Location = new System.Drawing.Point(12, 56);
            this.MassBox.Name = "MassBox";
            this.MassBox.Size = new System.Drawing.Size(198, 38);
            this.MassBox.TabIndex = 2;
            this.MassBox.Text = "Масса";
            // 
            // SalaryBox
            // 
            this.SalaryBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SalaryBox.Location = new System.Drawing.Point(12, 100);
            this.SalaryBox.Name = "SalaryBox";
            this.SalaryBox.Size = new System.Drawing.Size(198, 38);
            this.SalaryBox.TabIndex = 3;
            this.SalaryBox.Text = "Зарплата";
            this.SalaryBox.Visible = false;
            // 
            // Createb
            // 
            this.Createb.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Createb.Location = new System.Drawing.Point(12, 254);
            this.Createb.Name = "Createb";
            this.Createb.Size = new System.Drawing.Size(93, 35);
            this.Createb.TabIndex = 4;
            this.Createb.Text = "Создать";
            this.Createb.UseVisualStyleBackColor = true;
            this.Createb.Click += new System.EventHandler(this.Createb_Click);
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // Species_list
            // 
            this.Species_list.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Species_list.FormattingEnabled = true;
            this.Species_list.ItemHeight = 25;
            this.Species_list.Location = new System.Drawing.Point(12, 144);
            this.Species_list.Name = "Species_list";
            this.Species_list.Size = new System.Drawing.Size(116, 104);
            this.Species_list.TabIndex = 5;
            this.Species_list.SelectedIndexChanged += new System.EventHandler(this.Species_list_SelectedIndexChanged);
            // 
            // Profession_list
            // 
            this.Profession_list.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Profession_list.FormattingEnabled = true;
            this.Profession_list.ItemHeight = 25;
            this.Profession_list.Location = new System.Drawing.Point(134, 144);
            this.Profession_list.Name = "Profession_list";
            this.Profession_list.Size = new System.Drawing.Size(161, 104);
            this.Profession_list.TabIndex = 6;
            this.Profession_list.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 450);
            this.Controls.Add(this.Profession_list);
            this.Controls.Add(this.Species_list);
            this.Controls.Add(this.Createb);
            this.Controls.Add(this.SalaryBox);
            this.Controls.Add(this.MassBox);
            this.Controls.Add(this.NameBox);
            this.Controls.Add(this.Animal_list);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox Animal_list;
        private System.Windows.Forms.TextBox NameBox;
        private System.Windows.Forms.TextBox MassBox;
        private System.Windows.Forms.TextBox SalaryBox;
        private System.Windows.Forms.Button Createb;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ListBox Species_list;
        private System.Windows.Forms.ListBox Profession_list;
    }
}

