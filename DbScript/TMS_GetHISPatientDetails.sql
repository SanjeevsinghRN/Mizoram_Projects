

CREATE PROCEDURE [dbo].[TMS_GetHISPatientDetails](@REFNO VARCHAR(30))
AS BEGIN
DECLARE @ERROR_NUMBER INT, @ERROR_MESSAGE VARCHAR(1000)
BEGIN TRY
select serialno,ref_no,lab_result,radiology_result,investigation_result,other_uploads,comments,submission_date,doctor_name,department,institution_name,his_filename from TBL_HISCMCTNDATA where ref_no=@REFNO order by cast (serialno as int) desc 
END TRY
BEGIN CATCH
SET @ERROR_NUMBER=ERROR_NUMBER();
SET @ERROR_MESSAGE=ERROR_MESSAGE();
INSERT INTO ErrorLog (LogDate,ErrorType,FunctionName,ErrorCode,ErrorDesc) VALUES (GETDATE(),'SP','TMS_GetHISPatientDetails',@ERROR_NUMBER,@ERROR_MESSAGE);
END CATCH
END
GO


