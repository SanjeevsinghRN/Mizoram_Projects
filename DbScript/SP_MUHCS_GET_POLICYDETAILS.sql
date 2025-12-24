CREATE PROCEDURE [dbo].[SP_MUHCS_GET_POLICYDETAILS]
    @POLICY_CODE VARCHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        -- First result set: Policy details
        SELECT 
            POLICY_CODE,
            POLICY_NAME,
            Convert(Nvarchar,POLICY_STARTDATE,103) AS POLICY_STARTDATE,
            Convert(Nvarchar,POLICY_ENDDATE,103) AS POLICY_ENDDATE,
            POLICY_STATUS,
            Convert(Nvarchar,ENROLLMENT_STARTDATE,103) AS ENROLLMENT_STARTDATE,
            Convert(Nvarchar,ENROLLMENT_ENDDATE,103) AS ENROLLMENT_ENDDATE,
            CREATED_ON,
            CREATED_BY,
            MODIFIED_ON,
            MODIFIED_BY
        FROM MUHCS_POLICY_MASTER
        WHERE (@POLICY_CODE IS NULL OR POLICY_CODE = @POLICY_CODE);

        -- Second result set: Pricing details
        SELECT 
            PRICING_ID,
            POLICY_CODE,
            PERIOD_YEARS Period,
            POLICY_CATEGORYTYPE Type,
            MAIN_PRICE MainPrice,
            BENEFICIARY_PRICE BeneficiaryPrice,
            RENEWAL_PRICE RenewalPrice,
            CREATED_ON,
            CREATED_BY,
            MODIFIED_ON,
            MODIFIED_BY
        FROM MUHCS_POLICY_PRICING
        WHERE (@POLICY_CODE IS NULL OR POLICY_CODE = @POLICY_CODE)
        ORDER BY POLICY_CODE, PRICING_ID;
    END TRY
    BEGIN CATCH
        -- Handle error
        DECLARE @ERROR_NUMBER INT = ERROR_NUMBER();
        DECLARE @ERROR_MESSAGE NVARCHAR(4000) = ERROR_MESSAGE();

        -- Log error
        INSERT INTO ErrorLog (LogDate, ErrorType, FunctionName, ErrorCode, ErrorDesc) 
        VALUES (GETDATE(), 'SP', 'SP_MUHCS_GET_POLICYDETAILS', @ERROR_NUMBER, @ERROR_MESSAGE);

        -- Optionally re-throw
        THROW;
    END CATCH
END;
GO


