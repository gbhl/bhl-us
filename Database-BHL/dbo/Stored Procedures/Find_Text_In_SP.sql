CREATE PROCEDURE [dbo].[Find_Text_In_SP]
@StringToSearch varchar(100)
AS
   SET @StringToSearch = '%' +@StringToSearch + '%'
   SET @StringToSearch = REPLACE(REPLACE(@StringToSearch, '[', ''), ']', '')
   SELECT Distinct SO.Name
   FROM sysobjects SO
   INNER JOIN syscomments SC on SO.Id = SC.ID
   AND REPLACE(REPLACE(SC.Text, '[', ''), ']', '') LIKE @stringtosearch 
   ORDER BY SO.Name

GO
