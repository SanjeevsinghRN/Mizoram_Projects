CREATE PROCEDURE [dbo].[BIS_VALIDATE_MEMBER_REGISTRATION_DETAILS]
    @Member_Registration_no VARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;

    -- Check if the member exists
    IF NOT EXISTS (
        SELECT 1 FROM dbo.Member_Registration_Details
        WHERE Member_Registration_no = @Member_Registration_no
    )
    BEGIN
        SELECT 'Invalid Member_Registration_no. Member does not exist.' AS ValidationMessage;
        RETURN;
    END

    DECLARE @ValidationMessages TABLE (FieldName NVARCHAR(100), Message NVARCHAR(200));

    INSERT INTO @ValidationMessages (FieldName, Message)
    SELECT 'Member_Name', 'Please Enter Member Name'
    WHERE EXISTS (
        SELECT 1 FROM dbo.Member_Registration_Details
        WHERE Member_Registration_no = @Member_Registration_no AND ISNULL(Member_Name,'')=''
    );

    INSERT INTO @ValidationMessages (FieldName, Message)
    SELECT 'FatherSpouse_Name', 'Please Enter Father/Spouse Name'
    WHERE EXISTS (
        SELECT 1 FROM dbo.Member_Registration_Details
        WHERE Member_Registration_no = @Member_Registration_no AND ISNULL(FatherSpouse_Name,'')=''
    );

    INSERT INTO @ValidationMessages (FieldName, Message)
    SELECT 'Mother_Name', 'Please Enter Mother Name'
    WHERE EXISTS (
        SELECT 1 FROM dbo.Member_Registration_Details
        WHERE Member_Registration_no = @Member_Registration_no AND ISNULL(Mother_Name,'')=''
    );

    INSERT INTO @ValidationMessages (FieldName, Message)
    SELECT 'Gender', 'Please Select Gender'
    WHERE EXISTS (
        SELECT 1 FROM dbo.Member_Registration_Details
        WHERE Member_Registration_no = @Member_Registration_no AND ISNULL(Gender,0)=0
    );

    INSERT INTO @ValidationMessages (FieldName, Message)
    SELECT 'DateOfBirth', 'Please Select DateOfBirth'
    WHERE EXISTS (
        SELECT 1 FROM dbo.Member_Registration_Details
        WHERE Member_Registration_no = @Member_Registration_no AND DateOfBirth IS NULL
    );

    --INSERT INTO @ValidationMessages (FieldName, Message)
    --SELECT 'Age', 'Please Select DateOfBirth to Calculate Age'
    --WHERE EXISTS (
    --    SELECT 1 FROM dbo.Member_Registration_Details
    --    WHERE Member_Registration_no = @Member_Registration_no AND Age IS NULL
    --);

    INSERT INTO @ValidationMessages (FieldName, Message)
    SELECT 'Mobile_no', 'Please Enter Mobile Number'
    WHERE EXISTS (
        SELECT 1 FROM dbo.Member_Registration_Details
        WHERE Member_Registration_no = @Member_Registration_no AND ISNULL(Mobile_no,'')=''
    );

    INSERT INTO @ValidationMessages (FieldName, Message)
    SELECT 'Aadhar_no', 'Please Enter Aadhaar Number'
    WHERE EXISTS (
        SELECT 1 FROM dbo.Member_Registration_Details
        WHERE Member_Registration_no = @Member_Registration_no AND ISNULL(Aadhar_no,'')=''
    );

    INSERT INTO @ValidationMessages (FieldName, Message)
    SELECT 'Family_ID', 'Family ID should not be Empty'
    WHERE EXISTS (
        SELECT 1 FROM dbo.Member_Registration_Details
        WHERE Member_Registration_no = @Member_Registration_no AND ISNULL(Family_ID,'')=''
    );

    --INSERT INTO @ValidationMessages (FieldName, Message)
    --SELECT 'State_ID', 'State_ID is NULL'
    --WHERE EXISTS (
    --    SELECT 1 FROM dbo.Member_Registration_Details
    --    WHERE Member_Registration_no = @Member_Registration_no AND State_ID IS NULL
    --);

    INSERT INTO @ValidationMessages (FieldName, Message)
    SELECT 'District_ID', 'Please Select District'
    WHERE EXISTS (
        SELECT 1 FROM dbo.Member_Registration_Details
        WHERE Member_Registration_no = @Member_Registration_no AND ISNULL(District_ID,0)=0
    );

    INSERT INTO @ValidationMessages (FieldName, Message)
    SELECT 'SubDistrict_ID', 'Please Select  SubDistrict'
    WHERE EXISTS (
        SELECT 1 FROM dbo.Member_Registration_Details
        WHERE Member_Registration_no = @Member_Registration_no AND ISNULL(SubDistrict_ID,0)=0
    );

    INSERT INTO @ValidationMessages (FieldName, Message)
    SELECT 'Block_ID', 'Please Select Block'
    WHERE EXISTS (
        SELECT 1 FROM dbo.Member_Registration_Details
        WHERE Member_Registration_no = @Member_Registration_no AND ISNULL(Block_ID,0)=0
    );

    INSERT INTO @ValidationMessages (FieldName, Message)
    SELECT 'Village_ID', 'Please Select  Village'
    WHERE EXISTS (
        SELECT 1 FROM dbo.Member_Registration_Details
        WHERE Member_Registration_no = @Member_Registration_no AND ISNULL(Village_ID,0)=0
    );

    INSERT INTO @ValidationMessages (FieldName, Message)
    SELECT 'Member_Address', 'Please Enter Address'
    WHERE EXISTS (
        SELECT 1 FROM dbo.Member_Registration_Details
        WHERE Member_Registration_no = @Member_Registration_no AND ISNULL(Member_Address,'')=''
    );

    INSERT INTO @ValidationMessages (FieldName, Message)
    SELECT 'PinCode', 'Please Enter PinCode'
    WHERE EXISTS (
        SELECT 1 FROM dbo.Member_Registration_Details
        WHERE Member_Registration_no = @Member_Registration_no AND ISNULL(PinCode,'')=''
    );

    -- Return validation messages
    IF EXISTS (SELECT 1 FROM @ValidationMessages)
    BEGIN
        SELECT Message FROM @ValidationMessages;
    END
    ELSE
    BEGIN
        SELECT 'success' AS ValidationMessage;
    END
END;
GO


