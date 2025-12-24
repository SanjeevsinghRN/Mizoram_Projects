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
using System.Threading;

public partial class OP_CGHS_OP_Emergency_PreauthDraft : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objHelperBAL = new HelperBAL();
    MasterVillageBAL objMasterVillageBAL = null;
    MasterCardBAL objMasterCardBAL = null;
    FamilyMasterBAL objFamilyMasterBAL = null;
    OPEmergencyPreauthDraftBO objEmergencyPreauthDraftBO = null;
    OPEmergencyPreauthDraftBAL objEmergencyPreauthDraftBAL = null;
    HelperDateUI objHelperDateUI = null;
    MasterTypeBAL objMasterTypeBAL = null;
    PreauthDraftBAL objPreauthDraftBAL = null;
    OPPreAuthBAL objOPPreAuthBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decrefno = null;
    string decDraftStatus = null;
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
                if (Request.QueryString["refno"] != null)
                {
                    decrefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
                }
                if (Request.QueryString["DraftStatus"] != null)
                {
                    decDraftStatus = QueryStringModule.DecryptParam("DraftStatus", Request.QueryString["DraftStatus"]);
                }
                string refno = "";
                string cachkey = "";
                string status = "";
                objEmergencyPreauthDraftBAL = new OPEmergencyPreauthDraftBAL();
                string entitytype = Convert.ToString(Session["entitytype"]);
                string entitycode = Convert.ToString(Session["entitycode"]);
                HidEntitytype.Value = entitytype.ToString();
                Hidentitycode.Value = entitycode.ToString();
                lblMessage.Text = "";

                if (IsPostBack)
                {
                    if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]))
                    {
                        txtAadharCardNo.Attributes.Add("value", Request.Form["txtAadharCardNo"].ToString());
                    }
                }
                //txtFamilyHeadName.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                //txtPatientName.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                TxtCountryTB.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                TxtTPAID.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                TxtDistrict.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                TxtCityTB.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                TxtVillage.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                TxtDistrict.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                txtempdiagnocenter.Attributes.Add("onkeyup", "javascript:ClearHospCode1(event);");
                txtempdiagnocenter.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                txtempdiagnocenter.Attributes.Add("onkeyup", "javascript:ClearRefferedHosp(event);");
                txtReferredHospital.Attributes.Add("onfocus", "javascript:SetMasterContextKeyRefHosp();");
                txtDateOfBirth.Attributes.Add("onchange", "javascript:Getdateofbirth();");
                txtage.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                TxtVillage.Attributes.Add("onfocus", "javascript:SetContextkey1();");
                TxtCityTB.Attributes.Add("onfocus", "javascript:SetContextkey1();");
                TxtDistrict.Attributes.Add("onfocus", "javascript:SetContextkey1();");
                txtMobileNo.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtCallerPhoneNo.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                TxtPostalCodeTB.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtage.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                TxtMin.Attributes.Add("OnChange", "javascript:return ValidateMinute();");
                TxtMin.Attributes.Add("onkeyup", "javascript:return DigitValidate(event);");
                //Karthick Aadhar Card No on 09/04/2015
                txtAadharCardNo.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                if (!IsPostBack)
                {                  
                    ddlRelationWithHead.Items.AddRange(objHelperBAL.GetRelation());
                    ddlmastercast.Items.AddRange(objHelperBAL.GetCaste());
                    ddlMaritalStatus.Items.AddRange(objHelperBAL.GetMaritalStatus());
                    fillZone();
                    FillRereralDetails(entitycode);

                    if (decrefno != null)
                    {

                        refno = decrefno.ToString();
                        if ((refno.Length > 3) && (refno.Length < 31))
                        {
                            if (!objHelperBAL.CheckBlackList(refno))
                            {
                                LBLRefId.Text = refno;
                                TR_RefNo.Visible = true;
                                status = objEmergencyPreauthDraftBAL.EmergencyDraftCurrentstatus(refno);
                                if (status.Equals("UNSENT") || status.Equals("CANCELLED"))
                                {
                                    btnSubmit.Visible = false;
                                }
                                else
                                {
                                    btnSubmit.Visible = true;
                                }
                                FillEmergencyDraftDetails(refno);
                            }
                            else
                            {
                                lblMessage.Text = "Invalid Refno.";
                            }
                            if(decDraftStatus !=null)
                            {
                                if (!objHelperBAL.CheckBlackList(decDraftStatus))
                                {
                                    string currstatus = Convert.ToString(decDraftStatus);
                                    if (currstatus.Equals("EMERGENCY"))
                                    {
                                        btnSubmit.Visible = false;
                                    }
                                }
                            }
                            //else
                            //{
                            //    lblMessage.Text = "Invalid Status.";
                            //}
                        }
                        else
                        {
                            lblMessage.Text = "Invalid Refno !!";
                        }
                    }

                    //Added by Nithya on 15/5/2015 - Freeze Buttons
                    if (decrefno != null)
                    {
                        freezeButtons(decrefno.ToString());
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            lblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    private void freezeButtons(string freeze_refno)
    {
        if (freeze_refno.Length > 0)
        {
            string freeze_setting = string.Empty;
            string mastertypeEntitycode = "HSPRINT";
            string mastertypecode = "FZREF";
            objMasterTypeBAL = new MasterTypeBAL();
            DataTable dt = objMasterTypeBAL.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
            if (dt.Rows.Count > 0)
            {
                freeze_setting = dt.Rows[0]["MASTER_DATA"].ToString(); //"h,eh,dh,3";

                string[] freeze = freeze_setting.Split(',');
                foreach (string s in freeze)
                {
                    if (freeze_refno.StartsWith(s))
                    {
                        btnSubmit.Visible = false;
                        return;
                    }
                }
            }
        }
    }

    public static bool IsNumeric(string checkvalue)
    {

        //foreach (char c in checkvalue)
        //{
        //    if (!char.IsDigit(c) && c != '.')
        //    {
        //        return false;
        //    }
        //}

        //return true;

        return System.Text.RegularExpressions.Regex.IsMatch(checkvalue, @"^[0-9]+$");
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        objEmergencyPreauthDraftBO = new OPEmergencyPreauthDraftBO();
        objEmergencyPreauthDraftBAL = new OPEmergencyPreauthDraftBAL();
        objHelperDateUI = new HelperDateUI();
        objMasterTypeBAL = new MasterTypeBAL();
        objHelperBAL = new HelperBAL();
        string Uplaodfile1 = "";
        string Uploadfile2 = "";
        string subaddress = "";
        string RefRemark = "";
        string Remark1 = "";
        string Remark2 = "";
        string refid = "";
        string inscode = "";
        string[] ArrFileNames = new string[2];
        string refnoprefix = "";
        string mastertypedata = "POLYN";

        string refno = Convert.ToString(decrefno);
        try
        {
            string hospcode = TxtHospCode1.Value.Trim();
            if (FinalValidation())
            {
                refnoprefix = objMasterTypeBAL.GetMasterTypeDataSet(mastertypedata, Convert.ToString(Session["entitycode"]));
                if (refnoprefix.Length <= 10)
                {
                    if (!objHelperBAL.CheckBlackList(refnoprefix))
                    {
                        if (decrefno != null)
                        {
                            objEmergencyPreauthDraftBO.REFNO = refno;
                        }
                        else
                        {
                            objEmergencyPreauthDraftBO.REFNO = "";
                        }
                        objEmergencyPreauthDraftBO.PATIENTNAME = txtPatientName.Value.ToString().Trim();
                        if (txtDateOfBirth.Value != "")
                        {
                            objEmergencyPreauthDraftBO.DATEOFBIRTH = Convert.ToString(txtDateOfBirth.Value.Trim());
                        }
                        else
                        {
                            objEmergencyPreauthDraftBO.DATEOFBIRTH = "";
                        }
                        objEmergencyPreauthDraftBO.FAMILYHEADNAME = txtFamilyHeadName.Value.ToString().Trim();
                        objEmergencyPreauthDraftBO.GENDER = ddlGender.SelectedValue.Trim();
                        objEmergencyPreauthDraftBO.HOSPCODE = hospcode;
                        objEmergencyPreauthDraftBO.HOSPNAME = txtempdiagnocenter.Text.Trim();
                        objEmergencyPreauthDraftBO.TPACODE = Convert.ToString(Session["entitycode"]);
                        objEmergencyPreauthDraftBO.PAYERZONE = DDLtpaZone.SelectedItem.Text.Trim();
                        objEmergencyPreauthDraftBO.FAMILYCARDNO = txtFamilyCardNo.Value.ToString().Trim();
                        objEmergencyPreauthDraftBO.PRTPAID = TxtTPAID.Value.ToString().Trim();
                        if (ddlIsChild.SelectedValue.Trim().Equals("1"))
                        {
                            objEmergencyPreauthDraftBO.ISCHILD = true;
                        }
                        else
                        {
                            objEmergencyPreauthDraftBO.ISCHILD = false;
                        }
                        if (ddlRelationWithHead.SelectedIndex > 0)
                        {
                            objEmergencyPreauthDraftBO.RELATIONWITHHEAD = ddlRelationWithHead.SelectedItem.Text.Trim();
                        }
                        else
                        {
                            objEmergencyPreauthDraftBO.RELATIONWITHHEAD = "";
                        }
                        if (txtCardIssueDate.Value != "")
                        {
                            objEmergencyPreauthDraftBO.CARDISSUEDATE = Convert.ToString(txtCardIssueDate.Value.Trim());
                        }
                        else
                        {
                            objEmergencyPreauthDraftBO.CARDISSUEDATE = "";
                        }
                        if (txtDateReportingNWH.Value != "")
                        {
                            objEmergencyPreauthDraftBO.DATEREPORTINGNWH = Convert.ToString(txtDateReportingNWH.Value.Trim());
                        }
                        else
                        {
                            objEmergencyPreauthDraftBO.DATEREPORTINGNWH = "";
                        }
                        if (txtage.Value.ToString().Trim().Length > 0)
                        {
                            objEmergencyPreauthDraftBO.AGE = Convert.ToInt64(txtage.Value.ToString().Trim());
                        }
                        else
                        {
                            objEmergencyPreauthDraftBO.AGE = 0;
                        }
                        objEmergencyPreauthDraftBO.agetime = DDlage.SelectedValue.Trim();
                        objEmergencyPreauthDraftBO.MOBILE = txtMobileNo.Value.ToString().Trim();
                        objEmergencyPreauthDraftBO.PATIENTIPNO = txtPatientIPNo.Value.ToString().Trim();
                        objEmergencyPreauthDraftBO.CASTE = ddlmastercast.SelectedItem.Text.Trim();
                        objEmergencyPreauthDraftBO.MARITALSTATUS = ddlMaritalStatus.SelectedItem.Text;
                        subaddress = txtAddress.Value.ToString().Trim();
                        if (subaddress.Length > 100)
                        {
                            subaddress = subaddress.Substring(0, 100);
                        }
                        objEmergencyPreauthDraftBO.ADDRESS = subaddress;
                        if (ddlFamilyType.SelectedIndex > 0)
                        {
                            objEmergencyPreauthDraftBO.FAMILYTYPE = ddlFamilyType.SelectedItem.Text.Trim();
                        }
                        else
                        {
                            objEmergencyPreauthDraftBO.FAMILYTYPE = "";
                        }
                        if (ddlFamilyCardType.SelectedIndex > 0)
                        {
                            objEmergencyPreauthDraftBO.FAMILYCARDTYPE = ddlFamilyCardType.SelectedItem.Text.Trim();
                        }
                        else
                        {
                            objEmergencyPreauthDraftBO.FAMILYCARDTYPE = "";
                        }
                        objEmergencyPreauthDraftBO.EMAIL = txtMail.Value.Trim();
                        objEmergencyPreauthDraftBO.PATIENTVILLAGE = TxtVillage.Text.Trim();
                        objEmergencyPreauthDraftBO.PATIENTSTATE = TxtState.Text.Trim();
                        objEmergencyPreauthDraftBO.PATIENTTALUK = TxtCityTB.Text.Trim();
                        objEmergencyPreauthDraftBO.PATIENTCOUNTRY = TxtCountryTB.Text.Trim();
                        objEmergencyPreauthDraftBO.PINCODE = TxtPostalCodeTB.Text.Trim();
                        inscode = txtInsurComp.Text.Trim();
                        if (inscode.Trim().Length > 3)
                        {
                            objEmergencyPreauthDraftBO.INSURANCECOMPCODE = HidInsCode.Value.Trim();
                        }
                        else
                        {
                            objEmergencyPreauthDraftBO.INSURANCECOMPCODE = "";
                        }
                        objEmergencyPreauthDraftBO.CREATEDBY = Convert.ToString(Session["userid"]);
                        //string flag = btnSubmit.Text;
                        if (ddlReferrer.SelectedItem.Value != "Select Referrer Type")
                        {
                            objEmergencyPreauthDraftBO.REFERALTYPE = ddlReferrer.SelectedItem.Text.ToString();
                        }
                        else
                        {
                            objEmergencyPreauthDraftBO.REFERALTYPE = "";
                        }
                        RefRemark = txtReferrerRemarks.Text.Trim();
                        if (RefRemark.Length > 500)
                        {
                            RefRemark = RefRemark.Substring(0, 500);
                        }
                        objEmergencyPreauthDraftBO.REFERRERREMARKS = RefRemark;
                        if (txtreferaldate.Value != "")
                        {
                            objEmergencyPreauthDraftBO.DATEOFREFERAL = Convert.ToString(txtreferaldate.Value.Trim());
                        }
                        else
                        {
                            objEmergencyPreauthDraftBO.DATEOFREFERAL = "";
                        }
                        objEmergencyPreauthDraftBO.REFERALID = TxtReferalId.Text.Trim();
                        objEmergencyPreauthDraftBO.PATIENTDISTRICT = TxtDistrict.Text.Trim();

                        objEmergencyPreauthDraftBO.ReferredHospitalName = txtReferredHospital.Text != "" ? txtReferredHospital.Text.Trim() : string.Empty;
                        objEmergencyPreauthDraftBO.ReferredHospital = txtReferredHospCode.Value != "" ?  txtReferredHospCode.Value.Trim() : string.Empty;
                        objEmergencyPreauthDraftBO.Ref_HospitalLocation = txtlocation.Value != "" ? txtlocation.Value.Trim() : string.Empty;
                        objEmergencyPreauthDraftBO.Ref_HospitalAddress = txtdoagnocenteradd.Value != "" ? txtdoagnocenteradd.Value.Trim() : string.Empty;
                        objEmergencyPreauthDraftBO.Ref_HospitalContactNo = txtcontactno.Value != "" ? txtcontactno.Value.Trim() : string.Empty;
                        objEmergencyPreauthDraftBO.Ref_Doctor = txtrefdoctor.Value != "" ? txtrefdoctor.Value.Trim() : string.Empty;
                        objEmergencyPreauthDraftBO.Ref_DoctorRegistrationNumber = txtrefdoctorname.Value != "" ? txtrefdoctorname.Value.Trim() : string.Empty;

                        string addate = "";
                        if (txtFromDate.Value.Trim().Length > 5)
                        {
                             addate = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
                        }
                        objEmergencyPreauthDraftBO.ADATE = addate;
                        string pdiag1 = txtpdiagnosis1.Text.Trim();
                        if (pdiag1.Length > 200)
                        {
                            pdiag1 = pdiag1.Substring(0, 200);
                        }
                        objEmergencyPreauthDraftBO.PDIAGNOSIS1 = pdiag1;
                        //Added by Karthick Aadhar Card No on 19/01/2015
                        //objEmergencyPreauthDraftBO.AADHARCARDNO = txtAadharCardNo.Text.Trim();
                        if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && Request.Form["txtAadharCardNo"].ToString().Length == 12)
                        {
                            objEmergencyPreauthDraftBO.AADHARCARDNO = Request.Form["txtAadharCardNo"].ToString();
                        }
                        else
                        {
                            objEmergencyPreauthDraftBO.AADHARCARDNO = ViewState["AADHAR_CARD_NO"] != null ? ViewState["AADHAR_CARD_NO"].ToString() : string.Empty;
                        }
                        objEmergencyPreauthDraftBO.CALLERPHONENO = txtCallerPhoneNo.Text.Trim();
                        refid = objEmergencyPreauthDraftBAL.SaveUpdatePreAuthDraft(objEmergencyPreauthDraftBO, refnoprefix);
                        hidRefno.Value = refid;
                        if (btnSubmit.Text.Equals("Submit"))
                        {
                            Session["msg"] = "Emergency Preauth basic Info. Has Been Submitted For RefNo: " + refid + ".";
                        }
                        else
                        {
                            Session["msg"] = "Emergency Preauth basic Info. Has Been Updated For RefNo: " + refid + ".";
                        }
                        Response.Redirect("OP_EmergencyDraftInbox.aspx");
                    }


                    lblMessage.Text = "Please enter POLICY YEAR NUMBER PREFIX master without special characters.";
                    return;
                }
                lblMessage.Text = "POLICY YEAR NUMBER PREFIX should be less than or equal to 10 characters.";
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be Network Problem.";
        }
        catch (Exception ex)
        {
            lblMessage.Text = ex.ToString();
        }
    }

    protected void btnSrchCardNo_Click(object sender, EventArgs e)
    {
        try
        {
            ClearFields();
            //txtPatientName.Visible = false;
            //ddlDependents.Visible = true;
            string cardno = TxtTPAID.Value.Trim();
            HidTpaid.Value = cardno;
            ViewState["SearchKey"] = "URN";

            if (cardno.Length > 3)
            {
                LoadMembInfo(cardno);
            }
            else
            {
                txtPatientName.Visible = true;
                ddlDependents.Visible = false;
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be problem in Network Connectivity. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception. " + ex.ToString();
        }
    }

    protected void btnSrchCardNo_Click1(object sender, ImageClickEventArgs e)
    {
        ClearFields();
        //txtPatientName.Visible = false;

        string cardno = txtFamilyCardNo.Value.Trim();
        if (cardno.Contains("\\"))
        {
            cardno = cardno.Replace("\\", "");
        }
        if (cardno.Contains("/"))
        {
            cardno = cardno.Replace("/", "");
        }
        if (cardno.Contains(" "))
        {
            cardno = cardno.Replace(" ", "");
        }
        if (cardno.Contains("-"))
        {
            cardno = cardno.Replace(" ", "");
        }
        //hdnCardNo.Value = cardno;
        ViewState["SearchKey"] = "CARDNO";
        if (cardno.Length > 3)
        {
            LoadFamilyCardMembInfo(cardno);
        }
        else
        {
            txtPatientName.Visible = true;
            ddlDependents.Visible = false;
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void fillZone()
    {
        ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;
        objMasterVillageBAL = new MasterVillageBAL();
        objMasterCardBAL = new MasterCardBAL();
        objFamilyMasterBAL = new FamilyMasterBAL();
        try
        {
            DDLtpaZone.Items.Clear();
            Session["providercode"] = Convert.ToString(Session["entitycode"]);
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
            string cachekey = entitycode + "EnablePayerVillage";
            DataTable dt = new DataTable();
            if (Cache[cachekey] == null)
            {
                objMasterVillageBAL.GetPayerVillage(entitycode);
            }
            string villageenable = Convert.ToString(Cache[cachekey]);
            if (villageenable == "Y")
            {
                //TR_Village_lable.Visible = true;
            }
            else
            {
                
            }

            bool flag = false;

            cachekey = entitycode + "EnablePayerCardType";
            if (Cache[cachekey] == null)
            {
                objMasterCardBAL.GetCardType(entitycode);
            }
            string cardtypeenable = Convert.ToString(Cache[cachekey]);
            if (cardtypeenable == "Y")
            {

                Label1.Visible = true;
                ddlFamilyCardType.Items.Clear();
                ddlFamilyCardType.Visible = true;
                //trFamilyCardVillageTalukLabels.Visible = true;
                //trFamilyCardVillageTalukValues.Visible = true;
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
            else
            {
                Label1.Visible = false;
                ddlFamilyCardType.Visible = false;
            }

            cachekey = entitycode + "EnablePayerFamilyType";
            if (Cache[cachekey] == null)
            {
                objFamilyMasterBAL.GetFamilyType(entitycode);
            }
            cardtypeenable = Convert.ToString(Cache[cachekey]);
            if (cardtypeenable == "Y")
            {

                TR_family.Visible = true;
                ddlFamilyType.Items.Clear();
                ddlFamilyType.Visible = true;
                //trFamilyCardVillageTalukLabels.Visible = true;
                //trFamilyCardVillageTalukValues.Visible = true;
                flag = true;
                cachekey = entitycode + "_PayerFamilyType";
                if (Cache[cachekey] == null)
                {
                    objFamilyMasterBAL.GetFamilyType(entitycode);
                }
                dt = (DataTable)Cache[cachekey];
                ddlFamilyType.DataSource = dt;
                ddlFamilyType.DataTextField = Convert.ToString(dt.Columns[1]);
                ddlFamilyType.DataValueField = Convert.ToString(dt.Columns[0]);
                ddlFamilyType.DataBind();

                ddlFamilyType.Items.Insert(0, "Select Family Type");
                ddlFamilyType.Items[0].Value = "0";
            }
            else
            {
                TR_family.Visible = false;
                ddlFamilyType.Visible = false;
            }

            if (flag == false)
            {
                //trFamilyCardVillageTalukLabels.Visible = false;
                //trFamilyCardVillageTalukValues.Visible = false;
            }
        }
        finally
        {
            objFamilyMasterBAL = null;
            objMasterCardBAL = null;
            objMasterVillageBAL = null;
            if (zonedt != null)
            {
                zonedt.Dispose();
            }
            objZoneBAL = null;
        }
    }

    private void FillRereralDetails(string entitycode)
    {
        DataTable dt = null;
        ReferralTypeMasterBAL objReferralTypeMasterBAL = null;
        try
        {
            objReferralTypeMasterBAL = new ReferralTypeMasterBAL();
            dt = new DataTable();
            //string entitycode = DdlProvider.SelectedItem.Value.ToString();
            dt = objReferralTypeMasterBAL.FillReferralTypeDetails(entitycode);
            ddlReferrer.DataSource = dt;
            ddlReferrer.DataValueField = dt.Columns[0].ToString();
            ddlReferrer.DataTextField = dt.Columns[1].ToString();
            ddlReferrer.DataBind();

            ddlReferrer.Items.Insert(0, "Select Referrer Type");

            ddlReferrer.Items[0].Value = "Select Referrer Type";

        }
        finally
        {
            if (dt != null) dt.Dispose();
            objReferralTypeMasterBAL = null;
        }
    }

    private bool FinalValidation()
    {
        long num;
        bool isempid = false;

        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        
        if (TxtTPAID.Value.Trim().Length != 22 && TxtTPAID.Value.Trim().Length > 0)
        {
            lblMessage.Text = "Please Enter URN No (22 chr.).";
            return false;
        }
        if (TxtTPAID.Value.Trim().Length > 0 && !objHelperBAL.checkNumeric(TxtTPAID.Value.Trim()))
        {
            lblMessage.Text = "Please Enter the URN No in Numbers.";
            return false;
        }
        if (txtFamilyCardNo.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtFamilyCardNo.Value.Trim()))
        {
            lblMessage.Text = specialCharError + " in Ration Card No./Family Card No.";
            return false;
        }
        if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && IsNumeric(Request.Form["txtAadharCardNo"].ToString()) == false)
        {
            lblMessage.Text = "Please Enter the Aadhar CardNo in Numbers.";
            return false;
        }
        if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && Request.Form["txtAadharCardNo"].ToString().Length != 12 && Request.Form["txtAadharCardNo"].ToString().Length > 0)
        {
            lblMessage.Text = "Please Enter 12 digit Aadhar CardNo.";
            return false;
        }        
		if (TxtHospCode1.Value.Trim().Length < 3)
        {
            lblMessage.Text = "Please Select the Provider/Hospital.";
            return false;
        }
        if (txtempdiagnocenter.Text.Trim().Equals("Enter Hospital") || txtempdiagnocenter.Text.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter the Provider/Hospital.";
            return false;
        }
        if (!objHelperBAL.checkSpecialChar(txtempdiagnocenter.Text))
        {
            lblMessage.Text = specialCharError + " in Provider/Hospital.";
            return false;
        }

        if (txtFamilyHeadName.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtFamilyHeadName.Value))
        {
            lblMessage.Text = specialCharError + " in Family Head Name.";
            return false;
        }
        if (txtPatientName.Value.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter the Patient Name.";
            return false;
        }
        if (!objHelperBAL.checkSpecialChar(txtPatientName.Value))
        {
            lblMessage.Text = specialCharError + " in Patient Name.";
            return false;
        }
 
        if (txtDateOfBirth.Value.Trim().Length != 10 && txtage.Value.Trim().Length < 1)
        {
            lblMessage.Text = "Please Enter Date Of Birth(DD/MM/YYYY) or Age(in num).";
            return false;
        }
        if (txtDateOfBirth.Value.Length == 10 && !objHelperBAL.checkDate(txtDateOfBirth.Value.Trim()))
        {
            lblMessage.Text = "DOB format is wrong.";
            return false;
        }
        num = 0;
        if (txtage.Value.Trim().Length > 0 && !Int64.TryParse(txtage.Value.Trim(), out num))
        {
            lblMessage.Text = "Please Enter Age In Number.";
            return false;
        }
        if (txtage.Value.Length == 0 && DDlage.SelectedIndex > 0 || num == 0 && DDlage.SelectedIndex > 0)
        {
            lblMessage.Text = "Please Enter the Age.";
            return false;
        }
        if (txtage.Value.Length > 0 && DDlage.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Age (years/months/days).";
            return false;
        }      
        
        if (ddlGender.SelectedIndex < 1)
        {
            lblMessage.Text = "Please Select Gender.";
            return false;
        }//Karthick Aadhar Card No on 09/04/2015
        if (TxtVillage.Text.Trim().Length > 0  )
        {
            string[] blacklist = new string[] { "'", "--", ";", "<", "/>", "/*", "*/" };
            for (int i = 0; i < blacklist.Length; i++)
            {
                if (TxtVillage.Text.Trim().Contains(blacklist[i].ToString()))
                {
                    lblMessage.Text = "Please Enter characters only in Village.";
                    return false;
                }
            }
        }
        if (TxtCityTB.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtCityTB.Text))
        {
            lblMessage.Text = "Please Enter characters only in City.";
            return false;
        }
        if (TxtDistrict.Text.Trim().Length > 0 && !objHelperBAL.checkCharWithSpace(TxtDistrict.Text))
        {
            lblMessage.Text = "Please Enter characters only in District.";
            return false;
        }
        if (TxtPostalCodeTB.Text.Trim().Length > 0 && TxtPostalCodeTB.Text.Trim().Length < 6)
        {
            lblMessage.Text = "Please Enter 6 Digit Postal Code in Numbers";
            return false;
        }
        if (TxtPostalCodeTB.Text.Trim().Length == 6 && !objHelperBAL.checkNumeric(TxtPostalCodeTB.Text.Trim()))
        {
            lblMessage.Text = "Please Enter Valid Postal Code [ in Numbers ].";
            return false;
        }
        if (TxtState.Text.Trim().Length > 0 && !objHelperBAL.checkCharWithSpace(TxtState.Text))
        {
            lblMessage.Text = "Please Enter characters only in State.";
            return false;
        }
        if (TxtCountryTB.Text.Trim().Length > 0 && !objHelperBAL.checkCharWithSpace(TxtCountryTB.Text))
        {
            lblMessage.Text = "Please Enter characters only in Country.";
            return false;
        }
        if(txtAddress.Value.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter the Address.";
            return false;
        }
        if (txtAddress.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtAddress.Value))
        {
            lblMessage.Text = specialCharError + " in Address.";
            return false;
        }
        if (txtMobileNo.Value.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter the Mobile No.";
            return false;
        }        
        if (txtMobileNo.Value.Trim().Length > 0 && txtMobileNo.Value.Trim().Length < 10)
        {
            lblMessage.Text = "Please Enter Valid 10 Digit Mobile Number.";
            return false;
        }
        if (txtMobileNo.Value.Trim().Length == 10 && !objHelperBAL.checkNumeric(txtMobileNo.Value.Trim()))
        {
            lblMessage.Text = "Please Enter Valid Member Mobile No [ in Numbers ].";
            return false;
        }
        if (txtMail.Value.Trim().Length > 0 && !objHelperBAL.IsEmail(txtMail.Value.Trim()))
        {
            lblMessage.Text = "Please Enter Valid Email id.";
            return false;
        }
        if (txtMail.Value.Trim().Length > 0 && objHelperBAL.CheckBlackList(txtMail.Value.Trim()))
        {
            lblMessage.Text = specialCharError + " in Email id.";
            return false;
        }
        if (txtCardIssueDate.Value.Length > 0 && !objHelperBAL.checkDate(txtCardIssueDate.Value.Trim()))
        {
            lblMessage.Text = "Card Issue Date format is wrong.";
            return false;
        }
        if (txtInsurComp.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtInsurComp.Text.Trim()))
        {
            lblMessage.Text = specialCharError + " in Insurance Company.";
            return false;
        }
        if (txtDateReportingNWH.Value.Length > 0 && !objHelperBAL.checkDate(txtDateReportingNWH.Value.Trim()))
        {
            lblMessage.Text = "Reporting Date format is wrong.";
            return false;
        }

        if (txtPatientIPNo.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtPatientIPNo.Value.Trim()))
        {
            lblMessage.Text = specialCharError + " in Patient DC No.";
            return false;
        }
		//if (txtCallerPhoneNo.Text.Trim().Length < 3)
  //      {
  //          lblMessage.Text = "Please Enter the  Caller Contact / Mobile No.";
  //          return false;
  //      }
        if (txtCallerPhoneNo.Text.Trim().Length > 0 && txtCallerPhoneNo.Text.Trim().Length < 10)
        {
            lblMessage.Text = "Please Enter Valid 10 Digit Caller Contact / Mobile No.";
            return false;
        }
        if (txtCallerPhoneNo.Text.Trim().Length == 10 && !objHelperBAL.checkNumeric(txtCallerPhoneNo.Text.Trim()))
        {
            lblMessage.Text = "Please Enter Valid Member Caller Contact / Mobile No [ in Numbers ].";
            return false;
        }
        if (ddlReferrer.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Referrer Type.";
            return false;
        }
        //if (txtreferaldate.Value.Trim().Length != 10 )
        //{
        //    lblMessage.Text = "Please Enter Referal Date.";
        //    return false;
        //}
        if (txtreferaldate.Value.Length > 0 && !objHelperBAL.checkDate(txtreferaldate.Value.Trim()))
        {
            lblMessage.Text = "Date of Referal Date format is wrong.";
            return false;
        }

        if (txtreferaldate.Value.Length > 0 && !objHelperBAL.checkDate(txtreferaldate.Value.Trim()))
        {
            lblMessage.Text = "Date of Referal Date format is wrong.";
            return false;
        }
        if (txtReferredHospital.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtReferredHospital.Text.Trim()))
        {
            lblMessage.Text = specialCharError + " in Referred Hospital.";
            return false;
        }
        if (txtlocation.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtlocation.Value.Trim()))
        {
            lblMessage.Text = specialCharError + " in Location.";
            return false;
        }
        if (txtdoagnocenteradd.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtdoagnocenteradd.Value.Trim()))
        {
            lblMessage.Text = specialCharError + " in Hospital Address.";
            return false;
        }

        if (txtcontactno.Value.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter the Referr Contact / Mobile No.";
            return false;
        }
        if (txtcontactno.Value.Trim().Length > 0 && txtcontactno.Value.Trim().Length < 10)
        {
            lblMessage.Text = "Please Enter Valid 10 Digit Referr Contact / Mobile No.";
            return false;
        }
        if (txtcontactno.Value.Trim().Length == 10 && !objHelperBAL.checkNumeric(txtcontactno.Value.Trim()))
        {
            lblMessage.Text = "Please Enter Valid Member Referr Contact / Mobile No [ in Numbers ].";
            return false;
        }
        //if (txtcontactno.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtcontactno.Value.Trim()))
        //{
        //    lblMessage.Text = specialCharError + " in Contact No.";
        //    return false;
        //}
        if (txtrefdoctor.Value.Length < 3)
        {
            lblMessage.Text = "Please Enter Referred Doctor.";
            return false;
        }
        if (txtrefdoctor.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtrefdoctor.Value.Trim()))
        {
            lblMessage.Text = specialCharError + " in Referred Doctor.";
            return false;
        }
        //if (txtrefdoctorname.Value.Length < 3)
        //{
        //    lblMessage.Text = "Please Enter Referred Doctor's Registration Number";
        //    return false;
        //}
        if (txtrefdoctorname.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtrefdoctorname.Value.Trim()))
        {
            lblMessage.Text = specialCharError + " in Referred Doctor's Registration Number.";
            return false;
        }

        if (TxtReferalId.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtReferalId.Text.Trim()))
        {
            lblMessage.Text = specialCharError + " in Referal ID.";
            return false;
        }
        //if (txtReferrerRemarks.Text.Trim().Length == 0)
        //{
        //    lblMessage.Text = "Please Enter the Referal Remarks.";
        //    return false;
        //}
        if (txtReferrerRemarks.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtReferrerRemarks.Text.Trim()))
        {
            lblMessage.Text = specialCharError + " in Referal Remarks.";
            return false;           
        }
        //if (txtFromDate.Value.Length < 10)
        //{
        //    lblMessage.Text = "Please Enter the Admission Date/Time.";
        //}
        if (txtFromDate.Value.Length > 0 && !objHelperBAL.checkDate(txtFromDate.Value.Trim()))
        {
            lblMessage.Text = "Admission Date/Time Date format is wrong.";
            return false;
        }
        //if (txtpdiagnosis1.Text.Trim().Length < 3)
        //{
        //    lblMessage.Text = "Please Enter the Diagnosis.";
        //    return false;
        //}
        if (txtpdiagnosis1.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtpdiagnosis1.Text.Trim()))
        {
            lblMessage.Text = specialCharError + " in Diagnosis.";
            return false;
        }        
        else
        {
            return true;
        }
    }

    private void FillEmergencyDraftDetails(string refno)
    {
        objEmergencyPreauthDraftBAL = new OPEmergencyPreauthDraftBAL();
        objMasterCardBAL = new MasterCardBAL();
        DataTable dt = new DataTable();
        try
        {
            string payercode = Convert.ToString(Session["entitycode"]);
            dt = objEmergencyPreauthDraftBAL.FillEmergencyDraftDetails(refno, payercode);
            if (dt.Rows.Count > 0)
            {


                DataRow drow = dt.Rows[0];
                btnSubmit.Text = "Update";
                string TPACodeY = drow["TPA_CODE"].ToString();
                //CustomizeLabelText(TPACodeY);
                txtPatientName.Value = drow["PATIENT_NAME"].ToString();
                txtDateOfBirth.Value = drow["DATE_OF_BIRTH1"].ToString();
                txtFamilyHeadName.Value = drow["FAMILY_HEAD_NAME"].ToString();
                if (ddlGender.Items.FindByValue(drow["GENDER"].ToString().Trim()) != null)
                {
                    ddlGender.ClearSelection();
                    ddlGender.Items.FindByValue(drow["GENDER"].ToString().Trim()).Selected = true;
                }
                txtempdiagnocenter.Text = drow["HOSP_NAME"].ToString();
                TxtHospCode1.Value = drow["HOSP_CODE"].ToString();

                if (DDLtpaZone.Items.FindByText(drow["PAYER_ZONE"].ToString()) != null)
                {
                    DDLtpaZone.ClearSelection();
                    DDLtpaZone.Items.FindByText(drow["PAYER_ZONE"].ToString()).Selected = true;
                }
                txtFamilyCardNo.Value = drow["FAMILY_CARD_NO"].ToString();
                txtage.Value = drow["AGE"].ToString();
                if (DDlage.Items.FindByValue(drow["AGE_Time"].ToString()) != null)
                {
                    DDlage.ClearSelection();
                    DDlage.Items.FindByValue(drow["AGE_Time"].ToString()).Selected = true;
                }
                //ddlRelationWithHead.Items.AddRange(objHelperBAL.GetRelation());
                if (ddlRelationWithHead.Items.FindByText(drow["RELATION_WITH_HEAD"].ToString()) != null)
                {
                    ddlRelationWithHead.ClearSelection();
                    ddlRelationWithHead.Items.FindByText(drow["RELATION_WITH_HEAD"].ToString()).Selected = true;
                }
                txtCardIssueDate.Value = drow["CARD_ISSUE_DATE1"].ToString();
                if (Convert.ToBoolean(drow["IS_CHILD"].ToString()))
                {
                    string ischild = "1";
                    ddlIsChild.ClearSelection();
                    ddlIsChild.Items.FindByValue(ischild).Selected = true;
                }
                else
                {
                    string ischild = "0";
                    ddlIsChild.ClearSelection();
                    ddlIsChild.Items.FindByValue(ischild).Selected = true;
                }
                txtDateReportingNWH.Value = drow["DATE_REPORTING_NWH1"].ToString();
                txtMobileNo.Value = drow["MOBILE"].ToString();
                TxtCityTB.Text = drow["PATIENT_TALUK"].ToString();
                txtAddress.Value = drow["ADDRESS"].ToString();
                TxtState.Text = drow["PATIENT_STATE"].ToString();
                if (ddlFamilyType.Items.FindByText(drow["FAMILY_TYPE"].ToString()) != null)
                {
                    ddlFamilyType.ClearSelection();
                    ddlFamilyType.Items.FindByText(drow["FAMILY_TYPE"].ToString()).Selected = true;
                }
                if (ddlFamilyCardType.Items.FindByText(drow["FAMILY_CARD_TYPE"].ToString()) != null)
                {
                    ddlFamilyCardType.ClearSelection();
                    ddlFamilyCardType.Items.FindByText(drow["FAMILY_CARD_TYPE"].ToString()).Selected = true;
                }
                txtPatientIPNo.Value = drow["PATIENT_IP_NO"].ToString();
                //ddlMaritalStatus.Items.AddRange(objHelperBAL.GetMaritalStatus());
                if (ddlMaritalStatus.Items.FindByText(drow["MARITAL_STATUS"].ToString()) != null)
                {
                    ddlMaritalStatus.ClearSelection();
                    ddlMaritalStatus.Items.FindByText(drow["MARITAL_STATUS"].ToString()).Selected = true;
                }
                //ddlmastercast.Items.AddRange(objHelperBAL.GetCaste());
                if (ddlmastercast.Items.FindByText(drow["CASTE"].ToString()) != null)
                {
                    ddlmastercast.ClearSelection();
                    ddlmastercast.Items.FindByText(drow["CASTE"].ToString()).Selected = true;
                }
                txtMail.Value = drow["EMAIL"].ToString();
                TxtVillage.Text = drow["PATIENT_VILLAGE"].ToString();
                TxtDistrict.Text = drow["PATIENT_DISTRICT"].ToString();
                TxtCountryTB.Text = drow["PATIENT_COUNTRY"].ToString();
                TxtPostalCodeTB.Text = drow["PINCODE"].ToString();
                txtInsurComp.Text = drow["ENTITYNAME"].ToString();
                HidInsCode.Value = drow["INSURANCE_COMP_CODE"].ToString();                        
                try
                {
                    if (ddlReferrer.Items.FindByText(drow["REFERAL_TYPE"].ToString()) != null)
                    {
                        ddlReferrer.ClearSelection();
                        ddlReferrer.Items.FindByText(drow["REFERAL_TYPE"].ToString()).Selected = true;
                    }
                }
                catch (Exception)
                {
                    if (ddlReferrer.Items.FindByValue(drow["REFERAL_TYPE"].ToString()) != null)
                    {
                        ddlReferrer.ClearSelection();
                        ddlReferrer.Items.FindByValue(drow["REFERAL_TYPE"].ToString()).Selected = true;
                    }
                }

                txtreferaldate.Value = drow["DATE_OF_REFERAL1"].ToString();
                TxtReferalId.Text = drow["REFERAL_ID"].ToString();
                txtReferrerRemarks.Text = drow["REFERRER_REMARKS"].ToString();
                TxtTPAID.Value = drow["PR_TPAID"].ToString();
                string admdate = drow["ADATE"].ToString().Trim();
                string[] adate = admdate.Split(' ');
                txtFromDate.Value = adate[0];
                if (adate.Length > 2)
                {
                    if (ddlampm.Items.FindByText(adate[2]) != null)
                    {
                        ddlampm.Items.FindByText(adate[2]).Selected = true;
                    }
                    string[] time = adate[1].Split(':');
                    if (ddlhour.Items.FindByText(time[0]) != null)
                    {
                        ddlhour.Items.FindByText(time[0]).Selected = true;
                    }
                    TxtMin.Text = time[1];
                }
                txtpdiagnosis1.Text = drow["PDIAGNOSIS1"].ToString();
				//Added by Karthick Aadhar Card No on 19/01/2015
                //txtAadharCardNo.Text = drow["AADHAR_CARD_NO"].ToString();
                ViewState["AADHAR_CARD_NO"] = drow["AADHAR_CARD_NO"].ToString();
                txtCallerPhoneNo.Text = drow["CALLERPHONENO"].ToString().Trim();

                
                txtReferredHospCode.Value = drow["REF_HOSPCODE"].ToString();
                //objOPPreAuthBAL = new OPPreAuthBAL();
                //string hospname = objOPPreAuthBAL.GetHospitalName(txtReferredHospCode.Value);
                txtReferredHospital.Text = drow["REF_HOSPNAME"].ToString(); ;
                txtlocation.Value = drow["REF_HOSPCODE_LOC"].ToString();
                txtdoagnocenteradd.Value = drow["REF_HOSPCODE_ADD"].ToString();
                txtcontactno.Value = drow["REF_HOSPCODE_PHNO"].ToString();
                txtrefdoctor.Value = drow["REF_DOCTOR"].ToString();
                txtrefdoctorname.Value = drow["DOCTORREGNO"].ToString();
            }
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }

    private void ClearFields()
    {
        DDLtpaZone.SelectedIndex = 0;
        txtFamilyHeadName.Value = "";
        ddlRelationWithHead.SelectedIndex = 0;
        txtPatientName.Value = "";
        lblTamilName.Text = "";
        ddlmastercast.SelectedIndex = 0;
        txtDateOfBirth.Value = "";
        txtage.Value = "";
        DDlage.SelectedIndex = 0;
        ddlGender.SelectedIndex = 0;
        ddlMaritalStatus.SelectedIndex = 0;
        ddlIsChild.SelectedIndex = 0;
        TxtVillage.Text = "";
        TxtPostalCodeTB.Text = "";
        TxtState.Text = "";
        TxtCountryTB.Text = "";
        txtAddress.Value = "";
        txtMobileNo.Value = "";
        txtMail.Value = "";
        txtCardIssueDate.Value = "";
        txtInsurComp.Text = "";
        txtDateReportingNWH.Value = "";
        txtPatientIPNo.Value = "";
        ddlReferrer.SelectedIndex = 0;
        txtreferaldate.Value = "";
        TxtReferalId.Text = "";
        txtReferrerRemarks.Text = "";

    }

    public void LoadMembInfo(string policyno)
    {
        objPreauthDraftBAL = new PreauthDraftBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreauthDraftBAL.LoadMembInfo(policyno);
            ddlDependents.Visible = true;
            ddlDependents.DataSource = dt;
            ddlDependents.DataTextField = Convert.ToString(dt.Columns["APPLICANTNAME_V"]);
            ddlDependents.DataValueField = Convert.ToString(dt.Columns["MEMBERID"]);
            ddlDependents.DataBind();

            ddlDependents.Items.Insert(0, "Select Patient");
            ddlDependents.Items[0].Value = "0";

            if (dt.Rows.Count > 0)
            {
                LoadMemberPolicyInfo(dt);
            }
            else
            {
                ddlDependents.Visible = false;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('URN No is not Available.');", true);
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void LoadFamilyCardMembInfo(string familycardno)
    {
        objPreauthDraftBAL = new PreauthDraftBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreauthDraftBAL.LoadFamilyCardMembInfo(familycardno);
            ddlDependents.Visible = true;
            ddlDependents.DataSource = dt;
            ddlDependents.DataTextField = Convert.ToString(dt.Columns["APPLICANTNAME_V"]);
            ddlDependents.DataValueField = Convert.ToString(dt.Columns["MEMBERID"]);
            ddlDependents.DataBind();

            ddlDependents.Items.Insert(0, "Select Patient");
            ddlDependents.Items[0].Value = "0";
            if (dt.Rows.Count > 0)
            {
                 int isexist = 0;
                if (!string.IsNullOrEmpty(dt.Rows[0]["isexist"].ToString()))
                {
                    isexist = Convert.ToInt32(dt.Rows[0]["isexist"].ToString());
                }

                if (isexist == 1)
                {
                    LoadMemberPolicyInfo(dt);
                }
            }
            else
            {
                ddlDependents.Visible = false;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Card No is not Available.');", true);

            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void LoadMemberPolicyInfo(DataTable dt)
    {

        //GetAffiliatedProvider();
        //if (DdlProvider.Items.FindByValue(dt.Rows[0]["ENTITYCODE"].ToString().ToUpper()) != null)
        //{
        //    DdlProvider.ClearSelection();
        //    DdlProvider.Items.FindByValue(dt.Rows[0]["ENTITYCODE"].ToString().ToUpper()).Selected = true;
        //    DdlProvider.Enabled = false;
        //}
        string entitycode = Convert.ToString(Session["entitycode"]);

        FillRereralDetails(entitycode);

        if (DDLtpaZone.Items.FindByText(dt.Rows[0]["BRANCHZONE"].ToString()) != null)
        {
            DDLtpaZone.ClearSelection();
            DDLtpaZone.Items.FindByText(dt.Rows[0]["BRANCHZONE"].ToString()).Selected = true;
            DDLtpaZone.Enabled = false;
        }
        txtFamilyCardNo.Value = dt.Rows[0]["IDCARD_NO"].ToString();
        //dt.Rows[0]["POLICYNO"].ToString();
        TxtTPAID.Value = dt.Rows[0]["POLICYNO"].ToString();
        //ddlDependents.SelectedItem.Value.ToString();


        txtAddress.Value = dt.Rows[0]["ADDRESS"].ToString();
        if (dt.Rows[0]["ADDRESS1_V"].ToString().Length > 3)
        {
            lblAddressLocal.Visible = true;
            txtAddressLocal.Visible = true;
            txtAddressLocal.Value = dt.Rows[0]["ADDRESS1_V"].ToString();
        }

        TxtState.Text = dt.Rows[0]["STATE"].ToString();
        //txtCardIssueDate.Value = dt.Rows[0]["STATE"].ToString();
        //TxtCityTB.Text = dt.Rows[0]["CITY"].ToString();
        //if (ddlTaluk.Items.FindByText(dt.Rows[0]["CITY"].ToString()) != null)
        //{
        //    ddlTaluk.Items.FindByText(dt.Rows[0]["CITY"].ToString()).Selected = true;
        //}
        TxtVillage.Text = dt.Rows[0]["MEMB_VILLAGE"].ToString();
        //ddlDistrict.ClearSelection();
        //ddlDistrict.Items.FindByText(dt.Rows[0]["MEMB_DISTRICT"].ToString());
        TxtCountryTB.Text = dt.Rows[0]["COUNTRY"].ToString();
        TxtPostalCodeTB.Text = dt.Rows[0]["PINCODE"].ToString();
        txtInsurComp.Text = dt.Rows[0]["INSCOMPNAME"].ToString();
        HidInsCode.Value = dt.Rows[0]["INSCOMPCODE"].ToString();
        lblDistrictLocal.Text = dt.Rows[0]["DISTRICT_V"].ToString();
        lblTalukLocal.Text = dt.Rows[0]["TALUK_V"].ToString();
        lblVillageLocal.Text = dt.Rows[0]["VILLAGE_V"].ToString();
        foreach (DataRow dr in dt.Rows)
        {
            //if (dr["RELATION_EMP"].ToString().Equals("Self/Employee"))            
            if (dr["ISPRIMARY"].ToString().Equals("Y"))
            {
                txtFamilyHeadName.Value = dr["MEMBERNAME"].ToString();
                break;
            }
        }
        ddlReferrer.ClearSelection();
        ddlReferrer.Items.FindByText("Select Referrer Type").Selected = true;

        lblTamilName.Enabled = false;
        lblDistrictLocal.Enabled = false;
        lblTalukLocal.Enabled = false;
        lblVillageLocal.Enabled = false;
        TxtState.Enabled = false;

        //ddlDistrict.Enabled = false;
        ddlGender.Enabled = false;
        TxtTPAID.Disabled = true;
        ddlRelationWithHead.Enabled = false;
        txtFamilyHeadName.Disabled = true;
        int isexist = 0;
        if (!string.IsNullOrEmpty(dt.Rows[0]["isexist"].ToString()))
        {
            isexist = Convert.ToInt32(dt.Rows[0]["isexist"].ToString());
        }
        if (isexist != 1)
        {
            btnSubmit.Visible = false;
        }
        else
        {
            btnSubmit.Visible = true;
        }
    }

    protected void txtReferredHospital_TextChanged(object sender, EventArgs e)
    {
        OPPreAuthBAL objOPPreAuthBAL = new OPPreAuthBAL();

        DataTable dt = null;
        string hospcode = "";
        try
        {
            if (txtReferredHospital.Text.Trim().Length < 3)
            {
                txtReferredHospCode.Value = "";
            }
            dt = new DataTable();
            ManageAffBAL objManageAffBAL = new ManageAffBAL();
            hospcode = txtReferredHospCode.Value.Trim();
            dt = objManageAffBAL.GetAffiliatedHospDetails(hospcode);             //using manage affiliation class
            if (dt.Rows.Count > 0)
            {
                txtlocation.Value = dt.Rows[0]["LOC"].ToString(); ;
                txtdoagnocenteradd.Value = dt.Rows[0]["HNO"].ToString();
                txtcontactno.Value = dt.Rows[0]["PHONE1"].ToString();
                txtlocation.Disabled = false;
                txtdoagnocenteradd.Disabled = false;
                txtcontactno.Disabled = false;
            }
            else
            {
                txtlocation.Value = "";
                txtdoagnocenteradd.Value = "";
                txtcontactno.Value = "";
                txtlocation.Disabled = false;
                txtdoagnocenteradd.Disabled = false;
                txtcontactno.Disabled = false;
                txtReferredHospCode.Value = "";
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            lblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }

    }
    #endregion
}
