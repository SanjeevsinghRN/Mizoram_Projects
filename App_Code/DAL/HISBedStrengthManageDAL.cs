using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for HISBedStrengthManageDAL
/// </summary>
public class HISBedStrengthManageDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public HISBedStrengthManageDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveUpdateBed(string entityCode, double currBed, double maxBed, string BtnText, string userid)
    {
        string sql = "";
        OleDbCommand cmd = null;
        try
        {
            if (BtnText.Equals("Save"))
            {
                sql = "INSERT INTO HCOMM_BEDSTRENGTH(MAXBEDS,CURRENTBEDS,ENTRYBY,ENTRYDATE,ENTITYCODE) VALUES (?,?,?,SYSDATETIME(),?)";
            }
            else
            {
                sql = "UPDATE HCOMM_BEDSTRENGTH SET MAXBEDS=?,ENTRYBY=?,ENTRYDATE=SYSDATETIME() WHERE ENTITYCODE=?";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vMAXBEDS", maxBed);
            if (BtnText.Equals("Save"))
            {
                cmd.Parameters.AddWithValue("@vCURRENTBEDS", currBed);
            }
            cmd.Parameters.AddWithValue("@vENTRYBY", userid);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public DataTable FillBedStrength()
    {
        DataTable dt = new DataTable();
        OleDbDataAdapter da = null;
        try
        {
            string selectQry = "SELECT a.ENTITYCODE,b.HOSPNAME ENTITYNAME,a.MAXBEDS,a.CURRENTBEDS,a.ENTRYBY,convert(varchar(10), a.ENTRYDATE,103)+' '+RIGHT(convert(varchar, a.ENTRYDATE,100),7)ENTRYDATE FROM HCOMM_BEDSTRENGTH a,MASTERHOSPITAL b WHERE a.ENTITYCODE=b.HOSPCODE ORDER BY LOWER(b.HOSPNAME)";
            da = new OleDbDataAdapter(selectQry, conn);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null)
            {
                da.Dispose();
            }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        return dt;
    }
    #endregion
}
