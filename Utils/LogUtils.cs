using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationExercise.Utils
{
    public class LogUtils
    {

        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        public static void Info(string message) => Logger.Info(message);
        public static void Error(string message) => Logger.Error(message);
        public static void Warn(string message) => Logger.Warn(message);
    }
}
