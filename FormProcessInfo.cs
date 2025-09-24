using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pract_Process
{
    public partial class FormProcessInfo : Form
    {
        Process Process { get; set; }
        public FormProcessInfo(Process p)
        {
            InitializeComponent();
            Process = p;
            LoadInfo();
        }
        private void LoadInfo()
        {
            var procInf =new[] 
            {new
                {
                    Id = Process.Id,
                    StartTime = Process.StartTime,
                    TotalTime = Process.TotalProcessorTime,
                    CountThreads = Process.Threads.Count,
                    SameCount = Process.GetProcessesByName(Process.ProcessName).Length
                }
            };

            dataGridViewInfoProcess.DataSource = procInf ;
        }
    }
}
