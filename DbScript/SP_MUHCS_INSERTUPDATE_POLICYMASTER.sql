CREATE PROCEDURE [dbo].[SP_MUHCS_INSERTUPDATE_POLICYMASTER]
@POLICY_CODE				VARCHAR(10),
    @POLICY_NAME            NVARCHAR(50),
    @POLICY_STARTDATE       DATETIME,
    @POLICY_ENDDATE         DATETIME,
    @POLICY_STATUS          SMALLINT,
    @ENROLLMENT_STARTDATE   DATETIME,
    @ENROLLMENT_ENDDATE     DATETIME,
    @USER                   NVARCHAR(30),
    @Output                 VARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
	DECLARE @ERROR_NUMBER INT, @ERROR_MESSAGE VARCHAR(500);
    BEGIN TRY
        -- Start a transaction
        BEGIN TRANSACTION;

        DECLARE @ExistingPolicyID INT;

        -- Check if the policy already exists in the table
        SELECT @ExistingPolicyID = POLICY_CODE
        FROM MUHCS_POLICY_MASTER
        WHERE POLICY_CODE = @POLICY_CODE;

        IF @ExistingPolicyID IS NOT NULL
        BEGIN
            -- UPDATE existing policy record
            UPDATE MUHCS_POLICY_MASTER
            SET 
                POLICY_NAME = @POLICY_NAME,
                POLICY_STARTDATE = @POLICY_STARTDATE,
                POLICY_ENDDATE = @POLICY_ENDDATE,
                POLICY_STATUS = @POLICY_STATUS,
                ENROLLMENT_STARTDATE = @ENROLLMENT_STARTDATE,
                ENROLLMENT_ENDDATE = @ENROLLMENT_ENDDATE,
                MODIFIED_ON = GETDATE(),
                MODIFIED_BY = @USER
            WHERE POLICY_CODE = @POLICY_CODE;

            -- Log the update in the history table
            INSERT INTO MUHCS_POLICY_MASTER_HISTORY
            (
                POLICY_CODE,
                POLICY_NAME,
                POLICY_STARTDATE,
                POLICY_ENDDATE,
                POLICY_STATUS,
                ENROLLMENT_STARTDATE,
                ENROLLMENT_ENDDATE,
                CHANGE_TYPE,
                CHANGED_ON,
                CHANGED_BY
            )
            VALUES
            (
                @POLICY_CODE,
                @POLICY_NAME,
                @POLICY_STARTDATE,
                @POLICY_ENDDATE,
                @POLICY_STATUS,
                @ENROLLMENT_STARTDATE,
                @ENROLLMENT_ENDDATE,
                'UPDATE',
                GETDATE(),
                @USER
            );
        END
        ELSE
        BEGIN
            -- INSERT new policy record
            INSERT INTO MUHCS_POLICY_MASTER
            (
                POLICY_CODE,
                POLICY_NAME,
                POLICY_STARTDATE,
                POLICY_ENDDATE,
                POLICY_STATUS,
                ENROLLMENT_STARTDATE,
                ENROLLMENT_ENDDATE,
                CREATED_ON,
                CREATED_BY
            )
            VALUES
            (
                @POLICY_CODE,
                @POLICY_NAME,
                @POLICY_STARTDATE,
                @POLICY_ENDDATE,
                @POLICY_STATUS,
                @ENROLLMENT_STARTDATE,
                @ENROLLMENT_ENDDATE,
                GETDATE(),
                @USER
            );

            -- Log the insert in the history table
            INSERT INTO MUHCS_POLICY_MASTER_HISTORY
            (
                POLICY_CODE,
                POLICY_NAME,
                POLICY_STARTDATE,
                POLICY_ENDDATE,
                POLICY_STATUS,
                ENROLLMENT_STARTDATE,
                ENROLLMENT_ENDDATE,
                CHANGE_TYPE,
                CHANGED_ON,
                CHANGED_BY
            )
            VALUES
            (
                @POLICY_CODE,
                @POLICY_NAME,
                @POLICY_STARTDATE,
                @POLICY_ENDDATE,
                @POLICY_STATUS,
                @ENROLLMENT_STARTDATE,
                @ENROLLMENT_ENDDATE,
                'INSERT',
                GETDATE(),
                @USER
            );
        END

        -- Commit the transaction if all operations succeed
        COMMIT TRANSACTION;

        -- Set output to SUCCESS
        SET @Output = 'SUCCESS';
    END TRY
    BEGIN CATCH
        -- Rollback transaction if an error occurs
        IF @@TRANCOUNT > 0
        BEGIN
            ROLLBACK TRANSACTION;
        END
		-- Set output to FAILURE with error message
        SET @Output = 'FAILURE: ' + ERROR_MESSAGE();
		-- Capture error details
        SET @ERROR_NUMBER = ERROR_NUMBER();
        SET @ERROR_MESSAGE = ERROR_MESSAGE();      
        -- Log the error
        INSERT INTO ErrorLog (LogDate, ErrorType, FunctionName,ErrorCode, ErrorDesc) 
        VALUES (GETDATE(), 'SP', 'SP_MUHCS_INSERTUPDATE_POLICYMASTER',@ERROR_NUMBER, @ERROR_MESSAGE);
    END CATCH
END;
GO


