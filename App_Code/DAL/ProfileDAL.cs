using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Data.OleDb;


/// <summary>
/// Summary description for ProfileDal
/// </summary>
public class ProfileDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public ProfileDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void UpdateLoginDetail(logindetails objlogin, LoginProfileBO objprofil)
    {
        OleDbCommand Cmd = null;
        //OleDbCommand CmdProfile = null;
        try
        {
            string UpdateQuery = "POWER_MANAGEUSER_LOGINPROFILE"; //"UPDATE LOGINDETAILS SET USERNAME=?,LASTNAME=?,ADDRESS=?,CITY=?,PINCODE=?,STATE=?,COUNTRY=?,PHONE=?,MOBILE=?,EMAIL=?,DOB=CONVERT(DATETIME,?,103) WHERE USERID=? ";
            //string UpdateLoginProfile = "UPDATE LOGINPROFILE SET EDUCATION=?,EDU_COLLEGE=?,HIGHER_EDUCATION=?,HIGHEREDU_COLLEGE=?,INDUSTRY=?,PROFESSION=? WHERE USERID=? ";
            Cmd = new OleDbCommand(UpdateQuery, conn);
            //CmdProfile = new OleDbCommand(UpdateLoginProfile, conn);
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.Parameters.AddWithValue("@USERID", objlogin.USERID);
            Cmd.Parameters.AddWithValue("@FIRSTNAME", objlogin.USERNAME);
            Cmd.Parameters.AddWithValue("@LASTNAME", objlogin.LASTNAME);
            Cmd.Parameters.AddWithValue("@ADDRESS", objlogin.ADDRESS);
            Cmd.Parameters.AddWithValue("@CITY", objlogin.CITY);
            Cmd.Parameters.AddWithValue("@PINCODE", objlogin.PINCODE);
            Cmd.Parameters.AddWithValue("@STATE", objlogin.STATE);
            Cmd.Parameters.AddWithValue("@COUNTRY", objlogin.COUNTRY);
            Cmd.Parameters.AddWithValue("@PHONE", objlogin.PHONE);
            Cmd.Parameters.AddWithValue("@MOBILE", objlogin.MOBILE);
            Cmd.Parameters.AddWithValue("@EMAIL", objlogin.EMAIL);
            Cmd.Parameters.AddWithValue("@DOB", objlogin.DOB);

            Cmd.Parameters.AddWithValue("@EDUCATION", objprofil.EDUCATION);
            Cmd.Parameters.AddWithValue("@EDU_COLLEGE", objprofil.EDU_COLLEGE);
            Cmd.Parameters.AddWithValue("@HIGHER_EDUCATION", objprofil.HIGHER_EDUCATION);
            Cmd.Parameters.AddWithValue("@HIGHEREDU_COLLEGE", objprofil.HIGHEREDU_COLLEGE);
            Cmd.Parameters.AddWithValue("@INDUSTRY", objprofil.INDUSTRY);
            Cmd.Parameters.AddWithValue("@PROFESSION", objprofil.PROFESSION);


            conn.Open();
            Cmd.ExecuteNonQuery();
            //CmdProfile.ExecuteNonQuery();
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
            if(Cmd!=null)
            Cmd.Dispose();

            //if (CmdProfile != null)
            //CmdProfile.Dispose();
        }
    }

    public void UpdateHealthProfileDetail(LoginProfileBO objprofil)
    {
        OleDbCommand Cmd = null;
        try
        {
            string UpdateQuery = "POWER_MANAGEUSER_LOGINPROFILE_HEALTH"; //"UPDATE LOGINPROFILE SET MED_HISTORY=?,FAMILY_MEDICAL=?,HYPERTENSION=?,DIABETIC=?,ASTHMA=?,CARDIAC=?,BLOODGROUP=?,ALLERGIES_MED=?,ALLERGIES_ENV=?,ALLERGIES_FOOD=?,MEDICAL_CONDITIONS=?,MEDICAL_DOSAGE=? WHERE USERID=?";
            Cmd = new OleDbCommand(UpdateQuery, conn);
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.Parameters.AddWithValue("@VAR_MED_HISTORY", objprofil.MED_HISTORY);
            Cmd.Parameters.AddWithValue("@VAR_FAMILY_MEDICAL", objprofil.FAMILY_MEDICAL);
            Cmd.Parameters.AddWithValue("@VAR_HYPERTENSION", objprofil.HYPERTENSION);
            Cmd.Parameters.AddWithValue("@VAR_DIABETIC", objprofil.DIABETIC);
            Cmd.Parameters.AddWithValue("@VAR_ASTHMA", objprofil.ASTHMA);
            Cmd.Parameters.AddWithValue("@VAR_CARDIAC", objprofil.CARDIAC);
            Cmd.Parameters.AddWithValue("@VAR_BLOODGROUP", objprofil.BLOODGROUP);
            Cmd.Parameters.AddWithValue("@ALLERGIES_MED_VAR", objprofil.ALLERGIES_MED);
            Cmd.Parameters.AddWithValue("@ALLERGIES_ENV_VAR", objprofil.ALLERGIES_ENV);
            Cmd.Parameters.AddWithValue("@ALLERGIES_FOOD_VAR", objprofil.ALLERGIES_FOOD);
            Cmd.Parameters.AddWithValue("@MEDICAL_CONDITIONS_VAR", objprofil.MEDICAL_CONDITIONS);
            Cmd.Parameters.AddWithValue("@MEDICAL_DOSAGE_VAR", objprofil.MEDICAL_DOSAGE);
            Cmd.Parameters.AddWithValue("@VAR_USERID", objprofil.USERID);

            conn.Open();
            Cmd.ExecuteNonQuery();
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
            if(Cmd!=null)
            Cmd.Dispose();
        }
    }

    public void UploadImageDetail(string image,string userid)
    {
        OleDbCommand CmdProfile = null;
        try
        {
            string UpdateLoginProfile = "POWER_MANAGEUSER_LOGINPROFILE_IMAGE"; //"UPDATE LOGINPROFILE SET IMAGE=? WHERE USERID=? ";

            CmdProfile = new OleDbCommand(UpdateLoginProfile, conn);
            CmdProfile.CommandType = CommandType.StoredProcedure;
            CmdProfile.Parameters.AddWithValue("@IMAGE_VAR", image);
            CmdProfile.Parameters.AddWithValue("@USERID", userid);

            conn.Open();
            CmdProfile.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (CmdProfile!=null)
            CmdProfile.Dispose();
        }
    }

    public void InsertImageDetail(string userid)
    {
        OleDbCommand isCmd = null;
        try
        {
            //string ProfileQuery = "INSERT INTO LOGINPROFILE(USERID,IMAGE) VALUES(?,?)";
            //isCmd = new OleDbCommand(ProfileQuery, conn);
            //isCmd.Parameters.AddWithValue("@USERID_VAR", userid);
            //isCmd.Parameters.AddWithValue("@IMAGE_VAR", "nophoto.bmp");
            //conn.Open();
            //isCmd.ExecuteNonQuery();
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
            if (isCmd!=null)
            {
                isCmd.Dispose();
            }
        }
    }

    public string[] GetProfilePassword(string userid)
    {
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        string[] StrArr = new string[2];
        try
        {
            string selectquery = "Select PASSWORD from logindetails where userid=?";
            cmd = new OleDbCommand(selectquery, conn);
            cmd.Parameters.AddWithValue("@vuserid", userid);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                StrArr[0] = "true";
                StrArr[1] = odr["PASSWORD"].ToString();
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
        return StrArr;
    }

    public DataTable GetUserDetail(string userid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adap = null;
        DataTable dt = null;
        try
        {
            string SearchQuery = "SELECT L1.*,L2.*,CONVERT(varchar(10),L1.DOB,103) DOB1 from LOGINDETAILS L1,LOGINPROFILE L2 where L1.userid=? AND L1.userid=L2.userid";
            cmd = new OleDbCommand(SearchQuery, conn);
            cmd.Parameters.AddWithValue("@vuserid", userid);
            //conn.Open();
            //cmd.ExecuteNonQuery();
            Adap = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adap.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (Adap != null)
            {
                Adap.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void UpdateAccountDetail(string encrypt_password, string secquestion, string secanswer, string userid, string email, string updatedBy)
    {
        OleDbCommand cmd=null;
        try
        {
            string UpdateQuery = "POWER_MANAGEUSER_CHANGE_PASSWORD";
            //if (email.Length > 3)
            //{
            //    UpdateQuery = "UPDATE LOGINDETAILS SET PASSWORD=?,SECURITYQUESTION=?,SECURITYANSWER=?,EMAIL=? WHERE USERID=? ";
            //}
            //else
            //{
            //    UpdateQuery = "UPDATE LOGINDETAILS SET PASSWORD=?,SECURITYQUESTION=?,SECURITYANSWER=? WHERE USERID=? ";
            //}
            cmd = new OleDbCommand(UpdateQuery, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@VAR_PASSWORD", encrypt_password);
            cmd.Parameters.AddWithValue("@VAR_SECURITYQUESTION", secquestion);
            cmd.Parameters.AddWithValue("@SECURITYANSWER_VAR", secanswer);
            //if (email.Length > 3)
            //{
            //    cmd.Parameters.AddWithValue("@EMAIL", email);
            //}
            cmd.Parameters.AddWithValue("@EMAIL", email);
            cmd.Parameters.AddWithValue("@USERID", userid);
            if(updatedBy.Length > 3)
                cmd.Parameters.AddWithValue("@UPDATEDBY", updatedBy);
            else
                cmd.Parameters.AddWithValue("@UPDATEDBY", DBNull.Value);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        catch(Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            cmd.Dispose();
        }
    }

    #endregion
}
