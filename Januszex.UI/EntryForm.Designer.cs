namespace Januszex.UI
{
    partial class entryForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(entryForm));
            headerLabel = new Label();
            workersDataButton = new Button();
            editPayrollWindow = new Button();
            SuspendLayout();
            // 
            // headerLabel
            // 
            headerLabel.AutoSize = true;
            headerLabel.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            headerLabel.ForeColor = Color.DarkOliveGreen;
            headerLabel.ImageAlign = ContentAlignment.TopLeft;
            headerLabel.Location = new Point(203, 62);
            headerLabel.Name = "headerLabel";
            headerLabel.Size = new Size(108, 47);
            headerLabel.TabIndex = 0;
            headerLabel.Text = "Witaj";
            // 
            // workersDataButton
            // 
            workersDataButton.Location = new Point(134, 154);
            workersDataButton.Name = "workersDataButton";
            workersDataButton.Size = new Size(247, 43);
            workersDataButton.TabIndex = 1;
            workersDataButton.Text = "Pracownicy";
            workersDataButton.UseVisualStyleBackColor = true;
            workersDataButton.Click += workersDataButton_Click;
            // 
            // editPayrollWindow
            // 
            editPayrollWindow.Location = new Point(134, 223);
            editPayrollWindow.Name = "editPayrollWindow";
            editPayrollWindow.Size = new Size(247, 43);
            editPayrollWindow.TabIndex = 2;
            editPayrollWindow.Text = "Wypłaty";
            editPayrollWindow.UseVisualStyleBackColor = true;
            editPayrollWindow.Click += editPayrollWindow_Click;
            // 
            // entryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(514, 329);
            Controls.Add(editPayrollWindow);
            Controls.Add(workersDataButton);
            Controls.Add(headerLabel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "entryForm";
            Text = "Januszex | System Kadrowy i Płacowy";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label headerLabel;
        private Button workersDataButton;
        private Button editPayrollWindow;
    }
}
