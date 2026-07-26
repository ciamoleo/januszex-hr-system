namespace Januszex.UI
{
    partial class SalaryForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SalaryForm));
            workerDropBox = new ComboBox();
            chooseLabel = new Label();
            headerLabel = new Label();
            workerEditGroupBox = new GroupBox();
            label1 = new Label();
            info3Label = new Label();
            infoLabel = new Label();
            info2Label = new Label();
            amountToPayTextBox = new TextBox();
            amountToPayLabel = new Label();
            hourlyRateTextBox = new TextBox();
            hourlyRateLabel = new Label();
            requiredLabelInfo = new Label();
            workedHoursTextBox = new TextBox();
            workedHoursLabel = new Label();
            requiredLabel1 = new Label();
            dateTimePicker1 = new DateTimePicker();
            dateTimeSalary = new Label();
            addWorkerButton = new Button();
            workerEditGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // workerDropBox
            // 
            workerDropBox.FormattingEnabled = true;
            workerDropBox.Location = new Point(162, 78);
            workerDropBox.Name = "workerDropBox";
            workerDropBox.Size = new Size(149, 23);
            workerDropBox.TabIndex = 6;
            workerDropBox.SelectedIndexChanged += workerDropBox_SelectedIndexChanged;
            // 
            // chooseLabel
            // 
            chooseLabel.AutoSize = true;
            chooseLabel.Font = new Font("Segoe UI", 20.25F, FontStyle.Italic, GraphicsUnit.Point, 238);
            chooseLabel.ForeColor = Color.DarkOliveGreen;
            chooseLabel.ImageAlign = ContentAlignment.TopLeft;
            chooseLabel.Location = new Point(12, 66);
            chooseLabel.Name = "chooseLabel";
            chooseLabel.Size = new Size(144, 37);
            chooseLabel.TabIndex = 5;
            chooseLabel.Text = "Pracownik:";
            // 
            // headerLabel
            // 
            headerLabel.AutoSize = true;
            headerLabel.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            headerLabel.ForeColor = Color.DarkOliveGreen;
            headerLabel.ImageAlign = ContentAlignment.TopLeft;
            headerLabel.Location = new Point(12, 9);
            headerLabel.Name = "headerLabel";
            headerLabel.Size = new Size(322, 47);
            headerLabel.TabIndex = 4;
            headerLabel.Text = "Rejestruj Wypłatę:";
            // 
            // workerEditGroupBox
            // 
            workerEditGroupBox.Controls.Add(label1);
            workerEditGroupBox.Controls.Add(info3Label);
            workerEditGroupBox.Controls.Add(infoLabel);
            workerEditGroupBox.Controls.Add(info2Label);
            workerEditGroupBox.Controls.Add(amountToPayTextBox);
            workerEditGroupBox.Controls.Add(amountToPayLabel);
            workerEditGroupBox.Controls.Add(hourlyRateTextBox);
            workerEditGroupBox.Controls.Add(hourlyRateLabel);
            workerEditGroupBox.Controls.Add(requiredLabelInfo);
            workerEditGroupBox.Controls.Add(workedHoursTextBox);
            workerEditGroupBox.Controls.Add(workedHoursLabel);
            workerEditGroupBox.Controls.Add(requiredLabel1);
            workerEditGroupBox.Location = new Point(12, 122);
            workerEditGroupBox.Name = "workerEditGroupBox";
            workerEditGroupBox.Size = new Size(573, 205);
            workerEditGroupBox.TabIndex = 7;
            workerEditGroupBox.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 238);
            label1.ForeColor = SystemColors.ButtonShadow;
            label1.ImageAlign = ContentAlignment.TopLeft;
            label1.Location = new Point(481, 66);
            label1.Name = "label1";
            label1.Size = new Size(66, 13);
            label1.TabIndex = 40;
            label1.Text = "Tylko odczyt";
            // 
            // info3Label
            // 
            info3Label.AutoSize = true;
            info3Label.Font = new Font("Segoe UI", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 238);
            info3Label.ForeColor = SystemColors.ButtonShadow;
            info3Label.ImageAlign = ContentAlignment.TopLeft;
            info3Label.Location = new Point(290, 140);
            info3Label.Name = "info3Label";
            info3Label.Size = new Size(66, 13);
            info3Label.TabIndex = 39;
            info3Label.Text = "Tylko odczyt";
            // 
            // infoLabel
            // 
            infoLabel.AutoSize = true;
            infoLabel.Font = new Font("Segoe UI", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 238);
            infoLabel.ForeColor = SystemColors.ButtonShadow;
            infoLabel.ImageAlign = ContentAlignment.TopLeft;
            infoLabel.Location = new Point(12, 171);
            infoLabel.Name = "infoLabel";
            infoLabel.Size = new Size(237, 13);
            infoLabel.TabIndex = 38;
            infoLabel.Text = "(Nie uwzględnia kwoty po odciągnięciu podatku)";
            // 
            // info2Label
            // 
            info2Label.AutoSize = true;
            info2Label.Font = new Font("Segoe UI", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 238);
            info2Label.ForeColor = SystemColors.ButtonShadow;
            info2Label.ImageAlign = ContentAlignment.TopLeft;
            info2Label.Location = new Point(12, 158);
            info2Label.Name = "info2Label";
            info2Label.Size = new Size(344, 13);
            info2Label.TabIndex = 37;
            info2Label.Text = "(Obliczana na podstawie (przepracowane godziny * stawka godzinowa)";
            // 
            // amountToPayTextBox
            // 
            amountToPayTextBox.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            amountToPayTextBox.Location = new Point(191, 133);
            amountToPayTextBox.Name = "amountToPayTextBox";
            amountToPayTextBox.ReadOnly = true;
            amountToPayTextBox.Size = new Size(165, 22);
            amountToPayTextBox.TabIndex = 36;
            // 
            // amountToPayLabel
            // 
            amountToPayLabel.AutoSize = true;
            amountToPayLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Italic, GraphicsUnit.Point, 238);
            amountToPayLabel.ForeColor = Color.DarkOliveGreen;
            amountToPayLabel.ImageAlign = ContentAlignment.TopLeft;
            amountToPayLabel.Location = new Point(6, 123);
            amountToPayLabel.Name = "amountToPayLabel";
            amountToPayLabel.Size = new Size(179, 30);
            amountToPayLabel.TabIndex = 35;
            amountToPayLabel.Text = "Kwota do wypłaty:";
            // 
            // hourlyRateTextBox
            // 
            hourlyRateTextBox.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            hourlyRateTextBox.Location = new Point(309, 61);
            hourlyRateTextBox.Name = "hourlyRateTextBox";
            hourlyRateTextBox.ReadOnly = true;
            hourlyRateTextBox.Size = new Size(238, 22);
            hourlyRateTextBox.TabIndex = 34;
            // 
            // hourlyRateLabel
            // 
            hourlyRateLabel.AutoSize = true;
            hourlyRateLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            hourlyRateLabel.ForeColor = Color.DarkOliveGreen;
            hourlyRateLabel.ImageAlign = ContentAlignment.TopLeft;
            hourlyRateLabel.Location = new Point(6, 51);
            hourlyRateLabel.Name = "hourlyRateLabel";
            hourlyRateLabel.Size = new Size(235, 32);
            hourlyRateLabel.TabIndex = 33;
            hourlyRateLabel.Text = "Stawka Godzinowa:";
            // 
            // requiredLabelInfo
            // 
            requiredLabelInfo.AutoSize = true;
            requiredLabelInfo.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            requiredLabelInfo.ForeColor = Color.Firebrick;
            requiredLabelInfo.Location = new Point(487, 189);
            requiredLabelInfo.Name = "requiredLabelInfo";
            requiredLabelInfo.Size = new Size(80, 13);
            requiredLabelInfo.TabIndex = 30;
            requiredLabelInfo.Text = "* - Wymagane";
            // 
            // workedHoursTextBox
            // 
            workedHoursTextBox.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            workedHoursTextBox.Location = new Point(309, 25);
            workedHoursTextBox.Name = "workedHoursTextBox";
            workedHoursTextBox.Size = new Size(238, 22);
            workedHoursTextBox.TabIndex = 32;
            workedHoursTextBox.TextChanged += textBox1_TextChanged;
            // 
            // workedHoursLabel
            // 
            workedHoursLabel.AutoSize = true;
            workedHoursLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            workedHoursLabel.ForeColor = Color.DarkOliveGreen;
            workedHoursLabel.ImageAlign = ContentAlignment.TopLeft;
            workedHoursLabel.Location = new Point(6, 19);
            workedHoursLabel.Name = "workedHoursLabel";
            workedHoursLabel.Size = new Size(295, 32);
            workedHoursLabel.TabIndex = 31;
            workedHoursLabel.Text = "Przepracowane godziny:";
            // 
            // requiredLabel1
            // 
            requiredLabel1.AutoSize = true;
            requiredLabel1.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            requiredLabel1.ForeColor = Color.Firebrick;
            requiredLabel1.Location = new Point(552, 34);
            requiredLabel1.Name = "requiredLabel1";
            requiredLabel1.Size = new Size(12, 13);
            requiredLabel1.TabIndex = 26;
            requiredLabel1.Text = "*";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CustomFormat = "MM/yyyy";
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(321, 80);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 39;
            // 
            // dateTimeSalary
            // 
            dateTimeSalary.AutoSize = true;
            dateTimeSalary.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 238);
            dateTimeSalary.ForeColor = Color.DarkOliveGreen;
            dateTimeSalary.ImageAlign = ContentAlignment.TopLeft;
            dateTimeSalary.Location = new Point(321, 56);
            dateTimeSalary.Name = "dateTimeSalary";
            dateTimeSalary.Size = new Size(68, 21);
            dateTimeSalary.TabIndex = 40;
            dateTimeSalary.Text = "Dotyczy:";
            // 
            // addWorkerButton
            // 
            addWorkerButton.Location = new Point(429, 333);
            addWorkerButton.Name = "addWorkerButton";
            addWorkerButton.Size = new Size(156, 43);
            addWorkerButton.TabIndex = 41;
            addWorkerButton.Text = "Dodaj";
            addWorkerButton.UseVisualStyleBackColor = true;
            addWorkerButton.Click += addWorkerButton_Click;
            // 
            // SalaryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(607, 397);
            Controls.Add(addWorkerButton);
            Controls.Add(dateTimeSalary);
            Controls.Add(dateTimePicker1);
            Controls.Add(workerEditGroupBox);
            Controls.Add(workerDropBox);
            Controls.Add(chooseLabel);
            Controls.Add(headerLabel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "SalaryForm";
            Text = "Januszex | System Płacowy";
            Load += SalaryForm_Load;
            workerEditGroupBox.ResumeLayout(false);
            workerEditGroupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox workerDropBox;
        private Label chooseLabel;
        private Label headerLabel;
        private GroupBox workerEditGroupBox;
        private Label requiredLabelInfo;
        private Label requiredLabel1;
        private Label workedHoursLabel;
        private TextBox workedHoursTextBox;
        private Label amountToPayLabel;
        private TextBox amountToPayTextBox;
        private Label infoLabel;
        private Label info2Label;
        private DateTimePicker dateTimePicker1;
        private Label dateTimeSalary;
        private Button addWorkerButton;
        private Label info3Label;
        private Label label1;
        private TextBox hourlyRateTextBox;
        private Label hourlyRateLabel;
    }
}