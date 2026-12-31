CREATE PROCEDURE MarcImportBatchUpdateAuto

@MarcImportBatchID INT,
@FileName NVARCHAR(500),
@InstitutionCode NVARCHAR(10)

AS 

SET NOCOUNT ON

UPDATE [dbo].[MarcImportBatch]
SET
	[FileName] = @FileName,
	[InstitutionCode] = @InstitutionCode
WHERE
	[MarcImportBatchID] = @MarcImportBatchID
		
IF @@ERROR <> 0
BEGIN
	-- raiserror will throw a SqlException
	RAISERROR('An error occurred in procedure dbo.MarcImportBatchUpdateAuto. No information was updated as a result of this request.', 16, 1)
	RETURN 9 -- error occurred
END
ELSE BEGIN
	SELECT
		[MarcImportBatchID],
		[FileName],
		[InstitutionCode],
		[CreationDate],
		[CreationUserID]
	FROM [dbo].[MarcImportBatch]
	WHERE
		[MarcImportBatchID] = @MarcImportBatchID
	
	RETURN -- update successful
END
GO
