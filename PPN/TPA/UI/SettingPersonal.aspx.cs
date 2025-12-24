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

public partial class PPN_Hospital_UI_SettingPersonal : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            string reDirectURL = "../../../home.aspx";
            Response.Redirect(reDirectURL);
        }
        else
        {
            Page.EnableViewState = false;
            if (!IsPostBack)
            {
                string userID = Session["userid"].ToString();
                FillDetails(userID);
            }
        }
    }

    private void FillDetails(string userID)
    {
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);

        string selectQuery = "SELECT * FROM LOGINDETAILS WHERE USERID = '" + userID + "'";
        //string hospNameQuery = "SELECT TPANAME FROM MASTERTPA WHERE TPACODE = (SELECT ENTITYCODE FROM LOGINDETAILS WHERE USERID = '" + userID + "')";
        OracleCommand cmd = new OracleCommand(selectQuery, conn);
        //OracleCommand getHospNameCmd = new OracleCommand(hospNameQuery, conn);

        OracleDataReader dataReader = null;
        //OracleDataReader hospNameReader = null;

        try
        {
            conn.Open();
            dataReader = cmd.ExecuteReader();
            //hospNameReader = getHospNameCmd.ExecuteReader();

            if (dataReader.HasRows)
            {
                dataReader.Read();
               // hospNameReader.Read();

                NameTB.Text = dataReader["username"].ToString();
                EMailTB.Text = dataReader["email"].ToString();
                SQTB.Text = dataReader["securityquestion"].ToString();
                SATB.Text = dataReader["securityanswer"].ToString();

                AddressTB.Text = dataReader["ADDRESS"].ToString();
                CityTB.Text = dataReader["CITY"].ToString();
                PostalCodeTB.Text = dataReader["PINCODE"].ToString();
                CountryTB.Text = dataReader["COUNTRY"].ToString();
                MobileTB.Text = dataReader["MOBILE"].ToString();
                PhoneTB.Text = dataReader["PHONE"].ToString();

                RoleTB.Text = dataReader["userrole"].ToString();
               // TPATB.Text = hospNameReader["tpaname"].ToString();
                TPATB.Text = Session["entityName"].ToString();

            }

        }
        catch (Exception ex)
        {
            Response.Write("Setting Personal : " + ex.Message);
        }
        finally
        {
            if (dataReader != null)
            {
                dataReader.Close();
            }

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    //private void UpdateDetails(string userID)
    //{
    //    string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
    //    OracleConnection conn = new OracleConnection(connString);

    //    string updateQuery = "UPDATE LOGINDETAILS SET EMAIL = :EMAIL,SECURITYQUESTION = :SQ,SECURITYANSWER = :SA WHERE USERID = '" + userID + "'";
    //    OracleCommand updateCmd = new OracleCommand(updateQuery,conn);

    //    updateCmd.Parameters.Add("EMAIL", EMailTB.Text);
    //    updateCmd.Parameters.Add("SQ", SQTB.Text);
    //    updateCmd.Parameters.Add("SA", SATB.Text);

    //    try
    //    {
    //        conn.Open();

    //        updateCmd.ExecuteNonQuery();
    //    }
    //    catch (Exception ex)
    //    {
    //        Response.Write("Setting Update : " + ex.Message);
    //    }
    //    finally
    //    {
    //        if (conn.State != ConnectionState.Closed)
    //        {
    //            conn.Close();
    //        }
    //    }
    
    //}
    
    protected void SubmitBTN_Click(object sender, EventArgs e)
    {
        string userID = Session["userid"].ToString();
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);
        //string updateInfo = "UPDATE LOGINDETAILS SET  EMAIL=:EMAIL, SECURITYQUESTION=:SECURITYQUESTION, SECURITYANSWER=:SECURITYANSWER WHERE USERID='" + userID + "'  ";
        string updateInfo = "UPDATE LOGINDETAILS SET  EMAIL=:EMAIL, SECURITYQUESTION=:SECURITYQUESTION, SECURITYANSWER=:SECURITYANSWER,ADDRESS=:ADDRESS,CITY=:CITY,PINCODE=:PINCODE,COUNTRY=:COUNTRY,PHONE=:PHONE,MOBILE=:MOBILE WHERE USERID='" + userID + "'  ";
      
        
        OracleCommand Cmd = new OracleCommand(updateInfo, conn);
        Cmd.Parameters.Add("EMAIL",EMailTB.Text.Trim());
        Cmd.Parameters.Add("SECURITYQUESTION",SQTB.Text.Trim());
        Cmd.Parameters.Add("SECURITYANSWER", SATB.Text.Trim());

        Cmd.Parameters.Add("ADDRESS", AddressTB.Text.Trim());
        Cmd.Parameters.Add("CITY", CityTB.Text.Trim());
        Cmd.Parameters.Add("PINCODE", PostalCodeTB.Text.Trim());
        Cmd.Parameters.Add("COUNTRY", CountryTB.Text.Trim());
        Cmd.Parameters.Add("PHONE", PhoneTB.Text.Trim());
        Cmd.Parameters.Add("MOBILE", MobileTB.Text.Trim());

        try
        {
            conn.Open();
            Cmd.ExecuteNonQuery();
            Label1.Text = "Your personal Information has been Updated!";
        }
        
        finally
        {
           // Response.Write("<script>window.alert('Your personal Information has been Updated!')</script>");
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            

        }
        




    }
    
}
