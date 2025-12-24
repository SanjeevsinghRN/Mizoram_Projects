CREATE PROCEDURE [dbo].[SP_MUHCS_INSERTUPDATE_POLICYDETAILS]
    @POLICY_CODE			VARCHAR(10),
    @POLICY_NAME            NVARCHAR(50),
    @POLICY_STARTDATE       DATETIME,
    @POLICY_ENDDATE         DATETIME,
    @POLICY_STATUS          SMALLINT,
    @ENROLLMENT_STARTDATE   DATETIME,
    @ENROLLMENT_ENDDATE     DATETIME,
    @USER                   NVARCHAR(30),
	@PricingXML             XML,
    @Output                 VARCHAR(4000) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
	DECLARE @ERROR_NUMBER INT, @ERROR_MESSAGE VARCHAR(500);
    BEGIN TRY
        -- Start a transaction
        BEGIN TRANSACTION;
		DECLARE @EXISTING_ID INT;
        DECLARE @ExistingPolicyID VARCHAR(10);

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


		DECLARE 
    @PRICING_ID INT,
    @PERIOD_YEARS VARCHAR(10),
    @POLICY_CATEGORYTYPE VARCHAR(10),
    @MAIN_PRICE DECIMAL(18,2),
    @BENEFICIARY_PRICE DECIMAL(18,2),
    @RENEWAL_PRICE DECIMAL(18,2);

-- Loop through each Pricing node
DECLARE PricingCursor CURSOR FOR
SELECT  
    P.value('(PRICING_ID)[1]', 'INT'),
    P.value('(PERIOD_YEARS)[1]', 'VARCHAR(10)'),
    P.value('(POLICY_CATEGORYTYPE)[1]', 'VARCHAR(10)'),
    P.value('(MAIN_PRICE)[1]', 'DECIMAL(18,2)'),
    P.value('(BENEFICIARY_PRICE)[1]', 'DECIMAL(18,2)'),
    P.value('(RENEWAL_PRICE)[1]', 'DECIMAL(18,2)')
FROM @PricingXML.nodes('/Pricings/Pricing') AS XTbl(P);

OPEN PricingCursor;
FETCH NEXT FROM PricingCursor INTO 
    @PRICING_ID, @PERIOD_YEARS, @POLICY_CATEGORYTYPE,
    @MAIN_PRICE, @BENEFICIARY_PRICE, @RENEWAL_PRICE;

WHILE @@FETCH_STATUS = 0
BEGIN
    -- Check if the pricing ID already exists
    IF EXISTS (
        SELECT 1 FROM MUHCS_POLICY_PRICING
        WHERE PRICING_ID = @PRICING_ID AND POLICY_CODE = @POLICY_CODE
    )
    BEGIN
        -- Update existing pricing record
        UPDATE MUHCS_POLICY_PRICING
        SET 
            --PERIOD_YEARS = @PERIOD_YEARS,
            --POLICY_CATEGORYTYPE = @POLICY_CATEGORYTYPE,
            MAIN_PRICE = @MAIN_PRICE,
            BENEFICIARY_PRICE = @BENEFICIARY_PRICE,
            RENEWAL_PRICE = @RENEWAL_PRICE,
            MODIFIED_ON = GETDATE(),
            MODIFIED_BY = @USER
        WHERE PRICING_ID = @PRICING_ID AND POLICY_CODE = @POLICY_CODE;

		SELECT @EXISTING_ID = PRICING_ID
			FROM MUHCS_POLICY_PRICING
			WHERE POLICY_CODE = @POLICY_CODE
			  AND PERIOD_YEARS = @PERIOD_YEARS
			  AND POLICY_CATEGORYTYPE = @POLICY_CATEGORYTYPE;
			  -- Log to history
				INSERT INTO MUHCS_POLICY_PRICING_HISTORY
				(
					PRICING_ID,
					POLICY_CODE,
					PERIOD_YEARS,
					POLICY_CATEGORYTYPE,
					MAIN_PRICE,
					BENEFICIARY_PRICE,
					RENEWAL_PRICE,
					CHANGE_TYPE,
					CHANGED_ON,
					CHANGED_BY
				)
				VALUES
				(
					@EXISTING_ID,
					@POLICY_CODE,
					@PERIOD_YEARS,
					@POLICY_CATEGORYTYPE,
					@MAIN_PRICE,
					@BENEFICIARY_PRICE,
					@RENEWAL_PRICE,
					'INSERT',
					GETDATE(),
					@USER
				);
    END
    ELSE
    BEGIN
        -- Insert new pricing record
        INSERT INTO MUHCS_POLICY_PRICING
        (
            --PRICING_ID,
            POLICY_CODE,
            PERIOD_YEARS,
            POLICY_CATEGORYTYPE,
            MAIN_PRICE,
            BENEFICIARY_PRICE,
            RENEWAL_PRICE,
            CREATED_ON,
            CREATED_BY
        )
        VALUES
        (
            --@PRICING_ID,
            @POLICY_CODE,
            @PERIOD_YEARS,
            @POLICY_CATEGORYTYPE,
            @MAIN_PRICE,
            @BENEFICIARY_PRICE,
            @RENEWAL_PRICE,
            GETDATE(),
            @USER
        );
		-- Get the new PRICING_ID
				SET @EXISTING_ID = SCOPE_IDENTITY();
				-- Log to history
				INSERT INTO MUHCS_POLICY_PRICING_HISTORY
				(
					PRICING_ID,
					POLICY_CODE,
					PERIOD_YEARS,
					POLICY_CATEGORYTYPE,
					MAIN_PRICE,
					BENEFICIARY_PRICE,
					RENEWAL_PRICE,
					CHANGE_TYPE,
					CHANGED_ON,
					CHANGED_BY
				)
				VALUES
				(
					@EXISTING_ID,
					@POLICY_CODE,
					@PERIOD_YEARS,
					@POLICY_CATEGORYTYPE,
					@MAIN_PRICE,
					@BENEFICIARY_PRICE,
					@RENEWAL_PRICE,
					'INSERT',
					GETDATE(),
					@USER
				);
    END

    -- Move to next record
    FETCH NEXT FROM PricingCursor INTO 
        @PRICING_ID, @PERIOD_YEARS, @POLICY_CATEGORYTYPE,
        @MAIN_PRICE, @BENEFICIARY_PRICE, @RENEWAL_PRICE;
END

CLOSE PricingCursor;
DEALLOCATE PricingCursor;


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
        VALUES (GETDATE(), 'SP', 'SP_MUHCS_INSERTUPDATE_POLICYDETAILS',@ERROR_NUMBER, @ERROR_MESSAGE);
    END CATCH
END;
GO


