using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;
using System.Web;

/// <summary>
/// Summary description for ExcelTemplateMemberDAL
/// </summary>
public class ExcelTemplateMemberDAL
{
    #region PRIVATE FIELDS   
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    # region CONSTRUCTOR
    public ExcelTemplateMemberDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable GetColumns()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        OleDbCommand cmd = null;
        try
        {
            string selectQuery = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME =? UNION SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME =?";
            cmd = new OleDbCommand(selectQuery, conn);
            EntityAdpt = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@tab1", "PAYER_MEMBDEMOGRAPHIC");
            cmd.Parameters.AddWithValue("@tab2", "PAYER_MEMBPOLICY");
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;

    }

    public void CreateColumns(string btnType, string mapfield, string mandatory, string header, string payercode, string excelcolumn)
    {
        OleDbCommand cmd = null;
         string sql="";
         try
         {
             if (btnType == "Save")
             {
                 sql = "INSERT INTO PAYER_EXCELTEMPLATE(MAPPINGFIELD,MANDATORY,EXCELCOL_HEADER,ENTITYCODE,EXCELCOL ) VALUES(?,?,?,?,?)";
             }
             else
             {
                 sql = "UPDATE PAYER_EXCELTEMPLATE set MAPPINGFIELD=?,MANDATORY=?,EXCELCOL_HEADER=?  where ENTITYCODE=? and EXCELCOL=?";
             }
             cmd = new OleDbCommand(sql, conn);
             cmd.Parameters.AddWithValue("@vMAPPINGFIELD", mapfield);
             cmd.Parameters.AddWithValue("@vMANDATORY", mandatory);
             cmd.Parameters.AddWithValue("@vEXCELCOL_HEADER", header);
             cmd.Parameters.AddWithValue("@vENTITYCODE", payercode);
             cmd.Parameters.AddWithValue("@vEXCELCOL", excelcolumn);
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


    public DataTable FillTemplate(string payercode)
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        OleDbCommand cmd = null;
        try
        {
            string selectQuery = "SELECT * FROM PAYER_EXCELTEMPLATE where ENTITYCODE=? order by cast(LTRIM(substring(EXCELCOL,7,DATALength(EXCELCOL)))as int) asc";
            cmd=new OleDbCommand(selectQuery, conn);
            EntityAdpt = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@vPayercode", payercode);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;

    }
    #endregion
}
