
#region Using

using System;
using System.Runtime.CompilerServices;
using CustomDataAccess;

#endregion Using

namespace MOBOT.BHL.DataObjects
{
	[Serializable]
	public class MarcImportBatch : __MarcImportBatch
    {
        #region Properties

        public string BatchFileNameClean
        {
            get
            {
                int position = FileName.IndexOf('.');
                int length = FileName.Length;
                return FileName.Substring((position >= 0 && position != length - 1) ? position + 1 : 0);
            }
        }

        private string _creationUser;

        public string CreationUser
        {
            get { return _creationUser; }
            set { _creationUser = value; }
        }

        public int Total
        {
            get { return _newBatch + _pendingImport + _complete + _error; }
        }

        private int _newBatch;

        public int NewBatch
        {
            get { return _newBatch; }
            set { _newBatch = value; }
        }

        private int _pendingImport;

        public int PendingImport
        {
            get { return _pendingImport; }
            set { _pendingImport = value; }
        }

        private int _complete;

        public int Complete
        {
            get { return _complete; }
            set { _complete = value; }
        }

        private int _error;

        public int Error
        {
            get { return _error; }
            set { _error = value; }
        }

        private String _institutionName;

        public String InstitutionName
        {
            get { return _institutionName; }
            set { _institutionName = value; }
        }

        #endregion

        #region ISet override

        public override void SetValues(CustomDataRow row)
        {
            foreach (CustomDataColumn column in row)
            {
                switch (column.Name)
                {
                    case "New":
                        {
                            _newBatch = Utility.ZeroIfNull(column.Value);
                            break;
                        }
                    case "PendingImport":
                        {
                            _pendingImport = Utility.ZeroIfNull(column.Value);
                            break;
                        }
                    case "Complete":
                        {
                            _complete = Utility.ZeroIfNull(column.Value);
                            break;
                        }
                    case "Error":
                        {
                            _error = Utility.ZeroIfNull(column.Value);
                            break;
                        }
                    case "InstitutionName":
                        {
                            _institutionName = Utility.EmptyIfNull(column.Value);
                            break;
                        }
                    case "CreationUser":
                    {
                        _creationUser = Utility.EmptyIfNull(column.Value);
                        break;
                    }                        
                }
            }

            base.SetValues(row);
        }

        #endregion

    }
}
