using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;

public partial class CGHS_TPAInternalMail : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    //string refno;
    PreAuthBAL objPreAuth = new PreAuthBAL();
    HelperBAL objhelper = new HelperBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {   
        DataTable Dt = null;
        try
        {
            //if (Session["userid"] == null || Session["userrole"].ToString().Trim().Equals("Viewer") || Session["userrole"].ToString().Trim().Equals("PreAuthorizer"))
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            //}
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
                    if ((Request.QueryString["refno"] != null) && (Request.QueryString["hid"] != null))
                    {
                        string refno = Convert.ToString(Request.QueryString["refno"]);
                        string userid = Convert.ToString(Request.QueryString["refno"]); ;
                        ViewState["DP_refno"] = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                        string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                        if ((DP_refno.Length > 5) && (DP_refno.Length <= 30))
                        {
			    LblRefID_PatientName.Text = DP_refno;
                            if (objhelper.CheckBlackList(DP_refno))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Refno.');window.close();", true);
                            }
                            else
                            {
                                Session["READMSG"] = DP_refno;   // Karthick changed on flagging 15-04-2014
                                Dt = objPreAuth.GetPPNMsgStatus(DP_refno);
                                if (Dt.Rows.Count > 0)
                                {
                                    DataRow odr_status = Dt.Rows[0];
                                    string status = odr_status["INT_MSG_STATUS"].ToString();
                                    string lastpost = odr_status["INT_MSG_LASTPOSTEDBY"].ToString();
                                    if (status.Equals("Y") && lastpost != userid)
                                    {
                                        objPreAuth.UpdatePPNPatMsgStatus(DP_refno);
                                    }
                                }
                                string msgtype = Convert.ToString(Request.QueryString["type"]);
                                FillNewsGrid();
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Refno..');window.close();", true);
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Refno...');window.close();", true);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
            if (Dt != null) Dt.Dispose();
        }
    }

    protected bool FinalValidation()
    {
        objhelper = new HelperBAL();
        string specialCharError = objhelper.SpecialCharacterErrorMsg();
        string subject = TxtSub.Text.Trim();
        string message = TxtNews.Text.Trim();
       
        if (subject.Length < 3)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Message Subject.');", true);
            return false;
        }

        if (message.Length < 3)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Message Content.');", true);
            return false;
        }

        if (subject.Length > 0)
        {
            if (!objhelper.checkSpecialChar((subject)))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + specialCharError + " in Message Subject.');", true);
                return false;
            }
        }

        if (message.Length > 0)
        {
            if (!objhelper.checkSpecialChar((message)))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + specialCharError + " in Message Content.');", true);
                return false;
            }
        }

        return true;
    }

    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        try
        {

            string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            string hid = QueryStringModule.DecryptParam("hid", Convert.ToString(Request.QueryString["hid"]));
            string subject = TxtSub.Text.Trim();
            string message = TxtNews.Text.Trim();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string userrole = Convert.ToString(Session["userrole"]);
            string userid = Convert.ToString(Session["userid"]);
            string msgtype = QueryStringModule.DecryptParam("type", Convert.ToString(Request.QueryString["type"]));  //Convert.ToString(Request.QueryString["type"]);
            
            if (FinalValidation())
            {
                if (message.Length > 1000)
                {
                    message = message.Substring(0, 1000);
                }
                if (msgtype.Equals("PREAUTH") || msgtype.Equals("CLAIMS"))
                {
                    objPreAuth.UpdateInsertPPNInternalMessage(DP_refno, entitycode, hid, subject, message, userrole, userid, msgtype);
                    Lblmsg.Text = "New Message has been Saved !!";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ClearFields();", true);
                }
                else
                {
                    Lblmsg.Text = "Message Not Saved !!";
                }
                FillNewsGrid();
            }            
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void NewsGridView_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    #endregion

    #region PRIVVATE METHODS
    private void FillNewsGrid()
    {
        string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable Dt = null;
        DataTable DtClaim = null;
        try
        {
            Dt = objPreAuth.GetPPNInternalMessage(DP_refno, entitycode, "PREAUTH");
            NewsGridView.DataSource = Dt;
            NewsGridView.DataBind();
            if (Dt.Rows.Count > 0)
            {
                LblPreauth.Text = "PREAUTH MESSAGES";
            }

            DtClaim = objPreAuth.GetPPNInternalMessage(DP_refno, entitycode, "CLAIMS");
            GridViewclaim.DataSource = DtClaim;
            GridViewclaim.DataBind();
            if (DtClaim.Rows.Count > 0)
            {
                LblClaim.Text = "CLAIM MESSAGES";
            }
        }
        finally
        {
            if (Dt != null) Dt.Dispose();
            if (DtClaim != null) DtClaim.Dispose();
        }
    }
    #endregion
}
