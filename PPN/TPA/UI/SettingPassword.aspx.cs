# region Using Directives

using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Oracle.ManagedDataAccess.Client;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.IO;
using Encrypt;

# endregion

public partial class PPN_Hospital_UI_SettingPassword : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("../../../home.aspx");
        }
    }
    protected void SubmitBTN_Click(object sender, EventArgs e)
    {
        string userID = Session["userid"].ToString();
        string currentPasswd = OldPasswordTB.Text;
        Encrypt.FE_Symmetric fe = new Encrypt.FE_Symmetric();
        string encryptedPasswd = fe.EncryptData(currentPasswd,currentPasswd);
        bool execute = false;
        bool confirmPasswd = false;
        
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);

        string selectQuery = "select password from logindetails where userid = '" + userID + "'";
        OracleCommand cmd = new OracleCommand(selectQuery,conn);

        OracleDataReader dataRdr = null;

        try
        {
            conn.Open();
            dataRdr = cmd.ExecuteReader();

            dataRdr.Read();

            if (dataRdr.HasRows)
            {
                if (encryptedPasswd == dataRdr["password"].ToString())
                {
                    execute = true;   
                }
            }
        }
        catch (Exception ex)
        {
            Response.Write("Submit : " + ex.Message);
        }
        finally
        {
            if (dataRdr != null)
                dataRdr.Close();
            
            if (conn != null)
                conn.Close();
        }

        confirmPasswd = (NewPasswordTB.Text == ConfirmPasswordTB.Text)?true:false;


        if (!execute)
        {
            LBLMsg.Text = "Submitted Password is incorrect";
        }
        else
        {
            if (!confirmPasswd)
            {
                LBLMsg.Text = "Password Confirmation Failed";
            }
        }

        if (execute&&confirmPasswd)
        {
            string newPasswd = NewPasswordTB.Text;
            string newEncryptedPasswd = fe.EncryptData(newPasswd, newPasswd);
            string updateQuery = "Update logindetails set password = :password where userid = :userid";
            OracleCommand updateCmd = new OracleCommand(updateQuery, conn);

            updateCmd.Parameters.Add("password", newEncryptedPasswd);
            updateCmd.Parameters.Add("userid", userID);

            try
            {
                conn.Open();
                updateCmd.ExecuteNonQuery();
                LBLMsg.Text = "Password Changed Succesfully";
            }
            catch (Exception ex)
            {
                Response.Write("Update : " + ex.Message);
            }
            finally
            {
                if (conn != null)
                    conn.Close();
            }

        }
    }
    
}


