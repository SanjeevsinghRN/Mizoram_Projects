using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading;
using System.Globalization;
using System.EnterpriseServices;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using System.IO;
using System.Text;
using System.ComponentModel;
using System.Data.OleDb;
using System.Web.UI.HtmlControls;

public partial class HighEnd_MeetingApproveHospital : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();

    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelperBAL = null;
    HighEndBAL objHighEndBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        objHelperBAL = new HelperBAL();       
        DataTable gdt = new DataTable();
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
                string userrole = Convert.ToString(Session["userRole"]);
                string entitytype = Convert.ToString(Session["entitytype"]);

                if (!IsPostBack)
                {
                    TxtHospital.Text = Session["entityName"].ToString();

                    if (Request.QueryString["meetingId"] != null)
                    {
                        ViewState["meetingId"] = QueryStringModule.DecryptParam("meetingId", Request.QueryString["meetingId"].ToString());

                        if (ViewState["meetingId"].ToString().Length > 0)
                        {
                            fillPatientDetails(ViewState["meetingId"].ToString(), "hospital");
                        }
                        else
                        {
                            lblMessage.Text = "Invalid Parameters";
                        }
                    }
                    
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
           

    public static bool IsNumeric(string checkvalue)
    {
        foreach (char c in checkvalue)
        {
            if (!char.IsDigit(c) && c != '.')
            {
                return false;
            }
        }

        return true;
    }


    private bool FinalValidation()
    {
        lblMessage.Text = "";

        //if (Session["userrole"].ToString().ToLower() != "highend dmo")
        //{
        //    lblMessage.Text = "Invalid login. Please logout and try again !";
        //    return false;
        //}

        if (txtDate.Text.Length < 10)
        {
            lblMessage.Text = "Please Select Date !";
            return false;
        }
      
        return true;

    }

   
    private void fillPatientDetails(string meetingId, string reportType)
    {
        string userrole = Convert.ToString(Session["userRole"]);
        string userid = Convert.ToString(Session["userid"]);
        string entitytype = Session["entitytype"].ToString();
        string entitycode = string.Empty;
        string hospcode = string.Empty;

        if (entitytype == "H")
        {
            hospcode = Convert.ToString(Session["entitycode"]);
        }
        else
        {
            entitycode = Convert.ToString(Session["entitycode"]);
        }


        objHighEndBAL = new HighEndBAL();
        DataTable dt = objHighEndBAL.GetHighEnd_MeetingList(meetingId, reportType, string.Empty, userrole, userid, entitycode, hospcode);
        GVDisease.DataSource = dt;
        GVDisease.DataBind();
       

        if (dt.Rows.Count > 0)
        {
            txtDate.Text = dt.Rows[0]["COMMITTEE_MEETING_DATE1"].ToString();
        }
        else
        {
            lblMessage.Text = "There is no items to show";
        }
    }

    protected void GVDisease_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink hypreffno = (HyperLink)e.Row.Cells[4].Controls[0];
                    hypreffno.NavigateUrl = QueryStringModule.Encrypt(hypreffno.NavigateUrl);

                    string entitytype = Convert.ToString(Session["entitytype"]);
                    if (entitytype.Equals("H"))
                    {
                        Object ob_pdDate = DataBinder.Eval(e.Row.DataItem, "PD_APPROVED_DATE");
                        string pdDate = Convert.ToString(ob_pdDate);
                        hypreffno.Visible = !String.IsNullOrEmpty(pdDate) ? true : false;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("GVDisease_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("GVDisease_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
}