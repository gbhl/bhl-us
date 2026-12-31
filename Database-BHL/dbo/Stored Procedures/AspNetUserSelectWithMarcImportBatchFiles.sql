CREATE PROCEDURE dbo.AspNetUserSelectWithMarcImportBatchFiles

AS

BEGIN

SET NOCOUNT ON

SELECT DISTINCT
		u.Id, u.FirstName, u.LastName, ISNULL(InstitutionName, '') AS InstitutionName
FROM	dbo.AspNetUsers u 
		INNER JOIN dbo.MarcImportBatch b ON u.Id = b.CreationUserID
		LEFT JOIN dbo.Institution i ON u.HomeInstitutionCode = i.InstitutionCode
ORDER BY u.LastName, u.FirstName

END

GO
