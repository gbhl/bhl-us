CREATE PROCEDURE dbo.MarcSelectImportDetailsByBatchID

@MarcImportBatchID INT

AS
BEGIN

SET NOCOUNT ON

SELECT	MarcID, 
		ISNULL([a], '') AS [TitlePart1],
		ISNULL([b], '') AS [TitlePart2],
		ISNULL([c], '') AS [Responsible], 
		ISNULL([n], '') AS [Number],
		ISNULL([p], '') AS [Part],
		TitleID AS [BHLTitleID],
		MarcImportStatusID,
		StatusDescription,
		ShortTitle AS [BHLShortTitle]
FROM 
(
	SELECT	v.MarcID, 
			v.Code, 
			v.SubFieldValue,
			m.TitleID,
			m.MarcImportStatusID,
			s.StatusDescription,
			t.ShortTitle
	FROM	dbo.vwMarcDataField v 
			INNER JOIN dbo.Marc m ON v.MarcID = m.MarcID
			INNER JOIN dbo.MarcImportStatus s ON m.MarcImportStatusID = s.MarcImportStatusID
			LEFT JOIN dbo.Title t ON m.TitleID = t.TitleID
	WHERE	DataFieldTag = '245'
	AND		Code in ('a', 'b', 'c', 'n', 'p')
	AND		m.MarcImportBatchID = @MarcImportBatchID
) m
PIVOT
(
	MIN(SubFieldValue)
	FOR Code in ([a], [b], [c], [n], [p])
) pvt
ORDER BY [TitlePart1]
END
GO
