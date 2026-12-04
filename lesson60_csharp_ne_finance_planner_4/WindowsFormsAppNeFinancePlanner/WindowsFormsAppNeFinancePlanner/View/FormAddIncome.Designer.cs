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
            this.dateTimePickerOccurredAt = new System.Windows.Forms.DateTimePicker();
            this.comboBoxCategory = new System.Windows.Forms.ComboBox();
            this.buttonEditCategories = new System.Windows.Forms.Button();
            this.textBoxMoney = new System.Windows.Forms.TextBox();
            this.richTextBoxComment = new System.Windows.Forms.RichTextBox();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonAddIncome = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 20);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Дата и время";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 86);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Категория дохода";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 163);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Сумма, руб.";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 234);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(208, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Комментарий (необязательно)";
            // 
            // dateTimePickerOccurredAt
            // 
            this.dateTimePickerOccurredAt.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            this.dateTimePickerOccurredAt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerOccurredAt.Location = new System.Drawing.Point(19, 45);
            this.dateTimePickerOccurredAt.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dateTimePickerOccurredAt.Name = "dateTimePickerOccurredAt";
            this.dateTimePickerOccurredAt.Size = new System.Drawing.Size(351, 22);
            this.dateTimePickerOccurredAt.TabIndex = 4;
            // 
            // comboBoxCategory
            // 
            this.comboBoxCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxCategory.FormattingEnabled = true;
            this.comboBoxCategory.Location = new System.Drawing.Point(19, 112);
            this.comboBoxCategory.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.comboBoxCategory.Name = "comboBoxCategory";
            this.comboBoxCategory.Size = new System.Drawing.Size(247, 24);
            this.comboBoxCategory.TabIndex = 5;
            // 
            // buttonEditCategories
            // 
            this.buttonEditCategories.Location = new System.Drawing.Point(292, 112);
            this.buttonEditCategories.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonEditCategories.Name = "buttonEditCategories";
            this.buttonEditCategories.Size = new System.Drawing.Size(158, 55);
            this.buttonEditCategories.TabIndex = 6;
            this.buttonEditCategories.Text = "Редактировать категории";
            this.buttonEditCategories.UseVisualStyleBackColor = true;
            this.buttonEditCategories.Click += new System.EventHandler(this.buttonEditCategories_Click);
            // 
            // textBoxMoney
            // 
            this.textBoxMoney.Location = new System.Drawing.Point(19, 191);
            this.textBoxMoney.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.textBoxMoney.Name = "textBoxMoney";
            this.textBoxMoney.Size = new System.Drawing.Size(206, 22);
            this.textBoxMoney.TabIndex = 7;
            // 
            // richTextBoxComment
            // 
            this.richTextBoxComment.Location = new System.Drawing.Point(19, 262);
            this.richTextBoxComment.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.richTextBoxComment.Name = "richTextBoxComment";
            this.richTextBoxComment.Size = new System.Drawing.Size(440, 116);
            this.richTextBoxComment.TabIndex = 8;
            this.richTextBoxComment.Text = "";
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(201, 402);
            this.buttonCancel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(85, 41);
            this.buttonCancel.TabIndex = 9;
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // buttonAddIncome
            // 
            this.buttonAddIncome.Location = new System.Drawing.Point(289, 402);
            this.buttonAddIncome.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonAddIncome.Name = "buttonAddIncome";
            this.buttonAddIncome.Size = new System.Drawing.Size(168, 41);
            this.buttonAddIncome.TabIndex = 10;
            this.buttonAddIncome.Text = "Добавить доход";
            this.buttonAddIncome.UseVisualStyleBackColor = true;
            this.buttonAddIncome.Click += new System.EventHandler(this.buttonAddIncome_Click);
            // 
            // FormAddIncome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(478, 451);
            this.Controls.Add(this.buttonAddIncome);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.richTextBoxComment);
            this.Controls.Add(this.textBoxMoney);
            this.Controls.Add(this.buttonEditCategories);
            this.Controls.Add(this.comboBoxCategory);
            this.Controls.Add(this.dateTimePickerOccurredAt);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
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
        private System.Windows.Forms.Button buttonEditCategories;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonAddIncome;
        internal System.Windows.Forms.DateTimePicker dateTimePickerOccurredAt;
        internal System.Windows.Forms.ComboBox comboBoxCategory;
        internal System.Windows.Forms.TextBox textBoxMoney;
        internal System.Windows.Forms.RichTextBox richTextBoxComment;
    }
}