using System;
using System.Collections.Generic;
using System.Text;

namespace Scenario3_Task_ProjectTracker.Services
{
    public class Logger
    {
        public static Logger Instance { get; } = new Logger();
        private readonly string filePath = "log.txt";
        private Logger() { }
    }
}
