using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for RoleBasedAccessAuthorizationDAL
/// </summary>
public class RoleBasedAccessAuthorizationDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public RoleBasedAccessAuthorizationDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable CreateRBAuthorizationCache()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        try
        {
            string sql = "SELECT a.*,b.FORMNAME,c.WEBCONTROLID,d.ENTITYTYPE_DISPLAY AS ENTITYTYPEDISPLAY,e.ENTITYNAME FROM MASTER_FORM_AUTHORIZATION a,MASTER_WEBFORM b,MASTER_WEBCONTROL c,ENTITYTYPEINFORMATION d, HSENTITY_VIEW e WHERE a.FORMID=b.FORMID AND a.CONTROLID=c.CONTROLID AND a.ENTITYTYPE=d.ENTITYTYPE AND a.ENTITYCODE=e.ENTITYCODE ORDER BY d.ENTITYTYPE_DISPLAY,a.USERROLE,LOWER(b.FORMNAME),LOWER(c.WEBCONTROLID)";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd); 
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void InsertUpdateRBAuthorization(MasterFomAuthorizationBO ObjFromAuthBO, string MUserRole, string VAuthId,string BtnText)
    {
        string sql = "";
        OleDbCommand cmd = null;
        try
        {
            if (BtnText.Equals("Save"))
            {
                sql = "INSERT INTO MASTER_FORM_AUTHORIZATION(ENTITYTYPE,ENTITYCODE,USERROLE,FORMID,CONTROLID,AUTH_STATUS,ENTRYBY,ENTRYDT,AUTH_ID) VALUES(?,?,?,?,?,?,?,sysdatetime(),sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQ_SCHDULE_APPOINTMENT'))";
            }
            else
            {
                sql = "UPDATE MASTER_FORM_AUTHORIZATION SET ENTITYTYPE=?,ENTITYCODE=?,USERROLE=?,FORMID=?,CONTROLID=?,AUTH_STATUS=?,ENTRYBY=?,ENTRYDT=sysdatetime() WHERE AUTH_ID=?";
            }

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYTYPE", ObjFromAuthBO.EntityType);
            cmd.Parameters.AddWithValue("@vENTITYCODE", ObjFromAuthBO.EntityCode);
            cmd.Parameters.AddWithValue("@vUSERROLE", ObjFromAuthBO.UserRole);
            cmd.Parameters.AddWithValue("@vFORMID", ObjFromAuthBO.FromId);
            cmd.Parameters.AddWithValue("@vCONTROLID", ObjFromAuthBO.ControlId);
            cmd.Parameters.AddWithValue("@vAUTH_STATUS", ObjFromAuthBO.AuthStatus);
            cmd.Parameters.AddWithValue("@vENTRYBY", MUserRole);

            if (BtnText.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@AUTH_ID", VAuthId);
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
    #endregion
}
