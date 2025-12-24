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
/// Summary description for PatientVisitDAL
/// </summary>
public class PatientVisitDAL
{

    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    public PatientVisitDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable FillPatintVisitInbox(string entitycode, string Status)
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
	                    PV.REFNO, PV.VisitID, PV.PR_NAME, PV.PR_MOBILE, PV.HOSPNAME, CONVERT(varchar(10),  PV.DateofVisit , 103) DateofVisit, PV.DISTRICT, PV.PACKAGE_PRO, PV.PatientStatus
                        , PV.PR_POLNO, PO_STATUS, REPLACE(isnull( Latitude, 0), 'Latitude:', '')Latitude, REPLACE(isnull( Longitude,0), 'Longitude:', '')Longitude,pv.VigilanceofficerName, pv.modiffied_date
                    From PATIENTVISIT PV INNER JOIN PATIENTINFODETAILS PD ON PV.REFNO = PD.REFNO 
                    WHERE PV.modiffied_date > = GETDATE()-100 and PD.TPACODE=? " + StrCond;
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

    public DataTable FillPatintVisitInboxSearch(string entitycode, string visitId, string cmchisRefId, string patientName, string submittedBy, string district, string hospName, string status, string visitDateFrom, string visitDateTo, string submitDateFrom, string submitDateTo)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_PATINTVISIT_INBOX_SEARCH", conn1);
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

            if (cmchisRefId.Length > 2)
            {
                cmd.Parameters.AddWithValue("@REFNO", cmchisRefId);
            }
            else
            {
                cmd.Parameters.AddWithValue("@REFNO", DBNull.Value);
            }

            if (patientName.Length > 2)
            {
                cmd.Parameters.AddWithValue("@PR_NAME", patientName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PR_NAME", DBNull.Value);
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
                StrCond = StrCond + " And PV.modiffied_date between CONVERT(Datetime, '" + fromDate + "',  103)  ANd CONVERT(Datetime, '" + ToDate + "',  103) ";
            }
            else
            {
                StrCond = StrCond + " And PV.modiffied_date > GETDATE()- 30 ";
            }

            strQry = @"Select 
                            PV.*
                            , CONVERT(varchar(10),  PV.EXPECTED_DATE_SURGERY , 103) EXPECTED_DATE_SURGERY1
                            , CONVERT(varchar(10),  PV.ADATE , 103) ADATE1       
                            , CONVERT(varchar(10),  PV.DDATE , 103) DDATE1  
                            , Case When Treatment_Satisfied  =1 Then 'Yes' When Treatment_Satisfied= 2 Then 'No' Else 'NA' End Treatment_Satisfied1
                            , Case When MoneyCollection  =1 Then 'Yes' When MoneyCollection= 2 Then 'No' Else 'NA' End MoneyCollection1    
                        From PATIENTVISIT PV 
                        WHERE PV.ENTITYCODE=? " + StrCond;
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
    public DataTable FillPatintVisitData(string VisitId)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            string strQry = "";

            strQry = @"Select 
                           * 
                       From PATIENTVISIT where VisitID=? ";
            cmd = new OleDbCommand(strQry, conn);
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

    public void InsertPatintVisitProcess(string status, string remarks, string userid, string visitId)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = new OleDbCommand("USP_INSERT_PATIENTVISIT", conn);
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
}
