using System;
using System.Collections;
using System.Collections.Generic;

namespace EtAndHkIde.Web.Data
{
    public static class Utilities
    {
        public static string DisplayDate(string date, string format = "MMMM d, yyyy")
        {
            if(DateTime.TryParse(date, out var dt))
            {
                return dt.ToString(format);
            }
            return date ?? string.Empty;
        }

        public static string Source(IDictionary<string, string> attributes)
        {
            return "TODO";
        }
    }
}
