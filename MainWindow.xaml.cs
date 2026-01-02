using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AntiBlacklist___nxts.ir
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string targetProcessName = "TeamSpeak";
            Process[] processes = Process.GetProcessesByName(targetProcessName);
            foreach (Process process in processes)
            {
                if (process.ProcessName == targetProcessName)
                {
                    process.Kill();
                }
            }
            string targetProcessName2 = "ts3client_win64.exe";
            Process[] processes2 = Process.GetProcessesByName(targetProcessName2);
            foreach (Process process in processes2)
            {
                if (process.ProcessName == targetProcessName2)
                {
                    process.Kill();
                }
            }
            string targetProcessName3 = "ts3client_win64";
            Process[] processes3 = Process.GetProcessesByName(targetProcessName3);
            foreach (Process process in processes3)
            {
                if (process.ProcessName == targetProcessName3)
                {
                    process.Kill();
                }
            }

            btnx.IsEnabled = false;
            btnx.Content = "کمی صبر کنید ....";
            // رفع بلک لیست کلیک کنید

            GC.Collect();
            GC.WaitForPendingFinalizers();
            new Thread(() =>
            {
                //MessageBox.Show("C:\\Users\\" + Environment.UserName);
                if (File.Exists("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\resolved.dat"))
                    File.Delete("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\resolved.dat");

                if (File.Exists("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\cache.dat"))
                    File.Delete("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\cache.dat");

                if (File.Exists("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\cache\\webserverlist.dat"))
                    File.Delete("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\cache\\webserverlist.dat");

                if (File.Exists("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\cache\\webserverlistcache.dat"))
                    File.Delete("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\cache\\webserverlistcache.dat");

                Thread.Sleep(600);

                try
                {
                    /*string hostsPath = @"C:\Windows\System32\drivers\etc\hosts";
                    string newEntry = "\n\n127.0.0.1 blacklist.teamspeak.com\n127.0.0.1 blacklist2.teamspeak.com\n";
                    string hostsContent = File.ReadAllText(hostsPath);
                    if (!hostsContent.Contains(newEntry))
                    {
                        using (StreamWriter sw = File.AppendText(hostsPath))
                        {
                            sw.WriteLine(newEntry);
                        }
                    }*/

                    ExecuteCommand2Serv("echo 127.0.0.1 blacklist.teamspeak.com >> C:\\Windows\\System32\\drivers\\etc\\hosts");
                    Thread.Sleep(100); 
                    ExecuteCommand2Serv("echo 127.0.0.1 blacklist2.teamspeak.com >> C:\\Windows\\System32\\drivers\\etc\\hosts");
                }
                catch (Exception)
                {
                    MessageBox.Show("مشکلی پیش اومده برنامه نمیتواند بلک لیست را اپدیت کند\nبعدا دوباره تلاش کنید ویا با پشتیبانی تماس بگیرید");
                }

                Thread.Sleep(1000);

                Dispatcher.Invoke(() =>
                {
                    ExecuteCommand2Serv("ipconfig /flushdns");
                    ExecuteCommand2Serv("ipconfig /flushdns");
                });
                string installPath = "";
                try
                {
                    RegistryKey localKey;
                    if (Environment.Is64BitOperatingSystem)
                    {
                        localKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
                    }
                    else
                    {
                        localKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32);
                    }

                    using (RegistryKey subKey = localKey.OpenSubKey(@"SOFTWARE\TeamSpeak 3 Client"))
                    {
                        if (subKey != null)
                        {
                            object value = subKey.GetValue(null);
                            if (value != null)
                            {
                                installPath = value.ToString();
                            }
                            else
                            {
                                installPath = "C:\\Program Files\\TeamSpeak 3 Client";
                            }
                        }
                        else
                        {
                            installPath = "C:\\Program Files\\TeamSpeak 3 Client";
                        }
                    }
                }
                catch (Exception)
                {
                }

                Thread.Sleep(500);

                if (File.Exists("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\resolved.dat"))
                    File.Delete("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\resolved.dat");

                if (File.Exists("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\cache.dat"))
                    File.Delete("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\cache.dat");

                if (File.Exists("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\cache\\webserverlist.dat"))
                    File.Delete("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\cache\\webserverlist.dat");

                if (File.Exists("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\cache\\webserverlistcache.dat"))
                    File.Delete("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\cache\\webserverlistcache.dat");

                Thread.Sleep(500);

                string targetProcessName22 = "TeamSpeak";
                Process[] processes2223 = Process.GetProcessesByName(targetProcessName22);
                foreach (Process process in processes2223)
                {
                    if (process.ProcessName == targetProcessName22)
                    {
                        process.Kill();
                    }
                }
                string targetProcessName222 = "ts3client_win64.exe";
                Process[] processes2123 = Process.GetProcessesByName(targetProcessName222);
                foreach (Process process in processes2123)
                {
                    if (process.ProcessName == targetProcessName222)
                    {
                        process.Kill();
                    }
                }
                string targetProcessName31233 = "ts3client_win64";
                Process[] processes321331 = Process.GetProcessesByName(targetProcessName31233);
                foreach (Process process in processes321331)
                {
                    if (process.ProcessName == targetProcessName31233)
                    {
                        process.Kill();
                    }
                }

                Thread.Sleep(800);
                string exepath = installPath + "\\ts3client_win64.exe";
                
                Dispatcher.Invoke(() =>
                {
                    ExecuteCommand2Serv("ipconfig /flushdns");
                    ExecuteCommand2Serv("ipconfig /flushdns");
                    ExecuteCommand2Serv("\"" + exepath + "\" -connect=nxts.ir");
                    btnx.IsEnabled = true;
                    btnx.Content = "رفع بلک لیست کلیک کنید";
                    MessageBox.Show("مشکل بلک‌لیست درست شد میتوانید وارد سرور ها شوید");
                });


            }).Start();
        }

        private void ExecuteCommand2Serv(string command)
        {
            Process process = new Process();
            ProcessStartInfo startInfo = new ProcessStartInfo();

            startInfo.FileName = "cmd.exe";
            startInfo.Arguments = "/c " + command;
            startInfo.RedirectStandardOutput = true;
            startInfo.UseShellExecute = false;
            startInfo.CreateNoWindow = true;

            process.StartInfo = startInfo;
            process.Start();
            Thread.Sleep(500);
            process.Close();
        }

        private void Label_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Process.Start(new ProcessStartInfo { FileName = @"https://nedxco.ir", UseShellExecute = true });
        }
        private void Label_MouseDown2(object sender, MouseButtonEventArgs e)
        {
            Process.Start(new ProcessStartInfo { FileName = @"https://mmdMTX.t.me", UseShellExecute = true });
            Process.Start(new ProcessStartInfo { FileName = @"https://t.me/mmdMTX", UseShellExecute = true });
        }

        private void Label_MouseDown_1(object sender, MouseButtonEventArgs e)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            new Thread(() =>
            {
                Dispatcher.Invoke(() =>
                {
                    ExecuteCommand2Serv("ipconfig /flushdns");
                    ExecuteCommand2Serv("ipconfig /flushdns");
                });
                string installPath = "";
                try
                {
                    RegistryKey localKey;
                    if (Environment.Is64BitOperatingSystem)
                    {
                        localKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
                    }
                    else
                    {
                        localKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32);
                    }

                    using (RegistryKey subKey = localKey.OpenSubKey(@"SOFTWARE\TeamSpeak 3 Client"))
                    {
                        if (subKey != null)
                        {
                            object value = subKey.GetValue(null);
                            if (value != null)
                            {
                                installPath = value.ToString();
                            }
                            else
                            {
                                installPath = "C:\\Program Files\\TeamSpeak 3 Client";
                            }
                        }
                        else
                        {
                            installPath = "C:\\Program Files\\TeamSpeak 3 Client";
                        }
                    }
                }
                catch (Exception)
                {
                }

                Thread.Sleep(200);

                if (File.Exists("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\resolved.dat"))
                    File.Delete("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\resolved.dat");

                if (File.Exists("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\cache.dat"))
                    File.Delete("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\cache.dat");

                if (File.Exists("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\cache\\webserverlist.dat"))
                    File.Delete("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\cache\\webserverlist.dat");

                if (File.Exists("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\cache\\webserverlistcache.dat"))
                    File.Delete("C:\\Users\\" + Environment.UserDomainName + "\\AppData\\Roaming\\TS3Client\\cache\\webserverlistcache.dat");

                Thread.Sleep(200);

                string targetProcessName22 = "TeamSpeak";
                Process[] processes2223 = Process.GetProcessesByName(targetProcessName22);
                foreach (Process process in processes2223)
                {
                    if (process.ProcessName == targetProcessName22)
                    {
                        process.Kill();
                    }
                }
                string targetProcessName222 = "ts3client_win64.exe";
                Process[] processes2123 = Process.GetProcessesByName(targetProcessName222);
                foreach (Process process in processes2123)
                {
                    if (process.ProcessName == targetProcessName222)
                    {
                        process.Kill();
                    }
                }
                string targetProcessName31233 = "ts3client_win64";
                Process[] processes321331 = Process.GetProcessesByName(targetProcessName31233);
                foreach (Process process in processes321331)
                {
                    if (process.ProcessName == targetProcessName31233)
                    {
                        process.Kill();
                    }
                }

                Thread.Sleep(800);
                string exepath = installPath + "\\ts3client_win64.exe";

                Dispatcher.Invoke(() =>
                {
                    ExecuteCommand2Serv("\"" + exepath + "\" -connect=nxts.ir");
                });


            }).Start();
        }
    }
}
