using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for HISPrintHeaderManageDAL
/// </summary>
public class HISPrintHeaderManageDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public HISPrintHeaderManageDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #endregion

    #region PUBLIC METHODS
    public void SaveUpdateHFImages(string btnText, string headerImg, string footerImg, string entityCode, string userid)
    {
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        string updateQry = "";
        try
        {
            if (btnText.Equals("Save"))
            {
                updateQry = "INSERT INTO HCOMMPRINTHEADER (HEADERIMG,FOOTERIMG,ENTRYBY,ENTRYDATE,ENTITYCODE) VALUES (?,?,?,sysdatetime(),?)";
            }
            else
            {
                updateQry = "UPDATE HCOMMPRINTHEADER SET HEADERIMG=?,FOOTERIMG=?,ENTRYBY=?,ENTRYDATE=sysdatetime() WHERE ENTITYCODE=?";
            }

            cmd = new OleDbCommand(updateQry, conn);
            cmd.Parameters.AddWithValue("@HEADERIMG", headerImg);
            cmd.Parameters.AddWithValue("@FOOTERIMG", footerImg);
            cmd.Parameters.AddWithValue("@ENTRYBY", userid);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entityCode);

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

    public DataTable FillHeaderGrid()
    {
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        try
        {
            string selectQry = "SELECT b.ENTITYNAME,a.ENTITYCODE,a.HEADERIMG,a.FOOTERIMG FROM HCOMMPRINTHEADER a,HSENTITY_VIEW b WHERE a.ENTITYCODE=b.ENTITYCODE ORDER BY LOWER(ENTITYNAME)";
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
