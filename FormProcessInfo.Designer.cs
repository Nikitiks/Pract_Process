namespace Pract_Process
{
    partial class FormProcessInfo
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
            dataGridViewInfoProcess = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInfoProcess).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewInfoProcess
            // 
            dataGridViewInfoProcess.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInfoProcess.Location = new Point(12, 12);
            dataGridViewInfoProcess.Name = "dataGridViewInfoProcess";
            dataGridViewInfoProcess.Size = new Size(354, 169);
            dataGridViewInfoProcess.TabIndex = 0;
            // 
            // FormProcessInfo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(378, 193);
            Controls.Add(dataGridViewInfoProcess);
            Name = "FormProcessInfo";
            Text = "FormProcessInfo";
            ((System.ComponentModel.ISupportInitialize)dataGridViewInfoProcess).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewInfoProcess;
    }
}