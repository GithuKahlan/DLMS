using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLMS_Common
{
    public static class clsLogger
    {      
            private const string sourceName = "DLMS";

            public static void LogException(Exception ex)
            {
                try
                {
                    if (!EventLog.SourceExists(sourceName))
                    {
                        EventLog.CreateEventSource(sourceName, "Application");
                    }

                    EventLog.WriteEntry(sourceName,
                        ex.ToString(), //	Gets the exception message, type and stack trace.
                        EventLogEntryType.Error);//	Records the exception as an error.

                }
                catch (Exception logEx) //	Prevents logging failures from interrupting the original exception handling.
                {
                    Debug.WriteLine(logEx.Message);
                }
            }
        }
    
}
