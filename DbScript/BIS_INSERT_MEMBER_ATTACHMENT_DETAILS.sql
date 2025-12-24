CREATE PROCEDURE [dbo].[BIS_INSERT_MEMBER_ATTACHMENT_DETAILS]
(
    @Member_Registration_no NVARCHAR(15),
	@Attachment_XML Xml=null,
	@Output NVARCHAR(500) out
)
AS
BEGIN
    DECLARE @ERRORNUMBER INT, @ERRORMSG VARCHAR(MAX)
	BEGIN TRY
		DECLARE @Handle INT;
		DECLARE @TBL_FILEDATA AS TABLE (
			CategoryType NVARCHAR(30),
			[FileName] NVARCHAR(255),
			FileType NVARCHAR(30),
			FilePath NVARCHAR(255),
			FileStatus NVARCHAR(10),
			[Member_Comments] NVARCHAR(500)
		);
		IF @Attachment_XML IS NOT NULL
		BEGIN
			EXEC sp_xml_preparedocument @Handle OUTPUT, @Attachment_XML;
			INSERT INTO @TBL_FILEDATA (CategoryType, [FileName], FileType, FilePath, FileStatus, Member_Comments)
			SELECT 
				Category_Type,
				Member_Filename,
				Member_FileType,
				Member_FilePath,
				Member_FileStatus,
				Member_Comments
			FROM OPENXML(@Handle, '/Attachments/Attachment', 2)
			WITH (
				Category_Type NVARCHAR(30),
				Member_Filename NVARCHAR(255),
				Member_FileType NVARCHAR(30),
				Member_FilePath NVARCHAR(255),
				Member_FileStatus NVARCHAR(10),
				Member_Comments NVARCHAR(500)
			);
			EXEC sp_xml_removedocument @Handle;
		END
		IF EXISTS(SELECT 1 FROM Member_Registration_Details WHERE Member_Registration_no=@Member_Registration_no)
		BEGIN
			IF @Attachment_XML IS NOT NULL
			BEGIN
				INSERT INTO BIS_MEMBER_ATTACHMENT_DETAILS
				(
					MEMBER_REGISTRATION_NO,
					CATEGORY_TYPE,
					MEMBER_FILENAME,
					MEMBER_FILETYPE,
					MEMBER_FILEPATH,
					MEMBER_FILE_STATUS,
					MEMBER_COMMENTS,
					CREATED_ON,
					CREATED_BY
				)
				SELECT 
					@Member_Registration_no,
					CategoryType,
					[FileName],
					[FileType],
					[FilePath],
					[FileStatus],
					[Member_Comments],
					GETDATE(),
					''
				FROM @TBL_FILEDATA;
				set @Output='success';
			END
			ELSE
			BEGIN
				set @Output='Error : Attachment Data Not Found';
			END
		END
		ELSE
		BEGIN
			set @Output='Error : Member Registration Data Not Found';
		END
	END TRY
	BEGIN CATCH
		SET @ERRORNUMBER=ERROR_NUMBER();
		SET @ERRORMSG=ERROR_MESSAGE();
		set @Output='Error : ' + left(ERROR_MESSAGE(),490);
		INSERT INTO ErrorLog  VALUES(GETDATE(),'SP','BIS_INSERT_MEMBER_ATTACHMENT_DETAILS',@ERRORNUMBER,@ERRORMSG);
	END CATCH
END;
GO


