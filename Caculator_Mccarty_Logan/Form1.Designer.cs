namespace Caculator_Mccarty_Logan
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
            lblTitle = new Label();
            btnCalculate = new Button();
            lblResult = new Label();
            txtNumber1 = new TextBox();
            txtNumber2 = new TextBox();
            cmbOperator = new ComboBox();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(712, 100);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(195, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "MY Caculator";
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.Aqua;
            btnCalculate.Location = new Point(678, 283);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(263, 58);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "NUMBER NOW";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click_1;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(786, 493);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(98, 41);
            lblResult.TabIndex = 5;
            lblResult.Text = "Result";
            // 
            // txtNumber1
            // 
            txtNumber1.Location = new Point(299, 203);
            txtNumber1.Name = "txtNumber1";
            txtNumber1.Size = new Size(250, 47);
            txtNumber1.TabIndex = 6;
            // 
            // txtNumber2
            // 
            txtNumber2.Location = new Point(1074, 190);
            txtNumber2.Name = "txtNumber2";
            txtNumber2.Size = new Size(250, 47);
            txtNumber2.TabIndex = 7;
            // 
            // cmbOperator
            // 
            cmbOperator.FormattingEnabled = true;
            cmbOperator.Items.AddRange(new object[] { "+", "-", "*", "/" });
            cmbOperator.Location = new Point(659, 190);
            cmbOperator.Name = "cmbOperator";
            cmbOperator.Size = new Size(302, 49);
            cmbOperator.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            BackgroundImage = Properties.Resources.Screenshot_2024_12_09_151203;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1609, 1003);
            Controls.Add(cmbOperator);
            Controls.Add(txtNumber2);
            Controls.Add(txtNumber1);
            Controls.Add(lblResult);
            Controls.Add(btnCalculate);
            Controls.Add(lblTitle);
            DoubleBuffered = true;
            MinimumSize = new Size(1382, 1013);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnCalculate;
        private Label lblResult;
        private TextBox txtNumber1;
        private TextBox txtNumber2;
        private ComboBox cmbOperator;
    }
}
