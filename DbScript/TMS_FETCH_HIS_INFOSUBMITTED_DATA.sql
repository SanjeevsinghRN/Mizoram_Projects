

CREATE PROCEDURE [dbo].[TMS_FETCH_HIS_INFOSUBMITTED_DATA] 
    (@REFNO VARCHAR(50))
AS 
BEGIN
    DECLARE @ERRORNUMBER INT, @ERRORMESSAGE VARCHAR(50)

    BEGIN TRY
        SELECT 
            refno,
            history_id,
            app_amt,
            app_amt_in_words,
            remarks,
            validation_severity,
            cancelletion_type,
            validation_Remarks,
            createddate,
            [status]
        FROM 
            HISINFOSUBMITTED_DATA
        WHERE 
            refno = @REFNO
    END TRY

    BEGIN CATCH
        SET @ERRORNUMBER = ERROR_NUMBER();
        SET @ERRORMESSAGE = ERROR_MESSAGE();

        INSERT INTO ErrorLog(LogDate, ErrorType, FUNCTIONNAME, ErrorCode, ErrorDesc)
        VALUES (GETDATE(), 'SP', 'TMS_FETCH_HIS_INFOSUBMITTED_DATA', @ERRORNUMBER, @ERRORMESSAGE);
    END CATCH
END
GO


