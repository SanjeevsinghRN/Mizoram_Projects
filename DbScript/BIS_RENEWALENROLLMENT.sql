
CREATE PROCEDURE [dbo].[BIS_RENEWALENROLLMENT](
    @MemberRegistrationNo varchar(20), 
    @RenewalDate DATETIME
)
AS
BEGIN
    DECLARE @ERROR_NUMBER INT, @ERROR_MESSAGE VARCHAR(50);

    BEGIN TRY
	BEGIN TRANSACTION
        UPDATE Member_Details 
        SET MUHCS_Policy_To = @RenewalDate ,
		Renewal_Date=GETDATE()
        WHERE Member_Registration_no = @MemberRegistrationNo;
	COMMIT TRANSACTION 
    END TRY
    BEGIN CATCH
	ROLLBACK TRANSACTION
        -- Capture error details
        SET @ERROR_NUMBER = ERROR_NUMBER();
        SET @ERROR_MESSAGE = ERROR_MESSAGE();      
        -- Log the error
        INSERT INTO ErrorLog (LogDate, ErrorType, FunctionName,ErrorCode, ErrorDesc) 
        VALUES (GETDATE(), 'SP', 'BIS_RENEWALENROLLMENT',@ERROR_NUMBER, @ERROR_MESSAGE);
    END CATCH;
END;
GO


