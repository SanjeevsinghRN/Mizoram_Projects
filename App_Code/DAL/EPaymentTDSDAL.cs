using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for TaxServiceTDSInsuranceDAL
/// </summary>
/// 
public class EPaymentTDSDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public EPaymentTDSDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertTaxTDSDetails(EPaymentTDSBO TDSBO, string status)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (status == "Insert")
            {
                sql = "INSERT INTO PAYER_TDSMASTER(TDSWITHPAN,TDSWITHOUTPAN,ST,EDUCESS,OTHERCESS,COUNTRY,FIN_YEAR_TO,FIN_YEAR_FROM) VALUES(?,?,?,?,?,?,CONVERT(datetime,?,103),CONVERT(datetime,?,103))";
            }
            else if (status == "Update")
            {
                sql = " UPDATE PAYER_TDSMASTER SET TDSWITHPAN=?,TDSWITHOUTPAN=?,ST=?,EDUCESS=?,OTHERCESS=?  WHERE COUNTRY=? and FIN_YEAR_TO=CONVERT(datetime,?,103) and FIN_YEAR_FROM=CONVERT(datetime,?,103) ";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vTDSWITHPAN", TDSBO.Tdswithpan);
            cmd.Parameters.AddWithValue("@vTDSWITHOUTPAN", TDSBO.Tdswithoutpan);
            cmd.Parameters.AddWithValue("@vST", TDSBO.St);
            cmd.Parameters.AddWithValue("@vEDUCESS", TDSBO.Educess);
            cmd.Parameters.AddWithValue("@vOTHERCESS", TDSBO.Othercess);
            cmd.Parameters.AddWithValue("@vCOUNTRY", TDSBO.Country);
            cmd.Parameters.AddWithValue("@vFIN_YEAR_TO", TDSBO.Finyearto);
            cmd.Parameters.AddWithValue("@vFIN_YEAR_FROM", TDSBO.Finyearfrom);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public DataTable FillServiceTax(string userRole, string Country)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        bool flag = false;
        string sql = "";
        try
        {
            if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
            {
                sql = "SELECT COUNTRY,(CONVERT(varchar(10),FIN_YEAR_TO,103)) FIN_YEAR_TO,CONVERT(varchar(10),FIN_YEAR_FROM,103) FIN_YEAR_FROM,(CONVERT(varchar(10),FIN_YEAR_FROM,103)+'-'+ CONVERT(varchar(10),FIN_YEAR_TO,103)) FIN_YEAR,TDSWITHPAN,TDSWITHOUTPAN,ST,EDUCESS,OTHERCESS FROM PAYER_TDSMASTER ";
            }
            else if (userRole.Contains("Power User") || userRole.Contains("Finance") || userRole.Contains("Master Viewer"))
            {
                flag = true;
                sql = "SELECT COUNTRY,CONVERT(varchar(10),FIN_YEAR_TO,103) FIN_YEAR_TO,CONVERT(varchar(10),FIN_YEAR_FROM,103) FIN_YEAR_FROM,(CONVERT(varchar(10),FIN_YEAR_FROM,103)+'-'+ CONVERT(varchar(10),FIN_YEAR_TO,103)) FIN_YEAR,ROUND(TDSWITHPAN,2) TDSWITHPAN,ROUND(TDSWITHOUTPAN,2) TDSWITHOUTPAN,ROUND(ST,2) ST,ROUND(EDUCESS,2) EDUCESS ,ROUND(OTHERCESS,2) OTHERCESS FROM PAYER_TDSMASTER where COUNTRY=? ";
            }

            Dt = new DataTable();
            cmd = new OleDbCommand(sql, conn);
            if (flag)
            {
                cmd.Parameters.AddWithValue("vCOUNTRY", Country);
            }
            Da = new OleDbDataAdapter(cmd);
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        finally
        {
            if (Da != null) Da.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Dt;
    }

    public DataTable SelectTaxTDSDetails()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        //string sql = "";
        try
        {
            //string query = "select 'CURRENT' TYPE ,FIN_YEAR_FROM,FIN_YEAR_TO,TDSWITHPAN,TDSWITHOUTPAN,EDUCESS,ST,OTHERCESS from PAYER_TDSMASTER where FIN_YEAR_FROM<=GETDATE() and GETDATE()<=FIN_YEAR_TO UNION select 'PREV' TYPE ,FIN_YEAR_FROM,FIN_YEAR_TO,TDSWITHPAN,TDSWITHOUTPAN,EDUCESS,ST,OTHERCESS from PAYER_TDSMASTER where FIN_YEAR_FROM<=GETDATE()-365 and GETDATE()-365<=FIN_YEAR_TO ";
	    string query = "select 'CURRENT' TYPE ,FIN_YEAR_FROM,FIN_YEAR_TO,TDSWITHPAN,TDSWITHOUTPAN,EDUCESS,ST,OTHERCESS From PAYER_TDSMASTER where FIN_YEAR_FROM<=cast(GETDATE() as date) and cast(GETDATE()as date) <=FIN_YEAR_TO UNION select 'PREV' TYPE ,FIN_YEAR_FROM,FIN_YEAR_TO,TDSWITHPAN,TDSWITHOUTPAN,EDUCESS,ST,OTHERCESS from PAYER_TDSMASTER where FIN_YEAR_FROM<= cast(GETDATE()-365 as datetime)and cast(GETDATE()-365 as date) <=FIN_YEAR_TO";
            cmd = new OleDbCommand(query, conn);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
  
    #endregion

}
