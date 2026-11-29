namespace WindowsFormsAppNeFinancePlanner.View
{
    partial class FormAddIncome
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dateTimePickerOccuredAt = new System.Windows.Forms.DateTimePicker();
            this.comboBoxCategory = new System.Windows.Forms.ComboBox();
            this.buttonEditCategories = new System.Windows.Forms.Button();
            this.textBoxMoney = new System.Windows.Forms.TextBox();
            this.richTextBoxComment = new System.Windows.Forms.RichTextBox();
            this.buttonAddIncome = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Дата и время";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(22, 144);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Категория дохода";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(22, 237);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Сумма, руб";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(22, 317);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(208, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Комментарий (необязательно)";
            // 
            // dateTimePickerOccuredAt
            // 
            this.dateTimePickerOccuredAt.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            this.dateTimePickerOccuredAt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerOccuredAt.Location = new System.Drawing.Point(25, 57);
            this.dateTimePickerOccuredAt.Name = "dateTimePickerOccuredAt";
            this.dateTimePickerOccuredAt.Size = new System.Drawing.Size(331, 22);
            this.dateTimePickerOccuredAt.TabIndex = 4;
            // 
            // comboBoxCategory
            // 
            this.comboBoxCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxCategory.FormattingEnabled = true;
            this.comboBoxCategory.Location = new System.Drawing.Point(25, 160);
            this.comboBoxCategory.Name = "comboBoxCategory";
            this.comboBoxCategory.Size = new System.Drawing.Size(183, 24);
            this.comboBoxCategory.TabIndex = 5;
            // 
            // buttonEditCategories
            // 
            this.buttonEditCategories.Location = new System.Drawing.Point(226, 144);
            this.buttonEditCategories.Name = "buttonEditCategories";
            this.buttonEditCategories.Size = new System.Drawing.Size(182, 55);
            this.buttonEditCategories.TabIndex = 6;
            this.buttonEditCategories.Text = "редактировать категории";
            this.buttonEditCategories.UseVisualStyleBackColor = true;
            // 
            // textBoxMoney
            // 
            this.textBoxMoney.Location = new System.Drawing.Point(25, 267);
            this.textBoxMoney.Name = "textBoxMoney";
            this.textBoxMoney.Size = new System.Drawing.Size(183, 22);
            this.textBoxMoney.TabIndex = 7;
            // 
            // richTextBoxComment
            // 
            this.richTextBoxComment.Location = new System.Drawing.Point(25, 336);
            this.richTextBoxComment.Name = "richTextBoxComment";
            this.richTextBoxComment.Size = new System.Drawing.Size(428, 98);
            this.richTextBoxComment.TabIndex = 8;
            this.richTextBoxComment.Text = "";
            // 
            // buttonAddIncome
            // 
            this.buttonAddIncome.Location = new System.Drawing.Point(34, 469);
            this.buttonAddIncome.Name = "buttonAddIncome";
            this.buttonAddIncome.Size = new System.Drawing.Size(112, 52);
            this.buttonAddIncome.TabIndex = 9;
            this.buttonAddIncome.Text = "добавить доход";
            this.buttonAddIncome.UseVisualStyleBackColor = true;
            this.buttonAddIncome.Click += new System.EventHandler(this.buttonAddIncome_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(201, 469);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(90, 52);
            this.buttonCancel.TabIndex = 10;
            this.buttonCancel.Text = "отмена";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // FormAddIncome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(590, 533);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonAddIncome);
            this.Controls.Add(this.richTextBoxComment);
            this.Controls.Add(this.textBoxMoney);
            this.Controls.Add(this.buttonEditCategories);
            this.Controls.Add(this.comboBoxCategory);
            this.Controls.Add(this.dateTimePickerOccuredAt);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FormAddIncome";
            this.Text = "FormAddIncome";
            this.Load += new System.EventHandler(this.FormAddIncome_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        internal System.Windows.Forms.DateTimePicker dateTimePickerOccuredAt;
        internal System.Windows.Forms.ComboBox comboBoxCategory;
        internal System.Windows.Forms.Button buttonEditCategories;
        internal System.Windows.Forms.TextBox textBoxMoney;
        internal System.Windows.Forms.RichTextBox richTextBoxComment;
        internal System.Windows.Forms.Button buttonAddIncome;
        internal System.Windows.Forms.Button buttonCancel;
    }
}