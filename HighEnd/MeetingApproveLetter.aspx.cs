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

public partial class HighEnd_MeetingApproveLetter : System.Web.UI.Page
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
                if (!IsPostBack)
                {
                    if (Request.QueryString["meetingId"] != null && Request.QueryString["lettertype"] != null)
                    {
                        string entitycode = Convert.ToString(Session["entitycode"]);
                        ViewState["meetingId"] = QueryStringModule.DecryptParam("meetingId", Request.QueryString["meetingId"].ToString());
                        ViewState["lettertype"] = QueryStringModule.DecryptParam("lettertype", Request.QueryString["lettertype"].ToString());

                        HyperLink_uiic.NavigateUrl = QueryStringModule.Encrypt("MeetingApproveLetter.aspx?meetingId=" + ViewState["meetingId"].ToString() + "&lettertype=uiic");
                        HyperLink_hosp.NavigateUrl = QueryStringModule.Encrypt("MeetingApproveLetter.aspx?meetingId=" + ViewState["meetingId"].ToString() + "&lettertype=hospital");
                        HyperLink_patient.NavigateUrl = QueryStringModule.Encrypt("MeetingApproveLetter.aspx?meetingId=" + ViewState["meetingId"].ToString() + "&lettertype=patient");
                       
                        objHighEndBAL = new HighEndBAL();
                        DataTable dt = objHighEndBAL.GetHighEnd_LetterFormat(entitycode, ViewState["lettertype"].ToString(), ViewState["meetingId"].ToString(),string.Empty);

                        if (dt.Rows.Count > 0)
                        {
                            DataRow drow = dt.Rows[0];
                            txtFromAddress_uiic.Text = drow["FROM_ADDRESS"].ToString().Replace("<", "&lt;").Replace(">", "&gt;");
                            txtToAddress_uiic.Text = drow["TO_ADDRESS"].ToString().Replace("<", "&lt;").Replace(">", "&gt;");
                            txtRocNo_uiic.Text = drow["ROCNO"].ToString().Replace("<", "&lt;").Replace(">", "&gt;");
                            txtSubject_uiic.Text = drow["SUBJECT"].ToString().Replace("<", "&lt;").Replace(">", "&gt;");
                            txtRef_uiic.Text = drow["REF"].ToString().Replace("<", "&lt;").Replace(">", "&gt;");
                            txtContent_uiic.Text = drow["CONTENT"].ToString().Replace("<", "&lt;").Replace(">", "&gt;");
                        }                
                    }
                    else
                    {
                        lblMessage.Text = "Invalid Parameters";
                    }


                    if (ViewState["lettertype"] != null && ViewState["lettertype"].ToString() == "uiic")
                    {
                        HyperLink_hosp.Enabled = false;
                        HyperLink_patient.Enabled = false;
                    }
                    if (ViewState["lettertype"] != null && ViewState["lettertype"].ToString() == "hospital")
                    {
                        HyperLink_uiic.Enabled = false;
                        HyperLink_patient.Enabled = false;
                    }
                    if (ViewState["lettertype"] != null && ViewState["lettertype"].ToString() == "patient")
                    {
                        HyperLink_hosp.Enabled = false;
                        HyperLink_uiic.Enabled = false;
                    }


                    btnSubmit_uiic.Visible = false;
                    string userrole = Session["userrole"].ToString().ToLower();
                    if(userrole.Equals("highend mo") || userrole.Equals("highend cao") || userrole.Equals("highend dd") || userrole.Equals("highend jd") || userrole.Equals("highend dro") || userrole.Equals("highend pd"))
                    {
                        btnSubmit_uiic.Visible = true;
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

        if (txtFromAddress_uiic.Text.Length < 10)
        {
            lblMessage.Text = "Please Enter From Address !";
            return false;
        }
      
        return true;

    }

     protected void saveData()
    {
        try
        {
            string tpaCode = Session["entitycode"].ToString();
            string entitytype = Convert.ToString(Session["entitytype"]);
            string submitBy = Session["userid"].ToString();
            string userrole = Session["userrole"].ToString();

            if (FinalValidation() && ViewState["meetingId"] != null)
            {
                HighEndMeetingBO objMeetingBO = new HighEndMeetingBO();
                objMeetingBO.COMMITTEE_MEETING_ID = ViewState["meetingId"].ToString();
                objMeetingBO.LETTER_TYPE = ViewState["lettertype"].ToString();

                objMeetingBO.FROM_ADDRESS = txtFromAddress_uiic.Text.ToString().Trim().Replace( "&lt;","<").Replace("&gt;",">");
                objMeetingBO.TO_ADDRESS = txtToAddress_uiic.Text.ToString().Trim().Replace("&lt;", "<").Replace("&gt;", ">");
                objMeetingBO.ROCNO = txtRocNo_uiic.Text.ToString().Trim().Replace("&lt;", "<").Replace("&gt;", ">");
                objMeetingBO.SUBJECT = txtSubject_uiic.Text.ToString().Trim().Replace("&lt;", "<").Replace("&gt;", ">");
                objMeetingBO.REF = txtRef_uiic.Text.ToString().Trim().Replace("&lt;", "<").Replace("&gt;", ">");
                objMeetingBO.CONTENT = txtContent_uiic.Text.ToString().Trim().Replace("&lt;", "<").Replace("&gt;", ">");
                objMeetingBO.LETTER_GENERATED_BY = submitBy;

                objHighEndBAL = new HighEndBAL();
                objHighEndBAL.SaveHighEnd_Meeting_Letter(userrole, objMeetingBO);                
            }

            /*if (ViewState["lettertype"] != null && ViewState["lettertype"].ToString() == "uiic")
            {
                string pageUrl = QueryStringModule.Encrypt("MeetingApproveLetterPrint.aspx?meetingId=" + ViewState["meetingId"].ToString() + "&lettertype=" + ViewState["lettertype"].ToString());
                Response.Redirect(pageUrl);
            }
            else
            {
                Response.Redirect("CommitteeMeetingInbox.aspx");
            }*/
            //Session["msg"] = ViewState["lettertype"].ToString().ToUpper() + " Letter Verified";
            //Response.Redirect("CommitteeMeetingInbox.aspx");


        if (ViewState["lettertype"] != null && ViewState["lettertype"].ToString() == "uiic")
        {
            lblMessage.Text = ViewState["lettertype"].ToString().ToUpper() + " Letter Verified";
            string pageUrl = QueryStringModule.Encrypt("MeetingApproveLetter.aspx?meetingId=" + ViewState["meetingId"].ToString() + "&lettertype=hospital");
            Response.Redirect(pageUrl);
            
        }
        if (ViewState["lettertype"] != null && ViewState["lettertype"].ToString() == "hospital")
        {
            lblMessage.Text = ViewState["lettertype"].ToString().ToUpper() + " Letter Verified";
            string pageUrl1 = QueryStringModule.Encrypt("MeetingApproveLetter.aspx?meetingId=" + ViewState["meetingId"].ToString() + "&lettertype=patient");
            Response.Redirect(pageUrl1);
            
        }
        if (ViewState["lettertype"] != null && ViewState["lettertype"].ToString() == "patient")
        {
            
            Session["msg"] = ViewState["lettertype"].ToString().ToUpper() + " Letter Verified";
            Response.Redirect("CommitteeMeetingInbox.aspx");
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

}