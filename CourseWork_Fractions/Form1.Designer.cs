namespace CourseWork_Fractions
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lstFractions = new System.Windows.Forms.ListBox();
            this.btnAddRandom = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lstFractions
            this.lstFractions.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lstFractions.FormattingEnabled = true;
            this.lstFractions.ItemHeight = 21;
            this.lstFractions.Location = new System.Drawing.Point(12, 33);
            this.lstFractions.Name = "lstFractions";
            this.lstFractions.Size = new System.Drawing.Size(200, 340);

            // btnAddRandom
            this.btnAddRandom.Location = new System.Drawing.Point(230, 33);
            this.btnAddRandom.Name = "btnAddRandom";
            this.btnAddRandom.Size = new System.Drawing.Size(240, 35);
            this.btnAddRandom.Text = "+ Додати випадковий дріб";
            this.btnAddRandom.Click += new System.EventHandler(this.btnAddRandom_Click);

            // btnClear
            this.btnClear.Location = new System.Drawing.Point(230, 74);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(240, 35);
            this.btnClear.Text = "Очистити список";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // btnCalculate
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCalculate.Location = new System.Drawing.Point(230, 130);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(240, 50);
            this.btnCalculate.Text = "Обчислити Суму та Середнє";
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);

            // lblResult
            this.lblResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblResult.Location = new System.Drawing.Point(230, 195);
            this.lblResult.Name = "lblResult";
            this.lblResult.Padding = new System.Windows.Forms.Padding(5);
            this.lblResult.Size = new System.Drawing.Size(240, 100);
            this.lblResult.Text = "Результати з\'являться тут...";

            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Name = "label1";
            this.label1.Text = "Динамічний масив дробів:";

            // Form1
            this.ClientSize = new System.Drawing.Size(490, 400);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnAddRandom);
            this.Controls.Add(this.lstFractions);
            this.Name = "Form1";
            this.Text = "Курсова Робота (89 балів) - Дроби";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ListBox lstFractions;
        private System.Windows.Forms.Button btnAddRandom;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label label1;
    }
}