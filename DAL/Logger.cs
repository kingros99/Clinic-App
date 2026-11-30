using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace DAL
{
    public static class Logger
    {
        private static readonly string sourceName = "Clinic";

        static Logger()
        {
            Initialize();
        }

        public static void LogError(string message,Exception ex)
        {
            WriteLog(message + "\n" + GetExceptionDetails(ex), EventLogEntryType.Error);
        }

        public static void LogInfo(
     string message,
     [CallerMemberName] string methodName = "",
     [CallerFilePath] string filePath = "",
     [CallerLineNumber] int lineNumber = 0)
        {
            LogInfoOrWarning(message, EventLogEntryType.Information, methodName, filePath, lineNumber);
        }

        public static void LogWarning(
            string message,
            [CallerMemberName] string methodName = "",
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0)
        {
            LogInfoOrWarning(message, EventLogEntryType.Warning, methodName, filePath, lineNumber);
        }
        private static void Initialize()
        {
            try
            {
                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Logger Init Failed]: {ex.Message}");
            }
        }

        private static void WriteLog(string message, EventLogEntryType type)
        {
            try
            {
                EventLog.WriteEntry(sourceName, message ?? string.Empty, type);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Logger Write Failed]: {ex.Message}");
            }
        }

        private static string GetExceptionDetails(Exception ex)
        {
            if (ex == null)
                return "No exception details provided.";

            StringBuilder sb = new StringBuilder();
            Exception current = ex;
            int level = 0;

            while (current != null)
            {
                if (level > 0)
                    sb.AppendLine($"\n--- Inner Exception ({level}) ---");

                sb.AppendLine($"Exception Type: {current.GetType().Name}");
                sb.AppendLine($"Message: {current.Message}");
                sb.AppendLine($"Stack Trace:\n{current.StackTrace ?? "N/A"}");

                current = current.InnerException;
                level++;
            }// ex.tostring () will give you the same information, but this method allows for more customization if needed in the future.

            return sb.ToString();
        }

        private static void LogInfoOrWarning(
        string message,
        EventLogEntryType type,
        string methodName,
        string filePath,
        int lineNumber)
        {
            string className = string.IsNullOrEmpty(filePath)
                ? "Unknown Class"
                : Path.GetFileNameWithoutExtension(filePath);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Type: {type}");
            sb.AppendLine($"Location: {className}.{methodName}() (Line {lineNumber})");
            sb.AppendLine($"Message: {message}");

            WriteLog(sb.ToString(), type);
        }
    }
}