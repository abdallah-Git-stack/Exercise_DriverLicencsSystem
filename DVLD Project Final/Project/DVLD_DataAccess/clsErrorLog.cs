using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DVLD_DataAccess
{
    public class clsErrorLog
    {
        private static readonly string _eventSource = "DVLD";

        private clsErrorLog()
        {
            try
            {
                if (!EventLog.SourceExists(_eventSource))
                {
                    // إنشاء مصدر حدث جديد مرتبط بـ Application log
                    EventLog.CreateEventSource(_eventSource, "Application");
                }
                else
                {
                    Console.WriteLine("Event Source already exists.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Warning: Cannot create event source. " + ex.Message);
            }
        }

        public static void LogError(Exception ex)
        {
            LogToEventViewer(ex);
            //LogToDatabase(ex);
        }
        private static void LogToEventViewer(Exception ex)
        {
            try
            {
                string message = $"Message: {ex.Message}\nSource: {ex.Source ?? "N/A"}\nStackTrace: {ex.StackTrace ?? "N/A"}";
                EventLog.WriteEntry(_eventSource, message, EventLogEntryType.Error);
            }
            catch (Exception innerEx)
            {
                Console.WriteLine(innerEx.Message);
                Console.WriteLine("Failed to log to Event Viewer: " + innerEx.Message);
            }
        }
    }
}
