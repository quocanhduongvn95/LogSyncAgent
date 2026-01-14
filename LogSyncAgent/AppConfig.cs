using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogSyncAgent
{
    internal class AppConfig
    {
        public string SourcePath { get; set; }
        public string ServerPath { get; set; }
        public int SyncMinutes { get; set; }   // ✅ THÊM
    }
}
