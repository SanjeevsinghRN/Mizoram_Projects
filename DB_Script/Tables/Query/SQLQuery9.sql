USE [Mizoram_Test]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[InsertProcedureData_V1]
    @XMLData XML,
    @ResultMessage NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @RefNo NVARCHAR(50)
        DECLARE @Hid INT

        -- Extract RefNo and Hid
        SELECT 
            @RefNo = T.X.value('(refno)[1]', 'NVARCHAR(50)'),
            @Hid = T.X.value('(Hid)[1]', 'INT')
        FROM @XMLData.nodes('/Procedures') AS T(X)

        -- Delete old records once
        DELETE FROM ProcedureDetails WHERE RefNo = @RefNo AND Hid = @Hid;
        DELETE FROM DoctorsDetails WHERE RefNo = @RefNo AND Hid = @Hid;
        DELETE FROM SubProceduresDetails WHERE RefNo = @RefNo AND Hid = @Hid;

        -- Loop through each Procedure node
        DECLARE @Procedure XML

        DECLARE ProcedureCursor CURSOR FOR
        SELECT P.query('.') 
        FROM @XMLData.nodes('/Procedures/Procedure') AS R(P)

        OPEN ProcedureCursor
        FETCH NEXT FROM ProcedureCursor INTO @Procedure

        WHILE @@FETCH_STATUS = 0
        BEGIN
            DECLARE @Speciality NVARCHAR(100),
                    @SpecialityID NVARCHAR(100),
                    @Package NVARCHAR(100),
                    @PackageCode NVARCHAR(50),
                    @ProcedureName NVARCHAR(200),
                    @ProcedureCode NVARCHAR(50),
                    @PackageCost DECIMAL(18,2),
                    @NoOfDays INT,
                    @PackageSubTotal DECIMAL(18,2),                    
                    @StratificationName varchar(1500),					
                    @StratificationCode VARCHAR(30),
                    @StratificationAMT DECIMAL(18,2),
                    @SubStratificationName VARCHAR(1500),
                    @SubStratificationCode VARCHAR(30),
                    @SubStratificationAMT DECIMAL(18,2),
                    @ProcedureType NVARCHAR(50)

            SELECT 
                @Speciality = P.value('(Speciality)[1]', 'NVARCHAR(100)'),
                @SpecialityID = P.value('(SpecialityID)[1]', 'NVARCHAR(100)'),
                @Package = P.value('(Package)[1]', 'NVARCHAR(100)'),
                @PackageCode = P.value('(PackageCode)[1]', 'NVARCHAR(50)'),
                @ProcedureName = P.value('(ProcedureName)[1]', 'NVARCHAR(200)'),
                @ProcedureCode = P.value('(ProcedureCode)[1]', 'NVARCHAR(50)'),
                @PackageCost = P.value('(PackageCost)[1]', 'DECIMAL(18,2)'),
                @NoOfDays = P.value('(NoOfDays)[1]', 'INT'),
                @PackageSubTotal = P.value('(PackageSubTotal)[1]', 'DECIMAL(18,2)'),
                @StratificationName= P.value('(StratificationDesc)[1]', 'VARCHAR(1500)'),
                @StratificationCode=P.value('(StratificationCode)[1]', 'VARCHAR(30)'),
                @StratificationAMT=P.value('(StratificationAmt)[1]', 'DECIMAL(18,2)'),
                @SubStratificationName= P.value('(SubStratificationName)[1]', 'VARCHAR(1500)'),
                @SubStratificationCode=P.value('(SubStratificationCode)[1]', 'VARCHAR(30)'),
                @SubStratificationAMT=P.value('(SubStratificationAMT)[1]', 'DECIMAL(18,2)'),
                @ProcedureType=P.value('(ProcedureType)[1]', 'NVARCHAR(50)') 
            FROM @Procedure.nodes('/Procedure') AS T(P)

            -- Insert ProcedureDetails
            INSERT INTO ProcedureDetails (
                 RefNo, Hid, Speciality, SpecialityID, Package, PackageCode,
                 ProcedureName, ProcedureCode, PackageCost, NoOfDays,
                 StratificationName, StratificationCode, StratificationAMT,
                 SubStratificationName, SubStratificationCode, SubStratificationAMT,
                 PackageSubTotal, ProcedureType
            )
            VALUES (
                @RefNo, @Hid, @Speciality, @SpecialityID, @Package, @PackageCode,
                @ProcedureName, @ProcedureCode, @PackageCost, @NoOfDays,
                @StratificationName, @StratificationCode, @StratificationAMT,
                @SubStratificationName, @SubStratificationCode, @SubStratificationAMT,
                @PackageSubTotal, @ProcedureType
            )

            -- Update HOSPDETAILS
            UPDATE HOSPDETAILS 
            SET treatmentcost = @PackageSubTotal
            WHERE refno = @RefNo AND HIST_TABLE_SIZE = @Hid;

            -- Insert DoctorsDetails
            INSERT INTO DoctorsDetails (refno, hid, ProcedureCode, Name, Specialization, RegistrationNo, MobileNo, SpecialityId, SPECIALITYNAME)
            SELECT 
                @RefNo, @Hid, @ProcedureCode,
                D.value('(Name)[1]', 'NVARCHAR(100)'),
                D.value('(Specialization)[1]', 'NVARCHAR(100)'),
                D.value('(RegistrationNo)[1]', 'NVARCHAR(50)'),
                D.value('(MobileNo)[1]', 'NVARCHAR(15)'),
                D.value('(SpecialityId)[1]', 'NVARCHAR(10)'),
                D.value('(Speciality)[1]', 'NVARCHAR(80)')
            FROM @Procedure.nodes('/Procedure/Doctors/Doctor') AS Doc(D)

            -- Insert SubProceduresDetails
            INSERT INTO SubProceduresDetails (refno, hid, ProcedureCode, SubProcName, SubProcCode, Type, Amount)
            SELECT 
                @RefNo, @Hid, @ProcedureCode,
                S.value('(ProcName)[1]', 'NVARCHAR(100)'),
                S.value('(ProcCode)[1]', 'NVARCHAR(50)'),
                S.value('(Type)[1]', 'NVARCHAR(50)'),
                S.value('(Amount)[1]', 'DECIMAL(18,2)')
            FROM @Procedure.nodes('/Procedure/SubProcedures/SubProcedure') AS Sub(S)

            FETCH NEXT FROM ProcedureCursor INTO @Procedure
        END

        CLOSE ProcedureCursor
        DEALLOCATE ProcedureCursor

        SET @ResultMessage = 'Success';
        COMMIT TRANSACTION
    END TRY
    BEGIN CATCH
        SET @ResultMessage = ERROR_MESSAGE();
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION

        DECLARE @ErrMsg NVARCHAR(4000), @ErrSeverity INT
        SELECT 
            @ErrMsg = ERROR_MESSAGE(),
            @ErrSeverity = ERROR_SEVERITY()

        RAISERROR(@ErrMsg, @ErrSeverity, 1)
    END CATCH
END
