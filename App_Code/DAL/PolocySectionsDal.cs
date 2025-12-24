using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Collections;

/// <summary>
/// Summary description for PolocySectionsDal
/// </summary>
public class PolocySectionsDal
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);

    #endregion

    #region CONSTRUCTOR
    public PolocySectionsDal()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void InsPolicySectionDal(PpnPolicySectionBo objpolicyBo, string btnText)
    {
        try
        {
            OleDbCommand cmd = null;
            cmd = conn.CreateCommand();
            string Strsql = "";
            if (btnText.Equals("Add New Section"))
            {
                Strsql = "INSERT INTO PPN_POLICYSECTION(SECTIONID,ENTITYCODE,SECTIONCODE,SECTIONDESC) VALUES(sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQ_HRNEWSID') ,?,?,?)";

            }
            else
            {
                Strsql = " UPDATE PPN_POLICYSECTION SET ENTITYCODE=?,SECTIONCODE=?,SECTIONDESC=?  WHERE SECTIONID=? ";
            }
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", objpolicyBo.ENTITYCODE);
            cmd.Parameters.AddWithValue("@vSECTIONCODE", objpolicyBo.SECTIONCODE);
            cmd.Parameters.AddWithValue("@vSECTIONDESC", objpolicyBo.SECTIONDESC);
            if (btnText.Equals("Update Policy Section"))
            {
                cmd.Parameters.AddWithValue("@vSECTIONID", objpolicyBo.SECTIONID);
            }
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
        }
    }
    public DataTable FillpolicysectionDal(string Entitycode, string Userrole)
    {
        string strsql = "";
        bool flag = false;
        DataTable columnDt = new DataTable();
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            if (Userrole.Contains("HS Power User") || Userrole.Contains("Super"))
            {
                strsql = " SELECT SECTIONID,ENTITYCODE,SECTIONCODE,SECTIONDESC,TPANAME FROM PPN_POLICYSECTION a,MASTERTPA b WHERE a.ENTITYCODE=b.TPACODE ORDER BY TPANAME ASC ";
            }
            else
            {
                flag = true;
                strsql = " SELECT SECTIONID,ENTITYCODE,SECTIONCODE,SECTIONDESC,TPANAME FROM PPN_POLICYSECTION a,MASTERTPA b WHERE a.ENTITYCODE=b.TPACODE and entitycode= ? ";
            }
            cmd = new OleDbCommand(strsql, conn);
            if (flag)
            {
                cmd.Parameters.AddWithValue("ventitycode", Entitycode);
            }
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(columnDt);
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
        }
        return columnDt;
    }

    #endregion

}
