CREATE PROCEDURE MarcImportBatchSelectAuto

@MarcImportBatchID INT

AS 

SET NOCOUNT ON

SELECT	
	[MarcImportBatchID],
	[FileName],
	[InstitutionCode],
	[CreationDate],
	[CreationUserID]
FROM	
	[dbo].[MarcImportBatch]
WHERE	
	[MarcImportBatchID] = @MarcImportBatchID

IF @@ERROR <> 0
BEGIN
	-- raiserror will throw a SqlException
	RAISERROR('An error occurred in procedure dbo.MarcImportBatchSelectAuto. No information was selected.', 16, 1)
	RETURN 9 -- error occurred
END
ELSE BEGIN
	RETURN -- select successful
END

GO
