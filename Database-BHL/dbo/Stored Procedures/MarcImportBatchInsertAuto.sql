CREATE PROCEDURE MarcImportBatchInsertAuto

@MarcImportBatchID INT OUTPUT,
@FileName NVARCHAR(500),
@InstitutionCode NVARCHAR(10) = null,
@CreationUserID INT = null

AS 

SET NOCOUNT ON

INSERT INTO [dbo].[MarcImportBatch]
( 	[FileName],
	[InstitutionCode],
	[CreationDate],
	[CreationUserID] )
VALUES
( 	@FileName,
	@InstitutionCode,
	getdate(),
	@CreationUserID )

SET @MarcImportBatchID = Scope_Identity()

IF @@ERROR <> 0
BEGIN
	-- raiserror will throw a SqlException
	RAISERROR('An error occurred in procedure dbo.MarcImportBatchInsertAuto. No information was inserted as a result of this request.', 16, 1)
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
	
	RETURN -- insert successful
END
GO
