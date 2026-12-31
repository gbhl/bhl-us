using MOBOT.BHL.Server;
using System;
using System.Collections.Generic;

namespace MOBOT.BHL.AdminWeb.MVCServices
{
    public class TitleImportService
    {
        public class ImportFileException : Exception
        {
            public ImportFileException() : base() { }
            public ImportFileException(string message) : base(message) { }
            public ImportFileException(string message, System.Exception inner) : base(message, inner) { }
        }

        #region DropDownList data

        /// <summary>
        /// Provide the list of users that have uploaded segments
        /// </summary>
        /// <returns></returns>
        public Dictionary<int, string> UserList()
        {
            BHLProvider provider = new BHLProvider();
            return provider.AspNetUserSelectWithMarcImportBatchFiles();
        }

        /// <summary>
        /// Provide the list of data ranges that are valid for the Title Import History report
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string> ReportDateRangeList()
        {
            Dictionary<string, string> dataSourceTypes = new Dictionary<string, string>();
            dataSourceTypes.Add("1", "Last Day");
            dataSourceTypes.Add("30", "Last 30 Days");
            dataSourceTypes.Add("90", "Last 90 Days");
            dataSourceTypes.Add("180", "Last 180 Days");
            dataSourceTypes.Add("365", "Last Year");

            return dataSourceTypes;
        }

        #endregion DropDownList data
    }
}