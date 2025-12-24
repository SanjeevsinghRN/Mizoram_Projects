using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;
using System.Data.SqlClient;

public class ReportDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    SqlConnection connExpMis = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnEXPMIS2"].ConnectionString);

    HelperDateUI objHelperDateUI = null;
    #endregion

    #region PUBLIC METHODS

    /********CONSTRUCTOR********/
    public ReportDAL()
    {


    }
    /**********End*************/
    #endregion
    public DataTable get_DailyUIICPreauthStatusReport(string caseprefix)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("usp_Combined_TPA_Report_v2", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entitycode", "T_18193");
            cmd.Parameters.AddWithValue("@CasePrefix", caseprefix);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }



    public DataTable get_DailyUIICClaimStatusReport(string caseprefix)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("usp_Combined_TPA_claim_Report_v1", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entitycode", "T_18193");
            cmd.Parameters.AddWithValue("@CasePrefix", caseprefix);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }
    public DataTable getTPAGovtPvtShare(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();

        using (SqlCommand cmd = new SqlCommand("usp_Get_TPA_Govt_Pvt_PreauthShare", connExpMis))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters only if values are provided
            if (!string.IsNullOrEmpty(entityCode))
                cmd.Parameters.AddWithValue("@entitycode", entityCode);

            if (!string.IsNullOrEmpty(refNo))
                cmd.Parameters.AddWithValue("@RefNoFilter", refNo);

            if (!string.IsNullOrEmpty(payer))
                cmd.Parameters.AddWithValue("@TPAFilter", payer);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);

            using (SqlDataAdapter adpt = new SqlDataAdapter(cmd))
            {
                connExpMis.Open();
                adpt.Fill(dt);
                connExpMis.Close();
            }
        }

        return dt;
    }

    //public DataTable getTPAGovtPvtShare()
    //{
    //    SqlDataAdapter adpt = null;
    //    DataTable dt = null;
    //    SqlCommand cmd = null;
    //    try
    //    {
    //        cmd = new SqlCommand("usp_Get_TPA_Govt_Pvt_Share_overall", connExpMis);
    //        cmd.CommandType = CommandType.StoredProcedure;
    //        cmd.Parameters.AddWithValue("@entitycode", "T_18193");

    //        connExpMis.Open();
    //        cmd.CommandTimeout = 600;
    //        adpt = new SqlDataAdapter(cmd);
    //        dt = new DataTable();
    //        adpt.Fill(dt);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        if (cmd != null)
    //        {
    //            cmd.Dispose();
    //        }
    //        if (adpt != null)
    //        {
    //            adpt.Dispose();
    //        }
    //        if (connExpMis.State != ConnectionState.Closed)
    //        {
    //            connExpMis.Close();
    //        }
    //    }
    //    return dt;
    //}
    public DataTable getStatusWisePreauth(string refNoPrefix, string ownerType, string hospCode, string zone, string gender, string caste, string ageYears, int ageFrom, int ageTo, string serviceType, string HospCity, string speciality)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_REPORT_STATUSWISE_PREAUTH_TEST", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (refNoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refNoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }

            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }

            if (ageYears.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ageYears", ageYears);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ageYears", DBNull.Value);
            }

            if (serviceType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@serviceType", serviceType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@serviceType", DBNull.Value);
            }

            if (HospCity.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCity", HospCity);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCity", DBNull.Value);
            }
            if (speciality.Length > 0)
            {
                cmd.Parameters.AddWithValue("@speciality", speciality);
            }
            else
            {
                cmd.Parameters.AddWithValue("@speciality", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@ageFrom", ageFrom.ToString());
            cmd.Parameters.AddWithValue("@ageTo", ageTo.ToString());

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable getPreauthAndClaimsPmjayData(string fromDate, string toDate, string RefNo, string Ownertype)
    {
        DataTable dt11 = null;
        SqlDataAdapter adpt11 = null;
        SqlCommand cmd11 = null;
        string proc = "";
        try
        {
            if (RefNo == "All")
            {
                if (Ownertype == "All") proc = "USP_REPORT_Pmjay_PREAUTH_CLAIMS_TEST";
                else if (Ownertype == "Government") proc = "USP_REPORT_Pmjay_PREAUTH_CLAIMS_TEST_GOVT";
                else if (Ownertype == "Private") proc = "USP_REPORT_Pmjay_PREAUTH_CLAIMS_TEST_PVT";
                cmd11 = new SqlCommand(proc, conn1);
                cmd11.CommandType = CommandType.StoredProcedure;
            }

            else
            {
                if (Ownertype == "All" && (RefNo == "K" || RefNo == "12" || RefNo == "13")) proc = "USP_REPORT_Pmjay_PREAUTH_CLAIMS_TEST_RefNo";
                else if (Ownertype == "Government" && (RefNo == "K" || RefNo == "12" || RefNo == "13")) proc = "USP_REPORT_Pmjay_PREAUTH_CLAIMS_TEST_RefNo_GOVT";
                else if (Ownertype == "Private" && (RefNo == "K" || RefNo == "12" || RefNo == "13")) proc = "USP_REPORT_Pmjay_PREAUTH_CLAIMS_TEST_RefNo_PVT";

                else if (Ownertype == "All" && RefNo == "7") proc = "USP_REPORT_Pmjay_PREAUTH_CLAIMS_TEST_RefNo_7";
                else if (Ownertype == "All") proc = "USP_REPORT_Pmjay_PREAUTH_CLAIMS_TEST_RefNo_OLD";
                else if (Ownertype == "Government") proc = "USP_REPORT_Pmjay_PREAUTH_CLAIMS_TEST_RefNo_GOVT_OLD";
                else if (Ownertype == "Private") proc = "USP_REPORT_Pmjay_PREAUTH_CLAIMS_TEST_RefNo_PVT_OLD";

                cmd11 = new SqlCommand(proc, conn1);
                cmd11.CommandType = CommandType.StoredProcedure;
                cmd11.Parameters.AddWithValue("@RefNo", RefNo);
            }


            // string qry = "select count(*) as total,sum(convert(numeric(12,0),CLAIMAPPAMOUNT)) AS claims_overallAmt from PATIENTINFODETAILS a with(nolock) inner join TPADETAILS b with(nolock) on a.REFNO=b.REFNO   inner join HOSPDETAILS c with(nolock) on a.REFNO=c.REFNO inner join MASTERHOSPITAL d with(nolock) on b.HOSPCODE=d.HOSPCODE where CLAIMSTATUS !='UNSUBMITTED'  and TPACODE='T_18193' and  FirstClaimSubmit between CONVERT(datetime,'"+ fromDate + "',103) and CONVERT(datetime,'"+ toDate + "',103)    ";
            //string q11 = "select count(*) as total,sum(convert(numeric(12, 0), TREATMENTCOST)) AS Preauth_Overall_Amt from PATIENTINFODETAILS a with(nolock) inner join TPADETAILS b with(nolock) on a.REFNO = b.REFNO inner join HOSPDETAILS c with(nolock) on a.REFNO = c.REFNO inner join MASTERHOSPITAL d with(nolock) on b.HOSPCODE = d.HOSPCODE where PREAUTHSTATUS in('APPROVED', 'APPROVED-CMO', 'CANCEL', 'CANCELLED', 'CANCELLED-CLAIMS HEAD', 'DENIED', 'DENIED-CMO', 'ENHANCE', 'ENHANCED', 'ENHANCE-DENIED', 'INFO SUBMITTED', 'NEED MORE INFO', 'NEED MORE INFO-CMO', 'RECONSIDER', 'SUBMITTED', 'VALIDATED') and TPACODE = 'T_18193' and FirstPreAuthSubmit between CONVERT(datetime,'" + fromDate + "',103) and CONVERT(datetime,'" + toDate + "',103)"; 
            //cmd11 = new SqlCommand(q11, conn1);

            if (fromDate.Length > 0)
            {
                cmd11.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd11.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 0)
            {
                cmd11.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd11.Parameters.AddWithValue("@toDate", DBNull.Value);
            }



            conn1.Open();
            cmd11.CommandTimeout = 600;
            adpt11 = new SqlDataAdapter(cmd11);
            dt11 = new DataTable();
            adpt11.Fill(dt11);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd11 != null)
            {

                cmd11.Dispose();
            }
            if (adpt11 != null)
            {
                adpt11.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }

        return dt11;

    }



    public DataTable get_SpecialityWiseYearComparisonSS(string reportType, string year1, string year2, string serviceType)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string spName = string.Empty;
            if (serviceType.ToLower() == "claims")
            {
                spName = "USP_REPORT_SPECIALITY_YEAR_COMPARE_CLAIMS_TEST";
            }
            else
            {
                spName = "USP_REPORT_SPECIALITY_YEAR_COMPARE_TEST";
            }
            cmd = new SqlCommand(spName, connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;


            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@REPORT_TYPE", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@REPORT_TYPE", DBNull.Value);
            }

            if (year1.Length > 0)
            {
                cmd.Parameters.AddWithValue("@COMPARE_YEAR1", year1);
            }
            else
            {
                cmd.Parameters.AddWithValue("@COMPARE_YEAR1", DBNull.Value);
            }

            if (year2.Length > 0)
            {
                cmd.Parameters.AddWithValue("@COMPARE_YEAR2", year2);
            }
            else
            {
                cmd.Parameters.AddWithValue("@COMPARE_YEAR2", DBNull.Value);
            }

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable getStatusWiseClaims(string refNoPrefix, string ownerType, string hospCode, string zone, string gender, string caste, string ageYears, int ageFrom, int ageTo, string speciality)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_REPORT_STATUSWISE_CLAIMS_TEST", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (refNoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refNoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }

            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }

            if (ageYears.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ageYears", ageYears);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ageYears", DBNull.Value);
            }
            if (speciality.Length > 0)
            {
                cmd.Parameters.AddWithValue("@speciality", speciality);
            }
            else
            {
                cmd.Parameters.AddWithValue("@speciality", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@ageFrom", ageFrom.ToString());
            cmd.Parameters.AddWithValue("@ageTo", ageTo.ToString());

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }


    public DataTable getStatusWise_Prefix_Preauth(string ownerType, string hospCode, string zone, string gender, string caste, string ageYears, int ageFrom, int ageTo)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_REPORT_STATUSWISE_PREFIX_PREAUTH", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }

            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }

            if (ageYears.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ageYears", ageYears);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ageYears", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@ageFrom", ageFrom.ToString());
            cmd.Parameters.AddWithValue("@ageTo", ageTo.ToString());

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable getStatusWise_Prefix_Claims(string ownerType, string hospCode, string zone, string gender, string caste, string ageYears, int ageFrom, int ageTo)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_REPORT_STATUSWISE_PREFIX_CLAIMS", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }

            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }

            if (ageYears.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ageYears", ageYears);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ageYears", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@ageFrom", ageFrom.ToString());
            cmd.Parameters.AddWithValue("@ageTo", ageTo.ToString());

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable getZoneWise_SC_ST_Preauth_Approved(string refnoPrefix, string ownerType, string hospCode, string zone, string gender)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_REPORT_ZONEWISE_SC_ST_PREAUTH_APPROVED", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_CH_Sanction(string reportType, string refnoPrefix, string ownerType, string hospCode, string zone, string gender, string caste, string fromDate, string toDate)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_REPORT_CH_SANCTION", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }
            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }
            if (fromDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_CH_Expenditure(string reportType, string refnoPrefix, string ownerType, string hospCode, string zone, string gender, string caste, string fromDate, string toDate)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_REPORT_CH_EXPENDITURE", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }
            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }
            if (fromDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_Dengue_Preauth_Approved(string reportType, string refnoPrefix, string ownerType, string hospCode, string zone, string gender, string caste, string fromDate, string toDate)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_REPORT_DENGUE_PREAUTH_APPROVED", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }
            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }
            if (fromDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }


    public DataTable getCumulativePreauth(string reportType, string refNoPrefix, string ownerType, string hospCode, string zone, string gender, string caste, string ageYears, int ageFrom, int ageTo)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_REPORT_CUMULATIVE_PREAUTH", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (refNoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (refNoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refNoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }

            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }

            if (ageYears.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ageYears", ageYears);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ageYears", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@ageFrom", ageFrom.ToString());
            cmd.Parameters.AddWithValue("@ageTo", ageTo.ToString());

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable getCumulativePreauthClaimsApproved(string reportType, string refNoPrefix, string ownerType, string hospCode, string zone, string gender, string caste, string ageYears, int ageFrom, int ageTo)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_REPORT_CUMULATIVE_PREAUTH_CLAIMS_APPROVED", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (refNoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (refNoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refNoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }

            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }

            if (ageYears.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ageYears", ageYears);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ageYears", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@ageFrom", ageFrom.ToString());
            cmd.Parameters.AddWithValue("@ageTo", ageTo.ToString());

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_Dailysis_PreauthApp(string reportType, string refnoPrefix, string ownerType, string hospCode, string zone, string gender, string caste, string fromDate, string toDate)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_REPORT_DIALYSIS_PREAUTH_APPROVED", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }
            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }
            if (fromDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_Member_eCard(string reportType, string entitycode, string fromDate, string toDate)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_MEMBER_ECARD", conn1);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@EntityCode", entitycode);

            if (fromDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            conn1.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable get_MIS_Status(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string status, string zone, string hospCode, string ownerType, string gender, string caste, string package, string speciality)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string spName = string.Empty;
            if (module.ToLower() == "dc_claims")
            {
                spName = "USP_REPORT_MIS_DC_CLAIMS";
            }
            else if (module.ToLower() == "dc_preauth")
            {
                spName = "USP_REPORT_MIS_DC_PREAUTH";
            }
            else if (module.ToLower() == "claims")
            {
                spName = "USP_REPORT_MIS_CLAIMS";
            }
            else
            {
                spName = "USP_REPORT_MIS_PREAUTH";
            }

            cmd = new SqlCommand(spName, connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }


            if (dateType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@dateType", dateType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dateType", DBNull.Value);
            }

            if (fromDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@status", status);
            }
            else
            {
                cmd.Parameters.AddWithValue("@status", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }
            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }
            if (package.Length > 0)
            {
                cmd.Parameters.AddWithValue("@package", package);
            }
            else
            {
                cmd.Parameters.AddWithValue("@package", DBNull.Value);
            }

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }



    public DataTable get_MIS_StatusV1(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string status, string zone, string hospCode, string ownerType, string gender, string caste, string package, string serviceType, string HospCity, string speciality)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string spName = string.Empty;
            if (module.ToLower() == "dc_claims")
            {
                //spName = "USP_REPORT_MIS_DC_CLAIMS_V3"; 
                spName = "USP_REPORT_MIS_DC_CLAIMS_TEST";
            }
            else if (module.ToLower() == "dc_preauth")
            {
                //spName = "USP_REPORT_MIS_DC_PREAUTH_V3";
                spName = "USP_REPORT_MIS_DC_PREAUTH_TEST";
            }
            else if (module.ToLower() == "claims")
            {
                //spName = "USP_REPORT_MIS_CLAIMS_V3";
                spName = "USP_REPORT_MIS_CLAIMS_TEST";
            }
            else
            {
                //spName = "USP_REPORT_MIS_PREAUTH_V3";  
                spName = "USP_REPORT_MIS_PREAUTH_TEST";

            }

            cmd = new SqlCommand(spName, connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }


            if (dateType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@dateType", dateType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dateType", DBNull.Value);
            }

            if (fromDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@status", status);
            }
            else
            {
                cmd.Parameters.AddWithValue("@status", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }
            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }
            if (package.Length > 0)
            {
                cmd.Parameters.AddWithValue("@package", package);
            }
            else
            {
                cmd.Parameters.AddWithValue("@package", DBNull.Value);
            }

            if (serviceType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@serviceType", serviceType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@serviceType", DBNull.Value);
            }

            if (HospCity.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCity", HospCity);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCity", DBNull.Value);
            }
            if (speciality.Length > 0)
            {
                cmd.Parameters.AddWithValue("@speciality", speciality);
            }
            else
            {
                cmd.Parameters.AddWithValue("@speciality", DBNull.Value);
            }

            connExpMis.Open();
            cmd.CommandTimeout = 6000;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }



    public DataTable get_Trigger_SameUrnSamePackage(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string spName = string.Empty;
            if (module.ToLower() == "dc_claims")
            {
                spName = "USP_TRIGGER_SAMEURN_SAMEPACKAGE_DC_CL";
            }
            else if (module.ToLower() == "dc_preauth")
            {
                spName = "USP_TRIGGER_SAMEURN_SAMEPACKAGE_DC_PA";
            }
            else if (module.ToLower() == "claims")
            {
                spName = "USP_TRIGGER_SAMEURN_SAMEPACKAGE_CL";
            }
            else
            {
                spName = "USP_TRIGGER_SAMEURN_SAMEPACKAGE_PA";
            }

            cmd = new SqlCommand(spName, connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }


            if (dateType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@dateType", dateType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dateType", DBNull.Value);
            }

            if (fromDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            if (urn.Length > 0)
            {
                cmd.Parameters.AddWithValue("@urn", urn);
            }
            else
            {
                cmd.Parameters.AddWithValue("@urn", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }
            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }
            if (package.Length > 0)
            {
                cmd.Parameters.AddWithValue("@package", package);
            }
            else
            {
                cmd.Parameters.AddWithValue("@package", DBNull.Value);
            }

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_Trigger_SamePackageInWeek(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string spName = string.Empty;
            spName = "USP_TRIGGER_SAMEPACKAGE_INWEEK_PA";

            cmd = new SqlCommand(spName, connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }


            if (dateType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@dateType", dateType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dateType", DBNull.Value);
            }

            if (fromDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            if (urn.Length > 0)
            {
                cmd.Parameters.AddWithValue("@urn", urn);
            }
            else
            {
                cmd.Parameters.AddWithValue("@urn", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }
            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }
            if (package.Length > 0)
            {
                cmd.Parameters.AddWithValue("@package", package);
            }
            else
            {
                cmd.Parameters.AddWithValue("@package", DBNull.Value);
            }

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_Trigger_EECP_Package(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package, string pr_name)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string spName = string.Empty;
            spName = "USP_TRIGGER_EECP_PA";

            cmd = new SqlCommand(spName, connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }


            if (dateType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@dateType", dateType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dateType", DBNull.Value);
            }

            if (fromDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            if (urn.Length > 0)
            {
                cmd.Parameters.AddWithValue("@urn", urn);
            }
            else
            {
                cmd.Parameters.AddWithValue("@urn", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }
            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }
            if (package.Length > 0)
            {
                cmd.Parameters.AddWithValue("@package", package);
            }
            else
            {
                cmd.Parameters.AddWithValue("@package", DBNull.Value);
            }
            if (pr_name.Length > 0)
            {
                cmd.Parameters.AddWithValue("@pr_name", pr_name);
            }
            else
            {
                cmd.Parameters.AddWithValue("@pr_name", DBNull.Value);
            }
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_Trigger_PAEDIATRIC_Package(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package, string pr_name)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string spName = string.Empty;
            spName = "USP_TRIGGER_PAEDIATRIC_PA";

            cmd = new SqlCommand(spName, connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }


            if (dateType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@dateType", dateType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dateType", DBNull.Value);
            }

            if (fromDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            if (urn.Length > 0)
            {
                cmd.Parameters.AddWithValue("@urn", urn);
            }
            else
            {
                cmd.Parameters.AddWithValue("@urn", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }
            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }
            if (package.Length > 0)
            {
                cmd.Parameters.AddWithValue("@package", package);
            }
            else
            {
                cmd.Parameters.AddWithValue("@package", DBNull.Value);
            }
            if (pr_name.Length > 0)
            {
                cmd.Parameters.AddWithValue("@pr_name", pr_name);
            }
            else
            {
                cmd.Parameters.AddWithValue("@pr_name", DBNull.Value);
            }
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_Trigger_Hospital_NoResponse(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package, string pr_name)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string spName = string.Empty;
            spName = "USP_TRIGGER_HOSPITAL_NORESPONSE_PA";

            cmd = new SqlCommand(spName, connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }


            if (dateType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@dateType", dateType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dateType", DBNull.Value);
            }

            if (fromDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            if (urn.Length > 0)
            {
                cmd.Parameters.AddWithValue("@urn", urn);
            }
            else
            {
                cmd.Parameters.AddWithValue("@urn", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }
            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }
            if (package.Length > 0)
            {
                cmd.Parameters.AddWithValue("@package", package);
            }
            else
            {
                cmd.Parameters.AddWithValue("@package", DBNull.Value);
            }
            if (pr_name.Length > 0)
            {
                cmd.Parameters.AddWithValue("@pr_name", pr_name);
            }
            else
            {
                cmd.Parameters.AddWithValue("@pr_name", DBNull.Value);
            }
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_Trigger_NonEmergencyPackage(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string spName = string.Empty;
            spName = "USP_TRIGGER_NONEMERGENCY_PACKAGE_PA";

            cmd = new SqlCommand(spName, connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }


            if (dateType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@dateType", dateType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dateType", DBNull.Value);
            }

            if (fromDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            if (urn.Length > 0)
            {
                cmd.Parameters.AddWithValue("@urn", urn);
            }
            else
            {
                cmd.Parameters.AddWithValue("@urn", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }
            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }
            if (package.Length > 0)
            {
                cmd.Parameters.AddWithValue("@package", package);
            }
            else
            {
                cmd.Parameters.AddWithValue("@package", DBNull.Value);
            }

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_Trigger_EmergencyAfterSurgery(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string spName = string.Empty;
            spName = "USP_TRIGGER_EMERGENCY_AFTER_SURGERY_CL";

            cmd = new SqlCommand(spName, connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }


            if (dateType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@dateType", dateType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dateType", DBNull.Value);
            }

            if (fromDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            if (urn.Length > 0)
            {
                cmd.Parameters.AddWithValue("@urn", urn);
            }
            else
            {
                cmd.Parameters.AddWithValue("@urn", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }
            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }
            if (package.Length > 0)
            {
                cmd.Parameters.AddWithValue("@package", package);
            }
            else
            {
                cmd.Parameters.AddWithValue("@package", DBNull.Value);
            }

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_Trigger_MedicalOncology(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string spName = string.Empty;
            spName = "USP_TRIGGER_MEDICAL_ONCOLOGY_PA";

            cmd = new SqlCommand(spName, connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }


            if (dateType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@dateType", dateType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dateType", DBNull.Value);
            }

            if (fromDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            if (urn.Length > 0)
            {
                cmd.Parameters.AddWithValue("@urn", urn);
            }
            else
            {
                cmd.Parameters.AddWithValue("@urn", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }
            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }
            if (package.Length > 0)
            {
                cmd.Parameters.AddWithValue("@package", package);
            }
            else
            {
                cmd.Parameters.AddWithValue("@package", DBNull.Value);
            }

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_MIS_Hospital_V1(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate,
        //string status, 
        string zone, string hospCode, string ownerType, string gender, string caste, string package, string serviceType, string HospCity, string speciality)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string spName = string.Empty;
            if (module.ToLower() == "claims")
            {
                spName = "USP_REPORT_MIS_Hospital_CL_TEST";
            }
            else
            {
                spName = "USP_REPORT_MIS_Hospital_PA_TEST";
            }
            cmd = new SqlCommand(spName, connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }


            if (dateType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@dateType", dateType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dateType", DBNull.Value);
            }

            if (fromDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            //if (status.Length > 0)
            //{
            //    cmd.Parameters.AddWithValue("@status", status);
            //}
            //else
            //{
            //    cmd.Parameters.AddWithValue("@status", DBNull.Value);
            //}

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }
            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }
            if (package.Length > 0)
            {
                cmd.Parameters.AddWithValue("@package", package);
            }
            else
            {
                cmd.Parameters.AddWithValue("@package", DBNull.Value);
            }
            if (serviceType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@serviceType", serviceType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@serviceType", DBNull.Value);
            }

            if (HospCity.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCity", HospCity);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCity", DBNull.Value);
            }

            if (speciality.Length > 0)
            {
                cmd.Parameters.AddWithValue("@speciality", speciality);
            }
            else
            {
                cmd.Parameters.AddWithValue("@speciality", DBNull.Value);
            }
            conn1.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }


    public DataTable get_Trigger_AmountDifference(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string spName = string.Empty;

            if (module.ToLower() == "claims")
            {
                spName = "USP_TRIGGER_AMOUNT_DIFFERENCE_CL";
            }
            else
            {
                spName = "USP_TRIGGER_AMOUNT_DIFFERENCE_PA";
            }

            cmd = new SqlCommand(spName, connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }


            if (dateType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@dateType", dateType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dateType", DBNull.Value);
            }

            if (fromDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            if (urn.Length > 0)
            {
                cmd.Parameters.AddWithValue("@urn", urn);
            }
            else
            {
                cmd.Parameters.AddWithValue("@urn", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }
            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }
            if (package.Length > 0)
            {
                cmd.Parameters.AddWithValue("@package", package);
            }
            else
            {
                cmd.Parameters.AddWithValue("@package", DBNull.Value);
            }

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_Trigger_ProlongedStay(string module, string reportType, string refnoPrefix, string dateType, string fromDate, string toDate, string urn, string zone, string hospCode, string ownerType, string gender, string caste, string package)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string spName = string.Empty;
            spName = "USP_TRIGGER_PROLONGED_STAY_CL";

            cmd = new SqlCommand(spName, connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }


            if (dateType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@dateType", dateType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dateType", DBNull.Value);
            }

            if (fromDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            if (urn.Length > 0)
            {
                cmd.Parameters.AddWithValue("@urn", urn);
            }
            else
            {
                cmd.Parameters.AddWithValue("@urn", DBNull.Value);
            }

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);
            }

            if (hospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (ownerType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ownerTpye", ownerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownerTpye", DBNull.Value);
            }

            if (gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }
            if (caste.Length > 0)
            {
                cmd.Parameters.AddWithValue("@caste", caste);
            }
            else
            {
                cmd.Parameters.AddWithValue("@caste", DBNull.Value);
            }
            if (package.Length > 0)
            {
                cmd.Parameters.AddWithValue("@package", package);
            }
            else
            {
                cmd.Parameters.AddWithValue("@package", DBNull.Value);
            }

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }



    public DataTable get_performance_details()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string spName = string.Empty;
            spName = "select  * from PREAUTH_APPCOUNT ";


            cmd = new SqlCommand(spName, connExpMis);
            //cmd.CommandType = CommandType.StoredProcedure;



            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);


            //dt = new DataTable();
            //qry = "select REFNO,EFTFILEID,BankTrnID,convert(varchar,TrnDate,103)TrnDate,PAYMENTSTATUS,(convert(varchar,CONFIRMTIME,103)+' '+RIGHT(convert(varchar,CONFIRMTIME,100),7))CONFIRMTIME,CONFIRMBy from OP_PAYER_EFTDATA where BANK_REFNO in (" + REFNO + ")";
            //cmd = new OleDbCommand(qry, conn);
            ////cmd.Parameters.AddWithValue("vREFNO", REFNO);
            //Da = new OleDbDataAdapter(cmd);
            //Da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_WeeklyReport(string reportType, string firstSubmitDate)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_REPORT_WEEKLY", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@REPORT_TYPE", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@REPORT_TYPE", DBNull.Value);
            }

            if (firstSubmitDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@FirstSubmitDate", firstSubmitDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@FirstSubmitDate", DBNull.Value);
            }

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_SpecialityWiseYearComparison(string reportType, string year1, string year2) //, string serviceType
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {

            string spName = string.Empty;
            //if (serviceType.ToLower() == "claims")
            //{
            //    spName = "USP_REPORT_SPECIALITY_YEAR_COMPARE_CLAIMS_TEST";
            //}
            //else
            //{
            spName = "USP_REPORT_SPECIALITY_YEAR_COMPARE_TEST";
            //}
            cmd = new SqlCommand(spName, connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@REPORT_TYPE", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@REPORT_TYPE", DBNull.Value);
            }

            if (year1.Length > 0)
            {
                cmd.Parameters.AddWithValue("@COMPARE_YEAR1", year1);
            }
            else
            {
                cmd.Parameters.AddWithValue("@COMPARE_YEAR1", DBNull.Value);
            }

            if (year2.Length > 0)
            {
                cmd.Parameters.AddWithValue("@COMPARE_YEAR2", year2);
            }
            else
            {
                cmd.Parameters.AddWithValue("@COMPARE_YEAR2", DBNull.Value);
            }

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_HospitalOwnerType()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sqlCommand = @"SELECT * FROM DASHBOARD_PREAUTH_HOSPITALOWNERTYPE";
            cmd = new SqlCommand(sqlCommand, connExpMis);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }
    public DataTable get_Summery()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sqlCommand = @"select SERVICETYPE, sum(NETPAYBLE) as NETPAYBLE from(
	select isnull(b.SERVICETYPE,'Others') as SERVICETYPE,sum(a.NETPAYBLE) as NETPAYBLE from EXPENDITURE_EPAYMENT_DC a inner join EXPENDITURE_HOSPITAL
	b on a.hospcode=b.HOSPCODE group by isnull(b.SERVICETYPE,'Others')
	union all 
	select isnull(b.SERVICETYPE,'Others')as SERVICETYPE,sum(a.NETPAYBLE) as NETPAYBLE from EXPENDITURE_EPAYMENT a inner join EXPENDITURE_HOSPITAL
	b on a.hospcode=b.HOSPCODE  group by isnull(b.SERVICETYPE,'Others'))d group by d.SERVICETYPE";
            cmd = new SqlCommand(sqlCommand, connExpMis);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable getPreauthStatusYearPrefix()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sqlCommand = @"SELECT * FROM DASHBOARD_PREAUTH_YEAR_STATUS order by  CONVERT(NUMERIC, prefix) asc";
            cmd = new SqlCommand(sqlCommand, connExpMis);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }
    public DataTable Departmentwisesummery()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sqlCommand = @"select * from CMCHISTN.DBO.EXPENSE_ChartData";
            cmd = new SqlCommand(sqlCommand, connExpMis);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }
    public DataTable Catogerywisesummery()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sqlCommand = @"select * from Catogery_Wise_Summery";
            cmd = new SqlCommand(sqlCommand, connExpMis);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }
    public DataTable GetTOTALEXPENDITURE()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sqlCommand = @"select Directorate,fundamtreceived,balance,expenditure from cmchistn.dbo.EXPENDITURE_DASH_Graph";
            cmd = new SqlCommand(sqlCommand, connExpMis);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }
    public DataTable GetPreauthStatus()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sqlCommand = @"SELECT * FROM DASHBOARD_PREAUTH_STATUSWISE";
            cmd = new SqlCommand(sqlCommand, connExpMis);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable GetPreauthStatusYearly()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sqlCommand = @"SELECT * FROM DASHBOARD_PREAUTH_STATUS_YEAR";
            cmd = new SqlCommand(sqlCommand, connExpMis);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable GetPreauth_Zone_OwnerType()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sqlCommand = @"SELECT * FROM DASHBOARD_PREAUTH_ZONE_HOSPITALOWNERTYPE";
            cmd = new SqlCommand(sqlCommand, connExpMis);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }


    public DataTable get_dailyDCPreauthStatusReport()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("Usp_ConsolidateMIS_Preauth_DC_V1", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entitycode", "T_18193");

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_dailyDCClaimsStausReport()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("Usp_ConsolidateMIS_Claims_DC_V1", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entitycode", "T_18193");

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_PrevVsCurrentReport(string date)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("PREV_CURRENT_POLICY_COMPARISION", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@st_date", date);

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }
    public DataTable get_PrevVsCurrentReport_Claim(string date)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("PREV_CURRENT_POLICY_COMPARISION_CLAIM", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@st_date", date);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable GetPreauth_Zone_ServiceType()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sqlCommand = @"SELECT * FROM DASHBOARD_PREAUTH_ZONE_HOSPITALSERVICETYPE";
            cmd = new SqlCommand(sqlCommand, connExpMis);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }
    public DataTable get_MIS_NK48Data(string refnoPrefix, string fromDate, string toDate)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {

            string sqlCommand = @"Select  P.Datetime_new, P.RefNo RefNo, P.TPAZONE Payer_Zone, P.Pr_TPAID , NK48BeneficiaryRefNo NK48_RefNo,
                                    Q.PR_NAME, P.PR_TPA TPA, M.hospcode, M.hospname
                                    from CMCHISTN..PATIENTINFODETAILS P with(nolock)
                                    inner join CMCHISTN_TA..PATIENTINFODETAILS Q with(nolock) on p.NK48BeneficiaryRefNo = q.REFNO
                                    left outer join CMCHISTN..HOSPDETAILS h  with(nolock) on p.REFNO = h.RefNO
                                    left outer join CMCHISTN..MASTERHOSPITAL M  with(nolock) on h.hospname = m.hospname
                                    where p.TPACODE = 'T_18193' and NK48BeneficiaryRefNo<>''  and NK48BeneficiaryRefNo is not null  order by P.Datetime_new desc";

            cmd = new SqlCommand(sqlCommand, conn1);
            conn1.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable GetTNPopulation()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sqlCommand = @"SELECT * FROM Tn_population";
            cmd = new SqlCommand(sqlCommand, connExpMis);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }
    public DataSet GetICRReportSearch_withDate(string tpa, string zone, string policyyear, DateTime? toDate)
    {
        SqlDataAdapter adpt = null;
        DataSet dts = null;
        SqlCommand cmd = null;


        try
        {
            cmd = new SqlCommand("TNNewMisData_V1_Search", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters
            if (!string.IsNullOrEmpty(tpa))
                cmd.Parameters.AddWithValue("@TPA", tpa);
            else
                cmd.Parameters.AddWithValue("@TPA", DBNull.Value);

            if (!string.IsNullOrEmpty(zone))
                cmd.Parameters.AddWithValue("@zone", zone);
            else
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);

            if (!string.IsNullOrEmpty(policyyear))
                cmd.Parameters.AddWithValue("@PolicyYear", policyyear);
            else
                cmd.Parameters.AddWithValue("@PolicyYear", DBNull.Value);

            cmd.Parameters.AddWithValue("@ToDate", toDate);


            connExpMis.Open();
            adpt = new SqlDataAdapter(cmd);
            dts = new DataSet();
            adpt.Fill(dts);
        }
        catch (Exception ex)
        {
            throw;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (connExpMis.State != ConnectionState.Closed) connExpMis.Close();
        }
        return dts;
    }
    public DataSet GetICRReportSearch(string tpa, string zone, string policyyear)
    {
        SqlDataAdapter adpt = null;
        DataSet dts = null;
        SqlCommand cmd = null;


        try
        {
            cmd = new SqlCommand("GetICRDATA", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters
            if (!string.IsNullOrEmpty(tpa))
                cmd.Parameters.AddWithValue("@TPA", tpa);
            else
                cmd.Parameters.AddWithValue("@TPA", DBNull.Value);

            if (!string.IsNullOrEmpty(zone))
                cmd.Parameters.AddWithValue("@zone", zone);
            else
                cmd.Parameters.AddWithValue("@zone", DBNull.Value);

            if (!string.IsNullOrEmpty(policyyear))
                cmd.Parameters.AddWithValue("@policyyear", policyyear);
            else
                cmd.Parameters.AddWithValue("@policyyear", DBNull.Value);

            connExpMis.Open();
            adpt = new SqlDataAdapter(cmd);
            dts = new DataSet();
            adpt.Fill(dts);
        }
        catch (Exception ex)
        {
            throw;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (connExpMis.State != ConnectionState.Closed) connExpMis.Close();
        }
        return dts;
    }



    public DataTable GetICRReport()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sqlCommand = @"select * from TN_REPORT_TBL order by newtpa";
            cmd = new SqlCommand(sqlCommand, connExpMis);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }
    public DataTable GetICRReport_summery()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sqlCommand = @"select * from Dist_Wise_PreauthAMT order by tpa";
            cmd = new SqlCommand(sqlCommand, connExpMis);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }
    public DataTable GetICRReport_90()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sqlCommand = @"select * from TN_REPORT_TBL_90 order by newtpa";
            cmd = new SqlCommand(sqlCommand, connExpMis);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_dailyZoneReport()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_T_18193_AutoMIS_Rpt_ZoneStatistics", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_dailyPackageReport()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_T_18193_AutoMIS_Rpt_PaPrStatistics", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_dailySpecialityReport()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_T_18193_AutoMIS_Rpt_SpecialityStatistics", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_dailyPreauthStatusReport()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("Usp_ConsolidateMIS_Preauth", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entitycode", "T_18193");

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_dailyClaimsStausReport()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("Usp_ConsolidateMIS_Claims", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entitycode", "T_18193");

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }
    public DataTable get_PackageYearlyComparison(string refNoFilter, DateTime? fromDate, DateTime? toDate)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_GetPackageYearlyComparison", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters
            if (!string.IsNullOrEmpty(refNoFilter))
                cmd.Parameters.AddWithValue("@RefNo", refNoFilter);
            else
                cmd.Parameters.AddWithValue("@RefNo", DBNull.Value);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);
            else
                cmd.Parameters.AddWithValue("@FromDate", DBNull.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);
            else
                cmd.Parameters.AddWithValue("@ToDate", DBNull.Value);

            connExpMis.Open();
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (connExpMis.State != ConnectionState.Closed) connExpMis.Close();
        }
        return dt;
    }
    public DataTable get_HospitalYearlyComparison(string refNoFilter, DateTime? fromDate, DateTime? toDate)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_GetHospitalYearlyComparison", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters
            if (!string.IsNullOrEmpty(refNoFilter))
                cmd.Parameters.AddWithValue("@RefNo", refNoFilter);
            else
                cmd.Parameters.AddWithValue("@RefNo", DBNull.Value);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);
            else
                cmd.Parameters.AddWithValue("@FromDate", DBNull.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);
            else
                cmd.Parameters.AddWithValue("@ToDate", DBNull.Value);

            connExpMis.Open();
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (connExpMis.State != ConnectionState.Closed) connExpMis.Close();
        }
        return dt;
    }
    public DataTable get_SpecialityYearlyComparison(string refNoFilter, DateTime? fromDate, DateTime? toDate)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_GetSpecialtyYearlyComparison", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            if (!string.IsNullOrEmpty(refNoFilter))
                cmd.Parameters.AddWithValue("@RefNo", refNoFilter);
            else
                cmd.Parameters.AddWithValue("@RefNo", DBNull.Value);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);
            else
                cmd.Parameters.AddWithValue("@FromDate", DBNull.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);
            else
                cmd.Parameters.AddWithValue("@ToDate", DBNull.Value);

            connExpMis.Open();
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }
    //public DataTable get_PackageYearlyComparison()
    //{
    //    SqlDataAdapter adpt = null;
    //    DataTable dt = null;
    //    SqlCommand cmd = null;
    //    try
    //    {
    //        cmd = new SqlCommand("USP_GetPackageYearlyComparison", connExpMis);
    //        cmd.CommandType = CommandType.StoredProcedure;
    //        connExpMis.Open();
    //        cmd.CommandTimeout = 600;
    //        adpt = new SqlDataAdapter(cmd);
    //        dt = new DataTable();
    //        adpt.Fill(dt);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        if (cmd != null)
    //        {
    //            cmd.Dispose();
    //        }
    //        if (adpt != null)
    //        {
    //            adpt.Dispose();
    //        }
    //        if (connExpMis.State != ConnectionState.Closed)
    //        {
    //            connExpMis.Close();
    //        }
    //    }
    //    return dt;
    //}
    //public DataTable get_HospitalYearlyComparison()
    //{
    //    SqlDataAdapter adpt = null;
    //    DataTable dt = null;
    //    SqlCommand cmd = null;
    //    try
    //    {
    //        cmd = new SqlCommand("USP_GetHospitalYearlyComparison", connExpMis);
    //        cmd.CommandType = CommandType.StoredProcedure;
    //        connExpMis.Open();
    //        cmd.CommandTimeout = 600;
    //        adpt = new SqlDataAdapter(cmd);
    //        dt = new DataTable();
    //        adpt.Fill(dt);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        if (cmd != null)
    //        {
    //            cmd.Dispose();
    //        }
    //        if (adpt != null)
    //        {
    //            adpt.Dispose();
    //        }
    //        if (connExpMis.State != ConnectionState.Closed)
    //        {
    //            connExpMis.Close();
    //        }
    //    }
    //    return dt;
    //}

    //public DataTable get_SpecialityYearlyComparison()
    //{
    //    SqlDataAdapter adpt = null;
    //    DataTable dt = null;
    //    SqlCommand cmd = null;
    //    try
    //    {
    //        cmd = new SqlCommand("USP_GetSpecialtyYearlyComparison", connExpMis);
    //        cmd.CommandType = CommandType.StoredProcedure;
    //        connExpMis.Open();
    //        cmd.CommandTimeout = 600;
    //        adpt = new SqlDataAdapter(cmd);
    //        dt = new DataTable();
    //        adpt.Fill(dt);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        if (cmd != null)
    //        {
    //            cmd.Dispose();
    //        }
    //        if (adpt != null)
    //        {
    //            adpt.Dispose();
    //        }
    //        if (connExpMis.State != ConnectionState.Closed)
    //        {
    //            connExpMis.Close();
    //        }
    //    }
    //    return dt;
    //}
    public DataTable GetPMJAYPackages(string refNoFilter, DateTime? fromDate, DateTime? toDate)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_Get_PMJAY_Package", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters
            if (!string.IsNullOrEmpty(refNoFilter))
                cmd.Parameters.AddWithValue("@RefNoFilter", refNoFilter);
            else
                cmd.Parameters.AddWithValue("@RefNoFilter", DBNull.Value);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);
            else
                cmd.Parameters.AddWithValue("@FromDate", DBNull.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);
            else
                cmd.Parameters.AddWithValue("@ToDate", DBNull.Value);

            connExpMis.Open();
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (connExpMis.State != ConnectionState.Closed) connExpMis.Close();
        }
        return dt;
    }

    public DataTable GetCMCHISPackages(string refNoFilter, DateTime? fromDate, DateTime? toDate)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_Get_CMCHIS_Package", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters
            if (!string.IsNullOrEmpty(refNoFilter))
                cmd.Parameters.AddWithValue("@RefNoFilter", refNoFilter);
            else
                cmd.Parameters.AddWithValue("@RefNoFilter", DBNull.Value);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);
            else
                cmd.Parameters.AddWithValue("@FromDate", DBNull.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);
            else
                cmd.Parameters.AddWithValue("@ToDate", DBNull.Value);

            connExpMis.Open();
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw; // keep "throw;" instead of "throw ex;" to preserve stack trace
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (connExpMis.State != ConnectionState.Closed) connExpMis.Close();
        }
        return dt;
    }

    public DataTable getHospitalWiseRpt()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("usp_Hospital_report_final", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entitycode", "T_18193");

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }


    public DataTable GetDistrictWiseData(string fromdate, string todate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {

            cmd = new SqlCommand("usp_GetEnrollmentReportByDistrict_v1", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            if (fromdate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@FromDate", fromdate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@FromDate", DBNull.Value);
            }

            if (todate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@ToDate", todate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ToDate", DBNull.Value);
            }

            cmd.CommandTimeout = 1000;
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }
    public DataTable getBankpaymentRpt(string processType)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("usp_GetPaymentReport", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            if (processType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Process", processType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Process", DBNull.Value);
            }

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }


    public DataTable getDistrictList()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("GetDistricts", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            conn1.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }


    public DataTable GetHospitalNames()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("GetHospitalNames", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.AddWithValue("@entitycode", "T_18193");

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }



    public DataTable GetPayerzone()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("GetPayerzone", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.AddWithValue("@entitycode", "T_18193");

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }




    public DataTable getHospitalFilter(string tpaname, string govtpvt, string payerzone, string hospname, string policy, string policy2, DateTime? fromdate, DateTime? todate)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("usp_Hospital_report_hospital_V4", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            if (tpaname.Length > 1)
            {
                cmd.Parameters.AddWithValue("@TPA", tpaname);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TPA", DBNull.Value);
            }
            if (govtpvt.Length > 1)
            {
                cmd.Parameters.AddWithValue("@GovtPvt", govtpvt);
            }
            else
            {
                cmd.Parameters.AddWithValue("@GovtPvt", DBNull.Value);
            }
            if (payerzone.Length > 1)
            {
                cmd.Parameters.AddWithValue("@PayerZone", payerzone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PayerZone", DBNull.Value);
            }
            if (hospname.Length > 1)
            {
                cmd.Parameters.AddWithValue("@Hospital", hospname);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Hospital", DBNull.Value);
            }

            if (policy.Length > 1)
            {
                cmd.Parameters.AddWithValue("@PolicyYear", policy);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PolicyYear", DBNull.Value);
            }
            //@PolicyYearDC
            if (policy2.Length > 1)
            {
                cmd.Parameters.AddWithValue("@PolicyYearDC", policy2);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PolicyYearDC", DBNull.Value);
            }

            if (fromdate.HasValue)
            {
                cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromdate.Value;
            }
            else
            {
                cmd.Parameters.AddWithValue("@FromDate", DBNull.Value);
            }

            if (todate.HasValue)
            {
                cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = todate.Value;
            }
            else
            {
                cmd.Parameters.AddWithValue("@ToDate", DBNull.Value);
            }





            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable getTPAGovtPvtShare_PPT()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("usp_Get_TPA_Govt_Pvt_Share_PPT_preauth", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entitycode", "T_18193");

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }



    public DataTable getTPAGovtPvtClaimShare()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("usp_Get_CLAIM_Govt_Pvt_Share_overall", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entitycode", "T_18193");

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }



    public DataTable getTPAGovtPvtclaim_PPT()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("usp_Get_TPA_Govt_Pvt_Share_PPT_Claim", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entitycode", "T_18193");

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }


    public DataTable getTPAGovtPvtNK48PREAUTH()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("usp_Get_TPA_Govt_Pvt_NK48_overall", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entitycode", "T_18193");

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }



    public DataTable getTPAGovtPvtNK48ClaimShare()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("usp_Get_CLAIM_Govt_Pvt_NK48_overall", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entitycode", "T_18193");

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }
    public DataTable getTPAList()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string query = "SELECT DISTINCT UPPER(TPA) AS TPA, TPA_ID FROM DISTRICT";
            cmd = new SqlCommand(query, connExpMis);
            cmd.CommandType = CommandType.Text;  // since it's a direct SQL query
            connExpMis.Open();
            cmd.CommandTimeout = 600;

            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw;  // better than "throw ex" (preserves stack trace)
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }


    public DataTable getclaimpreauthsearch(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();

        string spName = "usp_Combined_TPA_claim_Report_search"; // default

        if (!string.IsNullOrEmpty(payer))
        {
            if (payer.Equals("nk48", StringComparison.OrdinalIgnoreCase))
                spName = "usp_Combined_nk48_CLAIM_Report_search";
            else if (payer.Equals("ppt", StringComparison.OrdinalIgnoreCase))
                spName = "usp_Combined_PPT_CLAIM_Report_search";
            else if (payer.Equals("cmchis-all", StringComparison.OrdinalIgnoreCase))
                spName = "usp_Combined_TPA_claim_Report_search";
            else if (payer.Equals("PMJAY", StringComparison.OrdinalIgnoreCase))
                spName = "usp_Combined_Scheme_claim_Report_search";
            else if (payer.Equals("CMCHIS", StringComparison.OrdinalIgnoreCase))
                spName = "usp_Combined_Scheme_claim_Report_search";
        }

        using (SqlCommand cmd = new SqlCommand(spName, connExpMis))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters only if values are provided
            if (!string.IsNullOrEmpty(entityCode))
                cmd.Parameters.AddWithValue("@entitycode", entityCode);

            if (!string.IsNullOrEmpty(refNo))
                cmd.Parameters.AddWithValue("@RefNoFilter", refNo);

            if (!string.IsNullOrEmpty(payer))
                cmd.Parameters.AddWithValue("@TPAFilter", payer);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);

            using (SqlDataAdapter adpt = new SqlDataAdapter(cmd))
            {
                connExpMis.Open();
                adpt.Fill(dt);
                connExpMis.Close();
            }
        }

        return dt;
    }



    public DataTable getpreauthclaimsearch(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();

        string spName = "usp_Combined_TPA_Report_search"; // default

        if (!string.IsNullOrEmpty(payer))
        {
            if (payer.Equals("nk48", StringComparison.OrdinalIgnoreCase))
                spName = "usp_Combined_nk48_PREAUTH_Report_search";
            else if (payer.Equals("ppt", StringComparison.OrdinalIgnoreCase))
                spName = "usp_Combined_PPT_PREAUTH_Report_search";
            else if (payer.Equals("cmchis-all", StringComparison.OrdinalIgnoreCase))
                spName = "usp_Combined_TPA_Report_search";
            else if (payer.Equals("PMJAY", StringComparison.OrdinalIgnoreCase))
                spName = "usp_Combined_Scheme_PREAUTH_Report_search";
            else if (payer.Equals("cmchis", StringComparison.OrdinalIgnoreCase))
                spName = "usp_Combined_Scheme_PREAUTH_Report_search";
        }

        using (SqlCommand cmd = new SqlCommand(spName, connExpMis))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters only if values are provided
            if (!string.IsNullOrEmpty(entityCode))
                cmd.Parameters.AddWithValue("@entitycode", entityCode);

            if (!string.IsNullOrEmpty(refNo))
                cmd.Parameters.AddWithValue("@RefNoFilter", refNo);

            if (!string.IsNullOrEmpty(payer))
                cmd.Parameters.AddWithValue("@TPAFilter", payer);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);

            using (SqlDataAdapter adpt = new SqlDataAdapter(cmd))
            {
                connExpMis.Open();
                adpt.Fill(dt);
                connExpMis.Close();
            }
        }

        return dt;
    }

    public DataTable getgovtpreauthsearch(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();

        string spName = "usp_Get_TPA_Govt_Pvt_PreauthShare"; // default

        if (!string.IsNullOrEmpty(payer))
        {
            if (payer.Equals("NK-48", StringComparison.OrdinalIgnoreCase))
                spName = "usp_Get_TPA_GovtPvt_NK48_PreauthShare";
            else if (payer.Equals("ppt", StringComparison.OrdinalIgnoreCase))
                spName = "usp_Get_TPA_GovtPvt_PPT_PreauthShare";
            else if (payer.Equals("cmchis", StringComparison.OrdinalIgnoreCase))
                spName = "usp_Get_TPA_Govt_Pvt_PreauthShare";
        }

        using (SqlCommand cmd = new SqlCommand(spName, connExpMis))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters only if values are provided
            if (!string.IsNullOrEmpty(entityCode))
                cmd.Parameters.AddWithValue("@entitycode", entityCode);

            if (!string.IsNullOrEmpty(refNo))
                cmd.Parameters.AddWithValue("@RefNoFilter", refNo);

            if (!string.IsNullOrEmpty(payer))
                cmd.Parameters.AddWithValue("@TPAFilter", payer);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);

            using (SqlDataAdapter adpt = new SqlDataAdapter(cmd))
            {
                connExpMis.Open();
                adpt.Fill(dt);
                connExpMis.Close();
            }
        }

        return dt;
    }

    public DataTable getgovtclaimsearch(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();

        string spName = "usp_Get_TPA_Govt_Pvt_ClaimShare"; // default

        if (!string.IsNullOrEmpty(payer))
        {
            if (payer.Equals("NK-48", StringComparison.OrdinalIgnoreCase))
                spName = "usp_Get_TPA_GovtPvt_NK48_ClaimShare";
            else if (payer.Equals("ppt", StringComparison.OrdinalIgnoreCase))
                spName = "usp_Get_TPA_GovtPvt_PPT_ClaimShare";
            else if (payer.Equals("cmchis", StringComparison.OrdinalIgnoreCase))
                spName = "usp_Get_TPA_Govt_Pvt_ClaimShare";
        }

        using (SqlCommand cmd = new SqlCommand(spName, connExpMis))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters only if values are provided
            if (!string.IsNullOrEmpty(entityCode))
                cmd.Parameters.AddWithValue("@entitycode", entityCode);

            if (!string.IsNullOrEmpty(refNo))
                cmd.Parameters.AddWithValue("@RefNoFilter", refNo);

            if (!string.IsNullOrEmpty(payer))
                cmd.Parameters.AddWithValue("@TPAFilter", payer);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);

            using (SqlDataAdapter adpt = new SqlDataAdapter(cmd))
            {
                connExpMis.Open();
                adpt.Fill(dt);
                connExpMis.Close();
            }
        }

        return dt;
    }

    public DataTable getgovtpreauthsearch_pmjay(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();

        string spName = "usp_Get_TPA_Govt_Pvt_PreauthShare_pmjay"; // default

        //if (!string.IsNullOrEmpty(payer))
        //{
        //    if (payer.Equals("nk48", StringComparison.OrdinalIgnoreCase))
        //        spName = "usp_Get_TPA_GovtPvt_NK48_PreauthShare";
        //    else if (payer.Equals("ppt", StringComparison.OrdinalIgnoreCase))
        //        spName = "usp_Get_TPA_GovtPvt_PPT_PreauthShare";
        //    else if (payer.Equals("cmchis", StringComparison.OrdinalIgnoreCase))
        //        spName = "usp_Get_TPA_Govt_Pvt_PreauthShare";
        //}

        using (SqlCommand cmd = new SqlCommand(spName, connExpMis))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters only if values are provided
            if (!string.IsNullOrEmpty(entityCode))
                cmd.Parameters.AddWithValue("@entitycode", entityCode);

            if (!string.IsNullOrEmpty(refNo))
                cmd.Parameters.AddWithValue("@RefNoFilter", refNo);

            if (!string.IsNullOrEmpty(payer))
                cmd.Parameters.AddWithValue("@TPAFilter", payer);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);

            using (SqlDataAdapter adpt = new SqlDataAdapter(cmd))
            {
                connExpMis.Open();
                adpt.Fill(dt);
                connExpMis.Close();
            }
        }

        return dt;
    }

    public DataTable getgovtclaimsearch_pmjay(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();

        string spName = "usp_Get_TPA_Govt_Pvt_ClaimShare_pmjay"; // default

        //if (!string.IsNullOrEmpty(payer))
        //{
        //    if (payer.Equals("nk48", StringComparison.OrdinalIgnoreCase))
        //        spName = "usp_Get_TPA_GovtPvt_NK48_ClaimShare";
        //    else if (payer.Equals("ppt", StringComparison.OrdinalIgnoreCase))
        //        spName = "usp_Get_TPA_GovtPvt_PPT_ClaimShare";
        //    else if (payer.Equals("cmchis", StringComparison.OrdinalIgnoreCase))
        //        spName = "usp_Get_TPA_Govt_Pvt_ClaimShare";
        //}

        using (SqlCommand cmd = new SqlCommand(spName, connExpMis))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters only if values are provided
            if (!string.IsNullOrEmpty(entityCode))
                cmd.Parameters.AddWithValue("@entitycode", entityCode);

            if (!string.IsNullOrEmpty(refNo))
                cmd.Parameters.AddWithValue("@RefNoFilter", refNo);

            if (!string.IsNullOrEmpty(payer))
                cmd.Parameters.AddWithValue("@TPAFilter", payer);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);

            using (SqlDataAdapter adpt = new SqlDataAdapter(cmd))
            {
                connExpMis.Open();
                adpt.Fill(dt);
                connExpMis.Close();
            }
        }

        return dt;
    }

    public DataTable getgovtpreauthsearch_cmchistn(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();

        string spName = "usp_Get_TPA_Govt_Pvt_PreauthShare_CMCHISTN"; // default

        //if (!string.IsNullOrEmpty(payer))
        //{
        //    if (payer.Equals("nk48", StringComparison.OrdinalIgnoreCase))
        //        spName = "usp_Get_TPA_GovtPvt_NK48_PreauthShare";
        //    else if (payer.Equals("ppt", StringComparison.OrdinalIgnoreCase))
        //        spName = "usp_Get_TPA_GovtPvt_PPT_PreauthShare";
        //    else if (payer.Equals("cmchis", StringComparison.OrdinalIgnoreCase))
        //        spName = "usp_Get_TPA_Govt_Pvt_PreauthShare";
        //}

        using (SqlCommand cmd = new SqlCommand(spName, connExpMis))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters only if values are provided
            if (!string.IsNullOrEmpty(entityCode))
                cmd.Parameters.AddWithValue("@entitycode", entityCode);

            if (!string.IsNullOrEmpty(refNo))
                cmd.Parameters.AddWithValue("@RefNoFilter", refNo);

            if (!string.IsNullOrEmpty(payer))
                cmd.Parameters.AddWithValue("@TPAFilter", payer);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);

            using (SqlDataAdapter adpt = new SqlDataAdapter(cmd))
            {
                connExpMis.Open();
                adpt.Fill(dt);
                connExpMis.Close();
            }
        }

        return dt;
    }

    public DataTable getgovtclaimsearch_cmchistn(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();

        string spName = "usp_Get_TPA_Govt_Pvt_ClaimShare_cmchistn"; // default

        //if (!string.IsNullOrEmpty(payer))
        //{
        //    if (payer.Equals("nk48", StringComparison.OrdinalIgnoreCase))
        //        spName = "usp_Get_TPA_GovtPvt_NK48_ClaimShare";
        //    else if (payer.Equals("ppt", StringComparison.OrdinalIgnoreCase))
        //        spName = "usp_Get_TPA_GovtPvt_PPT_ClaimShare";
        //    else if (payer.Equals("cmchis", StringComparison.OrdinalIgnoreCase))
        //        spName = "usp_Get_TPA_Govt_Pvt_ClaimShare";
        //}

        using (SqlCommand cmd = new SqlCommand(spName, connExpMis))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters only if values are provided
            if (!string.IsNullOrEmpty(entityCode))
                cmd.Parameters.AddWithValue("@entitycode", entityCode);

            if (!string.IsNullOrEmpty(refNo))
                cmd.Parameters.AddWithValue("@RefNoFilter", refNo);

            if (!string.IsNullOrEmpty(payer))
                cmd.Parameters.AddWithValue("@TPAFilter", payer);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);

            using (SqlDataAdapter adpt = new SqlDataAdapter(cmd))
            {
                connExpMis.Open();
                adpt.Fill(dt);
                connExpMis.Close();
            }
        }

        return dt;
    }

    public DataTable getTPAGovtPvtclaimshare(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();

        using (SqlCommand cmd = new SqlCommand("usp_Get_TPA_Govt_Pvt_ClaimShare", connExpMis))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters only if values are provided
            if (!string.IsNullOrEmpty(entityCode))
                cmd.Parameters.AddWithValue("@entitycode", entityCode);

            if (!string.IsNullOrEmpty(refNo))
                cmd.Parameters.AddWithValue("@RefNoFilter", refNo);

            if (!string.IsNullOrEmpty(payer))
                cmd.Parameters.AddWithValue("@TPAFilter", payer);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);

            using (SqlDataAdapter adpt = new SqlDataAdapter(cmd))
            {
                connExpMis.Open();
                adpt.Fill(dt);
                connExpMis.Close();
            }
        }

        return dt;
    }



    public DataTable getTPAGovtPvtSettlementshare(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();

        using (SqlCommand cmd = new SqlCommand("usp_ClaimGovtVsPvt_Settlement_v2", connExpMis))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters only if values are provided
            if (!string.IsNullOrEmpty(entityCode))
                cmd.Parameters.AddWithValue("@entitycode", entityCode);

            if (!string.IsNullOrEmpty(refNo))
                cmd.Parameters.AddWithValue("@RefNoFilter", refNo);

            if (!string.IsNullOrEmpty(payer))
                cmd.Parameters.AddWithValue("@TPAFilter", payer);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);

            using (SqlDataAdapter adpt = new SqlDataAdapter(cmd))
            {
                connExpMis.Open();
                adpt.Fill(dt);
                connExpMis.Close();
            }
        }

        return dt;
    }



    public DataTable getgovtsettlementearch(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();

        string spName = "usp_ClaimGovtVsPvt_Settlement_v2"; // default

        if (!string.IsNullOrEmpty(payer))
        {
            if (payer.Equals("NK-48", StringComparison.OrdinalIgnoreCase))
                spName = "usp_ClaimGovtVsPvt_Settlement_NK48_v1";
            else if (payer.Equals("ppt", StringComparison.OrdinalIgnoreCase))
                spName = "usp_ClaimGovtVsPvt_Settlement_ppt_v1";
            else if (payer.Equals("cmchis", StringComparison.OrdinalIgnoreCase))
                spName = "usp_ClaimGovtVsPvt_Settlement_v2";
        }

        using (SqlCommand cmd = new SqlCommand(spName, connExpMis))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters only if values are provided
            if (!string.IsNullOrEmpty(entityCode))
                cmd.Parameters.AddWithValue("@entitycode", entityCode);

            if (!string.IsNullOrEmpty(refNo))
                cmd.Parameters.AddWithValue("@RefNoFilter", refNo);

            if (!string.IsNullOrEmpty(payer))
                cmd.Parameters.AddWithValue("@TPAFilter", payer);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);

            using (SqlDataAdapter adpt = new SqlDataAdapter(cmd))
            {
                connExpMis.Open();
                adpt.Fill(dt);
                connExpMis.Close();
            }
        }

        return dt;
    }

    public DataTable getgovtsettlementearch_cmchistn(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();

        string spName = "usp_ClaimGovtVsPvt_Settlement_cmchistn"; // default

        //if (!string.IsNullOrEmpty(payer))
        //{
        //    if (payer.Equals("nk48", StringComparison.OrdinalIgnoreCase))
        //        spName = "usp_ClaimGovtVsPvt_Settlement_NK48_v1";
        //    else if (payer.Equals("ppt", StringComparison.OrdinalIgnoreCase))
        //        spName = "usp_ClaimGovtVsPvt_Settlement_ppt_v1";
        //    else if (payer.Equals("cmchis", StringComparison.OrdinalIgnoreCase))
        //        spName = "usp_ClaimGovtVsPvt_Settlement_v2";
        //}

        using (SqlCommand cmd = new SqlCommand(spName, connExpMis))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters only if values are provided
            if (!string.IsNullOrEmpty(entityCode))
                cmd.Parameters.AddWithValue("@entitycode", entityCode);

            if (!string.IsNullOrEmpty(refNo))
                cmd.Parameters.AddWithValue("@RefNoFilter", refNo);

            if (!string.IsNullOrEmpty(payer))
                cmd.Parameters.AddWithValue("@TPAFilter", payer);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);

            using (SqlDataAdapter adpt = new SqlDataAdapter(cmd))
            {
                connExpMis.Open();
                adpt.Fill(dt);
                connExpMis.Close();
            }
        }

        return dt;
    }

    public DataTable getgovtsettlementearch_pmjay(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();

        string spName = "usp_ClaimGovtVsPvt_Settlement_pmjay"; // default

        //if (!string.IsNullOrEmpty(payer))
        //{
        //    if (payer.Equals("nk48", StringComparison.OrdinalIgnoreCase))
        //        spName = "usp_ClaimGovtVsPvt_Settlement_NK48_v1";
        //    else if (payer.Equals("ppt", StringComparison.OrdinalIgnoreCase))
        //        spName = "usp_ClaimGovtVsPvt_Settlement_ppt_v1";
        //    else if (payer.Equals("cmchis", StringComparison.OrdinalIgnoreCase))
        //        spName = "usp_ClaimGovtVsPvt_Settlement_v2";
        //}

        using (SqlCommand cmd = new SqlCommand(spName, connExpMis))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters only if values are provided
            if (!string.IsNullOrEmpty(entityCode))
                cmd.Parameters.AddWithValue("@entitycode", entityCode);

            if (!string.IsNullOrEmpty(refNo))
                cmd.Parameters.AddWithValue("@RefNoFilter", refNo);

            if (!string.IsNullOrEmpty(payer))
                cmd.Parameters.AddWithValue("@TPAFilter", payer);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);

            using (SqlDataAdapter adpt = new SqlDataAdapter(cmd))
            {
                connExpMis.Open();
                adpt.Fill(dt);
                connExpMis.Close();
            }
        }

        return dt;
    }

    public DataTable get_Preauth_Status_wise_govt_pvt(string caseprefix)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("usp_Combined_TPA_Report_v2", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entitycode", "T_18193");
            cmd.Parameters.AddWithValue("@CasePrefix", caseprefix);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_Preauth_Status_wise_govt_pvt_Search(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        DataTable dt = new DataTable();

        string spName = "usp_Combined_TPA_Report_PreauthStatus"; // default

        if (!string.IsNullOrEmpty(payer))
        {
            if (payer.Equals("NK-48", StringComparison.OrdinalIgnoreCase))
                spName = "usp_NK48_Combined_TPA_Report_PreauthStatus_search";
            else if (payer.Equals("ppt", StringComparison.OrdinalIgnoreCase))
                spName = "usp_Get_TPA_GovtPvt_PPT_PreauthStatus_search";
            else if (payer.Equals("pmjay", StringComparison.OrdinalIgnoreCase))
                spName = "usp_Get_TPA_GovtPvt_pmjay_PreauthStatus_search_search";
            else if (payer.Equals("cmchistn", StringComparison.OrdinalIgnoreCase))
                spName = "usp_Get_TPA_GovtPvt_cmchistn_PreauthStatus_search";
        }

        using (SqlCommand cmd = new SqlCommand(spName, connExpMis))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters only if values are provided
            if (!string.IsNullOrEmpty(entityCode))
                cmd.Parameters.AddWithValue("@entitycode", entityCode);

            if (!string.IsNullOrEmpty(refNo))
                cmd.Parameters.AddWithValue("@RefNoFilter", refNo);

            if (!string.IsNullOrEmpty(payer))
                cmd.Parameters.AddWithValue("@TPAFilter", payer);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);

            using (SqlDataAdapter adpt = new SqlDataAdapter(cmd))
            {
                connExpMis.Open();
                adpt.Fill(dt);
                connExpMis.Close();
            }
        }

        return dt;
    }

    public DataTable get_Preauth_Status_wise_govt_search(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null, string Govt = null)
    {

        DataTable dt = new DataTable();

        string spName = "usp_Combined_TPA_Report_Govt_serach"; // default

        if (!string.IsNullOrEmpty(payer))
        {
            if (payer.Equals("NK-48", StringComparison.OrdinalIgnoreCase))
                spName = "usp_nk48_Combined_TPA_Report_Govt_search";
            else if (payer.Equals("ppt", StringComparison.OrdinalIgnoreCase))
                spName = "usp_ppt_Combined_TPA_Report_Govt_search";
            else if (payer.Equals("pmjay", StringComparison.OrdinalIgnoreCase))
                spName = "usp_pmjay_Combined_TPA_Report_Govt_search";
            else if (payer.Equals("cmchistn", StringComparison.OrdinalIgnoreCase))
                spName = "usp_cmchistn_Combined_TPA_Report_Govt_search";
        }

        using (SqlCommand cmd = new SqlCommand(spName, connExpMis))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters only if values are provided
            if (!string.IsNullOrEmpty(entityCode))
                cmd.Parameters.AddWithValue("@entitycode", entityCode);

            if (!string.IsNullOrEmpty(refNo))
                cmd.Parameters.AddWithValue("@RefNoFilter", refNo);

            if (!string.IsNullOrEmpty(payer))
                cmd.Parameters.AddWithValue("@TPAFilter", payer);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);

            if (!string.IsNullOrEmpty(Govt))
                cmd.Parameters.AddWithValue("@Govt", Govt);


            using (SqlDataAdapter adpt = new SqlDataAdapter(cmd))
            {
                connExpMis.Open();
                adpt.Fill(dt);
                connExpMis.Close();
            }
        }

        return dt;
    }

    public DataTable get_Preauth_Status_wise_pvt_search(string entityCode = null, string refNo = null, string payer = null, DateTime? fromDate = null, DateTime? toDate = null, string pvt = null)
    {

        DataTable dt = new DataTable();

        string spName = "usp_Combined_TPA_Report_Govt_serach"; // default

        if (!string.IsNullOrEmpty(payer))
        {
            if (payer.Equals("NK-48", StringComparison.OrdinalIgnoreCase))
                spName = "usp_nk48_Combined_TPA_Report_Govt_search";
            else if (payer.Equals("ppt", StringComparison.OrdinalIgnoreCase))
                spName = "usp_ppt_Combined_TPA_Report_Govt_search";
            else if (payer.Equals("pmjay", StringComparison.OrdinalIgnoreCase))
                spName = "usp_pmjay_Combined_TPA_Report_Govt_search";
            else if (payer.Equals("cmchistn", StringComparison.OrdinalIgnoreCase))
                spName = "usp_cmchistn_Combined_TPA_Report_Govt_search";
        }

        using (SqlCommand cmd = new SqlCommand(spName, connExpMis))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 600;

            // Add parameters only if values are provided
            if (!string.IsNullOrEmpty(entityCode))
                cmd.Parameters.AddWithValue("@entitycode", entityCode);

            if (!string.IsNullOrEmpty(refNo))
                cmd.Parameters.AddWithValue("@RefNoFilter", refNo);

            if (!string.IsNullOrEmpty(payer))
                cmd.Parameters.AddWithValue("@TPAFilter", payer);

            if (fromDate.HasValue)
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);

            if (toDate.HasValue)
                cmd.Parameters.AddWithValue("@ToDate", toDate.Value);

            if (!string.IsNullOrEmpty(pvt))
                cmd.Parameters.AddWithValue("@Govt", pvt);


            using (SqlDataAdapter adpt = new SqlDataAdapter(cmd))
            {
                connExpMis.Open();
                adpt.Fill(dt);
                connExpMis.Close();
            }
        }

        return dt;
    }

    public DataTable get_Preauth_Status_wise_govt(string caseprefix)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("usp_Combined_TPA_Report_Govt", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entitycode", "T_18193");
            cmd.Parameters.AddWithValue("@CasePrefix", caseprefix);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }


    public DataTable get_Preauth_Status_wise_pvt(string caseprefix)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("usp_Combined_TPA_Report_Pvt", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entitycode", "T_18193");
            cmd.Parameters.AddWithValue("@CasePrefix", caseprefix);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable get_REPORT_YEAR_V1()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sqlCommand = @"SELECT * FROM REPORT_YEAR_V1";
            cmd = new SqlCommand(sqlCommand, connExpMis);
            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

}
