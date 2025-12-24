using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;

public class TaxServiceTDS_InsuranceDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    PayerTDSMasterBO BO=new PayerTDSMasterBO();
    #endregion

    #region PUBLIC METHODS

    public TaxServiceTDS_InsuranceDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public void UpdateInsertTaxServiceTDS_Insurance(PayerTDSMasterBO BO,string Flag)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "";
            if (Flag == "Save")
            {
                sql = "INSERT INTO PAYER_TDSMASTER(TDSWITHPAN,TDSWITHOUTPAN,ST,EDUCESS,OTHERCESS,COUNTRY,FIN_YEAR_TO,FIN_YEAR_FROM) VALUES(?,?,?,?,?,?,?,?)";
            }
            else
            {
                sql = " UPDATE PAYER_TDSMASTER SET TDSWITHPAN=?,TDSWITHOUTPAN=?,ST=?,EDUCESS=?,OTHERCESS=? WHERE COUNTRY=? and FIN_YEAR_TO=? and FIN_YEAR_FROM=? ";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vTDSWITHPAN", BO.TDSWITHPAN);
            cmd.Parameters.AddWithValue("@vTDSWITHOUTPAN",BO.TDSWITHOUTPAN);
            cmd.Parameters.AddWithValue("@vST", BO.ST);
            cmd.Parameters.AddWithValue("@vEDUCESS", BO.EDUCESS);
            cmd.Parameters.AddWithValue("@vOTHERCESS", BO.OTHERCESS);
            cmd.Parameters.AddWithValue("@vCOUNTRY", BO.COUNTRY);
            cmd.Parameters.AddWithValue("@vFIN_YEAR_TO",Convert.ToDateTime(BO.FIN_YEAR_TO));
            cmd.Parameters.AddWithValue("@vFIN_YEAR_FROM", Convert.ToDateTime(BO.FIN_YEAR_FROM));
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

    }

    public DataTable FillServiceTax(string country, string userRole)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable columnDt = null;
        try
        {
            string sql = "";
            bool flag = false;
            if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
            {
                sql = "SELECT COUNTRY,CONVERT(varchar,FIN_YEAR_TO,103)FIN_YEAR_TO,CONVERT(varchar,FIN_YEAR_FROM,103)FIN_YEAR_FROM,(convert(varchar,FIN_YEAR_FROM,103) +  '-' + convert(varchar,FIN_YEAR_TO,103))FIN_YEAR,TDSWITHPAN,TDSWITHOUTPAN,ST,EDUCESS,OTHERCESS FROM PAYER_TDSMASTER ";
            }
            else if (userRole.Contains("Power User") || userRole.Contains("Finance"))
            {
                flag = true;
                sql = "SELECT COUNTRY,CONVERT(varchar,FIN_YEAR_TO,103) FIN_YEAR_TO,CONVERT(varchar,FIN_YEAR_FROM,103) FIN_YEAR_FROM,(Convert(varchar,FIN_YEAR_FROM,103) +'-'+ CONVERT(varchar,FIN_YEAR_TO,103))FIN_YEAR,ROUND(TDSWITHPAN,2) TDSWITHPAN,ROUND(TDSWITHOUTPAN,2) TDSWITHOUTPAN,ROUND(ST,2) ST,ROUND(EDUCESS,2) EDUCESS ,ROUND(OTHERCESS,2) OTHERCESS FROM PAYER_TDSMASTER where COUNTRY=? ";
            }
            cmd = new OleDbCommand(sql, conn);
            if (flag)
            {
                cmd.Parameters.AddWithValue("@COUNTRY", country);
            }
            adpt = new OleDbDataAdapter(cmd);
            columnDt = new DataTable();
            adpt.Fill(columnDt);
        }
        catch (Exception ex)
        {
            throw (ex);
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
        return columnDt;
    }

    #endregion
}
