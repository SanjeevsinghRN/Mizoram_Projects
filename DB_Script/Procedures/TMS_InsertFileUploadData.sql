ALter PROCEDURE TMS_InsertFileUploadData
    @XmlData XML
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ErrorCode INT,
            @ErrorStep VARCHAR(1000) = '',
            @Return_Message VARCHAR(2000) = '';

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Step 1: Parse XML into temp table
        SET @ErrorStep = 'Parsing XML into temp table';
        IF OBJECT_ID('tempdb..#FileTemp') IS NOT NULL DROP TABLE #FileTemp;

        CREATE TABLE #FileTemp
        (
            RefNo VARCHAR(50),
            Hid INT,
            ProC_Code VARCHAR(50),
            DocumentLabel VARCHAR(200),
            FilePath VARCHAR(500),
            Remarks VARCHAR(500)
        );

        INSERT INTO #FileTemp (RefNo, Hid, ProC_Code, DocumentLabel, FilePath, Remarks)
        SELECT  
            F.value('(refno)[1]', 'VARCHAR(50)') AS RefNo,
            F.value('(Hid)[1]', 'INT') AS Hid,
            F.value('(ProC_Code)[1]', 'VARCHAR(50)') AS ProC_Code,
            F.value('(Documentlable)[1]', 'VARCHAR(200)') AS DocumentLabel,
            F.value('(Filepath)[1]', 'VARCHAR(500)') AS FilePath,
            F.value('(Remarks)[1]', 'VARCHAR(500)') AS Remarks
        FROM @XmlData.nodes('/Files/File') AS X(F);

        -- Step 2: Delete old records for same RefNo + Hid
        SET @ErrorStep = 'Deleting existing FileUploads for RefNo + Hid';
        DELETE T
        FROM FileUploads T
        INNER JOIN (SELECT DISTINCT RefNo, Hid FROM #FileTemp) F
            ON T.RefNo = F.RefNo AND T.Hid = F.Hid;

        -- Step 3: Insert new records
        SET @ErrorStep = 'Inserting new records into FileUploads';
        INSERT INTO FileUploads
        (
            RefNo,
            Hid,
            ProC_Code,
            DocumentLabel,
            FilePath,
            Remarks
        )
        SELECT RefNo, Hid, ProC_Code, DocumentLabel, FilePath, Remarks
        FROM #FileTemp;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;

        -- Capture error info
        SELECT @ErrorCode = ERROR_NUMBER(),
               @Return_Message = 'Step: ' + @ErrorStep + 
                                 ', Line: ' + CAST(ERROR_LINE() AS VARCHAR(10)) + 
                                 ', Msg: ' + ERROR_MESSAGE();

        -- Insert into ErrorLog
       insert into ErrorLog values (getdate(),'SP', 'TMS_InsertFileUploadData',@ErrorCode,@Return_Message )

        RAISERROR(@Return_Message, 16, 1);
    END CATCH
END;
GO