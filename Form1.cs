using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;

namespace laba18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupListView();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshProcessList();
        }

        // налаштування колонок списку
        private void SetupListView()
        {
            listView1.Columns.Add("ID", 70);
            listView1.Columns.Add("Назва процесу", 200);
            listView1.Columns.Add("Виділена пам'ять (МБ)", 150);
        }

        // функція оновлення списку процесів
        private void RefreshProcessList()
        {
            listView1.Items.Clear();
            // масив усіх запущених процесів
            Process[] processes = Process.GetProcesses(); 

             foreach (Process proc in processes) 
            {
                try
                {
                    ListViewItem item = new ListViewItem(proc.Id.ToString()); 
                    item.SubItems.Add(proc.ProcessName); 

                    double memoryMb = proc.VirtualMemorySize64 / (1024.0 * 1024.0); 
                    item.SubItems.Add(Math.Round(memoryMb, 2).ToString() + " МБ");

                    listView1.Items.Add(item);
                }
                catch (Exception)
                {
                }
            }
            this.Text = $"Запущені процеси (Всього: {processes.Length})";
        }

        // оновити
        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            RefreshProcessList();
        }

        // зупинка процесу
        private void KillMenuItem_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                int id = int.Parse(listView1.SelectedItems[0].Text);
                try
                {
                    Process proc = Process.GetProcessById(id); 
                    proc.Kill(); 
                    MessageBox.Show($"Процес {proc.ProcessName} успішно зупинено.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshProcessList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не вдалося зупинити процес, не вистачає прав адміністратора\n" + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // інформація про процес
        private void InfoMenuItem_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                int id = int.Parse(listView1.SelectedItems[0].Text);
                try
                {
                    Process proc = Process.GetProcessById(id);
                    StringBuilder info = new StringBuilder();
                    info.AppendLine($"ID: {proc.Id}");
                    info.AppendLine($"Ім'я: {proc.ProcessName}");
                    info.AppendLine($"Комп'ютер: {proc.MachineName}"); 

                    try { info.AppendLine($"Час запуску: {proc.StartTime}"); }
                    catch { info.AppendLine("Час запуску: [Немає доступу]"); }

                    try { info.AppendLine($"Основний модуль: {proc.MainModule.FileName}"); }
                    catch { info.AppendLine("Основний модуль: [Немає доступу (Системний або 64-бітний процес)]"); }

                    MessageBox.Show(info.ToString(), "Інформація про процес", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка отримання даних: " + ex.Message, "Помилка");
                }
            }
        }

        // потоки та модулі
        private void ThreadsModulesMenuItem_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                int id = int.Parse(listView1.SelectedItems[0].Text);
                try
                {
                    Process proc = Process.GetProcessById(id);
                    StringBuilder info = new StringBuilder();

                    // отримання потоків
                    info.AppendLine($"--- ПОТОКИ (Всього: {proc.Threads.Count}) ---"); 
                    int threadCount = 0;
                     foreach (ProcessThread thread in proc.Threads) 
                    {
                        if (threadCount > 10) { info.AppendLine("... та інші."); break; } 
                        info.AppendLine($"Thread ID: {thread.Id}, Пріоритет: {thread.PriorityLevel}"); 
                        threadCount++;
                    }

                    info.AppendLine("\n--- МОДУЛІ ---");
                    try
                    {
                        ProcessModuleCollection modules = proc.Modules;
                        int modCount = 0;
                         foreach (ProcessModule module in modules) 
                        {
                            if (modCount > 10) { info.AppendLine("... та інші."); break; }
                            info.AppendLine($"Назва: {module.ModuleName}"); 
                            modCount++;
                        }
                    }
                    catch (System.ComponentModel.Win32Exception)
                    {
                        info.AppendLine("[Відмовлено в доступі до списку модулів]");
                    }

                    MessageBox.Show(info.ToString(), $"Потоки та модулі: {proc.ProcessName}", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка доступу до процесу: " + ex.Message, "Помилка");
                }
            }
        }

        // експорт списку процесів у TXT
        private void BtnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Текстовий файл|*.txt";
            sfd.Title = "Зберегти список процесів";
            sfd.FileName = "Processes.txt";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        sw.WriteLine("ID\tНазва процесу\tВиділена пам'ять");
                        sw.WriteLine("-------------------------------------------------");
                        foreach (ListViewItem item in listView1.Items)
                        {
                            sw.WriteLine($"{item.SubItems[0].Text}\t{item.SubItems[1].Text}\t{item.SubItems[2].Text}");
                        }
                    }
                    MessageBox.Show("Список процесів успішно експортовано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка запису у файл: " + ex.Message, "Помилка");
                }
            }
        }
    }
 }
