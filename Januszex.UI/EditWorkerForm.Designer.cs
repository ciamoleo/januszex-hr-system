namespace Januszex.UI
{
    partial class editWorkerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(editWorkerForm));
            headerLabel = new Label();
            chooseLabel = new Label();
            workerDropBox = new ComboBox();
            workerEditGroupBox = new GroupBox();
            label1 = new Label();
            baseSalaryTextBox = new TextBox();
            baseSalaryLabel = new Label();
            requiredLabel9 = new Label();
            requiredLabel10 = new Label();
            addressTextBox = new TextBox();
            addressLabel = new Label();
            requiredLabelInfo = new Label();
            requiredLabel8 = new Label();
            requiredLabel6 = new Label();
            requiredLabel7 = new Label();
            requiredLabel4 = new Label();
            requiredLabel5 = new Label();
            requiredLabel3 = new Label();
            requiredLabel2 = new Label();
            requiredLabel1 = new Label();
            onlyReadLabel = new Label();
            employmentTypeComboBox = new ComboBox();
            iBanTextBox = new TextBox();
            nationalityTextBox = new TextBox();
            cellphoneTextBox = new TextBox();
            cityTextBox = new TextBox();
            ageTextBox = new TextBox();
            surnameTextBox = new TextBox();
            nameTextBox = new TextBox();
            idTextBox = new TextBox();
            iBanLabel = new Label();
            employmentTypeLabel = new Label();
            nationalityLabel = new Label();
            cellphoneLabel = new Label();
            cityLabel = new Label();
            idWorkerLabel = new Label();
            ageLabel = new Label();
            surnameLabel = new Label();
            nameLabel = new Label();
            updateWorkerButton = new Button();
            addWorkerLinkLabel = new LinkLabel();
            workerEditGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // headerLabel
            // 
            headerLabel.AutoSize = true;
            headerLabel.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            headerLabel.ForeColor = Color.DarkOliveGreen;
            headerLabel.ImageAlign = ContentAlignment.TopLeft;
            headerLabel.Location = new Point(24, 22);
            headerLabel.Name = "headerLabel";
            headerLabel.Size = new Size(356, 47);
            headerLabel.TabIndex = 1;
            headerLabel.Text = "Edytuj Pracowników";
            // 
            // chooseLabel
            // 
            chooseLabel.AutoSize = true;
            chooseLabel.Font = new Font("Segoe UI", 20.25F, FontStyle.Italic, GraphicsUnit.Point, 238);
            chooseLabel.ForeColor = Color.DarkOliveGreen;
            chooseLabel.ImageAlign = ContentAlignment.TopLeft;
            chooseLabel.Location = new Point(24, 79);
            chooseLabel.Name = "chooseLabel";
            chooseLabel.Size = new Size(144, 37);
            chooseLabel.TabIndex = 2;
            chooseLabel.Text = "Pracownik:";
            // 
            // workerDropBox
            // 
            workerDropBox.FormattingEnabled = true;
            workerDropBox.Location = new Point(174, 91);
            workerDropBox.Name = "workerDropBox";
            workerDropBox.Size = new Size(149, 23);
            workerDropBox.TabIndex = 3;
            workerDropBox.SelectedIndexChanged += workerDropBox_SelectedIndexChanged;
            // 
            // workerEditGroupBox
            // 
            workerEditGroupBox.Controls.Add(label1);
            workerEditGroupBox.Controls.Add(baseSalaryTextBox);
            workerEditGroupBox.Controls.Add(baseSalaryLabel);
            workerEditGroupBox.Controls.Add(requiredLabel9);
            workerEditGroupBox.Controls.Add(requiredLabel10);
            workerEditGroupBox.Controls.Add(addressTextBox);
            workerEditGroupBox.Controls.Add(addressLabel);
            workerEditGroupBox.Controls.Add(requiredLabelInfo);
            workerEditGroupBox.Controls.Add(requiredLabel8);
            workerEditGroupBox.Controls.Add(requiredLabel6);
            workerEditGroupBox.Controls.Add(requiredLabel7);
            workerEditGroupBox.Controls.Add(requiredLabel4);
            workerEditGroupBox.Controls.Add(requiredLabel5);
            workerEditGroupBox.Controls.Add(requiredLabel3);
            workerEditGroupBox.Controls.Add(requiredLabel2);
            workerEditGroupBox.Controls.Add(requiredLabel1);
            workerEditGroupBox.Controls.Add(onlyReadLabel);
            workerEditGroupBox.Controls.Add(employmentTypeComboBox);
            workerEditGroupBox.Controls.Add(iBanTextBox);
            workerEditGroupBox.Controls.Add(nationalityTextBox);
            workerEditGroupBox.Controls.Add(cellphoneTextBox);
            workerEditGroupBox.Controls.Add(cityTextBox);
            workerEditGroupBox.Controls.Add(ageTextBox);
            workerEditGroupBox.Controls.Add(surnameTextBox);
            workerEditGroupBox.Controls.Add(nameTextBox);
            workerEditGroupBox.Controls.Add(idTextBox);
            workerEditGroupBox.Controls.Add(iBanLabel);
            workerEditGroupBox.Controls.Add(employmentTypeLabel);
            workerEditGroupBox.Controls.Add(nationalityLabel);
            workerEditGroupBox.Controls.Add(cellphoneLabel);
            workerEditGroupBox.Controls.Add(cityLabel);
            workerEditGroupBox.Controls.Add(idWorkerLabel);
            workerEditGroupBox.Controls.Add(ageLabel);
            workerEditGroupBox.Controls.Add(surnameLabel);
            workerEditGroupBox.Controls.Add(nameLabel);
            workerEditGroupBox.Location = new Point(24, 130);
            workerEditGroupBox.Name = "workerEditGroupBox";
            workerEditGroupBox.Size = new Size(667, 409);
            workerEditGroupBox.TabIndex = 5;
            workerEditGroupBox.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label1.ForeColor = Color.Firebrick;
            label1.Location = new Point(612, 345);
            label1.Name = "label1";
            label1.Size = new Size(12, 13);
            label1.TabIndex = 39;
            label1.Text = "*";
            // 
            // baseSalaryTextBox
            // 
            baseSalaryTextBox.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            baseSalaryTextBox.Location = new Point(236, 345);
            baseSalaryTextBox.Name = "baseSalaryTextBox";
            baseSalaryTextBox.Size = new Size(370, 22);
            baseSalaryTextBox.TabIndex = 38;
            // 
            // baseSalaryLabel
            // 
            baseSalaryLabel.AutoSize = true;
            baseSalaryLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            baseSalaryLabel.ForeColor = Color.DarkOliveGreen;
            baseSalaryLabel.ImageAlign = ContentAlignment.TopLeft;
            baseSalaryLabel.Location = new Point(6, 335);
            baseSalaryLabel.Name = "baseSalaryLabel";
            baseSalaryLabel.Size = new Size(194, 32);
            baseSalaryLabel.TabIndex = 37;
            baseSalaryLabel.Text = "Stawka Bazowa:";
            // 
            // requiredLabel9
            // 
            requiredLabel9.AutoSize = true;
            requiredLabel9.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            requiredLabel9.ForeColor = Color.Firebrick;
            requiredLabel9.Location = new Point(612, 189);
            requiredLabel9.Name = "requiredLabel9";
            requiredLabel9.Size = new Size(12, 13);
            requiredLabel9.TabIndex = 34;
            requiredLabel9.Text = "*";
            // 
            // requiredLabel10
            // 
            requiredLabel10.AutoSize = true;
            requiredLabel10.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            requiredLabel10.ForeColor = Color.Firebrick;
            requiredLabel10.Location = new Point(612, 318);
            requiredLabel10.Name = "requiredLabel10";
            requiredLabel10.Size = new Size(12, 13);
            requiredLabel10.TabIndex = 33;
            requiredLabel10.Text = "*";
            // 
            // addressTextBox
            // 
            addressTextBox.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            addressTextBox.Location = new Point(236, 182);
            addressTextBox.Name = "addressTextBox";
            addressTextBox.Size = new Size(370, 22);
            addressTextBox.TabIndex = 32;
            // 
            // addressLabel
            // 
            addressLabel.AutoSize = true;
            addressLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            addressLabel.ForeColor = Color.DarkOliveGreen;
            addressLabel.ImageAlign = ContentAlignment.TopLeft;
            addressLabel.Location = new Point(6, 175);
            addressLabel.Name = "addressLabel";
            addressLabel.Size = new Size(87, 32);
            addressLabel.TabIndex = 31;
            addressLabel.Text = "Adres:";
            // 
            // requiredLabelInfo
            // 
            requiredLabelInfo.AutoSize = true;
            requiredLabelInfo.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            requiredLabelInfo.ForeColor = Color.Firebrick;
            requiredLabelInfo.Location = new Point(544, 387);
            requiredLabelInfo.Name = "requiredLabelInfo";
            requiredLabelInfo.Size = new Size(80, 13);
            requiredLabelInfo.TabIndex = 30;
            requiredLabelInfo.Text = "* - Wymagane";
            // 
            // requiredLabel8
            // 
            requiredLabel8.AutoSize = true;
            requiredLabel8.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            requiredLabel8.ForeColor = Color.Firebrick;
            requiredLabel8.Location = new Point(612, 290);
            requiredLabel8.Name = "requiredLabel8";
            requiredLabel8.Size = new Size(12, 13);
            requiredLabel8.TabIndex = 29;
            requiredLabel8.Text = "*";
            // 
            // requiredLabel6
            // 
            requiredLabel6.AutoSize = true;
            requiredLabel6.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            requiredLabel6.ForeColor = Color.Firebrick;
            requiredLabel6.Location = new Point(612, 226);
            requiredLabel6.Name = "requiredLabel6";
            requiredLabel6.Size = new Size(12, 13);
            requiredLabel6.TabIndex = 29;
            requiredLabel6.Text = "*";
            // 
            // requiredLabel7
            // 
            requiredLabel7.AutoSize = true;
            requiredLabel7.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            requiredLabel7.ForeColor = Color.Firebrick;
            requiredLabel7.Location = new Point(612, 258);
            requiredLabel7.Name = "requiredLabel7";
            requiredLabel7.Size = new Size(12, 13);
            requiredLabel7.TabIndex = 28;
            requiredLabel7.Text = "*";
            // 
            // requiredLabel4
            // 
            requiredLabel4.AutoSize = true;
            requiredLabel4.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            requiredLabel4.ForeColor = Color.Firebrick;
            requiredLabel4.Location = new Point(612, 159);
            requiredLabel4.Name = "requiredLabel4";
            requiredLabel4.Size = new Size(12, 13);
            requiredLabel4.TabIndex = 29;
            requiredLabel4.Text = "*";
            // 
            // requiredLabel5
            // 
            requiredLabel5.AutoSize = true;
            requiredLabel5.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            requiredLabel5.ForeColor = Color.Firebrick;
            requiredLabel5.Location = new Point(535, 185);
            requiredLabel5.Name = "requiredLabel5";
            requiredLabel5.Size = new Size(12, 13);
            requiredLabel5.TabIndex = 28;
            requiredLabel5.Text = "*";
            // 
            // requiredLabel3
            // 
            requiredLabel3.AutoSize = true;
            requiredLabel3.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            requiredLabel3.ForeColor = Color.Firebrick;
            requiredLabel3.Location = new Point(612, 127);
            requiredLabel3.Name = "requiredLabel3";
            requiredLabel3.Size = new Size(12, 13);
            requiredLabel3.TabIndex = 28;
            requiredLabel3.Text = "*";
            // 
            // requiredLabel2
            // 
            requiredLabel2.AutoSize = true;
            requiredLabel2.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            requiredLabel2.ForeColor = Color.Firebrick;
            requiredLabel2.Location = new Point(612, 98);
            requiredLabel2.Name = "requiredLabel2";
            requiredLabel2.Size = new Size(12, 13);
            requiredLabel2.TabIndex = 27;
            requiredLabel2.Text = "*";
            // 
            // requiredLabel1
            // 
            requiredLabel1.AutoSize = true;
            requiredLabel1.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            requiredLabel1.ForeColor = Color.Firebrick;
            requiredLabel1.Location = new Point(612, 66);
            requiredLabel1.Name = "requiredLabel1";
            requiredLabel1.Size = new Size(12, 13);
            requiredLabel1.TabIndex = 26;
            requiredLabel1.Text = "*";
            // 
            // onlyReadLabel
            // 
            onlyReadLabel.AutoSize = true;
            onlyReadLabel.Font = new Font("Segoe UI Light", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            onlyReadLabel.ForeColor = SystemColors.ControlDark;
            onlyReadLabel.Location = new Point(541, 25);
            onlyReadLabel.Name = "onlyReadLabel";
            onlyReadLabel.Size = new Size(65, 13);
            onlyReadLabel.TabIndex = 25;
            onlyReadLabel.Text = "Tylko Odczyt";
            // 
            // employmentTypeComboBox
            // 
            employmentTypeComboBox.FormattingEnabled = true;
            employmentTypeComboBox.Items.AddRange(new object[] { "Umowa o pracę", "Umowa Zlecenie", "B2B" });
            employmentTypeComboBox.Location = new Point(236, 245);
            employmentTypeComboBox.Name = "employmentTypeComboBox";
            employmentTypeComboBox.Size = new Size(370, 23);
            employmentTypeComboBox.TabIndex = 23;
            // 
            // iBanTextBox
            // 
            iBanTextBox.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            iBanTextBox.Location = new Point(236, 309);
            iBanTextBox.Name = "iBanTextBox";
            iBanTextBox.Size = new Size(370, 22);
            iBanTextBox.TabIndex = 22;
            // 
            // nationalityTextBox
            // 
            nationalityTextBox.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            nationalityTextBox.Location = new Point(236, 281);
            nationalityTextBox.Name = "nationalityTextBox";
            nationalityTextBox.Size = new Size(370, 22);
            nationalityTextBox.TabIndex = 21;
            // 
            // cellphoneTextBox
            // 
            cellphoneTextBox.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            cellphoneTextBox.Location = new Point(236, 217);
            cellphoneTextBox.Name = "cellphoneTextBox";
            cellphoneTextBox.Size = new Size(370, 22);
            cellphoneTextBox.TabIndex = 19;
            // 
            // cityTextBox
            // 
            cityTextBox.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            cityTextBox.Location = new Point(236, 155);
            cityTextBox.Name = "cityTextBox";
            cityTextBox.Size = new Size(370, 22);
            cityTextBox.TabIndex = 18;
            // 
            // ageTextBox
            // 
            ageTextBox.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            ageTextBox.Location = new Point(236, 118);
            ageTextBox.Name = "ageTextBox";
            ageTextBox.Size = new Size(370, 22);
            ageTextBox.TabIndex = 17;
            // 
            // surnameTextBox
            // 
            surnameTextBox.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            surnameTextBox.Location = new Point(236, 89);
            surnameTextBox.Name = "surnameTextBox";
            surnameTextBox.Size = new Size(370, 22);
            surnameTextBox.TabIndex = 16;
            // 
            // nameTextBox
            // 
            nameTextBox.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            nameTextBox.Location = new Point(236, 57);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(370, 22);
            nameTextBox.TabIndex = 15;
            // 
            // idTextBox
            // 
            idTextBox.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            idTextBox.Location = new Point(236, 22);
            idTextBox.Name = "idTextBox";
            idTextBox.ReadOnly = true;
            idTextBox.Size = new Size(370, 22);
            idTextBox.TabIndex = 14;
            // 
            // iBanLabel
            // 
            iBanLabel.AutoSize = true;
            iBanLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            iBanLabel.ForeColor = Color.DarkOliveGreen;
            iBanLabel.ImageAlign = ContentAlignment.TopLeft;
            iBanLabel.Location = new Point(6, 303);
            iBanLabel.Name = "iBanLabel";
            iBanLabel.Size = new Size(80, 32);
            iBanLabel.TabIndex = 13;
            iBanLabel.Text = "IBAN:";
            // 
            // employmentTypeLabel
            // 
            employmentTypeLabel.AutoSize = true;
            employmentTypeLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            employmentTypeLabel.ForeColor = Color.DarkOliveGreen;
            employmentTypeLabel.ImageAlign = ContentAlignment.TopLeft;
            employmentTypeLabel.Location = new Point(6, 239);
            employmentTypeLabel.Name = "employmentTypeLabel";
            employmentTypeLabel.Size = new Size(168, 32);
            employmentTypeLabel.TabIndex = 12;
            employmentTypeLabel.Text = "Zatrudnienie:";
            // 
            // nationalityLabel
            // 
            nationalityLabel.AutoSize = true;
            nationalityLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            nationalityLabel.ForeColor = Color.DarkOliveGreen;
            nationalityLabel.ImageAlign = ContentAlignment.TopLeft;
            nationalityLabel.Location = new Point(6, 271);
            nationalityLabel.Name = "nationalityLabel";
            nationalityLabel.Size = new Size(165, 32);
            nationalityLabel.TabIndex = 12;
            nationalityLabel.Text = "Narodowość:";
            // 
            // cellphoneLabel
            // 
            cellphoneLabel.AutoSize = true;
            cellphoneLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            cellphoneLabel.ForeColor = Color.DarkOliveGreen;
            cellphoneLabel.ImageAlign = ContentAlignment.TopLeft;
            cellphoneLabel.Location = new Point(6, 207);
            cellphoneLabel.Name = "cellphoneLabel";
            cellphoneLabel.Size = new Size(105, 32);
            cellphoneLabel.TabIndex = 11;
            cellphoneLabel.Text = "Telefon:";
            // 
            // cityLabel
            // 
            cityLabel.AutoSize = true;
            cityLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            cityLabel.ForeColor = Color.DarkOliveGreen;
            cityLabel.ImageAlign = ContentAlignment.TopLeft;
            cityLabel.Location = new Point(6, 143);
            cityLabel.Name = "cityLabel";
            cityLabel.Size = new Size(99, 32);
            cityLabel.TabIndex = 10;
            cityLabel.Text = "Miasto:";
            // 
            // idWorkerLabel
            // 
            idWorkerLabel.AutoSize = true;
            idWorkerLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            idWorkerLabel.ForeColor = Color.DarkOliveGreen;
            idWorkerLabel.ImageAlign = ContentAlignment.TopLeft;
            idWorkerLabel.Location = new Point(6, 15);
            idWorkerLabel.Name = "idWorkerLabel";
            idWorkerLabel.Size = new Size(47, 32);
            idWorkerLabel.TabIndex = 9;
            idWorkerLabel.Text = "ID:";
            // 
            // ageLabel
            // 
            ageLabel.AutoSize = true;
            ageLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            ageLabel.ForeColor = Color.DarkOliveGreen;
            ageLabel.ImageAlign = ContentAlignment.TopLeft;
            ageLabel.Location = new Point(6, 111);
            ageLabel.Name = "ageLabel";
            ageLabel.Size = new Size(79, 32);
            ageLabel.TabIndex = 8;
            ageLabel.Text = "Wiek:";
            // 
            // surnameLabel
            // 
            surnameLabel.AutoSize = true;
            surnameLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            surnameLabel.ForeColor = Color.DarkOliveGreen;
            surnameLabel.ImageAlign = ContentAlignment.TopLeft;
            surnameLabel.Location = new Point(6, 79);
            surnameLabel.Name = "surnameLabel";
            surnameLabel.Size = new Size(130, 32);
            surnameLabel.TabIndex = 7;
            surnameLabel.Text = "Nazwisko:";
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            nameLabel.ForeColor = Color.DarkOliveGreen;
            nameLabel.ImageAlign = ContentAlignment.TopLeft;
            nameLabel.Location = new Point(6, 47);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(71, 32);
            nameLabel.TabIndex = 6;
            nameLabel.Text = "Imie:";
            // 
            // updateWorkerButton
            // 
            updateWorkerButton.Location = new Point(535, 545);
            updateWorkerButton.Name = "updateWorkerButton";
            updateWorkerButton.Size = new Size(156, 43);
            updateWorkerButton.TabIndex = 23;
            updateWorkerButton.Text = "Aktualizuj";
            updateWorkerButton.UseVisualStyleBackColor = true;
            updateWorkerButton.Click += updateWorkerButton_Click;
            // 
            // addWorkerLinkLabel
            // 
            addWorkerLinkLabel.AutoSize = true;
            addWorkerLinkLabel.Location = new Point(30, 559);
            addWorkerLinkLabel.Name = "addWorkerLinkLabel";
            addWorkerLinkLabel.Size = new Size(148, 15);
            addWorkerLinkLabel.TabIndex = 24;
            addWorkerLinkLabel.TabStop = true;
            addWorkerLinkLabel.Text = "Dodaj nowego pracownika";
            addWorkerLinkLabel.LinkClicked += addWorkerLinkLabel_LinkClicked;
            // 
            // editWorkerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(703, 687);
            Controls.Add(addWorkerLinkLabel);
            Controls.Add(updateWorkerButton);
            Controls.Add(workerEditGroupBox);
            Controls.Add(workerDropBox);
            Controls.Add(chooseLabel);
            Controls.Add(headerLabel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "editWorkerForm";
            Text = "Januszex | Pracownicy";
            Load += editWorkerForm_Load;
            workerEditGroupBox.ResumeLayout(false);
            workerEditGroupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label headerLabel;
        private Label chooseLabel;
        private ComboBox workerDropBox;
        private GroupBox workerEditGroupBox;
        private Label ageLabel;
        private Label surnameLabel;
        private Label nameLabel;
        private Label idWorkerLabel;
        private Label cellphoneLabel;
        private Label cityLabel;
        private Label iBanLabel;
        private Label employmentTypeLabel;
        private Label nationalityLabel;
        private TextBox idTextBox;
        private TextBox nationalityTextBox;
        private TextBox cellphoneTextBox;
        private TextBox cityTextBox;
        private TextBox ageTextBox;
        private TextBox surnameTextBox;
        private TextBox nameTextBox;
        private TextBox iBanTextBox;
        private Button updateWorkerButton;
        private ComboBox employmentTypeComboBox;
        private LinkLabel addWorkerLinkLabel;
        private Label requiredLabel1;
        private Label onlyReadLabel;
        private Label requiredLabel8;
        private Label requiredLabel6;
        private Label requiredLabel7;
        private Label requiredLabel4;
        private Label requiredLabel5;
        private Label requiredLabel3;
        private Label requiredLabel2;
        private Label requiredLabelInfo;
        private Label requiredLabel9;
        private Label requiredLabel10;
        private TextBox addressTextBox;
        private Label addressLabel;
        private Label label1;
        private TextBox baseSalaryTextBox;
        private Label baseSalaryLabel;
    }
}