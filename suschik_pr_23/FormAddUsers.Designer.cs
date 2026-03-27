namespace suschik_pr_23
{
    partial class Form2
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
            this.components = new System.ComponentModel.Container();
            this.ButtonExit = new System.Windows.Forms.Button();
            this.labelTitle = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Logintb = new System.Windows.Forms.TextBox();
            this.Passwordtb = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.PasswordRepeattb = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Emailtb = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.Nametb = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.Surnametb = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.RoleComboBox = new System.Windows.Forms.ComboBox();
            this.ManRadioBtn = new System.Windows.Forms.RadioButton();
            this.WomanRadioBtn = new System.Windows.Forms.RadioButton();
            this.label9 = new System.Windows.Forms.Label();
            this.ButtonAdd = new System.Windows.Forms.Button();
            this.bindingSourceRole = new System.Windows.Forms.BindingSource(this.components);
            this.PhoneNumtb = new System.Windows.Forms.MaskedTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceRole)).BeginInit();
            this.SuspendLayout();
            // 
            // ButtonExit
            // 
            this.ButtonExit.Location = new System.Drawing.Point(13, 13);
            this.ButtonExit.Name = "ButtonExit";
            this.ButtonExit.Size = new System.Drawing.Size(75, 23);
            this.ButtonExit.TabIndex = 0;
            this.ButtonExit.Text = "Назад";
            this.ButtonExit.UseVisualStyleBackColor = true;
            this.ButtonExit.Click += new System.EventHandler(this.ButtonExit_Click);
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Location = new System.Drawing.Point(175, 31);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(176, 13);
            this.labelTitle.TabIndex = 1;
            this.labelTitle.Text = "Добавление новго пользователя";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 84);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Логин";
            // 
            // Logintb
            // 
            this.Logintb.Location = new System.Drawing.Point(110, 81);
            this.Logintb.Name = "Logintb";
            this.Logintb.Size = new System.Drawing.Size(100, 20);
            this.Logintb.TabIndex = 3;
            // 
            // Passwordtb
            // 
            this.Passwordtb.Location = new System.Drawing.Point(110, 107);
            this.Passwordtb.Name = "Passwordtb";
            this.Passwordtb.PasswordChar = '*';
            this.Passwordtb.Size = new System.Drawing.Size(100, 20);
            this.Passwordtb.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Пароль";
            // 
            // PasswordRepeattb
            // 
            this.PasswordRepeattb.Location = new System.Drawing.Point(110, 133);
            this.PasswordRepeattb.Name = "PasswordRepeattb";
            this.PasswordRepeattb.PasswordChar = '*';
            this.PasswordRepeattb.Size = new System.Drawing.Size(100, 20);
            this.PasswordRepeattb.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 136);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Повтор пароля";
            // 
            // Emailtb
            // 
            this.Emailtb.Location = new System.Drawing.Point(110, 159);
            this.Emailtb.Name = "Emailtb";
            this.Emailtb.Size = new System.Drawing.Size(100, 20);
            this.Emailtb.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(21, 162);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Эл. почта";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(21, 188);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Телефон";
            // 
            // Nametb
            // 
            this.Nametb.Location = new System.Drawing.Point(351, 84);
            this.Nametb.Name = "Nametb";
            this.Nametb.Size = new System.Drawing.Size(100, 20);
            this.Nametb.TabIndex = 13;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(279, 87);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(29, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "Имя";
            // 
            // Surnametb
            // 
            this.Surnametb.Location = new System.Drawing.Point(351, 110);
            this.Surnametb.Name = "Surnametb";
            this.Surnametb.Size = new System.Drawing.Size(100, 20);
            this.Surnametb.TabIndex = 15;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(279, 113);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(56, 13);
            this.label7.TabIndex = 14;
            this.label7.Text = "Фамилия";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(279, 136);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(32, 13);
            this.label8.TabIndex = 16;
            this.label8.Text = "Роль";
            // 
            // RoleComboBox
            // 
            this.RoleComboBox.DataSource = this.bindingSourceRole;
            this.RoleComboBox.DisplayMember = "Name";
            this.RoleComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.RoleComboBox.FormattingEnabled = true;
            this.RoleComboBox.Location = new System.Drawing.Point(351, 133);
            this.RoleComboBox.Name = "RoleComboBox";
            this.RoleComboBox.Size = new System.Drawing.Size(100, 21);
            this.RoleComboBox.TabIndex = 17;
            this.RoleComboBox.ValueMember = "ID";
            // 
            // ManRadioBtn
            // 
            this.ManRadioBtn.AutoSize = true;
            this.ManRadioBtn.Checked = true;
            this.ManRadioBtn.Location = new System.Drawing.Point(341, 162);
            this.ManRadioBtn.Name = "ManRadioBtn";
            this.ManRadioBtn.Size = new System.Drawing.Size(71, 17);
            this.ManRadioBtn.TabIndex = 18;
            this.ManRadioBtn.TabStop = true;
            this.ManRadioBtn.Text = "Мужской";
            this.ManRadioBtn.UseVisualStyleBackColor = true;
            // 
            // WomanRadioBtn
            // 
            this.WomanRadioBtn.AutoSize = true;
            this.WomanRadioBtn.Location = new System.Drawing.Point(418, 162);
            this.WomanRadioBtn.Name = "WomanRadioBtn";
            this.WomanRadioBtn.Size = new System.Drawing.Size(72, 17);
            this.WomanRadioBtn.TabIndex = 19;
            this.WomanRadioBtn.TabStop = true;
            this.WomanRadioBtn.Text = "Женский";
            this.WomanRadioBtn.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(278, 164);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(27, 13);
            this.label9.TabIndex = 20;
            this.label9.Text = "Пол";
            // 
            // ButtonAdd
            // 
            this.ButtonAdd.Location = new System.Drawing.Point(399, 202);
            this.ButtonAdd.Name = "ButtonAdd";
            this.ButtonAdd.Size = new System.Drawing.Size(75, 23);
            this.ButtonAdd.TabIndex = 21;
            this.ButtonAdd.Text = "Добавить";
            this.ButtonAdd.UseVisualStyleBackColor = true;
            this.ButtonAdd.Click += new System.EventHandler(this.ButtonAdd_Click);
            // 
            // bindingSourceRole
            // 
            this.bindingSourceRole.DataSource = typeof(suschik_pr_23.DB.Roles);
            // 
            // PhoneNumtb
            // 
            this.PhoneNumtb.Location = new System.Drawing.Point(110, 185);
            this.PhoneNumtb.Mask = "+7 (000) 000-00-00";
            this.PhoneNumtb.Name = "PhoneNumtb";
            this.PhoneNumtb.Size = new System.Drawing.Size(100, 20);
            this.PhoneNumtb.TabIndex = 22;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(517, 247);
            this.Controls.Add(this.PhoneNumtb);
            this.Controls.Add(this.ButtonAdd);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.WomanRadioBtn);
            this.Controls.Add(this.ManRadioBtn);
            this.Controls.Add(this.RoleComboBox);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.Surnametb);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.Nametb);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.Emailtb);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.PasswordRepeattb);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Passwordtb);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Logintb);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.ButtonExit);
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceRole)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button ButtonExit;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Logintb;
        private System.Windows.Forms.TextBox Passwordtb;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox PasswordRepeattb;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox Emailtb;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox Nametb;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox Surnametb;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox RoleComboBox;
        private System.Windows.Forms.RadioButton ManRadioBtn;
        private System.Windows.Forms.RadioButton WomanRadioBtn;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button ButtonAdd;
        private System.Windows.Forms.BindingSource bindingSourceRole;
        private System.Windows.Forms.MaskedTextBox PhoneNumtb;
    }
}