using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class LabSync_SMSEmailFooterMsg : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    SMSEmailFooterMsgBAL ObjSmsBAL = new SMSEmailFooterMsgBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    double cacheExp = 5;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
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
                Lblmsg.Text = "";

                if (!IsPostBack)
                {
                    string userRole = Convert.ToString(Session["userrole"]);
                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {
                        ViewState["USER"] = "HS";
                        FillFooterMessage();
                    }
                    else if (userRole.Contains("Power User") || userRole.Contains("Admin"))
                    {
                        ViewState["USER"] = "ENTITY";
                        FillFooterMessage();
                    }
                    else
                    {
                        Response.Redirect(logoutUrl);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }

    protected void BTNUpdate_OnClick(object sender, EventArgs e)
    {
        bool emailSend = false;
        string msg = "";
        string StrHidOper = HidOperation.Value.Trim();
        string StrHidEntity = HidEntityCode.Value.Trim();
        string StrSms = TxtSMS.Text.Trim();
        string StrEmail = TxtEmail.Text.Trim();
        string UserId=Convert.ToString(Session["userid"]);
        string user = Convert.ToString(ViewState["USER"]);
        try
        {
            HelperBAL objHelperBAL = new HelperBAL();
            string specialCharError = "";
            specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            if (TxtSMS.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtSMS.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in SMS Content.";
                return;
            }
            if (TxtEmail.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtEmail.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Email Content.";
                return;
            }

            ObjSmsBAL.InsertFooterMessage(StrHidOper,StrHidEntity,StrSms,StrEmail,UserId);
            emailSend = true;
            if (StrHidOper.Equals("I"))
            {
                Lblmsg.Text = "SMS & Email Footer Message has been Saved for the Entity: " + LblEntityname.Text;
            }
            else
            {
                Lblmsg.Text = "SMS & Email Footer Message has been Updated for the Entity: " + LblEntityname.Text;
            }
            if (user.Equals("HS"))
            {
                FillFooterMessage();
            }
            else
            {
                HidOperation.Value = "U";
            }

            if (emailSend)
            {
                if (user.Equals("HS"))
                {
                    TxtEmail.Text = "";
                    TxtSMS.Text = "";
                    LblEntityname.Text = "";
                }
                ObjSmsBAL.CreateEntitySMSMessageCache(StrHidEntity);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }

    protected void GVFooter_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            HidEntityCode.Value = Convert.ToString(GVFooter.SelectedDataKey.Values[0]);
            HidOperation.Value = Convert.ToString(GVFooter.SelectedDataKey.Values[1]);
            LblEntityname.Text = GVFooter.SelectedRow.Cells[0].Text.Trim();
            TxtSMS.Text = GVFooter.SelectedRow.Cells[1].Text.Trim().Replace("&nbsp;", "").Replace("&amp;", "");
            TxtEmail.Text = GVFooter.SelectedRow.Cells[2].Text.Trim().Replace("&nbsp;", "").Replace("&amp;", "");
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception.";
        }

    }

    protected void GVFooter_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cacheKey = "SMSEmailFooterMsg_" + Session.SessionID;
            if (Cache[cacheKey] == null)
            {
                FillFooterMessage();
            }
            DataTable dt = (DataTable)Cache[cacheKey];

            GVFooter.DataSource = dt;
            GVFooter.PageIndex = e.NewPageIndex;
            GVFooter.DataBind();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillFooterMessage()
    {
        string selectQry = "";
        string user = Convert.ToString(ViewState["USER"]);
        string EntityCode = Convert.ToString(Session["entitycode"]);
        DataTable dt = new DataTable();
        try
        {
            dt = ObjSmsBAL.GetFooterMessage(user, EntityCode);

            if (user.Equals("HS"))
            {
                GVFooter.DataSource = dt;
                GVFooter.DataBind();

                string cacheKey = "SMSEmailFooterMsg_" + Session.SessionID;
                Cache.Insert(cacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cacheExp));
            }
            else
            {
                HidEntityCode.Value = Convert.ToString(Session["entitycode"]);
                LblEntityname.Text = Convert.ToString(Session["entityname"]);

                if (dt.Rows.Count > 0)
                {
                    TxtSMS.Text = Convert.ToString(dt.Rows[0].ItemArray.GetValue(0));
                    TxtEmail.Text = Convert.ToString(dt.Rows[0].ItemArray.GetValue(1));

                }
                else
                {
                    HidOperation.Value = "I";
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }
    #endregion

}
