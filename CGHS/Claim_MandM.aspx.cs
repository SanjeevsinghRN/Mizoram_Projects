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
using System.Globalization;

public partial class CGHS_Claim_MandM : System.Web.UI.Page
{
    MasterTypeBAL objMasterTypeBAL = null;
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();

    HelperBAL objhelperBAL = new HelperBAL();
    HelperDateUI objHelperDateUI = null;

    MortalityMorbidityBO objM_and_M_BO = null;
    ClaimsBAL objClaimBAL = null;

    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            lblMsg.Text = "";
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
                    string refno;
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    string entitytype = Convert.ToString(Session["entitytype"]);
                    string userRole = Convert.ToString(Session["userRole"]);

                    objMasterTypeBAL = new MasterTypeBAL();
                    Err_Text = objMasterTypeBAL.GetMasterTypeDataSet("ERROR", "HSPRINT");

                    if (Request.QueryString["refno"] != null)
                    {
                        refno = Convert.ToString(Request.QueryString["refno"]);
                        ViewState["DP_refno"] = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                        string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                        if (DP_refno.Length > 3 && DP_refno.Length < 31)
                        {
                            if (objhelperBAL.CheckBlackList(DP_refno))
                            {
                                Session["msg"] = "Invalid Ref No.";
                                Server.Transfer("TPAClaim_MandM_Inbox.aspx", false);
                            }
                            else
                            {
                                LBLRefId.Text = DP_refno;
                                if (Request.QueryString["Patientname"] != null)
                                {
                                    LBLPatientName.Text = QueryStringModule.DecryptParam("Patientname", Convert.ToString(Request.QueryString["Patientname"]));
                                }

                                DataTable dt1 = objhelperBAL.getMasterTypeDate(entitycode, entitytype, "MMR");
                                if (dt1.Rows.Count > 0)
                                {
                                    ddlM_and_M_Reason.DataSource = dt1;
                                    ddlM_and_M_Reason.DataTextField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
                                    ddlM_and_M_Reason.DataValueField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
                                    ddlM_and_M_Reason.DataBind();
                                }
                                ddlM_and_M_Reason.Items.Insert(0, new ListItem("Select", ""));

                                Fill_M_and_M(DP_refno, "0");

                                triggerValidation("m_and_m");//Added By Nithya on 09/06/2017
                            }
                        }
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Network Exception. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
    }

    private void triggerValidation(string triggerType)
    {
        PreAuthBAL objPreAuthBAL = new PreAuthBAL();
        string userrole = Session["userrole"].ToString();
        string entitycode = Session["entitycode"].ToString();
        string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        string package = string.Empty;
        string urn = string.Empty;
        string rationcard = string.Empty;
        string hospCode = string.Empty;

        string triggerMsg = string.Empty;
        triggerMsg = objPreAuthBAL.Trigger_Validation(triggerType, "claims", userrole, entitycode, refno, package, urn, rationcard, hospCode);


        if (!String.IsNullOrEmpty(triggerMsg))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + triggerMsg + "');", true);
        }
    }

    protected void optScreeningStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            tbl_M_and_M.Visible = optScreeningStatus.SelectedValue.ToLower() == "placed under m & m" ? true : false;

            optM_and_M_Status.ClearSelection();
            TR_M_and_M_Reason.Visible = false;
            ddlM_and_M_Reason.ClearSelection();
            ddlM_and_M_Reason.SelectedIndex = 0;
            txtM_and_M_Remarks.Value = "";
            lbl_mmReason.Visible = false;
            lbl_mmRemarks.Visible = false;
            lbl_mmMembers.Visible = false;
        }
        catch (HttpException ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("optScreeningStatus_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Network Exception. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("optScreeningStatus_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
    }

    protected void optM_and_M_Status_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            TR_M_and_M_Reason.Visible = optM_and_M_Status.SelectedValue.ToLower() == "not accepted" ? true : false;
            ddlM_and_M_Reason.ClearSelection();
            ddlM_and_M_Reason.SelectedIndex = 0;
            txtM_and_M_Remarks.Value = "";
            if (optM_and_M_Status.SelectedValue.ToLower() == "not accepted")
            {
                lbl_mmReason.Visible = true;
                lbl_mmRemarks.Visible = true;
                lbl_mmMembers.Visible = true;
            }
            else
            {
                lbl_mmReason.Visible = false;
                lbl_mmRemarks.Visible = false;
                lbl_mmMembers.Visible = false;
            }
        }
        catch (HttpException ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("optM_and_M_Status_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Network Exception. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("optM_and_M_Status_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
    }


    private bool FinalValidation()
    {
        objhelperBAL = new HelperBAL();
        string specialCharError = objhelperBAL.SpecialCharacterErrorMsg();

        if (Request.QueryString["refno"] == null)
        {
             lblMsg.Text = "Please Select RefNo and Proceed.";
             return false;
        }

        if (Session["userrole"].ToString() != "CMO")
        {
            lblMsg.Text = "Invalid login. Please logout and try again.";
            return false;
        }

        if (optScreeningStatus.SelectedValue.ToLower() != "accepted" && optScreeningStatus.SelectedValue.ToLower() != "placed under m & m")
        {
            lblMsg.Text = "Please Select Screening Committee Status.";
            return false;
        }

        if (txtCaseSheetDate.Value.Length < 3)
        {
            lblMsg.Text = "Please Enter Case Sheet Receiving Date.";
            return false;
        }

        if (txtCaseSheetDate.Value.Length > 0 && !objhelperBAL.checkDate(txtCaseSheetDate.Value))
        {
            lblMsg.Text = "Please Case Sheet Received Date should be dd/MM/yyyy";
            return false;
        }

        if (txtScreeningRemarks.Value.Length < 3)
        {
            lblMsg.Text = "Please Enter Screening Committee Remarks.";
            return false;
        }
        
        if (txtScreeningRemarks.Value.Length > 0 && !objhelperBAL.checkSpecialChar(txtScreeningRemarks.Value))
        {
            lblMsg.Text = specialCharError + " in Screening Committee Remarks.";
            return false;
        }

        //if (optScreeningStatus.SelectedValue.ToLower() == "not accepted")
        //{
        if (optM_and_M_Status.SelectedIndex > 0)
        {

            //if (optM_and_M_Status.SelectedValue.ToLower() != "accepted" && optM_and_M_Status.SelectedValue.ToLower() != "not accepted" && optM_and_M_Status.SelectedValue.ToLower() != "placed under m & m")
            //{
            //    lblMsg.Text = "Please Select M&M Committee Status.";
            //    return false;
            //}

            if (optM_and_M_Status.SelectedValue.ToLower() == "not accepted")
            {
                if (ddlM_and_M_Reason.SelectedIndex == 0)
                {
                    lblMsg.Text = "Please Select M&M Committee Reason.";
                    return false;
                }
            }
           

            if (optM_and_M_Status.SelectedValue.ToLower() == "not accepted")
            {
                if (txtM_and_M_Members.Value.Length < 3)
                {
                    lblMsg.Text = "Please Enter M&M Committee Members.";
                    return false;
                }
                if (txtM_and_M_Remarks.Value.Length < 3)
                {
                    lblMsg.Text = "Please Enter M&M Committee Remarks.";
                    return false;
                }

               
            }

            //if (txtM_and_M_Remarks.Value.Length > 0 && !objhelperBAL.checkSpecialChar(txtM_and_M_Remarks.Value))
            //{
            //    lblMsg.Text = specialCharError + " in M&M Committee Remarks.";
            //    return false;
            //}
        }
        //}
        if (txtM_and_M_Members.Value.Length > 0 && !objhelperBAL.checkSpecialChar(txtM_and_M_Members.Value))
        {
            lblMsg.Text = specialCharError + " in M&M Committee Members.";
            return false;
        }
        if (txtM_and_M_Remarks.Value.Length > 0 && !objhelperBAL.checkSpecialChar(txtM_and_M_Remarks.Value))
        {
            lblMsg.Text = specialCharError + " in M&M Committee Remarks.";
            return false;
        }

        return true;

    }

    protected void BtnUpload_Click(object sender, EventArgs e)
    {
        objM_and_M_BO = new MortalityMorbidityBO();
        objClaimBAL = new ClaimsBAL();

        string refno = string.Empty;
        string processedBy = string.Empty;
        try
        {
            refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            if (FinalValidation())
            {
                objM_and_M_BO.REFNO = refno;
                objM_and_M_BO.SUBMITTED_BY = Convert.ToString(Session["userid"]);
                objM_and_M_BO.SCREENING_STATUS = optScreeningStatus.SelectedValue.ToString();
                DateTime caseSheetDate;
                if (txtCaseSheetDate.Value.Length > 0)
                {
                    string dformat = "dd/MM/yyyy";
                    string ddDate = txtCaseSheetDate.Value.Trim();
                    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out caseSheetDate))
                    {
                    }
                    objM_and_M_BO.CASESHEETDATE = caseSheetDate.ToString();
                }
                else
                {
                    objM_and_M_BO.CASESHEETDATE = string.Empty;
                }
                string remarks = txtScreeningRemarks.Value.ToString().Trim();
                if (remarks.Length > 2000)
                {
                    remarks = remarks.Substring(0, 2000);
                }
                objM_and_M_BO.SCREENING_REMARKS = remarks;
                string members = txtM_and_M_Members.Value.ToString().Trim();
                if (members.Length > 2000)
                {
                    members = members.Substring(0, 2000);
                }
                objM_and_M_BO.M_AND_M_MEMBERS = members;
                if (optScreeningStatus.SelectedValue.ToLower() == "placed under m & m")
                {
                    objM_and_M_BO.M_AND_M_STATUS = optM_and_M_Status.SelectedValue.ToString();
                    

                    if (optM_and_M_Status.SelectedValue.ToLower() == "not accepted")
                    {
                        objM_and_M_BO.M_AND_M_REASON = ddlM_and_M_Reason.SelectedValue.ToString();
                    }
                    else
                    {
                        objM_and_M_BO.M_AND_M_REASON = string.Empty;
                    }

                    string mm_remarks = txtM_and_M_Remarks.Value.ToString().Trim();
                    if (mm_remarks.Length > 2000)
                    {
                        mm_remarks = remarks.Substring(0, 2000);
                    }
                    objM_and_M_BO.M_and_M_REMARKS = mm_remarks;
                }

                objClaimBAL.Save_M_and_M(objM_and_M_BO);

                lblMsg.Text = "M & M Saved Successfully ";
                Fill_M_and_M(refno,"0");
                BtnUpload.Visible = false;
                Session["msg"] = refno + " M & M Saved Successfully ";
            }
        }
        catch (HttpException ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnUpload_Click ->  " + ex.ToString() + " There seems to be an Network Exception. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnUpload_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }

    }
     
    protected void lnkRefNo_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton btn = (LinkButton)sender;
            string historyid = btn.Text.ToString();
            string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            Fill_M_and_M(refno, historyid);
        }
        catch (HttpException ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("lnkRefNo_Click ->  " + ex.ToString() + " There seems to be an Network Exception. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("lnkRefNo_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
    }

    public void Fill_M_and_M(string refno, string historyid)
    {
        DataSet ds = null;
        DataTable dt = null;
        ClaimsBAL objClaimBAL = new ClaimsBAL();
        try
        {
            //string historyid = Request.QueryString["historyid"] != null ? Request.QueryString["historyid"].ToString() : "0";
            ds = objClaimBAL.Get_M_and_M_Display(refno, historyid);
            dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                DataRow drow = dt.Rows[0];

                optScreeningStatus.SelectedIndex = 0;
                if (optScreeningStatus.Items.FindByText(drow["SCREENING_STATUS"].ToString()) != null)
                {
                    optScreeningStatus.ClearSelection();
                    optScreeningStatus.Items.FindByText(Convert.ToString(drow["SCREENING_STATUS"])).Selected = true;
                }
                txtCaseSheetDate.Value = drow["CASESHEET_DATE"].ToString();
                txtScreeningRemarks.Value = drow["SCREENING_REMARKS"].ToString();

                tbl_M_and_M.Visible = optScreeningStatus.SelectedValue.ToString().ToLower() == "placed under m & m" ? true : false;
                //optM_and_M_Status.SelectedIndex = 0;
                optM_and_M_Status.ClearSelection();
                if (optM_and_M_Status.Items.FindByValue(drow["M_AND_M_STATUS"].ToString().Trim()) != null)
                {
                    //optM_and_M_Status.ClearSelection();
                    optM_and_M_Status.Items.FindByValue(drow["M_AND_M_STATUS"].ToString().Trim()).Selected = true;
                }
                txtM_and_M_Remarks.Value = drow["M_and_M_REMARKS"].ToString();

                TR_M_and_M_Reason.Visible = optM_and_M_Status.SelectedValue.ToLower() == "not accepted" ? true : false;
                if (ddlM_and_M_Reason.Items.FindByValue(drow["M_AND_M_REASON"].ToString().Trim()) != null)
                {
                    ddlM_and_M_Reason.ClearSelection();
                    ddlM_and_M_Reason.Items.FindByValue(drow["M_AND_M_REASON"].ToString().Trim()).Selected = true;
                }
                txtM_and_M_Members.Value = drow["M_AND_M_MEMBERS"].ToString();
                //history grid
                DataTable dtHistory = ds.Tables[1];
                HistoryGridView.DataSource = dtHistory;
                HistoryGridView.DataBind();
            }
        }
        catch (Exception Ex)
        {
            throw;
        }
    }


}
