using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

public class FieldDoctorDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public FieldDoctorDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable CreateFieldDoctor(string payercode, string providercode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT FIELDDOCID,DOCNAME,FIELDDOCID +' | '+MOBILE+' | '+ EMAIL USERDATA  FROM MASTER_FIELDDOCTOR a,AFF_FIELDDOC_PROVIDER b WHERE a.FIELDDOCID=b.FIELDDOC AND  entitycode=? AND providercode=? and STATUS='Y' ORDER BY DOCNAME ASC";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@payercode", payercode);
            cmd.Parameters.AddWithValue("@providercode", providercode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetFieldDoctorDetails(string payercode, string providercode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            string sql = "SELECT FIELDDOCID,DOCNAME,FIELDDOCID+'|'+MOBILE+'|'+EMAIL USERDATA  FROM MASTER_FIELDDOCTOR a,AFF_FIELDDOC_PROVIDER b WHERE a.FIELDDOCID=b.FIELDDOC AND  entitycode=? AND providercode=? and STATUS='Y' ORDER BY DOCNAME ASC";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.Add("vpayercode", payercode);
            cmd.Parameters.Add("vprovidercode", providercode);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetEnablePayerFieldDoctor(string entityCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT FIELDDOCID,DOCNAME FROM MASTER_FIELDDOCTOR WHERE entitycode=? AND STATUS='Y'";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillReportTemplate()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT a.*,b.ENTITYNAME FROM PAYER_REPORT_TEMPLATE a,HSENTITY_VIEW  b WHERE a.PAYERCODE=b.ENTITYCODE order by b.ENTITYNAME asc";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void InsertReportTemplate(string LBPatSatLetter, string LBDisSummary, string LBFieldReport, string LBDeathDetails,string[] FileName, string userid, string entitycode)
    {
        OleDbCommand cmd = null;
        string qry = "";
        string filename1,filename2,filename3,filename4;

        filename1 = FileName[0];
        filename2 = FileName[1];
        filename3 = FileName[2];
        filename4 = FileName[3];

        try
        {
            if ((LBPatSatLetter.Length > 5) || (LBDisSummary.Length > 5) || (LBFieldReport.Length > 5) || (LBDeathDetails.Length > 5))
            {
                qry = "UPDATE PAYER_REPORT_TEMPLATE set PAT_SAT_LETTER=?,DIS_SUMMARY=?,FIELD_REPORT=?,DEATH_DETAILS=?,UPDATEBY=?,UPDATETIME=getdate() where PAYERCODE=?";
            }
            else
            {
                qry = "INSERT INTO PAYER_REPORT_TEMPLATE(PAT_SAT_LETTER,DIS_SUMMARY,FIELD_REPORT,DEATH_DETAILS,UPDATEBY,UPDATETIME,PAYERCODE) values(?,?,?,?,?,getdate(),?)";
            }
            cmd = new OleDbCommand(qry, conn);
            cmd.Parameters.AddWithValue("@vPAT_SAT_LETTER", filename1);
            cmd.Parameters.AddWithValue("@vDIS_SUMMARY", filename2);
            cmd.Parameters.AddWithValue("@vFIELD_REPORT", filename3);
            cmd.Parameters.AddWithValue("@vDEATH_DETAILS", filename4);

            cmd.Parameters.AddWithValue("@vUPDATEBY", userid);
            cmd.Parameters.AddWithValue("@vPAYERCODE", entitycode);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        catch (Exception Ex)
        {
            throw Ex;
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

    #endregion
}
