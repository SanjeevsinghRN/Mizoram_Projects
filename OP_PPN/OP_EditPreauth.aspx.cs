/*'**************************************************************************************************
'   File Name			: EditPreauth.aspx.cs
'   Author Name		    : Raj Kumar Sharma  
'   Date of creation	: 20/03/2013 
'   Summary				: OP Edit Preauth Page
'   Revision History    : 1
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
' [date changed]        [name]           		[summary of change made. You can place the 
'												 Issue number if change is made against any
'												 Issue else place a summary of change made.]
 * 20/03/2013           Raj Kumar Sharma         Incorporated PatientDemographicInfo edit

 * ' **************************************************************************************************/


using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Configuration;
using System.Threading;

public partial class OP_PPN_OP_EditPreauth : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    OPPreauthDraftBO objPreauthDraftBO = null;
    NewEntityBAL objNewEntityBAL = null;
    MasterCardBAL objMasterCardBAL = null;
    FamilyMasterBAL objFamilyMasterBAL = null;
    EditPreauthBAL objEditPreauthBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    HelperBAL objHelperBAL = null;
    string decrefno = null;
    #endregion

    #region PUBLIC EVENTS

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
                if (Request.QueryString["refno"] != null)
                {
                    decrefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
                }
                if (IsPostBack)
                {
                    if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]))
                    {
                        txtAadharCardNo.Attributes.Add("value", Request.Form["txtAadharCardNo"].ToString());
                    }
                }

                if (!IsPostBack)
                {
                    txtRationCardNo.Attributes.Add("onkeypress", "return clickButton(event,'" + ImgCardSearch.ClientID + "')");
                    txtSearch.Attributes.Add("onkeypress", "return clickButton(event,'" + btnUpdate.ClientID + "')");
                    txtAadharCardNo.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
                    txtUrnNo.Attributes.Add("onkeypress", "javascript:return allownumbers(event);return clickButton(event,'" + ImgUrnSearch.ClientID + "')");

                    fillZone();
                    String userrole = Convert.ToString(Session["userrole"]);
                    txtRationCardNo.MaxLength = 50;
                    txtUrnNo.MaxLength = 22;
                    if (userrole.ToLower().Contains("head"))
                    {
                        DDLtpaZone.Enabled = true;
                    }
                    else
                    {
                        DDLtpaZone.Enabled = false;
                    }
                }

                //Added by Nithya on 15/5/2015 - Freeze Buttons
                if (decrefno != null)
                {
                    freezeButtons(decrefno.ToString());
                }
            }
        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be an HttpException. Please inform the IT Team." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an exception. Please Inform the IT Team." + ex.ToString();
        }
    }

    private void freezeButtons(string freeze_refno)
    {
        if (freeze_refno.Length > 0)
        {
            string freeze_setting = string.Empty;
            string mastertypeEntitycode = "HSPRINT";
            string mastertypecode = "FZREF";
            MasterTypeBAL objMasterTypeBAL = new MasterTypeBAL();
            DataTable dt = objMasterTypeBAL.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
            if (dt.Rows.Count > 0)
            {
                freeze_setting = dt.Rows[0]["MASTER_DATA"].ToString(); //"h,eh,dh,3";

                string[] freeze = freeze_setting.Split(',');
                foreach (string s in freeze)
                {
                    if (freeze_refno.StartsWith(s))
                    {
                        btnUpdate.Visible = false;
                        return;
                    }
                }
            }
        }
    }

    protected void txtUrnNo_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ImgUrnSearch_Click(sender, e);
        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void txtRationCardNo_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ImgCardSearch_Click(sender, e);
        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void BtnEnrolmentYes_Click(object sender, EventArgs e)
    {
        try
        {

        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void BtnEnrolmentNo_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("PatientDemographicInfoEdit.aspx");
        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void BtnSaveYes_Click(object sender, EventArgs e)
    {
        try
        {
            if (Convert.ToString(ViewState["REFNO"]).Equals(Convert.ToString(txtSearch.Text).Trim()))
                SavePreAuthDraftEdit();
            else
                lblMsg.Text = "Your are updating wrong Ref No.";
        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be Network Problem.";
        }
        catch (Exception ex)
        {
            lblMsg.Text = ex.ToString();
        }
    }

    protected void BtnSaveNo_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("OP_EditPreauth.aspx");
        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be Network Problem.";
        }
        catch (Exception ex)
        {
            lblMsg.Text = ex.ToString();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string entitycode = "";
        try
        {
            entitycode = Convert.ToString(Session["entitycode"].ToString());
            string refno = txtSearch.Text.Trim();
            objHelperBAL = new HelperBAL();
            string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            if (txtSearch.Text.ToString().Trim().Length < 3)
            {
                lblMsg.Text = "Please Enter Ref No (min 3 char.) for Search.";
                return;
            }
            if (txtSearch.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtSearch.Text.Trim()))
            {
                lblMsg.Text = specialCharError + " in Search.";
                return;
            }
            if (refno.Length > 2)
            {
                BindDraftInfo(refno, entitycode);
            }
            else
            {
                lblMsg.Text = "Please enter ref no.";
            }

        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be an HttpException. Please inform the IT Team." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an HttpException. Please inform the IT Team." + ex.ToString();
        }
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            if (Convert.ToString(ViewState["REFNO"]).Equals(Convert.ToString(txtSearch.Text).Trim()))
            {
                bool isEnrolment = false;
            if (hidEnrolmentType.Value.ToString() == "0" || hidEnrolmentType.Value.ToString() == "6")
            {
                isEnrolment = true;
                ModalPopupSave.Show();
            }

            if (isEnrolment == false)
                SavePreAuthDraftEdit();

            }
            else
                lblMsg.Text = "Your are updating wrong Ref No.";

        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be an HttpException. Please inform the IT Team." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an exception. Please Inform the IT Team." + ex.ToString();
        }
    }

    protected void ImgUrnSearch_Click(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            string cardno = Convert.ToString(txtUrnNo.Text).Trim();
            objEditPreauthBAL = new EditPreauthBAL();
            dt = new DataTable();
            lblEnrolmentTypeDesc.Text = "None";
            hidEnrolmentType.Value = "0";
            hidPmjayFlag.Value = "0";
            lblPmjayFlag.Text = "NOT MAPPED";
            lblAadhaarSeeding.Text = "No";
            hidAadhaarSeeding.Value = "N";
            if (cardno.Length == 22)
            {
                dt = objEditPreauthBAL.LoadMembInfo(cardno);

                if (dt.Rows.Count == 0) //not in member portal
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('URN No is not Available.');", true);
                    ModalPopupAadhaarSeeding.Show();
                }

                if (dt.Rows.Count > 0)
                {
                    txtRationCardNo.Text = Convert.ToString(dt.Rows[0]["IDCARD_NO"]).Trim();
                    //Added by Nithya on 24/11/2014 - enrolment type
                    if (Convert.ToString(dt.Rows[0]["EnrolmentType"]).Length > 0)
                    {
                        lblEnrolmentTypeDesc.Text = Convert.ToString(dt.Rows[0]["EnrolementTypeDescDisp"]).Trim();
                        hidEnrolmentType.Value = Convert.ToString(dt.Rows[0]["EnrolmentType"]).Trim();
                    }
                    if (Convert.ToString(dt.Rows[0]["PMJAYFLAG"]).Length > 0)
                    {
                        lblPmjayFlag.Text = Convert.ToString(dt.Rows[0]["PMJAYFLAGDescDisp"]).Trim();
                        hidPmjayFlag.Value = Convert.ToString(dt.Rows[0]["PMJAYFLAG"]).Trim();
                    }
                    else
                    {
                        hidPmjayFlag.Value = "2";
                        lblPmjayFlag.Text = "NOT MAPPED";
                    }
                    lblAadhaarSeeding.Text = Convert.ToString(dt.Rows[0]["AadhaarSeeding"]).Trim() == "Y" ? "Yes" : "No";
                    hidAadhaarSeeding.Value = Convert.ToString(dt.Rows[0]["AadhaarSeeding"]).Trim();

                    if (String.IsNullOrEmpty(dt.Rows[0]["AadhaarSeeding"].ToString()) || dt.Rows[0]["AadhaarSeeding"].ToString() == "N")
                    {
                        ModalPopupAadhaarSeeding.Show();
                    }
                    else
                    {
                        if (String.IsNullOrEmpty(dt.Rows[0]["enrolmentType"].ToString()) || dt.Rows[0]["enrolmentType"].ToString() == "6")
                        {
                            ModalPopupEnrolmentType.Show();
                        }
                    }
                }
                else
                {
                    txtRationCardNo.Text = "";
                    lblMsg.Text = "URN does not exist.";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('URN does not exist.');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('URN No Should be 22 digits.');", true);
                lblMsg.Text = "URN No Should be 22 digits.";
            }
        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an Exception." + ex.ToString();
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }

    protected void ImgCardSearch_Click(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            string ratiionCardNo = Convert.ToString(txtRationCardNo.Text).Trim();
            objEditPreauthBAL = new EditPreauthBAL();
            dt = new DataTable();
            if (ratiionCardNo.Length > 2)
            {

                if (ratiionCardNo.Contains("\\"))
                {
                    ratiionCardNo = ratiionCardNo.Replace("\\", "");
                }
                if (ratiionCardNo.Contains("/"))
                {
                    ratiionCardNo = ratiionCardNo.Replace("/", "");
                }
                if (ratiionCardNo.Contains(" "))
                {
                    ratiionCardNo = ratiionCardNo.Replace(" ", "");
                }
                if (ratiionCardNo.Contains("-"))
                {
                    ratiionCardNo = ratiionCardNo.Replace(" ", "");
                }

                dt = objEditPreauthBAL.LoadFamilyCardMembInfo(ratiionCardNo);
                lblEnrolmentTypeDesc.Text = "None";
                hidEnrolmentType.Value = "0";
                hidPmjayFlag.Value = "0";
                lblPmjayFlag.Text = "NOT MAPPED";
                lblAadhaarSeeding.Text = "No";
                hidAadhaarSeeding.Value = "N";

                if (dt.Rows.Count == 0) //not in member portal
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('URN No is not Available.');", true);
                    ModalPopupAadhaarSeeding.Show();
                }

                if (dt.Rows.Count > 0)
                {
                    txtUrnNo.Text = Convert.ToString(dt.Rows[0]["POLICYNO"]).Trim();
                    if (Convert.ToString(dt.Rows[0]["EnrolmentType"]).Length > 0)
                    {
                        lblEnrolmentTypeDesc.Text = Convert.ToString(dt.Rows[0]["EnrolementTypeDescDisp"]).Trim();
                        hidEnrolmentType.Value = Convert.ToString(dt.Rows[0]["EnrolmentType"]).Trim();
                    }
                    if (Convert.ToString(dt.Rows[0]["PMJAYFLAG"]).Length > 0)
                    {
                        lblPmjayFlag.Text = Convert.ToString(dt.Rows[0]["PMJAYFLAGDescDisp"]).Trim();
                        hidPmjayFlag.Value = Convert.ToString(dt.Rows[0]["PMJAYFLAG"]).Trim();
                    }
                    else
                    {
                        hidPmjayFlag.Value = "2";
                        lblPmjayFlag.Text = "NOT MAPPED";
                    }
                    lblAadhaarSeeding.Text = Convert.ToString(dt.Rows[0]["AadhaarSeeding"]).Trim() == "Y" ? "Yes" : "No";
                    hidAadhaarSeeding.Value = Convert.ToString(dt.Rows[0]["AadhaarSeeding"]).Trim();

                    if (String.IsNullOrEmpty(dt.Rows[0]["AadhaarSeeding"].ToString()) || dt.Rows[0]["AadhaarSeeding"].ToString() == "N")
                    {
                        ModalPopupAadhaarSeeding.Show();
                    }
                    else
                    {
                        if (String.IsNullOrEmpty(dt.Rows[0]["enrolmentType"].ToString()) || dt.Rows[0]["enrolmentType"].ToString() == "6")
                        {
                            ModalPopupEnrolmentType.Show();
                        }
                    }
                }
                else
                {
                    txtUrnNo.Text = "";
                    lblMsg.Text = "Ration Card No does not exist.";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Ration Card No does not exist.');", true);
                }
            }
        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be an HttpException. Please inform the IT Team." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an exception. Please Inform the IT Team." + ex.ToString();
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }

    protected void btnAuditTrail_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("OP_PatientDemographicInfoEditTrail.aspx");
        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be an HttpException. Please inform the IT Team." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an exception. Please Inform the IT Team." + ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS

    private void SavePreAuthDraftEdit()
    {
        object[] DraftAuditTrail = null;
        try
        {
            if (FinalValidation())
            {
                if (Convert.ToString(Session["entitycode"]) != null)
                {
                    DraftAuditTrail = (object[])ViewState["DRAFTAUDITTRAIL"];
                    objEditPreauthBAL = new EditPreauthBAL();
                    objEditPreauthBAL.EditPatientDemographicInfo(GetPreauthDraftBO(), DraftAuditTrail);
                    lblMsg.Text = "Ref No. " + Convert.ToString(txtSearch.Text) + " updated..";
                    Tbl_Edit.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (DraftAuditTrail != null)
                DraftAuditTrail = null;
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
        string userrole = Convert.ToString(Session["userrole"]);
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        bool isValidated = true;
        try
        {
            if (txtSearch.Text.ToString().Trim().Length < 3)
            {
                lblMsg.Text = "Please Enter Ref No (min 3 char.) for Update.";
                isValidated = false;
            }
            if (txtSearch.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtSearch.Text.Trim()))
            {
                lblMsg.Text = specialCharError + " in Search textbox.";
                isValidated = false;
            }

            if (userrole.ToLower().Contains("head"))
            {
                if (ddlCmchisType.SelectedIndex == 0)
                {
                    lblMsg.Text = "Please Select CMCHIS/NON CMCHIS";
                    return false;
                }
            }
            if (ddlCmchisType.SelectedItem.Value == "CMCHIS")
            {
                if (txtUrnNo.Text.Trim().Length > 3 && !(txtUrnNo.Text.Trim().StartsWith("01")))
                {
                    lblMsg.Text = "URN No should starts with 01 for CMCHIS Beneficiaries.";
                    return false;
                }

                if (txtUrnNo.Text.Trim().Length == 0 && lblCurrentUrn.Text.Trim().Length > 3 && !(lblCurrentUrn.Text.Trim().StartsWith("01")))
                {
                    lblMsg.Text = "URN No should starts with 01 for CMCHIS Beneficiaries.";
                    return false;
                }

            }
            if (ddlCmchisType.SelectedItem.Value == "NON CMCHIS")
            {
                if (txtUrnNo.Text.Trim().Length > 3 && !(txtUrnNo.Text.Trim().StartsWith("04") || txtUrnNo.Text.Trim().StartsWith("05") || txtUrnNo.Text.Trim().StartsWith("06")))
                {
                    lblMsg.Text = "URN No should starts with 04 (or) 05 (or) 06 for NON CMCHIS Beneficiaries.";
                    return false;
                }

                if (txtUrnNo.Text.Trim().Length == 0 && lblCurrentUrn.Text.Trim().Length > 3 && !(lblCurrentUrn.Text.Trim().StartsWith("04") || lblCurrentUrn.Text.Trim().StartsWith("05") || lblCurrentUrn.Text.Trim().StartsWith("06")))
                {
                    lblMsg.Text = "URN No should starts with 04 (or) 05 (or) 06 for NON CMCHIS Beneficiaries.";
                    return false;
                }
            }
            
            if (txtUrnNo.Text.Trim().Length != 22 && txtUrnNo.Text.Length > 0)
            {
                lblMsg.Text = "Please Enter URN No (22 chr.).";
                isValidated = false;
            }
            if (txtUrnNo.Text.Length > 0 && !objHelperBAL.checkNumeric(txtUrnNo.Text.Trim()))
            {
                lblMsg.Text = "Please Enter the URN No in Numbers.";
                isValidated = false;
            }
            if (txtRationCardNo.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtRationCardNo.Text.Trim()))
            {
                lblMsg.Text = specialCharError + " in Ration Card No./Family Card No.";
                isValidated = false;
            } 
            if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && IsNumeric(Request.Form["txtAadharCardNo"].ToString()) == false)
            {
                lblMsg.Text = "Please Enter Aadhar CardNo in Numbers.";
                isValidated = false;
            }
            if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && Request.Form["txtAadharCardNo"].ToString().Length != 12)
            {
                lblMsg.Text = "Please Enter 12 digit Aadhar CardNo.";
                isValidated = false;
            }
            //isValidated = true;
            //if (txtUrnNo.Text.ToString().Trim().Length < 3)
            //{
            //    lblMsg.Text = "Please Enter URN !!";
            //    isValidated = false;
            //}

            //else if (txtRationCardNo.Text.ToString().Trim().Length < 3)
            //{
            //    lblMsg.Text = "Please Enter Ration Card No !!";
            //    isValidated = false;
            //}
            //else

            //else if (ddlFamilyCardType.SelectedIndex < 1)
            //{
            //    lblMsg.Text = "Please Select Card Type !!";
            //    isValidated = false;
            //}
            //else if (DDLtpaZone.SelectedIndex < 1)
            //{
            //    lblMsg.Text = "Please Select Zone !!";
            //    isValidated = false;
            //}
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return isValidated;
    }

    private OPPreauthDraftBO GetPreauthDraftBO()
    {
        try
        {
            objPreauthDraftBO = new OPPreauthDraftBO();
            objPreauthDraftBO.REFNO = Convert.ToString(ViewState["REFNO"]);

            if (ddlFamilyCardType.SelectedIndex < 0)
            {
                objPreauthDraftBO.FAMILYCARDTYPE = "";
            }
            else
            {
                if (ddlFamilyCardType.SelectedItem.Value.Equals("0"))
                {
                    objPreauthDraftBO.FAMILYCARDTYPE = "";
                }
                else
                {
                    objPreauthDraftBO.FAMILYCARDTYPE = Convert.ToString(ddlFamilyCardType.SelectedItem.Text.Trim());
                }
            }
            objPreauthDraftBO.GENDER = Convert.ToString(ddlGender.SelectedValue.Trim());
            objPreauthDraftBO.PAYERZONE = Convert.ToString(DDLtpaZone.SelectedValue.Trim());

            string urnNo = Convert.ToString(txtUrnNo.Text).Trim();
            if (urnNo.Length > 3 )
                objPreauthDraftBO.PRTPAID = urnNo;
            else
                objPreauthDraftBO.PRTPAID = Convert.ToString(lblCurrentUrn.Text).Trim();

            string familycardNo = Convert.ToString(txtRationCardNo.Text).Trim();
            if (familycardNo.Length > 3)
                objPreauthDraftBO.FAMILYCARDNO = familycardNo;
            else
                objPreauthDraftBO.FAMILYCARDNO = Convert.ToString(lblCurrentCardNo.Text).Trim();
            objPreauthDraftBO.ENROLMENTTYPE = hidEnrolmentType.Value.ToString() == "0" ? 0 : Convert.ToInt32(hidEnrolmentType.Value.Trim());
            objPreauthDraftBO.PMJAYFLAG = hidPmjayFlag.Value.ToString() == "0" ? 0 : Convert.ToInt32(hidPmjayFlag.Value.Trim());
            //objPreauthDraftBO.AADHARCARDNO = txtAadharCardNo.Text.Trim();
            if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && Request.Form["txtAadharCardNo"].ToString().Length == 12)
            {
                objPreauthDraftBO.AADHARCARDNO = Request.Form["txtAadharCardNo"].ToString();
            }
            else
            {
                objPreauthDraftBO.AADHARCARDNO = ViewState["AADHAR_CARD_NO"] != null ? ViewState["AADHAR_CARD_NO"].ToString() : string.Empty;
            }
            objPreauthDraftBO.AADHAARSEEDING = hidAadhaarSeeding.Value.ToString().Trim();
            objPreauthDraftBO.CMCHIS_TYPE = ddlCmchisType.SelectedIndex > 0 ? ddlCmchisType.SelectedItem.Value : string.Empty;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return objPreauthDraftBO;
    }

    private void setDraftAuditTrail(DataTable dt)
    {
        object[] draftAuditTrail = new Object[11];
        try
        {

            string userrole = Convert.ToString(Session["userrole"]);
            string userid = Convert.ToString(Session["userid"]);
            if (Convert.ToString(dt.Rows[0]["REFNO"]).Length > 2)
                draftAuditTrail[0] = Convert.ToString(dt.Rows[0]["REFNO"]).Trim();

            draftAuditTrail[1] = Convert.ToString(dt.Rows[0]["TPA_CODE"]);
            if (Convert.ToString(dt.Rows[0]["PR_TPAID"]).Length > 2)
                draftAuditTrail[2] = Convert.ToString(dt.Rows[0]["PR_TPAID"]).Trim();
            else
                draftAuditTrail[2] = "";

            if (Convert.ToString(dt.Rows[0]["FAMILY_CARD_NO"]).Length > 2)
                draftAuditTrail[3] = Convert.ToString(dt.Rows[0]["FAMILY_CARD_NO"]).Trim();
            else
                draftAuditTrail[3] = "";

            if (Convert.ToString(dt.Rows[0]["FAMILY_CARD_TYPE"]).Length > 2)
                draftAuditTrail[4] = Convert.ToString(dt.Rows[0]["FAMILY_CARD_TYPE"]).Trim();
            else
                draftAuditTrail[4] = "";

            if (Convert.ToString(dt.Rows[0]["GENDER"]).Length > 0)
                draftAuditTrail[5] = Convert.ToString(dt.Rows[0]["GENDER"]).Trim();
            else
                draftAuditTrail[5] = "";

            if (Convert.ToString(dt.Rows[0]["PAYER_ZONE"]).Length > 2)
                draftAuditTrail[6] = Convert.ToString(dt.Rows[0]["PAYER_ZONE"]).Trim();
            else
                draftAuditTrail[6] = "";

            draftAuditTrail[7] = userid;

            draftAuditTrail[8] = Convert.ToString(dt.Rows[0]["DRAFT STATUS"]).Trim();

            draftAuditTrail[9] = userrole;

            if (Convert.ToString(dt.Rows[0]["CMCHIS_TYPE"]).Length > 2)
                draftAuditTrail[10] = Convert.ToString(dt.Rows[0]["CMCHIS_TYPE"]).Trim();
            else
                draftAuditTrail[10] = "";

            ViewState["DRAFTAUDITTRAIL"] = draftAuditTrail;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (draftAuditTrail != null)
                draftAuditTrail = null;
            if (dt != null)
                dt.Dispose();
        }
    }

    private void BindDraftInfo(string refno, string entitycode)
    {
        DataTable dt = null;
        string userrole = Convert.ToString(Session["userrole"].ToString());
        try
        {
            objEditPreauthBAL = new EditPreauthBAL();
            dt = new DataTable();
            dt = objEditPreauthBAL.getPatientDemographicInfo(refno, entitycode);
            objNewEntityBAL = new NewEntityBAL();

            if (dt.Rows.Count > 0)
            {
                Tbl_Edit.Visible = true;
                txtUrnNo.Focus();
                txtRationCardNo.Text = "";
                txtUrnNo.Text = "";

                if (ddlCmchisType.Items.FindByValue(dt.Rows[0]["CMCHIS_TYPE"].ToString().Trim()) != null)
                {
                    ddlCmchisType.ClearSelection();
                    ddlCmchisType.Items.FindByValue(dt.Rows[0]["CMCHIS_TYPE"].ToString().Trim()).Selected = true;
                }
                
                if (userrole.ToLower().Contains("validator"))
                {
                    ddlCmchisType.Enabled = false;
                }

                if (Convert.ToString(dt.Rows[0]["REFNO"]).Length > 3)
                    ViewState["REFNO"] = Convert.ToString(dt.Rows[0]["REFNO"]).Trim();

                if (Convert.ToString(dt.Rows[0]["PR_TPAID"]).Length > 2)
                    lblCurrentUrn.Text = Convert.ToString(dt.Rows[0]["PR_TPAID"]).Trim();

                if ((dt.Rows[0]["FAMILY_CARD_NO"] != null) && (Convert.ToString(dt.Rows[0]["FAMILY_CARD_NO"]).Length > 2))
                    lblCurrentCardNo.Text = Convert.ToString(dt.Rows[0]["FAMILY_CARD_NO"]).Trim();

                if (Convert.ToString(dt.Rows[0]["PAYER_ZONE"]).Length > 2)
                {
                    DDLtpaZone.ClearSelection();
                    DDLtpaZone.SelectedValue = Convert.ToString(dt.Rows[0]["PAYER_ZONE"]).Trim();

                }
                //Added by Nithya on 19/10/2015
                //txtAadharCardNo.Text = Convert.ToString(dt.Rows[0]["AADHAR_CARD_NO"]).Trim();
                ViewState["AADHAR_CARD_NO"] = Convert.ToString(dt.Rows[0]["AADHAR_CARD_NO"]).Trim();
                //Added by Nithya on 24/11/2014 - enrolment type
                if (Convert.ToString(dt.Rows[0]["EnrolmentType"]).Length > 0)
                {
                    lblEnrolmentTypeDesc.Text = Convert.ToString(dt.Rows[0]["EnrolementTypeDescDisp"]).Trim();
                    hidEnrolmentType.Value = Convert.ToString(dt.Rows[0]["EnrolmentType"]).Trim();
                }
                else
                {
                    lblEnrolmentTypeDesc.Text = "None";
                    hidEnrolmentType.Value = "0";
                }
                if (Convert.ToString(dt.Rows[0]["PMJAYFLAGID"]).Length > 0)
                {
                    lblPmjayFlag.Text = Convert.ToString(dt.Rows[0]["PMJAYFLAGDescDisp"]).Trim();
                    hidPmjayFlag.Value = Convert.ToString(dt.Rows[0]["PMJAYFLAGID"]).Trim();
                }
                else
                {
                    lblPmjayFlag.Text = "NOT MAPPED";
                    hidPmjayFlag.Value = "0";
                }
                //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                lblAadhaarSeeding.Text = dt.Rows[0]["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
                hidAadhaarSeeding.Value = Convert.ToString(dt.Rows[0]["AADHAARSEEDING"]).Trim();

                if (Convert.ToString(dt.Rows[0]["PATIENT_DISTRICT"]).Length > 2)
                    lblDistrict.Text = Convert.ToString(dt.Rows[0]["PATIENT_DISTRICT"]).Trim();

                if (Convert.ToString(dt.Rows[0]["PATIENT_TALUK"]).Length > 2)
                    lblTaluk.Text = Convert.ToString(dt.Rows[0]["PATIENT_TALUK"]).Trim();


                if (Convert.ToString(dt.Rows[0]["PATIENT_VILLAGE"]).Length > 2)
                    lblVillage.Text = Convert.ToString(dt.Rows[0]["PATIENT_VILLAGE"]).Trim();


                if (Convert.ToString(dt.Rows[0]["PINCODE"]).Length > 3)
                    lblPostalCode.Text = Convert.ToString(dt.Rows[0]["PINCODE"]).Trim();


                if (Convert.ToString(dt.Rows[0]["PATIENT_STATE"]).Length > 2)
                    lblState.Text = Convert.ToString(dt.Rows[0]["PATIENT_STATE"]).Trim();


                if (Convert.ToString(dt.Rows[0]["PATIENT_COUNTRY"]).Length > 2)
                    lblCountry.Text = Convert.ToString(dt.Rows[0]["PATIENT_COUNTRY"]).Trim();


                if (Convert.ToString(dt.Rows[0]["ADDRESS"]).Length > 2)
                    lblAddress.Text = Convert.ToString(dt.Rows[0]["ADDRESS"]).Trim();


                if (Convert.ToString(dt.Rows[0]["FAMILY_HEAD_NAME"]).Length > 2)
                    lblFamilyHeadName.Text = Convert.ToString(dt.Rows[0]["FAMILY_HEAD_NAME"]).Trim();


                if (ddlFamilyCardType.Items.FindByText(dt.Rows[0]["FAMILY_CARD_TYPE"].ToString()) != null)
                {
                    ddlFamilyCardType.ClearSelection();
                    ddlFamilyCardType.Items.FindByText(dt.Rows[0]["FAMILY_CARD_TYPE"].ToString()).Selected = true;
                }

                if (Convert.ToString(dt.Rows[0]["GENDER"]).Length > 0)
                {
                    if (Convert.ToString(dt.Rows[0]["GENDER"]).Trim().Equals("M"))
                    {
                        ddlGender.ClearSelection();
                        ddlGender.Items.FindByValue("M").Selected = true;
                    }
                    else if (Convert.ToString(dt.Rows[0]["GENDER"]).Trim().Equals("F"))
                    {
                        ddlGender.ClearSelection();
                        ddlGender.Items.FindByValue("F").Selected = true;
                    }
                    else if (Convert.ToString(dt.Rows[0]["GENDER"]).Trim().Equals("T"))
                    {
                        ddlGender.ClearSelection();
                        ddlGender.Items.FindByValue("T").Selected = true;
                    }
                }

                if (Convert.ToString(dt.Rows[0]["PATIENT_NAME"]).Length > 2)
                    lblPatientName.Text = Convert.ToString(dt.Rows[0]["PATIENT_NAME"]).Trim();


                if (Convert.ToString(dt.Rows[0]["TPA_CODE"]).Length > 2)
                    //lblPayer.Text = Convert.ToString(dt.Rows[0]["TPA_CODE"]).Trim();
                    lblPayer.Text = objNewEntityBAL.getEntityName(Convert.ToString(dt.Rows[0]["TPA_CODE"]).Trim());

                if (Convert.ToString(dt.Rows[0]["FAMILY_TYPE"]).Length > 2)
                    lblFamilyType.Text = Convert.ToString(dt.Rows[0]["FAMILY_TYPE"]).Trim();


                if (Convert.ToString(dt.Rows[0]["RELATION_WITH_HEAD"]).Length > 2)
                    lblRelFamilyHead.Text = Convert.ToString(dt.Rows[0]["RELATION_WITH_HEAD"]).Trim();
                else
                    lblRelFamilyHead.Text = "";

                if (Convert.ToString(dt.Rows[0]["CASTE"]).Length > 1)
                    lblMemberCast.Text = Convert.ToString(dt.Rows[0]["CASTE"]).Trim();
                else
                    lblMemberCast.Text = "";

                if (dt.Rows[0]["DATE_OF_BIRTH"].ToString() != "")
                {
                    string dob = Convert.ToDateTime(dt.Rows[0]["DATE_OF_BIRTH"]).ToShortDateString();
                    lblDOB.Text = dob.ToString();
                }


                if (Convert.ToString(dt.Rows[0]["AGE"]).Length > 0)
                    lblAge.Text = Convert.ToString(dt.Rows[0]["AGE"]).Trim() + " Years";


                if (Convert.ToString(dt.Rows[0]["MARITAL_STATUS"]).Length > 2)
                    lblMaritalStatus.Text = Convert.ToString(dt.Rows[0]["MARITAL_STATUS"]).Trim();


                if (Convert.ToString(dt.Rows[0]["IS_CHILD"]).Trim().Equals("False"))
                    lblIfPatientHasChild.Text = "No";
                else
                    lblIfPatientHasChild.Text = "Yes";

                if (Convert.ToString(dt.Rows[0]["MOBILE"]).Length > 3)
                    lblMobno.Text = Convert.ToString(dt.Rows[0]["MOBILE"]).Trim();

                if (dt.Rows[0]["EMAIL"] != null)
                    lblEmail.Text = Convert.ToString(dt.Rows[0]["EMAIL"]).Trim();

                setDraftAuditTrail(dt);
                txtUrnNo.TabIndex = 1;
                ImgUrnSearch.TabIndex = 2;
                txtRationCardNo.TabIndex = 3;
                ImgCardSearch.TabIndex = 4;
                ddlFamilyCardType.TabIndex = 5;
                DDLtpaZone.TabIndex = 6;
                btnUpdate.TabIndex = 7;

                //Added by Nithya on 18/06/2019
                OPClaimsBAL objClaimsBAL = new OPClaimsBAL();
                DataTable getDT = new DataTable();
                getDT = objClaimsBAL.GetTPADetails(refno);
                if (getDT.Rows.Count > 0)
                {
                    DataRow odrtpa = getDT.Rows[0];
                    if (odrtpa["CLAIMSTATUS"].ToString() == "APPROVED-CLAIMS HEAD")
                    {
                        lblMsg.Text = "Claims already submitted.";
                        btnUpdate.Visible = false;
                    }

                    //Added by Nithya on 27-7-2020
                    if(refno.Equals("9DH_2322425865075"))
                    {
                        btnUpdate.Visible = true;
                    }
                }
            }
            else
            {
                Tbl_Edit.Visible = false;
                lblMsg.Text = "There is no match Ref. No found.";
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (objNewEntityBAL != null) objNewEntityBAL = null;
        }
    }

    private void fillZone()
    {
        ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;

        objMasterCardBAL = new MasterCardBAL();
        try
        {
            DDLtpaZone.Items.Clear();

            string payercode = Convert.ToString(Session["entitycode"]);
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = new DataTable();
            zonedt = (DataTable)Cache["AffZone"];
            bool zoneflag = false;
            int i = 0;
            DDLtpaZone.Items.Insert(i, "Select Payer Zone");
            DDLtpaZone.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(payercode))
                {
                    zoneflag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DDLtpaZone.Items.Insert(i + 1, Zonename[i]);
                        DDLtpaZone.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
            if (!zoneflag)
            {
                if (Application["TPAZONE"] == null)
                {
                    Application["TPAZONE"] = objZoneBAL.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataValueField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataBind();
                DDLtpaZone.Items.Insert(0, "Select Payer Zone");
                DDLtpaZone.Items[0].Value = "0";
            }

            string entitycode = payercode;
            DataTable dt = new DataTable();
            bool flag = false;

            string cachekey = entitycode + "EnablePayerCardType";
            if (Cache[cachekey] == null)
            {
                objMasterCardBAL.GetCardType(entitycode);
            }
            string cardtypeenable = Convert.ToString(Cache[cachekey]);
            if (cardtypeenable == "Y")
            {
                ddlFamilyCardType.Items.Clear();
                ddlFamilyCardType.Visible = true;
                flag = true;
                cachekey = entitycode + "_PayerCardType";
                if (Cache[cachekey] == null)
                {
                    objMasterCardBAL.GetCardType(entitycode);
                }
                dt = (DataTable)Cache[cachekey];
                ddlFamilyCardType.DataSource = dt;
                ddlFamilyCardType.DataTextField = Convert.ToString(dt.Columns[1]);
                ddlFamilyCardType.DataValueField = Convert.ToString(dt.Columns[0]);
                ddlFamilyCardType.DataBind();
                ddlFamilyCardType.Items.Insert(0, "Select CardType");
                ddlFamilyCardType.Items[0].Value = "0";
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {

            objMasterCardBAL = null;

            if (zonedt != null)
            {
                zonedt.Dispose();
            }
            objZoneBAL = null;
        }
    }
    protected void btnAadhaarSeedingYes_Click(object sender, EventArgs e)
    {
        try
        {
            if (String.IsNullOrEmpty(hidEnrolmentType.Value) || hidEnrolmentType.Value == "0" || hidEnrolmentType.Value == "6")
            {
                ModalPopupEnrolmentType.Show();
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void btnAadhaarSeedingNo_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("PatientDemographicInfoEdit.aspx");
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void btnSaveYes_AadhaarSeeding_Click(object sender, EventArgs e)
    {
        try
        {
            if (Convert.ToString(ViewState["REFNO"]).Equals(Convert.ToString(txtSearch.Text).Trim()))
                SavePreAuthDraftEdit();
            else
                lblMsg.Text = "Your are updating wrong Ref No.";
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void btnSaveNo_AadhaarSeeding_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("OP_EditPreauth.aspx");
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }
    #endregion

}

