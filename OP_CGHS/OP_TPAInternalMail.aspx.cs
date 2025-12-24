using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Configuration;

public partial class OP_CGHS_OP_TPAInternalMail : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    string refno;
    OPPreAuthBAL objOPPreAuthBAL = new OPPreAuthBAL();
    HelperBAL objhelper = new HelperBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decrefno = null;
    string decpatientname = null;
    string dechid = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable Dt = null;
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
                if (Request.QueryString["patientname"] != null)
                {
                    decpatientname = QueryStringModule.DecryptParam("patientname", Request.QueryString["patientname"]);
                }
                if (Request.QueryString["hid"] != null)
                {
                    dechid = QueryStringModule.DecryptParam("hid", Request.QueryString["hid"]);
                }
                if (!IsPostBack)
                {
                    if ((decrefno != null) && (decpatientname != null) && (dechid != null))
                    {
                        refno = Convert.ToString(decrefno);
                        LblRefID_PatientName.Text = decrefno;
                        string userid = Convert.ToString(decrefno); ;
                        if ((refno.Length > 5) && (refno.Length <= 30))
                        {
                            if (objhelper.CheckBlackList(refno))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Refno !!');window.close();", true);
                            }
                            else
                            {
                                Dt = objOPPreAuthBAL.GetPPNMsgStatus(refno);
                                if (Dt.Rows.Count > 0)
                                {
                                    DataRow odr_status = Dt.Rows[0];
                                    string status = odr_status["INT_MSG_STATUS"].ToString();
                                    string lastpost = odr_status["INT_MSG_LASTPOSTEDBY"].ToString();
                                    if (status.Equals("Y") && lastpost != userid)
                                    {
                                        objOPPreAuthBAL.UpdatePPNPatMsgStatus(refno);
                                    }
                                }
                                FillNewsGrid();
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Refno !!');window.close();", true);
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Refno !!');window.close();", true);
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
            refno = Convert.ToString(decrefno);
            string hid = Convert.ToString(dechid);
            string subject = TxtSub.Text.Trim();
            string message = TxtNews.Text.Trim();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string userrole = Convert.ToString(Session["userrole"]);
            string userid = Convert.ToString(Session["userid"]);
            string msgtype = QueryStringModule.DecryptParam("type", Convert.ToString(Request.QueryString["type"]));  //Convert.ToString(Request.QueryString["type"]);
            if (FinalValidation())
            {
                if (subject.Length > 2)
                {
                    if (message.Length > 2)
                    {
                        if (message.Length > 1000)
                        {
                            message = message.Substring(0, 1000);
                        }
                        if (msgtype.Equals("OPPREAUTH") || msgtype.Equals("OPCLAIMS"))
                        {
                            objOPPreAuthBAL.UpdateInsertPPNInternalMessage(refno, entitycode, hid, subject, message, userrole, userid, msgtype);
                            Lblmsg.Text = "New Message has been Saved !!";
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ClearFields();", true);
                        }
                        else
                        {
                            Lblmsg.Text = "Message Not Saved !!";
                        }
                        FillNewsGrid();
                     
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Message Content.');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Message Subject.');", true);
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
    }

    protected void NewsGridView_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    #endregion

    #region PRIVVATE METHODS
    private void FillNewsGrid()
    {
        refno = Convert.ToString(decrefno);
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable Dt = null;
        DataTable DtClaim = null;
        try
        {
            Dt = objOPPreAuthBAL.GetPPNInternalMessage(refno, entitycode, "OPPREAUTH");
            NewsGridView.DataSource = Dt;
            NewsGridView.DataBind();
            if (Dt.Rows.Count > 0)
            {
                LblPreauth.Text = "DC PREAUTH MESSAGES";
            }

            DtClaim = objOPPreAuthBAL.GetPPNInternalMessage(refno, entitycode, "OPCLAIMS");
            GridViewclaim.DataSource = DtClaim;
            GridViewclaim.DataBind();
            if (DtClaim.Rows.Count > 0)
            {
                LblClaim.Text = "DC CLAIM MESSAGES";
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
