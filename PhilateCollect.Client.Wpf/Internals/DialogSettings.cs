using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;

namespace PhilateCollect.Client.Wpf.Internals
{
    public class DialogSettings
    {
        private Window _parent;
        private DirectoryInfo _dir;
        private FileInfo _file;
        public List<string> Lines { get; set; }
        public DialogSettings(Window Parent)
        {
            _parent = Parent;
            Lines = new();
            _dir = new DirectoryInfo(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\Emdesoft Developments\\PhilateCollect");
            if (!_dir.Exists)
                _dir.Create();
            _file = new(_dir.FullName + "\\" + _parent.Tag.ToString() + ".json");
        }
        public void Load()
        {
            if (!_file.Exists) return;
            var content = "";
            using (StreamReader sr = new(_file.FullName))
            {
                content = sr.ReadToEnd();
                sr.Close();
            }
            if (!string.IsNullOrEmpty(content))
            {
                var info = Newtonsoft.Json.JsonConvert.DeserializeObject<DialogInfo>(content);
                if (info != null)
                {
                    Lines = info.Lines;
                    if (info.IsMaxed)
                    {
                        _parent.WindowState = WindowState.Maximized;
                    }
                    else
                    {
                        _parent.Top = info.Top;
                        _parent.Left = info.Left;
                        _parent.Width = info.Width;
                        _parent.Height = info.Height;
                    }
                }
            }
        }

        public void Save()
        {
            var info = new DialogInfo();
            info.Lines = Lines;
            info.Top = _parent.Top;
            info.Left = _parent.Left;
            info.Width = _parent.Width;
            info.Height = _parent.Height;
            info.IsMaxed = _parent.WindowState == WindowState.Maximized;
            var content = Newtonsoft.Json.JsonConvert.SerializeObject(info);
            using (StreamWriter sw = new(_file.FullName))
            {
                sw.Write(content);
                sw.Flush();
                sw.Close();
            }
        }
    }

    public class DialogInfo 
    {
        public List<string> Lines { get; set; }
        public double Top { get; set; }
        public double Left { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public bool IsMaxed { get; set; }
        public DialogInfo()
        {
            Lines = new();
        }
    }
}
