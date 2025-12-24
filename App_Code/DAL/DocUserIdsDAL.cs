using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for DocUserIdsDAL
/// </summary>
public class DocUserIdsDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public DocUserIdsDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void CreateDocUserId(logindetails ObjLoginBO)
    {
        OleDbCommand Icmd = null;
        try
        {
            Icmd = new OleDbCommand("USERMANAGEMENT$CREATE_LOGIN",conn);
            Icmd.CommandType = CommandType.StoredProcedure;
            Icmd.Parameters.AddWithValue("@USERID_VAR", ObjLoginBO.USERID);
            Icmd.Parameters.AddWithValue("@USERNAME_VAR", ObjLoginBO.USERNAME);
            Icmd.Parameters.AddWithValue("@PASSWORD_VAR", ObjLoginBO.PASSWORD);
            Icmd.Parameters.AddWithValue("@CREATORID_VAR", ObjLoginBO.CREATORID);
            Icmd.Parameters.AddWithValue("@CREATORROLE_VAR", ObjLoginBO.CREATORROLE);
            string Email1 = ObjLoginBO.EMAIL;
            if (ObjLoginBO.EMAIL.Length < 9)
            {
                Email1 = "nithya.k@remedinet.com";
            }
            Icmd.Parameters.AddWithValue("@EMAIL_VAR", Email1);
            Icmd.Parameters.AddWithValue("@SECURITYQUESTION_VAR", "Whats your favorite color ?");
            Icmd.Parameters.AddWithValue("@SECURITYANSWER_VAR", "Blue");
            Icmd.Parameters.AddWithValue("@USERROLE_VAR",ObjLoginBO.USERROLE);
            Icmd.Parameters.AddWithValue("@ENTITYCODE_VAR", ObjLoginBO.ENTITYCODE);
            Icmd.Parameters.AddWithValue("@ENTITYTYPE_VAR", ObjLoginBO.ENTITYTYPE);

            Icmd.Parameters.AddWithValue("@LASTNAME_VAR", "");
            Icmd.Parameters.AddWithValue("@DOB_VAR", "");
            Icmd.Parameters.AddWithValue("@ADDRESS_VAR", "");
            Icmd.Parameters.AddWithValue("@CITY_VAR", "");
            Icmd.Parameters.AddWithValue("@STATE_VAR", "");
            Icmd.Parameters.AddWithValue("@PINCODE_VAR", "");
            Icmd.Parameters.AddWithValue("@COUNTRY_VAR", "");
            Icmd.Parameters.AddWithValue("@PHONE_VAR", "");
            Icmd.Parameters.AddWithValue("@MOBILE_VAR", "");

            conn.Open();
            Icmd.ExecuteNonQuery();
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
            if (Icmd != null)
            {
                Icmd.Dispose();
            }
        }
    }

    public DataTable FillConsultanData(string userRole, string searchkey, string entitycode)
    {
        string filter ="";
        string type = "string";
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;
        DataTable dt = new DataTable();
        bool isAdmin = true;
        try
        {
            if (userRole.Contains("Power User") || userRole.Contains("Super"))
            {
                isAdmin = false;
            }
            if (searchkey.Length > 2)
            {
                long mob;
                if (Int64.TryParse(searchkey, out mob))
                {
                    filter += " AND (a.MOBILE LIKE '%'+?+'%')";
                    type = "number";
                }
                else
                {
                    filter += " and (UPPER(a.FIRSTNAME) like '%'+?+'%' OR UPPER(a.SECONDNAME) like '%'+?+'%' OR UPPER(a.FIRSTNAME+' '+a.SECONDNAME) like '%'+?+'%' OR UPPER(b.SPECIALITYNAME) like '%'+?+'%' or UPPER(a.CONSULTANTID) like  '%'+?+'%') ";
                }
            }

            string sql = "SELECT (ISNULL(FIRSTNAME,'')+'  '+ISNULL(SECONDNAME,'')) CONSULTANTNAME,b.SPECIALITYNAME MEDICALSPECIALITY,a.MOBILE,a.EMAIL,CASE WHEN a.CON_STATUS='N' THEN 'Inactive' ELSE 'Active' END STATUS,a.CONSULTANTID userid,c.userid userexist,c.active ISUSERACTIVE,d.HOSPCODE,e.ENTITYNAME,e.ENTITYTYPE FROM HSENTITY_VIEW e,MEDICALSPECIALITY b,AFF_CONSULTANT_HOSP d,MASTERCONSULTANT a LEFT OUTER JOIN LOGINDETAILS c ON (a.CONSULTANTID=c.USERID) WHERE d.CONSULTANTID=a.CONSULTANTID AND a.SPECIALITY=b.SPECIALITYNAME AND e.ENTITYCODE=d.HOSPCODE ";
            if (isAdmin)
            {
                sql += " AND d.HOSPCODE=?";
            }
            sql += filter;
            sql += " ORDER BY UPPER(a.FIRSTNAME),UPPER(a.SECONDNAME)";

            cmd = new OleDbCommand(sql, conn);
            if (isAdmin)
            {
                cmd.Parameters.AddWithValue("@vHOSPCODE", entitycode);
            }
            if (searchkey.Trim().Length > 2)
            {
                if (type.Equals("number"))
                {
                    cmd.Parameters.AddWithValue("@vSEARCHSTR", searchkey);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@vSEARCHSTR", searchkey);
                    cmd.Parameters.AddWithValue("@vSEARCHSTR", searchkey);
                    cmd.Parameters.AddWithValue("@vSEARCHSTR", searchkey);
                    cmd.Parameters.AddWithValue("@vSEARCHSTR", searchkey);
                    cmd.Parameters.AddWithValue("@vSEARCHSTR", searchkey);
                }
            }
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

    public bool IsUserAvailable(string userid)
    {
        bool flag = true;
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        try
        {

            string selectString = "SELECT USERID FROM LOGINDETAILS WHERE USERID=?";

            cmd = new OleDbCommand(selectString, conn);
            cmd.Parameters.AddWithValue("@vUSERID", userid);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                flag = false;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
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
        return flag;
    }

    public void EnableDisableDocID(char status, string userid)
    {
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        try
        {
            string sql = "UPDATE LOGINDETAILS SET ACTIVE=? WHERE userid=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vSTATUS", status);
            cmd.Parameters.AddWithValue("vUSERID", userid);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (odr != null)
            {
                odr.Close();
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
    }
    #endregion
}
