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

public partial class HighEnd_MeetingApprovePatient : System.Web.UI.Page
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

                    if (Request.QueryString["refno"] != null)
                    {
                        ViewState["meetingId"] = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());

                        if (ViewState["meetingId"].ToString().Length > 0)
                        {
                            fillPatientDetails(ViewState["meetingId"].ToString());
                        }
                        else
                        {
                            lblMessage.Text = "Invalid Parameters";
                        }
                    }

                    if(userrole.ToLower().Equals("highend viewer"))
                    {
                        btnSubmit.Visible = false;
                    }
                    
                }
            }
        }
        catch (ThreadAbortException ex)
        {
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

     protected void saveData()
    {
        try
        {
            string entitytype = Convert.ToString(Session["entitytype"]);

            if (FinalValidation() && ViewState["meetingId"]!=null)
            {
                string tpaCode = Session["entitycode"].ToString();
                string meetingdate = txtDate.Text.Trim();
                string submitBy = Session["userid"].ToString();
                string userrole = Session["userrole"].ToString();
                string userRoleBy = userrole.ToLower().Replace("highend ", "-").ToUpper();

                //----------------------------Highend Patient List--------------------
                DataTable dtProc = new DataTable();
                dtProc.Columns.Add("REFNO");
                dtProc.Columns.Add("STATUS");
                dtProc.Columns.Add("REMARKS");

                foreach (GridViewRow row in GVDisease.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox Remarks = ((TextBox)row.FindControl("txtRemarks"));
		    if (chkAvail.Checked == true)
	            {
                    DataRow dr = dtProc.NewRow();
                    dr["REFNO"] = GVDisease.DataKeys[row.RowIndex].Value.ToString();
                    dr["STATUS"] = chkAvail.Checked == true ? "APPROVED" + userRoleBy : "DENIED" + userRoleBy;
                    dr["REMARKS"] = Remarks.Text.Trim();

                    dtProc.Rows.Add(dr);
                    }
                }

                objHighEndBAL = new HighEndBAL();
                objHighEndBAL.SaveHighEnd_Meeting_Patient_Approve(tpaCode, userrole, submitBy, dtProc);

                string pageUrl = QueryStringModule.Encrypt("MeetingApproveLetter.aspx?meetingId=" + ViewState["meetingId"].ToString() + "&lettertype=uiic");
                Response.Redirect(pageUrl);                 
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BtnSaveYes_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);

            saveData();       
           
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    private void fillPatientDetails(string meetingId)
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
        DataTable dt = objHighEndBAL.GetHighEnd_MeetingList(meetingId,"patient", string.Empty, userrole, userid, entitycode, hospcode);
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
                    CheckBox chkProc = (CheckBox)e.Row.FindControl("checkAvailable");

                    //if (chkProc.ToolTip.ToString().ToLower().Contains("approved"))
                    //    chkProc.Checked = true;
                    //else
                    //    chkProc.Checked = false;

                    
                    string userrole = Session["userrole"].ToString();
                    chkProc.Enabled = false;
                    if (userrole.ToLower().Equals("highend mo") && chkProc.ToolTip.ToString().Equals("APPROVED-UIIC PM"))
                    {
                        chkProc.Enabled = true;
                    }
                    //else if (userrole.ToLower().Equals("highend dd") && chkProc.ToolTip.ToString().Equals("APPROVED-MO"))
                    //{
                    //     chkProc.Enabled = true;
                    //}
                    else if (userrole.ToLower().Equals("highend jd") && chkProc.ToolTip.ToString().Equals("APPROVED-MO"))
                    {
                        chkProc.Enabled = true;
                    }
                    //else if (userrole.ToLower().Equals("highend dd") && chkProc.ToolTip.ToString().Equals("APPROVED-CAO"))
                    //{
                    //    chkProc.Enabled = true;
                    //}
                    //else if (userrole.ToLower().Equals("highend ad") && chkProc.ToolTip.ToString().Equals("APPROVED-DD"))
                    //{
                    //    chkProc.Enabled = true;
                    //}
                    //else if (userrole.ToLower().Equals("highend dro") && chkProc.ToolTip.ToString().Equals("APPROVED-AD"))
                    //{
                    //    chkProc.Enabled = true;
                    //}
                    else if (userrole.ToLower().Equals("highend dro") && chkProc.ToolTip.ToString().Equals("APPROVED-JD"))
                    {
                        chkProc.Enabled = true;
                    }
                    //else if (userrole.ToLower().Equals("highend fa") && chkProc.ToolTip.ToString().Equals("APPROVED-DRO"))
                    //{
                    //    chkProc.Enabled = true;
                    //}
                    else if (userrole.ToLower().Equals("highend pd") && chkProc.ToolTip.ToString().Equals("APPROVED-DRO"))
                    {
                        chkProc.Enabled = true;
                    }            
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtDate_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtDate_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
}