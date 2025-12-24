using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.OleDb;
using System.Data.SqlClient;

/// <summary>
/// Summary description for HospitalVisitDAL
/// </summary>
public class HospitalVisitDAL
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    public HospitalVisitDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable FillHospitalVisitInbox(string entitycode, string Status)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            string strQry = "", StrCond = "";
            if (Status == "1")
                StrCond = " And PO_STATUS<>'Submitted' ";
            else
                StrCond = " And PO_STATUS='Submitted' ";

            strQry = @"Select 
	                        HV.HospVisitId, CONVERT(varchar(10),  HV.DateofVisit , 103) DateofVisit, HV.DISTRICT , HV.HospitalName
	                        , PO_STATUS, REPLACE( Latitude, 'Latitude:', '')Latitude, REPLACE(Longitude, 'Longitude:', '')Longitude,HV.VigilanceofficerName , HV.modiffied_date 
                        From HOSPVISIT HV
                        WHERE HV.ENTITYCODE=? " + StrCond;
            //AND STAUS= 
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("entitycode", entitycode);
            //cmd.Parameters.AddWithValue("entitycode", Status);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();

            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    public DataTable FillHospitalVisitInboxSearch(string entitycode, string visitId, string submittedBy, string district, string hospName, string status, string visitDateFrom, string visitDateTo, string submitDateFrom, string submitDateTo)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_HOSPITALVISIT_INBOX_SEARCH", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);

            if (visitId.Length > 2)
            {
                cmd.Parameters.AddWithValue("@VisitID", visitId);
            }
            else
            {
                cmd.Parameters.AddWithValue("@VisitID", DBNull.Value);
            }
            if (submittedBy.Length > 2)
            {
                cmd.Parameters.AddWithValue("@SUBMITTEDBY", submittedBy);
            }
            else
            {
                cmd.Parameters.AddWithValue("@SUBMITTEDBY", DBNull.Value);
            }

            if (district.Length > 2)
            {
                cmd.Parameters.AddWithValue("@DISTRICT", district);
            }
            else
            {
                cmd.Parameters.AddWithValue("@DISTRICT", DBNull.Value);
            }

            if (hospName.Length > 2)
            {
                cmd.Parameters.AddWithValue("@HOSPNAME", hospName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@HOSPNAME", DBNull.Value);
            }

            if (status.Length > 2)
            {
                cmd.Parameters.AddWithValue("@STATUS", status);
            }
            else
            {
                cmd.Parameters.AddWithValue("@STATUS", DBNull.Value);
            }

            if (visitDateFrom.Length > 2)
            {
                cmd.Parameters.AddWithValue("@VISITDATE_FROM", visitDateFrom);
            }
            else
            {
                cmd.Parameters.AddWithValue("@VISITDATE_FROM", DBNull.Value);
            }

            if (visitDateTo.Length > 2)
            {
                cmd.Parameters.AddWithValue("@VISITDATE_TO", visitDateTo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@VISITDATE_TO", DBNull.Value);
            }

            if (submitDateFrom.Length > 2)
            {
                cmd.Parameters.AddWithValue("@SUBMITDATE_FROM", submitDateFrom);
            }
            else
            {
                cmd.Parameters.AddWithValue("@SUBMITDATE_FROM", DBNull.Value);
            }

            if (submitDateTo.Length > 2)
            {
                cmd.Parameters.AddWithValue("@SUBMITDATE_TO", submitDateTo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@SUBMITDATE_TO", DBNull.Value);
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
    public DataTable FillHospitalVisitMIS(string entitycode, string Status, string fromDate, string ToDate)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            string strQry = "", StrCond = "";
            if (Status != "-1")
                StrCond = " And PO_STATUS=?";

            if (fromDate.Length > 8 && ToDate.Length > 8)
            {
                fromDate = fromDate + " 00:00:00.000";
                ToDate = ToDate + " 23:59:59.000";
                StrCond = StrCond + " And HV.modiffied_date between CONVERT(Datetime, '" + fromDate + "',  103)  ANd CONVERT(Datetime, '" + ToDate + "',  103) ";
            }
            else
            {
                StrCond = StrCond + " And HV.modiffied_date > GETDATE()- 30 ";
            }


            strQry = @"Select 
                            HV.*, Convert(Varchar(10), DateofVisit, 103)DateofVisit1
                            ,Convert(Varchar(10), modiffied_date, 103)modiffied_date1 
                            ,Convert(Varchar(10), DateofDPOorDCvisits, 103)DateofDPOorDCvisits1
                            , CONVERT(VARCHAR(10), PO_UPDATEDTIME, 103) + ' ' + RIGHT(CONVERT(VARCHAR, PO_UPDATEDTIME, 100), 7)  PO_UPDATEDTIME1
                            ,Case When DisplaySchemeBoard= 1 Then 'Yes' When DisplaySchemeBoard= 2 Then 'No' Else 'NA' End DisplaySchemeBoard1
                             ,Case When IsCoordinatorRegular= 1 Then 'Yes' When IsCoordinatorRegular= 2 Then 'No' Else 'NA' End IsCoordinatorRegular1  
                             ,Case When IsfacilitiesProvided= 1 Then 'Yes' When IsfacilitiesProvided= 2 Then 'No' Else 'NA' End IsfacilitiesProvided1
                             ,Case When DPOorDCvisits= 1 Then 'Yes' When DPOorDCvisits= 2 Then 'No' Else 'NA' End DPOorDCvisits1         
                        From HOSPVISIT HV
                        WHERE HV.ENTITYCODE=? " + StrCond;
            //AND STAUS= 
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("entitycode", entitycode);
            //cmd.Parameters.AddWithValue("entitycode", Status);

            if (Status != "-1")
                cmd.Parameters.AddWithValue("PO_STATUS", Status);

            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();

            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void InsertHospitavVisitProcess(string status, string remarks, string userid, string visitId)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = new OleDbCommand("USP_INSERT_HOSPITALVISIT", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@pStatus", status);
            cmd.Parameters.AddWithValue("@pRemarks", remarks);
            cmd.Parameters.AddWithValue("@pUserid", userid);
            cmd.Parameters.AddWithValue("@pHospVisitID", visitId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            cmd.Dispose();
        }
    }

    public DataTable FillHospitalVisitData(string entitycode, string VisitId)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            string strQry = "";

            strQry = @"Select 
	                        HV.*, Convert(Varchar(10), DateofVisit, 103)DateofVisit1
                            ,Convert(Varchar(10), modiffied_date, 103)modiffied_date1 
                            ,Convert(Varchar(10), DateofDPOorDCvisits, 103)DateofDPOorDCvisits1
                            , CONVERT(VARCHAR(10), PO_UPDATEDTIME, 103) + ' ' + RIGHT(CONVERT(VARCHAR, PO_UPDATEDTIME, 100), 7)  PO_UPDATEDTIME1
                        From HOSPVISIT HV INNER JOIN LOGINDETAILS LD ON HV.VigilanceofficerName = LD.USERID
                        WHERE LD.ENTITYCODE=? and HospVisitId =? ";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("entitycode", entitycode);
            cmd.Parameters.AddWithValue("VisitId", VisitId);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();

            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
}
