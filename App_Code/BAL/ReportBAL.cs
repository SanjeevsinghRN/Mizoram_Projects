using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

public class ReportBAL
{
    #region PRIVATE FIELDS
    ReportDAL objReportDAL = null;
    #endregion

    #region PUBLIC METHODS
    /********CONSTRUCTOR********/
    public ReportBAL()
    {

    }
    /**********End*************/

    #endregion
    public DataTable get_DailyUIICPreauthStatusReport(string caseprefix)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_DailyUIICPreauthStatusReport(caseprefix);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }


    public DataTable get_DailyUIICClaimStatusReport(string caseprefix)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_DailyUIICClaimStatusReport(caseprefix);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }


    public DataTable getTPAGovtPvtShare(string refNo = null, string entityCode = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getTPAGovtPvtShare(entityCode, refNo, payer, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }
    public ListItem[] getOWnerType()
    {
        ListItem[] lst = new ListItem[3];
        lst[0] = new ListItem("Select", "0");
        lst[1] = new ListItem("Government");
        lst[2] = new ListItem("Private Limited");
        return lst;
    }

    public ListItem[] getGender()
    {
        ListItem[] lst = new ListItem[4];
        lst[0] = new ListItem("Select", "0");
        lst[1] = new ListItem("Male");
        lst[2] = new ListItem("Female");
        lst[3] = new ListItem("Transgender");
        return lst;
    }

    public ListItem[] GetCaste()
    {
        ListItem[] LeaveStatus = new ListItem[8];
        LeaveStatus[0] = new ListItem("Select", "0");
        LeaveStatus[1] = new ListItem("General");
        LeaveStatus[2] = new ListItem("OBC");
        LeaveStatus[3] = new ListItem("SC");
        LeaveStatus[4] = new ListItem("ST");
        LeaveStatus[5] = new ListItem("FC");
        LeaveStatus[6] = new ListItem("BC");
        LeaveStatus[7] = new ListItem("MBC");
        return LeaveStatus;
    }

    public ListItem[] getRefNoPrefix()
    {
        ListItem[] listPrefix = new ListItem[15];
        listPrefix[0] = new ListItem("Select", "0");
        listPrefix[1] = new ListItem("1");
        listPrefix[2] = new ListItem("2");
        listPrefix[3] = new ListItem("3");
        listPrefix[4] = new ListItem("4");
        listPrefix[5] = new ListItem("5");
        listPrefix[6] = new ListItem("6");
        listPrefix[7] = new ListItem("7");
        listPrefix[8] = new ListItem("8");
        listPrefix[9] = new ListItem("9");
        listPrefix[10] = new ListItem("X");
        listPrefix[11] = new ListItem("K");
        listPrefix[12] = new ListItem("12");
        listPrefix[13] = new ListItem("13");
        listPrefix[14] = new ListItem("14");
        return listPrefix;
    }

    public DataTable getStatusWisePreauth(string refNoPrefix, string ownerType, string hospCode, string zone, string gender, string caste, string ageYears, int ageFrom, int ageTo, string serviceType, string HospCity, string speciality)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getStatusWisePreauth(refNoPrefix, ownerType, hospCode, zone, gender, caste, ageYears, ageFrom, ageTo, serviceType, HospCity, speciality);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }
    public DataTable getPreauthAndClaimsPmjayData(string fromDate, string toDate, string RefNo, string Ownertype)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getPreauthAndClaimsPmjayData(fromDate, toDate, RefNo, Ownertype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }
    public DataTable getStatusWiseClaims(string refNoPrefix, string ownerType, string hospCode, string zone, string gender, string caste, string ageYears, int ageFrom, int ageTo, string speciality)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getStatusWiseClaims(refNoPrefix, ownerType, hospCode, zone, gender, caste, ageYears, ageFrom, ageTo, speciality);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable getStatusWise_Prefix_Preauth(string ownerType, string hospCode, string zone, string gender, string caste, string ageYears, int ageFrom, int ageTo)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getStatusWise_Prefix_Preauth(ownerType, hospCode, zone, gender, caste, ageYears, ageFrom, ageTo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable getStatusWise_Prefix_Claims(string ownerType, string hospCode, string zone, string gender, string caste, string ageYears, int ageFrom, int ageTo)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getStatusWise_Prefix_Claims(ownerType, hospCode, zone, gender, caste, ageYears, ageFrom, ageTo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable getZoneWise_SC_ST_Preauth_Approved(string refNoPrefix, string ownerType, string hospCode, string zone, string gender)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getZoneWise_SC_ST_Preauth_Approved(refNoPrefix, ownerType, hospCode, zone, gender);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_CH_Sanction(string reportType, string refnoPrefix, string ownerType, string hospCode, string zone, string gender, string caste, string fromDate, string toDate)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_CH_Sanction(reportType, refnoPrefix, ownerType, hospCode, zone, gender, caste, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_CH_Expenditure(string reportType, string refnoPrefix, string ownerType, string hospCode, string zone, string gender, string caste, string fromDate, string toDate)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_CH_Expenditure(reportType, refnoPrefix, ownerType, hospCode, zone, gender, caste, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_Dengue_Preauth_Approved(string reportType, string refnoPrefix, string ownerType, string hospCode, string zone, string gender, string caste, string fromDate, string toDate)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Dengue_Preauth_Approved(reportType, refnoPrefix, ownerType, hospCode, zone, gender, caste, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable getCumulativePreauth(string reportType, string refNoPrefix, string ownerType, string hospCode, string zone, string gender, string caste, string ageYears, int ageFrom, int ageTo)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getCumulativePreauth(reportType, refNoPrefix, ownerType, hospCode, zone, gender, caste, ageYears, ageFrom, ageTo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_MIS_Hospital_V1(string module, string reportType, string refnoPrefix,
        string dateType, string fromDate, string toDate,
        //string status, 
        string zone, string hospCode, string ownerType, string gender, string caste, string package, string serviceType, string HospCity, string speciality)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_MIS_Hospital_V1(module, reportType, refnoPrefix, dateType, fromDate, toDate,
            //status,
            zone, hospCode, ownerType, gender, caste, package, serviceType, HospCity, speciality);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }
    public DataTable get_MIS_NK48Data(string refnoPrefix, string fromDate, string toDate)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_MIS_NK48Data(refnoPrefix, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }
    public DataTable getCumulativePreauthClaimsApproved(string reportType, string refNoPrefix, string ownerType, string hospCode, string zone, string gender, string caste, string ageYears, int ageFrom, int ageTo)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getCumulativePreauthClaimsApproved(reportType, refNoPrefix, ownerType, hospCode, zone, gender, caste, ageYears, ageFrom, ageTo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_Dailysis_PreauthApp(string reportType, string refnoPrefix, string ownerType, string hospCode, string zone, string gender, string caste, string fromDate, string toDate)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Dailysis_PreauthApp(reportType, refnoPrefix, ownerType, hospCode, zone, gender, caste, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_Member_eCard(string reportType, string entitycode, string fromDate, string toDate)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Member_eCard(reportType, entitycode, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_MIS_Status(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string status, string zone, string hospCode, string ownerType, string gender, string caste, string package, string speciality)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_MIS_Status(module, reportType, refnoPrefix, dateType, fromDate, toDate, status, zone, hospCode, ownerType, gender, caste, package, speciality);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }


    public DataTable get_MIS_StatusV1(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string status, string zone, string hospCode, string ownerType, string gender, string caste, string package, string serviceType, string HospCity, string speciality)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_MIS_StatusV1(module, reportType, refnoPrefix, dateType, fromDate, toDate, status, zone, hospCode, ownerType, gender, caste, package, serviceType, HospCity, speciality);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }




    public DataTable get_Trigger_SameUrnSamePackage(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Trigger_SameUrnSamePackage(module, reportType, refnoPrefix, dateType, fromDate, toDate, urn, zone, hospCode, ownerType, gender, caste, package);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }
    public DataTable get_Trigger_SamePackageInWeek(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Trigger_SamePackageInWeek(module, reportType, refnoPrefix, dateType, fromDate, toDate, urn, zone, hospCode, ownerType, gender, caste, package);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_Trigger_EECP_Package(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package, string pr_name)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Trigger_EECP_Package(module, reportType, refnoPrefix, dateType, fromDate, toDate, urn, zone, hospCode, ownerType, gender, caste, package, pr_name);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_Trigger_PAEDIATRIC_Package(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package, string pr_name)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Trigger_PAEDIATRIC_Package(module, reportType, refnoPrefix, dateType, fromDate, toDate, urn, zone, hospCode, ownerType, gender, caste, package, pr_name);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_Trigger_Hospital_NoResponse(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package, string pr_name)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Trigger_Hospital_NoResponse(module, reportType, refnoPrefix, dateType, fromDate, toDate, urn, zone, hospCode, ownerType, gender, caste, package, pr_name);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_Trigger_NonEmergencyPackage(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Trigger_NonEmergencyPackage(module, reportType, refnoPrefix, dateType, fromDate, toDate, urn, zone, hospCode, ownerType, gender, caste, package);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_Trigger_EmergencyAfterSurgery(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Trigger_EmergencyAfterSurgery(module, reportType, refnoPrefix, dateType, fromDate, toDate, urn, zone, hospCode, ownerType, gender, caste, package);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_Trigger_MedicalOncology(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Trigger_MedicalOncology(module, reportType, refnoPrefix, dateType, fromDate, toDate, urn, zone, hospCode, ownerType, gender, caste, package);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_Trigger_AmountDifference(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Trigger_AmountDifference(module, reportType, refnoPrefix, dateType, fromDate, toDate, urn, zone, hospCode, ownerType, gender, caste, package);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_Trigger_ProlongedStay(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Trigger_ProlongedStay(module, reportType, refnoPrefix, dateType, fromDate, toDate, urn, zone, hospCode, ownerType, gender, caste, package);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_performance_details()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_performance_details();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_WeeklyReport(string reportType, string firstSubmitDate)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_WeeklyReport(reportType, firstSubmitDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_SpecialityWiseYearComparison(string reportType, string year1, string year2) //, string serviceType
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_SpecialityWiseYearComparison(reportType, year1, year2); //, serviceType
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_HospitalOwnerType()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_HospitalOwnerType();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }
    public DataTable get_Summery()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Summery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable getPreauthStatusYearPrefix()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getPreauthStatusYearPrefix();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }
    public DataTable Departmentwisesummery()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.Departmentwisesummery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }
    public DataTable Catogerywisesummery()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.Catogerywisesummery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable GetTOTALEXPENDITURE()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.GetTOTALEXPENDITURE();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }
    public DataTable GetPreauthStatus()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.GetPreauthStatus();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable GetPreauthStatusYearly()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.GetPreauthStatusYearly();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable GetPreauth_Zone_OwnerType()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.GetPreauth_Zone_OwnerType();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable GetPreauth_Zone_ServiceType()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.GetPreauth_Zone_ServiceType();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable GetTNPopulation()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.GetTNPopulation();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_dailyZoneReport()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_dailyZoneReport();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }


    public DataTable get_dailyPackageReport()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_dailyPackageReport();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_dailySpecialityReport()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_dailySpecialityReport();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_dailyPreauthStatusReport()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_dailyPreauthStatusReport();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_dailyClaimsStausReport()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_dailyClaimsStausReport();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_SpecialityWiseYearComparisonSS(string reportType, string year1, string year2, string serviceType)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_SpecialityWiseYearComparisonSS(reportType, year1, year2, serviceType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_dailyDCPreauthStatusReport()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_dailyDCPreauthStatusReport();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_dailyDCClaimsStausReport()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_dailyDCClaimsStausReport();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }
    public DataTable GetDistrictWiseData(string fromdate, string todate)
    {
        DataTable dt = null;
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.GetDistrictWiseData(fromdate, todate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }
    public DataTable getHospitalWiseRpt()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getHospitalWiseRpt();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable getBankpaymentRpt(string processType)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getBankpaymentRpt(processType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }



    public DataTable getDistrictList()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getDistrictList();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }


    public DataTable GetHospitalNames()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.GetHospitalNames();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }


    public DataTable GetPayerzone()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.GetPayerzone();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }


    public DataTable getHospitalFilter(string tpaname, string govtpvt, string payerzone, string hospname, string policy, string policy2, DateTime? fromdate, DateTime? todate)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getHospitalFilter(tpaname, govtpvt, payerzone, hospname, policy, policy2, fromdate, todate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }



    public DataTable getTPAGovtPvtClaimShare()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getTPAGovtPvtClaimShare();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }


    public DataTable getTPAGovtPvtclaim_PPT()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getTPAGovtPvtclaim_PPT();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }


    public DataTable getTPAGovtPvtNK48PREAUTH()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getTPAGovtPvtNK48PREAUTH();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }



    public DataTable getTPAGovtPvtNK48ClaimShare()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getTPAGovtPvtNK48ClaimShare();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }


    public DataTable getTPAGovtPvtShare_PPT()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getTPAGovtPvtShare_PPT();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }


    public DataTable getpreauthclaimsearch(string refNo = null, string entityCode = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getpreauthclaimsearch(entityCode, refNo, payer, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }



    public DataTable getclaimpreauthsearch(string refNo = null, string entityCode = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getclaimpreauthsearch(entityCode, refNo, payer, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable getTPAGovtPvtclaimshare(string refNo = null, string entityCode = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getTPAGovtPvtclaimshare(entityCode, refNo, payer, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }



    public DataTable getgovtpreauthsearch(string refNo = null, string entityCode = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getgovtpreauthsearch(entityCode, refNo, payer, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }


    public DataTable getgovtclaimsearch(string refNo = null, string entityCode = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getgovtclaimsearch(entityCode, refNo, payer, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable getgovtpreauthsearch_pmjay(string refNo = null, string entityCode = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getgovtpreauthsearch_pmjay(entityCode, refNo, payer, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable getgovtclaimsearch_pmjay(string refNo = null, string entityCode = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getgovtclaimsearch_pmjay(entityCode, refNo, payer, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable getgovtpreauthsearch_cmchistn(string refNo = null, string entityCode = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getgovtpreauthsearch_cmchistn(entityCode, refNo, payer, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable getgovtclaimsearch_cmchistn(string refNo = null, string entityCode = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getgovtclaimsearch_cmchistn(entityCode, refNo, payer, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable getTPAGovtPvtSettlementshare(string refNo = null, string entityCode = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getTPAGovtPvtSettlementshare(entityCode, refNo, payer, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable getgovtsettlementearch(string refNo = null, string entityCode = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getgovtsettlementearch(entityCode, refNo, payer, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable getgovtsettlementearch_cmchistn(string refNo = null, string entityCode = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getgovtsettlementearch_cmchistn(entityCode, refNo, payer, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable getgovtsettlementearch_pmjay(string refNo = null, string entityCode = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.getgovtsettlementearch_pmjay(entityCode, refNo, payer, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_Preauth_Status_wise_govt_pvt(string caseprefix)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Preauth_Status_wise_govt_pvt(caseprefix);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_Preauth_Status_wise_govt_pvt_Search(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Preauth_Status_wise_govt_pvt_Search(entityCode, refNo, payer, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }

    public DataTable get_Preauth_Status_wise_govt_search(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null, string Govt = null)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Preauth_Status_wise_govt_search(entityCode, refNo, payer, fromDate, toDate, Govt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }


    public DataTable get_Preauth_Status_wise_pvt_search(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null, string pvt = null)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Preauth_Status_wise_pvt_search(entityCode, refNo, payer, fromDate, toDate, pvt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }


    public DataTable get_Preauth_Status_wise_govt(string caseprefix)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Preauth_Status_wise_govt(caseprefix);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }


    public DataTable get_Preauth_Status_wise_pvt(string caseprefix)
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_Preauth_Status_wise_pvt(caseprefix);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }


    public DataTable get_REPORT_YEAR_V1()
    {
        DataTable dt = new DataTable();
        try
        {
            objReportDAL = new ReportDAL();
            dt = objReportDAL.get_REPORT_YEAR_V1();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReportDAL = null;
        }
        return dt;
    }



}
