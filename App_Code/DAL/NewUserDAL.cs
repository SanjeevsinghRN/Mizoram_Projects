using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;

public class NewUserDAL
{
    #region PRIVATE FIELDS
    logindetails BO = new logindetails();
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region PUBLIC METHODS
    public NewUserDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    public void InsertUpdatePowerUser(logindetails BO, string flag)
    {
        OleDbCommand cmd = conn.CreateCommand();
        try
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "POWER_MANAGEUSER";
            cmd.Parameters.AddWithValue("@vFlag", flag);
            cmd.Parameters.AddWithValue("@USERID_VAR", BO.USERID);
            cmd.Parameters.AddWithValue("@USERNAME_VAR", BO.USERNAME);
            cmd.Parameters.AddWithValue("@PASSWORD_VAR", BO.PASSWORD);
            cmd.Parameters.AddWithValue("@CREATORID_VAR", BO.CREATORID);
            cmd.Parameters.AddWithValue("@CREATORROLE_VAR", BO.CREATORROLE);
            cmd.Parameters.AddWithValue("@EMAIL_VAR", BO.EMAIL);
            cmd.Parameters.AddWithValue("@SECURITYQUESTION_VAR", BO.SECURITYQUESTION);
            cmd.Parameters.AddWithValue("@SECURITYANSWER_VAR", BO.SECURITYANSWER);
            cmd.Parameters.AddWithValue("@USERROLE_VAR", BO.USERROLE);
            cmd.Parameters.AddWithValue("@DEUSERROLE_VAR", BO.DEFAULT_USERROLE);
            cmd.Parameters.AddWithValue("@ENTITYCODE_VAR", BO.ENTITYCODE);
            cmd.Parameters.AddWithValue("@ENTITYTYPE_VAR", BO.ENTITYTYPE);
            cmd.Parameters.AddWithValue("@LASTNAME_VAR", "");
            cmd.Parameters.AddWithValue("@DOB_VAR", "");
            cmd.Parameters.AddWithValue("@ADDRESS_VAR", "");
            cmd.Parameters.AddWithValue("@CITY_VAR", "");
            cmd.Parameters.AddWithValue("@STATE_VAR", "");
            cmd.Parameters.AddWithValue("@PINCODE_VAR", "");
            cmd.Parameters.AddWithValue("@COUNTRY_VAR", "");
            cmd.Parameters.AddWithValue("@PHONE_VAR", BO.PHONE);
            cmd.Parameters.AddWithValue("@MOBILE_VAR", BO.MOBILE);
            cmd.Parameters.AddWithValue("@District_VAR", BO.DISTRICT);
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

    public void ResetPowerUserStatus(string UserID, string Status, string updatedBy)
    {
        OleDbCommand Reset_Cmd = null;
        try
        {

            string enablequery = "";
            enablequery = "POWER_MANAGEUSER_STATUS";  //"update logindetails set active=?,FAILEDATTEMPT=0 where userid=?";
            Reset_Cmd = new OleDbCommand(enablequery, conn);
            Reset_Cmd.CommandType = CommandType.StoredProcedure;
            Reset_Cmd.Parameters.AddWithValue("@active", Status);
            Reset_Cmd.Parameters.AddWithValue("@userid", UserID);
            Reset_Cmd.Parameters.AddWithValue("@updatedBy", updatedBy);
            conn.Open();
            Reset_Cmd.ExecuteNonQuery();

        }
        catch (Exception ex)
        {
             throw (ex);
        }
        finally
        {
            if(Reset_Cmd!=null)Reset_Cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public void ResetPowerUserPasswd(string UserID, string Passwd, string updatedBy)
    {
        OleDbCommand Reset_Cmd = null;
        try
        {
            string enablequery = "POWER_MANAGEUSER_RESET";  //"update logindetails set active='Y',FAILEDATTEMPT=0 ,password=? where userid=?";
            Reset_Cmd = new OleDbCommand(enablequery, conn);
            Reset_Cmd.CommandType = CommandType.StoredProcedure;
            Reset_Cmd.Parameters.AddWithValue("@pass", Passwd);
            Reset_Cmd.Parameters.AddWithValue("@userid", UserID);                  
            Reset_Cmd.Parameters.AddWithValue("@updatedBy", updatedBy);
            conn.Open();
            Reset_Cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
             throw (ex);
        }
        finally
        {
            if(Reset_Cmd!=null)Reset_Cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public logindetails RetrivePowerUser(string UserID)
    {
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        DataTable dt = null;
        DataRow dtrow = null;
        try
        {
            conn.Open();
            string query_main = "SELECT L.USERNAME, L.USERID, L.SECURITYQUESTION, L.SECURITYANSWER, L.ENTITYCODE, L.ENTITYTYPE, L.EMAIL, L.PHONE, L.MOBILE,L.District, L.ACTIVE, STUFF((SELECT ',' + R.USERROLE FROM USER_ROLE R WHERE R.USERID = L.USERID FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS USERROLES, L.USERROLE as DEUSERROLES FROM LOGINDETAILS L WHERE L.USERID = ? GROUP BY L.USERNAME, L.USERID, L.SECURITYQUESTION,  L.SECURITYANSWER, L.ENTITYCODE, L.ENTITYTYPE,L.EMAIL, L.PHONE, L.MOBILE,L.District, L.ACTIVE,L.USERROLE; ";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("@USERID", UserID);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                BO = new logindetails();
                dtrow = dt.Rows[0];
                BO.USERNAME = dtrow["USERNAME"].ToString();
                BO.USERID = dtrow["USERID"].ToString();
                BO.SECURITYANSWER = dtrow["SECURITYANSWER"].ToString();
                BO.EMAIL = dtrow["EMAIL"].ToString();
                BO.SECURITYQUESTION = dtrow["SECURITYQUESTION"].ToString().Trim();
                BO.USERROLE = dtrow["USERROLES"].ToString();
                BO.DEFAULT_USERROLE = dtrow["DEUSERROLES"].ToString();

                BO.ENTITYCODE = dtrow["ENTITYCODE"].ToString();
                BO.ENTITYTYPE = dtrow["ENTITYTYPE"].ToString();
                BO.ACTIVE = dtrow["ACTIVE"].ToString();
                BO.PHONE = dtrow["PHONE"].ToString();
                BO.MOBILE = dtrow["MOBILE"].ToString();
                BO.DISTRICT = dtrow["District"].ToString();

            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
        return BO;
    }

    public DataTable getUserRole(string entitytype, string entitycode, string userRole)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter roleAdpt = null;
        DataTable roleDT = null;
        string roleQry = "";
        string ventitytype = entitytype;
        try
        {
            if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
            {
                roleQry = "select ROLE,MUHCS_ROLE from ENTITY_URL WHERE ENTITYTYPE=? AND RACTIVE='Y' AND ROLE NOT LIKE '%Super%' and MUHCS_ROLE is not null order by MUHCS_ROLE asc ";
            }
            else if (userRole.Contains("LabSync Power User"))
            {
                ventitytype = "C";
                if (entitytype == "L")
                {
                    roleQry = " SELECT ROLE,MUHCS_ROLE from ENTITY_URL WHERE ENTITYTYPE=? AND RACTIVE='Y' AND ROLE NOT LIKE '%Power%' AND ROLE LIKE '%Lab%' and MUHCS_ROLE is not null order by MUHCS_ROLE asc ";

                }
                if (entitytype == "V")
                {
                    roleQry = "SELECT ROLE,MUHCS_ROLE from ENTITY_URL WHERE ENTITYTYPE=? AND RACTIVE='Y' AND ROLE NOT LIKE '%Power%' AND ROLE LIKE '%Vendor%' and MUHCS_ROLE is not null order by MUHCS_ROLE asc";
                }
            }
            else if (userRole.Contains("Power User"))
            {
                roleQry = "select ROLE,MUHCS_ROLE from ENTITY_URL WHERE ENTITYTYPE=? AND RACTIVE='Y' AND ROLE NOT LIKE '%Power%' AND ROLE NOT LIKE '%Super%' and MUHCS_ROLE is not null order by MUHCS_ROLE asc ";
            }
            else if (userRole.Contains("Admin"))
            {
                string subtype = entitycode.Substring(0, 2);
                if (subtype == "L_")
                {
                    ventitytype = "C";
                    roleQry = " SELECT ROLE,MUHCS_ROLE from ENTITY_URL WHERE ENTITYTYPE=? AND RACTIVE='Y' AND ROLE NOT LIKE '%Power%' AND ROLE LIKE '%Lab%' and MUHCS_ROLE is not null order by MUHCS_ROLE asc ";
                }
                else if (subtype == "V_")
                {
                    ventitytype = "C";
                    roleQry = "SELECT ROLE,MUHCS_ROLE from ENTITY_URL WHERE ENTITYTYPE=? AND RACTIVE='Y' AND ROLE NOT LIKE '%Power%' AND ROLE LIKE '%Vendor%' and MUHCS_ROLE is not null order by MUHCS_ROLE asc";
                }
                else
                {
                    roleQry = "select ROLE,MUHCS_ROLE from ENTITY_URL WHERE ENTITYTYPE=? AND RACTIVE='Y' AND ROLE NOT LIKE '%Power%' and MUHCS_ROLE is not null order by MUHCS_ROLE asc ";
                }
            }

            cmd = new OleDbCommand(roleQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYTYPE", ventitytype);
            roleAdpt = new OleDbDataAdapter(cmd);
            roleDT = new DataTable();
            roleAdpt.Fill(roleDT);

        }
        catch (Exception ex)
        {
            throw (ex);
        }

        finally
        {
            if (roleAdpt != null) roleAdpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return roleDT;
    }

    public bool IsUserAvailable(string Userid)
    {
        bool flag = true;
        string userid = Userid.ToString().Trim();
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        try
        {
            string selectString = "select userid from logindetails where userid=?";
            cmd = new OleDbCommand(selectString, conn);
            cmd.Parameters.AddWithValue("@userid", userid);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                flag = false;
            }
           
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return flag;
    }

    public bool IsUserProfileAvailable(string Userid)
    {
        bool flag = true;
        string userid = Userid.ToString().Trim();
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        try
        {
            string selectString = "select userid from LOGINPROFILE where userid=?";
            cmd = new OleDbCommand(selectString, conn);
            cmd.Parameters.AddWithValue("@userid", userid);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                flag = false;
            }

        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return flag;
    }

    public void InsertAgentLoginDetailDal(logindetails LoginBo)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "USERMANAGEMENT$CREATE_LOGIN";
            cmd.Parameters.AddWithValue("@USERID_VAR", LoginBo.USERID);
            cmd.Parameters.AddWithValue("@USERNAME_VAR", LoginBo.USERNAME);
            cmd.Parameters.AddWithValue("@PASSWORD_VAR", LoginBo.PASSWORD);
            cmd.Parameters.AddWithValue("@CREATORID_VAR", LoginBo.CREATORID);
            cmd.Parameters.AddWithValue("@CREATORROLE_VAR", LoginBo.CREATORROLE);
            string Email1 = LoginBo.EMAIL;
            if (LoginBo.EMAIL.Length < 9)
            {
                Email1 = "nithya.k@remedinet.com";

            }
            cmd.Parameters.AddWithValue("@EMAIL_VAR", Email1);
            cmd.Parameters.AddWithValue("@SECURITYQUESTION_VAR", "Whats your favorite color ?");
            cmd.Parameters.AddWithValue("@SECURITYANSWER_VAR", "Blue");
            cmd.Parameters.AddWithValue("@USERROLE_VAR", LoginBo.USERROLE);
            cmd.Parameters.AddWithValue("@ENTITYCODE_VAR", LoginBo.ENTITYCODE);
            cmd.Parameters.AddWithValue("@ENTITYTYPE_VAR", LoginBo.ENTITYTYPE);

            cmd.Parameters.AddWithValue("@LASTNAME_VAR", "");
            cmd.Parameters.AddWithValue("@DOB_VAR", "");
            cmd.Parameters.AddWithValue("@ADDRESS_VAR", "");
            cmd.Parameters.AddWithValue("@CITY_VAR", "");
            cmd.Parameters.AddWithValue("@STATE_VAR", "");
            cmd.Parameters.AddWithValue("@PINCODE_VAR", "");
            cmd.Parameters.AddWithValue("@COUNTRY_VAR", "");
            cmd.Parameters.AddWithValue("@PHONE_VAR", "");
            cmd.Parameters.AddWithValue("@MOBILE_VAR", "");

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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

    public DataTable getHospitalMobileNo(string Hospcode)
    {

        try
        {
            conn.Open();
            DataTable dt = new DataTable();
            
            using (OleDbCommand cmd = new OleDbCommand())
            { 
                //query changes done by Nithya on 31/7/2014 - Mail to LO & DMO
                string query = @"select MOBILE,EMAIL from LOGINDETAILS where ENTITYCODE=? and ENTITYTYPE='H'
                               and USERROLE in ('PayerCoordinator','PreAuthorizer') and ACTIVE='Y' and LEN(EMAIL) > 0";
                cmd.Connection = conn;
                
                cmd.CommandText = query;
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("hospcode", Hospcode);

                using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                {
                    da.Fill(dt);
                }

               
            }
            
            conn.Close();
            return dt;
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
    public string CheckHospitalMobileOrEmail(string mobile, string email)
    {
        string message = "Not Found";
        try
        {
            conn.Open();
            using (OleDbCommand cmd = new OleDbCommand())
            {
                string query = @"
                SELECT 
                    MAX(CASE WHEN MOBILE = ? THEN 'Mobile number exists' END) AS MobileCheck,
                    MAX(CASE WHEN EMAIL = ? THEN 'Email exists' END) AS EmailCheck
                FROM LOGINDETAILS";

                cmd.Connection = conn;
                cmd.CommandText = query;
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@mobile", mobile);
                cmd.Parameters.AddWithValue("@email", email);

                using (OleDbDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string mobileMsg = reader["MobileCheck"] != DBNull.Value ? reader["MobileCheck"].ToString() : "";
                        string emailMsg = reader["EmailCheck"] != DBNull.Value ? reader["EmailCheck"].ToString() : "";

                        if (!string.IsNullOrEmpty(mobileMsg) && !string.IsNullOrEmpty(emailMsg))
                            message = "Mobile number (" + mobile+ ") and Email ("+ email + ") both exist";
                        else if (!string.IsNullOrEmpty(mobileMsg))
                            message = mobile + " " +mobileMsg;
                        else if (!string.IsNullOrEmpty(emailMsg))
                            message = email + " " + emailMsg;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

        return message;
    }

    public string getHospitalMobileNo(string mobile, string email)
    {
        string count = "0";
        try
        {
            conn.Open();
            using (OleDbCommand cmd = new OleDbCommand())
            {
                string query = @"SELECT COUNT(*) FROM LOGINDETAILS WHERE MOBILE = ? OR EMAIL = ?";
                cmd.Connection = conn;
                cmd.CommandText = query;
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@mobile", mobile);
                cmd.Parameters.AddWithValue("@email", email);

                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    count = result.ToString();
                }
            }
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

        return count;
    }
    #endregion
}
