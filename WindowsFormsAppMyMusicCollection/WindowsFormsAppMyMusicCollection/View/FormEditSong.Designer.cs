namespace WindowsFormsAppMyMusicCollection.View
{
    partial class FormEditSong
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
            this.comboBoxEditArtist = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxEditTitle = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.comboBoxEditAlbum = new System.Windows.Forms.ComboBox();
            this.comboBoxEditGenre = new System.Windows.Forms.ComboBox();
            this.textBoxEditNote = new System.Windows.Forms.TextBox();
            this.buttonSaveEditedSong = new System.Windows.Forms.Button();
            this.buttonDeleteSong = new System.Windows.Forms.Button();
            this.buttonExitEditedSong = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Showcard Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(187)))), ((int)(((byte)(212)))));
            this.label1.Location = new System.Drawing.Point(12, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(170, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Edit song";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(187)))), ((int)(((byte)(212)))));
            this.label2.Location = new System.Drawing.Point(19, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 26);
            this.label2.TabIndex = 1;
            this.label2.Text = "Artist";
            // 
            // comboBoxEditArtist
            // 
            this.comboBoxEditArtist.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(42)))), ((int)(((byte)(66)))));
            this.comboBoxEditArtist.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxEditArtist.Font = new System.Drawing.Font("Showcard Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxEditArtist.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(237)))), ((int)(((byte)(247)))));
            this.comboBoxEditArtist.FormattingEnabled = true;
            this.comboBoxEditArtist.Location = new System.Drawing.Point(24, 115);
            this.comboBoxEditArtist.Name = "comboBoxEditArtist";
            this.comboBoxEditArtist.Size = new System.Drawing.Size(127, 25);
            this.comboBoxEditArtist.TabIndex = 11;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(187)))), ((int)(((byte)(212)))));
            this.label3.Location = new System.Drawing.Point(19, 162);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 26);
            this.label3.TabIndex = 12;
            this.label3.Text = "Title";
            // 
            // textBoxEditTitle
            // 
            this.textBoxEditTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(42)))), ((int)(((byte)(66)))));
            this.textBoxEditTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxEditTitle.Font = new System.Drawing.Font("Showcard Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxEditTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(237)))), ((int)(((byte)(247)))));
            this.textBoxEditTitle.Location = new System.Drawing.Point(24, 191);
            this.textBoxEditTitle.Name = "textBoxEditTitle";
            this.textBoxEditTitle.Size = new System.Drawing.Size(127, 24);
            this.textBoxEditTitle.TabIndex = 14;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(187)))), ((int)(((byte)(212)))));
            this.label4.Location = new System.Drawing.Point(19, 233);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 26);
            this.label4.TabIndex = 15;
            this.label4.Text = "album";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(187)))), ((int)(((byte)(212)))));
            this.label5.Location = new System.Drawing.Point(20, 309);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(80, 26);
            this.label5.TabIndex = 16;
            this.label5.Text = "genre";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(187)))), ((int)(((byte)(212)))));
            this.label6.Location = new System.Drawing.Point(20, 383);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(134, 26);
            this.label6.TabIndex = 17;
            this.label6.Text = "your note";
            // 
            // comboBoxEditAlbum
            // 
            this.comboBoxEditAlbum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(42)))), ((int)(((byte)(66)))));
            this.comboBoxEditAlbum.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxEditAlbum.Font = new System.Drawing.Font("Showcard Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxEditAlbum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(237)))), ((int)(((byte)(247)))));
            this.comboBoxEditAlbum.FormattingEnabled = true;
            this.comboBoxEditAlbum.Location = new System.Drawing.Point(24, 262);
            this.comboBoxEditAlbum.Name = "comboBoxEditAlbum";
            this.comboBoxEditAlbum.Size = new System.Drawing.Size(127, 25);
            this.comboBoxEditAlbum.TabIndex = 18;
            // 
            // comboBoxEditGenre
            // 
            this.comboBoxEditGenre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(42)))), ((int)(((byte)(66)))));
            this.comboBoxEditGenre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxEditGenre.Font = new System.Drawing.Font("Showcard Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxEditGenre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(237)))), ((int)(((byte)(247)))));
            this.comboBoxEditGenre.FormattingEnabled = true;
            this.comboBoxEditGenre.Location = new System.Drawing.Point(25, 338);
            this.comboBoxEditGenre.Name = "comboBoxEditGenre";
            this.comboBoxEditGenre.Size = new System.Drawing.Size(127, 25);
            this.comboBoxEditGenre.TabIndex = 19;
            // 
            // textBoxEditNote
            // 
            this.textBoxEditNote.Location = new System.Drawing.Point(19, 412);
            this.textBoxEditNote.Multiline = true;
            this.textBoxEditNote.Name = "textBoxEditNote";
            this.textBoxEditNote.Size = new System.Drawing.Size(449, 98);
            this.textBoxEditNote.TabIndex = 20;
            // 
            // buttonSaveEditedSong
            // 
            this.buttonSaveEditedSong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(87)))), ((int)(((byte)(229)))));
            this.buttonSaveEditedSong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSaveEditedSong.FlatAppearance.BorderSize = 0;
            this.buttonSaveEditedSong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSaveEditedSong.Font = new System.Drawing.Font("Showcard Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSaveEditedSong.Location = new System.Drawing.Point(19, 526);
            this.buttonSaveEditedSong.Name = "buttonSaveEditedSong";
            this.buttonSaveEditedSong.Size = new System.Drawing.Size(223, 43);
            this.buttonSaveEditedSong.TabIndex = 22;
            this.buttonSaveEditedSong.Text = "Save";
            this.buttonSaveEditedSong.UseVisualStyleBackColor = false;
            this.buttonSaveEditedSong.Click += new System.EventHandler(this.buttonSaveEditedSong_Click);
            // 
            // buttonDeleteSong
            // 
            this.buttonDeleteSong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(87)))), ((int)(((byte)(112)))));
            this.buttonDeleteSong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonDeleteSong.FlatAppearance.BorderSize = 0;
            this.buttonDeleteSong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDeleteSong.Font = new System.Drawing.Font("Showcard Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonDeleteSong.Location = new System.Drawing.Point(248, 526);
            this.buttonDeleteSong.Name = "buttonDeleteSong";
            this.buttonDeleteSong.Size = new System.Drawing.Size(220, 43);
            this.buttonDeleteSong.TabIndex = 23;
            this.buttonDeleteSong.Text = "Delete";
            this.buttonDeleteSong.UseVisualStyleBackColor = false;
            this.buttonDeleteSong.Click += new System.EventHandler(this.buttonDeleteSong_Click);
            // 
            // buttonExitEditedSong
            // 
            this.buttonExitEditedSong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(87)))), ((int)(((byte)(229)))));
            this.buttonExitEditedSong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonExitEditedSong.FlatAppearance.BorderSize = 0;
            this.buttonExitEditedSong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonExitEditedSong.Font = new System.Drawing.Font("Showcard Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonExitEditedSong.Location = new System.Drawing.Point(19, 584);
            this.buttonExitEditedSong.Name = "buttonExitEditedSong";
            this.buttonExitEditedSong.Size = new System.Drawing.Size(449, 43);
            this.buttonExitEditedSong.TabIndex = 24;
            this.buttonExitEditedSong.Text = "Exit";
            this.buttonExitEditedSong.UseVisualStyleBackColor = false;
            this.buttonExitEditedSong.Click += new System.EventHandler(this.buttonExitEditedSong_Click);
            // 
            // FormEditSong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(38)))));
            this.ClientSize = new System.Drawing.Size(488, 639);
            this.Controls.Add(this.buttonExitEditedSong);
            this.Controls.Add(this.buttonDeleteSong);
            this.Controls.Add(this.buttonSaveEditedSong);
            this.Controls.Add(this.textBoxEditNote);
            this.Controls.Add(this.comboBoxEditGenre);
            this.Controls.Add(this.comboBoxEditAlbum);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBoxEditTitle);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.comboBoxEditArtist);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Showcard Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(237)))), ((int)(((byte)(247)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormEditSong";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit Song";
            this.Load += new System.EventHandler(this.FormEditSong_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.ComboBox comboBoxEditArtist;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.TextBox textBoxEditTitle;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        public System.Windows.Forms.ComboBox comboBoxEditAlbum;
        public System.Windows.Forms.ComboBox comboBoxEditGenre;
        public System.Windows.Forms.TextBox textBoxEditNote;
        private System.Windows.Forms.Button buttonSaveEditedSong;
        private System.Windows.Forms.Button buttonDeleteSong;
        private System.Windows.Forms.Button buttonExitEditedSong;
    }
}