namespace Pract_Process
{
    partial class FormProcess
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
            btnProcces = new Button();
            textBoxHzUpdate = new TextBox();
            listBoxProcess = new ListBox();
            btnInfo = new Button();
            btnDelete = new Button();
            btnCreateNote = new Button();
            btnCreateCalc = new Button();
            btnCreatePaint = new Button();
            button1 = new Button();
            textBoxPath = new TextBox();
            SuspendLayout();
            // 
            // btnProcces
            // 
            btnProcces.Location = new Point(12, 31);
            btnProcces.Name = "btnProcces";
            btnProcces.Size = new Size(137, 23);
            btnProcces.TabIndex = 0;
            btnProcces.Text = "Список процессов";
            btnProcces.UseVisualStyleBackColor = true;
            btnProcces.Click += btnProcces_Click;
            // 
            // textBoxHzUpdate
            // 
            textBoxHzUpdate.Location = new Point(164, 32);
            textBoxHzUpdate.Name = "textBoxHzUpdate";
            textBoxHzUpdate.PlaceholderText = "Частота обновления в сек";
            textBoxHzUpdate.Size = new Size(161, 23);
            textBoxHzUpdate.TabIndex = 2;
            textBoxHzUpdate.Tag = "";
            // 
            // listBoxProcess
            // 
            listBoxProcess.FormattingEnabled = true;
            listBoxProcess.Location = new Point(432, 46);
            listBoxProcess.Name = "listBoxProcess";
            listBoxProcess.Size = new Size(356, 394);
            listBoxProcess.TabIndex = 3;
            // 
            // btnInfo
            // 
            btnInfo.Location = new Point(432, 12);
            btnInfo.Name = "btnInfo";
            btnInfo.Size = new Size(100, 23);
            btnInfo.TabIndex = 4;
            btnInfo.Text = "Информация";
            btnInfo.UseVisualStyleBackColor = true;
            btnInfo.Click += btnInfo_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(554, 12);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 23);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnCreateNote
            // 
            btnCreateNote.Location = new Point(12, 93);
            btnCreateNote.Name = "btnCreateNote";
            btnCreateNote.Size = new Size(137, 23);
            btnCreateNote.TabIndex = 6;
            btnCreateNote.Text = "Запустить блокнот";
            btnCreateNote.UseVisualStyleBackColor = true;
            btnCreateNote.Click += btnCreateNote_Click;
            // 
            // btnCreateCalc
            // 
            btnCreateCalc.Location = new Point(12, 152);
            btnCreateCalc.Name = "btnCreateCalc";
            btnCreateCalc.Size = new Size(137, 23);
            btnCreateCalc.TabIndex = 7;
            btnCreateCalc.Text = "Запустить калькулятор";
            btnCreateCalc.UseVisualStyleBackColor = true;
            btnCreateCalc.Click += btnCreateCalc_Click;
            // 
            // btnCreatePaint
            // 
            btnCreatePaint.Location = new Point(12, 215);
            btnCreatePaint.Name = "btnCreatePaint";
            btnCreatePaint.Size = new Size(137, 23);
            btnCreatePaint.TabIndex = 8;
            btnCreatePaint.Text = "Запустить paint";
            btnCreatePaint.UseVisualStyleBackColor = true;
            btnCreatePaint.Click += btnCreatePaint_Click;
            // 
            // button1
            // 
            button1.Location = new Point(12, 274);
            button1.Name = "button1";
            button1.Size = new Size(153, 23);
            button1.TabIndex = 9;
            button1.Text = "Запустить свой процесс";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBoxPath
            // 
            textBoxPath.Location = new Point(12, 319);
            textBoxPath.Name = "textBoxPath";
            textBoxPath.PlaceholderText = "Путь к процессу";
            textBoxPath.Size = new Size(380, 23);
            textBoxPath.TabIndex = 10;
            textBoxPath.Tag = "";
            // 
            // FormProcess
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBoxPath);
            Controls.Add(button1);
            Controls.Add(btnCreatePaint);
            Controls.Add(btnCreateCalc);
            Controls.Add(btnCreateNote);
            Controls.Add(btnDelete);
            Controls.Add(btnInfo);
            Controls.Add(listBoxProcess);
            Controls.Add(textBoxHzUpdate);
            Controls.Add(btnProcces);
            Name = "FormProcess";
            Text = "FormProcess";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnProcces;
        private TextBox textBoxHzUpdate;
        private ListBox listBoxProcess;
        private Button btnInfo;
        private Button btnDelete;
        private Button btnCreateNote;
        private Button btnCreateCalc;
        private Button btnCreatePaint;
        private Button button1;
        private TextBox textBoxPath;
    }
}
