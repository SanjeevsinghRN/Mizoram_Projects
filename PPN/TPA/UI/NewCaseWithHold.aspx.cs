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

public partial class PPN_TPA_NewCaseWithHold : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    PreAuthBAL objPreAuthBAL = null;
    int CacheExp = 5;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region  EVENT METHODS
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
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LBLmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }
    private Boolean validate()
    {
        LBLmsg.Text = "";
        HelperBAL objhelperBAL = new HelperBAL();
        string specialCharError = objhelperBAL.SpecialCharacterErrorMsg();
        if (txtRefno.Text.Length < 3)
        {
            LBLmsg.Text = "Please Enter minimum 3 characters in Ref.No.";
        }
        if (txtRefno.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(txtRefno.Text.Trim()))
        {
            LBLmsg.Text = specialCharError + " in Ref.No.";
            return false;
        }
        if (ddlCaseType.SelectedIndex == 0)
        {
            LBLmsg.Text = "Please Select the Case Type.";
            return false;
        }
        if (txtRemarks.Text.Length < 3)
        {
            LBLmsg.Text = "Please Enter minimum 3 characters in Remarks.";
        }
        if (txtRemarks.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(txtRemarks.Text.Trim()))
        {
            LBLmsg.Text = specialCharError + " in Remarks.";
            return false;
        }
        return true;
    }
    protected void btnLock_Click(object sender, EventArgs e)
    {
        if (validate())
        {
            string Entitycode = Session["entitycode"].ToString();
            objPreAuthBAL = new PreAuthBAL();
            string userid = Convert.ToString(Session["userid"]);
            try
            {
                string refno = txtRefno.Text.Trim();
                string casetype = ddlCaseType.SelectedValue.Trim();
                string remarks = txtRemarks.Text.Trim();
                objPreAuthBAL.InsertLockDetails(refno, Entitycode, userid, remarks, casetype, "Lock");
                Session["msg"] = "New Case " + refno + " Has Been WithHeld by " + userid;
                // FillPreAuthGridView();
                Response.Redirect("CaseWithHeld.aspx");
            }
            catch (HttpException ex)
            {
                LBLmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            }
            catch (Exception ex)
            {
                LBLmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            }
        }
    }

    protected void txtRefno_TextChanged(object sender, EventArgs e)
    {
        objPreAuthBAL = new PreAuthBAL();
        DataTable dt = new DataTable();
        DataTable dtdc = new DataTable();
        DataTable dtref = new DataTable();
        string ID = "";
        string EftFile = "";
        try
        {
            string refno = txtRefno.Text.Trim();
            dtref = objPreAuthBAL.RefNoExists(refno);
            if (dtref.Rows.Count > 0)
            {
                ID = dtref.Rows[0]["REFNO"].ToString();
            }
            if (ID.Length < 3)
            {
                dt = objPreAuthBAL.CheckRefNoExists(refno);
                if (dt.Rows.Count == 0)
                {
                    dtdc = objPreAuthBAL.CheckRefNoExistsDC(refno);
                }
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["REFNO"].ToString() != "")
                    {
                        EftFile = objPreAuthBAL.CheckEftFileExists(refno);
                        if (EftFile.Length < 1)
                        {
                            if (dt.Rows[0]["PREAUTHSTATUS"].ToString().Length > 3 && dt.Rows[0]["CLAIMSTATUS"].ToString() == "UNSUBMITTED")
                            {
                                ddlCaseType.SelectedValue = "PreAuth";
                            }
                            else if (dt.Rows[0]["PREAUTHSTATUS"].ToString().Length > 3 && dt.Rows[0]["CLAIMSTATUS"].ToString() != "UNSUBMITTED")
                            {
                                ddlCaseType.SelectedValue = "Claims";
                            }
                            ddlCaseType.Enabled = false;
                        }
                        else
                        {
                            txtRefno.Text = "";
                            ddlCaseType.SelectedIndex = 0;
                            LBLmsg.Text = "Sorry!! Reference No already EftFile  has been created !!";
                            btnLock.Visible = false;
                        }
                    }
                    else
                    {
                        txtRefno.Text = "";
                        ddlCaseType.SelectedIndex = 0;
                        LBLmsg.Text = "Invalid Reference Number!!";
                        btnLock.Visible = false;
                    }
                }
                else if (dtdc.Rows.Count > 0)
                {
                    if (dtdc.Rows[0]["REFNO"].ToString() != "")
                    {
                        EftFile = objPreAuthBAL.CheckEftFileExistsDC(refno);
                        if (EftFile.Length < 1)
                        {
                            if (dtdc.Rows[0]["PREAUTHSTATUS"].ToString().Length > 3 && dtdc.Rows[0]["CLAIMSTATUS"].ToString() == "UNSUBMITTED")
                            {
                                ddlCaseType.SelectedValue = "DC PreAuth";
                            }
                            else if (dtdc.Rows[0]["PREAUTHSTATUS"].ToString().Length > 3 && dtdc.Rows[0]["CLAIMSTATUS"].ToString() != "UNSUBMITTED")
                            {
                                ddlCaseType.SelectedValue = "DC Claims";
                            }
                            ddlCaseType.Enabled = false;
                        }
                        else
                        {
                            txtRefno.Text = "";
                            ddlCaseType.SelectedIndex = 0;
                            LBLmsg.Text = "Sorry!! Reference No already EftFile  has been created !!";
                            btnLock.Visible = false;
                        }
                    }
                    else
                    {
                        txtRefno.Text = "";
                        ddlCaseType.SelectedIndex = 0;
                        LBLmsg.Text = "Invalid Reference Number!!";
                        btnLock.Visible = false;
                    }
                }
                else
                {
                    txtRefno.Text = "";
                    ddlCaseType.SelectedIndex = 0;
                    LBLmsg.Text = "Invalid Reference Number!!";
                }
            }
            else
            {
                txtRefno.Text = "";
                LBLmsg.Text = "Reference No has been already  Locked!!";
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LBLmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    #endregion
}
