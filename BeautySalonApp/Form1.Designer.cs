namespace BeautySalonApp
{
    partial class Form1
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
            cmbSalonType = new ComboBox();
            chkHaircut = new CheckBox();
            chkManicure = new CheckBox();
            chkMassage = new CheckBox();
            btnOrder = new Button();
            rtbReceipt = new RichTextBox();
            SuspendLayout();
            // 
            // cmbSalonType
            // 
            cmbSalonType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSalonType.FormattingEnabled = true;
            cmbSalonType.Location = new Point(12, 12);
            cmbSalonType.Name = "cmbSalonType";
            cmbSalonType.Size = new Size(122, 23);
            cmbSalonType.TabIndex = 0;
            // 
            // chkHaircut
            // 
            chkHaircut.AutoSize = true;
            chkHaircut.Location = new Point(14, 66);
            chkHaircut.Name = "chkHaircut";
            chkHaircut.Size = new Size(74, 19);
            chkHaircut.TabIndex = 1;
            chkHaircut.Text = "Стрижка";
            chkHaircut.UseVisualStyleBackColor = true;
            // 
            // chkManicure
            // 
            chkManicure.AutoSize = true;
            chkManicure.Location = new Point(14, 41);
            chkManicure.Name = "chkManicure";
            chkManicure.Size = new Size(76, 19);
            chkManicure.TabIndex = 2;
            chkManicure.Text = "Манікюр";
            chkManicure.UseVisualStyleBackColor = true;
            // 
            // chkMassage
            // 
            chkMassage.AutoSize = true;
            chkMassage.Location = new Point(14, 91);
            chkMassage.Name = "chkMassage";
            chkMassage.Size = new Size(64, 19);
            chkMassage.TabIndex = 3;
            chkMassage.Text = "Масаж";
            chkMassage.UseVisualStyleBackColor = true;
            // 
            // btnOrder
            // 
            btnOrder.Location = new Point(12, 126);
            btnOrder.Name = "btnOrder";
            btnOrder.Size = new Size(202, 27);
            btnOrder.TabIndex = 4;
            btnOrder.Text = "Сформувати пакет послуг";
            btnOrder.UseVisualStyleBackColor = true;
            btnOrder.Click += btnOrder_Click;
            // 
            // rtbReceipt
            // 
            rtbReceipt.Location = new Point(250, 12);
            rtbReceipt.Name = "rtbReceipt";
            rtbReceipt.Size = new Size(387, 162);
            rtbReceipt.TabIndex = 5;
            rtbReceipt.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rtbReceipt);
            Controls.Add(btnOrder);
            Controls.Add(chkMassage);
            Controls.Add(chkManicure);
            Controls.Add(chkHaircut);
            Controls.Add(cmbSalonType);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbSalonType;
        private CheckBox chkHaircut;
        private CheckBox chkManicure;
        private CheckBox chkMassage;
        private Button btnOrder;
        private RichTextBox rtbReceipt;
    }
}
