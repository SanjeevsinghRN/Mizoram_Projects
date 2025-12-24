using System;
using System.Data;
using System.Web.UI;
using System.Web;
using System.Configuration;

public partial class Chatroom : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PreAuthBAL objPreAuthBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    HelperBAL objHelperBAL = null;
    string decrefno = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        objPreAuthBAL = new PreAuthBAL();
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
                if (Request.QueryString["refno"] != null)
                {
                    decrefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
                }
                if (!IsPostBack)
                {
                    string refno = decrefno.ToString();
                    string getview = Session["getview"].ToString().Trim();
                    string[] statusArr = new string[2];
                    string userid = Session["userid"].ToString();
                    string[] DetailArr = new string[5];
                    statusArr = objPreAuthBAL.mailstatus(getview, refno);
                    if (statusArr[0].Equals("new") && statusArr[1].CompareTo(userid) == 1 || statusArr[1].CompareTo(userid) == -1)
                    {
                        objPreAuthBAL.Updatepatientinfodetails(refno);
                    }
                    DetailArr = objPreAuthBAL.Patientinfodetails(getview, refno);

                    PatientNameLBL.Text = DetailArr[0].ToString();
                    HospnameLBL.Text = DetailArr[1].ToString();
                    TPAnameLBL.Text = DetailArr[2].ToString();
                    TPAidLBL.Text = DetailArr[3].ToString();
                    refnoLBL.Text = DetailArr[4].ToString();

                    dt = new DataTable();
                    dt = objPreAuthBAL.messagebox(refno);
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
            }
        }
        catch (System.Exception ex)
        {
            Response.Write("ERROR" + ex.Message);
        }
        finally
        {
            objPreAuthBAL = null;
            if (dt != null) dt.Dispose();
        }
    }

    protected void submitbutton_Click(object sender, ImageClickEventArgs e)
    {

        string refno = refnoLBL.Text;
        string message = Message_entry.Text.Trim();
        string date = DateTime.Now.ToString();
        DataTable dt = null;
        objPreAuthBAL = new PreAuthBAL();
        string Username = Session["userid"].ToString();
        try
        {
            objHelperBAL = new HelperBAL();
            string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            if (Message_entry.Text.ToString().Trim().Length < 3)
            {
                Response.Write("Please Enter Ref No (min 3 char.) for Update.");
                return;
            }
            if (Message_entry.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(Message_entry.Text.Trim()))
            {
                Response.Write(specialCharError + " in Search textbox.");
                return;
            }
            if (message.Length > 0)
            {
                objPreAuthBAL.InsertMessageboxDetails(refno, message, Username);

                dt = new DataTable();
                dt = objPreAuthBAL.messagebox(refno);
                GridView1.DataSource = dt;
                GridView1.DataBind();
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
            objPreAuthBAL = null;
        }
    }

    protected void cancelbutton_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            switch (Session["entitytype"].ToString())
            {
                case "H":
                    Response.Redirect("~/PPN/Hospital/UI/HospitalPreauthInbox.aspx");
                    break;
                case "T":
                    Response.Redirect("~/PPN/TPA/UI/TPAInbox.aspx");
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
