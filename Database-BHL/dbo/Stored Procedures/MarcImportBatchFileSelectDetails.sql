CREATE PROCEDURE dbo.MarcImportBatchFileSelectDetails

@UserID int,
@NumDays int

AS

BEGIN

SET NOCOUNT ON

SELECT	b.MarcImportBatchID,
		b.FileName,
		ISNULL(u.FirstName + ' ', '') + ISNULL(u.LastName, '') AS CreationUser,
		b.CreationDate,
		SUM(CASE WHEN m.MarcImportStatusID IS NOT NULL THEN 1 ELSE 0 END) TotalRecords,
		SUM(CASE WHEN m.MarcImportStatusID = 10 THEN 1 ELSE 0 END) AS New,
		SUM(CASE WHEN m.MarcImportStatusID = 20 THEN 1 ELSE 0 END) AS PendingImport,
		SUM(CASE WHEN m.MarcImportStatusID = 30 THEN 1 ELSE 0 END) AS Complete,
		SUM(CASE WHEN m.MarcImportStatusID = 99 THEN 1 ELSE 0 END) AS Error
FROM	dbo.MarcImportBatch b 
		LEFT JOIN dbo.Marc m ON b.MarcImportBatchID = m.MarcImportBatchID
		LEFT JOIN dbo.AspNetUsers u ON b.CreationUserID = u.Id
WHERE	(u.Id = @UserID OR @UserID = 0)
AND		DATEDIFF(DAY, b.CreationDate, GETDATE()) <= @NumDays
GROUP BY
		b.MarcImportBatchID,
		b.FileName,
		u.FirstName,
		u.LastName,
		b.CreationDate
ORDER BY
		b.CreationDate DESC,
		u.LastName,
		u.FirstName

END

GO
