using MOBOT.BHL.DAL;
using MOBOT.BHL.DataObjects;
using System;
using System.Collections.Generic;

namespace MOBOT.BHL.Server
{
    public partial class BHLProvider
    {
        public MarcImportBatch MarcImportBatchInsertAuto(string fileName, string institutionCode, int? userId)
        {
            return new MarcImportBatchDAL().MarcImportBatchInsertAuto(null, null, fileName, institutionCode, userId);
        }

        public bool MarcImportBatchDeleteAuto(int batchID)
        {
            return new MarcImportBatchDAL().MarcImportBatchDeleteAuto(null, null, batchID);
        }

        public List<MarcImportBatch> MarcImportBatchSelectStatsByInstitution(string institutionCode)
        {
            return new MarcImportBatchDAL().MarcImportBatchSelectStatsByInstitution(null, null, institutionCode);
        }

        public List<MarcImportBatch> MarcImportBatchFileSelectDetails(string userId, int numberOfDays)
        {
            return new MarcImportBatchDAL().MarcImportBatchFileSelectDetails(null, null, Convert.ToInt32(string.IsNullOrWhiteSpace(userId) ? "0" : userId), numberOfDays);
        }
    }
}
