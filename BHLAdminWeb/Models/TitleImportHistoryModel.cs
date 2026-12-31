using MOBOT.BHL.DataObjects;
using MOBOT.BHL.Server;
using System;
using System.Collections.Generic;

namespace MOBOT.BHL.AdminWeb.Models
{
    public class TitleImportHistoryModel
    {
        private string _user = string.Empty;

        public string User
        {
            get { return _user; }
            set { _user = value; }
        }

        private string _reportDateRange = string.Empty;

        public string ReportDateRange
        {
            get { return _reportDateRange; }
            set { _reportDateRange = value; }
        }

        private List<MarcImportBatch> _importFileList = new List<MarcImportBatch>();

        public List<MarcImportBatch> ImportFileList
        {
            get { return _importFileList; }
            set { _importFileList = value; }
        }

        public void GetImportFileList()
        {
            int numDays = string.IsNullOrWhiteSpace(this.ReportDateRange) ? 10000 : Convert.ToInt32(this.ReportDateRange);
            _importFileList = new BHLProvider().MarcImportBatchFileSelectDetails(this.User, numDays);
        }
    }
}