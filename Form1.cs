using System;
using System.Diagnostics;
using System.Reflection;

namespace Pract_Process
{
    public partial class FormProcess : Form
    {
        public System.Windows.Forms.Timer timer;
        private List<Process> Processes { get; set; } = new List<Process>();
        public FormProcess()
        {
            InitializeComponent();
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 2000;
            timer.Tick += UpdateList;
        }

        private void btnProcces_Click(object sender, EventArgs e)
        {
            if (textBoxHzUpdate.Text.Length != 0 && textBoxHzUpdate.Text.All(char.IsDigit))
            {
                timer.Interval = int.Parse(textBoxHzUpdate.Text);
            }
            timer.Start();
        }

        private void UpdateList(object? sender, EventArgs args)
        {
            if (listBoxProcess.Items.Count > 0)
            {
                listBoxProcess.Items.Clear();
            }

            Process[] processes = Process.GetProcesses();

            foreach (var p in processes)
            {
                listBoxProcess.Items.Add(p.ProcessName);
                Processes.Add(p);
            }

            //Для того что бы остановить обновление 
            timer.Stop();
        }

        private void btnInfo_Click(object sender, EventArgs e)
        {

            int ind = listBoxProcess.SelectedIndex;

            if (ind < 0 || ind >= Processes.Count) return;

            Process proc = Processes.ElementAtOrDefault(ind);
            try
            {

                if (proc != null)
                {
                    Form form = new FormProcessInfo(proc);
                    form.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int ind = listBoxProcess.SelectedIndex;

            if (ind < 0 || ind >= Processes.Count) return;

            Process proc = Processes.ElementAtOrDefault(ind);
            try
            {

                if (proc != null)
                {
                    proc.Kill();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCreateNote_Click(object sender, EventArgs e)
        {
            Process process = new Process();

            process.StartInfo.FileName = "notepad.exe";

            process.Start();
        }

        private void btnCreateCalc_Click(object sender, EventArgs e)
        {
            Process process = new Process();

            process.StartInfo.FileName = "calc.exe";

            process.Start();
        }

        private void btnCreatePaint_Click(object sender, EventArgs e)
        {
            Process process = new Process();

            process.StartInfo.FileName = "mspaint.exe";

            process.Start();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string path = textBoxPath.Text?.Trim();

            if (string.IsNullOrEmpty(path)) return;

            if (!File.Exists(path))
            {
                MessageBox.Show($"Файл не найден: {path}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            try
            {
                Process.Start(path);
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Не удалось запустить приложение: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
