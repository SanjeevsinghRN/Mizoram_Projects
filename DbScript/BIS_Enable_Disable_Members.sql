

CREATE PROCEDURE [dbo].[BIS_Enable_Disable_Members](@XmlText XML = NULL)
AS
BEGIN
    DECLARE @ERROR_NUMBER INT, @ERROR_MESSAGE VARCHAR(50)

    BEGIN TRY
        DECLARE @Handle INT;
        DECLARE @TBL_MEMBERSDATA AS TABLE (
            [Member_Registration_Id] NVARCHAR(30),
            [Enrollment_id] BIGINT,
            [MUHCS_Id] VARCHAR(30),
            [Status] NVARCHAR(255),
            [Reason] VARCHAR(250),
            [Created_by] VARCHAR(50)
        );

        -- Parse the XML and populate the table variable
        IF @XmlText IS NOT NULL
        BEGIN
            EXEC sp_xml_preparedocument @Handle OUTPUT, @XmlText;

            -- Insert parsed data into the table variable
            INSERT INTO @TBL_MEMBERSDATA ([Member_Registration_Id], [Enrollment_id], [MUHCS_Id], [Status], [Reason], [Created_by])
            SELECT 
                [BISMembersId],
                [EnrollmentId],
                [MUHCSId],
                [Status],
                [Reason],
                [CreatedBy]
            FROM OPENXML(@Handle, '/ArrayOfBISMembersStatus/BISMembersStatus', 2)
            WITH (
                [BISMembersId] NVARCHAR(30),
                [EnrollmentId] BIGINT,
                [MUHCSId] VARCHAR(30),
                [Status] VARCHAR(1),
                [Reason] VARCHAR(250),
                [CreatedBy] VARCHAR(50)
            );

            -- Remove the XML document
            EXEC sp_xml_removedocument @Handle;
        END

        BEGIN TRANSACTION

        -- Update Member_Details table based on parsed data
        UPDATE Member_Details
        SET MUHCS_Status = a.[Status]
        FROM @TBL_MEMBERSDATA a
        JOIN Member_Details b ON a.Member_Registration_Id = b.Member_Registration_no
        WHERE b.Member_Registration_no = a.Member_Registration_Id;

        -- Declare cursor and other variables for processing
        DECLARE @Member_Registration_Id NVARCHAR(30),
                @Enrollment_Id BIGINT,
                @MUHCS_Id VARCHAR(30),
                @Status NVARCHAR(255),
                @Reason VARCHAR(250),
                @Created_by VARCHAR(50);

        DECLARE BIS_Members_Cursor CURSOR FOR
        SELECT [Member_Registration_Id], [Enrollment_id], [MUHCS_Id], [Status], [Reason], [Created_by]
        FROM @TBL_MEMBERSDATA;

        OPEN BIS_Members_Cursor;

        FETCH NEXT FROM BIS_Members_Cursor INTO @Member_Registration_Id, @Enrollment_Id, @MUHCS_Id, @Status, @Reason, @Created_by;

        -- Iterate over each row in the cursor
        WHILE @@FETCH_STATUS = 0
        BEGIN      
            -- Check if the record exists in BIS_ENABLE_DISABLE_MUHCSID
            IF EXISTS (
                SELECT 1
                FROM BIS_ENABLE_DISABLE_MUHCSID
                WHERE
				MUHCS_Id=@MUHCS_Id
				--Member_Registration_no = @Member_Registration_Id
    --            AND Enrollment_Id = @Enrollment_Id
                AND [Status] in ('A','D')
            )
            BEGIN
                -- Update the record if it exists
                UPDATE BIS_ENABLE_DISABLE_MUHCSID
                SET 
                    MUHCS_Id = @MUHCS_Id,
                    [Status] = @Status,
                    Reason = @Reason,
                    Created_by = @Created_by,
                    Created_Date = GETDATE()
                WHERE MUHCS_Id=@MUHCS_Id
				--Member_Registration_no = @Member_Registration_Id
    --            AND Enrollment_Id = @Enrollment_Id
                AND [Status] IN ('A','D')
            END
            ELSE
            BEGIN
                -- Insert the record if it does not exist
                INSERT INTO BIS_ENABLE_DISABLE_MUHCSID
                (
                    Member_Registration_no,
                    Enrollment_Id,
                    MUHCS_Id,
                    [Status],
                    Reason,
                    Created_by,
                    Created_Date
                )
                VALUES
                (
                    @Member_Registration_Id,
                    @Enrollment_Id,
                    @MUHCS_Id,
                    @Status,
                    @Reason,
                    @Created_by,
                    GETDATE()
                );               
            END

            -- Fetch the next row from the cursor
            FETCH NEXT FROM BIS_Members_Cursor INTO @Member_Registration_Id, @Enrollment_Id, @MUHCS_Id, @Status, @Reason, @Created_by;
        END

        -- Commit the transaction
        COMMIT TRANSACTION;

        -- Close and deallocate the cursor
        CLOSE BIS_Members_Cursor;
        DEALLOCATE BIS_Members_Cursor;

    END TRY

    BEGIN CATCH
        -- Handle errors and roll back the transaction if needed
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
            
        SET @ERROR_NUMBER = ERROR_NUMBER();
        SET @ERROR_MESSAGE = ERROR_MESSAGE();
        INSERT INTO ErrorLog 
        VALUES(GETDATE(), 'SP', 'BIS_Enable_Disable_Members', @ERROR_NUMBER, @ERROR_MESSAGE);
    END CATCH
END;
GO


