using System;
using System.Data;
using System.Web.UI;
using System.Web;
using System.Configuration;

public partial class OP_PPN_OP_MessageBox : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    OPPreAuthBAL objOPPreAuthBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decrefno = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        objOPPreAuthBAL = new OPPreAuthBAL();
        DataTable dt = null;
        try
        {
            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            {
                Response.Redirect(logoutUrl);
            }
            else
            {
                if (!IsPostBack)
                {
                    if (Request.QueryString["refno"] != null)
                    {
                        decrefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
                    }
                    string refno = decrefno.ToString();
                    //string getview = Session["getview"].ToString().Trim();
                    string[] statusArr = new string[2];
                    string userid = Session["userid"].ToString();
                    string[] DetailArr = new string[5];
                    statusArr = objOPPreAuthBAL.mailstatus(refno);
                    if (statusArr[0].Equals("new") && statusArr[1].CompareTo(userid) == 1 || statusArr[1].CompareTo(userid) == -1)
                    {
                        objOPPreAuthBAL.Updatepatientinfodetails(refno);
                    }
                    DetailArr = objOPPreAuthBAL.Patientinfodetails(refno);

                    PatientNameLBL.Text = DetailArr[0].ToString();
                    HospnameLBL.Text = DetailArr[1].ToString();
                    TPAnameLBL.Text = DetailArr[2].ToString();
                    TPAidLBL.Text = DetailArr[3].ToString();
                    refnoLBL.Text = DetailArr[4].ToString();

                    dt = new DataTable();
                    dt = objOPPreAuthBAL.messagebox(refno);
                    if (dt.Rows.Count > 0)
                    {
                        GridView1.DataSource = dt;
                        GridView1.DataBind();
                    }
                }
            }
        }
        catch (System.Exception ex)
        {
            Response.Write("ERROR" + ex.Message);
        }
        finally
        {
            objOPPreAuthBAL = null;
            if (dt != null) dt.Dispose();
        }
    }

    protected void submitbutton_Click(object sender, ImageClickEventArgs e)
    {

        string refno = refnoLBL.Text;
        string message = Message_entry.Text.Trim();
        string date = DateTime.Now.ToString();
        DataTable dt = null;
        objOPPreAuthBAL = new OPPreAuthBAL();
        string Username = Session["userid"].ToString();
        try
        {
            HelperBAL objHelperBAL = new HelperBAL();
            string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            if (message.Length < 3)
            {
                Response.Write("Please Enter Ref No (min 3 char.) for Message.");
                return;
            }
            if (message.Length > 0 && !objHelperBAL.checkSpecialChar(message))
            {
                Response.Write(specialCharError + " in Message.");
                return;
            }
            if (message.Length > 0)
            {
                objOPPreAuthBAL.InsertMessageboxDetails(refno, message, Username);

                dt = new DataTable();
                dt = objOPPreAuthBAL.messagebox(refno);
                if (dt.Rows.Count > 0)
                {
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
                Message_entry.Text = "";
            }
        }
        catch (System.Exception ex)
        {
            Response.Write("ERROR" + ex.Message);
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objOPPreAuthBAL = null;
        }
    }

    protected void cancelbutton_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            switch (Session["entitytype"].ToString())
            {
                case "D":
                    Response.Redirect("~/OP_PPN/OP_PreAuthInbox.aspx");
                    break;
                case "T":
                    Response.Redirect("~/OP_PPN/OP_PreAuthInbox.aspx");
                    break;
                case "HS":
                    Response.Redirect("~/PPN/TPA/UI/HSInbox.aspx");
                    break;
            }
        }
        catch (System.Exception ex)
        {
            Response.Write("ERROR" + ex.Message);
        }
    }

    #endregion
}
