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
using System.Globalization;
using System.Collections.Generic;
using com.healthsprint.hsint;
using System.EnterpriseServices;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using System.IO;
using System.Text;
using System.ComponentModel;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Net.Security;
using System.Linq;
using System.Net;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
//using System.Runtime.Serialization.json;
using System.Security.Cryptography;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using krdh.connector;
using krdh.parameters;
using KRDHConnector;
using System.Security.Authentication;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Xml;

public partial class CGHS_CT_MRI_Preauth : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PreAuthBAL ObjPreAuthBAL = null;
    PackageBAL objPackageBAL = null;
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    PatientInfoDetailsBO objPatientInfoDetailsBO = null;
    PatientMedicalDetailBO objPatientMedicalDetailBO = null;
    HospitalDetailsBO objHospitalDetailsBO = null;
    PPNPatientAdditionalInfoBO objPPNPatientAdditionalInfoBO = null;
    TPADetailsBO objTPADetailsBO = null;
    HelperBAL objHelperBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    HelperDateUI objHelperDateUI = null;
    ReferralTypeMasterBAL objReferralTypeMasterBAL = null;
    WebFormMasterBAL objWebFormMasterBAL = null;
    LabelTextMasterBAL objLabelTextMasterBAL = null;
    SMSEmailFooterMsgBAL objSMSEmailFooter = null;
    EmpanelMentMasterBAL objEmpanelMentMasterBAL = null;
    HCAttendeeBAL objHCAttendeeBAL = null;
    EnablePayerValidatorRoleBAL objEnablePayerValidatorRoleBAL = new EnablePayerValidatorRoleBAL();
    entityMemberTalukBAL objentityMemberTalukBAL = null;
    int w0 = 100;
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 12-05-2016 - file upload download
    #endregion
    int family_value = 0;
    string preauth_filepath = Convert.ToString(ConfigurationManager.AppSettings["Preauth_filepath_key"]);
    static double previous_package;
    CultureInfo enGB = new CultureInfo("en-GB");
    MasterCardBAL objMasterCardBAL = null;
    string hosptype = string.Empty;
    int fmailyappamount = 0;
    string reqtype = string.Empty;
    PreauthDraftBAL objPreauthDraftBAL = null;
    PreauthDraftBO objPreauthDraftBO = null;
    EntityMemberDistrictBAL objEntityMemberDistrictBAL = null;
    FCS1.Service obj = new FCS1.Service();
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    double dblVal = 0;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        objHelperBAL = new HelperBAL();
        ObjPreAuthBAL = new PreAuthBAL();
        try
        {
            //if (Request.UrlReferrer == null)
            //{
            //    Response.Redirect("~/hConnect/LoginPPN.aspx");
            //}
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
            }
            else
            {

                ManageControlVisible();
                DdlProvider.Attributes.Add("onchange", "javascript:SetContextKey('onchange');");
                txtcorporate.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                TxtEmployerVillage.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                TxtEmployerTaluk.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                TxtEmployerDistrict.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                TxtVillage.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                TxtDistrict.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                //TxtDocName.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                TxtDocName.Attributes.Add("onfocus", "javascript:SetMasterContextKey12('onload');");
                TxtDocName.Attributes.Add("onkeyup", "javascript:ValidateSpecialistAval();");
                TxtDocName.Attributes.Add("onBlur", "javascript:Validatescpecialist();");
                TxtDocName.Attributes.Add("onpaste", "JavaScript:return false;");
                //--15-07-2015
                //ddlPkgCategory1.Attributes.Add("onchange", "javascript:SetContextKey('click');");
                //ddlPkgCategory2.Attributes.Add("onchange", "javascript:SetContextKey('click');");
                //ddlPkgCategory3.Attributes.Add("onchange", "javascript:SetContextKey('click');");
                //ddlPkgCategory4.Attributes.Add("onchange", "javascript:SetContextKey('click');");
                //ddlPkgCategory5.Attributes.Add("onchange", "javascript:SetContextKey('click');");

                //ddlPkgCategory1.Attributes.Add("onclick", "javascript:claerText1();");
                //ddlPkgCategory2.Attributes.Add("onclick", "javascript:claerText2();");
                //ddlPkgCategory3.Attributes.Add("onclick", "javascript:claerText3();");
                //ddlPkgCategory4.Attributes.Add("onclick", "javascript:claerText4();");
                //ddlPkgCategory5.Attributes.Add("onclick", "javascript:claerText5();");
                //--15-07-2015

                ddlPkgCategory1.Attributes.Add("onchange", "javascript:ValidateRoomType();");
                ddlPkgCategory2.Attributes.Add("onchange", "javascript:ValidateRoomType();");

                //TxtPackage1.Attributes.Add("onchange", "javascript:SetContextKey('click');");
                //TxtPackage2.Attributes.Add("onchange", "javascript:SetContextKey('click');");
                //TxtPackage3.Attributes.Add("onchange", "javascript:SetContextKey('click');");
                //TxtPackage4.Attributes.Add("onchange", "javascript:SetContextKey('click');");
                CityTB.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");


                string userrole = Convert.ToString(Session["userRole"]);
                if (userrole.Equals("PayerCoordinator"))
                {
                    BtnSubmit.Visible = false;
                    Reset1.Visible = false;
                }

                TextBox[] txtPackage = new TextBox[] { TxtPackage, TxtPackage1, TxtPackage2, TxtPackage3, TxtPackage4, TxtPackage6, TxtPackage7, TxtPackage8, TxtPackage9, TxtPackage10 };
                DropDownList[] ddlpackgeRate = new DropDownList[] { DdlPackageRate, DdlPackageRat1, DdlPackageRat2, DdlPackageRat3, DdlPackageRat4, DdlPackageRat5, DdlPackageRat6, DdlPackageRat8, DdlPackageRat9, DdlPackageRat10 };
                HtmlInputHidden[] txtHidRate = new HtmlInputHidden[] { TxtSelrate, TxtSelrate1, TxtSelrate2, TxtSelrate3, TxtSelrate4, TxtSelrate6, TxtSelrate7, TxtSelrate8, TxtSelrate9, TxtSelrate10 };
                HtmlInputHidden[] txtHidPackage = new HtmlInputHidden[] { TxtHidRebind, TxtHidRebind1, TxtHidRebind2, TxtHidRebind3, TxtHidRebind4, TxtHidRebind6, TxtHidRebind7, TxtHidRebind8, TxtHidRebind9, TxtHidRebind10 };

                for (int i = 0; i < txtPackage.Length; i++)
                {
                    txtPackage[i].Attributes.Add("onfocus", "javascript:SetContextKey('onload');");
                    txtPackage[i].Attributes.Add("onkeyup", "javascript:ValidatePackageAval(" + txtPackage[i].ClientID + "," + txtHidPackage[i].ClientID + ",event);");
                    //txtPackage[i].Attributes.Add("onBlur", "javascript:ValidatePackagename(" + txtPackage[i].ClientID + "," + ddlpackgeRate[i].ClientID + ");");
                    //ddlpackgeRate[i].Attributes.Add("onchange", "javascript:GetSelRate(" + ddlpackgeRate[i].ClientID + "," + txtHidRate[i].ClientID + "," + (i + 1) + ");");
                    txtPackage[i].Attributes.Add("onpaste", "JavaScript:return false;");

                }
                if (!IsPostBack)
                {
                    //previous_package = 0;
                    GetAffiliatedProvider();
                    Specialitynametxt.Value = Convert.ToString(Session["entitycode"]);
                    CBLIllnessReasons.Attributes.Add("onClick", "return CheckBoxListSelect()");
                    BtnSubmit.Attributes.Add("onclick", "return FinalValidation();");
                    TxtMainMemIncome.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtage.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtmobile.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    PostalCodeTB.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txttcost.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    ddlsex.Attributes.Add("Onchange", "javascript:return ShowHideMaternity();");
                    TxtMin.Attributes.Add("OnChange", "javascript:return ValidateMinute();");
                    txtICUStay.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtRoomStay.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtICUStay.Attributes.Add("onpaste", "JavaScript:return false;");
                    txtRoomStay.Attributes.Add("onpaste", "JavaScript:return false;");
                    txtprothers.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");

                    txtTemperature.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");

                    txtBasicPackagerate.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtTotalPackageRate.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtSASTShare.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtBeneficiaryShare.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");

                    txtNoOfCyclePkg1.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtNoOfCyclePkg2.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtNoOfCyclePkg3.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtNoOfCyclePkg4.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtNoOfCyclePkg5.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    //rbtnTreatementType.Attributes.Add("OnClick", "javascript:return ShowHideExpectedDateSurgery();");

                    TextBox[] AspTextCharges = new TextBox[] { TxtDiet };
                    HtmlInputText[] HtmlTextCharges = new HtmlInputText[] { txtrrent, txtdfee, txtdurstay, Txtdutydoctor, Txtnursingcharges, txticucharge, txtmedicine, txticharge, TxtSurgeonCharges, TxtAsstSurgeon, TxtAnesthesia, txtexpen, TxtImplantCharge, TxtConsumables, TxtBedsidecharges, txtothers };
                    for (int i = 0; i < HtmlTextCharges.Length; i++)
                    {
                        HtmlTextCharges[i].Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                        HtmlTextCharges[i].Attributes.Add("onpaste", "javascript:return false;");
                    }
                    for (int i = 0; i < AspTextCharges.Length; i++)
                    {
                        AspTextCharges[i].Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                        AspTextCharges[i].Attributes.Add("onpaste", "javascript:return false;");
                    }
                    ddlTaluk.Items.Insert(0, "Select Taluk");
                    ddlDistrict.Items.Insert(0, "Select District");
                    DdlMembCategory.Items.AddRange(objHelperBAL.GetCaste());
                    ddlMaritalStatus.Items.AddRange(objHelperBAL.GetMaritalStatus());
                    // By Madheshwar(For Treatment Doctor)
                    //ddlDoctQualifiation.Items.AddRange(objHelperBAL.GetEducation());

                    DdlPackageRate.DataBind();
                    DdlRelation.Items.AddRange(objHelperBAL.GetRelation());
                    CBLIllnessReasons.Items.AddRange(objHelperBAL.GetPresentIllnessCause());
                    CBLAnesthesiaType.Items.AddRange(objHelperBAL.GetTypeofAnesthesia());
                    //  fillPayerDistrict();
                    string TPACodeY = DdlProvider.SelectedValue;
                    //fillcategory1(TPACodeY);
                    //fillcategory2(TPACodeY);
                    //fillcategory3(TPACodeY);
                    //fillcategory4(TPACodeY);
                    //fillcategory5(TPACodeY);
                    //fillcategory6(TPACodeY);
                    //fillcategory7(TPACodeY);
                    //fillcategory8(TPACodeY);
                    //fillcategory9(TPACodeY);
                    //fillcategory10(TPACodeY);
                    PreauthLiasonOfficerInfo("");
                    // FillRereralDetails();
                    txtScheme.Value = "CT MRI";
                    hidScheme.Value = "130562";
                    fillCTMRBodyMaster();
                    // By Madheshwar(For Treatment Doctor)
                    //fillTreatingDoctor();
                    if (Request.QueryString["pid"] != null)
                    {
                        string pid = Convert.ToString(Request.QueryString["pid"]);
                        FillPatientDetails(pid);
                    }
                    else if ((Request.QueryString["refno"] != null) && (Request.QueryString["reqtype"] != null))
                    {
                        string refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());//Convert.ToString(Request.QueryString["refno"]);
                        reqtype = Convert.ToString(Request.QueryString["reqtype"]);
                        ViewState["reqtype"] = reqtype;
                        if ((refno.Length > 5) && (refno.Length <= 30))
                        {
                            if (objHelperBAL.CheckBlackList(refno))
                            {
                                MessageLBL.Text = "Invalid Refno !!";
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(reqtype))
                                {
                                    if (reqtype.Equals("rerequest"))
                                    {
                                        if (ObjPreAuthBAL.isPayerCoordinatorInfo(refno)) // Disable the payercoordinatior info
                                        {
                                            DisableLiasonOfficeControl();
                                        }
                                        a_ppnhome.Visible = true;
                                        MessageLBL.Text = "Preauth Re-Request for RefNo: " + refno;
                                        ViewState["refno"] = refno;
                                        BtnSubmit.Text = "Re-Request";
                                        FillReRequestDetails(refno);
                                        //  FillPreauthEarlierRefno(refno);
                                        objHelperBAL = new HelperBAL();
                                        RadioButtonList1.Items.AddRange(objHelperBAL.GetPreauthRequestType());
                                    }
                                }
                            }

                        }
                        else
                        {
                            MessageLBL.Text = "Invalid Refno !!";
                        }
                    }
                    else if ((Request.QueryString["refno"] != null) && (Request.QueryString["DraftStatus"] != null))
                    {
                        string refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());//Convert.ToString(Request.QueryString["refno"]);
                        if (objHelperBAL.CheckBlackList(refno))
                        {
                            MessageLBL.Text = "Invalid Refno !!";
                        }
                        else
                        {
                            string DraftStatus = Convert.ToString(Request.QueryString["DraftStatus"]);
                            if (DraftStatus.Equals("SENT"))
                            {

                                FillReRequestDetails(refno);
                                FillPreauthEarlierRefno(refno);
                                BtnSubmit.Visible = false;
                                Reset1.Visible = false;
                            }
                            else
                            {
                                //   PreauthLiasonOfficerInfo(refno);
                                //  DisableLiasonOfficeControl();
                                //RadioButtonList1.Items.Add("SUBMITTED");
                                //RadioButtonList1.Items.Add("EMERGENCY");
                                hdnDRaft.Value = "1";
                                PreauthLiasonOfficerInfo(refno);
                                DisableLiasonOfficeControl();
                                ViewState["refno"] = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());//Convert.ToString(Request.QueryString["refno"]);
                                RadioButtonList1.Items.AddRange(objHelperBAL.GetPreauthRequestType());
                            }
                        }

                        if (refno.StartsWith("YASH_H") || refno.StartsWith("VAS") || refno.StartsWith("RAB") || refno.StartsWith("RBSK") || refno.StartsWith("SER"))
                            if (refno.StartsWith("YASH_H") || refno.StartsWith("VAS") || refno.StartsWith("RAB") || refno.StartsWith("SER"))

                            {
                                BtnSubmit.Visible = false;
                                // btnedit.Visible = false;
                            }
                    }
                    else
                    {
                        //RadioButtonList1.Items.Add("SUBMITTED");
                        //RadioButtonList1.Items.Add("EMERGENCY");
                        RadioButtonList1.Items.AddRange(objHelperBAL.GetPreauthRequestType());

                        if (Request.QueryString["TPACodeY"] != null)
                        {
                            TPACodeY = Convert.ToString(Request.QueryString["TPACodeY"]);
                            CustomizeLabelHeader(TPACodeY);
                            CustomizeLabelText(TPACodeY);
                        }
                    }

                    //if (hidScheme.Value.ToString() != "130543" || hidScheme.Value.Contains("Yashaswini") || hidScheme.Value.ToString() != "130555")
                    //{
                    //    objHelperBAL = new HelperBAL();
                    //    bool isUserGroupWorkFlow = false;
                    //    isUserGroupWorkFlow = objEnablePayerValidatorRoleBAL.isUserGroupWorkFlowEnable(Convert.ToString(ViewState["TPACODE"]));
                    //    if (isUserGroupWorkFlow)
                    //    {
                    //        if (!objHelperBAL.IsWorkingHoursEnabled(Convert.ToString(ViewState["TPACODE"])))
                    //        {
                    //            BtnSubmit.Visible = false;
                    //        }
                    //    }
                    //}


                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!" + "There seems to be Exception..Please contact IT team  ";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            objHelperBAL = null;
        }
    }

    private void FillScheme()
    {
        try
        {
            string hospcode = Convert.ToString(Session["entitycode"]);
            string payercode = DdlProvider.SelectedItem.Value;

            // objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();

            DataTable dtScheme = new DataTable();
            //dtScheme = objHospitalEmpanelmentBAL.GetPayerProvideAffScheme(hospcode, payercode);
            dtScheme = GetPayerProvideAffScheme_payercordinator(hospcode, payercode);
            if (dtScheme.Rows.Count > 0)
            {
                foreach (DataRow row in dtScheme.Rows)
                {

                    if (row["SCHEMEID"].ToString() == "130562")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This hospital is not empanelled with KASS !!');", true);
                        return;
                    }
                    else
                    {

                    }
                }
            }

            //if (ddlScheme.Items.FindByText("KASS") == null)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This hospital is not empanelled with KASS !!');", true);
            //    ddlScheme.Items.Insert(0, "");

            //    ddlScheme.Enabled = false;
            //    return;
            //}


        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
    public DataTable GetPayerProvideAffScheme_payercordinator(string hospcode, string tpacode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            //            string Qry = @"Select  EP.SCHEMENAME HEALTHSCHEME, EP.SCHEMEID  From HOSP_EMPANEL_VIRTUAL_ENTITY_CODE EVE 
            //                                Inner Join HOSP_EMPANEL_PROVIDERSCHEME EP On EP.refno= EVE.refno
            //                                Inner Join HOSPITAL_EMPANELMENT_DATA ED On ED.refno= EVE.refno
            //                            WHERE EVE.VIRTUAL_ENTITY_CODE = ? And ED.PAYER_CODE= ? And EP.IsActive=1
            //                            UNION 
            //                            Select PH.HEALTHSCHEME , PAYER_SCHEME SCHEMEID From HOSPITAL_EMPANELMENT_DATA ED
            //                            INNER JOIN Payer_HealthScheme PH ON ED.PAYER_SCHEME= PH.SCHEMEID 
            //                                AND PH.ENTITYCODE = ED.PAYER_CODE 
            //                            INNER JOIN HOSP_EMPANEL_VIRTUAL_ENTITY_CODE EVE ON ED.refno= EVE.refno
            //                            WHERE EVE.VIRTUAL_ENTITY_CODE = ? And ED.PAYER_CODE= ?  ";

            //string Qry = @"Select  EP.SCHEMENAME HEALTHSCHEME, EP.SCHEMEID, max(ED.HID)HID  From HOSP_EMPANEL_VIRTUAL_ENTITY_CODE EVE 
            //                    Inner Join HOSP_EMPANEL_PROVIDERSCHEME EP On EP.refno= EVE.refno
            //                    Inner Join HOSPITAL_EMPANELMENT_DATA ED On ED.refno= EVE.refno
            //                WHERE EVE.VIRTUAL_ENTITY_CODE = ? And ED.PAYER_CODE= ?  And EP.IsActive=1 and EP.SCHEMEID not in (select schemeid from exclude_schemeid)
            //                group By EP.SCHEMENAME, EP.SCHEMEID ";

            string Qry = @"Select  EP.SCHEMENAME HEALTHSCHEME, EP.SCHEMEID, max(ED.HID)HID  From HOSP_EMPANEL_VIRTUAL_ENTITY_CODE EVE 
                            Inner Join HOSPITAL_EMPANELMENT_DATA ED On ED.refno= EVE.refno
                            Inner Join HOSP_EMPANEL_PROVIDERSCHEME EP On EP.refno= ED.refno and ep.hid=ed.hid
                            WHERE EVE.VIRTUAL_ENTITY_CODE = ? And ED.PAYER_CODE= ?  
                            And EP.IsActive=1 
                            and EP.SCHEMEID not in (select schemeid from exclude_schemeid)
                            group By EP.SCHEMENAME, EP.SCHEMEID 
                            ";

            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@hospcode1", hospcode);
            cmd.Parameters.AddWithValue("@tpacode1", tpacode);
            //cmd.Parameters.AddWithValue("@hospcode2", hospcode);
            //cmd.Parameters.AddWithValue("@tpacode2", tpacode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
        }

        return dt;
    }
    protected void View_PackageRate_Click(object sender, EventArgs e)
    {
        try
        {
            string payercode = Convert.ToString(Session["entitycode"]);
            string providercode = DdlProvider.SelectedValue;
            string providername = DdlProvider.SelectedItem.Text;
            string schemeid = hidScheme.Value.ToString();
            if (Check_PackageRateAvailable(payercode, providercode, schemeid))
            {
                // Response.Write("<script language=\"JavaScript\">popup_window=window.open(\"TPAViewPackageRate.aspx?Providercode=" + providercode + "&Providername=" + providername + "\",'popup_window','width=1100,height=700,scrollbars=yes,resizable=yes','popup_window.focus()');</script>");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open(\"TPAViewPackageRate.aspx?Providercode=" + providercode + "&Providername=" + providername + "\",'popup_window','width=1100,height=600,scrollbars=yes,resizable=yes','popup_window.focus()');", true);

            }
            else
            {
                //Response.Write("<script language=\"JavaScript\">alert('Package Rate for " + providername + " is Not Available !');</script>");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package Rate for " + providername + " is Not Available !');", true);

            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
    }

    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            objHelperDateUI = new HelperDateUI();

            TextBox[] txtPackage = new TextBox[] { TxtPackage, TxtPackage1, TxtPackage2, TxtPackage3, TxtPackage4, TxtPackage6, TxtPackage7, TxtPackage8, TxtPackage9, TxtPackage10 };
            DropDownList[] ddlpackgeRate = new DropDownList[] { DdlPackageRate, DdlPackageRat1, DdlPackageRat2, DdlPackageRat3, DdlPackageRat4, DdlPackageRat5, DdlPackageRat6, DdlPackageRat8, DdlPackageRat9, DdlPackageRat10 };
            HtmlInputHidden[] txtHidRate = new HtmlInputHidden[] { TxtSelrate, TxtSelrate1, TxtSelrate2, TxtSelrate3, TxtSelrate4, TxtSelrate6, TxtSelrate7, TxtSelrate8, TxtSelrate9, TxtSelrate10 };
            HtmlInputHidden[] txtHidAllRate = new HtmlInputHidden[] { TxtHidRebind, TxtHidRebind1, TxtHidRebind2, TxtHidRebind3, TxtHidRebind4, TxtHidRebind6, TxtHidRebind7, TxtHidRebind8, TxtHidRebind9, TxtHidRebind10 };

            string selrate = "";
            string avalrates = "";
            char[] ch = new char[] { '|' };
            string[] Allrates = new string[] { };
            //for (int pcont = 0; pcont < txtPackage.Length; pcont++)
            //{
            //    ddlpackgeRate[pcont].Items.Clear();
            //    selrate = txtHidRate[pcont].Value.Trim();
            //    avalrates = txtHidAllRate[pcont].Value.Trim();

            //    Allrates = avalrates.Split(ch);
            //    ddlpackgeRate[pcont].Items.Insert(0, "Select");
            //    ddlpackgeRate[pcont].Items[0].Value = "Select";
            //for (int i = 0; i < Allrates.Length; i++)
            //{
            //    ddlpackgeRate[pcont].Items.Insert(i + 1, Allrates[i].Trim());
            //    ddlpackgeRate[pcont].Items[i + 1].Value = Allrates[i].Trim();
            //}
            //if (ddlpackgeRate[pcont].Items.FindByText(selrate) != null)
            //{
            //    ddlpackgeRate[pcont].Items.FindByText(selrate).Selected = true;
            //}
            //}

            if (FinalValidation())
            {
                if ((Request.QueryString["refno"] != null) && (Request.QueryString["reqtype"] != null))
                {
                    if (RadioButtonList1.SelectedItem.Text.Trim().Equals("SUBMITTED"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please refresh or reopen then enter the case details!');", true);
                        return;
                    }
                    UpdateReRequest();
                }
                else
                {
                    int is_claim_processed = 0;
                    DataTable dtcovidrefno = null;
                    string covidrefno = string.Empty;
                    string covidhospname = string.Empty;
                    if (hdn_isCovid.Value == "1")
                    {
                        if (txtCovidRefId.Text != string.Empty)
                        {
                            dtcovidrefno = new DataTable();
                            is_claim_processed = ObjPreAuthBAL.Is_family_claimprocessed(txtCovidRefId.Text);
                            dtcovidrefno = ObjPreAuthBAL.getcovidrefnohospname(txtCovidRefId.Text);
                            if (dtcovidrefno != null)
                            {
                                if (dtcovidrefno.Rows.Count > 0)
                                {
                                    covidrefno = dtcovidrefno.Rows[0]["REFNO"].ToString();
                                    covidhospname = dtcovidrefno.Rows[0]["HOSPNAME"].ToString();
                                }
                            }
                        }
                        else
                        {
                            is_claim_processed = 0;
                        }
                    }
                    else
                    {
                        if (txtScheme.Value.Contains("Hutti Suvarna Arogya Yojane"))
                        {
                            // is_claim_processed = ObjPreAuthBAL.Is_family_claimprocessed(txtUID.Value, hidKGId.Value, Convert.ToString(ViewState["TPACODE"]), txtScheme.Value);
                            is_claim_processed = ObjPreAuthBAL.Is_family_claimprocessed(txtUID.Value, hidKGId.Value, Convert.ToString(ViewState["TPACODE"]), hidScheme.Value);
                        }
                        else if (txtScheme.Value.Contains("Jyothi Sanjeevini"))
                        {
                            //is_claim_processed = ObjPreAuthBAL.Is_family_claimprocessed(txtUID.Value, txtpolno.Value, Convert.ToString(ViewState["TPACODE"]), txtScheme.Value);
                            is_claim_processed = ObjPreAuthBAL.Is_family_claimprocessed(txtUID.Value, txtpolno.Value, Convert.ToString(ViewState["TPACODE"]), hidScheme.Value);
                        }
                        else
                        {
                            //is_claim_processed = ObjPreAuthBAL.Is_family_claimprocessed(txttpaid.Value, txtpolno.Value, Convert.ToString(ViewState["TPACODE"]), txtScheme.Value);
                            is_claim_processed = ObjPreAuthBAL.Is_family_claimprocessed(txttpaid.Value, txtpolno.Value, Convert.ToString(ViewState["TPACODE"]), hidScheme.Value);
                        }
                    }
                    if (is_claim_processed == 0)
                    {
                        // createDraft();
                        UpdateToDataBase();
                    }
                    else
                    {
                        if (hdn_isCovid.Value == "1")
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This case has already been Submitted/processed in " + covidhospname + " Hospital with Ref ID " + covidrefno + " !!');", true);
                        else
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This case has already been Submitted/processed!!');", true);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
    }

    protected void DdlProvider_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            fillZone();
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
    }

    private void postPreAuth(string nextRefNo, string TPACode, string hospName, string Userid, string requestDT, string hospCode, decimal ap, string timediff)
    {
        //String progID;
        com.healthsprint.hsint.WebCOM iweb;

        StringWriter writer;
        XmlSerializer ser;
        PreAuth pAuth = new PreAuth();
        try
        {
            pAuth.InstrumentType = "preauth";
            pAuth.REFNO_Var = nextRefNo;

            pAuth.PR_NAME_Var = txtpname.Value.Trim();
            pAuth.PR_SEX_Var = ddlsex.SelectedItem.Text;
            pAuth.PR_CORP_Var = txtcorporate.Text.Trim();

            pAuth.PR_TPA_Var = DdlProvider.SelectedItem.Text;
            pAuth.PR_TPAID_Var = txttpaid.Value.Trim();
            pAuth.PR_MOBILE_Var = txtmobile.Value.Trim();
            pAuth.PR_POLTYPE_Var = txtcardtype.Text.Trim();
            pAuth.PR_POLNO_Var = txtpolno.Value.Trim();
            pAuth.USERID_Var = Userid;
            pAuth.DATETIME_Var = requestDT;

            string address = txtaddr.Value.Trim();
            if (address.Length > 75)
            {
                address = address.Substring(0, 75);
            }
            string pdiag1 = txtpdiagnosis1.Text.Trim();
            if (pdiag1.Length > 200)
            {
                pdiag1 = pdiag1.Substring(0, 200);
            }
            string pdiag2 = txtpdiagnosis2.Text.Trim();
            if (pdiag2.Length > 200)
            {
                pdiag2 = pdiag2.Substring(0, 200);
            }
            string casesheet = txtcasheet.Value.Trim();
            if (casesheet.Length > 1000)
            {
                casesheet = casesheet.Substring(0, 1000);
            }
            string causeinjury = txtinjuri.Value.Trim();
            if (causeinjury.Length > 150)
            {
                causeinjury = causeinjury.Substring(0, 150);
            }

            pAuth.PR_ADD_Var = address;
            pAuth.PR_MAILID_Var = txtmail.Value.Trim();
            pAuth.EMPLOYEENAME_Var = txtEmpName.Value.Trim();
            pAuth.PR_CORPID_Var = txtEmpID.Value.Trim(); //Newly Added
            string inscompcode = "";
            if (DdlInsComp.SelectedIndex > 0)
            {
                inscompcode = DdlInsComp.SelectedValue;
            }
            pAuth.INSCOMPANY_Var = inscompcode; //Newly Added

            string packagename = "";
            string packagerate = "";
            if (TxtPackage.Text.Trim().Length > 3)
            {
                if (TxtSelrate.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage.Text.Trim();
                    packagerate = TxtSelrate.Value.Trim();
                }
            }
            pAuth.PACKAGENAME_Var = packagename; //Newly Added
            pAuth.PACKAGERATE_Var = packagerate; //Newly Added

            pAuth.IMPLANTNAME_Var = TxtImplantName.Text.Trim(); //Newly Added
            pAuth.TOKEN_VAL_Var = ""; //For CGHS 

            string relation = "";
            if (DdlRelation.SelectedIndex > 0)
            {
                relation = DdlRelation.SelectedItem.Value;
            }
            pAuth.RELATION_Var = relation;
            pAuth.TPACODE_Var = TPACode;
            pAuth.PR_AGE_Var = txtage.Value.Trim() + " " + DDlage.SelectedItem.Text;
            pAuth.CITY_Var = CityTB.Text.Trim();
            pAuth.COUNTRY_Var = CountryTB.Text.Trim();
            pAuth.POSTCODE_Var = PostalCodeTB.Text.Trim();
            pAuth.TPAZONE_Var = DDLtpaZone.SelectedItem.Text;

            pAuth.IP_OPNO_Var = TXTIPNum.Value.Trim();
            pAuth.ADAILMENT_Var = txtailment.Value.Trim();
            pAuth.DURADALIMENT_Var = txtdofpail.Value.Trim();
            pAuth.EARHISOFAILMENT_Var = txtehistory.Value.Trim();
            pAuth.RELAVENTCLINFIND_Var = txtcfinding.Value.Trim();

            string tempval = "";
            char[] ch = new char[] { '-' };
            tempval = rbPredis.SelectedValue + "-" + TxtComplication.Text.Trim();
            pAuth.ANYPREDIS_Var = tempval.Trim(ch);
            pAuth.PDIAGNOSIS1_Var = pdiag1;
            pAuth.ICD1_Var = TxtICD1.Text.Trim();
            pAuth.PDIAGNOSIS2_Var = pdiag2;
            pAuth.ICD2_Var = TxtICD2.Text.Trim();

            pAuth.INVESTIGATION_Var = txtinvest.Value.Trim();
            pAuth.CPTCODE1_Var = TxtCPT1.Text.Trim();
            pAuth.INTENSIVECARE_Var = txtintensive.Value.Trim();
            pAuth.CPTCODE2_Var = TxtCPT2.Text.Trim();
            pAuth.MEDICALMANGEMENT_Var = txtmedical.Value.Trim();
            pAuth.CPTCODE3_Var = TxtCPT3.Text.Trim();
            pAuth.SURGICALMANAGEMENT_Var = txtsmanage.Value.Trim();
            pAuth.CPTCODE4_Var = TxtCPT4.Text.Trim();
            pAuth.PROPOSEDOTHERS_Var = "0";// txtprothers.Value.Trim();
            pAuth.CPTCODE5_Var = TxtCPT5.Text.Trim();

            pAuth.BP_Var = txtBP.Text.Trim();
            pAuth.CSV_Var = txtCVS.Text.Trim();
            pAuth.PA_Var = txtPA.Text.Trim();
            pAuth.RS_Var = txtRS.Text.Trim();

            tempval = rbHT.SelectedValue + "-" + txtHT.Text.Trim();
            pAuth.HYPERTENSION_Var = tempval.Trim(ch);
            tempval = rbDiabetic.SelectedValue + "-" + txtDiabetic.Text.Trim();
            pAuth.DIABETICS_Var = tempval.Trim(ch);
            tempval = rbHeart.SelectedValue + "-" + txtHeart.Text.Trim();
            pAuth.HEARTDISEASE_Var = tempval.Trim(ch);
            tempval = rbCOPD.SelectedValue + "-" + txtcopd.Text.Trim();
            pAuth.COPD_Var = tempval.Trim(ch);
            tempval = rbAsthama.SelectedValue + "-" + txtAsthama.Text.Trim();
            pAuth.ASTHMA_Var = tempval.Trim(ch);
            tempval = rbSTD.SelectedValue + "-" + txtstd.Text.Trim();
            pAuth.STD_Var = tempval.Trim(ch);
            tempval = rbDiseases.SelectedValue + "-" + txtDiseases.Text.Trim();
            if (tempval.Length > 100)
            {
                tempval = tempval.Substring(0, 100);
            }
            pAuth.PREOTHERS_Var = tempval.Trim(ch);


            pAuth.CAUSEOFINJURY_Var = causeinjury;
            pAuth.DATEOFINJURY_Var = txtinjurydate.Text.Trim();
            pAuth.FIR_Var = rbDocCer.SelectedValue;

            tempval = rbDrugsIntox.SelectedValue + "-" + txtAlcoholDrug.Text.Trim();
            pAuth.ALCOHOL_DRUGS_Var = tempval.Trim(ch);

            pAuth.G_Var = txtg.Value.Trim();
            pAuth.P_Var = txtp.Value.Trim();
            pAuth.L_Var = txtl.Value.Trim();
            pAuth.A_Var = txta.Value.Trim();
            pAuth.LMP_Var = txtlmp.Value.Trim();
            pAuth.EDD_Var = txtedd.Value.Trim();
            pAuth.EXPECTED_Var = ddlexpected.SelectedItem.Text;


            string roomno = TxtRoomNo.Text.Trim().Replace("|", "");
            string bedno = TxtBedNo.Text.Trim().Replace("|", "");
            //string roomtype = TxtRoomType.Value.Trim().Replace("|", "") + "|" + roomno + "|" + bedno;
            string roomtype = ddlRoomType.SelectedItem.Text.Trim().Replace("|", "") + "|" + roomno + "|" + bedno;
            if (roomtype.Length > 50)
            {
                roomtype = roomtype.Substring(0, 50);
            }
            string addate = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
            pAuth.ADATE_Var = addate;  // append Hour:Minute:Second with date
            pAuth.DDATE_Var = txtToDate.Value.Trim();
            pAuth.DURSTAY_Var = txtdurstay.Value.Trim();
            pAuth.ROOMTYPE_Var = roomtype;
            pAuth.ROOMRENT_Var = txtrrent.Value.Trim();
            pAuth.MEDICINE_Var = txtmedicine.Value.Trim();
            pAuth.SEREXPENCIES_Var = txtexpen.Value.Trim();
            pAuth.TREATDOCTOR_Var = TxtDocName.Text.Trim();
            pAuth.DOCPHNNO_Var = txtdphone.Value.Trim();

            pAuth.HOSPREQUEST_Var = RadioButtonList1.SelectedValue;

            pAuth.DOCFEES_Var = txtdfee.Value.Trim();
            pAuth.INVCHARGES_Var = txticharge.Value.Trim();
            pAuth.OTHERS_Var = txtothers.Value.Trim();
            pAuth.TREATMENTCOST_Var = txttcost.Value.Trim();

            pAuth.TCINWORDS_Var = HidCostWords.Value.Trim();
            pAuth.HOSPNAME_Var = hospName;
            pAuth.CASESHEET_Var = casesheet;
            pAuth.PATIENTID_Var = txtregno.Value.Trim();
            pAuth.HOSPCLAIMREQ_Var = "UNSUBMITTED";
            pAuth.HIST_TABLE_SIZE_Var = "1";

            string[] filename = (string[])ViewState["Files"];

            pAuth.FILE1_Var = filename[0];
            pAuth.FILE2_Var = filename[1];
            pAuth.FILE3_Var = filename[2];
            pAuth.FILE4_Var = filename[3];

            //new add field for mediassist integration

            pAuth.FILE5_Var = "";
            pAuth.FILE6_Var = "";
            pAuth.FILE7_Var = "";
            pAuth.FILE8_Var = "";
            pAuth.FILE9_Var = "";
            pAuth.FILE10_Var = "";
            pAuth.FILE11_Var = "";
            pAuth.FILE12_Var = "";
            pAuth.FILE13_Var = "";
            pAuth.FILE14_Var = "";
            pAuth.FILE15_Var = "";
            pAuth.FILE16_Var = "";
            pAuth.FILE17_Var = "";
            pAuth.FILE18_Var = "";
            pAuth.FILE19_Var = "";
            pAuth.FILE20_Var = "";


            pAuth.REMARKS1_Var = txtremark1.Text.Trim();
            pAuth.REMARKS2_Var = txtremark2.Text.Trim();
            pAuth.REMARKS3_Var = txtremark3.Text.Trim();
            pAuth.REMARKS4_Var = txtremark4.Text.Trim();

            //new add field for mediassist integration

            pAuth.REMARKS5_Var = "";
            pAuth.REMARKS6_Var = "";
            pAuth.REMARKS7_Var = "";
            pAuth.REMARKS8_Var = "";
            pAuth.REMARKS9_Var = "";
            pAuth.REMARKS10_Var = "";
            pAuth.REMARKS11_Var = "";
            pAuth.REMARKS12_Var = "";
            pAuth.REMARKS13_Var = "";
            pAuth.REMARKS14_Var = "";
            pAuth.REMARKS15_Var = "";
            pAuth.REMARKS16_Var = "";
            pAuth.REMARKS17_Var = "";
            pAuth.REMARKS18_Var = "";
            pAuth.REMARKS19_Var = "";
            pAuth.REMARKS20_Var = "";

            pAuth.AMOUNT_Var = "0";
            pAuth.ADVISEDBY_var = "0";

            pAuth.PREAUTHSTATUS_Var = RadioButtonList1.SelectedValue;  //at hospital       
            pAuth.TPARESPONSE_Var = null;                              //at hospital
            pAuth.APPAMOUNT_Var = 0.00;                                //at hospital
            pAuth.APPAMOUNTWORDS_Var = "";                             //at hospital      
            pAuth.TOTALAPPAMOUNT_Var = 0.00;                           //at hospital
            pAuth.HOSPCODE_Var = hospCode;
            pAuth.TIMEDIFF_Var = timediff;


            writer = new StringWriter();
            ser = new XmlSerializer(pAuth.GetType());
            ser.Serialize(writer, pAuth);

            iweb = new com.healthsprint.hsint.WebCOM();
            iweb.postPreAuth(TPACode, writer.ToString());

        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
    }

    private void postPreAuth_ReRequest(string requestDT, string timediff, string pay, string fir, string drug)
    {
        PreAuth pAuth = null;
        try
        {
            String progID;
            com.healthsprint.hsint.WebCOM iweb;
            StringWriter writer;
            XmlSerializer ser;
            string Userid = Session["userid"].ToString();
            string[] fnArr;

            if (ViewState["fileArray"] != null)
            {
                fnArr = (string[])ViewState["fileArray"];
            }
            else
            {
                fnArr = new string[20];
                for (int i = 0; i < 20; i++)
                {
                    fnArr[i] = "";
                }
            }

            pAuth = new PreAuth();
            string refNo = Convert.ToString(Request.QueryString["refno"]).Trim();
            string TPACode = DdlProvider.SelectedValue;
            pAuth.InstrumentType = "REREQUEST";

            pAuth.REFNO_Var = refNo;
            pAuth.PR_NAME_Var = txtpname.Value.Trim();
            pAuth.PR_AGE_Var = txtage.Value.Trim() + " " + DDlage.SelectedItem.Text;
            // pAuth.PR_SEX_Var = Convert.ToString(SexTB.Text);
            pAuth.TPAZONE_Var = DDLtpaZone.SelectedItem.Text;
            pAuth.PR_SEX_Var = Convert.ToString(ddlsex.SelectedItem.Text);
            pAuth.PR_CORP_Var = Convert.ToString(txtcorporate.Text.Trim());
            pAuth.PR_CORPID_Var = txtEmpID.Value.Trim();
            pAuth.PR_TPA_Var = Convert.ToString(DdlProvider.SelectedItem);
            pAuth.PR_TPAID_Var = txttpaid.Value.Trim();
            pAuth.PR_MOBILE_Var = txtmobile.Value.Trim();
            pAuth.PR_POLTYPE_Var = Convert.ToString(txtcardtype.Text.Trim());
            pAuth.PR_POLNO_Var = txtpolno.Value.Trim();
            pAuth.USERID_Var = Userid;
            pAuth.DATETIME_Var = requestDT;
            pAuth.PR_ADD_Var = txtaddr.Value.Trim();
            pAuth.PR_MAILID_Var = txtmail.Value.Trim();
            pAuth.EMPLOYEENAME_Var = txtEmpName.Value.Trim();
            string relation = "";
            if (DdlRelation.SelectedIndex > 0)
            {
                relation = DdlRelation.SelectedItem.Value;
            }
            pAuth.RELATION_Var = relation;
            pAuth.TPACODE_Var = TPACode;

            pAuth.PR_CORPID_Var = txtEmpID.Value.Trim(); //Newly Added
            string inscompcode = "";
            if (DdlInsComp.SelectedIndex > 0)
            {
                inscompcode = DdlInsComp.SelectedValue;
            }
            pAuth.INSCOMPANY_Var = inscompcode; //Newly Added
            pAuth.PACKAGENAME_Var = TxtPackage1.Text.Trim(); //Newly Added
            pAuth.PACKAGERATE_Var = TxtSelrate1.Value.Trim(); //Newly Added
            pAuth.IMPLANTNAME_Var = TxtImplantName.Text.Trim(); //Newly Added
            pAuth.TOKEN_VAL_Var = ""; //For CGHS
            pAuth.HOSPCODE_Var = Convert.ToString(Session["entitycode"]);
            pAuth.HOSPNAME_Var = Convert.ToString(Session["entityname"]);
            pAuth.IP_OPNO_Var = TXTIPNum.Value.Trim();
            pAuth.ADAILMENT_Var = txtailment.Value.Trim();
            pAuth.DURADALIMENT_Var = txtdofpail.Value.Trim();
            pAuth.EARHISOFAILMENT_Var = txtehistory.Value.Trim();
            pAuth.RELAVENTCLINFIND_Var = txtcfinding.Value.Trim();
            pAuth.ANYPREDIS_Var = pay.ToString();
            pAuth.PDIAGNOSIS1_Var = Convert.ToString(txtpdiagnosis1.Text.Trim());
            pAuth.ICD1_Var = Convert.ToString(TxtICD1.Text.Trim());
            pAuth.PDIAGNOSIS2_Var = Convert.ToString(txtpdiagnosis2.Text.Trim());
            pAuth.ICD2_Var = Convert.ToString(TxtICD2.Text.Trim());
            pAuth.PDIAGNOSIS3_Var = "";
            pAuth.ICD3_Var = "";
            pAuth.PDIAGNOSIS4_Var = "";
            pAuth.ICD4_Var = "";
            pAuth.PDIAGNOSIS5_Var = "";
            pAuth.ICD5_Var = "";
            pAuth.INVESTIGATION_Var = txtinvest.Value.Trim();

            pAuth.CPTCODE1_Var = Convert.ToString(TxtCPT1.Text.Trim());
            pAuth.INTENSIVECARE_Var = txtintensive.Value;
            pAuth.CPTCODE2_Var = Convert.ToString(TxtCPT2.Text.Trim());
            pAuth.MEDICALMANGEMENT_Var = Convert.ToString(txtmedical.Value.Trim());
            pAuth.CPTCODE3_Var = Convert.ToString(TxtCPT3.Text.Trim());
            pAuth.SURGICALMANAGEMENT_Var = txtsmanage.Value;
            pAuth.CPTCODE4_Var = Convert.ToString(TxtCPT4.Text.Trim());
            pAuth.PROPOSEDOTHERS_Var = "0";// txtprothers.Value;
            pAuth.CPTCODE5_Var = Convert.ToString(TxtCPT5.Text.Trim());
            pAuth.BP_Var = txtBP.Text.Trim();
            pAuth.CSV_Var = txtCVS.Text.Trim();
            pAuth.PA_Var = txtPA.Text.Trim();
            pAuth.RS_Var = txtRS.Text.Trim();


            string hyperten = Convert.ToString(rbHT.SelectedValue) + "-" + txtHT.Text.Trim();
            if (hyperten.Length > 200)
            {
                hyperten = hyperten.Substring(0, 200);
            }
            string diabetics = Convert.ToString(rbDiabetic.SelectedValue) + "-" + txtDiabetic.Text.Trim();
            string heart = Convert.ToString(rbHeart.SelectedValue) + "-" + txtHeart.Text.Trim();
            string copd = Convert.ToString(rbCOPD.SelectedValue) + "-" + txtcopd.Text.Trim();
            string asthma = Convert.ToString(rbAsthama.SelectedValue) + "-" + txtAsthama.Text.Trim();
            string std = Convert.ToString(rbSTD.SelectedValue) + "-" + txtstd.Text.Trim();
            string others = Convert.ToString(rbDiseases.SelectedValue) + "-" + txtDiseases.Text.Trim();
            if (others.Length > 100)
            {
                others = others.Substring(0, 100);
            }

            pAuth.HYPERTENSION_Var = hyperten;
            pAuth.DIABETICS_Var = diabetics;
            pAuth.HEARTDISEASE_Var = heart;
            pAuth.COPD_Var = copd;
            pAuth.ASTHMA_Var = asthma;
            pAuth.STD_Var = std;
            pAuth.PREOTHERS_Var = others;


            pAuth.CAUSEOFINJURY_Var = txtinjuri.Value.Trim();
            pAuth.DATEOFINJURY_Var = txtinjurydate.Text.Trim();
            pAuth.FIR_Var = fir.ToString();
            pAuth.ALCOHOL_DRUGS_Var = drug.ToString();
            pAuth.G_Var = txtg.Value.Trim();
            pAuth.P_Var = txtp.Value.Trim();
            pAuth.L_Var = txtl.Value.Trim();
            pAuth.A_Var = txta.Value.Trim();
            pAuth.LMP_Var = txtlmp.Value.Trim();
            pAuth.EDD_Var = txtedd.Value.Trim();
            pAuth.EXPECTED_Var = Convert.ToString(ddlexpected.SelectedItem);
            string addate = "";
            if (txtFromDate.Value.Trim().Length > 5)
            {
                addate = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
            }

            pAuth.ADATE_Var = addate;
            pAuth.DDATE_Var = txtToDate.Value.Trim();
            pAuth.DURSTAY_Var = txtdurstay.Value.Trim();
            //pAuth.ROOMTYPE_Var = TxtRoomType.Value.Trim();
            pAuth.ROOMTYPE_Var = ddlRoomType.SelectedItem.Text.Trim();
            pAuth.ROOMRENT_Var = txtrrent.Value.Trim();
            pAuth.MEDICINE_Var = txtmedicine.Value.Trim();
            pAuth.SEREXPENCIES_Var = txtexpen.Value.Trim();
            pAuth.TREATDOCTOR_Var = TxtDocName.Text.Trim();
            pAuth.DOCPHNNO_Var = txtdphone.Value.Trim();
            pAuth.HOSPREQUEST_Var = Convert.ToString(RadioButtonList1.SelectedItem);
            pAuth.DOCFEES_Var = txtdfee.Value.Trim();
            pAuth.INVCHARGES_Var = txticharge.Value.Trim();
            pAuth.OTHERS_Var = txtothers.Value.Trim();
            pAuth.TREATMENTCOST_Var = txttcost.Value.Trim();
            pAuth.TCINWORDS_Var = HidCostWords.Value.Trim();
            pAuth.CASESHEET_Var = txtcasheet.Value.Trim();
            pAuth.PATIENTID_Var = txtregno.Value.Trim();
            int hsize = Convert.ToInt32(ViewState["historyid"]) + 1;
            pAuth.HIST_TABLE_SIZE_Var = Convert.ToString(hsize);

            pAuth.PREAUTHSTATUS_Var = Convert.ToString(RadioButtonList1.SelectedItem);  //at hospital       
            pAuth.TPARESPONSE_Var = null;
            pAuth.AUTHORIZEDTIME_Var = null;

            pAuth.TIMEDIFF_Var = timediff;

            string updateQuery = "";
            if (ViewState["fileQuery"] != null)
            {
                if (Convert.ToString(ViewState["fileQuery"]).Length > 3)
                {
                    updateQuery = "UPDATE BROWSER SET " + Convert.ToString(ViewState["fileQuery"]) + " WHERE REFNO='" + refNo + "'";
                }
            }
            pAuth.File_Query = updateQuery;

            pAuth.FILE1_Var = fnArr[0];
            pAuth.FILE2_Var = fnArr[1];
            pAuth.FILE3_Var = fnArr[2];
            pAuth.FILE4_Var = fnArr[3];
            pAuth.FILE5_Var = fnArr[4];
            pAuth.FILE6_Var = fnArr[5];
            pAuth.FILE7_Var = fnArr[6];
            pAuth.FILE8_Var = fnArr[7];
            pAuth.FILE9_Var = fnArr[8];
            pAuth.FILE10_Var = fnArr[9];
            pAuth.FILE11_Var = fnArr[10];
            pAuth.FILE12_Var = fnArr[11];
            pAuth.FILE13_Var = fnArr[12];
            pAuth.FILE14_Var = fnArr[13];
            pAuth.FILE15_Var = fnArr[14];
            pAuth.FILE16_Var = fnArr[15];
            pAuth.FILE17_Var = fnArr[16];
            pAuth.FILE18_Var = fnArr[17];
            pAuth.FILE19_Var = fnArr[18];
            pAuth.FILE20_Var = fnArr[19];

            //new add field for mediassist integration
            pAuth.REMARKS1_Var = txtremark1.Text.Trim();
            pAuth.REMARKS2_Var = txtremark2.Text.Trim();
            pAuth.REMARKS3_Var = txtremark3.Text.Trim();
            pAuth.REMARKS4_Var = txtremark4.Text.Trim();
            pAuth.REMARKS5_Var = txtremark5.Text.Trim();
            pAuth.REMARKS6_Var = txtremark6.Text.Trim();
            pAuth.REMARKS7_Var = txtremark7.Text.Trim();
            pAuth.REMARKS8_Var = txtremark8.Text.Trim();
            pAuth.REMARKS9_Var = txtremark9.Text.Trim();
            pAuth.REMARKS10_Var = txtremark10.Text.Trim();
            pAuth.REMARKS11_Var = txtremark11.Text.Trim();
            pAuth.REMARKS12_Var = txtremark12.Text.Trim();
            pAuth.REMARKS13_Var = txtremark13.Text.Trim();
            pAuth.REMARKS14_Var = txtremark14.Text.Trim();
            pAuth.REMARKS15_Var = txtremark15.Text.Trim();
            pAuth.REMARKS16_Var = txtremark16.Text.Trim();
            pAuth.REMARKS17_Var = txtremark17.Text.Trim();
            pAuth.REMARKS18_Var = txtremark18.Text.Trim();
            pAuth.REMARKS19_Var = txtremark19.Text.Trim();
            pAuth.REMARKS20_Var = txtremark20.Text.Trim();

            pAuth.AMOUNT_Var = Convert.ToString(ViewState["Totalappamnt"]);
            pAuth.ADVISEDBY_var = Convert.ToString(ViewState["Treatcost"]);

            writer = new StringWriter();
            ser = new XmlSerializer(pAuth.GetType());
            ser.Serialize(writer, pAuth);

            iweb = new com.healthsprint.hsint.WebCOM();
            iweb.postPreAuth(TPACode, writer.ToString());

        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            pAuth = null;
        }
    }

    protected void lbFile1_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = lbFile1.Text.Trim();
            Download_Click(filename);
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!" + "There seems to be Exception..Please contact IT team  ";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
    }

    protected void lbFile2_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = lbFile2.Text.Trim();
            Download_Click(filename);
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!" + "There seems to be Exception..Please contact IT team  ";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
    }

    protected void btnRelRefAdd_Click(object sender, EventArgs e)
    {
        if (validateRelatedPreauthRenNo())
        {
            DataTable dtRelRfno = new DataTable();

            dtRelRfno = (DataTable)ViewState["TBL_REL_REFNO"];
            if (dtRelRfno == null)
            {
                dtRelRfno = new DataTable();
                dtRelRfno.Columns.Add("REFNO");
                dtRelRfno.Columns.Add("REL_REFNO");
            }

            string strValue = txtRelatedRefNo.Text.Trim();
            string expression = "REL_REFNO='" + strValue + "'";
            DataRow[] drAvail = dtRelRfno.Select(expression);
            if (drAvail.Length == 0)
            {
                DataRow dRow = dtRelRfno.NewRow();
                dRow["REFNO"] = LBLRefId.Text;
                dRow["REL_REFNO"] = txtRelatedRefNo.Text;

                dtRelRfno.Rows.Add(dRow);
                ViewState["TBL_REL_REFNO"] = dtRelRfno;

                GV_RelRefNo.DataSource = dtRelRfno;
                GV_RelRefNo.DataBind();
                GV_RelRefNo.Visible = true;

            }
            else
            {
                txtRelatedRefNo.Text = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Related Preauth Ref. No: " + txtRelatedRefNo.Text + " is Existed !!');", true);
                txtRelatedRefNo.Focus();
            }
        }
        txtRelatedRefNo.Text = "";
    }

    protected void GV_RelRefNo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        DataTable dtRelRfno = new DataTable();
        string command = e.CommandName.ToString();
        int index = Convert.ToInt32(e.CommandArgument);
        if (command.Equals("Delete"))
        {
            dtRelRfno = (DataTable)ViewState["TBL_REL_REFNO"];
            if (dtRelRfno != null)
            {
                if (dtRelRfno.Rows.Count > 0)
                {
                    dtRelRfno.Rows.RemoveAt(index);
                }
                ViewState["TBL_REL_REFNO"] = dtRelRfno;

                GV_RelRefNo.DataSource = dtRelRfno;
                GV_RelRefNo.DataBind();
                txtRelatedRefNo.Text = "";
            }

        }
    }

    protected void GV_RelRefNo_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lnkBtn = (LinkButton)e.Row.Cells[2].Controls[0];
                lnkBtn.Attributes.Add("onclick", "javascript:return ConfirmSave();");
            }
        }
    }

    protected void GV_RelRefNo_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }
    protected void BindPackageRate(int ControlId, string category, string packagename)
    {
        objPackageBAL = new PackageBAL();
        string refno = LBLRefId.Text;
        string roomType = ddlRoomType.SelectedItem.Text;
        DataTable dt = objPackageBAL.UpdateRABFiledsEdit(refno, ControlId, roomType, category, packagename);
        if (ControlId == 1)
        {
            DdlPackageRate.Items.Clear();
            DdlPackageRate.Items.Add(dt.Rows[0]["PackageRate"].ToString());
            DdlPackageRate.Items.Insert(0, "Select");
        }
        else if (ControlId == 2)
        {
            DdlPackageRat1.Items.Clear();
            DdlPackageRat1.Items.Add(dt.Rows[0]["PackageRate"].ToString());
            DdlPackageRat1.Items.Insert(0, "Select");
        }
        else if (ControlId == 3)
        {
            DdlPackageRat2.Items.Clear();
            DdlPackageRat2.Items.Add(dt.Rows[0]["PackageRate"].ToString());
            DdlPackageRat2.Items.Insert(0, "Select");
        }
        else if (ControlId == 4)
        {
            DdlPackageRat3.Items.Clear();
            DdlPackageRat3.Items.Add(dt.Rows[0]["PackageRate"].ToString());
            DdlPackageRat3.Items.Insert(0, "Select");
        }
        else if (ControlId == 5)
        {
            DdlPackageRat4.Items.Clear();
            DdlPackageRat4.Items.Add(dt.Rows[0]["PackageRate"].ToString());
            DdlPackageRat4.Items.Insert(0, "Select");
        }
        else if (ControlId == 6)
        {
            DdlPackageRat5.Items.Clear();
            DdlPackageRat5.Items.Add(dt.Rows[0]["PackageRate"].ToString());
            DdlPackageRat5.Items.Insert(0, "Select");
        }
        else if (ControlId == 7)
        {
            DdlPackageRat6.Items.Clear();
            DdlPackageRat6.Items.Add(dt.Rows[0]["PackageRate"].ToString());
            DdlPackageRat6.Items.Insert(0, "Select");
        }
        else if (ControlId == 8)
        {
            DdlPackageRat8.Items.Clear();
            DdlPackageRat8.Items.Add(dt.Rows[0]["PackageRate"].ToString());
            DdlPackageRat8.Items.Insert(0, "Select");
        }
        else if (ControlId == 9)
        {
            DdlPackageRat9.Items.Clear();
            DdlPackageRat9.Items.Add(dt.Rows[0]["PackageRate"].ToString());
            DdlPackageRat9.Items.Insert(0, "Select");
        }
        else if (ControlId == 10)
        {
            DdlPackageRat10.Items.Clear();
            DdlPackageRat10.Items.Add(dt.Rows[0]["PackageRate"].ToString());
            DdlPackageRat10.Items.Insert(0, "Select");
        }
        UpdatePanel36.Update();
    }

    protected void CalculateValues()
    {
        DropDownList[] ddlpackgeRate = new DropDownList[] { DdlPackageRate, DdlPackageRat1, DdlPackageRat2, DdlPackageRat3, DdlPackageRat4, DdlPackageRat5, DdlPackageRat6, DdlPackageRat8, DdlPackageRat9, DdlPackageRat10 };
        TextBox[] txtNoOfCycle = new TextBox[] { txtNoOfCyclePkg1, txtNoOfCyclePkg2, txtNoOfCyclePkg3, txtNoOfCyclePkg4, txtNoOfCyclePkg5, txtNoOfCyclePkg6, txtNoOfCyclePkg7, txtNoOfCyclePkg8, txtNoOfCyclePkg9, txtNoOfCyclePkg10 };
        int i = 0;
        decimal TotalPackageRate = 0;
        decimal TotalBasicPackagerate = 0;
        decimal TotalSastshare = 0;
        decimal TotalBeneficiaryShare = 0;
        decimal TotalCost = 0;
        bool NewlyAdded = false;
        foreach (DropDownList ddlRate in ddlpackgeRate)
        {

            if (ddlRate.Enabled && ddlRate.SelectedIndex > 0 && !string.IsNullOrEmpty(txtNoOfCycle[i].Text))
            {
                NewlyAdded = true;
                decimal PackageRate = Convert.ToDecimal(ddlRate.SelectedValue);
                decimal NoOfCycle = Convert.ToDecimal(txtNoOfCycle[i].Text);
                PackageRate = PackageRate * NoOfCycle;
                TotalBasicPackagerate += PackageRate;
                TotalSastshare += PackageRate;
                TotalBeneficiaryShare += 0;
                TotalCost += PackageRate;
                TotalPackageRate += PackageRate;
            }
            else if (!ddlRate.Enabled && !string.IsNullOrEmpty(txtNoOfCycle[i].Text))
            {
                decimal PackageRate = Convert.ToDecimal(ddlRate.SelectedValue);
                decimal NoOfCycle = Convert.ToDecimal(txtNoOfCycle[i].Text);
                PackageRate = PackageRate * NoOfCycle;
                TotalPackageRate += PackageRate;
            }
            i++;
        }
        if (NewlyAdded)
        {
            txtTotalPackageRate.Value = TotalPackageRate.ToString();
            txtBasicPackagerate.Value = TotalBasicPackagerate.ToString();
            txtSASTShare.Value = TotalSastshare.ToString();
            txtBeneficiaryShare.Value = TotalBeneficiaryShare.ToString();
            txttcost.Value = TotalCost.ToString();
        }
        else
        {
            txtTotalPackageRate.Value = TotalPackageRate.ToString();
            txtBasicPackagerate.Value = TotalPackageRate.ToString();
            txtSASTShare.Value = TotalPackageRate.ToString();
            txtBeneficiaryShare.Value = TotalBeneficiaryShare.ToString();
            txttcost.Value = "0";
        }
        UpdatePanel30.Update();
    }

    protected void TxtPackage_TextChanged(object sender, EventArgs e)
    {
        try
        {

            fillpackage1grid();

            //if ((Request.QueryString["refno"] != null) && (Request.QueryString["reqtype"] != null))
            //{
            //if (TxtPackage.Text.Trim().Length > 2)
            {
                //if (hdn_isCovid.Value == "1" && hdn_DraftStatus.Value == "UNSENT")
                //{
                //    txtNoOfCyclePkg1.Enabled = false;
                //}
                //else
                //{
                //    txtNoOfCyclePkg1.Enabled = true;
                //}
                int NoOfCycle = (txtNoOfCyclePkg1.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg1.Text));
                if (hdn_isCovid.Value == "1")
                {
                    BindPackageRate(1, ddlPkgCategory1.SelectedItem.Text, TxtPackage.Text);
                    CalculateValues();
                }
                else
                {
                    UpdateRABFiledsEdit(1, ddlPkgCategory1.SelectedItem.Text, TxtPackage.Text, NoOfCycle);

                }
                // ViewState["DdlPackageRate"] = 0;
            }
            //}

        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
    }


    protected void TxtPackage1_TextChanged(object sender, EventArgs e)
    {
        try
        {
            fillpackage2grid();

            //if ((Request.QueryString["refno"] != null) && (Request.QueryString["reqtype"] != null))
            //{
            //if (TxtPackage1.Text.Trim().Length > 2)
            {
                //txtNoOfCyclePkg2.Enabled = true;
                int NoOfCycle = (txtNoOfCyclePkg2.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg2.Text));
                if (hdn_isCovid.Value == "1")
                {
                    BindPackageRate(2, ddlPkgCategory2.SelectedItem.Text, TxtPackage1.Text);
                    CalculateValues();
                }
                else
                {
                    UpdateRABFiledsEdit(2, ddlPkgCategory2.SelectedItem.Text, TxtPackage1.Text, NoOfCycle);
                }
                ViewState["DdlPackageRate1"] = 0;
            }
            //}
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
    }

    protected void TxtPackage2_TextChanged(object sender, EventArgs e)
    {
        try
        {
            fillpackage3grid();

            //if ((Request.QueryString["refno"] != null) && (Request.QueryString["reqtype"] != null))
            //{
            //if (TxtPackage2.Text.Trim().Length > 2)
            {
                //txtNoOfCyclePkg3.Enabled = true;
                int NoOfCycle = (txtNoOfCyclePkg3.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg3.Text));
                if (hdn_isCovid.Value == "1")
                {
                    BindPackageRate(3, ddlPkgCategory3.SelectedItem.Text, TxtPackage2.Text);
                    CalculateValues();
                }
                else
                {
                    UpdateRABFiledsEdit(3, ddlPkgCategory3.SelectedItem.Text, TxtPackage2.Text, NoOfCycle);
                }
                ViewState["DdlPackageRate2"] = 0;
            }
            //}
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
    }

    protected void TxtPackage3_TextChanged(object sender, EventArgs e)
    {
        try
        {
            fillpackage4grid();

            //if ((Request.QueryString["refno"] != null) && (Request.QueryString["reqtype"] != null))
            //{
            //if (TxtPackage3.Text.Trim().Length > 2)
            {
                txtNoOfCyclePkg4.Enabled = true;
                int NoOfCycle = (txtNoOfCyclePkg4.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg4.Text));
                if (hdn_isCovid.Value == "1")
                {
                    BindPackageRate(4, ddlPkgCategory4.SelectedItem.Text, TxtPackage3.Text);
                    CalculateValues();
                }
                else
                {
                    UpdateRABFiledsEdit(4, ddlPkgCategory4.SelectedItem.Text, TxtPackage3.Text, NoOfCycle);
                }
                ViewState["DdlPackageRate3"] = 0;
            }
            //}
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
    }

    protected void TxtPackage4_TextChanged(object sender, EventArgs e)
    {
        try
        {
            fillpackage5grid();

            //if ((Request.QueryString["refno"] != null) && (Request.QueryString["reqtype"] != null))
            //{
            //if (TxtPackage4.Text.Trim().Length > 2)
            {
                txtNoOfCyclePkg5.Enabled = true;
                int NoOfCycle = (txtNoOfCyclePkg5.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg5.Text));
                if (hdn_isCovid.Value == "1")
                {
                    BindPackageRate(5, ddlPkgCategory5.SelectedItem.Text, TxtPackage4.Text);
                    CalculateValues();
                }
                else
                {
                    UpdateRABFiledsEdit_add(5, ddlPkgCategory5.SelectedItem.Text, TxtPackage4.Text, NoOfCycle);
                }
                ViewState["DdlPackageRate4"] = 0;
            }
            //}
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
    }
    // By Madheshwar(For Treatment Doctor)

    protected void ddlPkgCategory1_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = Convert.ToString(ddlPkgCategory1.SelectedItem.Value);
        try
        {
            DDlTreatingDoctor.Items.Clear();
            ddlDoctQualifiation.Value = "";
            txtdphone.Value = "";
            txtregno.Value = "";
            if (ddlPkgCategory1.SelectedIndex > 0)
            {
                FillEmpSpecialistInfoGrid(HospCode, SpecID, "1");
            }
            DDlTreatingDoctor.Enabled = true;
            // txtNoOfCyclePkg1.Enabled = true;
            txtNoOfCyclePkg1.Text = "1";
            DdlPackageRat1.Items.Clear();
            TxtPackage.Text = "";
            TxtHidRebind.Value = "";
            GV_Investigation1.Visible = false;
            DdlPackageRate.Items.Clear();

            txttcost.Value = "0";
            if (ddlPkgCategory1.SelectedItem.Text == "COVID")
            {
                Lb1.Visible = false;
                txtNoOfCyclePkg1.Text = "10";
                txtNoOfCyclePkg1.Enabled = false;
            }
            else
            {
                Lb1.Visible = true;
                txtNoOfCyclePkg1.Text = "1";
                //txtNoOfCyclePkg1.Enabled = true;
            }
            if (hidScheme.Value.ToString() == "119735")
            {
                if (ddlPkgCategory1.SelectedItem.Text == "COVID")
                {
                    divCovid.Visible = true;
                    txtCovidRefId.Enabled = true;
                    txtNatIdType.Visible = false;
                    txtNatIdNo.Visible = false;
                    UpdatePanel76.Update();
                }
                else
                {
                    divCovid.Visible = false;
                    txtCovidRefId.Enabled = false;
                    UpdatePanel76.Update();
                }
            }
            //added on 27-06-2022
            if (hidScheme.Value.ToString() == "130555")
            {

                if (ddlPkgCategory1.SelectedItem.Text == "ACCIDENT VICTIMS")
                {
                    hdnaccidentVictims.Value = "1";
                    UpdatePanel76.Update();
                }
                if (ddlPkgCategory1.SelectedItem.Text == "ACID VICTIMS")
                {
                    hdnAcidVictim.Value = "1";
                    UpdatePanel76.Update();
                }
            }
            //ended
            if (ddlPkgCategory1.SelectedItem.Text == "CT MRI")
            {
                Lb1.Visible = false;
            }
            //else
            //{
            //    Lb1.Visible = true;
            //}
            //added on 27-09-2024



        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
        }

    }

    protected void DDlTreatingDoctor_SelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = DDlTreatingDoctor.SelectedItem.Value;
        try
        {

            FillTreatmentDetails(HospCode, SpecID, "1");

            if (DDlTreatingDoctor.SelectedIndex == 0)
            {
                ddlDoctQualifiation.Value = "";
                txtdphone.Value = "";
                txtregno.Value = "";
                //DDlTreatingDoctor.Enabled = false;
            }

        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
        }

    }

    protected void ddlPkgCategory2_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = Convert.ToString(ddlPkgCategory2.SelectedItem.Value);
        try
        {
            DDlTreatingDoctor2.Items.Clear();
            ddlDoctQualifiation2.Value = "";
            txtdphone2.Value = "";
            txtregno2.Value = "";
            if (ddlPkgCategory2.SelectedIndex > 0)
            {
                FillEmpSpecialistInfoGrid(HospCode, SpecID, "2");
            }
            DDlTreatingDoctor2.Enabled = true;
            // txtNoOfCyclePkg2.Enabled = true;
            DdlPackageRat2.Items.Clear();
            TxtPackage1.Text = "";
            TxtHidRebind.Value = "";
            // GV_Investigation1.Visible = false;
            DdlPackageRat1.Items.Clear();

            if (DdlPackageRat1.SelectedIndex > 0)
            {
                int NoOfCycle = (txtNoOfCyclePkg2.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg2.Text));
                UpdateRABFiledsEdit(2, ddlPkgCategory2.SelectedItem.Text, TxtPackage1.Text, NoOfCycle);
            }
            else
            {
                txtTotalPackageRate.Value = Convert.ToString(ViewState["dblTotalPackageRate1"]);
                txtBasicPackagerate.Value = Convert.ToString(ViewState["dblBasicPackageRate1"]);
                txtSASTShare.Value = Convert.ToString(ViewState["dblSastShare1"]);
                txtBeneficiaryShare.Value = Convert.ToString(ViewState["dblBeneficiaryShare1"]);
                //txttcost.Value = Convert.ToString(ViewState["treatmentCost1"]);

                txttcost.Value = txtSASTShare.Value;
            }
            if (hidScheme.Value.ToString() == "119735")
            {
                if (ddlPkgCategory2.SelectedItem.Text == "COVID")
                {
                    divCovid.Visible = true;
                    if (string.IsNullOrEmpty(Convert.ToString(ViewState["covid_ref_id"])))
                        txtCovidRefId.Enabled = true;
                    txtNatIdType.Visible = false;
                    txtNatIdNo.Visible = false;
                    UpdatePanel76.Update();
                }
                else
                {
                    divCovid.Visible = false;
                    txtCovidRefId.Enabled = false;
                    UpdatePanel76.Update();
                }
            }
            //added on 27-06-2022
            if (hidScheme.Value.ToString() == "130555")
            {
                if (ddlPkgCategory2.SelectedItem.Text == "ACCIDENT VICTIMS")
                {
                    hdnaccidentVictims.Value = "1";
                    UpdatePanel76.Update();
                }
                if (ddlPkgCategory2.SelectedItem.Text == "ACID VICTIMS")
                {
                    hdnAcidVictim.Value = "1";
                    UpdatePanel76.Update();
                }

            }
            //ended

        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            txttcost.Value = "0";

            UpdatePanel36.Update();
        }
    }

    protected void ddlPkgCategory3_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = Convert.ToString(ddlPkgCategory3.SelectedItem.Value);
        try
        {
            DDlTreatingDoctor3.Items.Clear();
            ddlDoctQualifiation3.Value = "";
            txtdphone3.Value = "";
            txtregno3.Value = "";
            if (ddlPkgCategory3.SelectedIndex > 0)
            {
                FillEmpSpecialistInfoGrid(HospCode, SpecID, "3");
            }
            DDlTreatingDoctor3.Enabled = true;
            //txtNoOfCyclePkg3.Enabled = true;
            TxtPackage2.Text = "";
            DdlPackageRat2.Items.Clear();

            if (DdlPackageRat2.SelectedIndex > 0)
            {
                int NoOfCycle = (txtNoOfCyclePkg3.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg3.Text));
                UpdateRABFiledsEdit(3, ddlPkgCategory3.SelectedItem.Text, TxtPackage2.Text, NoOfCycle);
            }
            else
            {
                txtTotalPackageRate.Value = Convert.ToString(ViewState["dblTotalPackageRate1"]);
                txtBasicPackagerate.Value = Convert.ToString(ViewState["dblBasicPackageRate1"]);
                txtSASTShare.Value = Convert.ToString(ViewState["dblSastShare1"]);
                txtBeneficiaryShare.Value = Convert.ToString(ViewState["dblBeneficiaryShare1"]);
                // txttcost.Value = Convert.ToString(ViewState["treatmentCost1"]);

                txttcost.Value = txtSASTShare.Value;
            }

            if (hidScheme.Value.ToString() == "119735")
            {
                if (ddlPkgCategory3.SelectedItem.Text == "COVID")
                {
                    divCovid.Visible = true;
                    if (string.IsNullOrEmpty(Convert.ToString(ViewState["covid_ref_id"])))
                        txtCovidRefId.Enabled = true;
                    txtNatIdType.Visible = false;
                    txtNatIdNo.Visible = false;
                    UpdatePanel76.Update();
                }
                else
                {
                    divCovid.Visible = false;
                    txtCovidRefId.Enabled = false;
                    UpdatePanel76.Update();
                }
            }
            //added on 27-06-2022
            if (hidScheme.Value.ToString() == "130555")
            {
                if (ddlPkgCategory3.SelectedItem.Text == "ACCIDENT VICTIMS")
                {
                    hdnaccidentVictims.Value = "1";
                    UpdatePanel76.Update();
                }
                if (ddlPkgCategory3.SelectedItem.Text == "ACID VICTIMS")
                {
                    hdnAcidVictim.Value = "1";
                    UpdatePanel76.Update();
                }
            }
            //ended

            if (ddlPkgCategory3.SelectedItem.Text == "CT MRI")
            {
                LinkButton2.Visible = false;
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            txttcost.Value = "0";
            UpdatePanel36.Update();
        }
    }

    protected void ddlPkgCategory4_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = Convert.ToString(ddlPkgCategory4.SelectedItem.Value);
        try
        {
            DDlTreatingDoctor4.Items.Clear();
            ddlDoctQualifiation4.Value = "";
            txtdphone4.Value = "";
            txtregno4.Value = "";
            if (ddlPkgCategory4.SelectedIndex > 0)
            {
                FillEmpSpecialistInfoGrid(HospCode, SpecID, "4");
            }
            DDlTreatingDoctor4.Enabled = true;
            txtNoOfCyclePkg4.Enabled = true;
            TxtPackage3.Text = "";
            DdlPackageRat3.Items.Clear();

            if (DdlPackageRat3.SelectedIndex > 0)
            {
                int NoOfCycle = (txtNoOfCyclePkg4.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg4.Text));
                UpdateRABFiledsEdit(4, ddlPkgCategory4.SelectedItem.Text, TxtPackage3.Text, NoOfCycle);

            }
            else
            {
                txtTotalPackageRate.Value = Convert.ToString(ViewState["dblTotalPackageRate1"]);
                txtBasicPackagerate.Value = Convert.ToString(ViewState["dblBasicPackageRate1"]);
                txtSASTShare.Value = Convert.ToString(ViewState["dblSastShare1"]);
                txtBeneficiaryShare.Value = Convert.ToString(ViewState["dblBeneficiaryShare1"]);
                //txttcost.Value = Convert.ToString(ViewState["treatmentCost1"]);

                txttcost.Value = txtSASTShare.Value;
            }
            if (hidScheme.Value.ToString() == "119735")
            {
                if (ddlPkgCategory4.SelectedItem.Text == "COVID")
                {
                    divCovid.Visible = true;
                    if (string.IsNullOrEmpty(Convert.ToString(ViewState["covid_ref_id"])))
                        txtCovidRefId.Enabled = true;
                    txtNatIdType.Visible = false;
                    txtNatIdNo.Visible = false;
                    UpdatePanel76.Update();
                }
                else
                {
                    divCovid.Visible = false;
                    txtCovidRefId.Enabled = false;
                    UpdatePanel76.Update();
                }
            }
            //added on 27-06-2022
            if (hidScheme.Value.ToString() == "130555")
            {
                if (ddlPkgCategory4.SelectedItem.Text == "ACCIDENT VICTIMS")
                {
                    hdnaccidentVictims.Value = "1";
                    UpdatePanel76.Update();
                }
                if (ddlPkgCategory4.SelectedItem.Text == "ACID VICTIMS")
                {
                    hdnAcidVictim.Value = "1";
                    UpdatePanel76.Update();
                }
            }
            //ended

        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {

            txttcost.Value = "0";
            UpdatePanel36.Update();
        }
    }

    protected void ddlPkgCategory5_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = Convert.ToString(ddlPkgCategory5.SelectedItem.Value);
        try
        {
            DDlTreatingDoctor5.Items.Clear();
            ddlDoctQualifiation5.Value = "";
            txtdphone5.Value = "";
            txtregno5.Value = "";
            if (ddlPkgCategory5.SelectedIndex > 0)
            {
                FillEmpSpecialistInfoGrid(HospCode, SpecID, "5");
            }
            DDlTreatingDoctor5.Enabled = true;
            txtNoOfCyclePkg5.Enabled = true;
            TxtPackage4.Text = "";
            DdlPackageRat4.Items.Clear();

            if (DdlPackageRat4.SelectedIndex > 0)
            {
                int NoOfCycle = (txtNoOfCyclePkg2.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg2.Text));
                UpdateRABFiledsEdit(2, ddlPkgCategory2.SelectedItem.Text, TxtPackage1.Text, NoOfCycle);
            }
            else
            {
                txtTotalPackageRate.Value = Convert.ToString(ViewState["dblTotalPackageRate1"]);
                txtBasicPackagerate.Value = Convert.ToString(ViewState["dblBasicPackageRate1"]);
                txtSASTShare.Value = Convert.ToString(ViewState["dblSastShare1"]);
                txtBeneficiaryShare.Value = Convert.ToString(ViewState["dblBeneficiaryShare1"]);
                // txttcost.Value = Convert.ToString(ViewState["treatmentCost1"]);

                txttcost.Value = txtSASTShare.Value;
            }
            if (hidScheme.Value.ToString() == "119735")
            {
                if (ddlPkgCategory5.SelectedItem.Text == "COVID")
                {
                    divCovid.Visible = true;
                    if (string.IsNullOrEmpty(Convert.ToString(ViewState["covid_ref_id"])))
                        txtCovidRefId.Enabled = true;
                    txtNatIdType.Visible = false;
                    txtNatIdNo.Visible = false;
                    UpdatePanel76.Update();
                }
                else
                {
                    divCovid.Visible = false;
                    txtCovidRefId.Enabled = false;
                    UpdatePanel76.Update();
                }
            }
            //added on 27-06-2022
            if (hidScheme.Value.ToString() == "130555")
            {
                if (ddlPkgCategory5.SelectedItem.Text == "ACCIDENT VICTIMS")
                {
                    hdnaccidentVictims.Value = "1";
                    UpdatePanel76.Update();
                }
                if (ddlPkgCategory5.SelectedItem.Text == "ACID VICTIMS")
                {
                    hdnAcidVictim.Value = "1";
                    UpdatePanel76.Update();
                }
            }
            //ended

        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            txttcost.Value = "0";
            UpdatePanel36.Update();
        }
    }

    protected void DDlTreatingDoctor2_SelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = DDlTreatingDoctor2.SelectedItem.Value;
        try
        {

            FillTreatmentDetails(HospCode, SpecID, "2");
            if (DDlTreatingDoctor2.SelectedIndex == 0)
            {
                ddlDoctQualifiation2.Value = "";
                txtdphone2.Value = "";
                txtregno2.Value = "";
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
        }

    }

    protected void DDlTreatingDoctor3_SelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = DDlTreatingDoctor3.SelectedItem.Value;
        try
        {

            FillTreatmentDetails(HospCode, SpecID, "3");
            if (DDlTreatingDoctor3.SelectedIndex == 0)
            {
                ddlDoctQualifiation3.Value = "";
                txtdphone3.Value = "";
                txtregno3.Value = "";
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
        }
    }

    protected void DDlTreatingDoctor4_SelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = DDlTreatingDoctor4.SelectedItem.Value;
        try
        {

            FillTreatmentDetails(HospCode, SpecID, "4");
            if (DDlTreatingDoctor4.SelectedIndex == 0)
            {
                ddlDoctQualifiation4.Value = "";
                txtdphone4.Value = "";
                txtregno4.Value = "";
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
        }
    }

    protected void DDlTreatingDoctor5_SelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = DDlTreatingDoctor5.SelectedItem.Value;
        try
        {

            FillTreatmentDetails(HospCode, SpecID, "5");
            if (DDlTreatingDoctor5.SelectedIndex == 0)
            {
                ddlDoctQualifiation5.Value = "";
                txtdphone5.Value = "";
                txtregno5.Value = "";
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
        }
    }

    protected void ddlRoomType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (hdnDRaft.Value.Equals("0"))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please save Benefiaciary details  !');", true);
            return;
        }

        if (ddlRoomType.SelectedIndex >= 0)
        {
            txtSASTShare.Value = "";
            txtBeneficiaryShare.Value = "";
            txtTotalPackageRate.Value = "";
            txtBasicPackagerate.Value = "";

            GV_Investigation1.DataSource = "";
            GV_Investigation1.DataBind();
            TxtPackage.Text = "";
            string DraftStatus = Convert.ToString(Request.QueryString["DraftStatus"]);
            if (hidScheme.Value == "130562")
            {
                ddlPkgCategory1.AutoPostBack = false;
            }

            if (hdn_isCovid.Value == "1")
            {
                //txtNoOfCyclePkg1.Enabled = false;
                ddlPkgCategory1.Enabled = false;
            }
            //added on 28-06-2022
            else if (hdnaccidentVictims.Value == "1" || hdnAcidVictim.Value == "1")
            {
                ddlPkgCategory1.AutoPostBack = false;
            }//ended
            //else
            //{
            //    ddlPkgCategory1.SelectedIndex = 0;
            //    txtNoOfCyclePkg1.Text = "1";
            //    txtNoOfCyclePkg1.Enabled = true;
            //}

            DdlPackageRate.Items.Clear();


            if (DDlTreatingDoctor.Items.Count > 0)
            {
                DDlTreatingDoctor.SelectedIndex = 0;
            }
            txtregno.Value = "";
            ddlDoctQualifiation.Value = "";
            txtdphone.Value = "";


            GV_Investigation2.DataSource = "";
            GV_Investigation2.DataBind();
            TxtPackage1.Text = "";
            if (hdn_isCovid.Value == "1")
            {
                ddlPkgCategory2.Enabled = false;
            }
            else
            {
                ddlPkgCategory2.SelectedIndex = 0;
            }
            DdlPackageRat1.Items.Clear();
            txtNoOfCyclePkg2.Text = "1";
            if (DDlTreatingDoctor2.Items.Count > 0)
            {
                DDlTreatingDoctor2.SelectedIndex = 0;
            }
            txtregno2.Value = "";
            ddlDoctQualifiation2.Value = "";
            txtdphone2.Value = "";

            GV_Investigation3.DataSource = "";
            GV_Investigation3.DataBind();
            TxtPackage2.Text = "";

            if (hdn_isCovid.Value == "1")
            {
                ddlPkgCategory3.Enabled = false;
            }
            else
            {
                ddlPkgCategory3.SelectedIndex = 0;
            }

            DdlPackageRat2.Items.Clear();
            txtNoOfCyclePkg3.Text = "1";
            if (DDlTreatingDoctor3.Items.Count > 0)
            {
                DDlTreatingDoctor3.SelectedIndex = 0;
            }
            txtregno3.Value = "";
            ddlDoctQualifiation3.Value = "";
            txtdphone3.Value = "";

            GV_Investigation4.DataSource = "";
            GV_Investigation4.DataBind();
            TxtPackage3.Text = "";

            if (hdn_isCovid.Value == "1")
            {
                ddlPkgCategory4.Enabled = false;
            }
            else
            {
                ddlPkgCategory4.SelectedIndex = 0;
            }
            DdlPackageRat3.Items.Clear();
            if (DDlTreatingDoctor4.Items.Count > 0)
            {
                DDlTreatingDoctor4.SelectedIndex = 0;
            }
            txtregno4.Value = "";
            ddlDoctQualifiation4.Value = "";
            txtdphone4.Value = "";
            txtNoOfCyclePkg4.Text = "1";

            GV_Investigation5.DataSource = "";
            GV_Investigation5.DataBind();
            TxtPackage4.Text = "";
            if (hdn_isCovid.Value == "1")
            {
                ddlPkgCategory5.Enabled = false;
            }
            else
            {
                ddlPkgCategory5.SelectedIndex = 0;
            }

            DdlPackageRat4.Items.Clear();
            txtNoOfCyclePkg5.Text = "1";
            if (DDlTreatingDoctor5.Items.Count > 0)
            {
                DDlTreatingDoctor5.SelectedIndex = 0;
            }
            txtregno5.Value = "";
            ddlDoctQualifiation5.Value = "";
            txtdphone5.Value = "";

            GV_Investigation6.DataSource = "";
            GV_Investigation6.DataBind();
            TxtPackage6.Text = "";
            if (hdn_isCovid.Value == "1")
            {
                ddlPkgCategory6.Enabled = false;
            }
            else
            {
                ddlPkgCategory6.SelectedIndex = 0;
            }

            DdlPackageRat5.Items.Clear();
            txtNoOfCyclePkg6.Text = "1";
            if (DDlTreatingDoctor6.Items.Count > 0)
            {
                DDlTreatingDoctor6.SelectedIndex = 0;
            }
            txtregno6.Value = "";
            ddlDoctQualifiation6.Value = "";
            txtdphone6.Value = "";

            GV_Investigation7.DataSource = "";
            GV_Investigation7.DataBind();
            TxtPackage7.Text = "";
            if (hdn_isCovid.Value == "1")
            {
                ddlPkgCategory7.Enabled = false;
            }
            else
            {
                ddlPkgCategory7.SelectedIndex = 0;
            }

            DdlPackageRat6.Items.Clear();
            txtNoOfCyclePkg7.Text = "1";
            if (DDlTreatingDoctor7.Items.Count > 0)
            {
                DDlTreatingDoctor7.SelectedIndex = 0;
            }
            txtregno7.Value = "";
            ddlDoctQualifiation7.Value = "";
            txtdphone7.Value = "";

            GV_Investigation8.DataSource = "";
            GV_Investigation8.DataBind();
            TxtPackage8.Text = "";
            if (hdn_isCovid.Value == "1")
            {
                ddlPkgCategory8.Enabled = false;
            }
            else
            {
                ddlPkgCategory8.SelectedIndex = 0;
            }

            DdlPackageRat8.Items.Clear();
            txtNoOfCyclePkg8.Text = "1";
            if (DDlTreatingDoctor8.Items.Count > 0)
            {
                DDlTreatingDoctor8.SelectedIndex = 0;
            }
            txtregno8.Value = "";
            ddlDoctQualifiation8.Value = "";
            txtdphone8.Value = "";

            GV_Investigation9.DataSource = "";
            GV_Investigation9.DataBind();
            TxtPackage9.Text = "";
            if (hdn_isCovid.Value == "1")
            {
                ddlPkgCategory9.Enabled = false;
            }
            else
            {
                ddlPkgCategory9.SelectedIndex = 0;
            }

            DdlPackageRat9.Items.Clear();
            txtNoOfCyclePkg9.Text = "1";
            if (DDlTreatingDoctor9.Items.Count > 0)
            {
                DDlTreatingDoctor9.SelectedIndex = 0;
            }
            txtregno9.Value = "";
            ddlDoctQualifiation9.Value = "";
            txtdphone9.Value = "";
            GV_Investigation10.DataSource = "";
            GV_Investigation10.DataBind();
            TxtPackage10.Text = "";
            if (hdn_isCovid.Value == "1")
            {
                ddlPkgCategory10.Enabled = false;
            }
            else
            {
                ddlPkgCategory10.SelectedIndex = 0;
            }

            DdlPackageRat10.Items.Clear();
            txtNoOfCyclePkg10.Text = "1";
            if (DDlTreatingDoctor10.Items.Count > 0)
            {
                DDlTreatingDoctor10.SelectedIndex = 0;
            }
            txtregno10.Value = "";
            ddlDoctQualifiation10.Value = "";
            txtdphone10.Value = "";

            txttcost.Value = "0";

            txtNoOfCyclePkg2.Enabled = true;
            txtNoOfCyclePkg3.Enabled = true;
            txtNoOfCyclePkg4.Enabled = true;
            txtNoOfCyclePkg5.Enabled = true;
            txtNoOfCyclePkg6.Enabled = true;
            txtNoOfCyclePkg7.Enabled = true;
            txtNoOfCyclePkg8.Enabled = true;
            txtNoOfCyclePkg9.Enabled = true;
            txtNoOfCyclePkg10.Enabled = true;
        }
    }

    protected void DdlPackageRate_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DdlPackageRate.SelectedIndex > 0)
            {

                double PackageRate = Convert.ToDouble(DdlPackageRate.SelectedItem.Text);
                TxtSelrate.Value = PackageRate.ToString();
                int NoOfCycle = (txtNoOfCyclePkg1.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg1.Text));
                if (hdn_isCovid.Value == "1" && hdn_DraftStatus.Value == "UNSENT")
                {
                    CalculateValues();
                    //PackageRate = PackageRate * NoOfCycle;
                    //txtTotalPackageRate.Value = PackageRate.ToString();
                    //txtBasicPackagerate.Value = PackageRate.ToString();
                    //txtSASTShare.Value = PackageRate.ToString();
                    //txtBeneficiaryShare.Value = "0";
                    //txttcost.Value = txtSASTShare.Value;
                    //UpdatePanel36.Update();
                }
                else
                {
                    CalculateTreatmentCost(PackageRate, NoOfCycle);
                    UpdateRABFiledsEdit_add(0, ddlPkgCategory1.SelectedItem.Text, TxtPackage.Text, NoOfCycle);
                }
                ViewState["DdlPackageRate"] = Convert.ToDouble(DdlPackageRate.SelectedItem.Text) * NoOfCycle;
                txtNoOfCyclePkg1.Enabled = false;
                // DDlTreatingDoctor.Items.Clear();
                DDlTreatingDoctor.Enabled = true;
                UpdatePanel131.Update();
                //  UpdatePanel29.Update();
                RoundtheValue();
            }
            else
            {
                ViewState["DdlPackageRate"] = 0;
                txtTotalPackageRate.Value = "0";
                txtBasicPackagerate.Value = "0";
                txtSASTShare.Value = "0";
                txtBeneficiaryShare.Value = "0";
                txttcost.Value = "0";
                if (hdn_isCovid.Value == "1" && hdn_DraftStatus.Value == "UNSENT")
                {
                    txtNoOfCyclePkg1.Enabled = false;
                }
                else
                {
                    txtNoOfCyclePkg1.Enabled = true;
                }
                UpdatePanel36.Update();
                UpdatePanel131.Update();
            }


        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    protected void DdlPackageRat1_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DdlPackageRat1.SelectedIndex > 0)
            {
                double PackageRate = Convert.ToDouble(DdlPackageRat1.SelectedItem.Text);
                TxtSelrate1.Value = PackageRate.ToString();
                int NoOfCycle = (txtNoOfCyclePkg2.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg2.Text));
                ViewState["approved_count"] = 2;
                if (hdn_isCovid.Value == "1")
                {
                    CalculateValues();
                }
                else
                {
                    UpdateRABFiledsEdit_add(0, ddlPkgCategory2.SelectedItem.Text, TxtPackage1.Text, NoOfCycle);
                    CalculateTreatmentCost(PackageRate, NoOfCycle);
                }
                ViewState["DdlPackageRate1"] = Convert.ToDouble(DdlPackageRat1.SelectedItem.Text) * NoOfCycle;
                txtNoOfCyclePkg2.Enabled = false;

                if (hidScheme.Value.ToString() == "130555")
                {
                    txttcost.Value = txtSASTShare.Value;
                }
                else
                {
                    txttcost.Value = txtBasicPackagerate.Value;
                }
                RoundtheValue();
            }
            else
            {
                ViewState["DdlPackageRate1"] = 0;
                txtTotalPackageRate.Value = "0";
                txtBasicPackagerate.Value = "0";
                txtSASTShare.Value = "0";
                txtBeneficiaryShare.Value = "0";
                txttcost.Value = "0";
                txtNoOfCyclePkg2.Enabled = true;
            }

        }
        catch (Exception Ex)
        {
            throw;
        }
    }

    protected void DdlPackageRat2_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DdlPackageRat2.SelectedIndex > 0)
            {
                double PackageRate = Convert.ToDouble(DdlPackageRat2.SelectedItem.Text);
                TxtSelrate2.Value = PackageRate.ToString();
                int NoOfCycle = (txtNoOfCyclePkg3.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg3.Text));
                ViewState["approved_count"] = 2;
                if (hdn_isCovid.Value == "1")
                {
                    CalculateValues();
                }
                else
                {
                    CalculateTreatmentCost(PackageRate, NoOfCycle);
                    UpdateRABFiledsEdit_add(0, ddlPkgCategory3.SelectedItem.Text, TxtPackage2.Text, NoOfCycle);
                }
                ViewState["DdlPackageRate2"] = Convert.ToDouble(DdlPackageRat2.SelectedItem.Text) * NoOfCycle;
                txtNoOfCyclePkg3.Enabled = false;

                if (hidScheme.Value.ToString() == "130555")
                {
                    txttcost.Value = txtSASTShare.Value;
                }
                else
                {
                    txttcost.Value = txtBasicPackagerate.Value;
                }
                RoundtheValue();
            }
            else
            {
                ViewState["DdlPackageRate2"] = 0;
                txtTotalPackageRate.Value = "0";
                txtBasicPackagerate.Value = "0";
                txtSASTShare.Value = "0";
                txtBeneficiaryShare.Value = "0";
                txttcost.Value = "0";
                txtNoOfCyclePkg3.Enabled = true;
            }

        }
        catch (Exception Ex)
        {
            throw;
        }
    }

    protected void DdlPackageRat3_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DdlPackageRat3.SelectedIndex > 0)
            {
                double PackageRate = Convert.ToDouble(DdlPackageRat3.SelectedItem.Text);
                TxtSelrate3.Value = PackageRate.ToString();
                int NoOfCycle = (txtNoOfCyclePkg4.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg4.Text));
                ViewState["approved_count"] = 2;
                if (hdn_isCovid.Value == "1")
                {
                    CalculateValues();
                }
                else
                {
                    CalculateTreatmentCost(PackageRate, NoOfCycle);
                    UpdateRABFiledsEdit_add(0, ddlPkgCategory4.SelectedItem.Text, TxtPackage3.Text, NoOfCycle);
                }
                ViewState["DdlPackageRate3"] = Convert.ToDouble(DdlPackageRat3.SelectedItem.Text) * NoOfCycle;
                txtNoOfCyclePkg4.Enabled = false;

                if (hidScheme.Value.ToString() == "130555")
                {
                    txttcost.Value = txtSASTShare.Value;
                }
                else
                {
                    txttcost.Value = txtBasicPackagerate.Value;
                }
                RoundtheValue();
            }
            else
            {
                ViewState["DdlPackageRate3"] = 0;
                txtTotalPackageRate.Value = "0";
                txtBasicPackagerate.Value = "0";
                txtSASTShare.Value = "0";
                txtBeneficiaryShare.Value = "0";
                txttcost.Value = "0";
                txtNoOfCyclePkg4.Enabled = true;
            }

        }
        catch (Exception Ex)
        {
            throw;
        }
    }

    protected void DdlPackageRat4_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DdlPackageRat4.SelectedIndex > 0)
            {
                double PackageRate = Convert.ToDouble(DdlPackageRat4.SelectedItem.Text);
                TxtSelrate4.Value = PackageRate.ToString();
                int NoOfCycle = (txtNoOfCyclePkg5.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg5.Text));
                ViewState["approved_count"] = 2;
                if (hdn_isCovid.Value == "1")
                {
                    CalculateValues();
                }
                else
                {
                    CalculateTreatmentCost(PackageRate, NoOfCycle);
                    UpdateRABFiledsEdit_add(0, ddlPkgCategory5.SelectedItem.Text, TxtPackage4.Text, NoOfCycle);
                }
                ViewState["DdlPackageRate4"] = Convert.ToDouble(DdlPackageRat4.SelectedItem.Text) * NoOfCycle;
                txtNoOfCyclePkg5.Enabled = false;

                if (hidScheme.Value.ToString() == "130555")
                {
                    txttcost.Value = txtSASTShare.Value;
                }
                else
                {
                    txttcost.Value = txtBasicPackagerate.Value;
                }
                RoundtheValue();
            }
            else
            {
                ViewState["DdlPackageRate4"] = 0;
                txtTotalPackageRate.Value = "0";
                txtBasicPackagerate.Value = "0";
                txtSASTShare.Value = "0";
                txtBeneficiaryShare.Value = "0";
                txttcost.Value = "0";
                txtNoOfCyclePkg5.Enabled = true;
            }

        }
        catch (Exception Ex)
        {
            throw;
        }
    }

    protected void RoundtheValue()
    {
        txtBeneficiaryShare.Value = Math.Floor(Convert.ToDouble(txtBeneficiaryShare.Value)).ToString();
        txtSASTShare.Value = Math.Floor(Convert.ToDouble(txtSASTShare.Value)).ToString();
        txttcost.Value = Math.Floor(Convert.ToDouble(txttcost.Value)).ToString();
        UpdatePanel36.Update();
    }
    #endregion

    #region PRIVATE METHODS
    // By Madheshwar(For Treatment Doctor)
    private void FillExtraTreat(string Refno, string HistoryID)
    {
        ObjPreAuthBAL = new PreAuthBAL();
        DataTable treatDt = null;
        try
        {
            treatDt = new DataTable();
            treatDt = ObjPreAuthBAL.FillExtraTreatDoctors(Refno, HistoryID);

            if (treatDt.Rows.Count > 0)
            {
                DataRow odr = treatDt.Rows[0];
                string Spec1 = Convert.ToString(odr["SPECIALITY_ID"]);
                string Spec2 = Convert.ToString(odr["SPECIALITY_ID1"]);
                string Spec3 = Convert.ToString(odr["SPECIALITY_ID2"]);
                string Spec4 = Convert.ToString(odr["SPECIALITY_ID3"]);
                string Spec6 = Convert.ToString(odr["SPECIALITY_ID4"]);
                string Spec7 = Convert.ToString(odr["SPECIALITY_ID5"]);
                string Spec8 = Convert.ToString(odr["SPECIALITY_ID6"]);
                string Spec9 = Convert.ToString(odr["SPECIALITY_ID7"]);
                string Spec10 = Convert.ToString(odr["SPECIALITY_ID8"]);
                //if (ddlsex.Items.FindByText(gender) != null)
                //{
                if (DDlTreatingDoctor2.Items.FindByValue(Spec1) != null)
                {
                    if (Convert.ToInt32(odr["SPECIALITY_ID"]) != 0)
                    {
                        DDlTreatingDoctor2.SelectedValue = Convert.ToString(odr["SPECIALITY_ID"]);
                        txtregno2.Value = Convert.ToString(odr["DocREGNO"]);
                        ddlDoctQualifiation2.Value = Convert.ToString(odr["DocQualification"]);
                        txtdphone2.Value = Convert.ToString(odr["DocMobileNo"]);
                    }
                }
                if (DDlTreatingDoctor3.Items.FindByValue(Spec2) != null)
                {
                    if (Convert.ToInt32(odr["SPECIALITY_ID1"]) != 0)
                    {
                        DDlTreatingDoctor3.SelectedValue = Convert.ToString(odr["SPECIALITY_ID1"]);
                        txtregno3.Value = Convert.ToString(odr["DocREGNO1"]);
                        ddlDoctQualifiation3.Value = Convert.ToString(odr["DocQualification1"]);
                        txtdphone3.Value = Convert.ToString(odr["DocMobileNo1"]);

                    }
                }
                if (DDlTreatingDoctor4.Items.FindByValue(Spec3) != null)
                {
                    if (Convert.ToInt32(odr["SPECIALITY_ID2"]) != 0)
                    {
                        DDlTreatingDoctor4.SelectedValue = Convert.ToString(odr["SPECIALITY_ID2"]);
                        txtregno4.Value = Convert.ToString(odr["DocREGNO2"]);
                        ddlDoctQualifiation4.Value = Convert.ToString(odr["DocQualification2"]);
                        txtdphone4.Value = Convert.ToString(odr["DocMobileNo2"]);
                    }
                }
                if (DDlTreatingDoctor5.Items.FindByValue(Spec4) != null)
                {
                    if (Convert.ToInt32(odr["SPECIALITY_ID3"]) != 0)
                    {
                        DDlTreatingDoctor5.SelectedValue = Convert.ToString(odr["SPECIALITY_ID3"]);
                        txtregno5.Value = Convert.ToString(odr["DocREGNO3"]);
                        ddlDoctQualifiation5.Value = Convert.ToString(odr["DocQualification3"]);
                        txtdphone5.Value = Convert.ToString(odr["DocMobileNo3"]);
                    }
                }
                if (DDlTreatingDoctor6.Items.FindByValue(Spec6) != null)
                {
                    if (Convert.ToInt32(odr["SPECIALITY_ID4"]) != 0)
                    {
                        DDlTreatingDoctor6.SelectedValue = Convert.ToString(odr["SPECIALITY_ID4"]);
                        txtregno6.Value = Convert.ToString(odr["DocREGNO4"]);
                        ddlDoctQualifiation6.Value = Convert.ToString(odr["DocQualification4"]);
                        txtdphone6.Value = Convert.ToString(odr["DocMobileNo4"]);
                    }
                }
                if (DDlTreatingDoctor7.Items.FindByValue(Spec7) != null)
                {
                    if (Convert.ToInt32(odr["SPECIALITY_ID5"]) != 0)
                    {
                        DDlTreatingDoctor7.SelectedValue = Convert.ToString(odr["SPECIALITY_ID5"]);
                        txtregno7.Value = Convert.ToString(odr["DocREGNO5"]);
                        ddlDoctQualifiation7.Value = Convert.ToString(odr["DocQualification5"]);
                        txtdphone7.Value = Convert.ToString(odr["DocMobileNo5"]);
                    }
                }
                if (DDlTreatingDoctor8.Items.FindByValue(Spec8) != null)
                {
                    if (Convert.ToInt32(odr["SPECIALITY_ID6"]) != 0)
                    {
                        DDlTreatingDoctor8.SelectedValue = Convert.ToString(odr["SPECIALITY_ID6"]);
                        txtregno8.Value = Convert.ToString(odr["DocREGNO6"]);
                        ddlDoctQualifiation8.Value = Convert.ToString(odr["DocQualification6"]);
                        txtdphone8.Value = Convert.ToString(odr["DocMobileNo6"]);
                    }
                }
                if (DDlTreatingDoctor9.Items.FindByValue(Spec9) != null)
                {
                    if (Convert.ToInt32(odr["SPECIALITY_ID7"]) != 0)
                    {
                        DDlTreatingDoctor9.SelectedValue = Convert.ToString(odr["SPECIALITY_ID7"]);
                        txtregno9.Value = Convert.ToString(odr["DocREGNO7"]);
                        ddlDoctQualifiation9.Value = Convert.ToString(odr["DocQualification7"]);
                        txtdphone9.Value = Convert.ToString(odr["DocMobileNo7"]);
                    }
                }
                if (DDlTreatingDoctor10.Items.FindByValue(Spec10) != null)
                {
                    if (Convert.ToInt32(odr["SPECIALITY_ID8"]) != 0)
                    {
                        DDlTreatingDoctor10.SelectedValue = Convert.ToString(odr["SPECIALITY_ID8"]);
                        txtregno10.Value = Convert.ToString(odr["DocREGNO8"]);
                        ddlDoctQualifiation10.Value = Convert.ToString(odr["DocQualification8"]);
                        txtdphone10.Value = Convert.ToString(odr["DocMobileNo8"]);
                    }
                }

            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            if (treatDt != null) { treatDt.Dispose(); }
            ObjPreAuthBAL = null;
        }


    }
    private void FillTreatmentDetails(string HospCode, string SpecID, string FillTreatNumber)
    {
        DataTable Dt = null;
        ObjPreAuthBAL = new PreAuthBAL();
        Dt = new DataTable();
        try
        {
            try
            {
                Dt = ObjPreAuthBAL.PreauthDoctorsData(HospCode, Int32.Parse(SpecID));
            }
            catch (Exception ex)
            {

            }
            if (Dt.Rows.Count > 0)
            {
                if (FillTreatNumber == "1")
                {
                    ddlDoctQualifiation.Value = Convert.ToString(Dt.Rows[0]["QUALIFICATION"]);
                    txtdphone.Value = Convert.ToString(Dt.Rows[0]["MOBILE_NO"]);
                    txtregno.Value = Convert.ToString(Dt.Rows[0]["REGISTRATION_NO"]);
                }
                else if (FillTreatNumber == "2")
                {
                    ddlDoctQualifiation2.Value = Convert.ToString(Dt.Rows[0]["QUALIFICATION"]);
                    txtdphone2.Value = Convert.ToString(Dt.Rows[0]["MOBILE_NO"]);
                    txtregno2.Value = Convert.ToString(Dt.Rows[0]["REGISTRATION_NO"]);
                }
                else if (FillTreatNumber == "3")
                {
                    ddlDoctQualifiation3.Value = Convert.ToString(Dt.Rows[0]["QUALIFICATION"]);
                    txtdphone3.Value = Convert.ToString(Dt.Rows[0]["MOBILE_NO"]);
                    txtregno3.Value = Convert.ToString(Dt.Rows[0]["REGISTRATION_NO"]);
                }
                else if (FillTreatNumber == "4")
                {
                    ddlDoctQualifiation4.Value = Convert.ToString(Dt.Rows[0]["QUALIFICATION"]);
                    txtdphone4.Value = Convert.ToString(Dt.Rows[0]["MOBILE_NO"]);
                    txtregno4.Value = Convert.ToString(Dt.Rows[0]["REGISTRATION_NO"]);
                }
                else if (FillTreatNumber == "5")
                {
                    ddlDoctQualifiation5.Value = Convert.ToString(Dt.Rows[0]["QUALIFICATION"]);
                    txtdphone5.Value = Convert.ToString(Dt.Rows[0]["MOBILE_NO"]);
                    txtregno5.Value = Convert.ToString(Dt.Rows[0]["REGISTRATION_NO"]);
                }
                else if (FillTreatNumber == "6")
                {
                    ddlDoctQualifiation6.Value = Convert.ToString(Dt.Rows[0]["QUALIFICATION"]);
                    txtdphone6.Value = Convert.ToString(Dt.Rows[0]["MOBILE_NO"]);
                    txtregno6.Value = Convert.ToString(Dt.Rows[0]["REGISTRATION_NO"]);
                }
                else if (FillTreatNumber == "7")
                {
                    ddlDoctQualifiation7.Value = Convert.ToString(Dt.Rows[0]["QUALIFICATION"]);
                    txtdphone7.Value = Convert.ToString(Dt.Rows[0]["MOBILE_NO"]);
                    txtregno7.Value = Convert.ToString(Dt.Rows[0]["REGISTRATION_NO"]);
                }
                else if (FillTreatNumber == "8")
                {
                    ddlDoctQualifiation8.Value = Convert.ToString(Dt.Rows[0]["QUALIFICATION"]);
                    txtdphone8.Value = Convert.ToString(Dt.Rows[0]["MOBILE_NO"]);
                    txtregno8.Value = Convert.ToString(Dt.Rows[0]["REGISTRATION_NO"]);
                }
                else if (FillTreatNumber == "9")
                {
                    ddlDoctQualifiation9.Value = Convert.ToString(Dt.Rows[0]["QUALIFICATION"]);
                    txtdphone9.Value = Convert.ToString(Dt.Rows[0]["MOBILE_NO"]);
                    txtregno9.Value = Convert.ToString(Dt.Rows[0]["REGISTRATION_NO"]);
                }
                else if (FillTreatNumber == "10")
                {
                    ddlDoctQualifiation10.Value = Convert.ToString(Dt.Rows[0]["QUALIFICATION"]);
                    txtdphone10.Value = Convert.ToString(Dt.Rows[0]["MOBILE_NO"]);
                    txtregno10.Value = Convert.ToString(Dt.Rows[0]["REGISTRATION_NO"]);
                }

            }
            else
            {
                if (FillTreatNumber == "1")
                {
                    ddlDoctQualifiation.Value = "";
                    txtdphone.Value = "";
                    txtregno.Value = "";
                }
                else if (FillTreatNumber == "2")
                {
                    ddlDoctQualifiation2.Value = "";
                    txtdphone2.Value = "";
                    txtregno2.Value = "";
                }
                else if (FillTreatNumber == "3")
                {
                    ddlDoctQualifiation3.Value = "";
                    txtdphone3.Value = "";
                    txtregno3.Value = "";
                }
                else if (FillTreatNumber == "4")
                {
                    ddlDoctQualifiation4.Value = "";
                    txtdphone4.Value = "";
                    txtregno4.Value = "";
                }
                else if (FillTreatNumber == "5")
                {
                    ddlDoctQualifiation5.Value = "";
                    txtdphone5.Value = "";
                    txtregno5.Value = "";
                }
                else if (FillTreatNumber == "6")
                {
                    ddlDoctQualifiation6.Value = "";
                    txtdphone6.Value = "";
                    txtregno6.Value = "";
                }
                else if (FillTreatNumber == "7")
                {
                    ddlDoctQualifiation7.Value = "";
                    txtdphone7.Value = "";
                    txtregno7.Value = "";
                }
                else if (FillTreatNumber == "8")
                {
                    ddlDoctQualifiation8.Value = "";
                    txtdphone8.Value = "";
                    txtregno8.Value = "";
                }
                else if (FillTreatNumber == "9")
                {
                    ddlDoctQualifiation9.Value = "";
                    txtdphone9.Value = "";
                    txtregno9.Value = "";
                }
                else if (FillTreatNumber == "10")
                {
                    ddlDoctQualifiation10.Value = "";
                    txtdphone10.Value = "";
                    txtregno10.Value = "";
                }
            }

        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            if (Dt != null) { Dt.Dispose(); }
            ObjPreAuthBAL = null;
        }
    }
    private void FillEmpSpecialistInfoGrid(string HospCode, string SpecialityID, string strNumber)
    {
        DataTable dt = null;
        ObjPreAuthBAL = new PreAuthBAL();
        try
        {
            dt = new DataTable();
            dt = ObjPreAuthBAL.FillEmpSpecialistInfoGridOnSpeciality(HospCode, SpecialityID);
            if (dt.Rows.Count > 0)
            {
                if (strNumber == "1")
                {
                    DDlTreatingDoctor.DataSource = dt;
                    DDlTreatingDoctor.DataTextField = Convert.ToString(dt.Columns["SPECIALIST_NAME"]);
                    DDlTreatingDoctor.DataValueField = Convert.ToString(dt.Columns["SPECIALIST_ID"]);
                    DDlTreatingDoctor.DataBind();
                }
                else if (strNumber == "2")
                {
                    DDlTreatingDoctor2.DataSource = dt;
                    DDlTreatingDoctor2.DataTextField = Convert.ToString(dt.Columns["SPECIALIST_NAME"]);
                    DDlTreatingDoctor2.DataValueField = Convert.ToString(dt.Columns["SPECIALIST_ID"]);
                    DDlTreatingDoctor2.DataBind();
                }
                else if (strNumber == "3")
                {
                    DDlTreatingDoctor3.DataSource = dt;
                    DDlTreatingDoctor3.DataTextField = Convert.ToString(dt.Columns["SPECIALIST_NAME"]);
                    DDlTreatingDoctor3.DataValueField = Convert.ToString(dt.Columns["SPECIALIST_ID"]);
                    DDlTreatingDoctor3.DataBind();
                }
                else if (strNumber == "4")
                {
                    DDlTreatingDoctor4.DataSource = dt;
                    DDlTreatingDoctor4.DataTextField = Convert.ToString(dt.Columns["SPECIALIST_NAME"]);
                    DDlTreatingDoctor4.DataValueField = Convert.ToString(dt.Columns["SPECIALIST_ID"]);
                    DDlTreatingDoctor4.DataBind();
                }
                else if (strNumber == "5")
                {
                    DDlTreatingDoctor5.DataSource = dt;
                    DDlTreatingDoctor5.DataTextField = Convert.ToString(dt.Columns["SPECIALIST_NAME"]);
                    DDlTreatingDoctor5.DataValueField = Convert.ToString(dt.Columns["SPECIALIST_ID"]);
                    DDlTreatingDoctor5.DataBind();
                }
                else if (strNumber == "6")
                {
                    DDlTreatingDoctor6.DataSource = dt;
                    DDlTreatingDoctor6.DataTextField = Convert.ToString(dt.Columns["SPECIALIST_NAME"]);
                    DDlTreatingDoctor6.DataValueField = Convert.ToString(dt.Columns["SPECIALIST_ID"]);
                    DDlTreatingDoctor6.DataBind();
                }
                else if (strNumber == "7")
                {
                    DDlTreatingDoctor7.DataSource = dt;
                    DDlTreatingDoctor7.DataTextField = Convert.ToString(dt.Columns["SPECIALIST_NAME"]);
                    DDlTreatingDoctor7.DataValueField = Convert.ToString(dt.Columns["SPECIALIST_ID"]);
                    DDlTreatingDoctor7.DataBind();
                }
                else if (strNumber == "8")
                {
                    DDlTreatingDoctor8.DataSource = dt;
                    DDlTreatingDoctor8.DataTextField = Convert.ToString(dt.Columns["SPECIALIST_NAME"]);
                    DDlTreatingDoctor8.DataValueField = Convert.ToString(dt.Columns["SPECIALIST_ID"]);
                    DDlTreatingDoctor8.DataBind();
                }
                else if (strNumber == "9")
                {
                    DDlTreatingDoctor9.DataSource = dt;
                    DDlTreatingDoctor9.DataTextField = Convert.ToString(dt.Columns["SPECIALIST_NAME"]);
                    DDlTreatingDoctor9.DataValueField = Convert.ToString(dt.Columns["SPECIALIST_ID"]);
                    DDlTreatingDoctor9.DataBind();
                }
                else if (strNumber == "10")
                {
                    DDlTreatingDoctor10.DataSource = dt;
                    DDlTreatingDoctor10.DataTextField = Convert.ToString(dt.Columns["SPECIALIST_NAME"]);
                    DDlTreatingDoctor10.DataValueField = Convert.ToString(dt.Columns["SPECIALIST_ID"]);
                    DDlTreatingDoctor10.DataBind();
                }
            }
            if (strNumber == "1")
            {
                DDlTreatingDoctor.Items.Insert(0, "Select Treating Doctor");
                DDlTreatingDoctor.Items[0].Value = "Select Treating Doctor";
            }
            else if (strNumber == "2")
            {
                DDlTreatingDoctor2.Items.Insert(0, "Select Treating Doctor");
                DDlTreatingDoctor2.Items[0].Value = "Select Treating Doctor";
            }
            else if (strNumber == "3")
            {
                DDlTreatingDoctor3.Items.Insert(0, "Select Treating Doctor");
                DDlTreatingDoctor3.Items[0].Value = "Select Treating Doctor";
            }
            else if (strNumber == "4")
            {
                DDlTreatingDoctor4.Items.Insert(0, "Select Treating Doctor");
                DDlTreatingDoctor4.Items[0].Value = "Select Treating Doctor";
            }
            else if (strNumber == "5")
            {
                DDlTreatingDoctor5.Items.Insert(0, "Select Treating Doctor");
                DDlTreatingDoctor5.Items[0].Value = "Select Treating Doctor";
            }
            else if (strNumber == "6")
            {
                DDlTreatingDoctor6.Items.Insert(0, "Select Treating Doctor");
                DDlTreatingDoctor6.Items[0].Value = "Select Treating Doctor";
            }
            else if (strNumber == "7")
            {
                DDlTreatingDoctor7.Items.Insert(0, "Select Treating Doctor");
                DDlTreatingDoctor7.Items[0].Value = "Select Treating Doctor";
            }
            else if (strNumber == "8")
            {
                DDlTreatingDoctor8.Items.Insert(0, "Select Treating Doctor");
                DDlTreatingDoctor8.Items[0].Value = "Select Treating Doctor";
            }
            else if (strNumber == "9")
            {
                DDlTreatingDoctor9.Items.Insert(0, "Select Treating Doctor");
                DDlTreatingDoctor9.Items[0].Value = "Select Treating Doctor";
            }
            else if (strNumber == "10")
            {
                DDlTreatingDoctor10.Items.Insert(0, "Select Treating Doctor");
                DDlTreatingDoctor10.Items[0].Value = "Select Treating Doctor";
            }
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            ObjPreAuthBAL = null;
        }
    }
    private void FillPatientDetails(string pid)
    {
        string hid = Request.QueryString["hid"].ToString();
        string entitycode = Session["entitycode"].ToString();
        DataTable Dt = null;
        ObjPreAuthBAL = new PreAuthBAL();
        objHelperBAL = new HelperBAL();
        try
        {
            Dt = new DataTable();
            Dt = ObjPreAuthBAL.FillPatientDetails(pid, entitycode);
            if (Dt.Rows.Count > 0)
            {
                string PName = Dt.Rows[0]["PNAME"].ToString();
                //    Patient Information
                txtpname.Value = PName;
                if (ddlsex.Items.FindByText(PName) != null)
                {
                    ddlsex.Items.FindByText(PName).Selected = true;
                }
                //txtage.Value = Dt.Rows[0]["PR_AGE"].ToString();// odr["PR_AGE"].ToString();

                //if (DDlage.Items.FindByText(Dt.Rows[0]["PR_AGE_IN"].ToString()) != null)
                //{
                //    DDlage.Items.FindByText(Dt.Rows[0]["PR_AGE_IN"].ToString()).Selected = true;
                //}
                if (ddlsex.Items.FindByText(Dt.Rows[0]["PR_SEX"].ToString()) != null)
                {
                    ddlsex.Items.FindByText(Dt.Rows[0]["PR_SEX"].ToString()).Selected = true;
                }
                if (DdlProvider.Items.FindByValue(Dt.Rows[0]["PR_TPA"].ToString()) != null)
                {
                    DdlProvider.Items.FindByValue(Dt.Rows[0]["PR_TPA"].ToString()).Selected = true;
                }
                fillZone();
                txttpaid.Value = Dt.Rows[0]["PR_TPAID"].ToString();
                TXTIPNum.Value = pid + "-" + hid;
                txtmobile.Value = Dt.Rows[0]["PR_MOBILE"].ToString();

                txtaddr.Value = Dt.Rows[0]["PR_ADD"].ToString();
                CityTB.Text = Dt.Rows[0]["CITY"].ToString();
                CountryTB.Text = Dt.Rows[0]["COUNTRY"].ToString();

                objHelperBAL = new HelperBAL();

                /*if (hidScheme.Value.ToString() != "130543" || hidScheme.Value.Contains("Yashaswini"))
                {
                    if (!objHelperBAL.IsWorkingHoursEnabled(Dt.Rows[0]["PR_TPA"].ToString()))
                    {
                        BtnSubmit.Visible = false;
                    }
                }*/

                string corpid = Dt.Rows[0]["PR_CORP"].ToString();
                //string corpname = "";
                //if (corpid.Length > 3)
                //{
                //    if (Application["AllCorporate"] == null)
                //    {
                //        Application["AllCorporate"] = Helper.GetALLCorporate();
                //    }
                //    if (Application["AllCorporate"] != null)
                //    {
                //        DataTable corpdt = (DataTable)Application["AllCorporate"];
                //        foreach (DataRow row in corpdt.Rows)
                //        {
                //            if (row["entitycode"].ToString().Equals(corpid))
                //            {
                //                corpname = Convert.ToString(row["entityname"]);
                //                if (corpname.Length > 50)
                //                {
                //                    corpname = corpname.Substring(0, 50);
                //                }
                //                txtcorporate.Text = corpname;
                //                break;
                //            }
                //        }
                //    }
                //}
                txtcorporate.Text = "";
                txtEmpName.Value = Dt.Rows[0]["EMPLOYEENAME"].ToString();
                string relation = Dt.Rows[0]["RELATION"].ToString();

                if (relation.Trim().Length > 2 & relation.Contains("|"))
                {
                    string r_code = Convert.ToString(relation.Split('|').GetValue(0));
                    if (DdlRelation.Items.FindByValue(r_code) != null)
                    {
                        DdlRelation.Items.FindByValue(r_code).Selected = true;
                    }
                }
                txtEmpID.Value = Dt.Rows[0]["EMPLOYEEID"].ToString();
                if (DdlInsComp.Items.FindByValue(Dt.Rows[0]["PR_INSURANCE"].ToString()) != null)
                {
                    DdlInsComp.Items.FindByValue(Dt.Rows[0]["PR_INSURANCE"].ToString()).Selected = true;
                }
                txtpolno.Value = Dt.Rows[0]["PR_POLNO"].ToString();
                txtmail.Value = Dt.Rows[0]["PR_MAILID"].ToString();
                PostalCodeTB.Text = Dt.Rows[0]["POSTCODE"].ToString();
                txtcardtype.Text = Dt.Rows[0]["PR_POLTYPE"].ToString();

                // Patient medical Information

                txtailment.Value = Dt.Rows[0]["ADMISSIONAILMENT"].ToString();
                txtdofpail.Value = Dt.Rows[0]["PRESENTAILMENTDURATION"].ToString();
                txtehistory.Value = Dt.Rows[0]["PRESENTAILMENTHISTORY"].ToString();
                txtcfinding.Value = Dt.Rows[0]["CLINICALFINDINGS"].ToString();

                if (Dt.Rows[0]["PRESENRAILMENTCOMPLICATION"].ToString() == "1")
                {
                    rbPredis.Items.FindByValue("Yes").Selected = true;
                }
                else if (Dt.Rows[0]["PRESENRAILMENTCOMPLICATION"].ToString() == "2")
                {
                    rbPredis.Items.FindByValue("No").Selected = true;
                }
                else
                {
                    rbPredis.Items.FindByValue("Not Mentioned").Selected = true;
                }

                txtpdiagnosis1.Text = Dt.Rows[0]["PDD1"].ToString();
                txtpdiagnosis2.Text = Dt.Rows[0]["PDD2"].ToString();
                TxtICD1.Text = Dt.Rows[0]["ICD1"].ToString();
                TxtICD2.Text = Dt.Rows[0]["ICD2"].ToString();

                txtinvest.Value = Dt.Rows[0]["INVESTIGATIONS"].ToString();
                txtintensive.Value = Dt.Rows[0]["IC"].ToString();
                txtmedical.Value = Dt.Rows[0]["MEDICALMGM"].ToString();
                txtsmanage.Value = Dt.Rows[0]["SURGICALMGM"].ToString();
                txtprothers.Value = Dt.Rows[0]["OTHERS"].ToString();
                TxtCPT1.Text = Dt.Rows[0]["CPT1"].ToString();
                TxtCPT2.Text = Dt.Rows[0]["CPT2"].ToString();
                TxtCPT3.Text = Dt.Rows[0]["CPT3"].ToString();
                TxtCPT4.Text = Dt.Rows[0]["CPT4"].ToString();
                TxtCPT5.Text = Dt.Rows[0]["CPT5"].ToString();
                txtBP.Text = Dt.Rows[0]["BP"].ToString();
                txtCVS.Text = Dt.Rows[0]["CVS"].ToString();
                txtPA.Text = Dt.Rows[0]["PA"].ToString();
                txtRS.Text = Dt.Rows[0]["RS"].ToString();
                rbHT.ClearSelection();
                if (rbHT.Items.FindByValue(Dt.Rows[0]["HT"].ToString()) != null)
                {
                    rbHT.Items.FindByValue(Dt.Rows[0]["HT"].ToString()).Selected = true;
                }
                rbDiabetic.ClearSelection();
                if (rbDiabetic.Items.FindByValue(Dt.Rows[0]["DIABETIC"].ToString()) != null)
                {
                    rbDiabetic.Items.FindByValue(Dt.Rows[0]["DIABETIC"].ToString()).Selected = true;
                }
                rbHeart.ClearSelection();
                if (rbHeart.Items.FindByValue(Dt.Rows[0]["HEART"].ToString()) != null)
                {
                    rbHeart.Items.FindByValue(Dt.Rows[0]["HEART"].ToString()).Selected = true;
                }
                rbAsthama.ClearSelection();
                if (rbAsthama.Items.FindByValue(Dt.Rows[0]["ASTHAMA"].ToString()) != null)
                {
                    rbAsthama.Items.FindByValue(Dt.Rows[0]["ASTHAMA"].ToString()).Selected = true;
                }
                rbDiseases.ClearSelection();
                if (rbDiseases.Items.FindByValue(Dt.Rows[0]["OTHDISEASES"].ToString()) != null)
                {
                    rbDiseases.Items.FindByValue(Dt.Rows[0]["OTHDISEASES"].ToString()).Selected = true;
                }
                txtHT.Text = Dt.Rows[0]["HTDESC"].ToString();
                txtDiabetic.Text = Dt.Rows[0]["DIABETICDESC"].ToString();
                txtHeart.Text = Dt.Rows[0]["HEARTDESC"].ToString();
                txtAsthama.Text = Dt.Rows[0]["ASTHAMADESC"].ToString();
                txtDiseases.Text = Dt.Rows[0]["OTHDISEASESDESC"].ToString();
                txtg.Value = Dt.Rows[0]["G"].ToString();
                txtp.Value = Dt.Rows[0]["P"].ToString();
                txtl.Value = Dt.Rows[0]["L"].ToString();
                txta.Value = Dt.Rows[0]["A"].ToString();
                txtlmp.Value = Dt.Rows[0]["LMP"].ToString();
                txtedd.Value = Dt.Rows[0]["EDD"].ToString();
                if (ddlexpected.Items.FindByText(Dt.Rows[0]["EXPECTED"].ToString()) != null)
                {
                    ddlexpected.Items.FindByText(Dt.Rows[0]["EXPECTED"].ToString()).Selected = true;
                }
                txtinjuri.Value = Dt.Rows[0]["INJURYCAUSE"].ToString();
                txtinjurydate.Text = Dt.Rows[0]["ACCIDENTDATE"].ToString().Replace("12:00:00 AM", "");
                rbDrugsIntox.ClearSelection();
                if (rbDrugsIntox.Items.FindByValue(Dt.Rows[0]["DRUGSINTOXICATION"].ToString()) != null)
                {
                    rbDrugsIntox.Items.FindByValue(Dt.Rows[0]["DRUGSINTOXICATION"].ToString()).Selected = true;
                }
                rbDocCer.ClearSelection();
                if (rbDocCer.Items.FindByValue(Dt.Rows[0]["DOCCERTIFICATE"].ToString()) != null)
                {
                    rbDocCer.Items.FindByValue(Dt.Rows[0]["DOCCERTIFICATE"].ToString()).Selected = true;
                }
                CultureInfo culture = new CultureInfo("ru-RU");
                string admdate = Dt.Rows[0]["PADMITDATE"].ToString().Replace("12:00:00 AM", "").Trim();
                DateTime dt = Convert.ToDateTime(admdate);
                admdate = dt.ToString("dd/MM/yyyy");
                txtFromDate.Value = admdate;

                txtToDate.Value = Dt.Rows[0]["EXPDISCHARGEDATE"].ToString().Replace("12:00:00 AM", "");
                txtVehicleNo.Text = Dt.Rows[0]["VEHICLE_NO"].ToString();
                TxtInsuraceDet.Value = Dt.Rows[0]["INSURANCE_DETAILS"].ToString();
                admdate = Dt.Rows[0]["EXPDISCHARGEDATE"].ToString().Replace("12:00:00 AM", "").Trim();
                dt = Convert.ToDateTime(admdate);
                admdate = dt.ToString("dd/MM/yyyy");
                txtToDate.Value = admdate;
                TxtDocName.Text = Dt.Rows[0]["consultant"].ToString();
                txtregno.Value = Dt.Rows[0]["REGNO"].ToString();
                txtdphone.Value = Dt.Rows[0]["MOBILE"].ToString();

                RadioButtonList1.Items.Add("SUBMITTED");
                RadioButtonList1.Items.Add("EMERGENCY");
                //RadioButtonList1.Items.AddRange(objHelperBAL.GetPreauthRequestType());

                string[] StrArray = new string[3];
                StrArray = ObjPreAuthBAL.RoomDeatils(pid, entitycode);
                if (StrArray != null)
                {
                    //TxtRoomType.Value = StrArray[0].ToString();
                    if (ddlRoomType.Items.FindByText(StrArray[0].ToString()).Selected)
                    {
                        ddlRoomType.Items.FindByText(StrArray[0].ToString()).Selected = true;
                    }
                    else
                    {
                        ddlRoomType.Items.Add(StrArray[0].ToString());
                        ddlRoomType.Items.FindByText(StrArray[0].ToString()).Selected = true;
                    }
                    TxtRoomNo.Text = StrArray[1].ToString();
                    TxtBedNo.Text = StrArray[2].ToString();
                }

            }
        }
        finally
        {
            if (Dt != null) { Dt.Dispose(); }
            ObjPreAuthBAL = null;
        }
    }

    private void UpdateToDataBase()
    {
        objPatientInfoDetailsBO = new PatientInfoDetailsBO();
        objPatientMedicalDetailBO = new PatientMedicalDetailBO();
        objHospitalDetailsBO = new HospitalDetailsBO();
        objTPADetailsBO = new TPADetailsBO();
        objPPNPatientAdditionalInfoBO = new PPNPatientAdditionalInfoBO();
        ObjPreAuthBAL = new PreAuthBAL();
        objHelperDateUI = new HelperDateUI();
        objHelperBAL = new HelperBAL();
        BrowserBO objBrowserBO = null;
        bool isRedirect = false;
        string message = "";

        try
        {
            string timediff = "";
            String refno = ViewState["refno"].ToString();// Convert.ToString(Request.QueryString["refno"]);
            string hospCode = Convert.ToString(Session["entitycode"]);
            string requestDT = DateTime.Now.ToString();
            bool emailSend = false;
            string tpaname = DdlProvider.SelectedItem.Text;
            string TPACode = DdlProvider.SelectedValue;
            string hospName = Convert.ToString(Session["entityName"]);
            string Userid = Convert.ToString(Session["userid"]);
            string pname = txtpname.Value.Trim();
            string packagename = "";
            string packagerate = "";
            string tpazone = DDLtpaZone.SelectedItem.Text.Trim();
            string dispensary = "";

            if (Cache["AllCGHSData"] == null)
            {
                objHelperBAL.GetCGHSECHSData();
            }
            DataTable CghsDT = (DataTable)Cache["AllCGHSData"];
            foreach (DataRow row in CghsDT.Rows)
            {
                if ((row["CGHSCODE"].ToString().Contains(TPACode)) && (row["ZONE"].ToString().Equals(tpazone)))
                {
                    dispensary = row["CGHSCODE"].ToString();
                    break;
                }
            }

            decimal valSastShare = txtSASTShare.Value.Trim().Length > 0 ? Convert.ToDecimal(txtSASTShare.Value) : 0;
            if (valSastShare <= 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('SAST Share is zero. Please clear and Resubmit !!');", true);
                return;
            }

            string to = txtmail.Value.Trim();
            string tomobile = txtmobile.Value.Trim();

            # region infoInsert Parameters

            string appamnt = "";
            string address = txtaddr.Value.Trim();
            if (address.Length > 75)
            {
                address = address.Substring(0, 75);
            }
            string pdiag1 = txtpdiagnosis1.Text.Trim();
            if (pdiag1.Length > 200)
            {
                pdiag1 = pdiag1.Substring(0, 200);
            }
            string pdiag2 = txtpdiagnosis2.Text.Trim();
            if (pdiag2.Length > 200)
            {
                pdiag2 = pdiag2.Substring(0, 200);
            }
            string casesheet = txtcasheet.Value.Trim();
            if (casesheet.Length > 1000)
            {
                casesheet = casesheet.Substring(0, 1000);
            }
            string causeinjury = txtinjuri.Value.Trim();
            if (causeinjury.Length > 150)
            {
                causeinjury = causeinjury.Substring(0, 150);
            }
            objPatientInfoDetailsBO.PR_NAME = pname;
            objPatientInfoDetailsBO.PR_SEX = ddlsex.SelectedItem.Text;
            objPatientInfoDetailsBO.PR_CORP = txtcorporate.Text.Trim();
            objPatientInfoDetailsBO.PR_CORPID = txtEmpID.Value.Trim();
            objPatientInfoDetailsBO.PR_TPA = tpaname;
            if (txtScheme.Value.Contains("Hutti Suvarna Arogya Yojane") || txtScheme.Value.Contains("Jyothi Sanjeevini"))
            {
                objPatientInfoDetailsBO.PR_TPAID = txtUID.Value.Trim();
            }
            else
            {
                objPatientInfoDetailsBO.PR_TPAID = txttpaid.Value.Trim();
                if (String.IsNullOrEmpty(txttpaid.Value))
                {
                    objPatientInfoDetailsBO.PR_TPAID = hidKGId.Value;
                }
            }


            objPatientInfoDetailsBO.PR_MOBILE = txtmobile.Value.Trim();
            objPatientMedicalDetailBO.IP_OPNO = TXTIPNum.Value.Trim();
            objPatientInfoDetailsBO.PR_POLTYPE = txtcardtype.Text.Trim();
            objPatientInfoDetailsBO.PR_POLNO = txtpolno.Value.Trim();
            objPatientInfoDetailsBO.USERID = Userid;
            objPatientInfoDetailsBO.DATETIME1 = requestDT;
            objPatientInfoDetailsBO.PR_ADD = address;
            objPatientInfoDetailsBO.PR_MAILID = txtmail.Value.Trim();
            objPatientInfoDetailsBO.EMPLOYEENAME = txtEmpName.Value.Trim();

            //Changed TextBox Input to DropDwon Driven : 'Relation'
            string relation = "";
            if (DdlRelation.SelectedIndex > 0)
            {
                relation = DdlRelation.SelectedItem.Value + "|" + DdlRelation.SelectedItem.Text;
            }
            objPatientInfoDetailsBO.RELATION = relation;
            objPatientInfoDetailsBO.TPACODE = TPACode;
            objPatientInfoDetailsBO.PR_AGE = txtage.Value.Trim() + " " + DDlage.SelectedItem.Text;
            objPatientInfoDetailsBO.CITY = CityTB.Text.Trim();
            objPatientInfoDetailsBO.COUNTRY = CountryTB.Text.Trim();
            objPatientInfoDetailsBO.POSTCODE = PostalCodeTB.Text.Trim();
            objPatientInfoDetailsBO.TPAZONE = DDLtpaZone.SelectedItem.Text;

            string inscompcode = "";
            if (DdlInsComp.SelectedIndex > 0)
            {
                inscompcode = DdlInsComp.SelectedValue;
            }
            objPatientInfoDetailsBO.PR_INSCOMP = inscompcode;

            if (txtDateReportingNWH.Value.Trim().Length > 5)
            {
                objPatientInfoDetailsBO.DATE_REPORTING_NWH = objHelperDateUI.IndiaToUS(txtDateReportingNWH.Value).ToString();
            }
            else
            {
                objPatientInfoDetailsBO.DATE_REPORTING_NWH = "";
            }
            objPatientInfoDetailsBO.MARITAL_STATUS = ddlMaritalStatus.SelectedItem.Text;
            if (ddlChildYesNo.SelectedItem.Value.Equals("Y"))
            {
                objPatientInfoDetailsBO.IS_CHILD = "1";
            }
            else
            {
                objPatientInfoDetailsBO.IS_CHILD = "0";
            }
            if (txtDateOfBirth.Value.Trim().Length > 5)
            {
                objPatientInfoDetailsBO.DATE_OF_BIRTH = objHelperDateUI.IndiaToUS(txtDateOfBirth.Value).ToString();
            }
            else
            {
                objPatientInfoDetailsBO.DATE_OF_BIRTH = "";
            }
            if (ddlReferrer.SelectedItem.Text != "Select Referrer Type")
            {
                objPatientInfoDetailsBO.REFERAL_TYPE = ddlReferrer.SelectedItem.Text;
            }
            if (txtreferaldate.Value.Trim().Length > 5)
            {
                objPatientInfoDetailsBO.DATE_OF_REFERAL = objHelperDateUI.IndiaToUS(txtreferaldate.Value).ToString();
            }
            else
            {
                objPatientInfoDetailsBO.DATE_OF_REFERAL = "";
            }
            objPatientInfoDetailsBO.REFERRER_REMARKS = txtReferrerRemarks.Text;
            objPatientInfoDetailsBO.REFERRER_ID = TxtReferalId.Text;

            objPatientInfoDetailsBO.DEPARTMENT = txtDepartment.Value;
            objPatientInfoDetailsBO.DESIGNATION = txtDesignation.Value;
            objPatientInfoDetailsBO.BASICPAY = (txtBasicpay.Value.Length == 0 ? 0 : Convert.ToDecimal(txtBasicpay.Value));
            objPatientInfoDetailsBO.UID_NUMBER = txtUID.Value;

            objPatientInfoDetailsBO.HEALTH_SCHEME = txtScheme.Value;
            objPatientInfoDetailsBO.SCHEMEID = hidScheme.Value;
            objPatientInfoDetailsBO.EntitledAmount = (hidEntitledAmount.Value.Trim().Length == 0 ? 0 : Convert.ToDecimal(hidEntitledAmount.Value));
            if (Txt_FamilyHeadDob.Value.Trim().Length > 5)
            {
                objPatientInfoDetailsBO.FamilyHeadDob = objHelperDateUI.IndiaToUS(Txt_FamilyHeadDob.Value).ToString();
            }
            else
            {
                objPatientInfoDetailsBO.FamilyHeadDob = "";
            }
            if (hdn_isCovid.Value != string.Empty)
                objPPNPatientAdditionalInfoBO.IsCovidCase = Convert.ToInt32(hdn_isCovid.Value);
            else
                objPPNPatientAdditionalInfoBO.IsCovidCase = 0;

            objPPNPatientAdditionalInfoBO.Covid_Ref_Id = txtCovidRefId.Text;
            objPPNPatientAdditionalInfoBO.National_Identity_Type = txtNatIdType.Text;
            objPPNPatientAdditionalInfoBO.National_Identity_No = txtNatIdNo.Text;
            objPPNPatientAdditionalInfoBO.ScanType = rbScanType.SelectedValue;
            objPPNPatientAdditionalInfoBO.BodyParts = ddlbodyparts.SelectedItem.Text;

            # endregion

            # region mediInsert Parameters
            string anypredis = Convert.ToString(rbPredis.SelectedValue) + "-" + TxtComplication.Text.Trim();
            objPatientMedicalDetailBO.REFNO = Convert.ToString(refno);
            objPatientMedicalDetailBO.ADAILMENT = txtailment.Value.Trim();
            objPatientMedicalDetailBO.DURADALIMENT = txtdofpail.Value.Trim();
            objPatientMedicalDetailBO.EARHISOFAILMENT = txtehistory.Value.Trim();
            objPatientMedicalDetailBO.RELAVENTCLINFIND = txtcfinding.Value.Trim();
            objPatientMedicalDetailBO.ANYPREDIS = anypredis;
            objPatientMedicalDetailBO.PDIAGNOSIS1 = pdiag1;
            objPatientMedicalDetailBO.ICD1 = TxtICD1.Text.Trim();
            objPatientMedicalDetailBO.PDIAGNOSIS2 = pdiag2;
            objPatientMedicalDetailBO.ICD2 = TxtICD2.Text.Trim();
            objPatientMedicalDetailBO.INVESTIGATION = txtinvest.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE1 = TxtCPT1.Text.Trim();
            objPatientMedicalDetailBO.INTENSIVECARE = txtintensive.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE2 = TxtCPT2.Text.Trim();
            objPatientMedicalDetailBO.MEDICALMANGEMENT = txtmedical.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE3 = TxtCPT3.Text.Trim();
            objPatientMedicalDetailBO.SURGICALMANAGEMENT = txtsmanage.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE4 = TxtCPT4.Text.Trim();
            objPatientMedicalDetailBO.PROPOSEDOTHERS = txtprothers.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE5 = TxtCPT5.Text.Trim();
            //objPatientMedicalDetailBO.BP = txtBP.Text.Trim();
            string bp = txtBP.Text.Trim() + "/" + txtBP2.Text.Trim();
            objPatientMedicalDetailBO.BP = bp;

            objPatientMedicalDetailBO.CSV = txtCVS.Text.Trim();
            objPatientMedicalDetailBO.PA = txtPA.Text.Trim();
            objPatientMedicalDetailBO.RS = txtRS.Text.Trim();
            string hyperten = Convert.ToString(rbHT.SelectedValue) + "-" + txtHT.Text.Trim();
            if (hyperten.Length > 200)
            {
                hyperten = hyperten.Substring(0, 200);
            }
            objPatientMedicalDetailBO.HYPERTENSION = hyperten;
            string diabetics = Convert.ToString(rbDiabetic.SelectedValue) + "-" + txtDiabetic.Text.Trim();
            objPatientMedicalDetailBO.DIABETICS = diabetics;
            string heart = Convert.ToString(rbHeart.SelectedValue) + "-" + txtHeart.Text.Trim();
            objPatientMedicalDetailBO.HEARTDISEASE = heart;
            string copd = Convert.ToString(rbCOPD.SelectedValue) + "-" + txtcopd.Text.Trim();
            objPatientMedicalDetailBO.COPD = copd;
            string asthma = Convert.ToString(rbAsthama.SelectedValue) + "-" + txtAsthama.Text.Trim();
            objPatientMedicalDetailBO.ASTHMA = asthma;
            string std = Convert.ToString(rbSTD.SelectedValue) + "-" + txtstd.Text.Trim();
            objPatientMedicalDetailBO.STD = std;
            string others = Convert.ToString(rbDiseases.SelectedValue) + "-" + txtDiseases.Text.Trim();
            if (others.Length > 100)
            {
                others = others.Substring(0, 100);
            }
            string alcohol = Convert.ToString(rbDrugsIntox.SelectedValue) + "-" + txtAlcoholDrug.Text.Trim();
            objPatientMedicalDetailBO.PREOTHERS = others;
            objPatientMedicalDetailBO.CAUSEOFINJURY = causeinjury;
            objPatientMedicalDetailBO.DATEOFINJURY = txtinjurydate.Text.Trim();
            objPatientMedicalDetailBO.FIR = Convert.ToString(rbDocCer.SelectedValue);
            objPatientMedicalDetailBO.ALCOHOL_DRUGS = alcohol;
            objPatientMedicalDetailBO.G = txtg.Value.Trim();
            objPatientMedicalDetailBO.P = txtp.Value.Trim();
            objPatientMedicalDetailBO.L = txtl.Value.Trim();
            objPatientMedicalDetailBO.A = txta.Value.Trim();
            objPatientMedicalDetailBO.LMP = txtlmp.Value.Trim();
            objPatientMedicalDetailBO.EDD = txtedd.Value.Trim();
            objPatientMedicalDetailBO.EXPECTED = Convert.ToString(ddlexpected.SelectedItem.Text);
            objPatientMedicalDetailBO.TREATMENT_TYPE = rbtnTreatementType.SelectedItem.Text;
            objPatientMedicalDetailBO.TEMPERATURE = txtTemperature.Text;
            objPatientMedicalDetailBO.VEHICLE_NO = txtVehicleNo.Text;
            objPatientMedicalDetailBO.INSURANCE_DETAILS = TxtInsuraceDet.Value;

            # endregion

            int hist = 1;
            string addate = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;

            string roomno = TxtRoomNo.Text.Trim().Replace("|", "");
            string bedno = TxtBedNo.Text.Trim().Replace("|", "");
            //string roomtype = TxtRoomType.Value.Trim().Replace("|", "") + "|" + roomno + "|" + bedno;
            string roomtype = ddlRoomType.SelectedItem.Text.Replace("|", "") + "|" + roomno + "|" + bedno;
            if (roomtype.Length > 50)
            {
                roomtype = roomtype.Substring(0, 50);
            }
            objHospitalDetailsBO.ADATE = addate;
            objHospitalDetailsBO.DDATE = txtToDate.Value.Trim();
            objHospitalDetailsBO.ROOMTYPE = roomtype;


            //string doctor = Hidspecialist.Value;
            //objHospitalDetailsBO.TREATDOCTOR = TxtDocName.Text.Trim();            // changed on 05/03/2013 santhosh
            objHospitalDetailsBO.TREATDOCTOR = DDlTreatingDoctor.SelectedItem.Text.Trim();
            objHospitalDetailsBO.HOSPREQUEST = RadioButtonList1.SelectedItem.Text;
            //if (objHospitalDetailsBO.HOSPREQUEST.Trim().Length < 1)
            //{
            //    objHospitalDetailsBO.HOSPREQUEST = "SUBMITTED";
            //}



            objHospitalDetailsBO.DOCPHNNO = txtdphone.Value.Trim();
            objHospitalDetailsBO.DURSTAY = txtdurstay.Value.Trim();
            objHospitalDetailsBO.PATIENTID = txtregno.Value.Trim();
            objHospitalDetailsBO.IMPLANTNAME = TxtImplantName.Text.Trim();
            objHospitalDetailsBO.ROOMRENT = txtrrent.Value.Trim();
            objHospitalDetailsBO.DOCFEES = txtdfee.Value.Trim();
            objHospitalDetailsBO.MEDICINE = txtmedicine.Value.Trim();
            objHospitalDetailsBO.INVCHARGES = txticharge.Value.Trim();
            objHospitalDetailsBO.SEREXPENCIES = txtexpen.Value.Trim();
            objHospitalDetailsBO.OTHERS = txtothers.Value.Trim();
            packagename = "";
            packagerate = "";
            if (TxtPackage.Text.Trim().Length > 3)
            {
                //if (TxtSelrate.Value.Trim().Length > 0)
                //{
                packagename = TxtPackage.Text.Trim();
                packagerate = TxtSelrate.Value.Trim();
                //}
            }
            objHospitalDetailsBO.PACKAGE_PRO = packagename;
            objHospitalDetailsBO.PACKAGE_RATE = packagerate;
            objHospitalDetailsBO.NoOfPackageCycle1 = Convert.ToInt32(txtNoOfCyclePkg1.Text);
            packagename = "";
            packagerate = "";
            objHospitalDetailsBO.TREATMENTCOST = txttcost.Value.Trim();
            objHospitalDetailsBO.TCINWORDS = HidCostWords.Value.Trim();
            objHospitalDetailsBO.CASESHEET = casesheet;
            objHospitalDetailsBO.HOSPNAME = hospName;
            objHospitalDetailsBO.HOSPCLAIMREQ = "UNSUBMITTED";
            objHospitalDetailsBO.HIST_TABLE_SIZE = hist.ToString();
            if (txtExpectedDateSurgery.Value.Trim().Length > 5)
            {
                objHospitalDetailsBO.EXPECTED_DATE_SURGERY = objHelperDateUI.IndiaToUS(txtExpectedDateSurgery.Value).ToString();
            }
            else
            {
                objHospitalDetailsBO.EXPECTED_DATE_SURGERY = "";
            }
            string CounselingRemarks = txtCounselingRemarks.Value.Trim();
            if (CounselingRemarks.Length > 500)
            {
                CounselingRemarks = CounselingRemarks.Substring(0, 500);
            }
            objHospitalDetailsBO.COUNSELING_DOCTOR_REMARKS = CounselingRemarks;
            if (txtICUStay.Value.Trim().Length == 0)
            {
                objHospitalDetailsBO.DURATION_STAY_ICU = 0;
            }
            else
            {
                objHospitalDetailsBO.DURATION_STAY_ICU = Convert.ToInt32(txtICUStay.Value);
            }
            if (txtRoomStay.Value.Trim().Length == 0)
            {
                objHospitalDetailsBO.DURATION_STAY_ROOM = 0;
            }
            else
            {
                objHospitalDetailsBO.DURATION_STAY_ROOM = Convert.ToInt32(txtRoomStay.Value);
            }
            //if (ddlDoctQualifiation.SelectedItem.Text == "")
            //{
            //    objHospitalDetailsBO.DOCT_QUALIFICATION = "";
            //}
            //else
            //{
            //    objHospitalDetailsBO.DOCT_QUALIFICATION = ddlDoctQualifiation.SelectedItem.Text;
            //}
            // By Madheshwar(For Treatment Doctor)
            objHospitalDetailsBO.DOCT_QUALIFICATION = ddlDoctQualifiation.Value;
            objHospitalDetailsBO.FMSDOA = hdnfmsdoa.Value;
            #region TreatmentDoctors Releated Parameters
            if (TxtHidRebind1.Value.Length > 0)
            {
                if (DDlTreatingDoctor2.SelectedItem.Value.Length > 0)
                {
                    objHospitalDetailsBO.TREATMENTDOC2 = Convert.ToInt32(DDlTreatingDoctor2.SelectedItem.Value);
                }
                else
                    objHospitalDetailsBO.TREATMENTDOC2 = 0;
            }
            else
                objHospitalDetailsBO.TREATMENTDOC2 = 0;
            if (TxtHidRebind2.Value.Length > 0)
            {
                if (DDlTreatingDoctor3.SelectedItem.Value.Length > 0)
                {
                    objHospitalDetailsBO.TREATMENTDOC3 = Convert.ToInt32(DDlTreatingDoctor3.SelectedItem.Value);
                }
                else
                    objHospitalDetailsBO.TREATMENTDOC3 = 0;
            }
            else
                objHospitalDetailsBO.TREATMENTDOC3 = 0;
            if (TxtHidRebind3.Value.Length > 0)
            {
                if (DDlTreatingDoctor4.SelectedItem.Value.Length > 0)
                {
                    objHospitalDetailsBO.TREATMENTDOC4 = Convert.ToInt32(DDlTreatingDoctor4.SelectedItem.Value);
                }
                else
                    objHospitalDetailsBO.TREATMENTDOC4 = 0;
            }
            else
                objHospitalDetailsBO.TREATMENTDOC4 = 0;
            if (TxtHidRebind4.Value.Length > 0)
            {
                if (DDlTreatingDoctor5.SelectedItem.Value.Length > 0)
                {
                    objHospitalDetailsBO.TREATMENTDOC5 = Convert.ToInt32(DDlTreatingDoctor5.SelectedItem.Value);
                }
                else
                    objHospitalDetailsBO.TREATMENTDOC5 = 0;
            }
            else
                objHospitalDetailsBO.TREATMENTDOC5 = 0;
            if (TxtHidRebind6.Value.Length > 0)
            {
                if (DDlTreatingDoctor6.SelectedItem.Value.Length > 0)
                {
                    objHospitalDetailsBO.TREATMENTDOC6 = Convert.ToInt32(DDlTreatingDoctor6.SelectedItem.Value);
                }
                else
                    objHospitalDetailsBO.TREATMENTDOC6 = 0;
            }
            else
                objHospitalDetailsBO.TREATMENTDOC6 = 0;
            if (TxtHidRebind7.Value.Length > 0)
            {
                if (DDlTreatingDoctor7.SelectedItem.Value.Length > 0)
                {
                    objHospitalDetailsBO.TREATMENTDOC7 = Convert.ToInt32(DDlTreatingDoctor7.SelectedItem.Value);
                }
                else
                    objHospitalDetailsBO.TREATMENTDOC7 = 0;
            }
            else
                objHospitalDetailsBO.TREATMENTDOC7 = 0;
            if (TxtHidRebind8.Value.Length > 0)
            {
                if (DDlTreatingDoctor8.SelectedItem.Value.Length > 0)
                {
                    objHospitalDetailsBO.TREATMENTDOC8 = Convert.ToInt32(DDlTreatingDoctor8.SelectedItem.Value);
                }
                else
                    objHospitalDetailsBO.TREATMENTDOC8 = 0;
            }
            else
                objHospitalDetailsBO.TREATMENTDOC8 = 0;
            if (TxtHidRebind9.Value.Length > 0)
            {
                if (DDlTreatingDoctor9.SelectedItem.Value.Length > 0)
                {
                    objHospitalDetailsBO.TREATMENTDOC9 = Convert.ToInt32(DDlTreatingDoctor9.SelectedItem.Value);
                }
                else
                    objHospitalDetailsBO.TREATMENTDOC9 = 0;
            }
            else
                objHospitalDetailsBO.TREATMENTDOC9 = 0;
            if (TxtHidRebind10.Value.Length > 0)
            {
                if (DDlTreatingDoctor10.SelectedItem.Value.Length > 0)
                {
                    objHospitalDetailsBO.TREATMENTDOC10 = Convert.ToInt32(DDlTreatingDoctor10.SelectedItem.Value);
                }
                else
                    objHospitalDetailsBO.TREATMENTDOC10 = 0;
            }
            else
                objHospitalDetailsBO.TREATMENTDOC10 = 0;
            objHospitalDetailsBO.DOCREGNO2 = txtregno2.Value;
            objHospitalDetailsBO.DOCREGNO3 = txtregno3.Value;
            objHospitalDetailsBO.DOCREGNO4 = txtregno4.Value;
            objHospitalDetailsBO.DOCREGNO5 = txtregno5.Value;
            objHospitalDetailsBO.DOCREGNO6 = txtregno6.Value;
            objHospitalDetailsBO.DOCREGNO7 = txtregno7.Value;
            objHospitalDetailsBO.DOCREGNO8 = txtregno8.Value;
            objHospitalDetailsBO.DOCREGNO9 = txtregno9.Value;
            objHospitalDetailsBO.DOCREGNO10 = txtregno10.Value;

            objHospitalDetailsBO.DOCQUIL2 = ddlDoctQualifiation2.Value;
            objHospitalDetailsBO.DOCQUIL3 = ddlDoctQualifiation3.Value;
            objHospitalDetailsBO.DOCQUIL4 = ddlDoctQualifiation4.Value;
            objHospitalDetailsBO.DOCQUIL5 = ddlDoctQualifiation5.Value;
            objHospitalDetailsBO.DOCQUIL6 = ddlDoctQualifiation6.Value;
            objHospitalDetailsBO.DOCQUIL7 = ddlDoctQualifiation7.Value;
            objHospitalDetailsBO.DOCQUIL8 = ddlDoctQualifiation8.Value;
            objHospitalDetailsBO.DOCQUIL9 = ddlDoctQualifiation9.Value;
            objHospitalDetailsBO.DOCQUIL10 = ddlDoctQualifiation10.Value;
            objHospitalDetailsBO.DOCMOBNO2 = txtdphone2.Value;
            objHospitalDetailsBO.DOCMOBNO3 = txtdphone3.Value;
            objHospitalDetailsBO.DOCMOBNO4 = txtdphone4.Value;
            objHospitalDetailsBO.DOCMOBNO5 = txtdphone5.Value;
            objHospitalDetailsBO.DOCMOBNO6 = txtdphone6.Value;
            objHospitalDetailsBO.DOCMOBNO7 = txtdphone7.Value;
            objHospitalDetailsBO.DOCMOBNO8 = txtdphone8.Value;
            objHospitalDetailsBO.DOCMOBNO9 = txtdphone9.Value;
            objHospitalDetailsBO.DOCMOBNO10 = txtdphone10.Value;
            #endregion
            # region tpaInsert Parameters

            string ap = "0";

            objTPADetailsBO.PREAUTHSTATUS = RadioButtonList1.SelectedItem.Text;
            objTPADetailsBO.EmergencyType = ddlEmergencyType.SelectedItem.Text;
            objTPADetailsBO.EmergencyTypeOthers = txtEmergencyOthers.Value.Trim();
            //if (objTPADetailsBO.PREAUTHSTATUS.Trim().Length < 1)
            //{
            //    objTPADetailsBO.PREAUTHSTATUS = "SUBMITTED";
            //}

            objTPADetailsBO.HOSPCODE = hospCode;
            objTPADetailsBO.CLAIMSTATUS = "UNSUBMITTED";
            objTPADetailsBO.APPAMOUNT = ap;
            objTPADetailsBO.TOTALAPPAMOUNT = ap;
            objTPADetailsBO.BasicPackagerate = txtBasicPackagerate.Value.Trim().Length > 0 ? Convert.ToDecimal(txtBasicPackagerate.Value) : 0;
            objTPADetailsBO.TotalPackageRate = txtTotalPackageRate.Value.Trim().Length > 0 ? Convert.ToDecimal(txtTotalPackageRate.Value) : 0;
            objTPADetailsBO.SASTShareAmount = txtSASTShare.Value.Trim().Length > 0 ? Convert.ToDecimal(txtSASTShare.Value) : 0;
            objTPADetailsBO.BeneficiaryShare = txtBeneficiaryShare.Value.Trim().Length > 0 ? Convert.ToDecimal(txtBeneficiaryShare.Value) : 0;
            if (txtCardIssueDate.Value.Trim().Length < 6)
            {
                objPatientInfoDetailsBO.TOKEN_VAL = "";
            }
            else
            {
                objPatientInfoDetailsBO.TOKEN_VAL = objHelperDateUI.IndiaToUS(txtCardIssueDate.Value.Trim()).ToString();
            }
            //added on 25-09-2024
            if (hidScheme.Value == "130562")
            {
                objTPADetailsBO.BeneficiaryShare = 0;
                objTPADetailsBO.SASTShareAmount = 0;
                objTPADetailsBO.NHMShare = txtSASTShare.Value.Trim().Length > 0 ? Convert.ToDecimal(txtSASTShare.Value) : 0;
            }


            // New Fields
            if (ddlPkgCategory1.SelectedIndex > 0)
            {
                objHospitalDetailsBO.PKG_CATEGORY1 = ddlPkgCategory1.SelectedItem.Text.Trim();
            }
            //added on 24-06-2022
            if (chkbxAccidentVictims.Checked)
            {
                objPPNPatientAdditionalInfoBO.AccidentVictim = "1";
            }

            else objPPNPatientAdditionalInfoBO.AccidentVictim = "0";//ended
            if (chkbxAcidVictims.Checked)
            {
                objPPNPatientAdditionalInfoBO.AcidVictim = "1";
            }
            else
            { objPPNPatientAdditionalInfoBO.AcidVictim = "0"; }
            objPPNPatientAdditionalInfoBO.ABHAAddress = txtAbhaaddress.Value;
            objPPNPatientAdditionalInfoBO.ABHANumber = txtAbhanumber.Value;


            objPPNPatientAdditionalInfoBO.ORS_ID = TxtReferalId.Text.Trim();
            objPPNPatientAdditionalInfoBO.ORS_Ref_from_Hosp = txtReferredFm.Text;

            objPPNPatientAdditionalInfoBO.MEMBCATEGORY = DdlMembCategory.SelectedItem.Text;
            objPPNPatientAdditionalInfoBO.EMPCATEGORY = "";
            objPPNPatientAdditionalInfoBO.DISTRICT = TxtDistrict.Text.Trim();
            objPPNPatientAdditionalInfoBO.STATE = TxtState.Text.Trim();
            objPPNPatientAdditionalInfoBO.DOCSPECIALITY = "";
            packagename = "";
            packagerate = "";
            if (ddlPkgCategory2.SelectedIndex > 0)
            {
                objPPNPatientAdditionalInfoBO.PKG_CATEGORY2 = ddlPkgCategory2.SelectedItem.Text.Trim();
            }
            if (TxtPackage1.Text.Trim().Length > 3)
            {
                if (TxtSelrate1.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage1.Text.Trim();
                    packagerate = TxtSelrate1.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC2 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE2 = packagerate;
            objPPNPatientAdditionalInfoBO.NoOfPackageCycle2 = Convert.ToInt32(txtNoOfCyclePkg2.Text);
            packagename = "";
            packagerate = "";
            if (ddlPkgCategory3.SelectedIndex > 0)
            {
                objPPNPatientAdditionalInfoBO.PKG_CATEGORY3 = ddlPkgCategory3.SelectedItem.Text.Trim();
            }
            if (TxtPackage2.Text.Trim().Length > 3)
            {
                if (TxtSelrate2.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage2.Text.Trim();
                    packagerate = TxtSelrate2.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC3 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE3 = packagerate;
            objPPNPatientAdditionalInfoBO.NoOfPackageCycle3 = Convert.ToInt32(txtNoOfCyclePkg3.Text);
            packagename = "";
            packagerate = "";
            if (ddlPkgCategory4.SelectedIndex > 0)
            {
                objPPNPatientAdditionalInfoBO.PKG_CATEGORY4 = ddlPkgCategory4.SelectedItem.Text.Trim();
            }
            if (TxtPackage3.Text.Trim().Length > 3)
            {
                if (TxtSelrate3.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage3.Text.Trim();
                    packagerate = TxtSelrate3.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC4 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE4 = packagerate;
            objPPNPatientAdditionalInfoBO.NoOfPackageCycle4 = Convert.ToInt32(txtNoOfCyclePkg4.Text);
            packagename = "";
            packagerate = "";
            if (ddlPkgCategory5.SelectedIndex > 0)
            {
                objPPNPatientAdditionalInfoBO.PKG_CATEGORY5 = ddlPkgCategory5.SelectedItem.Text.Trim();
            }
            if (TxtPackage4.Text.Trim().Length > 3)
            {
                if (TxtSelrate4.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage4.Text.Trim();
                    packagerate = TxtSelrate4.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC5 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE5 = packagerate;
            objPPNPatientAdditionalInfoBO.NoOfPackageCycle5 = Convert.ToInt32(txtNoOfCyclePkg5.Text);

            packagename = "";
            packagerate = "";

            //if (TxtPackage4.Enabled)
            {
                if (TxtPackage6.Text.Trim().Length > 3)
                {
                    if (TxtSelrate6.Value.Trim().Length > 0)
                    {
                        packagename = TxtPackage6.Text.Trim();
                        packagerate = TxtSelrate6.Value.Trim();

                    }
                }
                objPPNPatientAdditionalInfoBO.PACKAGE_PROC6 = packagename;
                objPPNPatientAdditionalInfoBO.PACKAGE_RATE6 = packagerate;
                objPPNPatientAdditionalInfoBO.NoOfPackageCycle6 = Convert.ToInt32(txtNoOfCyclePkg6.Text);
            }
            packagename = "";
            packagerate = "";

            //if (TxtPackage4.Enabled)
            {
                if (TxtPackage7.Text.Trim().Length > 3)
                {
                    if (TxtSelrate7.Value.Trim().Length > 0)
                    {
                        packagename = TxtPackage7.Text.Trim();
                        packagerate = TxtSelrate7.Value.Trim();


                    }
                }
                objPPNPatientAdditionalInfoBO.PACKAGE_PROC7 = packagename;
                objPPNPatientAdditionalInfoBO.PACKAGE_RATE7 = packagerate;
                objPPNPatientAdditionalInfoBO.NoOfPackageCycle7 = Convert.ToInt32(txtNoOfCyclePkg7.Text);
            }
            packagename = "";
            packagerate = "";

            //if (TxtPackage4.Enabled)
            {
                if (TxtPackage8.Text.Trim().Length > 3)
                {
                    if (TxtSelrate8.Value.Trim().Length > 0)
                    {
                        packagename = TxtPackage8.Text.Trim();
                        packagerate = TxtSelrate8.Value.Trim();

                    }
                }
                objPPNPatientAdditionalInfoBO.PACKAGE_PROC8 = packagename;
                objPPNPatientAdditionalInfoBO.PACKAGE_RATE8 = packagerate;
                objPPNPatientAdditionalInfoBO.NoOfPackageCycle8 = Convert.ToInt32(txtNoOfCyclePkg8.Text);
            }
            packagename = "";
            packagerate = "";

            //if (TxtPackage4.Enabled)
            {
                if (TxtPackage9.Text.Trim().Length > 3)
                {
                    if (TxtSelrate9.Value.Trim().Length > 0)
                    {
                        packagename = TxtPackage9.Text.Trim();
                        packagerate = TxtSelrate9.Value.Trim();

                    }
                }
                objPPNPatientAdditionalInfoBO.PACKAGE_PROC9 = packagename;
                objPPNPatientAdditionalInfoBO.PACKAGE_RATE9 = packagerate;
                objPPNPatientAdditionalInfoBO.NoOfPackageCycle9 = Convert.ToInt32(txtNoOfCyclePkg9.Text);
            }
            packagename = "";
            packagerate = "";

            //if (TxtPackage4.Enabled)
            {
                if (TxtPackage10.Text.Trim().Length > 3)
                {
                    if (TxtSelrate10.Value.Trim().Length > 0)
                    {
                        packagename = TxtPackage10.Text.Trim();
                        packagerate = TxtSelrate10.Value.Trim();
                    }
                }
                objPPNPatientAdditionalInfoBO.PACKAGE_PROC10 = packagename;
                objPPNPatientAdditionalInfoBO.PACKAGE_RATE10 = packagerate;
                objPPNPatientAdditionalInfoBO.NoOfPackageCycle10 = Convert.ToInt32(txtNoOfCyclePkg10.Text);
            }
            if (ddlPkgCategory6.SelectedIndex > 0)
            {
                objPPNPatientAdditionalInfoBO.PKG_CATEGORY6 = ddlPkgCategory6.SelectedItem.Text.Trim();
            }
            if (ddlPkgCategory7.SelectedIndex > 0)
            {
                objPPNPatientAdditionalInfoBO.PKG_CATEGORY7 = ddlPkgCategory7.SelectedItem.Text.Trim();
            }
            if (ddlPkgCategory8.SelectedIndex > 0)
            {
                objPPNPatientAdditionalInfoBO.PKG_CATEGORY8 = ddlPkgCategory8.SelectedItem.Text.Trim();
            }
            if (ddlPkgCategory9.SelectedIndex > 0)
            {
                objPPNPatientAdditionalInfoBO.PKG_CATEGORY9 = ddlPkgCategory9.SelectedItem.Text.Trim();
            }
            if (ddlPkgCategory10.SelectedIndex > 0)
            {
                objPPNPatientAdditionalInfoBO.PKG_CATEGORY10 = ddlPkgCategory10.SelectedItem.Text.Trim();
            }
            objPPNPatientAdditionalInfoBO.PULSE = Txtpulse.Text.Trim();
            objPPNPatientAdditionalInfoBO.REFERRER_TYPE = "";
            objPPNPatientAdditionalInfoBO.REFERRER_REM = "";
            objPPNPatientAdditionalInfoBO.CNS = TxtCNS.Text.Trim();
            objPPNPatientAdditionalInfoBO.CONGENT_DISEASE = RadCongDis.SelectedValue;
            objPPNPatientAdditionalInfoBO.CONSANG_MARRIAGE = RadConsangMarriage.SelectedValue;

            string familytype = "";
            string familycardtype = "";
            if (DdlFamilyType.SelectedIndex > 0)
            {
                familytype = DdlFamilyType.SelectedItem.Text;
            }
            if (DdlFamilyCardType.SelectedIndex > 0)
            {
                familycardtype = DdlFamilyCardType.SelectedItem.Text;
            }

            objPPNPatientAdditionalInfoBO.FAMILYTYPE = familytype;
            objPPNPatientAdditionalInfoBO.FAMILYCARDTYPE = familycardtype;

            string IllnessCause = "";
            foreach (ListItem item in CBLIllnessReasons.Items)
            {
                if (item.Selected)
                {
                    IllnessCause = IllnessCause + item.Text + "|";
                }
            }
            IllnessCause = IllnessCause.Trim('|');
            string typeofanesthesia = "";
            foreach (ListItem item in CBLAnesthesiaType.Items)
            {
                if (item.Selected)
                {
                    typeofanesthesia = typeofanesthesia + item.Text + "|";
                }
            }
            typeofanesthesia = typeofanesthesia.Trim('|');

            string epilepsy = Convert.ToString(RadEpilepsy.SelectedValue) + "-" + TxtEpilepsy.Text.Trim().Replace("-", " ");
            string cancer = Convert.ToString(RadCancer.SelectedValue) + "-" + TxtCancer.Text.Trim().Replace("-", " ");
            string arthiritis = Convert.ToString(RadArthritis.SelectedValue) + "-" + TxtArthritis.Text.Trim().Replace("-", " ");
            string SmokingHistory = Convert.ToString(RdoSmoking.SelectedValue) + "-" + TxtSmoking.Text.Trim().Replace("-", " ");

            if (epilepsy.Length > 500)
            {
                epilepsy = epilepsy.Substring(0, 500);
            }
            if (cancer.Length > 500)
            {
                cancer = cancer.Substring(0, 500);
            }
            if (arthiritis.Length > 500)
            {
                arthiritis = arthiritis.Substring(0, 500);
            }
            objPPNPatientAdditionalInfoBO.PRESENTILLNESSDUETO = IllnessCause;
            objPPNPatientAdditionalInfoBO.TYPEOFANESTHESIA = typeofanesthesia;
            string village = TxtVillage.Text.Trim();
            objPPNPatientAdditionalInfoBO.VILLAGE = village;
            objPPNPatientAdditionalInfoBO.SMOKING = SmokingHistory;
            objPPNPatientAdditionalInfoBO.EPILEPSY = epilepsy;
            objPPNPatientAdditionalInfoBO.CANCER = cancer;
            objPPNPatientAdditionalInfoBO.ARTHRITIS = arthiritis;
            objPPNPatientAdditionalInfoBO.DUTYDOC_CHARGES = Txtdutydoctor.Value.Trim();
            objPPNPatientAdditionalInfoBO.NURSE_CHARGES = Txtnursingcharges.Value.Trim();
            objPPNPatientAdditionalInfoBO.ICU_CHARGES = txticucharge.Value.Trim();
            objPPNPatientAdditionalInfoBO.SURGEON_CHARGES = TxtSurgeonCharges.Value.Trim();
            objPPNPatientAdditionalInfoBO.ASSTSURGEON_CHARGES = TxtAsstSurgeon.Value.Trim();
            objPPNPatientAdditionalInfoBO.ANESTHESIA_CHARGES = TxtAnesthesia.Value.Trim();
            objPPNPatientAdditionalInfoBO.IMPLANT_CHARGES = TxtImplantCharge.Value.Trim();
            objPPNPatientAdditionalInfoBO.CONSUMABLES_CHARGES = TxtConsumables.Value.Trim();
            objPPNPatientAdditionalInfoBO.DIET_CHARGES = TxtDiet.Text.Trim();
            objPPNPatientAdditionalInfoBO.BEDSIDE_CHARGES = TxtBedsidecharges.Value.Trim();
            objPPNPatientAdditionalInfoBO.PREM_RECIEPTNO = TxtPrmNum.Text.Trim();
            objPPNPatientAdditionalInfoBO.PATIENT_OCCUPATION = TxtPatOccupation.Value.Trim();
            objPPNPatientAdditionalInfoBO.EMP_OCCUPATION = TxtEmpOccupation.Value.Trim();
            objPPNPatientAdditionalInfoBO.EMP_ANNUALINCOME = TxtMainMemIncome.Value.Trim();
            objPPNPatientAdditionalInfoBO.EMPLOYER_VILLAGE = TxtEmployerVillage.Text.Trim();
            objPPNPatientAdditionalInfoBO.EMPLOYER_TALUK = TxtEmployerTaluk.Text.Trim();
            objPPNPatientAdditionalInfoBO.EMPLOYER_DISTRICT = TxtEmployerDistrict.Text.Trim();
            objPPNPatientAdditionalInfoBO.PATIENT_PHONE = TxtPhone.Value.Trim();

            string mlc_nonmlc = "";
            if (RBMLC.SelectedIndex > -1)
            {
                mlc_nonmlc = RBMLC.SelectedItem.Text;
            }
            objPPNPatientAdditionalInfoBO.MLC_NONMLC = mlc_nonmlc;
            #endregion


            FileUpload[] FileCtrl = new FileUpload[4] { File1, File2, File3, File4 };
            string SaveLocationDir = fBAL.getUploadPath(preauth_filepath);
            string[] filename = new string[4];
            string SaveLocation = "";

            try
            {
                string reff_no = "";
                string EarlierRefno = txtRelatedRefNo.Text;


                DataTable dtRelRefNo = (DataTable)ViewState["TBL_REL_REFNO"];
                try
                {
                    reff_no = ObjPreAuthBAL.UpdatePreAuthdetails(objPatientInfoDetailsBO, objPatientMedicalDetailBO, objHospitalDetailsBO, objTPADetailsBO, objPPNPatientAdditionalInfoBO, dtRelRefNo);
                }
                catch (Exception ex)
                {
                    message = "1" + "There seems to be Exception..Please contact IT team  ";
                    MessageLBL.Text = message;
                    Err_Log er = new Err_Log();
                    er.Err_Log_Write(refno + " " + ex.ToString());
                }

                message = "Request For  " + txtpname.Value + " Is Submitted To " + DdlProvider.SelectedItem.Text + " ... ";
                objPatientMedicalDetailBO.REFNO = reff_no;
                ObjPreAuthBAL.SaveOtherDetails(objPatientMedicalDetailBO, objHospitalDetailsBO, objPPNPatientAdditionalInfoBO, objPatientInfoDetailsBO);
                //  Insert Package Preoperative and postoperative charges 16/05/2012  //
                if (TxtPackage.Text != "")
                {
                    InsertPackageInvestigations(reff_no, GV_Investigation1, TxtPackage.Text.Trim());
                }
                if (TxtPackage1.Text != "")
                {
                    InsertPackageInvestigations(reff_no, GV_Investigation2, TxtPackage1.Text.Trim());
                }
                if (TxtPackage2.Text != "")
                {
                    InsertPackageInvestigations(reff_no, GV_Investigation3, TxtPackage2.Text.Trim());
                }
                if (TxtPackage3.Text != "")
                {
                    InsertPackageInvestigations(reff_no, GV_Investigation4, TxtPackage3.Text.Trim());
                }
                if (TxtPackage4.Text != "")
                {
                    InsertPackageInvestigations(reff_no, GV_Investigation5, TxtPackage4.Text.Trim());
                }
                if (TxtPackage6.Text != "")
                {
                    InsertPackageInvestigations(reff_no, GV_Investigation6, TxtPackage6.Text.Trim());
                }
                if (TxtPackage7.Text != "")
                {
                    InsertPackageInvestigations(reff_no, GV_Investigation7, TxtPackage7.Text.Trim());
                }
                if (TxtPackage8.Text != "")
                {
                    InsertPackageInvestigations(reff_no, GV_Investigation8, TxtPackage8.Text.Trim());
                }
                if (TxtPackage9.Text != "")
                {
                    InsertPackageInvestigations(reff_no, GV_Investigation9, TxtPackage9.Text.Trim());
                }
                if (TxtPackage10.Text != "")
                {
                    InsertPackageInvestigations(reff_no, GV_Investigation10, TxtPackage10.Text.Trim());
                }

                if (reff_no.Length > 3)
                {
                    LBLRefId.Text = reff_no;
                }

                if (LBLRefId.Text.Length > 3)
                {
                    string report1 = txtremark1.Text.Trim();
                    string report2 = txtremark2.Text.Trim();
                    string report3 = txtremark3.Text.Trim();
                    string report4 = txtremark4.Text.Trim();
                    try
                    {
                        for (int i = 0; i < 4; i++)
                        {
                            if (FileCtrl[i].HasFile)
                            {
                                filename[i] = System.IO.Path.GetFileName(FileCtrl[i].PostedFile.FileName);
                                if (filename[i].Contains("&"))
                                {
                                    filename[i] = filename[i].Replace("&", "_");
                                }
                                if (filename[i].Contains("'"))
                                {
                                    filename[i] = filename[i].Replace("'", "_");
                                }
                                //By Madheshwar On 26-Aug-2013 to avoid space in upload
                                if (filename[i].Contains(" "))
                                {
                                    filename[i] = filename[i].Replace(" ", "_");
                                }
                                // filename[i] = lbFile1.Text + filename[i];
                                filename[i] = LBLRefId.Text + "_1_" + filename[i];
                                if ((FileCtrl[i].PostedFile.ContentLength > 0) && (FileCtrl[i].PostedFile.ContentLength < UploadFileMaxSize))
                                {
                                    SaveLocation = SaveLocationDir + filename[i];
                                    FileCtrl[i].PostedFile.SaveAs(SaveLocation);
                                }
                                else
                                {
                                    filename[i] = "";
                                    message = message + " File " + FileCtrl[i].FileName + " At S.No. " + (i + 1) + " Cannot be Uploaded...Size Should be Less Than 5MB !";
                                    MessageLBL.Text = message;
                                }
                            }
                            else
                            {
                                filename[i] = "";
                            }
                        }
                        objBrowserBO = new BrowserBO();
                        if (lbFile1.Text.Length > 4)
                        {
                            objBrowserBO.FILE1 = lbFile1.Text;
                        }
                        else
                        {
                            objBrowserBO.FILE1 = filename[0];
                        }
                        if (lbFile2.Text.Length > 4)
                        {
                            objBrowserBO.FILE2 = lbFile2.Text;
                        }
                        else
                        {
                            objBrowserBO.FILE2 = filename[1];
                        }
                        objBrowserBO.FILE3 = filename[2];
                        objBrowserBO.FILE4 = filename[3];
                        objBrowserBO.REMARKS1 = report1;
                        objBrowserBO.REMARKS2 = report2;
                        objBrowserBO.REMARKS3 = report3;
                        objBrowserBO.REMARKS4 = report4;
                        objBrowserBO.REFNO = LBLRefId.Text;
                        objBrowserBO.PATIENT_PHOTO = Hid_PatientPhoto.Value;

                        ObjPreAuthBAL.UpdateBrowseDetails(objBrowserBO);


                        //IF government or semi government hospitals it should be auto approved

                        if (RadioButtonList1.SelectedItem.Text == "SUBMITTED" || RadioButtonList1.SelectedItem.Text == "EMERGENCY")
                        {
                            #region Dynamic Allocation

                            OleDbCommand cmd_dyn = null;
                            OleDbDataAdapter da_dyn = null;
                            DataTable dt_dyn = null;

                            OleDbCommand cmd_dyn1 = null;
                            OleDbDataAdapter da_dyn1 = null;
                            DataTable dt_dyn1 = null;


                            OleDbCommand cmd_dyn2 = null;
                            OleDbDataAdapter da_dyn2 = null;
                            DataTable dt_dyn2 = null;

                            OleDbCommand InsCmd = null;
                            OleDbCommand InsCmd1 = null;
                            OleDbCommand InsCmd2 = null;

                            OleDbCommand cmd00 = null;
                            OleDbDataAdapter da00 = null;
                            DataTable dt00 = null;
                            try
                            {
                                //string Qry = @"select distinct L.userid from 
                                //                patientinfodetails a inner join hospdetails d on a.refno = d.refno
                                //                inner join tpadetails t on a.refno = t.refno
                                //                Inner Join Tbl_UserGroupCategoryAFF UGC On d.PKG_CATEGORY1 = UGC.CATEGORY and a.TPACODE = UGC.ENTITYCODE
                                //                Inner Join LoginDetails L On L.UGN_ID = UGC.UGN_ID
                                //                Inner Join UserIdModuleAccess UMA On UMA.USERID = L.userid AND UMA.SCHEMEID = a.SCHEMEID And UMA.AccessModule = 1
                                //                --inner join access_facilities af on af.userid = uma.userid
                                //                where a.tpacode = ?
                                //                and a.refno = ?
                                //                and Left(D.PACKAGE_PRO, 2) in (select package_startswith from access_facilities where userid = L.userid)";


                                string Qry = @"select count(b.refno) count1,a.userid from(
                            select distinct L.userid from
                            patientinfodetails a  WITH (NOLOCK) 
                            inner join hospdetails d  WITH (NOLOCK)  on a.refno = d.refno
                            inner join tpadetails t  WITH (NOLOCK)  on a.refno = t.refno
                            inner join access_speciality sa  WITH (NOLOCK) on d.PKG_CATEGORY1=sa.speciality_name
                            Inner Join LoginDetails L  WITH (NOLOCK)  On L.userid = sa.userid AND L.ACTIVE='Y' 
                            and userrole = 'Senior Validator' and (slot_mor = 1 or slot_aft=1 or slot_eve =1) 
                            Inner Join UserIdModuleAccess UMA  WITH (NOLOCK)  On UMA.USERID = L.userid AND UMA.SCHEMEID = a.SCHEMEID And UMA.AccessModule = 1
                            --inner join access_facilities af  WITH (NOLOCK)  on af.userid = uma.userid
                            where a.tpacode = ?
                            and a.refno = ?
                            and t.PREAUTHSTATUS in('SUBMITTED','INFO SUBMITTED','EMERGENCY','ENHANCE')
                            and Left(D.PACKAGE_PRO, 2) in (select package_startswith from access_facilities  WITH (NOLOCK) where userid = L.userid)
                            and L.userid not in 
                            (
                            SELECT userid FROM LoginDetails  WITH (NOLOCK)  WHERE convert(date,GETDATE(),103)  BETWEEN
                            convert(date,absence_sdate,103) and convert(date,absence_edate,103)
                            )
                            )a  left outer join tpadetails b  WITH (NOLOCK)  on (a.userid = b.assigned_to and 
                            PREAUTHSTATUS in('SUBMITTED','INFO SUBMITTED','EMERGENCY','ENHANCE')
                            )
                            group by a.userid order by count1";
                                cmd_dyn = new OleDbCommand(Qry, conn);
                                cmd_dyn.Parameters.AddWithValue("@EntityCode", TPACode);
                                cmd_dyn.Parameters.AddWithValue("@REFNO_2", refno);
                                da_dyn = new OleDbDataAdapter(cmd_dyn);
                                dt_dyn = new DataTable();
                                da_dyn.Fill(dt_dyn);

                                if (dt_dyn != null)
                                {
                                    // foreach (DataRow item in dt_dyn.Rows)
                                    if (dt_dyn.Rows.Count > 0)
                                    {
                                        foreach (DataRow item in dt_dyn.Rows)
                                        {
                                            //DataRow item = dt_dyn.Rows[0];
                                            string userid = item["userid"].ToString();


                                            #region Get glot configuration

                                            string query00 = @"select * from slot_config ";

                                            cmd00 = new OleDbCommand(query00, conn);
                                            da00 = new OleDbDataAdapter(cmd00);
                                            dt00 = new DataTable();
                                            da00.Fill(dt00);

                                            string mor_stime = "";
                                            string mor_etime = "";

                                            string aft_stime = "";
                                            string aft_etime = "";

                                            string eve_stime = "";
                                            string eve_etime = "";

                                            if (dt00 != null)
                                            {
                                                if (dt00.Rows.Count > 0)
                                                {
                                                    DataRow dr_mor = dt00.Rows[0];
                                                    DataRow dr_aft = dt00.Rows[1];
                                                    DataRow dr_eve = dt00.Rows[2];

                                                    mor_stime = dr_mor["stime"].ToString();
                                                    mor_etime = dr_mor["etime"].ToString();

                                                    aft_stime = dr_aft["stime"].ToString();
                                                    aft_etime = dr_aft["etime"].ToString();

                                                    eve_stime = dr_eve["stime"].ToString();
                                                    eve_etime = dr_eve["etime"].ToString();
                                                }
                                            }

                                            #endregion

                                            string query_getlost = " select slot_mor,slot_aft,slot_eve from logindetails a where userid = ? ";

                                            InsCmd2 = new OleDbCommand(query_getlost, conn);
                                            InsCmd2.Parameters.AddWithValue("@userid", userid);
                                            da_dyn2 = new OleDbDataAdapter(InsCmd2);
                                            dt_dyn2 = new DataTable();
                                            da_dyn2.Fill(dt_dyn2);

                                            bool assign_to = false;


                                            if (dt_dyn2 != null)
                                            {
                                                if (dt_dyn2.Rows.Count > 0)
                                                {
                                                    int slot_m = Convert.ToInt32(dt_dyn2.Rows[0]["slot_mor"].ToString());
                                                    int slot_a = Convert.ToInt32(dt_dyn2.Rows[0]["slot_aft"].ToString());
                                                    int slot_e = Convert.ToInt32(dt_dyn2.Rows[0]["slot_eve"].ToString());

                                                    if (slot_m == 1 && slot_a == 1 && slot_e == 1)
                                                    {
                                                        assign_to = true;
                                                    }
                                                    else if (slot_m == 0 && slot_a == 0 && slot_e == 0)
                                                    {
                                                        assign_to = false;
                                                    }
                                                    else if (slot_m == 1 && slot_a == 1)
                                                    {
                                                        TimeSpan start = TimeSpan.Parse(mor_stime);
                                                        TimeSpan end = TimeSpan.Parse(aft_etime);
                                                        TimeSpan now = DateTime.Now.TimeOfDay;

                                                        if ((now >= start) && (now <= end))
                                                        {
                                                            assign_to = true;
                                                        }
                                                    }
                                                    else if (slot_m == 1 && slot_e == 1)
                                                    {
                                                        TimeSpan start = TimeSpan.Parse(mor_stime);
                                                        TimeSpan end = TimeSpan.Parse(mor_etime);

                                                        TimeSpan start1 = TimeSpan.Parse(eve_stime);
                                                        TimeSpan end1 = TimeSpan.Parse(eve_etime);

                                                        TimeSpan now = DateTime.Now.TimeOfDay;

                                                        if ((now >= start) && (now < end) || (now >= start1) && (now < end1))
                                                        {
                                                            assign_to = true;
                                                        }
                                                    }
                                                    else if (slot_a == 1 && slot_e == 1)
                                                    {
                                                        TimeSpan start = TimeSpan.Parse(aft_stime);
                                                        TimeSpan end = TimeSpan.Parse(eve_etime);

                                                        TimeSpan now = DateTime.Now.TimeOfDay;


                                                        if ((now >= start) || (now < end))
                                                        {
                                                            assign_to = true;
                                                        }
                                                    }
                                                    else if (slot_m == 1)
                                                    {
                                                        TimeSpan start = TimeSpan.Parse(mor_stime);
                                                        TimeSpan end = TimeSpan.Parse(mor_etime);

                                                        TimeSpan now = DateTime.Now.TimeOfDay;

                                                        if ((now >= start) && (now <= end))
                                                        {
                                                            assign_to = true;
                                                        }
                                                    }
                                                    else if (slot_a == 1)
                                                    {
                                                        TimeSpan start = TimeSpan.Parse(aft_stime);
                                                        TimeSpan end = TimeSpan.Parse(aft_etime);

                                                        TimeSpan now = DateTime.Now.TimeOfDay;

                                                        if ((now >= start) && (now <= end))
                                                        {
                                                            assign_to = true;
                                                        }
                                                    }
                                                    else if (slot_e == 1)
                                                    {
                                                        TimeSpan start = TimeSpan.Parse(eve_stime);
                                                        TimeSpan end = TimeSpan.Parse(eve_etime);

                                                        TimeSpan now = DateTime.Now.TimeOfDay;

                                                        if ((now >= start) || (now < end))
                                                        {
                                                            assign_to = true;
                                                        }
                                                    }
                                                }

                                            }


                                            if (assign_to)
                                            {
                                                /* string update_Query = @"update tpadetails set assigned_to=? where refno=?";

                                                 InsCmd = new OleDbCommand(update_Query, conn);
                                                 InsCmd.Parameters.AddWithValue("@userid", userid);
                                                 InsCmd.Parameters.AddWithValue("@refno", refno);
                                                 //conn.Open();

                                                 if (conn.State != ConnectionState.Open)
                                                 {
                                                     conn.Open();
                                                 }

                                                 InsCmd.ExecuteNonQuery();


                                                 string update_Query1 = @"update historytable set assigned_to=? where refno=? and historyid=(select max(historyid) from historytable where refno=?)";

                                                 InsCmd1 = new OleDbCommand(update_Query1, conn);
                                                 InsCmd1.Parameters.AddWithValue("@userid", userid);
                                                 InsCmd1.Parameters.AddWithValue("@refno", refno);
                                                 InsCmd1.Parameters.AddWithValue("@refno", refno);
                                                 //conn.Open();

                                                 //if (conn.State != ConnectionState.Open)
                                                 //{
                                                 //    conn.Open();
                                                 //}

                                                 InsCmd1.ExecuteNonQuery();*/

                                                InsCmd = new OleDbCommand("assinged_to_proc", conn);
                                                InsCmd.CommandType = CommandType.StoredProcedure;
                                                InsCmd.Parameters.AddWithValue("@vRefno", refno);
                                                InsCmd.Parameters.AddWithValue("@vAssigned_to", userid);
                                                InsCmd.Parameters.AddWithValue("@vRequestType", "PREAUTH");
                                                if (conn.State != ConnectionState.Open)
                                                {
                                                    conn.Open();
                                                }
                                                InsCmd.ExecuteNonQuery();
                                                conn.Close();

                                                break;
                                            }


                                        }
                                    }
                                }

                            }
                            catch (Exception Ex)
                            {
                                //throw Ex;
                                message = "1" + "There seems to be Exception..Please contact IT team  ";
                                MessageLBL.Text = message;
                                Err_Log er = new Err_Log();
                                er.Err_Log_Write(refno + " " + Ex.ToString());
                            }
                            finally
                            {
                                if (cmd_dyn != null) cmd_dyn.Dispose();
                                if (da_dyn != null) da_dyn.Dispose();

                                if (cmd_dyn1 != null) cmd_dyn1.Dispose();
                                if (da_dyn1 != null) da_dyn1.Dispose();

                                if (cmd_dyn2 != null) cmd_dyn2.Dispose();
                                if (da_dyn2 != null) da_dyn2.Dispose();

                                if (InsCmd != null) InsCmd.Dispose();


                                if (cmd00 != null) cmd00.Dispose();
                                if (da00 != null) da00.Dispose();

                                if (dt00 != null)
                                {
                                    dt00.Dispose();
                                }
                                if (dt_dyn2 != null)
                                {
                                    dt_dyn2.Dispose();
                                }

                                if (InsCmd2 != null) InsCmd2.Dispose();
                                if (da_dyn2 != null) da_dyn2.Dispose();


                                if (dt_dyn2 != null) dt_dyn2.Dispose();


                                if (conn.State != ConnectionState.Closed)
                                {
                                    conn.Close();
                                }
                            }


                            #endregion
                        }



                        emailSend = true;
                        ViewState["Files"] = filename;
                        bool IntTPA = false;
                        string[] tpaArray = (string[])ObjPreAuthBAL.GetPPNInt();
                        for (int i = 0; i < tpaArray.Length; i++)
                        {
                            if (TPACode == tpaArray[i])
                            {
                                IntTPA = true;
                                break;
                            }
                        }
                        decimal At = Convert.ToDecimal(ap);
                        if (IntTPA)
                        {
                            postPreAuth(LBLRefId.Text, TPACode, hospName, Userid, requestDT, hospCode, At, timediff);
                        }

                    }
                    finally
                    {
                        if (!emailSend)
                        {
                            message = message + " But File Upload transaction is failed Please check uploaded file data in Re-Request webform !!";
                            MessageLBL.Text = message;
                        }

                    }
                    isRedirect = true;
                    SendEmailSmsAlert();
                    ResetFields();
                    //Session["msg"] = message;
                    //Response.Redirect("~/PPN/Hospital/UI/HospitalPreauthInbox.aspx");
                }
            }
            catch (System.Exception ex)
            {
                message = "Your Request could not be submitted. Please check the data and Re-Submit !!" + "There seems to be Exception..Please contact IT team  ";
                MessageLBL.Text = message;
                Err_Log er = new Err_Log();
                er.Err_Log_Write(refno + " " + ex.ToString());
            }
            finally
            {
                //MessageLBL.Text = message;
                //Session["msg"] = message;
                //Response.Redirect("~/PPN/Hospital/UI/HospitalPreauthInbox.aspx");


            }

        }
        finally
        {

            #region PmJay Transaction

            if (hidScheme.Value.ToString() == "130555" && DdlFamilyType.SelectedItem.Text.Equals("BPL"))
            {
                PmJayBAL ObjPmJayBAL = new PmJayBAL();
                PmJayTransactionBO PmJayTranBO = new PmJayTransactionBO();
                PmJayTranBO.stateLgdCode = PmJayBAL.stateLgdCode;
                PmJayTranBO.stateTrnId = objPatientMedicalDetailBO.REFNO;
                PmJayTranBO.hospitalId = objTPADetailsBO.HOSPCODE;
                PmJayTranBO.nhpmBeneficiaryId = objPatientInfoDetailsBO.PR_TPAID;
                PmJayTranBO.nhpmBeneficiarySrcId = objPatientInfoDetailsBO.PR_POLNO;
                PmJayTranBO.nhpmSchemeRenewalId = objPatientInfoDetailsBO.PR_TPAID;
                PmJayTranBO.nhpmBeneficiaryFamilyId = objPatientInfoDetailsBO.PR_TPAID;
                PmJayTranBO.nhpmPatientName = objPatientInfoDetailsBO.PR_NAME;
                PmJayTranBO.nhpmPatientAge = objPatientInfoDetailsBO.PR_AGE;
                PmJayTranBO.nhpmPatientGender = objPatientInfoDetailsBO.PR_SEX;
                PmJayTranBO.nhpmDiagnosisCode = string.Empty;
                PmJayTranBO.nhpmDiagnosisName = objPatientMedicalDetailBO.PDIAGNOSIS1;

                string format = "dd/MM/yyyy h:m tt";
                DateTime aDate;
                string admdate = objHospitalDetailsBO.ADATE;
                if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                {
                }
                PmJayTranBO.admissionDate = aDate.ToString("yyyy-MM-dd HH:MM:ss");

                if (objHospitalDetailsBO.EXPECTED_DATE_SURGERY.Length == 10)
                {
                    DateTime tDate;
                    string tddate = objHospitalDetailsBO.EXPECTED_DATE_SURGERY;
                    if (DateTime.TryParseExact(tddate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out tDate))
                    {
                    }
                    PmJayTranBO.treatmentDate = tDate.ToString("yyyy-MM-dd HH:MM:ss");
                }
                else
                {
                    PmJayTranBO.treatmentDate = aDate.ToString("yyyy-MM-dd HH:MM:ss");
                }

                DateTime dDate;
                string dcdate = objHospitalDetailsBO.DDATE;
                if (DateTime.TryParseExact(dcdate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
                {

                }
                PmJayTranBO.dischargeDate = dDate.ToString("yyyy-MM-dd HH:MM:ss");

                PmJayTranBO.treatingDoctorRegNo = objHospitalDetailsBO.PATIENTID;
                PmJayTranBO.treatingDoctorName = objHospitalDetailsBO.TREATDOCTOR;
                PmJayTranBO.treatingDoctorQualification = objHospitalDetailsBO.TREATDOCTOR_DESIGN;
                PmJayTranBO.trnAmount = objHospitalDetailsBO.TREATMENTCOST;

                PmJayTranBO.trnEventDate = DateTime.Now.ToString("yyyy-MM-dd HH:MM:ss");

                PmJayTranBO.trnDetails = "no";
                PmJayTranBO.aadharVerifiedYN = objPatientInfoDetailsBO.AADHAARSEEDING;
                PmJayTranBO.enhancementFlag = "N";
                PmJayTranBO.PACKAGE_PRO = objHospitalDetailsBO.PACKAGE_PRO;
                PmJayTranBO.PACKAGE_RATE = objHospitalDetailsBO.PACKAGE_RATE;
                PmJayTranBO.PACKAGE_PROC2 = objPPNPatientAdditionalInfoBO.PACKAGE_PROC2;
                PmJayTranBO.PACKAGE_RATE2 = objPPNPatientAdditionalInfoBO.PACKAGE_RATE2;
                PmJayTranBO.PACKAGE_PROC3 = objPPNPatientAdditionalInfoBO.PACKAGE_PROC3;
                PmJayTranBO.PACKAGE_RATE3 = objPPNPatientAdditionalInfoBO.PACKAGE_RATE3;
                PmJayTranBO.PACKAGE_PROC4 = objPPNPatientAdditionalInfoBO.PACKAGE_PROC4;
                PmJayTranBO.PACKAGE_RATE4 = objPPNPatientAdditionalInfoBO.PACKAGE_RATE4;
                PmJayTranBO.PACKAGE_PROC5 = objPPNPatientAdditionalInfoBO.PACKAGE_PROC5;
                PmJayTranBO.PACKAGE_RATE5 = objPPNPatientAdditionalInfoBO.PACKAGE_RATE5;
                PmJayTranBO.tpaCode = objPatientInfoDetailsBO.TPACODE;
                PmJayTranBO.userId = objPatientInfoDetailsBO.USERID;
                PmJayTranBO.cmchistnStatus = objHospitalDetailsBO.HOSPREQUEST;



                if (hosptype.Contains("Government") || hosptype.Contains("Semi-Government"))
                {
                    #region preauth submit entry

                    PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("PREAUTH", "SUBMITTED");
                    //  ObjPmJayBAL.testTransactionService("PREAUTH", PmJayTranBO);

                    #endregion

                    #region preauth approved entry
                    PmJayTranBO.cmchistnStatus = "APPROVED";
                    PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("PREAUTH", "APPROVED");
                    // ObjPmJayBAL.testTransactionService("PREAUTH", PmJayTranBO);

                    #endregion

                }
                else
                {
                    PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("PREAUTH", "SUBMITTED");
                    // ObjPmJayBAL.testTransactionService("PREAUTH", PmJayTranBO);
                }
            }

            #endregion

            objPatientInfoDetailsBO = null;
            objPatientMedicalDetailBO = null;
            objHospitalDetailsBO = null;
            objTPADetailsBO = null;
            objPPNPatientAdditionalInfoBO = null;
            ObjPreAuthBAL = null;
            objHelperBAL = null;
            objBrowserBO = null;



        }
        if (isRedirect)
        {

            Session["msg"] = message;
            Response.Redirect("~/PPN/Hospital/UI/HospitalPreauthInbox.aspx");
        }
    }

    private void UpdateReRequest()
    {
        ObjPreAuthBAL = new PreAuthBAL();
        objPatientInfoDetailsBO = new PatientInfoDetailsBO();
        objPatientMedicalDetailBO = new PatientMedicalDetailBO();
        objHospitalDetailsBO = new HospitalDetailsBO();
        objTPADetailsBO = new TPADetailsBO();
        objPPNPatientAdditionalInfoBO = new PPNPatientAdditionalInfoBO();
        bool emailsend = false;
        string message = "";
        objHelperDateUI = new HelperDateUI();
        //OleDbTransaction txn = null;
        try
        {
            string refNo = Convert.ToString(Request.QueryString["refno"]).Trim();

            string address = txtaddr.Value.Trim();
            if (address.Length > 75)
            {
                address = address.Substring(0, 75);
            }
            string pdiag1 = txtpdiagnosis1.Text.Trim();
            if (pdiag1.Length > 200)
            {
                pdiag1 = pdiag1.Substring(0, 200);
            }
            string pdiag2 = txtpdiagnosis2.Text.Trim();
            if (pdiag2.Length > 200)
            {
                pdiag2 = pdiag2.Substring(0, 200);
            }
            string casesheet = txtcasheet.Value.Trim();
            if (casesheet.Length > 1000)
            {
                casesheet = casesheet.Substring(0, 1000);
            }
            string causeinjury = txtinjuri.Value.Trim();
            if (causeinjury.Length > 150)
            {
                causeinjury = causeinjury.Substring(0, 150);
            }

            string dt = System.DateTime.Now.ToString();
            string requestDT = System.DateTime.Now.ToString();
            //VillageAuto
            objPatientInfoDetailsBO.REFNO = refNo;
            objPatientInfoDetailsBO.PR_NAME = txtpname.Value.Trim();
            objPatientInfoDetailsBO.PR_AGE = txtage.Value.Trim() + " " + DDlage.SelectedItem.Text;
            objPatientInfoDetailsBO.PR_SEX = ddlsex.SelectedItem.Text;
            objPatientInfoDetailsBO.PR_CORP = Convert.ToString(txtcorporate.Text.Trim());
            objPatientInfoDetailsBO.PR_CORPID = txtEmpID.Value.Trim();
            objPatientInfoDetailsBO.PR_TPA = DdlProvider.SelectedItem.Text;
            objPatientInfoDetailsBO.PR_TPAID = txttpaid.Value.Trim();
            objPatientInfoDetailsBO.PR_MOBILE = txtmobile.Value.Trim();
            objPatientInfoDetailsBO.PR_POLTYPE = txtcardtype.Text.Trim();
            objPatientInfoDetailsBO.PR_POLNO = txtpolno.Value.Trim();
            objPatientInfoDetailsBO.DATETIME1 = requestDT.ToString();
            objPatientInfoDetailsBO.PR_ADD = address;
            objPatientInfoDetailsBO.PR_MAILID = txtmail.Value.Trim();
            objPatientInfoDetailsBO.EMPLOYEENAME = txtEmpName.Value.Trim();

            string relation = "";
            if (DdlRelation.SelectedIndex > 0)
            {
                relation = DdlRelation.SelectedItem.Value + "|" + DdlRelation.SelectedItem.Text;
            }
            objPatientInfoDetailsBO.RELATION = relation;

            string inscompcode = "";
            if (DdlInsComp.SelectedIndex > 0)
            {
                inscompcode = DdlInsComp.SelectedValue;
            }
            objPatientInfoDetailsBO.PR_INSCOMP = inscompcode;
            if (txtDateReportingNWH.Value.Trim().Length > 5)
            {
                objPatientInfoDetailsBO.DATE_REPORTING_NWH = objHelperDateUI.IndiaToUS(txtDateReportingNWH.Value).ToString();
            }
            else
            {
                objPatientInfoDetailsBO.DATE_REPORTING_NWH = "";
            }
            objPatientInfoDetailsBO.MARITAL_STATUS = ddlMaritalStatus.SelectedItem.Text;
            if (ddlChildYesNo.SelectedItem.Value.Equals("Y"))
            {
                objPatientInfoDetailsBO.IS_CHILD = "1";
            }
            else
            {
                objPatientInfoDetailsBO.IS_CHILD = "0";
            }
            if (txtDateOfBirth.Value.Trim().Length > 5)
            {
                objPatientInfoDetailsBO.DATE_OF_BIRTH = objHelperDateUI.IndiaToUS(txtDateOfBirth.Value).ToString();
            }
            else
            {
                objPatientInfoDetailsBO.DATE_OF_BIRTH = "";
            }
            if (ddlReferrer.SelectedItem.Value != "0")
            {
                objPatientInfoDetailsBO.REFERAL_TYPE = ddlReferrer.SelectedItem.Text;
            }
            if (txtreferaldate.Value.Trim().Length > 5)
            {
                objPatientInfoDetailsBO.DATE_OF_REFERAL = objHelperDateUI.IndiaToUS(txtreferaldate.Value).ToString();
            }
            else
            {
                objPatientInfoDetailsBO.DATE_OF_REFERAL = "";
            }

            objPatientInfoDetailsBO.REFERRER_REMARKS = txtReferrerRemarks.Text;
            objPatientInfoDetailsBO.REFERRER_ID = TxtReferalId.Text;

            string anypredis = Convert.ToString(rbPredis.SelectedValue) + "-" + TxtComplication.Text.Trim().Replace("-", " ");

            objPatientMedicalDetailBO.IP_OPNO = TXTIPNum.Value.Trim();
            objPatientMedicalDetailBO.ADAILMENT = txtailment.Value.Trim();
            objPatientMedicalDetailBO.DURADALIMENT = txtdofpail.Value.Trim();
            objPatientMedicalDetailBO.EARHISOFAILMENT = txtehistory.Value.Trim();
            objPatientMedicalDetailBO.RELAVENTCLINFIND = txtcfinding.Value.Trim();
            objPatientMedicalDetailBO.ANYPREDIS = anypredis;
            objPatientMedicalDetailBO.PDIAGNOSIS1 = pdiag1;
            objPatientMedicalDetailBO.ICD1 = Convert.ToString(TxtICD1.Text.Trim());
            objPatientMedicalDetailBO.PDIAGNOSIS2 = pdiag2;
            objPatientMedicalDetailBO.ICD2 = Convert.ToString(TxtICD2.Text.Trim());
            objPatientMedicalDetailBO.PDIAGNOSIS3 = "";
            objPatientMedicalDetailBO.ICD3 = "";
            objPatientMedicalDetailBO.PDIAGNOSIS4 = "";
            objPatientMedicalDetailBO.ICD4 = "";
            objPatientMedicalDetailBO.PDIAGNOSIS5 = "";
            objPatientMedicalDetailBO.ICD5 = "";
            objPatientMedicalDetailBO.INVESTIGATION = txtinvest.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE1 = Convert.ToString(TxtCPT1.Text.Trim());
            objPatientMedicalDetailBO.INTENSIVECARE = txtintensive.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE2 = Convert.ToString(TxtCPT2.Text.Trim());
            objPatientMedicalDetailBO.MEDICALMANGEMENT = txtmedical.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE3 = Convert.ToString(TxtCPT3.Text.Trim());
            objPatientMedicalDetailBO.SURGICALMANAGEMENT = txtsmanage.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE4 = Convert.ToString(TxtCPT4.Text.Trim());
            objPatientMedicalDetailBO.PROPOSEDOTHERS = txtprothers.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE5 = Convert.ToString(TxtCPT5.Text.Trim());
            //objPatientMedicalDetailBO.BP = txtBP.Text.Trim();

            string bp = txtBP.Text.Trim() + "/" + txtBP2.Text.Trim();
            objPatientMedicalDetailBO.BP = bp;

            objPatientMedicalDetailBO.CSV = txtCVS.Text.Trim();
            objPatientMedicalDetailBO.PA = txtPA.Text.Trim();
            objPatientMedicalDetailBO.RS = txtRS.Text.Trim();
            objPatientMedicalDetailBO.TREATMENT_TYPE = rbtnTreatementType.SelectedItem.Text;
            objPatientMedicalDetailBO.TEMPERATURE = txtTemperature.Text;
            objPatientMedicalDetailBO.VEHICLE_NO = txtVehicleNo.Text;
            objPatientMedicalDetailBO.INSURANCE_DETAILS = TxtInsuraceDet.Value;

            string hyperten = Convert.ToString(rbHT.SelectedValue) + "-" + txtHT.Text.Trim().Replace("-", " ");
            objPatientMedicalDetailBO.HYPERTENSION = hyperten;
            string diabetics = Convert.ToString(rbDiabetic.SelectedValue) + "-" + txtDiabetic.Text.Trim().Replace("-", " ");
            objPatientMedicalDetailBO.DIABETICS = diabetics;
            string heart = Convert.ToString(rbHeart.SelectedValue) + "-" + txtHeart.Text.Trim().Replace("-", " ");
            objPatientMedicalDetailBO.HEARTDISEASE = heart;
            string copd = Convert.ToString(rbCOPD.SelectedValue) + "-" + txtcopd.Text.Trim().Replace("-", " ");
            objPatientMedicalDetailBO.COPD = copd;
            string asthma = Convert.ToString(rbAsthama.SelectedValue) + "-" + txtAsthama.Text.Trim().Replace("-", " ");
            objPatientMedicalDetailBO.ASTHMA = asthma;
            string std = Convert.ToString(rbSTD.SelectedValue) + "-" + txtstd.Text.Trim().Replace("-", " ");
            objPatientMedicalDetailBO.STD = std;
            string others = Convert.ToString(rbDiseases.SelectedValue) + "-" + txtDiseases.Text.Trim().Replace("-", " ");
            objPatientMedicalDetailBO.PREOTHERS = others;

            string alcohol = Convert.ToString(rbDrugsIntox.SelectedValue) + "-" + txtAlcoholDrug.Text.Trim().Replace("-", " ");

            objPatientMedicalDetailBO.CAUSEOFINJURY = causeinjury;
            objPatientMedicalDetailBO.DATEOFINJURY = txtinjurydate.Text.Trim();
            objPatientMedicalDetailBO.FIR = rbDocCer.SelectedValue;
            objPatientMedicalDetailBO.ALCOHOL_DRUGS = alcohol;
            objPatientMedicalDetailBO.G = txtg.Value.Trim();
            objPatientMedicalDetailBO.P = txtp.Value.Trim();
            objPatientMedicalDetailBO.L = txtl.Value.Trim();
            objPatientMedicalDetailBO.A = txta.Value.Trim();
            objPatientMedicalDetailBO.LMP = txtlmp.Value.Trim();
            objPatientMedicalDetailBO.EDD = txtedd.Value.Trim();
            objPatientMedicalDetailBO.EXPECTED = Convert.ToString(ddlexpected.SelectedItem);
            string addate = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;

            string roomno = TxtRoomNo.Text.Trim().Replace("|", "");
            string bedno = TxtBedNo.Text.Trim().Replace("|", "");
            //string roomtype = TxtRoomType.Value.Trim().Replace("|", "") + "|" + roomno + "|" + bedno;
            string roomtype = ddlRoomType.SelectedItem.Text.Trim().Replace("|", "") + "|" + roomno + "|" + bedno;
            if (roomtype.Length > 50)
            {
                roomtype = roomtype.Substring(0, 50);
            }

            string reqtype = "";
            if (RadioButtonList1.SelectedItem.Text.Length > 3)
            {
                reqtype = RadioButtonList1.SelectedItem.Text;
            }
            else
            {
                reqtype = RadioButtonList1.SelectedItem.Text;
            }

            objHospitalDetailsBO.ADATE = addate;
            objHospitalDetailsBO.DDATE = txtToDate.Value.Trim();
            objHospitalDetailsBO.DURSTAY = txtdurstay.Value.Trim();
            objHospitalDetailsBO.ROOMTYPE = roomtype;
            objHospitalDetailsBO.ROOMRENT = txtrrent.Value.Trim();
            objHospitalDetailsBO.MEDICINE = txtmedicine.Value.Trim();
            objHospitalDetailsBO.SEREXPENCIES = txtexpen.Value.Trim();
            //objHospitalDetailsBO.TREATDOCTOR = TxtDocName.Text.Trim();

            objHospitalDetailsBO.TREATDOCTOR = DDlTreatingDoctor.SelectedItem.Text.Trim();
            objHospitalDetailsBO.DOCPHNNO = txtdphone.Value.Trim();
            objHospitalDetailsBO.HOSPREQUEST = reqtype;
            objHospitalDetailsBO.DOCFEES = txtdfee.Value.Trim();
            objHospitalDetailsBO.INVCHARGES = txticharge.Value.Trim();
            objHospitalDetailsBO.OTHERS = txtothers.Value.Trim();
            objHospitalDetailsBO.TREATMENTCOST = txttcost.Value.Trim();
            objHospitalDetailsBO.TCINWORDS = HidCostWords.Value.Trim();
            objHospitalDetailsBO.CASESHEET = casesheet;
            objHospitalDetailsBO.PATIENTID = txtregno.Value.Trim();
            if (txtExpectedDateSurgery.Value.Trim().Length > 5)
            {
                objHospitalDetailsBO.EXPECTED_DATE_SURGERY = objHelperDateUI.IndiaToUS(txtExpectedDateSurgery.Value).ToString();
            }
            else
            {
                objHospitalDetailsBO.EXPECTED_DATE_SURGERY = "";
            }
            string CounselingRemarks = txtCounselingRemarks.Value.Trim();
            if (CounselingRemarks.Length > 500)
            {
                CounselingRemarks = CounselingRemarks.Substring(0, 500);
            }
            objHospitalDetailsBO.COUNSELING_DOCTOR_REMARKS = CounselingRemarks;
            //objHospitalDetailsBO.COUNSELING_DOCTOR_REMARKS = txtCounselingRemarks.Value;
            if (txtICUStay.Value.Trim().Length == 0)
            {
                objHospitalDetailsBO.DURATION_STAY_ICU = 0;
            }
            else
            {
                objHospitalDetailsBO.DURATION_STAY_ICU = Convert.ToInt32(txtICUStay.Value);
            }
            if (txtRoomStay.Value.Trim().Length == 0)
            {
                objHospitalDetailsBO.DURATION_STAY_ROOM = 0;
            }
            else
            {
                objHospitalDetailsBO.DURATION_STAY_ROOM = Convert.ToInt32(txtRoomStay.Value);
            }
            //if (ddlDoctQualifiation.SelectedItem.Text == "")
            //{
            //    objHospitalDetailsBO.DOCT_QUALIFICATION = "";
            //}
            //else
            //{
            //    objHospitalDetailsBO.DOCT_QUALIFICATION = ddlDoctQualifiation.SelectedItem.Text;
            //}
            // By Madheshwar(For Treatment Doctor)
            objHospitalDetailsBO.DOCT_QUALIFICATION = ddlDoctQualifiation.Value;
            string ap = "0";

            objTPADetailsBO.PREAUTHSTATUS = reqtype;
            objTPADetailsBO.TPARESPONSE = null;
            objTPADetailsBO.AUTHORIZEDTIME = "";
            objTPADetailsBO.TIMEDIFF = "";
            objTPADetailsBO.APPAMOUNT = ap;
            objTPADetailsBO.BasicPackagerate = txtBasicPackagerate.Value.Trim().Length > 0 ? Convert.ToDecimal(txtBasicPackagerate.Value) : 0;
            objTPADetailsBO.TotalPackageRate = txtTotalPackageRate.Value.Trim().Length > 0 ? Convert.ToDecimal(txtTotalPackageRate.Value) : 0;
            objTPADetailsBO.SASTShareAmount = txtSASTShare.Value.Trim().Length > 0 ? Convert.ToDecimal(txtSASTShare.Value) : 0;
            objTPADetailsBO.BeneficiaryShare = txtBeneficiaryShare.Value.Trim().Length > 0 ? Convert.ToDecimal(txtBeneficiaryShare.Value) : 0;
            string packagename = "";
            string packagerate = "";

            //  if (TxtPackage.Enabled)
            {
                if (TxtPackage.Text.Trim().Length > 3)
                {
                    packagename = TxtPackage.Text.Trim();
                    packagerate = DdlPackageRate.SelectedItem.Text;

                    //if (!TxtPackage.Enabled)
                    //{
                    //    objPPNPatientAdditionalInfoBO.is_pkg1_enable = 1;
                    //}
                    //else
                    //{
                    //    objPPNPatientAdditionalInfoBO.is_pkg1_enable = 0;
                    //}
                }
                objHospitalDetailsBO.PACKAGE_PRO = packagename;
                objHospitalDetailsBO.PACKAGE_RATE = packagerate;
                objHospitalDetailsBO.NoOfPackageCycle1 = Convert.ToInt32(txtNoOfCyclePkg1.Text);
            }
            //else
            //{
            //    objPPNPatientAdditionalInfoBO.is_pkg1_enable = 1;
            //}


            objHospitalDetailsBO.IMPLANTNAME = TxtImplantName.Text.Trim();
            objPatientInfoDetailsBO.TOKEN_VAL = txtCardIssueDate.Value.Trim();
            objPatientInfoDetailsBO.TPAZONE = DDLtpaZone.SelectedItem.Text;
            objPPNPatientAdditionalInfoBO.MEMBCATEGORY = DdlMembCategory.SelectedItem.Text;
            objPPNPatientAdditionalInfoBO.EMPCATEGORY = "";
            objPPNPatientAdditionalInfoBO.DISTRICT = TxtDistrict.Text.Trim();
            objPPNPatientAdditionalInfoBO.STATE = TxtState.Text.Trim();
            objPPNPatientAdditionalInfoBO.DOCSPECIALITY = "";



            packagename = "";
            packagerate = "";

            // if (TxtPackage1.Enabled)
            {
                if (TxtPackage1.Text.Trim().Length > 3)
                {
                    if (TxtSelrate1.Value.Trim().Length > 0)
                    {
                        packagename = TxtPackage1.Text.Trim();
                        packagerate = TxtSelrate1.Value.Trim();

                        //if (!TxtPackage1.Enabled)
                        //{
                        //    objPPNPatientAdditionalInfoBO.is_pkg2_enable = 1;
                        //}
                        //else
                        //{
                        //    objPPNPatientAdditionalInfoBO.is_pkg2_enable = 0;
                        //}
                    }
                }
                objPPNPatientAdditionalInfoBO.PACKAGE_PROC2 = packagename;
                objPPNPatientAdditionalInfoBO.PACKAGE_RATE2 = packagerate;
                objPPNPatientAdditionalInfoBO.NoOfPackageCycle2 = Convert.ToInt32(txtNoOfCyclePkg2.Text);
            }
            //else
            //{
            //    objPPNPatientAdditionalInfoBO.is_pkg2_enable = 1;
            //}

            packagename = "";
            packagerate = "";

            //if (TxtPackage2.Enabled)
            {
                if (TxtPackage2.Text.Trim().Length > 3)
                {
                    if (TxtSelrate2.Value.Trim().Length > 0)
                    {
                        packagename = TxtPackage2.Text.Trim();
                        packagerate = TxtSelrate2.Value.Trim();

                        //if (!TxtPackage2.Enabled)
                        //{
                        //    objPPNPatientAdditionalInfoBO.is_pkg3_enable = 1;
                        //}
                        //else
                        //{
                        //    objPPNPatientAdditionalInfoBO.is_pkg3_enable = 0;
                        //}
                    }
                }
                objPPNPatientAdditionalInfoBO.PACKAGE_PROC3 = packagename;
                objPPNPatientAdditionalInfoBO.PACKAGE_RATE3 = packagerate;
                objPPNPatientAdditionalInfoBO.NoOfPackageCycle3 = Convert.ToInt32(txtNoOfCyclePkg3.Text);
            }
            //else
            //{
            //    objPPNPatientAdditionalInfoBO.is_pkg3_enable = 1;
            //}

            packagename = "";
            packagerate = "";

            //if (TxtPackage3.Enabled)
            {
                if (TxtPackage3.Text.Trim().Length > 3)
                {
                    if (TxtSelrate3.Value.Trim().Length > 0)
                    {
                        packagename = TxtPackage3.Text.Trim();
                        packagerate = TxtSelrate3.Value.Trim();

                        //if (!TxtPackage3.Enabled)
                        //{
                        //    objPPNPatientAdditionalInfoBO.is_pkg4_enable = 1;
                        //}
                        //else
                        //{
                        //    objPPNPatientAdditionalInfoBO.is_pkg4_enable = 0;
                        //}
                    }
                }
                objPPNPatientAdditionalInfoBO.PACKAGE_PROC4 = packagename;
                objPPNPatientAdditionalInfoBO.PACKAGE_RATE4 = packagerate;
                objPPNPatientAdditionalInfoBO.NoOfPackageCycle4 = Convert.ToInt32(txtNoOfCyclePkg4.Text);
            }
            //else
            //{
            //    objPPNPatientAdditionalInfoBO.is_pkg4_enable = 1;
            //}

            packagename = "";
            packagerate = "";

            //if (TxtPackage4.Enabled)
            {
                if (TxtPackage4.Text.Trim().Length > 3)
                {
                    if (TxtSelrate4.Value.Trim().Length > 0)
                    {
                        packagename = TxtPackage4.Text.Trim();
                        packagerate = TxtSelrate4.Value.Trim();

                    }
                }
                objPPNPatientAdditionalInfoBO.PACKAGE_PROC5 = packagename;
                objPPNPatientAdditionalInfoBO.PACKAGE_RATE5 = packagerate;
                objPPNPatientAdditionalInfoBO.NoOfPackageCycle5 = Convert.ToInt32(txtNoOfCyclePkg5.Text);
            }
            packagename = "";
            packagerate = "";

            //if (TxtPackage4.Enabled)
            {
                if (TxtPackage6.Text.Trim().Length > 3)
                {
                    if (TxtSelrate6.Value.Trim().Length > 0)
                    {
                        packagename = TxtPackage6.Text.Trim();
                        packagerate = TxtSelrate6.Value.Trim();

                    }
                }
                objPPNPatientAdditionalInfoBO.PACKAGE_PROC6 = packagename;
                objPPNPatientAdditionalInfoBO.PACKAGE_RATE6 = packagerate;
                objPPNPatientAdditionalInfoBO.NoOfPackageCycle6 = Convert.ToInt32(txtNoOfCyclePkg6.Text);
            }
            packagename = "";
            packagerate = "";

            //if (TxtPackage4.Enabled)
            {
                if (TxtPackage7.Text.Trim().Length > 3)
                {
                    if (TxtSelrate7.Value.Trim().Length > 0)
                    {
                        packagename = TxtPackage7.Text.Trim();
                        packagerate = TxtSelrate7.Value.Trim();


                    }
                }
                objPPNPatientAdditionalInfoBO.PACKAGE_PROC7 = packagename;
                objPPNPatientAdditionalInfoBO.PACKAGE_RATE7 = packagerate;
                objPPNPatientAdditionalInfoBO.NoOfPackageCycle7 = Convert.ToInt32(txtNoOfCyclePkg7.Text);
            }
            packagename = "";
            packagerate = "";

            //if (TxtPackage4.Enabled)
            {
                if (TxtPackage8.Text.Trim().Length > 3)
                {
                    if (TxtSelrate8.Value.Trim().Length > 0)
                    {
                        packagename = TxtPackage8.Text.Trim();
                        packagerate = TxtSelrate8.Value.Trim();

                    }
                }
                objPPNPatientAdditionalInfoBO.PACKAGE_PROC8 = packagename;
                objPPNPatientAdditionalInfoBO.PACKAGE_RATE8 = packagerate;
                objPPNPatientAdditionalInfoBO.NoOfPackageCycle8 = Convert.ToInt32(txtNoOfCyclePkg8.Text);
            }
            packagename = "";
            packagerate = "";

            //if (TxtPackage4.Enabled)
            {
                if (TxtPackage9.Text.Trim().Length > 3)
                {
                    if (TxtSelrate9.Value.Trim().Length > 0)
                    {
                        packagename = TxtPackage9.Text.Trim();
                        packagerate = TxtSelrate9.Value.Trim();

                    }
                }
                objPPNPatientAdditionalInfoBO.PACKAGE_PROC9 = packagename;
                objPPNPatientAdditionalInfoBO.PACKAGE_RATE9 = packagerate;
                objPPNPatientAdditionalInfoBO.NoOfPackageCycle9 = Convert.ToInt32(txtNoOfCyclePkg9.Text);
            }
            packagename = "";
            packagerate = "";

            //if (TxtPackage4.Enabled)
            {
                if (TxtPackage10.Text.Trim().Length > 3)
                {
                    if (TxtSelrate10.Value.Trim().Length > 0)
                    {
                        packagename = TxtPackage10.Text.Trim();
                        packagerate = TxtSelrate10.Value.Trim();
                    }
                }
                objPPNPatientAdditionalInfoBO.PACKAGE_PROC10 = packagename;
                objPPNPatientAdditionalInfoBO.PACKAGE_RATE10 = packagerate;
                objPPNPatientAdditionalInfoBO.NoOfPackageCycle10 = Convert.ToInt32(txtNoOfCyclePkg10.Text);
            }
            //else
            //{
            //    objPPNPatientAdditionalInfoBO.is_pkg5_enable = 1;
            //}

            objPPNPatientAdditionalInfoBO.PULSE = Txtpulse.Text.Trim();
            objPPNPatientAdditionalInfoBO.REFERRER_TYPE = "";
            objPPNPatientAdditionalInfoBO.REFERRER_REM = "";
            objPPNPatientAdditionalInfoBO.CNS = TxtCNS.Text.Trim();
            objPPNPatientAdditionalInfoBO.CONGENT_DISEASE = RadCongDis.SelectedValue;
            objPPNPatientAdditionalInfoBO.CONSANG_MARRIAGE = RadConsangMarriage.SelectedValue;
            string familytype = "";
            string familycardtype = "";
            if (DdlFamilyType.SelectedIndex > 0)
            {
                familytype = DdlFamilyType.SelectedItem.Text;
            }
            if (DdlFamilyCardType.SelectedIndex > 0)
            {
                familycardtype = DdlFamilyCardType.SelectedItem.Text;
            }
            objPPNPatientAdditionalInfoBO.FAMILYTYPE = familytype;
            objPPNPatientAdditionalInfoBO.FAMILYCARDTYPE = familycardtype;

            string IllnessCause = "";
            foreach (ListItem item in CBLIllnessReasons.Items)
            {
                if (item.Selected)
                {
                    IllnessCause = IllnessCause + item.Text + "|";
                }
            }
            IllnessCause = IllnessCause.Trim('|');
            string typeofanesthesia = "";
            foreach (ListItem item in CBLAnesthesiaType.Items)
            {
                if (item.Selected)
                {
                    typeofanesthesia = typeofanesthesia + item.Text + "|";
                }
            }
            typeofanesthesia = typeofanesthesia.Trim('|');

            string epilepsy = Convert.ToString(RadEpilepsy.SelectedValue) + "-" + TxtEpilepsy.Text.Trim().Replace("-", " ");
            string cancer = Convert.ToString(RadCancer.SelectedValue) + "-" + TxtCancer.Text.Trim().Replace("-", " ");
            string arthiritis = Convert.ToString(RadArthritis.SelectedValue) + "-" + TxtArthritis.Text.Trim().Replace("-", " ");
            string SmokingHistory = Convert.ToString(RdoSmoking.SelectedValue) + "-" + TxtSmoking.Text.Trim().Replace("-", " ");

            if (epilepsy.Length > 500)
            {
                epilepsy = epilepsy.Substring(0, 500);
            }
            if (cancer.Length > 500)
            {
                cancer = cancer.Substring(0, 500);
            }
            if (arthiritis.Length > 500)
            {
                arthiritis = arthiritis.Substring(0, 500);
            }
            objPPNPatientAdditionalInfoBO.PRESENTILLNESSDUETO = IllnessCause;
            objPPNPatientAdditionalInfoBO.TYPEOFANESTHESIA = typeofanesthesia;

            string village = TxtVillage.Text.Trim();
            objPPNPatientAdditionalInfoBO.VILLAGE = village;
            objPPNPatientAdditionalInfoBO.SMOKING = SmokingHistory;
            objPPNPatientAdditionalInfoBO.EPILEPSY = epilepsy;
            objPPNPatientAdditionalInfoBO.CANCER = cancer;
            objPPNPatientAdditionalInfoBO.ARTHRITIS = arthiritis;
            objPPNPatientAdditionalInfoBO.DUTYDOC_CHARGES = Txtdutydoctor.Value.Trim();
            objPPNPatientAdditionalInfoBO.NURSE_CHARGES = Txtnursingcharges.Value.Trim();
            objPPNPatientAdditionalInfoBO.ICU_CHARGES = txticucharge.Value.Trim();
            objPPNPatientAdditionalInfoBO.SURGEON_CHARGES = TxtSurgeonCharges.Value.Trim();
            objPPNPatientAdditionalInfoBO.ASSTSURGEON_CHARGES = TxtAsstSurgeon.Value.Trim();
            objPPNPatientAdditionalInfoBO.ANESTHESIA_CHARGES = TxtAnesthesia.Value.Trim();
            objPPNPatientAdditionalInfoBO.IMPLANT_CHARGES = TxtImplantCharge.Value.Trim();
            objPPNPatientAdditionalInfoBO.CONSUMABLES_CHARGES = TxtConsumables.Value.Trim();
            objPPNPatientAdditionalInfoBO.DIET_CHARGES = TxtDiet.Text.Trim();
            objPPNPatientAdditionalInfoBO.BEDSIDE_CHARGES = TxtBedsidecharges.Value.Trim();
            objPPNPatientAdditionalInfoBO.PREM_RECIEPTNO = TxtPrmNum.Text.Trim();
            objPPNPatientAdditionalInfoBO.PATIENT_OCCUPATION = TxtPatOccupation.Value.Trim();
            objPPNPatientAdditionalInfoBO.EMP_OCCUPATION = TxtEmpOccupation.Value.Trim();
            objPPNPatientAdditionalInfoBO.EMP_ANNUALINCOME = TxtMainMemIncome.Value.Trim();
            objPPNPatientAdditionalInfoBO.EMPLOYER_VILLAGE = TxtEmployerVillage.Text.Trim();
            objPPNPatientAdditionalInfoBO.EMPLOYER_TALUK = TxtEmployerTaluk.Text.Trim();
            objPPNPatientAdditionalInfoBO.EMPLOYER_DISTRICT = TxtEmployerDistrict.Text.Trim();
            objPPNPatientAdditionalInfoBO.PATIENT_PHONE = TxtPhone.Value.Trim();
            objPatientInfoDetailsBO.CITY = CityTB.Text.Trim();
            objPatientInfoDetailsBO.POSTCODE = PostalCodeTB.Text.Trim();
            string mlc_nonmlc = "";
            if (RBMLC.SelectedIndex > -1)
            {
                mlc_nonmlc = RBMLC.SelectedItem.Text;
            }
            objPPNPatientAdditionalInfoBO.MLC_NONMLC = mlc_nonmlc;
            if (ddlPkgCategory1.SelectedIndex > 0)
            {
                objHospitalDetailsBO.PKG_CATEGORY1 = ddlPkgCategory1.SelectedItem.Text.Trim();
            }
            if (ddlPkgCategory2.SelectedIndex > 0)
            {
                objPPNPatientAdditionalInfoBO.PKG_CATEGORY2 = ddlPkgCategory2.SelectedItem.Text.Trim();
            }
            if (ddlPkgCategory3.SelectedIndex > 0)
            {
                objPPNPatientAdditionalInfoBO.PKG_CATEGORY3 = ddlPkgCategory3.SelectedItem.Text.Trim();
            }
            if (ddlPkgCategory4.SelectedIndex > 0)
            {
                objPPNPatientAdditionalInfoBO.PKG_CATEGORY4 = ddlPkgCategory4.SelectedItem.Text.Trim();
            }
            if (ddlPkgCategory5.SelectedIndex > 0)
            {
                objPPNPatientAdditionalInfoBO.PKG_CATEGORY5 = ddlPkgCategory5.SelectedItem.Text.Trim();
            }
            if (ddlPkgCategory6.SelectedIndex > 0)
            {
                objPPNPatientAdditionalInfoBO.PKG_CATEGORY6 = ddlPkgCategory6.SelectedItem.Text.Trim();
            }
            if (ddlPkgCategory7.SelectedIndex > 0)
            {
                objPPNPatientAdditionalInfoBO.PKG_CATEGORY7 = ddlPkgCategory7.SelectedItem.Text.Trim();
            }
            if (ddlPkgCategory8.SelectedIndex > 0)
            {
                objPPNPatientAdditionalInfoBO.PKG_CATEGORY8 = ddlPkgCategory8.SelectedItem.Text.Trim();
            }
            if (ddlPkgCategory9.SelectedIndex > 0)
            {
                objPPNPatientAdditionalInfoBO.PKG_CATEGORY9 = ddlPkgCategory9.SelectedItem.Text.Trim();
            }
            if (ddlPkgCategory10.SelectedIndex > 0)
            {
                objPPNPatientAdditionalInfoBO.PKG_CATEGORY10 = ddlPkgCategory10.SelectedItem.Text.Trim();
            }
            # region TreatmentDoctors Releated Parameters
            if (TxtHidRebind1.Value.Length > 0)
            {
                if (DDlTreatingDoctor2.SelectedItem.Value.Length > 0)
                {
                    objHospitalDetailsBO.TREATMENTDOC2 = Convert.ToInt32(DDlTreatingDoctor2.SelectedItem.Value);
                }
                else
                    objHospitalDetailsBO.TREATMENTDOC2 = 0;
            }
            else
                objHospitalDetailsBO.TREATMENTDOC2 = 0;
            if (TxtHidRebind2.Value.Length > 0)
            {
                if (DDlTreatingDoctor3.SelectedItem.Value.Length > 0)
                {
                    objHospitalDetailsBO.TREATMENTDOC3 = Convert.ToInt32(DDlTreatingDoctor3.SelectedItem.Value);
                }
                else
                    objHospitalDetailsBO.TREATMENTDOC3 = 0;
            }
            else
                objHospitalDetailsBO.TREATMENTDOC3 = 0;
            if (TxtHidRebind3.Value.Length > 0)
            {
                if (DDlTreatingDoctor4.SelectedItem.Value.Length > 0)
                {
                    objHospitalDetailsBO.TREATMENTDOC4 = Convert.ToInt32(DDlTreatingDoctor4.SelectedItem.Value);
                }
                else
                    objHospitalDetailsBO.TREATMENTDOC4 = 0;
            }
            else
                objHospitalDetailsBO.TREATMENTDOC4 = 0;
            if (TxtHidRebind4.Value.Length > 0)
            {
                if (DDlTreatingDoctor5.SelectedItem.Value.Length > 0)
                {
                    objHospitalDetailsBO.TREATMENTDOC5 = Convert.ToInt32(DDlTreatingDoctor5.SelectedItem.Value);
                }
                else
                    objHospitalDetailsBO.TREATMENTDOC5 = 0;
            }
            else
                objHospitalDetailsBO.TREATMENTDOC5 = 0;
            if (TxtHidRebind6.Value.Length > 0)
            {
                if (DDlTreatingDoctor6.SelectedItem.Value.Length > 0)
                {
                    objHospitalDetailsBO.TREATMENTDOC6 = Convert.ToInt32(DDlTreatingDoctor6.SelectedItem.Value);
                }
                else
                    objHospitalDetailsBO.TREATMENTDOC6 = 0;
            }
            else
                objHospitalDetailsBO.TREATMENTDOC6 = 0;
            if (TxtHidRebind7.Value.Length > 0)
            {
                if (DDlTreatingDoctor7.SelectedItem.Value.Length > 0)
                {
                    objHospitalDetailsBO.TREATMENTDOC7 = Convert.ToInt32(DDlTreatingDoctor7.SelectedItem.Value);
                }
                else
                    objHospitalDetailsBO.TREATMENTDOC7 = 0;
            }
            else
                objHospitalDetailsBO.TREATMENTDOC7 = 0;
            if (TxtHidRebind8.Value.Length > 0)
            {
                if (DDlTreatingDoctor8.SelectedItem.Value.Length > 0)
                {
                    objHospitalDetailsBO.TREATMENTDOC8 = Convert.ToInt32(DDlTreatingDoctor8.SelectedItem.Value);
                }
                else
                    objHospitalDetailsBO.TREATMENTDOC8 = 0;
            }
            else
                objHospitalDetailsBO.TREATMENTDOC8 = 0;
            if (TxtHidRebind9.Value.Length > 0)
            {
                if (DDlTreatingDoctor9.SelectedItem.Value.Length > 0)
                {
                    objHospitalDetailsBO.TREATMENTDOC9 = Convert.ToInt32(DDlTreatingDoctor9.SelectedItem.Value);
                }
                else
                    objHospitalDetailsBO.TREATMENTDOC9 = 0;
            }
            else
                objHospitalDetailsBO.TREATMENTDOC9 = 0;
            if (TxtHidRebind10.Value.Length > 0)
            {
                if (DDlTreatingDoctor10.SelectedItem.Value.Length > 0)
                {
                    objHospitalDetailsBO.TREATMENTDOC10 = Convert.ToInt32(DDlTreatingDoctor10.SelectedItem.Value);
                }
                else
                    objHospitalDetailsBO.TREATMENTDOC10 = 0;
            }
            else
                objHospitalDetailsBO.TREATMENTDOC10 = 0;
            objHospitalDetailsBO.DOCREGNO2 = txtregno2.Value;
            objHospitalDetailsBO.DOCREGNO3 = txtregno3.Value;
            objHospitalDetailsBO.DOCREGNO4 = txtregno4.Value;
            objHospitalDetailsBO.DOCREGNO5 = txtregno5.Value;
            objHospitalDetailsBO.DOCREGNO6 = txtregno6.Value;
            objHospitalDetailsBO.DOCREGNO7 = txtregno7.Value;
            objHospitalDetailsBO.DOCREGNO8 = txtregno8.Value;
            objHospitalDetailsBO.DOCREGNO9 = txtregno9.Value;
            objHospitalDetailsBO.DOCREGNO10 = txtregno10.Value;
            objHospitalDetailsBO.DOCQUIL2 = ddlDoctQualifiation2.Value;
            objHospitalDetailsBO.DOCQUIL3 = ddlDoctQualifiation3.Value;
            objHospitalDetailsBO.DOCQUIL4 = ddlDoctQualifiation4.Value;
            objHospitalDetailsBO.DOCQUIL5 = ddlDoctQualifiation5.Value;
            objHospitalDetailsBO.DOCQUIL6 = ddlDoctQualifiation6.Value;
            objHospitalDetailsBO.DOCQUIL7 = ddlDoctQualifiation7.Value;
            objHospitalDetailsBO.DOCQUIL8 = ddlDoctQualifiation8.Value;
            objHospitalDetailsBO.DOCQUIL9 = ddlDoctQualifiation9.Value;
            objHospitalDetailsBO.DOCQUIL10 = ddlDoctQualifiation10.Value;
            objHospitalDetailsBO.DOCMOBNO2 = txtdphone2.Value;
            objHospitalDetailsBO.DOCMOBNO3 = txtdphone3.Value;
            objHospitalDetailsBO.DOCMOBNO4 = txtdphone4.Value;
            objHospitalDetailsBO.DOCMOBNO5 = txtdphone5.Value;
            objHospitalDetailsBO.DOCMOBNO6 = txtdphone6.Value;
            objHospitalDetailsBO.DOCMOBNO7 = txtdphone7.Value;
            objHospitalDetailsBO.DOCMOBNO8 = txtdphone8.Value;
            objHospitalDetailsBO.DOCMOBNO9 = txtdphone9.Value;
            objHospitalDetailsBO.DOCMOBNO10 = txtdphone10.Value;
            #endregion

            DataTable dtRelRefNo = (DataTable)ViewState["TBL_REL_REFNO"];


            if (TxtPackage.Enabled)
            {
                objPPNPatientAdditionalInfoBO.is_pkg1_enable = 1;
            }
            else
            {
                objPPNPatientAdditionalInfoBO.is_pkg1_enable = 0;
            }

            if (TxtPackage1.Enabled)
            {
                objPPNPatientAdditionalInfoBO.is_pkg2_enable = 1;
            }
            else
            {
                objPPNPatientAdditionalInfoBO.is_pkg2_enable = 0;
            }

            if (TxtPackage2.Enabled)
            {
                objPPNPatientAdditionalInfoBO.is_pkg3_enable = 1;
            }
            else
            {
                objPPNPatientAdditionalInfoBO.is_pkg3_enable = 0;
            }

            if (TxtPackage3.Enabled)
            {
                objPPNPatientAdditionalInfoBO.is_pkg4_enable = 1;
            }
            else
            {
                objPPNPatientAdditionalInfoBO.is_pkg4_enable = 0;
            }

            if (TxtPackage4.Enabled)
            {
                objPPNPatientAdditionalInfoBO.is_pkg5_enable = 1;
            }
            else
            {
                objPPNPatientAdditionalInfoBO.is_pkg5_enable = 0;
            }
            if (TxtPackage6.Enabled)
            {
                objPPNPatientAdditionalInfoBO.is_pkg6_enable = 1;
            }
            else
            {
                objPPNPatientAdditionalInfoBO.is_pkg6_enable = 0;
            }
            if (TxtPackage7.Enabled)
            {
                objPPNPatientAdditionalInfoBO.is_pkg7_enable = 1;
            }
            else
            {
                objPPNPatientAdditionalInfoBO.is_pkg7_enable = 0;
            }
            if (TxtPackage8.Enabled)
            {
                objPPNPatientAdditionalInfoBO.is_pkg8_enable = 1;
            }
            else
            {
                objPPNPatientAdditionalInfoBO.is_pkg8_enable = 0;
            }
            if (TxtPackage9.Enabled)
            {
                objPPNPatientAdditionalInfoBO.is_pkg9_enable = 1;
            }
            else
            {
                objPPNPatientAdditionalInfoBO.is_pkg9_enable = 0;
            }
            if (TxtPackage10.Enabled)
            {
                objPPNPatientAdditionalInfoBO.is_pkg10_enable = 1;
            }
            else
            {
                objPPNPatientAdditionalInfoBO.is_pkg10_enable = 0;
            }
            if (hdn_isCovid.Value != "")
            {
                objPPNPatientAdditionalInfoBO.IsCovidCase = Convert.ToInt32(hdn_isCovid.Value);
            }
            else
            {
                objPPNPatientAdditionalInfoBO.IsCovidCase = 0;
            }

            objPPNPatientAdditionalInfoBO.Covid_Ref_Id = txtCovidRefId.Text;
            objPPNPatientAdditionalInfoBO.National_Identity_Type = txtNatIdType.Text;
            objPPNPatientAdditionalInfoBO.National_Identity_No = txtNatIdNo.Text;

            //added on 04-7-2022
            /*  if(chkbxAccidentVictims.Checked==true)
             {
                 objPPNPatientAdditionalInfoBO.AccidentVictim = "1";
             }
             else { objPPNPatientAdditionalInfoBO.AccidentVictim = "0"; }*///ended
            ObjPreAuthBAL.InsertReRequestPreAuthdetails(objPatientInfoDetailsBO, objPatientMedicalDetailBO, objHospitalDetailsBO, objTPADetailsBO, objPPNPatientAdditionalInfoBO, dtRelRefNo);
            int HID = Convert.ToInt32(ViewState["historyid"]) + 1;
            string histid = Convert.ToString(HID);
            if (TxtPackage.Text != "")
            {
                InsertPackageRerequestInvestigations(refNo, histid, GV_Investigation1, TxtPackage.Text.Trim());
            }
            if (TxtPackage1.Text != "")
            {
                InsertPackageRerequestInvestigations(refNo, histid, GV_Investigation2, TxtPackage1.Text.Trim());
            }
            if (TxtPackage2.Text != "")
            {
                InsertPackageRerequestInvestigations(refNo, histid, GV_Investigation3, TxtPackage2.Text.Trim());
            }
            if (TxtPackage3.Text != "")
            {
                InsertPackageRerequestInvestigations(refNo, histid, GV_Investigation4, TxtPackage3.Text.Trim());
            }
            if (TxtPackage4.Text != "")
            {
                InsertPackageRerequestInvestigations(refNo, histid, GV_Investigation5, TxtPackage4.Text.Trim());
            }
            if (TxtPackage6.Text != "")
            {
                InsertPackageRerequestInvestigations(refNo, histid, GV_Investigation6, TxtPackage6.Text.Trim());
            }
            if (TxtPackage7.Text != "")
            {
                InsertPackageRerequestInvestigations(refNo, histid, GV_Investigation7, TxtPackage7.Text.Trim());
            }
            if (TxtPackage8.Text != "")
            {
                InsertPackageRerequestInvestigations(refNo, histid, GV_Investigation8, TxtPackage8.Text.Trim());
            }
            if (TxtPackage9.Text != "")
            {
                InsertPackageRerequestInvestigations(refNo, histid, GV_Investigation9, TxtPackage9.Text.Trim());
            }
            if (TxtPackage10.Text != "")
            {
                InsertPackageRerequestInvestigations(refNo, histid, GV_Investigation10, TxtPackage10.Text.Trim());
            }

            emailsend = true;
            message = "Preauth Re-Request/Enhance For  " + txtpname.Value + " Is Submitted !! ";




            string SaveLocationDir = fBAL.getUploadPath(preauth_filepath);
            int count = 0;
            FileUpload[] FileControlsArr = { File1, File2, File3, File4, File5, File6, File7, File8, File9, File10, File11, File12, File13, File14, File15, File16, File17, File18, File19, File20 };
            TextBox[] fileremarks = { txtremark1, txtremark2, txtremark3, txtremark4, txtremark5, txtremark6, txtremark7, txtremark8, txtremark9, txtremark10, txtremark11, txtremark12, txtremark13, txtremark14, txtremark15, txtremark16, txtremark17, txtremark18, txtremark19, txtremark20 };

            string[] fnArr = new string[20];
            string[] strfileremarks = new string[20];
            try
            {
                int hid = Convert.ToInt32(ViewState["historyid"]) + 1;
                //ViewState["historyid"]
                for (int i = 0; i < 20; i++)
                {
                    fnArr[i] = "";
                }
                string filename = "";

                for (int i = 0; i < 20; i++)
                {
                    filename = "";
                    if ((FileControlsArr[i].Enabled) && (FileControlsArr[i].HasFile))
                    {
                        if ((FileControlsArr[i].PostedFile.ContentLength > 0) && (FileControlsArr[i].PostedFile.ContentLength < UploadFileMaxSize))
                        {
                            filename = System.IO.Path.GetFileName(FileControlsArr[i].PostedFile.FileName);
                            if (filename.Contains("&"))
                            {
                                filename = filename.Replace("&", "_");
                            }
                            if (filename.Contains("'"))
                            {
                                filename = filename.Replace("'", "_");
                            }
                            //By Madheshwar On 26-Aug-2013 to avoid space in upload
                            if (filename.Contains(" "))
                            {
                                filename = filename.Replace(" ", "_");
                            }

                            FileControlsArr[i].PostedFile.SaveAs(SaveLocationDir + refNo + "_" + hid + "_" + filename);
                            count++;
                            fnArr[i] = refNo + "_" + hid + "_" + filename;
                            strfileremarks[i] = fileremarks[i].Text;
                        }
                        else
                        {
                            message += "File " + FileControlsArr[i].FileName + " At S.No. " + (i + 1) + " Cannot be Uploaded...Size Should be Less Than 5MB !!";
                        }

                    }
                }
                string fileQuery = "";
                if (count > 0)
                {
                    int historyid = Convert.ToInt32(ViewState["historyid"]);
                    int Hid = historyid + 1;
                    ObjPreAuthBAL = new PreAuthBAL();
                    DataTable dtFile = ObjPreAuthBAL.GetBrowserDataByRefNo(refNo);
                    if (dtFile.Rows.Count > 0)
                    {
                        if (dtFile.Rows.Count > 0)
                        {
                            DataRow filerow = dtFile.Rows[0];
                            string updateQuery = "Update browser set ";
                            string updateHistQuery = "Update HISTORYTABLE set ";
                            for (int i = 1; i <= 20; i++)
                            {
                                if ((filerow[i].ToString().Length < 3) && (fnArr[i - 1].ToString().Length > 3))
                                {
                                    fileQuery += dtFile.Columns[i].ColumnName + "='" + fnArr[i - 1].ToString() + "'," + dtFile.Columns[i + 20].ColumnName + "='" + fileremarks[i - 1].Text.Replace("'", "").Trim() + "',";
                                    updateQuery += dtFile.Columns[i].ColumnName + "=?," + dtFile.Columns[i + 20].ColumnName + "=?,";
                                    updateHistQuery += dtFile.Columns[i].ColumnName + "=?," + dtFile.Columns[i + 20].ColumnName + "=?,";
                                }
                            }
                            updateQuery = updateQuery.TrimEnd(',');
                            updateQuery += " where refNo =? ";

                            updateHistQuery = updateHistQuery.TrimEnd(',');
                            updateHistQuery += " where refNo =? and HISTORYID=?";

                            fileQuery = fileQuery.TrimEnd(',');
                            string strhid = Convert.ToString(ViewState["historyid"]);
                            ObjPreAuthBAL.UpdatePreauthBrowserHistoryFiles(updateQuery, updateHistQuery, refNo, filerow, fnArr, strfileremarks, strhid);

                            ViewState["fileQuery"] = fileQuery;
                            ViewState["fileArray"] = fnArr;
                        }
                    }
                }

                string tpacode = DdlProvider.SelectedValue;
                bool IntTPA = false;
                string[] tpaArray = (string[])ObjPreAuthBAL.GetPPNInt();
                for (int i = 0; i < tpaArray.Length; i++)
                {
                    if (tpacode == tpaArray[i])
                    {
                        IntTPA = true;
                        break;
                    }
                }
                if (IntTPA)
                {
                    string fir = "";
                    string drug = "";
                    if (rbDocCer.SelectedIndex >= 0)
                    {
                        fir = rbDocCer.SelectedItem.Text;
                    }
                    if (rbDrugsIntox.SelectedIndex >= 0)
                    {
                        drug = rbDrugsIntox.SelectedItem.Text;
                    }
                    string timediff = "";

                    postPreAuth_ReRequest(requestDT, timediff, anypredis, fir, drug);
                    SendEmailSmsAlert();
                }
            }
            catch (Exception ex)
            {
                message += " Files Cannot be Uploaded...";
            }
            if (emailsend)
            {
                Session["msg"] = message;
                Response.Redirect("~/PPN/Hospital/UI/HospitalPreauthInbox.aspx");
            }
        }
        catch (System.Exception ex)
        {
            //if (txn != null)
            //{
            //    txn.Rollback();
            //}
            MessageLBL.Text = "Request could not be submitted. Please check the Information Data !!" + "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            //if (emailsend)
            //{
            //    Session["msg"] = message;
            //    Response.Redirect("~/PPN/Hospital/UI/HospitalPreauthInbox.aspx");
            //}

            //#region PmJay Transaction

            //if (hidScheme.Value.ToString() == "130555")
            //{
            //    PmJayBAL ObjPmJayBAL = new PmJayBAL();
            //    PmJayTransactionBO PmJayTranBO = new PmJayTransactionBO();
            //    PmJayTranBO.stateLgdCode = PmJayBAL.stateLgdCode;
            //    PmJayTranBO.stateTrnId = objPatientInfoDetailsBO.REFNO;
            //    PmJayTranBO.hospitalId = Convert.ToString(Session["entitycode"]);
            //    PmJayTranBO.nhpmBeneficiaryId = objPatientInfoDetailsBO.PR_TPAID;
            //    PmJayTranBO.nhpmBeneficiarySrcId = objPatientInfoDetailsBO.PR_POLNO;
            //    PmJayTranBO.nhpmSchemeRenewalId = objPatientInfoDetailsBO.PR_TPAID;
            //    PmJayTranBO.nhpmBeneficiaryFamilyId = objPatientInfoDetailsBO.PR_TPAID;
            //    PmJayTranBO.nhpmPatientName = objPatientInfoDetailsBO.PR_NAME;
            //    PmJayTranBO.nhpmPatientAge = objPatientInfoDetailsBO.PR_AGE;
            //    PmJayTranBO.nhpmPatientGender = objPatientInfoDetailsBO.PR_SEX;
            //    PmJayTranBO.nhpmDiagnosisCode = string.Empty;
            //    PmJayTranBO.nhpmDiagnosisName = objPatientMedicalDetailBO.PDIAGNOSIS1;

            //    string format = "dd/MM/yyyy h:m tt";
            //    DateTime aDate;
            //    string admdate = objHospitalDetailsBO.ADATE;
            //    if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
            //    {
            //    }
            //    PmJayTranBO.admissionDate = aDate.ToString("yyyy-MM-dd hh:mm:ss");

            //    if (objHospitalDetailsBO.EXPECTED_DATE_SURGERY.Length == 10)
            //    {
            //        DateTime tDate;
            //        string tddate = objHospitalDetailsBO.EXPECTED_DATE_SURGERY;
            //        if (DateTime.TryParseExact(tddate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out tDate))
            //        {
            //        }
            //        PmJayTranBO.treatmentDate = tDate.ToString("yyyy-MM-dd hh:mm:ss");
            //    }
            //    else
            //    {
            //        PmJayTranBO.treatmentDate = aDate.ToString("yyyy-MM-dd hh:mm:ss");
            //    }

            //    DateTime dDate;
            //    string dcdate = objHospitalDetailsBO.DDATE;
            //    if (DateTime.TryParseExact(dcdate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
            //    {
            //    }
            //    PmJayTranBO.dischargeDate = dDate.ToString("yyyy-MM-dd hh:mm:ss");

            //    PmJayTranBO.treatingDoctorRegNo = objHospitalDetailsBO.PATIENTID;
            //    PmJayTranBO.treatingDoctorName = objHospitalDetailsBO.TREATDOCTOR;
            //    PmJayTranBO.treatingDoctorQualification = objHospitalDetailsBO.TREATDOCTOR_DESIGN;
            //    PmJayTranBO.trnAmount = objHospitalDetailsBO.TREATMENTCOST;
            //    // PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("PREAUTH", "INFO SUBMITTED");
            //    PmJayTranBO.trnEventDate = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss");
            //    PmJayTranBO.trnDetails = "no";
            //    PmJayTranBO.aadharVerifiedYN = objPatientInfoDetailsBO.AADHAARSEEDING;
            //    PmJayTranBO.enhancementFlag = reqtype.Contains("ENHANCE") ? "Y" : "N"; ;
            //    PmJayTranBO.PACKAGE_PRO = objHospitalDetailsBO.PACKAGE_PRO;
            //    PmJayTranBO.PACKAGE_RATE = objHospitalDetailsBO.PACKAGE_RATE;
            //    PmJayTranBO.PACKAGE_PROC2 = objPPNPatientAdditionalInfoBO.PACKAGE_PROC2;
            //    PmJayTranBO.PACKAGE_RATE2 = objPPNPatientAdditionalInfoBO.PACKAGE_RATE2;
            //    PmJayTranBO.PACKAGE_PROC3 = objPPNPatientAdditionalInfoBO.PACKAGE_PROC3;
            //    PmJayTranBO.PACKAGE_RATE3 = objPPNPatientAdditionalInfoBO.PACKAGE_RATE3;
            //    PmJayTranBO.PACKAGE_PROC4 = objPPNPatientAdditionalInfoBO.PACKAGE_PROC4;
            //    PmJayTranBO.PACKAGE_RATE4 = objPPNPatientAdditionalInfoBO.PACKAGE_RATE4;
            //    PmJayTranBO.PACKAGE_PROC5 = objPPNPatientAdditionalInfoBO.PACKAGE_PROC5;
            //    PmJayTranBO.PACKAGE_RATE5 = objPPNPatientAdditionalInfoBO.PACKAGE_RATE5;
            //    PmJayTranBO.tpaCode = DdlProvider.SelectedItem.Value;
            //    PmJayTranBO.userId = Convert.ToString(Session["userid"]);
            //    //PmJayTranBO.cmchistnStatus = objHospitalDetailsBO.HOSPREQUEST;

            //    // ObjPmJayBAL.testTransactionService("PREAUTH", PmJayTranBO);

            //    if (hosptype.Contains("Government") || hosptype.Contains("Semi-Government"))
            //    {
            //        #region  preauth info submitted

            //        PmJayTranBO.cmchistnStatus = objHospitalDetailsBO.HOSPREQUEST;
            //        PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("PREAUTH", "INFO SUBMITTED");
            //        ObjPmJayBAL.testTransactionService("PREAUTH", PmJayTranBO);

            //        #endregion

            //        #region preauth ENHANCED Entry for auto approved

            //        PmJayTranBO.cmchistnStatus = "ENHANCED";
            //        PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("PREAUTH", "ENHANCED");
            //        ObjPmJayBAL.testTransactionService("PREAUTH", PmJayTranBO);

            //        #endregion

            //    }
            //    else
            //    {
            //        PmJayTranBO.cmchistnStatus = objHospitalDetailsBO.HOSPREQUEST;
            //        PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("PREAUTH", "INFO SUBMITTED");
            //        ObjPmJayBAL.testTransactionService("PREAUTH", PmJayTranBO);
            //    }
            //}
            //#endregion

            ObjPreAuthBAL = null;
            objPatientInfoDetailsBO = null;
            objPatientMedicalDetailBO = null;
            objHospitalDetailsBO = null;
            objTPADetailsBO = null;
            objPPNPatientAdditionalInfoBO = null;
        }
    }
    //private void bindscheme()
    //{
    //    ObjPreAuthBAL = new PreAuthBAL();
    //    DataTable dt = null;
    //    try
    //    {
    //        dt = new DataTable();
    //        dt = ObjPreAuthBAL.getscheme_subtype(Convert.ToString(Session["entitycode"]));
    //        string subtype = dt.Rows[0]["scheme_subtype"].ToString();
    //        string[] str = subtype.Split('|');

    //        if (str.Length > 1)
    //        {

    //            foreach (string value in str)
    //            {
    //                if (!string.IsNullOrEmpty(value))
    //                {
    //                    // ChklPayerScheme.Items.Add(new ListItem(EmpRequestInfo["HEALTHSCHEME"].ToString(), EmpRequestInfo["SCHEMEID"].ToString()));

    //                    CheckBoxList1.Items.Add(value);
    //                    CheckBoxList1.Items.FindByText(value).Selected = true;
    //                }
    //            }
    //            CheckBoxList1.Visible = true;
    //            // PAYER_SCHEME_subtype.Visible = true;
    //            //arogyasubtype.Visible = true;
    //            //hidsup1.Visible = true;
    //        }
    //        else
    //        {
    //            CheckBoxList1.Visible = false;
    //            //PAYER_SCHEME_subtype.Visible = false;
    //            //arogyasubtype.Visible = false;
    //            //hidsup1.Visible = false;
    //        }
    //    }
    //    catch (Exception ex)
    //    { 

    //    }
    //}
    private void FillReRequestDetails(string vrefno)
    {
        ObjPreAuthBAL = new PreAuthBAL();
        DataTable MembDt = null;
        DataTable Dtpackage1 = null;
        DataTable Dtpackage2 = null;
        DataTable Dtpackage3 = null;
        DataTable Dtpackage4 = null;
        DataTable Dtpackage5 = null;
        DataTable Dtpackage6 = null;
        DataTable Dtpackage7 = null;
        DataTable Dtpackage8 = null;
        DataTable Dtpackage9 = null;
        DataTable Dtpackage10 = null;
        TBRereqFiles.Visible = true;
        objHelperBAL = new HelperBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string Histid = "";
        try
        {
            MembDt = new DataTable();
            MembDt = ObjPreAuthBAL.FillReRequestDetails(entitycode, vrefno);
            //bindscheme();
            if (MembDt.Rows.Count > 0)
            {
                DataRow odr = MembDt.Rows[0];

                if (Convert.ToString(odr["isCovidcase"]) == "1")
                {
                    hdn_isCovid.Value = "1";
                    lblCovid.Text = "Covid Case";
                    lblCovid.Visible = true;
                    divCovid.Visible = true;
                    txtCovidRefId.Text = Convert.ToString(odr["covid_ref_id"]);
                    txtNatIdType.Text = Convert.ToString(odr["National_Identity_Type"]);
                    txtNatIdNo.Text = Convert.ToString(odr["National_Identity_No"]);
                    hdnfmsdoa.Value = Convert.ToString(odr["FMSDOA"]);
                    UpdatePanel76.Update();
                }
                hdnDRaft.Value = "1";
                ImgbtnKutumba.Visible = false;
                ImageButton2.Visible = false;
                LBLRefId.Text = vrefno;
                txtpname.Value = Convert.ToString(odr["PR_NAME"]);
                txtpname.Disabled = true;
                txtEmpName.Value = Convert.ToString(odr["EMPLOYEENAME"]);
                txtcorporate.Text = Convert.ToString(odr["PR_CORP"]);
                string[] age = Convert.ToString(odr["PR_AGE"]).Split(' ');
                if (age.Length == 2)
                {
                    txtage.Value = age[0].Trim();
                    if (DDlage.Items.FindByText(age[1].Trim()) != null)
                    {
                        DDlage.Items.FindByText(age[1].Trim()).Selected = true;
                    }
                }
                string gender = Convert.ToString(odr["PR_SEX"]);
                if (ddlsex.Items.FindByText(gender) != null)
                {
                    ddlsex.Items.FindByText(gender).Selected = true;
                    if (gender.Equals("Male"))
                    {
                        TRMAT0.Visible = false;
                        TRMAT1.Visible = false;
                        TRMAT2.Visible = false;
                        TRMAT3.Visible = false;
                    }
                    else
                    {
                        TRMAT0.Visible = false;
                        TRMAT1.Visible = false;
                        TRMAT2.Visible = false;
                        TRMAT3.Visible = false;
                    }
                }
                // Lblpayerzone.Text = Convert.ToString(odr["TPAZONE"]);
                txttpaid.Value = Convert.ToString(odr["PR_TPAID"]);
                string tpacode = Convert.ToString(odr["TPACODE"]);
                ViewState["TPACODE"] = Convert.ToString(odr["TPACODE"]);
                hidScheme.Value = Convert.ToString(odr["SCHEMEID"]);
                //modified on 29-06-2022
                if (hidScheme.Value.Equals("130562"))
                {
                    rbScanType.SelectedValue = odr["SCAN_TYPE"].ToString();
                    fillCTMRBodyMaster();
                    ddlbodyparts.SelectedItem.Text = Convert.ToString(odr["BODY_PART"]);
                    ddlbodyparts.Enabled = false;
                    ddlEmergencyType.SelectedItem.Text = Convert.ToString(odr["emergency_type"]);
                    txtEmergencyOthers.Value = Convert.ToString(odr["emergency_type_others"]);
                    ddlEmergencyType.Enabled = false;
                    txtEmergencyOthers.Disabled = true;
                    tdEmergencyType1.Attributes["style"] = "display:block;";
                    tdEmergencyType2.Attributes["style"] = "display:block;";
                    tremergencyOthers.Attributes["style"] = "display:block;";
                    btnDraft.Visible = false;
                }


                if (odr["IsAccidentVictims"].ToString().Equals("1"))
                {
                    chkbxAccidentVictims.Checked = true;
                    hdnaccidentVictims.Value = "1";
                    TrAccidentvictims.Visible = true;
                    chkbxAccidentVictims.Visible = true;
                    chkbxAccidentVictims.Enabled = false;

                }//ended
                if (odr["IsAcidVictims"].ToString().Equals("1"))
                {
                    chkbxAcidVictims.Checked = true;
                    hdnAcidVictim.Value = "1";
                    TrAcidVictim.Visible = true;
                    chkbxAcidVictims.Visible = true;
                    chkbxAcidVictims.Enabled = false;

                }

                fillcategory1(tpacode);
                fillcategory2(tpacode);
                fillcategory3(tpacode);
                fillcategory4(tpacode);
                fillcategory5(tpacode);
                fillcategory6(tpacode);
                fillcategory7(tpacode);
                fillcategory8(tpacode);
                fillcategory9(tpacode);
                fillcategory10(tpacode);

                string TPACodeY = odr["PR_TPA"].ToString();
                if (DdlProvider.Items.FindByValue(TPACodeY) != null)
                {
                    DdlProvider.Enabled = false;
                    DdlProvider.ClearSelection();
                    DdlProvider.Items.FindByValue(TPACodeY).Selected = true;
                }
                else if (DdlProvider.Items.FindByText(TPACodeY) != null)
                {
                    DdlProvider.Enabled = false;
                    DdlProvider.ClearSelection();
                    DdlProvider.Items.FindByText(TPACodeY).Selected = true;
                }

                objHelperBAL = new HelperBAL();

                txtScheme.Value = Convert.ToString(odr["HEALTH_SCHEME"]);


                if (hidScheme.Value.ToString() == "130543" || hidScheme.Value.Contains("Yashaswini"))
                {
                    lblyaswani.Text = "YESHASVINI UHID NO";
                    hidKGId.Value = Convert.ToString(odr["Yashwani_uhid"]);
                    Label1.Text = "Patient IP No. / OP No.";
                    family_value = 1;
                    fillZone();
                }
                else if (hidScheme.Value.ToString() == "130555")
                {
                    lblyaswani.Text = "ARKID NO";
                    hidKGId.Value = Convert.ToString(odr["Yashwani_uhid"]);
                    fillZone();
                }
                else
                {
                    lblyaswani.Text = "KGID NO";
                    hidKGId.Value = Convert.ToString(odr["KGID"]);
                    Label1.Text = "Patient IP No.";
                    fillZone();
                }
                //if (hidScheme.Value.ToString() != "130543" || hidScheme.Value.Contains("Yashaswini"))
                //{
                //    if (!objHelperBAL.IsWorkingHoursEnabled(Convert.ToString(odr["TPACODE"])))
                //    {
                //        BtnSubmit.Visible = false;
                //    }
                //}
                string martialstatus = Convert.ToString(odr["MARITAL_STATUS"]);
                if (ddlMaritalStatus.Items.FindByText(martialstatus) != null)
                {
                    ddlMaritalStatus.Items.FindByText(martialstatus).Selected = true;
                }
                DdlRelation.Items.FindByValue("M").Selected = true;
                txtmobile.Value = Convert.ToString(odr["PR_MOBILE"]);
                txtcardtype.Text = Convert.ToString(odr["PR_POLTYPE"]);
                txtpolno.Value = Convert.ToString(odr["PR_POLNO"]);
                txtFamilyCardNo.Value = Convert.ToString(odr["PR_POLNO"]);
                txtFamilyCardNo.Disabled = true;
                txtKutumbaID.Value = Convert.ToString(odr["PR_POLNO"]);
                txtKutumbaID.Disabled = true;
                ddlKutumba.Enabled = false;
                txtaddr.Value = Convert.ToString(odr["PR_ADD"]);
                Hid_PatientPhoto.Value = Convert.ToString(odr["PATIENT_PHOTO"]);                // For displaying patient photo newly added
                try
                {
                    showPatientPhoto(vrefno, Hid_PatientPhoto.Value);                               // For displaying patient photo newly added        
                }
                catch (Exception ex)
                {

                }
                txtmail.Value = Convert.ToString(odr["PR_MAILID"]);
                TXTIPNum.Value = Convert.ToString(odr["IP_OPNO"]);


                CustomizeLabelHeader(TPACodeY);
                CustomizeLabelText(TPACodeY);
                FillHealthCAmpDetails(txtpolno.Value);
                if (DDLtpaZone.Items.FindByValue(odr["TPAZONE"].ToString()) != null)
                {
                    //DDLtpaZone.Enabled = false;
                    DDLtpaZone.ClearSelection();
                    DDLtpaZone.Items.FindByValue(odr["TPAZONE"].ToString()).Selected = true;
                }
                ViewState["historyid"] = odr["HIST_TABLE_SIZE"].ToString().Trim();

                txtCardIssueDate.Value = Convert.ToString(odr["TOKEN_VAL1"]);
                txtEmpID.Value = Convert.ToString(odr["PR_CORPID"]);

                txtaddr.Value = odr["PR_ADD"].ToString();
                string relation = Convert.ToString(odr["RELATION"]);

                if (relation.Trim().Length > 2 & relation.Contains("|"))
                {
                    string r_code = Convert.ToString(relation.Split('|').GetValue(0));
                    if (DdlRelation.Items.FindByValue(r_code) != null)
                    {
                        DdlRelation.ClearSelection();
                        DdlRelation.Items.FindByValue(r_code).Selected = true;
                    }
                }

                if (DdlInsComp.Items.FindByValue(odr["PR_INSCOMP"].ToString()) != null)
                {
                    DdlInsComp.ClearSelection();
                    DdlInsComp.Items.FindByValue(odr["PR_INSCOMP"].ToString()).Selected = true;
                }
                TxtVillage.Text = Convert.ToString(odr["VILLAGE"]);

                TxtDistrict.Text = Convert.ToString(odr["DISTRICT"]);
                TxtState.Text = Convert.ToString(odr["state"]);
                CityTB.Text = odr["CITY"].ToString();
                CountryTB.Text = odr["COUNTRY"].ToString();
                PostalCodeTB.Text = odr["POSTCODE"].ToString();
                if (DdlFamilyCardType.Items.FindByText(Convert.ToString(odr["FAMILYCARDTYPE"])) != null)
                {
                    DdlFamilyCardType.Items.FindByText(Convert.ToString(odr["FAMILYCARDTYPE"])).Selected = true;
                }
                if (DdlFamilyType.Items.FindByText(Convert.ToString(odr["FAMILYTYPE"])) != null)
                {
                    DdlFamilyType.Items.FindByText(Convert.ToString(odr["FAMILYTYPE"])).Selected = true;
                }

                txtDateOfBirth.Value = odr["DATE_OF_BIRTH1"].ToString();

                //Referrer Details
                // ddlReferrer.ClearSelection();
                //try
                //{
                //    if (odr["REFERAL_TYPE"].ToString().Trim().Length > 0)
                //        ddlReferrer.Items.FindByText(odr["REFERAL_TYPE"].ToString()).Selected = true;
                //}
                //catch (Exception Ex)
                //{
                //    if (odr["REFERAL_TYPE"].ToString().Trim().Length > 0)
                //        ddlReferrer.Items.FindByValue(odr["REFERAL_TYPE"].ToString()).Selected = true;
                //}
                txtreferaldate.Value = odr["DATE_OF_REFERAL1"].ToString();
                TxtReferalId.Text = odr["REFERRER_ID"].ToString();

                txtReferrerRemarks.Text = odr["REFERRER_REMARKS"].ToString();
                // Patient medical Information

                txtailment.Value = odr["ADAILMENT"].ToString();
                txtdofpail.Value = odr["DURADALIMENT"].ToString();
                txtehistory.Value = odr["EARHISOFAILMENT"].ToString();
                txtcfinding.Value = odr["RELAVENTCLINFIND"].ToString();

                string[] anypredis = odr["ANYPREDIS"].ToString().Split('-');

                if (anypredis.Length == 2)
                {
                    rbPredis.Items.FindByText(anypredis[0]).Selected = true;
                    TxtComplication.Text = anypredis[1];
                }
                else
                {
                    TxtComplication.Text = anypredis[0];
                }
                if (odr["TREATMENT_TYPE"].ToString().Contains("Surgical Management"))
                {
                    rbtnTreatementType.SelectedValue = "S";
                    //txtExpectedDateSurgery.Disabled = false;
                }
                else
                {
                    rbtnTreatementType.SelectedValue = "M";
                    //txtExpectedDateSurgery.Disabled = true;
                }
                txtpdiagnosis1.Text = odr["PDIAGNOSIS1"].ToString();
                txtpdiagnosis2.Text = odr["PDIAGNOSIS2"].ToString();
                TxtICD1.Text = odr["ICD1"].ToString();
                TxtICD2.Text = odr["ICD2"].ToString();

                txtinvest.Value = odr["INVESTIGATION"].ToString();
                txtintensive.Value = odr["INTENSIVECARE"].ToString();
                txtmedical.Value = odr["MEDICALMANGEMENT"].ToString();
                txtsmanage.Value = odr["SURGICALMANAGEMENT"].ToString();
                txtprothers.Value = odr["PROPOSEDOTHERS"].ToString();
                TxtCPT1.Text = odr["CPTCODE1"].ToString();
                TxtCPT2.Text = odr["CPTCODE2"].ToString();
                TxtCPT3.Text = odr["CPTCODE3"].ToString();
                TxtCPT4.Text = odr["CPTCODE4"].ToString();
                TxtCPT5.Text = odr["CPTCODE5"].ToString();

                //txtBP.Text = odr["BP"].ToString();
                if (odr["BP"].ToString().Contains("/"))
                {
                    string[] BP = odr["BP"].ToString().Split('/');
                    txtBP.Text = BP[0].ToString();
                    txtBP2.Text = BP[1].ToString();
                }
                txtCVS.Text = odr["CSV"].ToString();
                txtPA.Text = odr["PA"].ToString();
                txtRS.Text = odr["RS"].ToString();
                Txtpulse.Text = odr["PULSE"].ToString();
                TxtCNS.Text = odr["CNS"].ToString();
                txtDateReportingNWH.Value = odr["DATE_REPORTING_NWH1"].ToString();
                if (odr["TREATMENT_TYPE"].Equals("Medical Management"))
                {
                    rbtnTreatementType.Items[0].Selected = true;
                }
                else
                {
                    rbtnTreatementType.Items[0].Selected = true;
                }
                txtTemperature.Text = odr["TEMPERATURE"].ToString();

                //txtExpectedDateSurgery.Value = odr["EXPECTED_DATE_SURGERY1"].ToString();
                txtExpectedDateSurgery.Value = odr["EXPECTED_DATE_SURGERY2"].ToString();
                txtCounselingRemarks.Value = odr["COUNSELING_DOCTOR_REMARKS"].ToString();

                string[] temp = odr["HYPERTENSION"].ToString().Split('-');
                rbHT.ClearSelection();
                if (temp.Length == 2)
                {
                    if (rbHT.Items.FindByValue(temp[0]) != null)
                    {
                        rbHT.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtHT.Text = temp[1];
                }
                rbDiabetic.ClearSelection();
                temp = odr["DIABETICS"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    if (rbDiabetic.Items.FindByValue(temp[0]) != null)
                    {
                        rbDiabetic.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtDiabetic.Text = temp[1];
                }

                rbHeart.ClearSelection();
                temp = odr["HEARTDISEASE"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    if (rbHeart.Items.FindByValue(temp[0]) != null)
                    {
                        rbHeart.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtHeart.Text = temp[1];
                }
                rbAsthama.ClearSelection();
                temp = odr["ASTHMA"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    if (rbAsthama.Items.FindByValue(temp[0]) != null)
                    {
                        rbAsthama.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtAsthama.Text = temp[1];
                }
                rbDiseases.ClearSelection();
                temp = odr["PREOTHERS"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    if (rbDiseases.Items.FindByValue(temp[0]) != null)
                    {
                        rbDiseases.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtDiseases.Text = temp[1];

                }
                temp = odr["COPD"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    rbCOPD.ClearSelection();
                    if (rbCOPD.Items.FindByValue(temp[0]) != null)
                    {
                        rbCOPD.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtcopd.Text = temp[1];
                }
                temp = odr["STD"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    rbSTD.ClearSelection();
                    if (rbSTD.Items.FindByValue(temp[0]) != null)
                    {
                        rbSTD.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtstd.Text = temp[1];
                }

                temp = odr["ALCOHOL_DRUGS"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    rbDrugsIntox.ClearSelection();
                    if (rbDrugsIntox.Items.FindByValue(temp[0]) != null)
                    {
                        rbDrugsIntox.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtAlcoholDrug.Text = temp[1];
                }

                char[] ch = new char[] { '-' };
                temp = odr["CANCER"].ToString().Split('-');
                RadCancer.ClearSelection();
                if (RadCancer.Items.FindByValue(temp[0].Trim()) != null)
                {
                    RadCancer.Items.FindByValue(temp[0].Trim()).Selected = true;
                }
                else
                {
                    RadCancer.Items.FindByValue("Not Mentioned").Selected = true;
                }
                if (temp.Length == 2)
                {
                    TxtCancer.Text = temp[1];
                }

                temp = odr["EPILEPSY"].ToString().Split('-');
                RadEpilepsy.ClearSelection();
                if (RadEpilepsy.Items.FindByValue(temp[0].Trim()) != null)
                {
                    RadEpilepsy.Items.FindByValue(temp[0].Trim()).Selected = true;
                }
                else
                {
                    RadEpilepsy.Items.FindByValue("Not Mentioned").Selected = true;
                }
                if (temp.Length == 2)
                {
                    TxtEpilepsy.Text = temp[1];
                }


                temp = odr["ARTHRITIS"].ToString().Split('-');
                RadArthritis.ClearSelection();
                if (RadArthritis.Items.FindByValue(temp[0].Trim()) != null)
                {
                    RadArthritis.Items.FindByValue(temp[0].Trim()).Selected = true;
                }
                else
                {
                    RadArthritis.Items.FindByValue("Not Mentioned").Selected = true;
                }
                if (temp.Length == 2)
                {
                    TxtArthritis.Text = temp[1];
                }
                temp = Convert.ToString(odr["SMOKING"]).Split('-');
                if (RdoSmoking.Items.FindByValue(temp[0].Trim()) != null)
                {
                    RdoSmoking.Items.FindByValue(temp[0].Trim()).Selected = true;
                }
                else
                {
                    RdoSmoking.Items.FindByValue("No").Selected = true;
                }
                if (temp.Length == 2)
                {
                    TxtSmoking.Text = temp[1];
                }

                if (RadCongDis.Items.FindByValue(Convert.ToString(odr["CONGENT_DISEASE"])) != null)
                {
                    RadCongDis.ClearSelection();
                    RadCongDis.Items.FindByValue(Convert.ToString(odr["CONGENT_DISEASE"])).Selected = true;
                }
                if (RadConsangMarriage.Items.FindByValue(Convert.ToString(odr["CONSANG_MARRIAGE"])) != null)
                {
                    RadConsangMarriage.ClearSelection();
                    RadConsangMarriage.Items.FindByValue(Convert.ToString(odr["CONSANG_MARRIAGE"])).Selected = true;
                }


                txtg.Value = odr["G"].ToString();
                txtp.Value = odr["P"].ToString();
                txtl.Value = odr["L"].ToString();
                txta.Value = odr["A"].ToString();
                txtlmp.Value = odr["LMP"].ToString();
                txtedd.Value = odr["EDD"].ToString();

                if (ddlexpected.Items.FindByText(odr["EXPECTED"].ToString()) != null)
                {
                    ddlexpected.Items.FindByText(odr["EXPECTED"].ToString()).Selected = true;
                }

                txtinjuri.Value = odr["CAUSEOFINJURY"].ToString();
                txtinjurydate.Text = odr["DATEOFINJURY"].ToString().Replace("12:00:00 AM", "");



                rbDocCer.ClearSelection();
                if (rbDocCer.Items.FindByValue(odr["FIR"].ToString()) != null)
                {
                    rbDocCer.Items.FindByValue(odr["FIR"].ToString()).Selected = true;
                }

                string admdate = odr["ADATE"].ToString().Trim();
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

                txtToDate.Value = odr["ddate"].ToString();
                txtdurstay.Value = odr["durstay"].ToString();
                txtICUStay.Value = odr["DURATION_STAY_ICU"].ToString();
                txtRoomStay.Value = odr["DURATION_STAY_ROOM"].ToString();


                string[] roomtype = odr["ROOMTYPE"].ToString().Split('|');

                if (roomtype.Length == 3)
                {
                    //TxtRoomType.Value = roomtype[0];
                    if (ddlRoomType.Items.FindByText(roomtype[0]) != null)
                    {

                        ddlRoomType.ClearSelection();
                        ddlRoomType.Items.FindByText(roomtype[0]).Selected = true;

                    }
                    else
                    {
                        ddlRoomType.Items.Add(roomtype[0]);
                        ddlRoomType.Items.FindByText(roomtype[0]).Selected = true;
                    }
                    TxtRoomNo.Text = roomtype[1];
                    TxtBedNo.Text = roomtype[2];
                }
                else
                {
                    //TxtRoomType.Value = roomtype[0];
                    if (ddlRoomType.Items.FindByText(roomtype[0]) != null)
                    {

                        ddlRoomType.Items.FindByText(roomtype[0]).Selected = true;

                    }
                    else
                    {
                        ddlRoomType.Items.Add(roomtype[0]);
                        ddlRoomType.Items.FindByText(roomtype[0]).Selected = true;
                    }
                }

                txtmedicine.Value = odr["medicine"].ToString();
                txtexpen.Value = odr["serexpencies"].ToString();
                // By Madheshwar(For Treatment Doctor)
                fillTreatingDoctor();
                // END
                //TxtDocName.Text = odr["treatdoctor"].ToString();
                string treatingdoctor = odr["treatdoctor"].ToString();
                if (DDlTreatingDoctor.Items.FindByText(treatingdoctor) != null)
                {
                    //DDlTreatingDoctor.Enabled = true;
                    DDlTreatingDoctor.ClearSelection();
                    DDlTreatingDoctor.Items.FindByText(treatingdoctor).Selected = true;
                    //DDlTreatingDoctor.Enabled = false;
                }


                //ddlDoctQualifiation.ClearSelection();
                //if (ddlDoctQualifiation.Items.FindByText(odr["DOCT_QUALIFICATION"].ToString()) != null)
                //{
                //    ddlDoctQualifiation.Items.FindByText(odr["DOCT_QUALIFICATION"].ToString()).Selected = true;
                //}
                // By Madheshwar(For Treatment Doctor)
                ddlDoctQualifiation.Value = odr["DOCT_QUALIFICATION"].ToString();

                txtdphone.Value = odr["docphnno"].ToString();
                txtdfee.Value = odr["docfees"].ToString();
                txticharge.Value = odr["invcharges"].ToString();

                // txttcost.Value = odr["treatmentcost"].ToString();
                Txttcostwords.Text = odr["TCInwords"].ToString();
                HidCostWords.Value = odr["TCInwords"].ToString();
                txtrrent.Value = odr["ROOMRENT"].ToString();
                txtothers.Value = odr["othershosp"].ToString();
                txtcasheet.Value = odr["CASESHEET"].ToString();
                txttcost.Value = odr["TREATMENTCOST"].ToString();

                //txtBasicPackagerate.Value = odr["BasicPackagerate"].ToString();
                //txtTotalPackageRate.Value = odr["TotalPackageRate"].ToString();
                txtSASTShare.Value = odr["nhmshare"].ToString();
                //txtBeneficiaryShare.Value = odr["BeneficiaryShare"].ToString();

                ViewState["Treatcost"] = odr["TREATMENTCOST"].ToString();
                ViewState["Totalappamnt"] = odr["TOTALAPPAMOUNT"].ToString();

                Txtdutydoctor.Value = odr["DUTYDOC_CHARGES"].ToString();
                Txtnursingcharges.Value = odr["NURSE_CHARGES"].ToString();
                txticucharge.Value = odr["ICU_CHARGES"].ToString();
                TxtSurgeonCharges.Value = odr["SURGEON_CHARGES"].ToString();
                TxtAsstSurgeon.Value = odr["ASSTSURGEON_CHARGES"].ToString();

                TxtAnesthesia.Value = odr["ANESTHESIA_CHARGES"].ToString();

                TxtImplantCharge.Value = odr["IMPLANT_CHARGES"].ToString();
                TxtConsumables.Value = odr["CONSUMABLES_CHARGES"].ToString();
                TxtDiet.Text = odr["DIET_CHARGES"].ToString();
                TxtBedsidecharges.Value = odr["BEDSIDE_CHARGES"].ToString();

                txtVehicleNo.Text = odr["VEHICLE_NO"].ToString();
                TxtInsuraceDet.Value = odr["INSURANCE_DETAILS"].ToString();

                string[] tpoanesthesia = odr["TYPEOFANESTHESIA"].ToString().Split('|');
                for (int i = 0; i < tpoanesthesia.Length; i++)
                {
                    foreach (ListItem item in CBLAnesthesiaType.Items)
                    {
                        if (item.Text.Equals(tpoanesthesia[i]))
                        {
                            item.Selected = true;
                            break;
                        }
                    }
                }

                string[] preillnessdueto = odr["PRESENTILLNESSDUETO"].ToString().Split('|');
                for (int i = 0; i < preillnessdueto.Length; i++)
                {
                    foreach (ListItem item in CBLIllnessReasons.Items)
                    {
                        if (item.Text.Equals(preillnessdueto[i]))
                        {
                            item.Selected = true;
                            break;
                        }
                    }
                }
                txtregno.Value = odr["PATIENTID"].ToString();
                Histid = Convert.ToString(ViewState["historyid"]);


                txtDepartment.Value = Convert.ToString(odr["DEPARTMENT"]);
                txtDesignation.Value = Convert.ToString(odr["DESIGNATION"]);
                txtBasicpay.Value = Convert.ToString(odr["BASICPAY"]);
                txtUID.Value = Convert.ToString(odr["UID_NUMBER"]);
                //hidKGId.Value = Convert.ToString(odr["KGID"]);


                if (txtScheme.Value.Contains("Jyothi Sanjeevini") || txtScheme.Value.Contains("Hutti Suvarna Arogya Yojane"))
                {
                    tblJSS.Visible = true;
                    ddlRoomType.Enabled = false;
                    Tr_Familyhead.Visible = true;
                    Txt_FamilyHeadDob.Value = odr["FAMILYHEAD_DOB"].ToString();
                    //ddlRoomType.ClearSelection();
                    //ddlRoomType.Items.FindByText(odr["Entitled_Facility"].ToString()).Selected = true;
                    //New field
                    Txt_FamilyHeadDob.Value = odr["FAMILYHEAD_DOB1"].ToString();
                    //LblTpaid_H.Text= "KGID No";
                }
                else if (txtScheme.Value.Contains("Vajpayee Arogyashree"))
                {
                    //ddlRoomType.ClearSelection();
                    //ddlRoomType.Items.FindByValue("0").Selected = true;
                    //ddlRoomType.Items.FindByValue("0").Enabled = false;
                }
                else if (txtScheme.Value.Contains("Rajiv Arogya Bhagya"))
                {
                    RAB_Fileds.Visible = true;
                    string[] roomtype1 = odr["ROOMTYPE"].ToString().Split('|');
                    //ddlRoomType.ClearSelection();
                    //ddlRoomType.Items.FindByText(roomtype1[0]).Selected = true;
                }
                else
                {

                    string[] roomtype1 = odr["ROOMTYPE"].ToString().Split('|');
                    //ddlRoomType.ClearSelection();
                    //ddlRoomType.Items.FindByText(roomtype1[0]).Selected = true;
                }

                reqtype = Convert.ToString(Request.QueryString["reqtype"]);
                string preauthstatus = odr["preauthstatus"].ToString();
                ViewState["PreauthStatus_new"] = preauthstatus;

                ViewState["approved_count"] = Convert.ToInt32(odr["approved_count"].ToString());

                ViewState["basicpackagerate"] = Convert.ToString(odr["basicpackagerate"]);
                ViewState["totalpackagerate"] = Convert.ToString(odr["totalpackagerate"]);
                ViewState["sastshareamount"] = Convert.ToString(odr["nhmshare"]);
                ViewState["beneficiaryshare"] = Convert.ToString(odr["beneficiaryshare"]);
                DataTable dts = new DataTable();
                PreAuthDAL pre = new PreAuthDAL();
                string pack = string.Empty;
                string pack1 = string.Empty;
                string pack2 = string.Empty;
                string pack3 = string.Empty;
                string pack4 = string.Empty;
                string pack5 = string.Empty;
                string pack6 = string.Empty;
                string pack7 = string.Empty;
                string pack8 = string.Empty;
                string pack9 = string.Empty;
                dts = pre.Historywisepackage(vrefno);
                if (dts != null)
                {
                    if (dts.Rows.Count > 0)
                    {
                        pack = dts.Rows[0]["package_pro"].ToString();
                        pack1 = dts.Rows[0]["package_proc2"].ToString();
                        pack2 = dts.Rows[0]["package_proc3"].ToString();
                        pack3 = dts.Rows[0]["package_proc4"].ToString();
                        pack4 = dts.Rows[0]["package_proc5"].ToString();
                        pack5 = dts.Rows[0]["package_proc6"].ToString();
                        pack6 = dts.Rows[0]["package_proc7"].ToString();
                        pack7 = dts.Rows[0]["package_proc8"].ToString();
                        pack8 = dts.Rows[0]["package_proc9"].ToString();
                        pack9 = dts.Rows[0]["package_proc10"].ToString();
                    }
                }
                if (preauthstatus.Equals("NEED MORE INFO") || preauthstatus.Contains("DENIED"))
                {
                    if (!string.IsNullOrEmpty(pack))
                    {
                        ddlPkgCategory1.Enabled = false;
                        TxtPackage.Enabled = false;
                        DdlPackageRate.Enabled = false;
                        //ddlPkgCategory2.Enabled = false;
                        //TxtPackage1.Enabled = false;
                        //DdlPackageRat1.Enabled = false;
                    }
                    else
                    {
                        ddlRoomType.Enabled = true;
                        DdlPackageRate.Enabled = true;
                        DDlTreatingDoctor.Enabled = true;
                    }

                    if (!string.IsNullOrEmpty(pack1))
                    {
                        ddlPkgCategory1.Enabled = false;
                        TxtPackage.Enabled = false;
                        DdlPackageRate.Enabled = false;

                        //ddlPkgCategory2.Enabled = false;
                        // TxtPackage1.Enabled = false;
                        // DdlPackageRat1.Enabled = false;
                    }
                    if (!string.IsNullOrEmpty(pack2))
                    {
                        ddlPkgCategory3.Enabled = false;
                        TxtPackage2.Enabled = false;
                        DdlPackageRat2.Enabled = false;
                    }
                    if (!string.IsNullOrEmpty(pack3))
                    {
                        ddlPkgCategory4.Enabled = false;
                        TxtPackage3.Enabled = false;
                        DdlPackageRat3.Enabled = false;
                    }
                    if (!string.IsNullOrEmpty(pack4))
                    {
                        ddlPkgCategory5.Enabled = false;
                        TxtPackage4.Enabled = false;
                        DdlPackageRat4.Enabled = false;
                    }
                    if (!string.IsNullOrEmpty(pack5))
                    {
                        ddlPkgCategory6.Enabled = false;
                        TxtPackage6.Enabled = false;
                        DdlPackageRat5.Enabled = false;
                    }
                    if (!string.IsNullOrEmpty(pack6))
                    {
                        ddlPkgCategory7.Enabled = false;
                        TxtPackage7.Enabled = false;
                        DdlPackageRat6.Enabled = false;
                    }
                    if (!string.IsNullOrEmpty(pack7))
                    {
                        ddlPkgCategory8.Enabled = false;
                        TxtPackage8.Enabled = false;
                        DdlPackageRat8.Enabled = false;
                    }
                    if (!string.IsNullOrEmpty(pack8))
                    {
                        ddlPkgCategory9.Enabled = false;
                        TxtPackage9.Enabled = false;
                        DdlPackageRat9.Enabled = false;
                    }
                    if (!string.IsNullOrEmpty(pack9))
                    {
                        ddlPkgCategory10.Enabled = false;
                        TxtPackage10.Enabled = false;
                        DdlPackageRat10.Enabled = false;
                    }
                }

                ViewState["treatmentCost1"] = txttcost.Value;

                if ((odr["PACKAGE_PRO"].ToString().Length > 3) && (odr["PACKAGE_RATE"].ToString().Length > 1))
                {
                    TxtPackage.Text = odr["PACKAGE_PRO"].ToString();

                    //DdlPackageRate.Items.Insert(0, "Select");
                    //DdlPackageRate.Items[0].Value = "Select";

                    DdlPackageRate.Items.Insert(0, odr["PACKAGE_RATE"].ToString());
                    DdlPackageRate.Items[0].Value = odr["PACKAGE_RATE"].ToString();
                    DdlPackageRate.Items[0].Selected = true;

                    TxtHidRebind.Value = odr["PACKAGE_RATE"].ToString();
                    TxtSelrate.Value = odr["PACKAGE_RATE"].ToString();
                    txtNoOfCyclePkg1.Text = (odr["NoofPackageCycle1"].ToString().Trim().Length == 0 ? "1" : odr["NoofPackageCycle1"].ToString());
                    txtNoOfCyclePkg1.Enabled = false;
                    //DDlTreatingDoctor.Enabled = false;

                    Dtpackage1 = new DataTable();
                    Dtpackage1 = ObjPreAuthBAL.GetReRequestPrePostOperativeCharges(vrefno, Histid, TxtPackage.Text.Trim());
                    if (Dtpackage1.Rows.Count > 0)
                    {
                        GV_Investigation1.DataSource = Dtpackage1;
                        GV_Investigation1.DataBind();
                    }

                    ddlPkgCategory1.ClearSelection();
                    if (odr["PKG_CATEGORY1"].ToString() != "")
                    {
                        if (ddlPkgCategory1.Items.FindByText(odr["PKG_CATEGORY1"].ToString()) != null)
                        {
                            fillcategory1(tpacode);
                            ddlPkgCategory1.Items.FindByText(odr["PKG_CATEGORY1"].ToString()).Selected = true;
                        }
                    }





                    previous_package = Convert.ToInt32(txtNoOfCyclePkg1.Text) * Convert.ToDouble(odr["PACKAGE_RATE"].ToString());
                    // LOG_ERROR log = new LOG_ERROR();
                    //log.log_error(Convert.ToString(Request.QueryString["refno"]).Trim()+ "~" + Convert.ToDouble(odr["PACKAGE_RATE"].ToString()));
                    UpdateRABFiledsEdit_add(0, odr["PKG_CATEGORY1"].ToString(), TxtPackage.Text, Convert.ToInt32(txtNoOfCyclePkg1.Text));
                    if (!string.IsNullOrEmpty(reqtype))
                    {
                        if (reqtype.Equals("rerequest") && (preauthstatus.Equals("APPROVED") || preauthstatus.Equals("ENHANCED")))
                        {
                            ddlPkgCategory1.Enabled = false;
                            TxtPackage.Enabled = false;
                            DdlPackageRate.Enabled = false;
                            ddlRoomType.Enabled = false;

                            txttcost.Value = "0";
                        }
                        else if (reqtype.Equals("rerequest") && preauthstatus.Equals("NEED MORE INFO"))
                        {
                            ddlPkgCategory1.Enabled = false;
                            TxtPackage.Enabled = false;
                            DdlPackageRate.Enabled = false;
                            DDlTreatingDoctor.Enabled = false;
                            txtregno.Disabled = true;
                            ddlDoctQualifiation.Disabled = true;
                            txtdphone.Disabled = true;
                        }
                    }
                }

                //if (Convert.ToInt32(ViewState["approved_count"]) > 1)
                //{
                //    Tr_pkg1.Visible = false;
                //    tr_pkg1_treatdoc.Visible = false;
                //    tr_pkg1_Qualification.Visible = false;
                //}

                if ((odr["PACKAGE_PROC2"].ToString().Length > 3) && (odr["PACKAGE_PROC2"].ToString().Length > 1))
                {
                    TxtPackage1.Text = odr["PACKAGE_PROC2"].ToString();
                    //DdlPackageRat1.Items.Insert(0, "Select");
                    //DdlPackageRat1.Items[0].Value = "Select";

                    DdlPackageRat1.Items.Insert(0, odr["PACKAGE_RATE2"].ToString());
                    DdlPackageRat1.Items[0].Value = odr["PACKAGE_RATE2"].ToString();
                    DdlPackageRat1.Items[0].Selected = true;
                    TxtHidRebind1.Value = odr["PACKAGE_RATE2"].ToString();
                    TxtSelrate1.Value = odr["PACKAGE_RATE2"].ToString();

                    txtNoOfCyclePkg2.Text = (odr["NoofPackageCycle2"].ToString().Trim().Length == 0 ? "1" : odr["NoofPackageCycle2"].ToString());
                    txtNoOfCyclePkg2.Enabled = false;
                    //DDlTreatingDoctor2.Enabled = false;

                    Dtpackage2 = new DataTable();
                    Dtpackage2 = ObjPreAuthBAL.GetReRequestPrePostOperativeCharges(vrefno, Histid, TxtPackage1.Text.Trim());
                    if (Dtpackage2.Rows.Count > 0)
                    {
                        GV_Investigation2.DataSource = Dtpackage2;
                        GV_Investigation2.DataBind();
                    }

                    ddlPkgCategory2.ClearSelection();
                    if (odr["PKG_CATEGORY2"].ToString() != "")
                    {
                        if (ddlPkgCategory2.Items.FindByText(odr["PKG_CATEGORY2"].ToString()) != null)
                        {
                            fillcategory2(tpacode);
                            ddlPkgCategory2.Items.FindByText(odr["PKG_CATEGORY2"].ToString()).Selected = true;
                        }
                    }

                    previous_package = previous_package + (Convert.ToInt32(txtNoOfCyclePkg2.Text) * Convert.ToDouble(odr["PACKAGE_RATE2"].ToString()));

                    UpdateRABFiledsEdit_add(0, odr["PKG_CATEGORY2"].ToString(), TxtPackage1.Text, Convert.ToInt32(txtNoOfCyclePkg2.Text));
                    if (!string.IsNullOrEmpty(reqtype))
                    {
                        if (reqtype.Equals("rerequest") && (preauthstatus.Equals("APPROVED") || preauthstatus.Equals("ENHANCED")))
                        {
                            ddlPkgCategory2.Enabled = false;
                            TxtPackage1.Enabled = false;
                            DdlPackageRat1.Enabled = false;

                        }
                        else if (reqtype.Equals("rerequest") && preauthstatus.Equals("NEED MORE INFO"))
                        {
                            ddlPkgCategory2.Enabled = false;
                            TxtPackage1.Enabled = false;
                            DdlPackageRat1.Enabled = false;
                            DDlTreatingDoctor2.Enabled = false;
                            txtregno2.Disabled = true;
                            ddlDoctQualifiation2.Disabled = true;
                            txtdphone2.Disabled = true;
                        }
                    }
                }
                if ((odr["PACKAGE_PROC3"].ToString().Length > 3) && (odr["PACKAGE_RATE3"].ToString().Length > 1))
                {
                    TxtPackage2.Text = odr["PACKAGE_PROC3"].ToString();
                    //DdlPackageRat2.Items.Insert(0, "Select");
                    //DdlPackageRat2.Items[0].Value = "Select";

                    DdlPackageRat2.Items.Insert(0, odr["PACKAGE_RATE3"].ToString());
                    DdlPackageRat2.Items[0].Value = odr["PACKAGE_RATE3"].ToString();
                    DdlPackageRat2.Items[0].Selected = true;
                    TxtHidRebind2.Value = odr["PACKAGE_RATE3"].ToString();
                    TxtSelrate2.Value = odr["PACKAGE_RATE3"].ToString();

                    txtNoOfCyclePkg3.Text = (odr["NoofPackageCycle3"].ToString().Trim().Length == 0 ? "1" : odr["NoofPackageCycle3"].ToString());
                    txtNoOfCyclePkg3.Enabled = false;
                    //DDlTreatingDoctor3.Enabled = false;

                    Dtpackage3 = new DataTable();
                    Dtpackage3 = ObjPreAuthBAL.GetReRequestPrePostOperativeCharges(vrefno, Histid, TxtPackage2.Text.Trim());
                    if (Dtpackage3.Rows.Count > 0)
                    {
                        GV_Investigation3.DataSource = Dtpackage3;
                        GV_Investigation3.DataBind();
                    }

                    ddlPkgCategory3.ClearSelection();
                    if (odr["PKG_CATEGORY3"].ToString() != "")
                    {
                        if (ddlPkgCategory3.Items.FindByText(odr["PKG_CATEGORY3"].ToString()) != null)
                        {
                            fillcategory3(tpacode);
                            ddlPkgCategory3.Items.FindByText(odr["PKG_CATEGORY3"].ToString()).Selected = true;
                        }
                    }

                    previous_package = previous_package + (Convert.ToInt32(txtNoOfCyclePkg3.Text) * Convert.ToDouble(odr["PACKAGE_RATE3"].ToString()));

                    UpdateRABFiledsEdit_add(0, odr["PKG_CATEGORY3"].ToString(), TxtPackage2.Text, Convert.ToInt32(txtNoOfCyclePkg3.Text));
                    if (!string.IsNullOrEmpty(reqtype))
                    {
                        if (reqtype.Equals("rerequest") && (preauthstatus.Equals("APPROVED") || preauthstatus.Equals("ENHANCED")))
                        {
                            ddlPkgCategory3.Enabled = false;
                            TxtPackage2.Enabled = false;
                            DdlPackageRat2.Enabled = false;

                        }
                        else if (reqtype.Equals("rerequest") && preauthstatus.Equals("NEED MORE INFO"))
                        {
                            ddlPkgCategory3.Enabled = false;
                            TxtPackage2.Enabled = false;
                            DdlPackageRat2.Enabled = false;
                            DDlTreatingDoctor3.Enabled = false;
                            txtregno3.Disabled = true;
                            ddlDoctQualifiation3.Disabled = true;
                            txtdphone3.Disabled = true;
                        }
                    }
                }
                if ((odr["PACKAGE_PROC4"].ToString().Length > 3) && (odr["PACKAGE_RATE4"].ToString().Length > 1))
                {
                    TxtPackage3.Text = odr["PACKAGE_PROC4"].ToString();
                    //DdlPackageRat3.Items.Insert(0, "Select");
                    //DdlPackageRat3.Items[0].Value = "Select";
                    //previous_package = previous_package + Convert.ToDouble(odr["PACKAGE_RATE4"].ToString());
                    DdlPackageRat3.Items.Insert(0, odr["PACKAGE_RATE4"].ToString());
                    DdlPackageRat3.Items[0].Value = odr["PACKAGE_RATE4"].ToString();
                    DdlPackageRat3.Items[0].Selected = true;
                    TxtHidRebind3.Value = odr["PACKAGE_RATE4"].ToString();
                    TxtSelrate3.Value = odr["PACKAGE_RATE4"].ToString();

                    txtNoOfCyclePkg4.Text = (odr["NoofPackageCycle4"].ToString().Trim().Length == 0 ? "1" : odr["NoofPackageCycle4"].ToString());
                    txtNoOfCyclePkg4.Enabled = false;
                    //DDlTreatingDoctor4.Enabled = false;

                    Dtpackage4 = new DataTable();
                    Dtpackage4 = ObjPreAuthBAL.GetReRequestPrePostOperativeCharges(vrefno, Histid, TxtPackage3.Text.Trim());
                    if (Dtpackage4.Rows.Count > 0)
                    {
                        GV_Investigation4.DataSource = Dtpackage4;
                        GV_Investigation4.DataBind();
                    }
                    ddlPkgCategory4.ClearSelection();
                    if (odr["PKG_CATEGORY4"].ToString() != "")
                    {
                        if (ddlPkgCategory4.Items.FindByText(odr["PKG_CATEGORY4"].ToString()) != null)
                        {
                            fillcategory4(tpacode);
                            ddlPkgCategory4.Items.FindByText(odr["PKG_CATEGORY4"].ToString()).Selected = true;
                        }
                    }

                    previous_package = previous_package + (Convert.ToInt32(txtNoOfCyclePkg4.Text) * Convert.ToDouble(odr["PACKAGE_RATE4"].ToString()));

                    UpdateRABFiledsEdit_add(0, odr["PKG_CATEGORY4"].ToString(), TxtPackage3.Text, Convert.ToInt32(txtNoOfCyclePkg4.Text));

                    if (!string.IsNullOrEmpty(reqtype))
                    {
                        if (reqtype.Equals("rerequest") && (preauthstatus.Equals("APPROVED") || preauthstatus.Equals("ENHANCED")))
                        {
                            ddlPkgCategory4.Enabled = false;
                            TxtPackage3.Enabled = false;
                            DdlPackageRat3.Enabled = false;

                        }
                        else if (reqtype.Equals("rerequest") && preauthstatus.Equals("NEED MORE INFO"))
                        {
                            ddlPkgCategory4.Enabled = false;
                            TxtPackage3.Enabled = false;
                            DdlPackageRat3.Enabled = false;
                            DDlTreatingDoctor4.Enabled = false;
                            txtregno4.Disabled = true;
                            ddlDoctQualifiation4.Disabled = true;
                            txtdphone4.Disabled = true;
                        }
                    }
                }
                if ((odr["PACKAGE_PROC5"].ToString().Length > 3) && (odr["PACKAGE_RATE5"].ToString().Length > 1))
                {
                    TxtPackage4.Text = odr["PACKAGE_PROC5"].ToString();
                    //DdlPackageRat4.Items.Insert(0, "Select");
                    //DdlPackageRat4.Items[0].Value = "Select";
                    //previous_package = previous_package + Convert.ToDouble(odr["PACKAGE_RATE5"].ToString());
                    DdlPackageRat4.Items.Insert(0, odr["PACKAGE_RATE5"].ToString());
                    DdlPackageRat4.Items[0].Value = odr["PACKAGE_RATE5"].ToString();
                    DdlPackageRat4.Items[0].Selected = true;
                    TxtHidRebind4.Value = odr["PACKAGE_RATE5"].ToString();
                    TxtSelrate4.Value = odr["PACKAGE_RATE5"].ToString();

                    txtNoOfCyclePkg5.Text = (odr["NoofPackageCycle5"].ToString().Trim().Length == 0 ? "1" : odr["NoofPackageCycle5"].ToString());
                    txtNoOfCyclePkg5.Enabled = false;
                    //DDlTreatingDoctor5.Enabled = false;

                    Dtpackage5 = new DataTable();
                    Dtpackage5 = ObjPreAuthBAL.GetReRequestPrePostOperativeCharges(vrefno, Histid, TxtPackage4.Text.Trim());
                    if (Dtpackage5.Rows.Count > 0)
                    {
                        GV_Investigation5.DataSource = Dtpackage5;
                        GV_Investigation5.DataBind();
                    }

                    ddlPkgCategory5.ClearSelection();
                    if (odr["PKG_CATEGORY5"].ToString() != "")
                    {
                        if (ddlPkgCategory5.Items.FindByText(odr["PKG_CATEGORY5"].ToString()) != null)
                        {
                            fillcategory5(tpacode);
                            ddlPkgCategory5.Items.FindByText(odr["PKG_CATEGORY5"].ToString()).Selected = true;
                        }
                    }

                    previous_package = previous_package + (Convert.ToInt32(txtNoOfCyclePkg5.Text) * Convert.ToDouble(odr["PACKAGE_RATE5"].ToString()));

                    UpdateRABFiledsEdit_add(0, odr["PKG_CATEGORY5"].ToString(), TxtPackage4.Text, Convert.ToInt32(txtNoOfCyclePkg5.Text));

                    if (!string.IsNullOrEmpty(reqtype))
                    {
                        if (reqtype.Equals("rerequest") && (preauthstatus.Equals("APPROVED") || preauthstatus.Equals("ENHANCED")))
                        {
                            ddlPkgCategory5.Enabled = false;
                            TxtPackage4.Enabled = false;
                            DdlPackageRat4.Enabled = false;
                        }
                        else if (reqtype.Equals("rerequest") && preauthstatus.Equals("NEED MORE INFO"))
                        {
                            ddlPkgCategory5.Enabled = false;
                            TxtPackage4.Enabled = false;
                            DdlPackageRat4.Enabled = false;
                            DDlTreatingDoctor5.Enabled = false;
                            txtregno5.Disabled = true;
                            ddlDoctQualifiation5.Disabled = true;
                            txtdphone5.Disabled = true;
                        }
                    }
                }
                if ((odr["PACKAGE_PROC6"].ToString().Length > 3) && (odr["PACKAGE_RATE6"].ToString().Length > 1))
                {
                    TxtPackage6.Text = odr["PACKAGE_PROC6"].ToString();
                    DdlPackageRat5.Items.Insert(0, odr["PACKAGE_RATE6"].ToString());
                    DdlPackageRat5.Items[0].Value = odr["PACKAGE_RATE6"].ToString();
                    DdlPackageRat5.Items[0].Selected = true;
                    TxtHidRebind6.Value = odr["PACKAGE_RATE6"].ToString();
                    TxtSelrate6.Value = odr["PACKAGE_RATE6"].ToString();

                    txtNoOfCyclePkg6.Text = (odr["NoofPackageCycle6"].ToString().Trim().Length == 0 ? "1" : odr["NoofPackageCycle6"].ToString());
                    txtNoOfCyclePkg6.Enabled = false;
                    //DDlTreatingDoctor5.Enabled = false;

                    Dtpackage6 = new DataTable();
                    Dtpackage6 = ObjPreAuthBAL.GetReRequestPrePostOperativeCharges(vrefno, Histid, TxtPackage6.Text.Trim());
                    if (Dtpackage6.Rows.Count > 0)
                    {
                        GV_Investigation6.DataSource = Dtpackage6;
                        GV_Investigation6.DataBind();
                    }

                    ddlPkgCategory6.ClearSelection();
                    if (odr["PKG_CATEGORY6"].ToString() != "")
                    {
                        if (ddlPkgCategory6.Items.FindByText(odr["PKG_CATEGORY6"].ToString()) != null)
                        {
                            fillcategory6(tpacode);
                            ddlPkgCategory6.Items.FindByText(odr["PKG_CATEGORY6"].ToString()).Selected = true;
                            if (hdn_isCovid.Value == "1")
                                ddlPkgCategory6.Enabled = false;
                        }
                    }

                    previous_package = previous_package + (Convert.ToInt32(txtNoOfCyclePkg6.Text) * Convert.ToDouble(odr["PACKAGE_RATE6"].ToString()));

                    UpdateRABFiledsEdit_add(0, odr["PKG_CATEGORY6"].ToString(), TxtPackage6.Text, Convert.ToInt32(txtNoOfCyclePkg6.Text));

                    if (!string.IsNullOrEmpty(reqtype))
                    {
                        if (reqtype.Equals("rerequest") && (preauthstatus.Equals("APPROVED") || preauthstatus.Equals("ENHANCED")))
                        {
                            ddlPkgCategory6.Enabled = false;
                            TxtPackage6.Enabled = false;
                            DdlPackageRat5.Enabled = false;

                        }
                        else if (reqtype.Equals("rerequest") && preauthstatus.Equals("NEED MORE INFO"))
                        {
                            ddlPkgCategory6.Enabled = false;
                            TxtPackage6.Enabled = false;
                            DdlPackageRat5.Enabled = false;
                            DDlTreatingDoctor6.Enabled = false;
                            txtregno6.Disabled = true;
                            ddlDoctQualifiation6.Disabled = true;
                            txtdphone6.Disabled = true;
                        }
                    }
                }
                if ((odr["PACKAGE_PROC7"].ToString().Length > 3) && (odr["PACKAGE_RATE7"].ToString().Length > 1))
                {
                    TxtPackage7.Text = odr["PACKAGE_PROC7"].ToString();
                    DdlPackageRat6.Items.Insert(0, odr["PACKAGE_RATE7"].ToString());
                    DdlPackageRat6.Items[0].Value = odr["PACKAGE_RATE7"].ToString();
                    DdlPackageRat6.Items[0].Selected = true;
                    TxtHidRebind7.Value = odr["PACKAGE_RATE7"].ToString();
                    TxtSelrate7.Value = odr["PACKAGE_RATE7"].ToString();

                    txtNoOfCyclePkg7.Text = (odr["NoofPackageCycle7"].ToString().Trim().Length == 0 ? "1" : odr["NoofPackageCycle7"].ToString());
                    txtNoOfCyclePkg7.Enabled = false;
                    //DDlTreatingDoctor5.Enabled = false;

                    Dtpackage7 = new DataTable();
                    Dtpackage7 = ObjPreAuthBAL.GetReRequestPrePostOperativeCharges(vrefno, Histid, TxtPackage7.Text.Trim());
                    if (Dtpackage7.Rows.Count > 0)
                    {
                        GV_Investigation7.DataSource = Dtpackage7;
                        GV_Investigation7.DataBind();
                    }

                    ddlPkgCategory7.ClearSelection();
                    if (odr["PKG_CATEGORY7"].ToString() != "")
                    {
                        if (ddlPkgCategory7.Items.FindByText(odr["PKG_CATEGORY7"].ToString()) != null)
                        {
                            fillcategory7(tpacode);
                            ddlPkgCategory7.Items.FindByText(odr["PKG_CATEGORY7"].ToString()).Selected = true;
                            if (hdn_isCovid.Value == "1")
                                ddlPkgCategory7.Enabled = false;
                        }
                    }

                    previous_package = previous_package + (Convert.ToInt32(txtNoOfCyclePkg7.Text) * Convert.ToDouble(odr["PACKAGE_RATE7"].ToString()));

                    UpdateRABFiledsEdit_add(0, odr["PKG_CATEGORY7"].ToString(), TxtPackage7.Text, Convert.ToInt32(txtNoOfCyclePkg7.Text));

                    if (!string.IsNullOrEmpty(reqtype))
                    {
                        if (reqtype.Equals("rerequest") && (preauthstatus.Equals("APPROVED") || preauthstatus.Equals("ENHANCED")))
                        {
                            ddlPkgCategory7.Enabled = false;
                            TxtPackage7.Enabled = false;
                            DdlPackageRat6.Enabled = false;

                        }
                        else if (reqtype.Equals("rerequest") && preauthstatus.Equals("NEED MORE INFO"))
                        {
                            ddlPkgCategory7.Enabled = false;
                            TxtPackage7.Enabled = false;
                            DdlPackageRat6.Enabled = false;
                            DDlTreatingDoctor7.Enabled = false;
                            txtregno7.Disabled = true;
                            ddlDoctQualifiation7.Disabled = true;
                            txtdphone7.Disabled = true;
                        }
                    }
                }
                if ((odr["PACKAGE_PROC8"].ToString().Length > 3) && (odr["PACKAGE_RATE8"].ToString().Length > 1))
                {
                    TxtPackage8.Text = odr["PACKAGE_PROC8"].ToString();
                    DdlPackageRat8.Items.Insert(0, odr["PACKAGE_RATE8"].ToString());
                    DdlPackageRat8.Items[0].Value = odr["PACKAGE_RATE8"].ToString();
                    DdlPackageRat8.Items[0].Selected = true;
                    TxtHidRebind8.Value = odr["PACKAGE_RATE8"].ToString();
                    TxtSelrate8.Value = odr["PACKAGE_RATE8"].ToString();

                    txtNoOfCyclePkg8.Text = (odr["NoofPackageCycle8"].ToString().Trim().Length == 0 ? "1" : odr["NoofPackageCycle8"].ToString());
                    txtNoOfCyclePkg8.Enabled = false;
                    //DDlTreatingDoctor5.Enabled = false;

                    Dtpackage8 = new DataTable();
                    Dtpackage8 = ObjPreAuthBAL.GetReRequestPrePostOperativeCharges(vrefno, Histid, TxtPackage8.Text.Trim());
                    if (Dtpackage8.Rows.Count > 0)
                    {
                        GV_Investigation8.DataSource = Dtpackage8;
                        GV_Investigation8.DataBind();
                    }

                    ddlPkgCategory8.ClearSelection();
                    if (odr["PKG_CATEGORY8"].ToString() != "")
                    {
                        if (ddlPkgCategory8.Items.FindByText(odr["PKG_CATEGORY8"].ToString()) != null)
                        {
                            fillcategory8(tpacode);
                            ddlPkgCategory8.Items.FindByText(odr["PKG_CATEGORY8"].ToString()).Selected = true;
                            if (hdn_isCovid.Value == "1")
                                ddlPkgCategory8.Enabled = false;
                        }
                    }

                    previous_package = previous_package + (Convert.ToInt32(txtNoOfCyclePkg8.Text) * Convert.ToDouble(odr["PACKAGE_RATE8"].ToString()));

                    UpdateRABFiledsEdit_add(0, odr["PKG_CATEGORY8"].ToString(), TxtPackage8.Text, Convert.ToInt32(txtNoOfCyclePkg8.Text));

                    if (!string.IsNullOrEmpty(reqtype))
                    {
                        if (reqtype.Equals("rerequest") && (preauthstatus.Equals("APPROVED") || preauthstatus.Equals("ENHANCED")))
                        {
                            ddlPkgCategory8.Enabled = false;
                            TxtPackage8.Enabled = false;
                            DdlPackageRat8.Enabled = false;

                        }
                        else if (reqtype.Equals("rerequest") && preauthstatus.Equals("NEED MORE INFO"))
                        {
                            ddlPkgCategory8.Enabled = false;
                            TxtPackage8.Enabled = false;
                            DdlPackageRat8.Enabled = false;
                            DDlTreatingDoctor8.Enabled = false;
                            txtregno8.Disabled = true;
                            ddlDoctQualifiation8.Disabled = true;
                            txtdphone8.Disabled = true;
                        }
                    }
                }
                if ((odr["PACKAGE_PROC9"].ToString().Length > 3) && (odr["PACKAGE_RATE9"].ToString().Length > 1))
                {
                    TxtPackage9.Text = odr["PACKAGE_PROC9"].ToString();
                    DdlPackageRat9.Items.Insert(0, odr["PACKAGE_RATE9"].ToString());
                    DdlPackageRat9.Items[0].Value = odr["PACKAGE_RATE9"].ToString();
                    DdlPackageRat9.Items[0].Selected = true;
                    TxtHidRebind9.Value = odr["PACKAGE_RATE9"].ToString();
                    TxtSelrate9.Value = odr["PACKAGE_RATE9"].ToString();

                    txtNoOfCyclePkg9.Text = (odr["NoofPackageCycle9"].ToString().Trim().Length == 0 ? "1" : odr["NoofPackageCycle9"].ToString());
                    txtNoOfCyclePkg9.Enabled = false;
                    //DDlTreatingDoctor5.Enabled = false;

                    Dtpackage9 = new DataTable();
                    Dtpackage9 = ObjPreAuthBAL.GetReRequestPrePostOperativeCharges(vrefno, Histid, TxtPackage9.Text.Trim());
                    if (Dtpackage9.Rows.Count > 0)
                    {
                        GV_Investigation9.DataSource = Dtpackage9;
                        GV_Investigation9.DataBind();
                    }

                    ddlPkgCategory9.ClearSelection();
                    if (odr["PKG_CATEGORY9"].ToString() != "")
                    {
                        if (ddlPkgCategory9.Items.FindByText(odr["PKG_CATEGORY9"].ToString()) != null)
                        {
                            fillcategory9(tpacode);
                            ddlPkgCategory9.Items.FindByText(odr["PKG_CATEGORY9"].ToString()).Selected = true;
                            if (hdn_isCovid.Value == "1")
                                ddlPkgCategory9.Enabled = false;
                        }
                    }

                    previous_package = previous_package + (Convert.ToInt32(txtNoOfCyclePkg9.Text) * Convert.ToDouble(odr["PACKAGE_RATE9"].ToString()));

                    UpdateRABFiledsEdit_add(0, odr["PKG_CATEGORY9"].ToString(), TxtPackage9.Text, Convert.ToInt32(txtNoOfCyclePkg9.Text));

                    if (!string.IsNullOrEmpty(reqtype))
                    {
                        if (reqtype.Equals("rerequest") && (preauthstatus.Equals("APPROVED") || preauthstatus.Equals("ENHANCED")))
                        {
                            ddlPkgCategory9.Enabled = false;
                            TxtPackage9.Enabled = false;
                            DdlPackageRat9.Enabled = false;

                        }
                        else if (reqtype.Equals("rerequest") && preauthstatus.Equals("NEED MORE INFO"))
                        {
                            ddlPkgCategory9.Enabled = false;
                            TxtPackage9.Enabled = false;
                            DdlPackageRat9.Enabled = false;
                            DDlTreatingDoctor9.Enabled = false;
                            txtregno9.Disabled = true;
                            ddlDoctQualifiation9.Disabled = true;
                            txtdphone9.Disabled = true;
                        }
                    }
                }
                if ((odr["PACKAGE_PROC10"].ToString().Length > 3) && (odr["PACKAGE_RATE10"].ToString().Length > 1))
                {
                    TxtPackage10.Text = odr["PACKAGE_PROC10"].ToString();
                    DdlPackageRat10.Items.Insert(0, odr["PACKAGE_RATE10"].ToString());
                    DdlPackageRat10.Items[0].Value = odr["PACKAGE_RATE10"].ToString();
                    DdlPackageRat10.Items[0].Selected = true;
                    TxtHidRebind10.Value = odr["PACKAGE_RATE10"].ToString();
                    TxtSelrate10.Value = odr["PACKAGE_RATE10"].ToString();

                    txtNoOfCyclePkg10.Text = (odr["NoofPackageCycle10"].ToString().Trim().Length == 0 ? "1" : odr["NoofPackageCycle10"].ToString());
                    txtNoOfCyclePkg10.Enabled = false;
                    //DDlTreatingDoctor5.Enabled = false;

                    Dtpackage10 = new DataTable();
                    Dtpackage10 = ObjPreAuthBAL.GetReRequestPrePostOperativeCharges(vrefno, Histid, TxtPackage10.Text.Trim());
                    if (Dtpackage10.Rows.Count > 0)
                    {
                        GV_Investigation10.DataSource = Dtpackage10;
                        GV_Investigation10.DataBind();
                    }

                    ddlPkgCategory10.ClearSelection();
                    if (odr["PKG_CATEGORY10"].ToString() != "")
                    {
                        if (ddlPkgCategory10.Items.FindByText(odr["PKG_CATEGORY10"].ToString()) != null)
                        {
                            fillcategory10(tpacode);
                            ddlPkgCategory10.Items.FindByText(odr["PKG_CATEGORY10"].ToString()).Selected = true;
                            if (hdn_isCovid.Value == "1")
                                ddlPkgCategory6.Enabled = false;
                        }
                    }

                    previous_package = previous_package + (Convert.ToInt32(txtNoOfCyclePkg10.Text) * Convert.ToDouble(odr["PACKAGE_RATE10"].ToString()));

                    UpdateRABFiledsEdit_add(0, odr["PKG_CATEGORY10"].ToString(), TxtPackage10.Text, Convert.ToInt32(txtNoOfCyclePkg10.Text));

                    if (!string.IsNullOrEmpty(reqtype))
                    {
                        if (reqtype.Equals("rerequest") && (preauthstatus.Equals("APPROVED") || preauthstatus.Equals("ENHANCED")))
                        {
                            ddlPkgCategory10.Enabled = false;
                            TxtPackage10.Enabled = false;
                            DdlPackageRat10.Enabled = false;

                        }
                        else if (reqtype.Equals("rerequest") && preauthstatus.Equals("NEED MORE INFO"))
                        {
                            ddlPkgCategory10.Enabled = false;
                            TxtPackage10.Enabled = false;
                            DdlPackageRat10.Enabled = false;
                            DDlTreatingDoctor10.Enabled = false;
                            txtregno10.Disabled = true;
                            ddlDoctQualifiation10.Disabled = true;
                            txtdphone10.Disabled = true;
                        }
                    }
                }
                ViewState["dblBasicPackageRate1"] = txtBasicPackagerate.Value;
                ViewState["dblSastShare1"] = txtSASTShare.Value;
                ViewState["dblTotalPackageRate1"] = txtTotalPackageRate.Value;
                ViewState["dblBeneficiaryShare1"] = txtBeneficiaryShare.Value;
                if (hidScheme.Value.ToString() == "119735")
                {
                    string covidrefno = Convert.ToString(odr["covid_ref_id"]);
                    string[] pkgCategoryArr = { ddlPkgCategory1.SelectedItem.Text, ddlPkgCategory2.SelectedItem.Text, ddlPkgCategory3.SelectedItem.Text, ddlPkgCategory4.SelectedItem.Text,
                ddlPkgCategory5.SelectedItem.Text, ddlPkgCategory6.SelectedItem.Text,ddlPkgCategory7.SelectedItem.Text,ddlPkgCategory8.SelectedItem.Text,
                ddlPkgCategory9.SelectedItem.Text, ddlPkgCategory10.SelectedItem.Text};
                    if (!string.IsNullOrEmpty(covidrefno))
                    {
                        ViewState["covid_ref_id"] = covidrefno;
                        divCovid.Visible = true;
                        txtCovidRefId.Text = Convert.ToString(odr["covid_ref_id"]);
                        txtCovidRefId.Enabled = false;
                    }
                    else if (Array.IndexOf(pkgCategoryArr, "COVID") > -1)
                    {
                        if (string.IsNullOrEmpty(txtCovidRefId.Text))
                        {
                            divCovid.Visible = true;
                            txtCovidRefId.Enabled = true;
                            UpdatePanel76.Update();
                        }
                    }
                }
                TxtImplantName.Text = odr["IMPLANTNAME"].ToString();


                TxtPrmNum.Text = odr["PREM_RECIEPTNO"].ToString();
                TxtEmpOccupation.Value = odr["EMP_OCCUPATION"].ToString();
                TxtPatOccupation.Value = odr["PATIENT_OCCUPATION"].ToString();
                TxtPhone.Value = odr["PATIENT_PHONE"].ToString();
                TxtMainMemIncome.Value = odr["EMP_ANNUALINCOME"].ToString();
                if (DdlMembCategory.Items.FindByText(odr["MEMBCATEGORY"].ToString()) != null)
                {
                    DdlMembCategory.Items.FindByText(odr["MEMBCATEGORY"].ToString()).Selected = true;
                }

                TxtEmployerVillage.Text = odr["EMPLOYER_VILLAGE"].ToString();
                TxtEmployerTaluk.Text = odr["EMPLOYER_TALUK"].ToString();
                TxtEmployerDistrict.Text = odr["EMPLOYER_DISTRICT"].ToString();
                txtCardIssueDate.Value = odr["TOKEN_VAL"].ToString();

                if (RBMLC.Items.FindByText(odr["MLC_NONMLC"].ToString()) != null)
                {
                    RBMLC.ClearSelection();
                    RBMLC.Items.FindByText(odr["MLC_NONMLC"].ToString()).Selected = true;
                }

                // RadioButtonList1.Visible = false;


                string strSpec = string.Empty;
                if (TxtPackage1.Text != "")
                {
                    strSpec = ddlPkgCategory2.SelectedItem.Value;
                    fillTreatingDoctorAll("2", strSpec);
                    //DDlTreatingDoctor2.Enabled = false;
                }
                if (TxtPackage2.Text != "")
                {
                    strSpec = ddlPkgCategory3.SelectedItem.Value;
                    fillTreatingDoctorAll("3", strSpec);
                    //DDlTreatingDoctor3.Enabled = false;
                }
                if (TxtPackage3.Text != "")
                {
                    strSpec = ddlPkgCategory4.SelectedItem.Value;
                    fillTreatingDoctorAll("4", strSpec);
                    //DDlTreatingDoctor4.Enabled = false;
                }
                if (TxtPackage4.Text != "")
                {
                    strSpec = ddlPkgCategory5.SelectedItem.Value;
                    fillTreatingDoctorAll("5", strSpec);
                    //DDlTreatingDoctor5.Enabled = false;
                }
                if (TxtPackage6.Text != "")
                {
                    strSpec = ddlPkgCategory6.SelectedItem.Value;
                    fillTreatingDoctorAll("6", strSpec);
                }
                if (TxtPackage7.Text != "")
                {
                    strSpec = ddlPkgCategory7.SelectedItem.Value;
                    fillTreatingDoctorAll("7", strSpec);
                }
                if (TxtPackage8.Text != "")
                {
                    strSpec = ddlPkgCategory8.SelectedItem.Value;
                    fillTreatingDoctorAll("8", strSpec);
                }
                if (TxtPackage9.Text != "")
                {
                    strSpec = ddlPkgCategory9.SelectedItem.Value;
                    fillTreatingDoctorAll("9", strSpec);
                }
                if (TxtPackage10.Text != "")
                {
                    strSpec = ddlPkgCategory10.SelectedItem.Value;
                    fillTreatingDoctorAll("10", strSpec);
                }
                FillExtraTreat(vrefno, Histid);
                // END

                ViewState["PreauthStatus_new"] = preauthstatus;
                string tparesponse = odr["tparesponse"].ToString();
                objHelperBAL = new HelperBAL();
                ListItem[] hospstatus = objHelperBAL.GetHospitalStatus();
                if ((preauthstatus == "APPROVED") || (preauthstatus == "ENHANCED") || (preauthstatus == "ENHANCE") || (preauthstatus == "RECOMMENDED") || (preauthstatus == "ACKNOWLEDGED") || (preauthstatus == "NO COMMENT"))
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if (item.Value.Equals("4"))
                        {
                            //  LblReqType.Text = item.Text;
                            RadioButtonList1.Items.Add(item.Text);
                            break;
                        }
                    }
                }
                else if (((preauthstatus == "DENIED") && (tparesponse.Length > 3)) || (preauthstatus == "RECONSIDER") || (preauthstatus == "NOT ENTITLED") || (preauthstatus == "ENHANCE-DENIED"))
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if (item.Value.Equals("5"))
                        {
                            RadioButtonList1.Items.Add(item.Text);
                            break;
                        }
                    }
                }
                else if (((preauthstatus == "NEED MORE INFO") && (tparesponse.Length > 3)) || ((preauthstatus == "INFO SUBMITTED") && (tparesponse.Length < 3)))
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if (item.Value.Equals("3"))
                        {
                            RadioButtonList1.Items.Add(item.Text);
                            break;
                        }
                    }
                }
                else if (preauthstatus == "SUBMITTED")
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if ((item.Value.Equals("1")) || (item.Value.Equals("2")))
                        {
                            RadioButtonList1.Items.Add(item.Text);
                            RadioButtonList1.Visible = true;
                            break;
                        }
                    }

                }
                else if (preauthstatus == "EMERGENCY")
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if (item.Value.Equals("2"))
                        {
                            RadioButtonList1.Items.Add(item.Text);
                            break;
                        }
                    }
                }
                else if (preauthstatus == "REFERRAL")
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if ((item.Value.Equals("2")) || (item.Value.Equals("6")))
                        {
                            RadioButtonList1.Items.Add(item.Text);
                            break;
                        }
                    }
                }
                else if ((preauthstatus == "CASHLESS REQUEST") || (preauthstatus == "ACCEPTED") || ((preauthstatus == "NEED MORE INFO") && (tparesponse.Length < 3)) || ((preauthstatus == "INFO SUBMITTED") && (tparesponse.Length > 3)))
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if ((item.Value.Equals("7")) || (item.Value.Equals("8")) || (item.Value.Equals("9")))
                        {
                            RadioButtonList1.Items.Add(item.Text);
                            break;
                        }
                    }
                }
                else if ((preauthstatus == "CANCELLED") || (preauthstatus == "DENIED"))
                {
                    BtnSubmit.Visible = false;
                }
                else if (preauthstatus == "EMERGENCY APPROVED")
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if ((item.Value.Equals("1")))
                        {
                            RadioButtonList1.Items.Add(item.Text);
                            RadioButtonList1.Visible = true;
                            //break;
                        }
                        if (item.Value.Equals("2"))
                        {
                            RadioButtonList1.Items.Add(item.Text);
                            RadioButtonList1.Visible = true;
                            break;
                        }
                    }
                }
                //if (preauthstatus == "NEED MORE INFO")
                {
                    RadioButtonList1.Enabled = false;
                }
                FileUpload[] FileControlsArr = { File1, File2, File3, File4, File5, File6, File7, File8, File9, File10, File11, File12, File13, File14, File15, File16, File17, File18, File19, File20 };
                TextBox[] FileRemarksArr = { txtremark1, txtremark2, txtremark3, txtremark4, txtremark5, txtremark6, txtremark7, txtremark8, txtremark9, txtremark10, txtremark11, txtremark12, txtremark13, txtremark14, txtremark15, txtremark16, txtremark17, txtremark18, txtremark19, txtremark20 };

                for (int i = 0; i < 20; i++)
                {
                    if (odr[FileControlsArr[i].ID].ToString().Length > 3)
                    {
                        FileControlsArr[i].Enabled = false;
                        FileRemarksArr[i].Enabled = false;
                    }
                }

                if (odr["FILE1"].ToString().Length > 3)
                {
                    File1.Enabled = false;
                    txtremark1.Text = odr["REMARKS1"].ToString();
                    lbFile1.Visible = true;
                    lbFile1.Text = odr["FILE1"].ToString();
                }
                if (odr["FILE2"].ToString().Length > 3)
                {
                    File2.Enabled = false;
                    txtremark2.Text = odr["REMARKS2"].ToString();
                    lbFile2.Visible = true;
                    lbFile2.Text = odr["FILE2"].ToString();
                }
                if (odr["FILE3"].ToString().Length > 3)
                {
                    File3.Enabled = false;
                    txtremark3.Text = odr["REMARKS3"].ToString();
                    lbFile3.Visible = true;
                    lbFile3.Text = odr["FILE3"].ToString();
                }
                if (odr["FILE4"].ToString().Length > 3)
                {
                    File4.Enabled = false;
                    txtremark4.Text = odr["REMARKS3"].ToString();
                    lbFile4.Visible = true;
                    lbFile4.Text = odr["FILE4"].ToString();
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            if (MembDt != null)
            {
                MembDt.Dispose();
            }
            objHelperBAL = null;
        }
    }

    private void CustomizeLabelHeader(string TPACodeY)
    {
        objHelperBAL = new HelperBAL();
        try
        {
            if (objHelperBAL.GetYeshswiniTPACode(TPACodeY))
            {
                LblEmployer.Text = "Cooperative Society Name<sup>*</sup>";

                LblTokenVal.Text = "Membership Date [dd/MM/yyyy]";
                LblFamilyType.Text = "Poverty Line<sup>*</sup>";
                TBWEACECorporate.WatermarkText = "Enter Cooperative Society Name";
                LblPackageH1.Text = "Treatment/Procedure Code & Package 1<sup>*</sup>";
                LblTpaid_H.Text = "Family Card No./Membership ID#<sup>*</sup>";
                TxtHisMandatory.Value = "Y";
                LblEmployee.Text = "Main Member Name<sup>*</sup>";
                LblRoomCharge_H.Text = "Room Charges/Day";
                LblMembCast.Text = "Member Caste/Category<sup>*</sup>";
                LblOccupation.Text = "Main Member Occupation<sup>*</sup>";
                LblRelation.Text = "Relation with Primary Insured/Main Member<sup>*</sup>";
                LblPrmNum.Text = "Premium paid receipt number<sup>*</sup>";
                LblVillageH.Text = "Patient Village<sup>*</sup>";
                LblCity.Text = "Patient City/Taluk<sup>*</sup>";
                LblPatDistrict.Text = "Patient District<sup>*</sup>";
                LblAddress.Text = "Address<sup>*</sup>";
                LblEmployerVillage.Text = "Cooperative Society Village<sup>*</sup>";
                LblEmployerTaluk.Text = "Cooperative Society Taluk<sup>*</sup>";
                LblEmployerDistrict.Text = "Cooperative Society District<sup>*</sup>";
                LblDocRegNo.Text = "Doctor Registration No.<sup>*</sup>";
                TR_PolicyProduct.Visible = false;
                TR_Country.Visible = false;
                LblTpaid_H1.Visible = false;
                txttpaid.Visible = false;
                LblIcd_H.Visible = false;
                LblIcd_H1.Visible = false;
                TxtICD1.Visible = false;
                TxtCPT1.Visible = false;
                TxtCPT2.Visible = false;
                TxtCPT3.Visible = false;
                TxtCPT4.Visible = false;
                TxtCPT5.Visible = false;
                Tr_Occupation.Visible = true;
                LblPrmNum.Visible = true;
                TxtPrmNum.Visible = true;
                TR_AnnualIncome.Visible = true;
                TR_EmployerVillage.Visible = true;
                LblEmployerTaluk.Visible = true;
                TxtEmployerTaluk.Visible = true;
                LblEmployerDistrict.Visible = true;
                TxtEmployerDistrict.Visible = true;
                TR_RelevantClinical.Visible = false;
                TR_PEDComplication.Visible = false;
                TR_Causes.Visible = false;
                TR_Diff1.Visible = false;
                TR_Diff2.Visible = false;
                TR_ClinicalFindings.Visible = false;
                TR_PEDTable.Visible = false;
                //  DdlInsComp.Enabled = false;
                TR_TypeOfAnesthesia.Visible = false;

                if (DDLtpaZone.Items.FindByText("BANGALORE") != null)
                {
                    DDLtpaZone.ClearSelection();
                    DDLtpaZone.Items.FindByText("BANGALORE").Selected = true;
                    //DDLtpaZone.Enabled = false;
                }
            }
        }
        finally
        {
            objHelperBAL = null;
        }

    }

    private bool FinalDraftValidation()
    {
        long num;
        bool isValidated = true;

        if (txttpaid.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Adhar Card No !!";
            isValidated = false;
        }

        if (DDlage.SelectedValue == "03" || DDlage.SelectedValue == "02")
        {
            string dob = txtDateOfBirth.Value.Substring(6, 4);
            string currentYear = DateTime.Now.Year.ToString();
            string previousyear = (DateTime.Now.Year - 1).ToString();
            if (dob == currentYear || dob == previousyear)
            {

            }
            else
            {
                MessageLBL.Text = "Please Check Patient Date of Birth !!";
                isValidated = false;
            }

        }

        if (txtpname.Value.Trim().Length < 3)
        {

            MessageLBL.Text = "Please Enter Patient Name !!";
            isValidated = false;

        }




        else if (txtDateOfBirth.Value.Trim().Length < 10 && txtage.Value.Trim().Length < 1)
        {
            MessageLBL.Text = "Please Enter Date Of Birth(DD/MM/YYYY) or Age(in num)!!";
            isValidated = false;
        }
        else if (txtage.Value.Trim().Length > 0 && !Int64.TryParse(txtage.Value.Trim(), out num))
        {
            MessageLBL.Text = "Please Enter Age In Number !!";
            isValidated = false;
        }
        else if (DdlProvider.SelectedIndex < 1)
        {
            MessageLBL.Text = "Please Select Tpa/Payer !!";
            isValidated = false;
        }
        //else if (DDLtpaZone.SelectedIndex < 1)
        //{
        //    MessageLBL.Text = "Please Select Payer Zone !!";
        //    isValidated = false;
        //}
        //added on 23-04-2024
        else if (!IsValidRationNumber(txtmobile.Value))
        {
            MessageLBL.Text = "Please Enter Valid MObile No !!";
            isValidated = false;
        }
        else if (txtmobile.Value.StartsWith("0") || txtmobile.Value.StartsWith("1") || txtmobile.Value.StartsWith("2") || txtmobile.Value.StartsWith("3") || txtmobile.Value.StartsWith("4"))
        {
            MessageLBL.Text = "Please Enter Valid MObile No !!";
            isValidated = false;
        }
        else if (!IsValidRationNumber(txttpaid.Value))
        {
            MessageLBL.Text = "Please Enter Valid Aadhaar No !!";
            isValidated = false;
        }
        else if (ddlReferrer.SelectedValue.ToString() != "100147")
        {
            MessageLBL.Text = "Please Select Refereal Type !!";
            isValidated = false;
        }

        //else if (!IsValidRationNumber(txtpolno.Value))
        //{
        //    MessageLBL.Text = "Please Enter Valid FamilyCardNo !!";
        //    isValidated = false;
        //}
        else if (!IsValidNumber(PostalCodeTB.Text))
        {
            MessageLBL.Text = "Please Enter Valid PinCode !!";
            isValidated = false;
        }
        //ended
        else if (ddlDistrict.SelectedItem.Text == "Select District")
        {
            MessageLBL.Text = "Please Select District !!";
            isValidated = false;
        }
        else if (ddlTaluk.SelectedIndex < 1)
        {
            MessageLBL.Text = "Please Select Taluk !!";
            isValidated = false;
        }
        else if (DdlFamilyType.SelectedIndex < 1)
        {
            MessageLBL.Text = "Please Select Family Type !!";
            isValidated = false;
        }
        else if (DdlFamilyCardType.SelectedIndex < 1)
        {
            MessageLBL.Text = "Please Select Family Card Type !!";
            isValidated = false;
        }


        else if (txtmobile.Value.Trim().Length < 10)
        {
            MessageLBL.Text = "Please Enter moblie No(10 digit)!!";
            isValidated = false;
        }
        else if (!Int64.TryParse(txtmobile.Value.Trim(), out num))
        {
            MessageLBL.Text = "Please Enter Mobile No. in Numbers !!";
            isValidated = false;
        }

        //else if (txtPatientIPNo.Value.Trim().Length < 3)
        //{
        //    MessageLBL.Text = "Please Enter Patient IP No !!";
        //    isValidated = false;
        //}
        else if (txtaddr.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Address !!";
            isValidated = false;
        }
        else if (PostalCodeTB.Text.Trim().Length < 6)
        {
            MessageLBL.Text = "Please Enter Postal Code(6 digit)!!";
            isValidated = false;
        }
        else if (!Int64.TryParse(PostalCodeTB.Text.Trim(), out num))
        {
            MessageLBL.Text = "Please Enter Postal Code in Numbers !!";
            isValidated = false;
        }
        else if (ddlMaritalStatus.SelectedIndex < 1)
        {
            MessageLBL.Text = "Please Select Marital Status !!";
            isValidated = false;
        }
        else if (DdlMembCategory.SelectedIndex < 1 || DdlMembCategory.SelectedValue.Equals("") || DdlMembCategory.SelectedValue.Equals("0"))
        {
            MessageLBL.Text = "Please Select Member Caste/Category !!";
            isValidated = false;
        }
        //else if ((ViewState["AADHAARIMG"] == null) || (!FilePatientPhoto.HasFile))
        //{
        //    if (ImgPhoto.Src.ToString().Length < 5)
        //    {
        //        MessageLBL.Text = "Please Upload Scanned Photo !!";
        //        isValidated = false;
        //    }
        //}
        return isValidated;
    }
    private bool IsValidNumber(string input)
    {
        if (string.IsNullOrEmpty(input)) return false;

        int count = 1;
        char lastChar = input[0];

        for (int i = 1; i < input.Length; i++)
        {
            if (input[i] == lastChar && char.IsDigit(input[i]))
            {
                count++;
                if (count > 4)
                    return false;
            }
            else
            {
                lastChar = input[i];
                count = 1;
            }
        }

        return true;
    }
    private bool IsValidRationNumber(string input)
    {
        if (string.IsNullOrEmpty(input)) return false;

        int count = 1;
        char lastChar = input[0];

        for (int i = 1; i < input.Length; i++)
        {
            if (input[i] == lastChar && char.IsDigit(input[i]))
            {
                count++;
                if (count > 7)
                    return false;
            }
            else
            {
                lastChar = input[i];
                count = 1;
            }
        }

        return true;
    }
    private bool FinalValidation()
    {
        long result;
        long result10;
        long maxDuration;
        bool isempid = false;
        objHelperDateUI = new HelperDateUI();
        DateTime resultDtF, resultDtT;
        DateTime resultT, resultA;
        string format;
        double hours;
        TimeSpan diff;
        //added on 17-05-2022

        if (hdnDRaft.Value.Equals("0"))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please save Benefiaciary details  !');", true);
            return false;
        }
        if (reqtype != "rerequest")
        {
            if (ddlbodyparts.SelectedIndex < 1 && Request.QueryString["reqtype"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select Body Parts!');", true);
                return false;
            }
        }
        int filenos = 0;
        if (Request.QueryString["reqtype"] == null)
        {
            if (File1.HasFile)
            {
                filenos++;


            }
            if (File2.HasFile)
            {
                filenos++;

            }
            if (!string.IsNullOrEmpty(lbFile1.Text))
            {
                filenos++;
            }
            if (filenos <= 1)
            {
                MessageLBL.Text = "Please Upload Mandatory Documents !!";
                return false;

            }
        }

        if (rbtnTreatementType.Text == "S")
        {
            if (txtExpectedDateSurgery.Value == "")
            {
                MessageLBL.Text = "Expected Date of Surgery  is mandatory if Treatment type is Surgical Management  !!";
                return false;
            }

        }

        //added on 23 / 12 / 2022
        string package4a = TxtPackage.Text;
        if (package4a.StartsWith("4A") && Convert.ToInt16(txtNoOfCyclePkg1.Text) > 10 && (Request.QueryString["reqtype"] == null))
        {
            //if (Convert.ToInt16(txtNoOfCyclePkg1.Text) > 10)
            //{
            MessageLBL.Text = " No of Cycle for 4A procedure cannot exceed 10 !!";
            txtNoOfCyclePkg1.Text = "";
            txtNoOfCyclePkg1.Enabled = true;
            fillcategory1(ViewState["TPACODE"].ToString());
            TxtPackage.Text = "";
            DdlPackageRate.ClearSelection();
            return false;
            // }
        }

        //added on 13 / 09 / 2024
        string package1 = TxtPackage.Text;
        //if (package1.StartsWith("2B") && Convert.ToInt16(txtNoOfCyclePkg1.Text) > 7 && (Request.QueryString["reqtype"] == null) && (ViewState["Ownership"].ToString().Equals("Government")|| ViewState["Ownership"].ToString().Equals("Government")))
        if (package1.StartsWith("2A") && Convert.ToInt16(txtNoOfCyclePkg1.Text) > 7 && (Request.QueryString["reqtype"] == null))
        {
            MessageLBL.Text = " No of Cycle for 2A procedure cannot exceed 7 !!";
            txtNoOfCyclePkg1.Text = "";
            txtNoOfCyclePkg1.Enabled = true;
            fillcategory1(ViewState["TPACODE"].ToString());
            TxtPackage.Text = "";
            DdlPackageRate.ClearSelection();
            return false;
        }
        string package2 = TxtPackage2.Text;
        // if (package2.StartsWith("2B") && Convert.ToInt16(txtNoOfCyclePkg1.Text) > 7 && (Request.QueryString["reqtype"] == null) && (ViewState["Ownership"].ToString().Equals("Government") || ViewState["Ownership"].ToString().Equals("Government")))
        if (package2.StartsWith("2A") && Convert.ToInt16(txtNoOfCyclePkg1.Text) > 7 && (Request.QueryString["reqtype"] == null))
        {
            MessageLBL.Text = " No of Cycle for 2A procedure cannot exceed 7 !!";
            txtNoOfCyclePkg2.Text = "";
            txtNoOfCyclePkg2.Enabled = true;
            fillcategory2(ViewState["TPACODE"].ToString());
            TxtPackage1.Text = "";
            DdlPackageRat1.ClearSelection();
            return false;
        }
        string package3 = TxtPackage3.Text;
        // if (package3.StartsWith("2B") && Convert.ToInt16(txtNoOfCyclePkg1.Text) > 7 && (Request.QueryString["reqtype"] == null) && (ViewState["Ownership"].ToString().Equals("Government") || ViewState["Ownership"].ToString().Equals("Government")))
        if (package3.StartsWith("2A") && Convert.ToInt16(txtNoOfCyclePkg1.Text) > 7 && (Request.QueryString["reqtype"] == null))
        {
            MessageLBL.Text = " No of Cycle for 2A procedure cannot exceed 7 !!";
            txtNoOfCyclePkg3.Text = "";
            txtNoOfCyclePkg3.Enabled = true;
            fillcategory3(ViewState["TPACODE"].ToString());
            TxtPackage2.Text = "";
            DdlPackageRat2.ClearSelection();
            return false;
        }
        //ended

        if (ddlPkgCategory1.SelectedItem.Text == "ACCIDENT VICTIMS")
        {
            if (txtFromDate.Value != "")
            {
                DateTime test1 = objHelperDateUI.IndiaToUS(txtFromDate.Value);
                int hr = Convert.ToInt16(ddlhour.SelectedValue);
                int mnt = Convert.ToInt16(TxtMin.Text.Trim());
                string meridian = ddlampm.SelectedItem.Text;
                DateTime fromtime = objHelperDateUI.TimeToUS(hr, mnt, meridian);
                DateTime now = DateTime.Now;
                CultureInfo provider = CultureInfo.InvariantCulture;
                provider = new CultureInfo("fr-FR");
                string addate = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
                try
                {
                    DateTime admissiondt = Convert.ToDateTime(addate);
                    addate = admissiondt.ToString();
                    format = "dd-MM-yyyy HH:mm:ss";
                    resultA = DateTime.ParseExact(addate, format, provider);
                    diff = now - resultA;
                    hours = diff.TotalHours;
                }
                catch (Exception ex)
                {
                    string[] sDate = addate.Split('/');
                    addate = sDate[1] + '/' + sDate[0] + '/' + sDate[2];
                    resultA = Convert.ToDateTime(addate);
                    DateTime admissiondt = Convert.ToDateTime(addate);
                    diff = now - admissiondt;
                    hours = diff.TotalHours;

                }
                if ((Request.QueryString["refno"] != null) && (Request.QueryString["reqtype"] != null))
                {
                    if (hours > 48)
                    {
                        MessageLBL.Text = "Enhancement cannot be done after  48 Hours !!";
                        return false;
                    }

                }
                if (hours > 48)
                {
                    MessageLBL.Text = "Admission Date cannot Exceed 48 Hours !!";
                    return false;
                }
            }
        }// ended 
        if (txtpname.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Patient Name !!";
            return false;
        }
        else if (txtage.Value.Trim().Length < 1)
        {
            MessageLBL.Text = "Please Enter Age !!";
            return false;
        }
        //else if (DDLtpaZone.SelectedIndex < 1)
        //{
        //    MessageLBL.Text = "Please Select TPA Zone !!";
        //    return false;
        //}
        else if (txtailment.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Admission Ailment !!";
            return false;
        }
        else if (txtpdiagnosis1.Text.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Diagnosis !!";
            return false;
        }
        else if (hidIsPenalty1.Value.Equals("1") || hidIsPenalty2.Value.Equals("1") || hidIsPenalty3.Value.Equals("1") || hidIsPenalty4.Value.Equals("1") || hidIsPenalty5.Value.Equals("1"))
        {
            if (RadioButtonList1.SelectedItem.Text.Equals("SUBMITTED"))
            {
                if (txtExpectedDateSurgery.Value.Length < 10)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Expected Date of Surgery /Treatment Date !!');", true);
                    return false;
                }
            }
        }
        else if (txtFromDate.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Admission Date !!";
            return false;
        }
        //else if (txtprothers.Value.Trim().Length == 0)
        //{
        //    MessageLBL.Text = "Please Enter Investigations Charges, If any Rs. !!";
        //    return false;
        //}
        //else if (!Int64.TryParse(txtprothers.Value.Trim(), out result10))
        //{
        //    MessageLBL.Text = "Please Enter Valid Investigations Charges, If any Rs. !!";
        //    return false;
        //}
        else if (txtToDate.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Discharge Date !!";
            return false;
        }

        //DateTime.ParseExact(policy_startdateval, "dd/MM/yyyy", null);
        //else if (rbtnTreatementType.SelectedValue.Equals("M") && txtmedical.Value.Trim().Length < 3)
        //{
        //    //if (txtmedical.Value.Trim().Length < 3)
        //    //{
        //    MessageLBL.Text = "Please Enter Medical Management !!";
        //    txtmedical.Focus();
        //    return false;
        //    //}
        //}
        else if (rbtnTreatementType.SelectedValue.Equals("S") && txtsmanage.Value.Trim().Length < 3)
        {
            //if (txtsmanage.Value.Trim().Length < 3)
            //{
            MessageLBL.Text = "Please Enter Surgical Management !!";
            txtsmanage.Focus();
            return false;
            //}
        }

        //else if (TxtRoomType.Value.Trim().Length < 1)
        //{
        //    MessageLBL.Text = "Please Enter Room Type !!";
        //    return false;
        //}
        else if (ddlRoomType.SelectedItem.Value == "0")
        {
            MessageLBL.Text = "Please Enter Room Type !!";
            return false;
        }

        else if (txtdurstay.Value.Trim().Length > 0)
        {
            long icuDuratn, RoomDuration;
            if (txtICUStay.Value.Length > 0)
            {
                icuDuratn = Convert.ToInt64(txtICUStay.Value);
            }
            else
            {
                icuDuratn = 0;
            }
            if (txtRoomStay.Value.Length > 0)
            {
                RoomDuration = Convert.ToInt64(txtRoomStay.Value);
            }
            else
            {
                RoomDuration = 0;
            }
            if (icuDuratn >= RoomDuration)
            {
                maxDuration = icuDuratn;
            }
            else
            {
                maxDuration = RoomDuration;
            }
            if (maxDuration > Convert.ToInt64(txtdurstay.Value))
            {
                MessageLBL.Text = "Total Duration of Stay should be Greater than or Equal to Duration of stay in ICU or Room !! !!";
                return false;
            }
        }
        //else if (TxtDocName.Text.Trim().Length < 3)
        else if (DDlTreatingDoctor.SelectedIndex < 1)
        {
            MessageLBL.Text = "Please Enter Doctor Name !!";
            return false;
        }
        else if ((ddlPkgCategory1.SelectedValue == "Select Category") && (TxtPackage.Text.Trim().Length == 0))
        {
            MessageLBL.Text = "Please enter Package and Rate !!";
            return false;
        }
        //else if ((ddlPkgCategory2.SelectedValue != "Select Category") && (TxtPackage1.Text.Trim().Length != 0))
        //{
        //    MessageLBL.Text = "Please enter Package and Rate1 !!";
        //    return false;
        //}
        else if (txttcost.Value.Trim().Length < 3)
        {
            if (RadioButtonList1.SelectedItem.Text.Trim() != "CANCEL") //Added by Karthick on 11/03/2020 - canel with need more info
            {
                MessageLBL.Text = "Please Enter Treatment Cost !!";
                return false;
            }
        }
        else if (!Int64.TryParse(txttcost.Value.Trim(), out result))
        {
            MessageLBL.Text = "Please Enter Treatment Cost in Numbers !!";
            return false;
        }
        else if (txtFromDate.Value.Length > 5 && txtToDate.Value.Length > 5)
        {
            DateTime fromDate = objHelperDateUI.IndiaToUS(txtFromDate.Value);
            DateTime toDate = objHelperDateUI.IndiaToUS(txtToDate.Value);
            DateTime todays = DateTime.Now.Date;
            int comparedates;
            comparedates = DateTime.Compare(fromDate, toDate);
            if (fromDate.CompareTo((DateTime.Now.AddMonths(1))) == 1)
            {
                MessageLBL.Text = "Admission Date cannot be later than 1 month from todays date!!";
                return false;
            }
            if (toDate.CompareTo((fromDate.AddYears(1))) == 1)
            {
                MessageLBL.Text = "Discharge Date cannot be later than 1 year from Admission Date!!";
                return false;
            }

            if (comparedates > 0)
            {
                MessageLBL.Text = "Discharge Date cannot be less than  Admission Date!!";
                return false;
            }
            if (todays > toDate)
            {
                MessageLBL.Text = "Discharge Date cannot be less than  Current Date;!!";
                return false;
            }
        }
        //added on 29/03/2024 TO CHECK SURGICAL DATE RANGE BETWEEN ADATE AND DDATE

        if (txtFromDate.Value.Length > 5 && txtToDate.Value.Length > 5 && txtExpectedDateSurgery.Value.Length > 5)
        {
            DateTime fromDate = objHelperDateUI.IndiaToUS(txtFromDate.Value);
            DateTime toDate = objHelperDateUI.IndiaToUS(txtToDate.Value);
            DateTime surgicalDate = objHelperDateUI.IndiaToUS(txtExpectedDateSurgery.Value);
            DateTime todays = DateTime.Now.Date;
            int comparewithAdmsndates;
            comparewithAdmsndates = DateTime.Compare(fromDate, surgicalDate);
            int comparewithDischargedates;
            comparewithDischargedates = DateTime.Compare(toDate, surgicalDate);


            if (comparewithAdmsndates > 0)
            {
                MessageLBL.Text = "Surgical Date cannot be less than  Admission Date!!";
                return false;
            }
            if (comparewithDischargedates < 0)
            {
                MessageLBL.Text = "Surgical Date cannot be greater than  Discharge Date!!";
                return false;
            }
        }
        //ended
        else
        {
            if (txttpaid.Value.Trim().Length < 1)
            {
                if (txtpolno.Value.Trim().Length < 1)
                {
                    if (txtEmpID.Value.Trim().Length < 1)
                    {
                        MessageLBL.Text = "Please Enter Payer ID or Employee ID or Policy No. !!";
                        return false;
                    }
                    else
                    {
                        isempid = true;
                    }
                }

            }
        }

        if (txtFromDate.Value.Trim().Length > 3 && txtToDate.Value.Trim().Length > 3)
        {
            try
            {
                resultDtF = DateTime.ParseExact(txtFromDate.Value.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                resultDtT = DateTime.ParseExact(txtToDate.Value.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            catch (FormatException)
            {
                MessageLBL.Text = "Please Select Proper Date Format !!";
                return false;
            }
        }

        if (ddlPkgCategory1.SelectedIndex > 0)
        {
            if (TxtPackage.Text.Trim().Length >= 3)
            {
                if (DdlPackageRate.Enabled)
                {
                    if (DdlPackageRate.SelectedItem.Text == "Select")
                    {
                        MessageLBL.Text = "Please Select Package Rate !!";
                        return false;
                    }
                }

            }
        }
        if (ddlPkgCategory2.SelectedIndex > 0)
        {
            if (TxtPackage1.Text.Trim().Length >= 3)
            {
                if (DdlPackageRat1.Enabled)
                {
                    if (DdlPackageRat1.SelectedItem.Text == "Select")
                    {
                        MessageLBL.Text = "Please Select Package Rate !!";
                        return false;
                    }
                }

            }
            else
            {
                MessageLBL.Text = "Please Select Package !!";
                return false;
            }
        }
        //if (ddlPkgCategory3.SelectedIndex > 0)
        //{
        //    if (TxtPackage2.Text.Trim().Length >= 3)
        //    {
        //        if (DdlPackageRat2.Enabled)
        //        {
        //            if (DdlPackageRat2.SelectedItem.Text == "Select")
        //            {
        //                MessageLBL.Text = "Please Select Package Rate !!";
        //                return false;
        //            }
        //        }

        //    }
        //    else
        //    {
        //        MessageLBL.Text = "Please Select Package !!";
        //        return false;
        //    }
        //}

        //if (ddlPkgCategory4.SelectedIndex > 0)
        //{
        //    if (TxtPackage3.Text.Trim().Length >= 3)
        //    {
        //        if (DdlPackageRat3.Enabled)
        //        {
        //            if (DdlPackageRat3.SelectedItem.Text == "Select")
        //            {
        //                MessageLBL.Text = "Please Select Package Rate !!";
        //                return false;
        //            }
        //        }

        //    }
        //    else
        //    {
        //        MessageLBL.Text = "Please Select Package !!";
        //        return false;
        //    }
        //}

        //if (ddlPkgCategory5.SelectedIndex > 0)
        //{
        //    if (TxtPackage4.Text.Trim().Length >= 3)
        //    {
        //        if (DdlPackageRat4.Enabled)
        //        {
        //            if (DdlPackageRat4.SelectedItem.Text == "Select")
        //            {
        //                MessageLBL.Text = "Please Select Package Rate !!";
        //                return false;
        //            }
        //        }

        //    }
        //    else
        //    {
        //        MessageLBL.Text = "Please Select Package !!";
        //        return false;
        //    }
        //}
        //if (ddlPkgCategory6.SelectedIndex > 0)
        //{
        //    if (TxtPackage6.Text.Trim().Length >= 3)
        //    {
        //        if (DdlPackageRat5.Enabled)
        //        {
        //            if (DdlPackageRat5.SelectedItem.Text == "Select")
        //            {
        //                MessageLBL.Text = "Please Select Package Rate !!";
        //                return false;
        //            }
        //        }

        //    }
        //    else
        //    {
        //        MessageLBL.Text = "Please Select Package !!";
        //        return false;
        //    }
        //}
        //if (ddlPkgCategory7.SelectedIndex > 0)
        //{
        //    if (TxtPackage7.Text.Trim().Length >= 3)
        //    {
        //        if (DdlPackageRat6.Enabled)
        //        {
        //            if (DdlPackageRat6.SelectedItem.Text == "Select")
        //            {
        //                MessageLBL.Text = "Please Select Package Rate !!";
        //                return false;
        //            }
        //        }

        //    }
        //    else
        //    {
        //        MessageLBL.Text = "Please Select Package !!";
        //        return false;
        //    }
        //}
        //if (ddlPkgCategory8.SelectedIndex > 0)
        //{
        //    if (TxtPackage8.Text.Trim().Length >= 3)
        //    {
        //        if (DdlPackageRat8.Enabled)
        //        {
        //            if (DdlPackageRat8.SelectedItem.Text == "Select")
        //            {
        //                MessageLBL.Text = "Please Select Package Rate !!";
        //                return false;
        //            }
        //        }

        //    }
        //    else
        //    {
        //        MessageLBL.Text = "Please Select Package !!";
        //        return false;
        //    }
        //}
        //if (ddlPkgCategory9.SelectedIndex > 0)
        //{
        //    if (TxtPackage9.Text.Trim().Length >= 3)
        //    {
        //        if (DdlPackageRat9.Enabled)
        //        {
        //            if (DdlPackageRat9.SelectedItem.Text == "Select")
        //            {
        //                MessageLBL.Text = "Please Select Package Rate !!";
        //                return false;
        //            }
        //        }

        //    }
        //    else
        //    {
        //        MessageLBL.Text = "Please Select Package !!";
        //        return false;
        //    }
        //}
        //if (ddlPkgCategory10.SelectedIndex > 0)
        //{
        //    if (TxtPackage10.Text.Trim().Length >= 3)
        //    {
        //        if (DdlPackageRat10.Enabled)
        //        {
        //            if (DdlPackageRat10.SelectedItem.Text == "Select")
        //            {
        //                MessageLBL.Text = "Please Select Package Rate !!";
        //                return false;
        //            }
        //        }

        //    }
        //    else
        //    {
        //        MessageLBL.Text = "Please Select Package !!";
        //        return false;
        //    }
        //}
        double totalpackagerate = 0;
        if (!string.IsNullOrEmpty(txtTotalPackageRate.Value))
        {
            totalpackagerate = Convert.ToDouble(txtTotalPackageRate.Value.ToString());
        }
        //added on 28-06-2022

        if (hdnaccidentVictims.Value == "1")
        {
            // DataTable dt = new DataTable();
            // PreAuthBAL pre = new PreAuthBAL();
            //  String refno = Convert.ToString(Request.QueryString["refno"]);
            //  dt = pre.GetAccidentVictimPackageAmt(refno);
            //  double accidentvictimamt;
            //  accidentvictimamt = Convert.ToDouble(dt.Rows[0][0]);           
            // if (accidentvictimamt + Convert.ToDouble(txtBasicPackagerate.Value) > 100000)
            if (Convert.ToDouble(txtTotalPackageRate.Value) > 100000)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Accident Victims Scheme Package Rate should not exceed 1 lakh !!');", true);
                txtcasheet.Focus();
                return false;
            }
        }//ended
         //added on 22/08/2022
        if (hidScheme.Value.ToString() == "130542")
        {
            if (Convert.ToDouble(txtTotalPackageRate.Value) > 130000)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Cochlear Implantation Scheme  Package Rate should not exceed 1 lakh 30 thousand !!');", true);
                txtcasheet.Focus();
                return false;
            }

        }//ended
        //ADDED ON 28/10/2022
        if (hidScheme.Value.ToString() == "130558")
        {
            double TotalSumInsuredRD = Convert.ToDouble(ConfigurationManager.AppSettings.Get("RD_SumInsured"));
            if (Convert.ToDouble(txtTotalPackageRate.Value) > TotalSumInsuredRD)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Total Package Rate should not be more than 2500000 !!');", true);
                return false;
            }
        }
        //ENDED 
        if (hidScheme.Value.ToString() == "130555")
        {
            if (hdn_isCovid.Value == "1")
            {
                double TotalSumInsured = Convert.ToDouble(ConfigurationManager.AppSettings.Get("Covid_SumInsured"));

                getCovidappAmount(Convert.ToString(ViewState["TPACODE"]), hidScheme.Value.ToString(), txtCovidRefId.Text);
                if (fmailyappamount + Convert.ToDouble(txtTotalPackageRate.Value) > TotalSumInsured)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Total Package Rate should not be more than 5 lakhs !!');", true);
                    return false;
                }
            }
            else
            {
                gethospitalType();
                //if(txtpolno.Value=="")
                //{
                //    txtpolno.Value="0"
                //}
                getfamilyappAmount_New(txttpaid.Value, txtpolno.Value, Convert.ToString(ViewState["TPACODE"]), hidScheme.Value.ToString());

                if (hosptype.Contains("Government") || hosptype.Contains("Semi-Government"))
                {
                    if (DdlFamilyType.SelectedItem.Text.Equals("BPL"))
                    {
                        if (fmailyappamount + Convert.ToDouble(txtTotalPackageRate.Value) > 500000)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Total Package Rate should not be more than 5 lakhs !!');", true);
                            return false;
                        }
                    }
                    else
                    {
                        if (fmailyappamount + Convert.ToDouble(txtTotalPackageRate.Value) > 150000)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Total Package Rate should not be more than 150000 !!');", true);
                            return false;
                        }
                    }
                }
                //else
                //{
                //    if (fmailyappamount + Convert.ToDouble(txttcost.Value) > 150000)
                //    {
                //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Approved/Enhanced Amount cannot Exceed balance Amount !!');", true);
                //        return false;
                //    }
                //}      


                if (totalpackagerate > 500000)
                {
                    //MessageLBL.Text = "Total Package Rate should not be more than 5 lakhs !!";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Total Package Rate should not be more than 5 lakhs !!');", true);
                    txtcasheet.Focus();
                    return false;

                }
            }
        }

        if (hidScheme.Value.ToString() == "119735")
        {
            string[] pkgCategoryArr = { ddlPkgCategory1.SelectedItem.Text, ddlPkgCategory2.SelectedItem.Text, ddlPkgCategory3.SelectedItem.Text, ddlPkgCategory4.SelectedItem.Text,
                ddlPkgCategory5.SelectedItem.Text, ddlPkgCategory6.SelectedItem.Text,ddlPkgCategory7.SelectedItem.Text,ddlPkgCategory8.SelectedItem.Text,
                ddlPkgCategory9.SelectedItem.Text, ddlPkgCategory10.SelectedItem.Text };
            if (Array.IndexOf(pkgCategoryArr, "COVID") > -1)
            {
                if (string.IsNullOrEmpty(txtCovidRefId.Text))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Covid Refno or BU-Code');", true);
                    txtCovidRefId.Focus();
                    return false;
                }
            }
        }
        double result1 = 0;
        HtmlInputText[] BillAmnt = new HtmlInputText[] { txtdurstay, txtrrent, txtdfee, Txtdutydoctor, Txtnursingcharges, txticucharge, txtmedicine, txticharge, TxtSurgeonCharges, TxtAsstSurgeon, TxtAnesthesia, txtexpen, TxtImplantCharge, TxtConsumables, TxtBedsidecharges, txtothers };
        for (int i = 0; i < BillAmnt.Length; i++)
        {
            if (BillAmnt[i].Value.Trim().Length > 0)
            {
                if (!double.TryParse(BillAmnt[i].Value.Trim(), out result1))
                {
                    if (i == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Duration of Stay (Days) in numbers !!');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Charges in numbers !!');", true);
                    }
                    return false;
                }
            }
        }
        if (TxtDiet.Text.Trim().Length > 0)
        {
            if (!double.TryParse(TxtDiet.Text.Trim(), out result1))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Charges in numbers !!');", true);
                return false;
            }
        }
        if (TxtMainMemIncome.Value.Trim().Length > 0)
        {
            if (!double.TryParse(TxtMainMemIncome.Value.Trim(), out result1))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Main Member Annual Income in numbers !!');", true);
                return false;
            }
        }

        try
        {
            if (ddlPkgCategory1.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Category for Package 1');", true);
                return false;
            }
            if (TxtPackage.Text.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please  Enter the Package Name1.');", true);
                return false;
            }
            if (txtNoOfCyclePkg1.Text.Trim().Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Package Qty1.');", true);
                return false;
            }
            decimal NoOfCyclePkg1 = 0;
            long resNoOfCyclePkg1;
            if (Int64.TryParse(txtNoOfCyclePkg1.Text.Trim(), out resNoOfCyclePkg1))
            {
                NoOfCyclePkg1 = Convert.ToDecimal(txtNoOfCyclePkg1.Text.Trim());
                if (NoOfCyclePkg1 <= 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package Qty1 should be greater than 0.');", true);
                    return false;
                }
            }
            //if (DdlPackageRate.SelectedIndex == 0)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Package rate for Package1.');", true);
            //    return false;
            //}
            if (DdlPackageRate.SelectedItem.Text == "Select")
            {
                MessageLBL.Text = "Please Select the Package rate for Package1.";
                return false;
            }
            decimal PkgRate1 = 0;
            decimal resPkgRate1;
            if (decimal.TryParse(DdlPackageRate.SelectedItem.Text.Trim(), out resPkgRate1))
            {
                PkgRate1 = Convert.ToDecimal(DdlPackageRate.SelectedItem.Text.Trim());
                if (PkgRate1 <= 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package1 rate should be greater than 0.');", true);
                    return false;
                }
            }
            if (DDlTreatingDoctor.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Treating Doctor for Package 1.');", true);
                return false;
            }

            if (ddlPkgCategory2.SelectedIndex != 0 || TxtPackage1.Text.Trim().Length > 0 || DdlPackageRat1.Items.Count > 0)
            {
                if (ddlPkgCategory2.SelectedIndex == 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Category for Package 2.');", true);
                    return false;
                }
                if (TxtPackage1.Text.Trim().Length < 3)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please  Enter the Package Name2.');", true);
                    return false;
                }
                if (txtNoOfCyclePkg2.Text.Trim().Length == 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Package Qty2.');", true);
                    return false;
                }
                decimal NoOfCyclePkg2 = 0;
                long resNoOfCyclePkg2;
                if (Int64.TryParse(txtNoOfCyclePkg2.Text.Trim(), out resNoOfCyclePkg2))
                {
                    NoOfCyclePkg2 = Convert.ToDecimal(txtNoOfCyclePkg2.Text.Trim());
                    if (NoOfCyclePkg2 <= 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package Qty2 should be greater than 0.');", true);
                        return false;
                    }
                }
                //if (DdlPackageRat1.SelectedIndex == 0)
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Package rate for Package2.');", true);
                //    return false;
                //}
                if (DdlPackageRat1.SelectedItem.Text == "Select")
                {
                    MessageLBL.Text = "Please Select the Package rate for Package2.";
                    return false;
                }
                decimal PkgRate2 = 0;
                decimal resPkgRate2;
                if (decimal.TryParse(DdlPackageRat1.SelectedItem.Text.Trim(), out resPkgRate2))
                {
                    PkgRate2 = Convert.ToDecimal(DdlPackageRate.SelectedItem.Text.Trim());
                    if (PkgRate2 <= 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package2 rate should be greater than 0.');", true);
                        return false;
                    }
                }
                if (DDlTreatingDoctor2.SelectedIndex == 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Treating Doctor for Package 2.');", true);
                    return false;
                }


            }

            //if (ddlPkgCategory3.SelectedIndex != 0 || TxtPackage2.Text.Trim().Length > 0 || DdlPackageRat2.Items.Count > 0)
            //{
            //    if (ddlPkgCategory3.SelectedIndex == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Category-Treatment/Procedure & Package 3.');", true);
            //        return false;
            //    }
            //    if (TxtPackage2.Text.Trim().Length < 3)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please  Enter the Package Name3.');", true);
            //        return false;
            //    }
            //    if (txtNoOfCyclePkg3.Text.Trim().Length == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Package Qty3.');", true);
            //        return false;
            //    }
            //    decimal NoOfCyclePkg3 = 0;
            //    long resNoOfCyclePkg3;
            //    if (Int64.TryParse(txtNoOfCyclePkg3.Text.Trim(), out resNoOfCyclePkg3))
            //    {
            //        NoOfCyclePkg3 = Convert.ToDecimal(txtNoOfCyclePkg3.Text.Trim());
            //        if (NoOfCyclePkg3 <= 0)
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package Qty3 should be greater than 0.');", true);
            //            return false;
            //        }
            //    }
            //    //if (DdlPackageRat2.SelectedIndex == 0)
            //    //{
            //    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Package rate for Package3.');", true);
            //    //    return false;
            //    //}
            //    if (DdlPackageRat2.SelectedItem.Text == "Select")
            //    {
            //        MessageLBL.Text = "Please Select the Package rate for Package3.";
            //        return false;
            //    }
            //    decimal PkgRate3 = 0;
            //    decimal resPkgRate3;
            //    if (decimal.TryParse(DdlPackageRat2.SelectedItem.Text.Trim(), out resPkgRate3))
            //    {
            //        PkgRate3 = Convert.ToDecimal(DdlPackageRat2.SelectedItem.Text.Trim());
            //        if (PkgRate3 <= 0)
            //{
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package3 rate should be greater than 0.');", true);
            //    return false;
            //}
            //    }

            //    if (DDlTreatingDoctor3.SelectedIndex == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Treating Doctor for Package 3.');", true);
            //        return false;
            //    }
            //}

            //if (ddlPkgCategory4.SelectedIndex != 0 || TxtPackage3.Text.Trim().Length > 0 || DdlPackageRat3.Items.Count > 0)
            //{
            //    if (ddlPkgCategory4.SelectedIndex == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Category-Treatment/Procedure & Package 4.');", true);
            //        return false;
            //    }
            //    if (TxtPackage3.Text.Trim().Length < 3)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please  Enter the Package Name4.');", true);
            //        return false;
            //    }
            //    if (txtNoOfCyclePkg4.Text.Trim().Length == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Package Qty4.');", true);
            //        return false;
            //    }
            //    decimal NoOfCyclePkg4 = 0;
            //    long resNoOfCyclePkg4;
            //    if (Int64.TryParse(txtNoOfCyclePkg4.Text.Trim(), out resNoOfCyclePkg4))
            //    {
            //        NoOfCyclePkg4 = Convert.ToDecimal(txtNoOfCyclePkg4.Text.Trim());
            //        if (NoOfCyclePkg4 <= 0)
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package Qty4 should be greater than 0.');", true);
            //            return false;
            //        }
            //    }
            //    //if (DdlPackageRat3.SelectedIndex == 0)
            //    //{
            //    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Package rate for Package4.');", true);
            //    //    return false;
            //    //}
            //    if (DdlPackageRat3.SelectedItem.Text == "Select")
            //    {
            //        MessageLBL.Text = "Please Select the Package rate for Package3.!!";
            //        return false;
            //    }
            //    decimal PkgRate4 = 0;
            //    decimal resPkgRate4;
            //    if (decimal.TryParse(DdlPackageRat3.SelectedItem.Text.Trim(), out resPkgRate4))
            //    {
            //        PkgRate4 = Convert.ToDecimal(DdlPackageRat3.SelectedItem.Text.Trim());
            //        if (PkgRate4 <= 0)
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package4 rate should be greater than 0.');", true);
            //            return false;
            //        }
            //    }
            //    if (DDlTreatingDoctor4.SelectedIndex == 0)
            //{
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Treating Doctor for Package 24.');", true);
            //    return false;
            //}
            //}

            //if (ddlPkgCategory5.SelectedIndex != 0 || TxtPackage4.Text.Trim().Length > 0 || DdlPackageRat4.Items.Count > 0)
            //{
            //    if (ddlPkgCategory5.SelectedIndex == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Category-Treatment/Procedure & Package 5.');", true);
            //        return false;
            //    }
            //    if (TxtPackage4.Text.Trim().Length < 3)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please  Enter the Package Name5.');", true);
            //        return false;
            //    }
            //    if (txtNoOfCyclePkg5.Text.Trim().Length == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Package Qty5.');", true);
            //        return false;
            //    }
            //    decimal NoOfCyclePkg5 = 0;
            //    long resNoOfCyclePkg5;
            //    if (Int64.TryParse(txtNoOfCyclePkg5.Text.Trim(), out resNoOfCyclePkg5))
            //    {
            //        NoOfCyclePkg5 = Convert.ToDecimal(txtNoOfCyclePkg5.Text.Trim());
            //        if (NoOfCyclePkg5 <= 0)
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package Qty5 should be greater than 0.');", true);
            //            return false;
            //        }
            //    }
            //    //if (DdlPackageRat4.SelectedIndex == 0)
            //    //{
            //    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Package rate for Package5.');", true);
            //    //    return false;
            //    //}
            //    if (DdlPackageRat4.SelectedItem.Text == "Select")
            //    {
            //        MessageLBL.Text = "Please Select the Package rate for Package5.!!";
            //        return false;
            //    }
            //    decimal PkgRate5 = 0;
            //    decimal resPkgRate5;
            //    if (decimal.TryParse(DdlPackageRat4.SelectedItem.Text.Trim(), out resPkgRate5))
            //    {
            //        PkgRate5 = Convert.ToDecimal(DdlPackageRat4.SelectedItem.Text.Trim());
            //        if (PkgRate5 <= 0)
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package5 rate should be greater than 0.');", true);
            //            return false;
            //        }
            //    }
            //    if (DDlTreatingDoctor5.SelectedIndex == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Treating Doctor for Package 5.');", true);
            //        return false;
            //    }
            //}
            //if (ddlPkgCategory6.SelectedIndex != 0 || TxtPackage6.Text.Trim().Length > 0 || DdlPackageRat5.Items.Count > 0)
            //{
            //    if (ddlPkgCategory6.SelectedIndex == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Category-Treatment/Procedure & Package 6.');", true);
            //        return false;
            //    }
            //    if (TxtPackage6.Text.Trim().Length < 3)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please  Enter the Package Name6.');", true);
            //        return false;
            //    }
            //    if (txtNoOfCyclePkg6.Text.Trim().Length == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Package Qty6.');", true);
            //        return false;
            //    }
            //    decimal NoOfCyclePkg6 = 0;
            //    long resNoOfCyclePkg6;
            //    if (Int64.TryParse(txtNoOfCyclePkg6.Text.Trim(), out resNoOfCyclePkg6))
            //    {
            //        NoOfCyclePkg6 = Convert.ToDecimal(txtNoOfCyclePkg6.Text.Trim());
            //        if (NoOfCyclePkg6 <= 0)
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package Qty6 should be greater than 0.');", true);
            //            return false;
            //        }
            //    }
            //    if (DdlPackageRat5.SelectedItem.Text == "Select")
            //    {
            //        MessageLBL.Text = "Please Select the Package rate for Package6.!!";
            //        return false;
            //    }
            //    decimal PkgRate6 = 0;
            //    decimal resPkgRate6;
            //    if (decimal.TryParse(DdlPackageRat5.SelectedItem.Text.Trim(), out resPkgRate6))
            //    {
            //        PkgRate6 = Convert.ToDecimal(DdlPackageRat5.SelectedItem.Text.Trim());
            //        if (PkgRate6 <= 0)
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package6 rate should be greater than 0.');", true);
            //            return false;
            //        }
            //    }
            //    if (DDlTreatingDoctor6.SelectedIndex == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Treating Doctor for Package 6.');", true);
            //        return false;
            //    }
            //}
            //if (ddlPkgCategory7.SelectedIndex != 0 || TxtPackage7.Text.Trim().Length > 0 || DdlPackageRat6.Items.Count > 0)
            //{
            //    if (ddlPkgCategory7.SelectedIndex == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Category-Treatment/Procedure & Package 7.');", true);
            //        return false;
            //    }
            //    if (TxtPackage7.Text.Trim().Length < 3)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please  Enter the Package Name7.');", true);
            //        return false;
            //    }
            //    if (txtNoOfCyclePkg7.Text.Trim().Length == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Package Qty7.');", true);
            //        return false;
            //    }
            //    decimal NoOfCyclePkg7 = 0;
            //    long resNoOfCyclePkg7;
            //    if (Int64.TryParse(txtNoOfCyclePkg7.Text.Trim(), out resNoOfCyclePkg7))
            //    {
            //        NoOfCyclePkg7 = Convert.ToDecimal(txtNoOfCyclePkg7.Text.Trim());
            //        if (NoOfCyclePkg7 <= 0)
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package Qty7 should be greater than 0.');", true);
            //            return false;
            //        }
            //    }
            //    if (DdlPackageRat6.SelectedItem.Text == "Select")
            //    {
            //        MessageLBL.Text = "Please Select the Package rate for Package7.!!";
            //        return false;
            //    }
            //    decimal PkgRate7 = 0;
            //    decimal resPkgRate7;
            //    if (decimal.TryParse(DdlPackageRat6.SelectedItem.Text.Trim(), out resPkgRate7))
            //    {
            //        PkgRate7 = Convert.ToDecimal(DdlPackageRat6.SelectedItem.Text.Trim());
            //        if (PkgRate7 <= 0)
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package7 rate should be greater than 0.');", true);
            //            return false;
            //        }
            //    }
            //    if (DDlTreatingDoctor7.SelectedIndex == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Treating Doctor for Package 7.');", true);
            //        return false;
            //    }
            //}
            //if (ddlPkgCategory8.SelectedIndex != 0 || TxtPackage8.Text.Trim().Length > 0 || DdlPackageRat8.Items.Count > 0)
            //{
            //    if (ddlPkgCategory8.SelectedIndex == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Category-Treatment/Procedure & Package 8.');", true);
            //        return false;
            //    }
            //    if (TxtPackage8.Text.Trim().Length < 3)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please  Enter the Package Name8.');", true);
            //        return false;
            //    }
            //    if (txtNoOfCyclePkg8.Text.Trim().Length == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Package Qty8.');", true);
            //        return false;
            //    }
            //    decimal NoOfCyclePkg8 = 0;
            //    long resNoOfCyclePkg8;
            //    if (Int64.TryParse(txtNoOfCyclePkg8.Text.Trim(), out resNoOfCyclePkg8))
            //    {
            //        NoOfCyclePkg8 = Convert.ToDecimal(txtNoOfCyclePkg8.Text.Trim());
            //        if (NoOfCyclePkg8 <= 0)
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package Qty8 should be greater than 0.');", true);
            //            return false;
            //        }
            //    }
            //    if (DdlPackageRat8.SelectedItem.Text == "Select")
            //    {
            //        MessageLBL.Text = "Please Select the Package rate for Package8.!!";
            //        return false;
            //    }
            //    decimal PkgRate8 = 0;
            //    decimal resPkgRate8;
            //    if (decimal.TryParse(DdlPackageRat8.SelectedItem.Text.Trim(), out resPkgRate8))
            //    {
            //        PkgRate8 = Convert.ToDecimal(DdlPackageRat8.SelectedItem.Text.Trim());
            //        if (PkgRate8 <= 0)
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package8 rate should be greater than 0.');", true);
            //            return false;
            //        }
            //    }
            //    if (DDlTreatingDoctor8.SelectedIndex == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Treating Doctor for Package 8.');", true);
            //        return false;
            //    }
            //}
            //if (ddlPkgCategory9.SelectedIndex != 0 || TxtPackage9.Text.Trim().Length > 0 || DdlPackageRat9.Items.Count > 0)
            //{
            //    if (ddlPkgCategory9.SelectedIndex == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Category-Treatment/Procedure & Package 9.');", true);
            //        return false;
            //    }
            //    if (TxtPackage9.Text.Trim().Length < 3)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please  Enter the Package Name9.');", true);
            //        return false;
            //    }
            //    if (txtNoOfCyclePkg9.Text.Trim().Length == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Package Qty9.');", true);
            //        return false;
            //    }
            //    decimal NoOfCyclePkg9 = 0;
            //    long resNoOfCyclePkg9;
            //    if (Int64.TryParse(txtNoOfCyclePkg9.Text.Trim(), out resNoOfCyclePkg9))
            //    {
            //        NoOfCyclePkg9 = Convert.ToDecimal(txtNoOfCyclePkg9.Text.Trim());
            //        if (NoOfCyclePkg9 <= 0)
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package Qty9 should be greater than 0.');", true);
            //            return false;
            //        }
            //    }
            //    if (DdlPackageRat9.SelectedItem.Text == "Select")
            //    {
            //        MessageLBL.Text = "Please Select the Package rate for Package9.!!";
            //        return false;
            //    }
            //    decimal PkgRate9 = 0;
            //    decimal resPkgRate9;
            //    if (decimal.TryParse(DdlPackageRat9.SelectedItem.Text.Trim(), out resPkgRate9))
            //    {
            //        PkgRate9 = Convert.ToDecimal(DdlPackageRat9.SelectedItem.Text.Trim());
            //        if (PkgRate9 <= 0)
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package9 rate should be greater than 0.');", true);
            //            return false;
            //        }
            //    }
            //    if (DDlTreatingDoctor9.SelectedIndex == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Treating Doctor for Package 9.');", true);
            //        return false;
            //    }
            //}
            //if (ddlPkgCategory10.SelectedIndex != 0 || TxtPackage10.Text.Trim().Length > 0 || DdlPackageRat10.Items.Count > 0)
            //{
            //    if (ddlPkgCategory10.SelectedIndex == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Category-Treatment/Procedure & Package 10.');", true);
            //        return false;
            //    }
            //    if (TxtPackage10.Text.Trim().Length < 3)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please  Enter the Package Name10.');", true);
            //        return false;
            //    }
            //    if (txtNoOfCyclePkg10.Text.Trim().Length == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Package Qty10.');", true);
            //        return false;
            //    }
            //    decimal NoOfCyclePkg10 = 0;
            //    long resNoOfCyclePkg10;
            //    if (Int64.TryParse(txtNoOfCyclePkg10.Text.Trim(), out resNoOfCyclePkg10))
            //    {
            //        NoOfCyclePkg10 = Convert.ToDecimal(txtNoOfCyclePkg10.Text.Trim());
            //        if (NoOfCyclePkg10 <= 0)
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package Qty10 should be greater than 0.');", true);
            //            return false;
            //        }
            //    }
            //    if (DdlPackageRat10.SelectedItem.Text == "Select")
            //    {
            //        MessageLBL.Text = "Please Select the Package rate for Package10.!!";
            //        return false;
            //    }
            //    decimal PkgRate10 = 0;
            //    decimal resPkgRate10;
            //    if (decimal.TryParse(DdlPackageRat10.SelectedItem.Text.Trim(), out resPkgRate10))
            //    {
            //        PkgRate10 = Convert.ToDecimal(DdlPackageRat10.SelectedItem.Text.Trim());
            //        if (PkgRate10 <= 0)
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package10 rate should be greater than 0.');", true);
            //            return false;
            //        }
            //    }
            //    if (DDlTreatingDoctor10.SelectedIndex == 0)
            //{
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Treating Doctor for Package 10.');", true);
            //    return false;
            //}
            //}
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + ex.ToString() + "');", true);
            return false;
        }

        //TextBox[]  packageText = new TextBox[] { TxtPackage, TxtPackage1, TxtPackage2, TxtPackage3, TxtPackage4 };

        //for (int i = 0; i < packageText.Length; i++)
        //{
        //    if (packageText[i].Enabled)
        //    {
        //        if (packageText[i].Text.Equals("Enter at least 3 Character of Package Name"))
        //        {
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter the package name!!');", true);
        //            packageText[i].Focus();
        //            return false;
        //        }
        //    }
        //}

        if (isempid)
        {
            if (txtcorporate.Text.Trim().Length < 1)
            {
                MessageLBL.Text = "Please Enter Corporate !!";
                return false;
            }
            else if (txtEmpName.Value.Trim().Length < 1)
            {
                MessageLBL.Text = "Please Enter Employee Name !!";
                return false;
            }
            else if (DdlRelation.SelectedIndex < 1)
            {
                MessageLBL.Text = "Please Select Relation !!";
                return false;
            }
            else
            {
                return true;
            }


        }

        else
        {
            return true;
        }


    }

    public int getfamilyappAmount_New(string aadhar_urnno, string policyno, string entitycode, string schemeid)
    {
        string sql = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        int appamount = 0;
        try
        {
            /* sql = @"select isnull(sum(isnull(claimappamount, totalappamount)),0) app_amount from tpadetails a,patientinfodetails b where a.refno=b.refno and
                     (pr_tpaid=? or pr_polno=?) and b.tpacode=?";*/

            sql = @"select isnull(sum(isnull(claimappamount, totalappamount)),0) app_amount from 
            tpadetails a,patientinfodetails b 
            Inner Join PREAUTH_DRAFT PD On PD.REFNO=b.REFNO
            inner join payer_healthscheme ph on (ph.schemeid=b.schemeid and ph.entitycode=b.tpacode)
            where a.refno=b.refno 
            and (b.pr_tpaid=? or b.pr_polno=?)  
            and b.tpacode=? 
            and b.schemeid=? 
            And PD.SUBMIT_DATE Between DATEADD(day,-1,ph.fromdate)  AND ph.todate";

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@aadhar_urnno", aadhar_urnno);
            cmd.Parameters.AddWithValue("@policyno", policyno);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);

            cmd.Parameters.AddWithValue("@schemeid", schemeid);

            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();

            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                appamount = Convert.ToInt32(dr["app_amount"]);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
        }
        return appamount;
    }


    public int getCovidappAmount(string entitycode, string schemeid, string Covid_Ref_id)
    {
        string sql = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        int appamount = 0;
        try
        {
            /* sql = @"select isnull(sum(isnull(claimappamount, totalappamount)),0) app_amount from tpadetails a,patientinfodetails b where a.refno=b.refno and
                     (pr_tpaid=? or pr_polno=?) and b.tpacode=?";*/

            sql = @"select isnull(sum(isnull(claimappamount, totalappamount)),0) app_amount from 
            tpadetails a,patientinfodetails b 
            Inner Join PREAUTH_DRAFT PD On PD.REFNO=b.REFNO
            inner join payer_healthscheme ph on (ph.schemeid=b.schemeid and ph.entitycode=b.tpacode)
            inner join ppn_pataddinfo e on b.refno=e.refno
            where a.refno=b.refno
            and b.tpacode=? 
            and b.schemeid=? 
            and e.covid_ref_id=?
            and e.IsCovidCase=1
            And PD.SUBMIT_DATE Between DATEADD(day,-1,ph.fromdate)  AND ph.todate";

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@schemeid", schemeid);
            cmd.Parameters.AddWithValue("@Covid_Ref_id", Covid_Ref_id);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();

            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                appamount = Convert.ToInt32(dr["app_amount"]);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
        }
        return appamount;
    }


    private void ResetFields()
    {
        if (TxtHisMandatory.Value != "Y")
        {
            DdlProvider.ClearSelection();
            DDLtpaZone.ClearSelection();
            DdlInsComp.ClearSelection();
        }
        TxtVillage.Text = "";
        TxtMainMemIncome.Value = "";
        TxtPrmNum.Text = "";
        TxtPatOccupation.Value = "";
        TxtEmpOccupation.Value = "";
        TxtPhone.Value = "";
        TxtEmployerVillage.Text = "";
        TxtEmployerTaluk.Text = "";
        TxtEmployerDistrict.Text = "";


        DdlMembCategory.ClearSelection();
        txtpname.Value = "";
        txtmail.Value = "";
        txtmobile.Value = "";
        ddlsex.ClearSelection();
        txtcorporate.Text = "";
        txtEmpID.Value = "";
        txttpaid.Value = "";
        // TxtPhone.Text = "";
        TXTIPNum.Value = "";
        txtmobile.Value = "";
        txtcardtype.Text = "";
        txtpolno.Value = "";
        txtaddr.Value = "";
        txtmail.Value = "";
        txtEmpName.Value = "";
        //txtrelation.Value = "";
        DdlRelation.ClearSelection();
        txtage.Value = "";
        CityTB.Text = "";
        CountryTB.Text = "";
        PostalCodeTB.Text = "";

        txtailment.Value = "";
        txtdofpail.Value = "";
        txtehistory.Value = "";
        txtcfinding.Value = "";
        txtpdiagnosis1.Text = "";
        txtpdiagnosis2.Text = "";
        txtinvest.Value = "";
        txtintensive.Value = "";
        txtmedical.Value = "";
        txtsmanage.Value = "";
        txtprothers.Value = "";
        txtFromDate.Value = "";
        txtToDate.Value = "";
        //TxtRoomType.Value = "";
        ddlRoomType.Items.FindByValue("1").Selected = true;
        TxtRoomNo.Text = "";
        TxtBedNo.Text = "";
        TxtDocName.Text = "";
        //TxtCGHSCardValidity.Text = "";             17/10/2011

        txtremark1.Text = "";
        txtremark2.Text = "";
        txtremark3.Text = "";
        txtremark4.Text = "";

        TxtPackage.Text = "";
        TxtSelrate.Value = "";
        TxtHidRebind.Value = "";
        DdlPackageRate.Items.Clear();

        TxtComplication.Text = "";
        TxtICD1.Text = "";
        TxtICD2.Text = "";
        TxtCPT1.Text = "";
        TxtCPT2.Text = "";
        TxtCPT3.Text = "";
        TxtCPT4.Text = "";
        TxtCPT5.Text = "";

        txtBP.Text = "";
        txtCVS.Text = "";
        txtPA.Text = "";
        txtRS.Text = "";

        txtHT.Text = "";
        txtDiabetic.Text = "";
        txtcopd.Text = "";
        txtAsthama.Text = "";
        txtHeart.Text = "";
        txtstd.Text = "";
        txtDiseases.Text = "";
        txtg.Value = "";
        txtp.Value = "";
        txtl.Value = "";
        txta.Value = "";
        txtlmp.Value = "";
        txtedd.Value = "";
        ddlexpected.ClearSelection();
        txtinjuri.Value = "";
        txtinjurydate.Text = "";
        txtdphone.Value = "";
        txtdurstay.Value = "";
        txtregno.Value = "";
        TxtImplantName.Text = "";
        txtrrent.Value = "";
        txtdfee.Value = "";

        txtmedicine.Value = "";
        txticharge.Value = "";
        txtexpen.Value = "";
        txtothers.Value = "";
        txttcost.Value = "";
        Txttcostwords.Text = "";
        HidCostWords.Value = "";
        txtcasheet.Value = "";
        txtAlcoholDrug.Text = "";


        DdlFamilyCardType.ClearSelection();
        DdlFamilyType.ClearSelection();
        // DdlVillage.ClearSelection();
        CBLAnesthesiaType.ClearSelection();
        CBLIllnessReasons.ClearSelection();

        Txtdutydoctor.Value = "";
        Txtnursingcharges.Value = "";
        txticucharge.Value = "";
        txtmedicine.Value = "";
        txticharge.Value = "";
        TxtSurgeonCharges.Value = "";
        TxtAsstSurgeon.Value = "";
        TxtAnesthesia.Value = "";
        txtexpen.Value = "";
        TxtImplantCharge.Value = "";
        TxtConsumables.Value = "";
        TxtDiet.Text = "";
        TxtBedsidecharges.Value = "";


        TxtPackage1.Text = "";
        TxtSelrate1.Value = "";
        TxtHidRebind1.Value = "";
        DdlPackageRat1.Items.Clear();

        TxtPackage2.Text = "";
        TxtSelrate2.Value = "";
        TxtHidRebind2.Value = "";
        DdlPackageRat2.Items.Clear();

        TxtPackage3.Text = "";
        TxtSelrate3.Value = "";
        TxtHidRebind3.Value = "";
        DdlPackageRat3.Items.Clear();

        TxtPackage4.Text = "";
        TxtSelrate4.Value = "";
        TxtHidRebind4.Value = "";
        DdlPackageRat4.Items.Clear();
        TxtPackage6.Text = "";
        TxtSelrate6.Value = "";
        TxtHidRebind6.Value = "";
        DdlPackageRat5.Items.Clear();

        TxtPackage7.Text = "";
        TxtSelrate7.Value = "";
        TxtHidRebind7.Value = "";
        DdlPackageRat6.Items.Clear();

        TxtPackage8.Text = "";
        TxtSelrate8.Value = "";
        TxtHidRebind8.Value = "";
        DdlPackageRat8.Items.Clear();

        TxtPackage9.Text = "";
        TxtSelrate9.Value = "";
        TxtHidRebind9.Value = "";
        DdlPackageRat9.Items.Clear();

        TxtPackage10.Text = "";
        TxtSelrate10.Value = "";
        TxtHidRebind10.Value = "";
        DdlPackageRat10.Items.Clear();

        TxtCancer.Text = "";
        TxtEpilepsy.Text = "";
        TxtSmoking.Text = "";
        TxtArthritis.Text = "";

        TxtCNS.Text = "";
        Txtpulse.Text = "";
        RadEpilepsy.ClearSelection();
        RadEpilepsy.Items[2].Selected = true;

        RadArthritis.ClearSelection();
        RadArthritis.Items[2].Selected = true;

        RadCancer.ClearSelection();
        RadCancer.Items[2].Selected = true;

        rbPredis.ClearSelection();
        rbPredis.Items[2].Selected = true;
        rbHT.ClearSelection();
        rbHT.Items[2].Selected = true;

        rbDiabetic.ClearSelection();
        rbDiabetic.Items[2].Selected = true;
        rbHeart.ClearSelection();
        rbHeart.Items[2].Selected = true;
        rbCOPD.ClearSelection();
        rbCOPD.Items[2].Selected = true;
        rbSTD.ClearSelection();
        rbSTD.Items[2].Selected = true;
        rbAsthama.ClearSelection();
        rbAsthama.Items[2].Selected = true;
        rbDiseases.ClearSelection();
        rbDiseases.Items[2].Selected = true;
        rbDrugsIntox.ClearSelection();
        rbDrugsIntox.Items[1].Selected = true;
        RadioButtonList1.ClearSelection();
        RadioButtonList1.Items[1].Selected = true;
        rbDocCer.ClearSelection();
        rbDocCer.Items[1].Selected = true;

        TxtDistrict.Text = "";
        TxtState.Text = "";

    }

    private void fillZone()
    {
        ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;
        MasterVillageBAL objMasterVillageBAL = new MasterVillageBAL();
        MasterCardBAL objMasterCardBAL = new MasterCardBAL();
        FamilyMasterBAL objFamilyMasterBAL = new FamilyMasterBAL();
        try
        {
            DDLtpaZone.Items.Clear();
            Session["providercode"] = DdlProvider.SelectedValue;
            string payercode = DdlProvider.SelectedValue;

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
                TxtVillage.Visible = true;
                TR_Village.Visible = true;
            }
            else
            {
                TxtVillage.Visible = false;
                TR_Village.Visible = false;
            }

            bool flag = false;

            cachekey = entitycode + "EnablePayerCardType";
            if (Cache[cachekey] == null || family_value == 1)
            {
                if (txtScheme.Value.Contains("Yashaswini") || hidScheme.Value.ToString() == "130543")
                {
                    cachekey = "Yesh_001" + "EnablePayerCardType";
                    objMasterCardBAL.GetCardType("Yesh_001");
                }
                else
                {
                    objMasterCardBAL.GetCardType(entitycode);
                }

            }
            string cardtypeenable = Convert.ToString(Cache[cachekey]);
            if (cardtypeenable == "Y")
            {
                DdlFamilyCardType.Visible = true;
                TR_familyType.Visible = true;
                flag = true;
                cachekey = entitycode + "_PayerCardType";
                if (Cache[cachekey] == null || family_value == 1)
                {
                    if (txtScheme.Value.Contains("Yashaswini") || hidScheme.Value.ToString() == "130543")
                    {
                        cachekey = "Yesh_001" + "_PayerCardType";
                        objMasterCardBAL.GetCardType("Yesh_001");
                    }
                    else
                    {
                        objMasterCardBAL.GetCardType(entitycode);
                    }

                }
                dt = (DataTable)Cache[cachekey];
                DdlFamilyCardType.DataSource = dt;
                DdlFamilyCardType.DataTextField = Convert.ToString(dt.Columns[1]);
                DdlFamilyCardType.DataValueField = Convert.ToString(dt.Columns[0]);
                DdlFamilyCardType.DataBind();

                DdlFamilyCardType.Items.Insert(0, "Select CardType");
                DdlFamilyCardType.Items[0].Value = "0";

            }
            else
            {
                DdlFamilyCardType.Visible = false;
            }

            cachekey = entitycode + "EnablePayerFamilyType";
            if (Cache[cachekey] == null || family_value == 1)
            {
                if (txtScheme.Value.Contains("Yashaswini") || hidScheme.Value.ToString() == "130543")
                {
                    cachekey = "Yesh_001" + "EnablePayerFamilyType";
                    objFamilyMasterBAL.GetFamilyType("Yesh_001");
                }
                else
                {
                    objFamilyMasterBAL.GetFamilyType(entitycode);
                }
            }
            cardtypeenable = Convert.ToString(Cache[cachekey]);
            if (cardtypeenable == "Y")
            {
                DdlFamilyType.Visible = true;
                TR_familyType.Visible = true;
                flag = true;
                cachekey = entitycode + "_PayerFamilyType";
                if (Cache[cachekey] == null || family_value == 1)
                {
                    if (txtScheme.Value.Contains("Yashaswini") || hidScheme.Value.ToString() == "130543")
                    {
                        cachekey = "Yesh_001" + "_PayerFamilyType";
                        objFamilyMasterBAL.GetFamilyType("Yesh_001");
                    }
                    else
                    {
                        objFamilyMasterBAL.GetFamilyType(entitycode);
                    }
                }
                dt = (DataTable)Cache[cachekey];
                //Added By Vignesh {Show Only APL & BPL [10-Dec-2024]}
                try
                {
                    DataTable DtFiltered = dt.Clone();
                    var filteredRows = from row in dt.AsEnumerable()
                                       where new[] { "APL", "BPL" }.Contains(row.Field<string>("FAMILYNAME"))
                                       select row;
                    foreach (var row in filteredRows)
                    {
                        DtFiltered.ImportRow(row); // Use ImportRow to add the filtered rows
                    }
                    DdlFamilyType.DataSource = DtFiltered;
                    DdlFamilyType.DataTextField = Convert.ToString(DtFiltered.Columns[1]);
                    DdlFamilyType.DataValueField = Convert.ToString(DtFiltered.Columns[0]);
                    DdlFamilyType.DataBind();

                    DdlFamilyType.Items.Insert(0, "Select Family Type");
                    DdlFamilyType.Items[0].Value = "0";
                }
                catch
                {
                    DdlFamilyType.DataSource = dt;
                    DdlFamilyType.DataTextField = Convert.ToString(dt.Columns[1]);
                    DdlFamilyType.DataValueField = Convert.ToString(dt.Columns[0]);
                    DdlFamilyType.DataBind();

                    DdlFamilyType.Items.Insert(0, "Select Family Type");
                    DdlFamilyType.Items[0].Value = "0";
                }
            }
            else
            {
                DdlFamilyType.Visible = false;
            }

            if (flag == false)
            {
                TR_familyType.Visible = false;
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

    private void GetAffiliatedProvider()
    {
        DataTable AffInsDT = null;
        DataTable getAffTPAdT = null;
        objNewEntityBAL = new NewEntityBAL();
        string TPACodeY = "";
        try
        {

            string entitycode = Session["entitycode"].ToString();
            string keyEntityCodeCahe = entitycode + "_AFF";

            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            getAffTPAdT = new DataTable();
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffTPAdT;
            DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "Select TPA");
            DdlProvider.Items[0].Value = "0";

            if (DdlProvider.Items.Count < 3)
            {
                DdlProvider.ClearSelection();
                DdlProvider.Enabled = false;
                DdlProvider.SelectedIndex = 1;
                fillPayerDistrict();

            }
            // FillScheme();
            fillZone();

            if (Request.QueryString["TPACodeY"] != null)
            {
                TPACodeY = Convert.ToString(Request.QueryString["TPACodeY"]);

                if (DdlProvider.Items.FindByValue(TPACodeY) != null)
                {
                    DdlProvider.ClearSelection();
                    DdlProvider.Items.FindByValue(TPACodeY).Selected = true;
                    DdlProvider.Enabled = false;
                    fillPayerDistrict();
                    fillZone();
                }
            }
            else
            {
                TPACodeY = DdlProvider.SelectedItem.Value.ToString();
            }




        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
            if (AffInsDT != null) AffInsDT.Dispose();
            objNewEntityBAL = null;
        }
    }

    private bool Check_PackageRateAvailable(string payercode, string providercode, string schemeid)
    {
        objPackageBAL = new PackageBAL();
        bool flag = false;
        try
        {
            flag = objPackageBAL.Check_PackageRateAvailable(payercode, providercode, schemeid);
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            objPackageBAL = null;
        }
        return flag;
    }

    private void DisableLiasonOfficeControl()
    {
        txtpname.Disabled = true;
        txtcorporate.Enabled = false;
        txtage.Disabled = true;
        DDlage.Enabled = false;

        ddlsex.Enabled = false;
        txtEmpName.Disabled = true;
        DdlProvider.Enabled = false;
        DDLtpaZone.Enabled = false;

        txtpolno.Disabled = true;
        txttpaid.Disabled = true;
        DdlMembCategory.Enabled = false;
        DdlRelation.Enabled = false;

        txtcardtype.Enabled = false;
        txtEmpID.Disabled = true;
        txtCardIssueDate.Disabled = true;
        TxtPrmNum.Enabled = false;

        txtDateReportingNWH.Disabled = true;
        ddlMaritalStatus.Enabled = false;
        ddlChildYesNo.Enabled = false;
        txtDateOfBirth.Disabled = true;

        TxtPatOccupation.Disabled = true;
        TxtEmpOccupation.Disabled = true;
        TxtPhone.Disabled = true;
        TxtMainMemIncome.Disabled = true;

        txtmobile.Disabled = true;
        TXTIPNum.Disabled = true;
        DdlFamilyType.Enabled = false;
        DdlFamilyCardType.Enabled = false;

        txtaddr.Disabled = true;
        txtmail.Disabled = true;
        TxtVillage.Enabled = false;
        CityTB.Enabled = false;

        TxtDistrict.Enabled = false;
        TxtState.Enabled = false;
        CountryTB.Enabled = false;
        PostalCodeTB.Enabled = false;

        TxtEmployerVillage.Enabled = false;
        TxtEmployerTaluk.Enabled = false;
        DdlInsComp.Enabled = false;
        TxtEmployerDistrict.Enabled = false;

        ddlReferrer.Enabled = false;
        txtreferaldate.Disabled = true;
        TxtReferalId.Enabled = false;
        txtReferrerRemarks.Enabled = false;
        ddlDistrict.Enabled = false;
        ddlTaluk.Enabled = false;
        rbScanType.Enabled = false;
        ImgbtnKutumba.Enabled = false;
        rblIPOP.Enabled = false;
    }

    private void PreauthLiasonOfficerInfo(string refno)
    {
        DataTable dt = null;
        try
        {
            //bindscheme();
            dt = new DataTable();
            ObjPreAuthBAL = new PreAuthBAL();
            dt = ObjPreAuthBAL.PreauthLiasonOfficerInfo(refno);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                LBLRefId.Text = refno;
                txtpname.Value = dr["PATIENT_NAME"].ToString();
                txttpaid.Value = dr["PR_TPAID"].ToString();


                string gender = dr["GENDER"].ToString();
                //if (dr["GENDER"].ToString() == "M")
                //    ddlsex.Items.FindByText("Male").Selected = true;
                //else
                //    ddlsex.Items.FindByText("Female").Selected = true;
                //if (dr["AGE_Time"].ToString().Length > 0)
                //{
                //    DDlage.Items.FindByValue(dr["AGE_Time"].ToString()).Selected = true;
                //}

                if (gender.Equals("M"))
                {
                    TRMAT0.Visible = false;
                    TRMAT1.Visible = false;
                    TRMAT2.Visible = false;
                    TRMAT3.Visible = false;
                }
                else if (gender.Equals("F"))
                {
                    TRMAT0.Visible = false;
                    TRMAT1.Visible = false;
                    TRMAT2.Visible = false;
                    TRMAT3.Visible = false;
                }

                if (Convert.ToString(dr["isCovidCase"]) == "1")
                {
                    txtCovidRefId.Text = Convert.ToString(dr["COVID_Ref_Id"]);
                    txtNatIdType.Text = Convert.ToString(dr["National_Identity_Type"]);
                    txtNatIdNo.Text = Convert.ToString(dr["National_Identity_No"]);
                    hdn_isCovid.Value = Convert.ToString(dr["IsCovidCase"]);
                    hdnfmsdoa.Value = Convert.ToString(dr["doa"]);
                    divCovid.Visible = true;
                    lblCovid.Visible = true;
                    string DraftStatus = Convert.ToString(Request.QueryString["DraftStatus"]);
                    hdn_DraftStatus.Value = DraftStatus;
                    UpdatePanel76.Update();
                }
                else
                {
                    divCovid.Visible = false;
                    UpdatePanel76.Update();
                }
                txtReferredFm.Text = dr["ORS_REFERED_FROM_HOSP"].ToString();
                txtEmpName.Value = dr["FAMILY_HEAD_NAME"].ToString();
                rbScanType.SelectedValue = dr["SCAN_TYPE"].ToString();
                ddlDistrict.SelectedValue = dr["PATIENT_DISTRICT"].ToString();
                //  DdlProvider.ClearSelection();
                // DdlProvider.Items.FindByValue(Convert.ToString(dr["TPA_CODE"])).Selected = true;
                string TPACodeY = Convert.ToString(dr["TPA_CODE"]);
                ViewState["TPACODE"] = Convert.ToString(dr["TPA_CODE"]);
                hidScheme.Value = Convert.ToString(dr["SCHEMEID"]);
                if (hidScheme.Value == "130561")
                {
                    lblBen.Text = "NHM Share";
                }

                //added on 24-06-2022

                if (dr["IsAccidentVictims"].ToString().Equals("1"))
                {
                    chkbxAccidentVictims.Checked = true;
                    hdnaccidentVictims.Value = "1";
                    TrAccidentvictims.Visible = true;
                    chkbxAccidentVictims.Visible = true;
                    chkbxAccidentVictims.Enabled = false;

                }//ended
                if (dr["IsAcidVictim"].ToString().Equals("1"))
                {
                    chkbxAcidVictims.Checked = true;
                    hdnAcidVictim.Value = "1";
                    TrAcidVictim.Visible = true;
                    chkbxAcidVictims.Visible = true;
                    chkbxAcidVictims.Enabled = false;

                }
                fillcategory1(TPACodeY);
                fillcategory2(TPACodeY);
                fillcategory3(TPACodeY);
                fillcategory4(TPACodeY);
                fillcategory5(TPACodeY);
                fillcategory6(TPACodeY);
                fillcategory7(TPACodeY);
                fillcategory8(TPACodeY);
                fillcategory9(TPACodeY);
                fillcategory10(TPACodeY);
                CustomizeLabelText(TPACodeY);
                fillZone();

                txtpolno.Value = Convert.ToString(dr["FAMILY_CARD_NO"]);
                txtAbhaaddress.Value = Convert.ToString(dr["ABHA_ADDRESS"]);
                txtAbhanumber.Value = Convert.ToString(dr["ABHA_ID"]);
                FillHealthCAmpDetails(txttpaid.Value);

                // DdlMembCategory.SelectedItem.Text = Convert.ToString(dr["CASTE"]);
                //  DdlRelation.ClearSelection();
                //if (dr["RELATION_WITH_HEAD"].ToString().Length > 2)
                //{
                //    DdlRelation.Items.FindByText(Convert.ToString(dr["RELATION_WITH_HEAD"])).Selected = true;
                //}
                txtCardIssueDate.Value = Convert.ToString(dr["CARD_ISSUE_DATE"]);
                txtDateReportingNWH.Value = Convert.ToString(dr["DATE_REPORTING_NWH"]);

                // ddlChildYesNo.ClearSelection();
                //if (dr["IS_CHILD"].ToString() == "1" || dr["IS_CHILD"].ToString() == "True")
                //    ddlChildYesNo.Items.FindByValue("Y").Selected = true;
                //else
                //    ddlChildYesNo.Items.FindByValue("N").Selected = true;
                //   txtDateOfBirth.Value = Convert.ToString(dr["DATE_OF_BIRTH"]);
                Txt_FamilyHeadDob.Value = Convert.ToString(dr["FAMILYHEAD_DOB"]);

                //txtage.Value = dr["AGE"].ToString();
                //if (hidScheme.Value == "119735")
                //{
                //    if (string.IsNullOrEmpty(txtage.Value))
                //    {
                //        if (!string.IsNullOrEmpty(txtDateOfBirth.Value))
                //        {
                //            DateTime dateofbirth;
                //            string format = "dd/MM/yyyy";

                //            try
                //            {
                //                dateofbirth = Convert.ToDateTime(txtDateOfBirth.Value);
                //            }
                //            catch (Exception ex)
                //            {
                //                string[] split = txtDateOfBirth.Value.Split('/');
                //                string date = string.Empty;
                //                if (split.Length > 1)
                //                {
                //                    date = split[2] + "/" + split[1] + "/" + split[0];
                //                }
                //                dateofbirth = Convert.ToDateTime(date);
                //            }


                //            DateTime today = DateTime.Today;
                //            int age = today.Year - dateofbirth.Year;
                //            if (age > 0)
                //                txtage.Value = Convert.ToString(age);
                //        }
                //    }
                //}
                txtmobile.Value = Convert.ToString(dr["MOBILE"]);
                //  ddlMaritalStatus.ClearSelection();
                //  ddlMaritalStatus.SelectedItem.Text = Convert.ToString(dr["MARITAL_STATUS"]);

                TXTIPNum.Value = Convert.ToString(dr["PATIENT_IP_NO"]);
                txtaddr.Value = Convert.ToString(dr["ADDRESS"]);
                txtmail.Value = Convert.ToString(dr["EMAIL"]);
                TxtVillage.Text = Convert.ToString(dr["PATIENT_VILLAGE"]);

                TxtDistrict.Text = Convert.ToString(dr["PATIENT_DISTRICT"]);
                TxtState.Text = Convert.ToString(dr["PATIENT_STATE"]);
                PostalCodeTB.Text = Convert.ToString(dr["PINCODE"]);
                //DdlInsComp.ClearSelection();
                //if (dr["INSURANCE_COMP_CODE"].ToString().Trim().Length > 0)
                //{
                //    DdlInsComp.Items.FindByValue(dr["INSURANCE_COMP_CODE"].ToString()).Selected = true;
                //}

                CityTB.Text = Convert.ToString(dr["PATIENT_TALUK"]);
                CountryTB.Text = dr["PATIENT_COUNTRY"].ToString();
                //ddlReferrer.ClearSelection();
                //try
                //{
                //    if (dr["REFERAL_TYPE"].ToString().Length > 0)
                //        ddlReferrer.Items.FindByValue(dr["REFERAL_TYPE"].ToString()).Selected = true;
                //}
                //catch (Exception Ex)
                //{
                //    //if (dr["REFERAL_TYPE"].ToString().Length > 0)
                //    //{
                //    //    if (ddlReferrer.Items.FindByText(dr["REFERAL_TYPE"].ToString().ToUpper()) != null)
                //    //    {
                //    //        ddlReferrer.Items.FindByText(dr["REFERAL_TYPE"].ToString().ToUpper()).Selected = true;
                //    //    }
                //    //    else
                //    //    {
                //    //        ddlReferrer.Enabled = true;
                //    //    }

                //    //}
                //}
                txtreferaldate.Value = Convert.ToString(dr["DATE_OF_REFERAL"]);
                TxtReferalId.Text = Convert.ToString(dr["REFERAL_ID"]);

                txtReferrerRemarks.Text = Convert.ToString(dr["REFERRER_REMARKS"]);

                //DdlFamilyCardType.Text = dr["FAMILY_CARD_TYPE"].ToString();

                if (Convert.ToString(dr["UPLOAD_FILE1"]).Length > 3)
                {
                    File1.Enabled = false;
                    txtremark1.Text = Convert.ToString(dr["UPLOAD_FILE1_REMARKS"]);
                    txtremark1.Enabled = false;
                    lbFile1.Visible = true;
                    lbFile1.Text = Convert.ToString(dr["UPLOAD_FILE1"]);
                }
                if (dr["UPLOAD_FILE2"].ToString().Length > 3)
                {
                    File2.Enabled = false;
                    txtremark2.Text = Convert.ToString(dr["UPLOAD_FILE2_REMARKS"]);
                    txtremark2.Enabled = false;
                    lbFile2.Visible = true;
                    lbFile2.Text = Convert.ToString(dr["UPLOAD_FILE2"]);
                }

                Hid_PatientPhoto.Value = dr["PATIENT_PHOTO"].ToString();      // For displaying patient photo newly added

                txtScheme.Value = Convert.ToString(dr["HEALTHSCHEME"]);
                txtDepartment.Value = Convert.ToString(dr["DEPARTMENT"]);
                txtDesignation.Value = Convert.ToString(dr["DESIGNATION"]);
                txtBasicpay.Value = Convert.ToString(dr["BASICPAY"]);
                txtUID.Value = Convert.ToString(dr["UID_NUMBER"]);
                hidKGId.Value = Convert.ToString(dr["KGID"]);
                if (txtScheme.Value.Contains("Jyothi Sanjeevini") || txtScheme.Value.Contains("Hutti Suvarna Arogya Yojane"))
                {
                    tblJSS.Visible = true;
                    Tr_Familyhead.Visible = true;
                    ddlRoomType.Enabled = false;
                    ddlRoomType.ClearSelection();
                    ddlRoomType.Items.FindByText(dr["Entitled_Facility"].ToString()).Selected = true;
                    //LblTpaid_H.Text= "KGID No";
                }
                else if (txtScheme.Value.Contains("Vajpayee Arogyashree"))
                {
                    //ddlRoomType.Items.FindByValue("0").Selected = true;
                    //ddlRoomType.Items.FindByValue("0").Enabled = false;
                }
                else if (txtScheme.Value.Contains("Rajiv Arogya Bhagya"))
                {
                    RAB_Fileds.Visible = true;
                }
                if (txtScheme.Value.Contains("Yashaswini") || hidScheme.Value.ToString() == "130543")
                {
                    lblyaswani.Text = "YESHASVINI UHID NO";
                    hidKGId.Value = Convert.ToString(dr["Yashwani_uhid"]);
                    Label1.Text = "Patient IP No. / OP No.";
                    family_value = 1;
                    fillZone();
                }
                else if (hidScheme.Value.ToString() == "130555")
                {
                    lblyaswani.Text = "ARKID NO";
                    hidKGId.Value = Convert.ToString(dr["Yashwani_uhid"]);
                    Label1.Text = "Patient IP No.";
                }
                else if (hidScheme.Value.ToString() == "130557")
                {
                    lblyaswani.Text = "BR ID";
                    hidKGId.Value = Convert.ToString(dr["KGID"]);
                    txtBasicpay.Value = "";
                }
                else
                {
                    lblyaswani.Text = "KGID NO";
                    hidKGId.Value = Convert.ToString(dr["KGID"]);
                    Label1.Text = "Patient IP No.";

                }
                DDLtpaZone.ClearSelection();
                DDLtpaZone.SelectedItem.Text = Convert.ToString(dr["PAYER_ZONE"]);
                DdlFamilyType.ClearSelection();
                if (dr["FAMILY_TYPE"].ToString().Trim().Length > 0)
                    DdlFamilyType.Items.FindByText(dr["FAMILY_TYPE"].ToString()).Selected = true;
                //DdlFamilyType.Text = dr["FAMILY_TYPE"].ToString();
                DdlFamilyCardType.ClearSelection();
                if (dr["FAMILY_CARD_TYPE"].ToString().Trim().Length > 0)
                    DdlFamilyCardType.Items.FindByText(dr["FAMILY_CARD_TYPE"].ToString()).Selected = true;

                if (!string.IsNullOrEmpty(Convert.ToString(dr["RELATION_WITH_HEAD"])))
                    DdlRelation.SelectedItem.Text = Convert.ToString(dr["RELATION_WITH_HEAD"]);
                if (!string.IsNullOrEmpty(Convert.ToString(dr["PATIENT_TALUK"])))
                    ddlTaluk.SelectedItem.Text = dr["PATIENT_TALUK"].ToString();
                if (!string.IsNullOrEmpty(Convert.ToString(dr["CASTE"])))
                    DdlMembCategory.SelectedItem.Text = Convert.ToString(dr["CASTE"]);
                if (!string.IsNullOrEmpty(Convert.ToString(dr["AGE"])))
                    txtage.Value = dr["AGE"].ToString();
                if (!string.IsNullOrEmpty(Convert.ToString(dr["DATE_OF_BIRTH"])))
                    txtDateOfBirth.Value = Convert.ToString(dr["DATE_OF_BIRTH"]);
                if (!string.IsNullOrEmpty(Convert.ToString(dr["FAMILY_CARD_NO"])))
                    txtFamilyCardNo.Value = Convert.ToString(dr["FAMILY_CARD_NO"]);
                if (!string.IsNullOrEmpty(Convert.ToString(dr["MARITAL_STATUS"])))
                    ddlMaritalStatus.SelectedItem.Text = Convert.ToString(dr["MARITAL_STATUS"]);
                try
                {
                    //showPatientPhoto(refno, Hid_PatientPhoto.Value);
                }// For displaying patient photo newly added
                catch (Exception ex)
                {

                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    private void FillRereralDetails()
    {
        DataTable dt = null;
        try
        {
            objReferralTypeMasterBAL = new ReferralTypeMasterBAL();
            dt = new DataTable();
            dt = objReferralTypeMasterBAL.GetAllReferralTypes();
            ddlReferrer.DataSource = dt;
            ddlReferrer.DataTextField = dt.Columns[1].ToString();
            ddlReferrer.DataValueField = dt.Columns[0].ToString();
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

    private void Download_Click(string filename)
    {
        System.IO.FileInfo outFile = fBAL.downloadFiles(preauth_filepath, filename);   //added by Karthick on 15-12-2014 - file upload download
        if (outFile != null)
        {
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=" + outFile.Name);
            Response.AddHeader("Content-Length", outFile.Length.ToString());
            Response.ContentType = "application/octet-stream";
            Response.TransmitFile(outFile.FullName);
            Response.End();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server!!');", true);
        }
    }

    private bool validateRelatedPreauthRenNo()
    {
        bool isValid = true;
        objHelperBAL = new HelperBAL();
        if (txtRelatedRefNo.Text.Trim().Length == 0)
        {
            MessageLBL.Text = "Please Enter Earlier Related Preauth Ref. No. !!";
            txtRelatedRefNo.Focus();
            isValid = false;
        }
        else if (txtRelatedRefNo.Text.Trim().Length < 5 || txtRelatedRefNo.Text.Trim().Length > 30)
        {
            MessageLBL.Text = "Please Enter Valid Earlier Related Preauth Ref. No. !!";
            txtRelatedRefNo.Focus();
            isValid = false;
        }
        else if (objHelperBAL.CheckBlackList(txtRelatedRefNo.Text))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Earlier Related Preauth Ref. No. ');", true);
            txtRelatedRefNo.Focus();
            isValid = false;
        }
        return isValid;
    }

    private void FillPreauthEarlierRefno(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            ObjPreAuthBAL = new PreAuthBAL();
            dt = ObjPreAuthBAL.FillPreauthEarlierRefno(refno);
            ViewState["TBL_REL_REFNO"] = dt;
            if (dt.Rows.Count > 0)
            {
                GV_RelRefNo.Visible = true;
                GV_RelRefNo.DataSource = dt;
                GV_RelRefNo.DataBind();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void ManageControlVisible()
    {
        TR_PolicyProduct.Visible = false;
        TD_Corporate_lbl.Visible = false;
        TD_Corporate_Val.Visible = false;
        TR_Diff1.Visible = false;

        TR_Diff2.Visible = false;
        TR_DutyDrChg.Visible = false;
        Tr_RoomChg.Visible = false;
        TR_medicineChg.Visible = false;

        TR_SurgeonChg.Visible = false;
        TR_AnethesiaChg.Visible = false;
        TR_ImplantName.Visible = false;
        TR_ConSumeChg.Visible = false;

        TR_BedSideChg.Visible = false;
    }

    private void CustomizeLabelText(string TPACodeY)
    {
        try
        {
            objWebFormMasterBAL = new WebFormMasterBAL();
            objLabelTextMasterBAL = new LabelTextMasterBAL();
            string formid = objWebFormMasterBAL.GetFormID("preauthreqy.aspx", "cghs/");
            if (formid.Length > 3)
            {
                string cachkey = "LabelText_" + formid + "_" + TPACodeY;
                if (HttpRuntime.Cache[cachkey] == null)
                {
                    objLabelTextMasterBAL.GetLabelTextCache(formid, TPACodeY);
                }
                DataTable dt = (DataTable)HttpRuntime.Cache[cachkey];
                if (dt.Rows.Count > 0)
                {

                    foreach (Control ctrl in this.Page.Controls)
                    {
                        if (ctrl is HtmlForm)
                        {
                            foreach (Control ctrl1 in ctrl.Controls)
                            {
                                if (ctrl1 is Label)
                                {
                                    DataRow[] dr = dt.Select(" WEBCONTROLID = '" + ctrl1.ID + "'");
                                    if (dr.Length > 0)
                                    {
                                        DataRow row = dr[0];
                                        ((Label)(ctrl1)).Text = Convert.ToString(row["CONTROLIDTEXT"]);
                                    }
                                }
                                else if (ctrl1 is HtmlTableRow)
                                {
                                    foreach (Control ctrl2 in ctrl1.Controls)
                                    {
                                        if (ctrl2 is HtmlTableCell)
                                        {
                                            foreach (Control ctrl3 in ctrl2.Controls)
                                            {
                                                if (ctrl3 is Label)
                                                {
                                                    DataRow[] dr = dt.Select(" WEBCONTROLID = '" + ctrl3.ID + "'");
                                                    if (dr.Length > 0)
                                                    {
                                                        DataRow row = dr[0];
                                                        ((Label)(ctrl3)).Text = Convert.ToString(row["CONTROLIDTEXT"]);
                                                    }
                                                }
                                            }
                                        }
                                    }

                                }
                                else if (ctrl1 is UpdatePanel)
                                {
                                    foreach (Control ctrl2 in ctrl1.Controls)
                                    {
                                        if (ctrl2 is Control)
                                        {
                                            foreach (Control ctrl3 in ctrl2.Controls)
                                            {
                                                if (ctrl3 is HtmlTableRow)
                                                {
                                                    foreach (Control ctrl4 in ctrl3.Controls)
                                                    {
                                                        if (ctrl4 is HtmlTableCell)
                                                        {
                                                            foreach (Control ctrl5 in ctrl4.Controls)
                                                            {
                                                                if (ctrl5 is Label)
                                                                {
                                                                    DataRow[] dr = dt.Select(" WEBCONTROLID = '" + ctrl5.ID + "'");
                                                                    if (dr.Length > 0)
                                                                    {
                                                                        DataRow row = dr[0];
                                                                        ((Label)(ctrl5)).Text = Convert.ToString(row["CONTROLIDTEXT"]);
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }

                                }
                            }

                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }

    }

    private void fillpackage1grid()
    {
        string tpacode = "";
        string packagename = "";
        DataTable dt = null;
        DataTable dt1 = null;
        PreAuthBAL objPreAuthBAL = null;
        try
        {
            dt = new DataTable();
            objPreAuthBAL = new PreAuthBAL();
            tpacode = DdlProvider.SelectedValue;
            packagename = TxtPackage.Text.Trim();
            dt = objPreAuthBAL.fillpackagegridview(tpacode, packagename);
            if (dt.Rows.Count > 0)
            {
                GV_Investigation1.DataSource = dt;
                GV_Investigation1.DataBind();
                GV_Investigation1.Visible = true;
            }
            else
            {
                GV_Investigation1.DataSource = dt1;
                GV_Investigation1.DataBind();
            }
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void fillpackage2grid()
    {
        string tpacode = "";
        string packagename1 = "";
        DataTable dt = null;
        DataTable dt1 = null;
        PreAuthBAL objPreAuthBAL = null;
        try
        {
            dt = new DataTable();
            objPreAuthBAL = new PreAuthBAL();
            tpacode = DdlProvider.SelectedValue;
            packagename1 = TxtPackage1.Text.Trim();
            dt = objPreAuthBAL.fillpackagegridview(tpacode, packagename1);
            if (dt.Rows.Count > 0)
            {
                GV_Investigation2.DataSource = dt;
                GV_Investigation2.DataBind();
            }
            else
            {
                GV_Investigation2.DataSource = dt1;
                GV_Investigation2.DataBind();
            }
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void fillpackage3grid()
    {
        string tpacode = "";
        string packagename3 = "";
        DataTable dt = null;
        DataTable dt1 = null;
        PreAuthBAL objPreAuthBAL = null;
        try
        {
            dt = new DataTable();
            objPreAuthBAL = new PreAuthBAL();
            tpacode = DdlProvider.SelectedValue;
            packagename3 = TxtPackage2.Text.Trim();
            dt = objPreAuthBAL.fillpackagegridview(tpacode, packagename3);
            if (dt.Rows.Count > 0)
            {
                GV_Investigation3.DataSource = dt;
                GV_Investigation3.DataBind();
            }
            else
            {
                GV_Investigation3.DataSource = dt1;
                GV_Investigation3.DataBind();
            }
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void fillpackage4grid()
    {
        string tpacode = "";
        string packagename4 = "";
        DataTable dt = null;
        DataTable dt1 = null;
        PreAuthBAL objPreAuthBAL = null;
        try
        {
            dt = new DataTable();
            objPreAuthBAL = new PreAuthBAL();
            tpacode = DdlProvider.SelectedValue;
            packagename4 = TxtPackage3.Text.Trim();
            dt = objPreAuthBAL.fillpackagegridview(tpacode, packagename4);
            if (dt.Rows.Count > 0)
            {
                GV_Investigation4.DataSource = dt;
                GV_Investigation4.DataBind();
            }
            else
            {
                GV_Investigation4.DataSource = dt1;
                GV_Investigation4.DataBind();
            }
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void fillpackage5grid()
    {
        string tpacode = "";
        string packagename5 = "";
        DataTable dt = null;
        DataTable dt1 = null;
        PreAuthBAL objPreAuthBAL = null;
        try
        {
            dt = new DataTable();
            objPreAuthBAL = new PreAuthBAL();
            tpacode = DdlProvider.SelectedValue;
            packagename5 = TxtPackage4.Text.Trim();
            dt = objPreAuthBAL.fillpackagegridview(tpacode, packagename5);
            if (dt.Rows.Count > 0)
            {
                GV_Investigation5.DataSource = dt;
                GV_Investigation5.DataBind();
            }
            else
            {
                GV_Investigation5.DataSource = dt1;
                GV_Investigation5.DataBind();
            }
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void InsertPackageInvestigations(string reff_no, GridView gdv, string packagename)
    {
        int HID = 0;
        try
        {
            HID = 1;
            ObjPreAuthBAL = new PreAuthBAL();
            DataTable dtpackage = new DataTable();
            dtpackage.Columns.Add("PREOPINVESTIGATION");
            dtpackage.Columns.Add("POSTOPINVESTIGATION");
            foreach (GridViewRow gRow in gdv.Rows)
            {
                DataRow dr = dtpackage.NewRow();
                if (gRow.Cells[0].Text.Trim().ToString().Contains("&nbsp;"))
                {
                    dr["PREOPINVESTIGATION"] = gRow.Cells[0].Text.Trim().ToString().Replace("&nbsp;", "");
                }
                else
                {
                    dr["PREOPINVESTIGATION"] = gRow.Cells[0].Text.Trim().ToString();
                }
                if (gRow.Cells[1].Text.Trim().ToString().Contains("&nbsp;"))
                {
                    dr["POSTOPINVESTIGATION"] = gRow.Cells[1].Text.Trim().ToString().Replace("&nbsp;", "");
                }
                else
                {
                    dr["POSTOPINVESTIGATION"] = gRow.Cells[1].Text.Trim().ToString();
                }
                dtpackage.Rows.Add(dr);
            }
            ObjPreAuthBAL.SavePackagePrePostOperative(reff_no, packagename, dtpackage);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    private void InsertPackageRerequestInvestigations(string reff_no, string hid, GridView gdv, string packagename)
    {
        try
        {
            ObjPreAuthBAL = new PreAuthBAL();
            DataTable dtpackage = new DataTable();
            dtpackage.Columns.Add("PREOPINVESTIGATION");
            dtpackage.Columns.Add("POSTOPINVESTIGATION");
            foreach (GridViewRow gRow in gdv.Rows)
            {
                DataRow dr = dtpackage.NewRow();
                if (gRow.Cells[0].Text.Trim().ToString().Contains("&nbsp;"))
                {
                    dr["PREOPINVESTIGATION"] = gRow.Cells[0].Text.Trim().ToString().Replace("&nbsp;", "");
                }
                else
                {
                    dr["PREOPINVESTIGATION"] = gRow.Cells[0].Text.Trim().ToString();
                }
                if (gRow.Cells[1].Text.Trim().ToString().Contains("&nbsp;"))
                {
                    dr["POSTOPINVESTIGATION"] = gRow.Cells[1].Text.Trim().ToString().Replace("&nbsp;", "");
                }
                else
                {
                    dr["POSTOPINVESTIGATION"] = gRow.Cells[1].Text.Trim().ToString();
                }
                dtpackage.Rows.Add(dr);
            }
            ObjPreAuthBAL.SavePackageRerequestPrePostOperative(reff_no, hid, packagename, dtpackage);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    private void fillcategory1(string tpacode)
    {
        DataTable dt = null;
        PreAuthBAL objPreAuthBAL = null;
        objEmpanelMentMasterBAL = new EmpanelMentMasterBAL();
        try
        {
            string hospcode = Convert.ToString(Session["entitycode"]);
            dt = new DataTable();
            objPreAuthBAL = new PreAuthBAL();

            //dt = objPreAuthBAL.fillcategory(tpacode);
            dt = objEmpanelMentMasterBAL.GetEmpaneledSpeciality(hospcode, tpacode);
            if (dt.Rows.Count > 0)
            {
                ddlPkgCategory1.DataSource = dt;
                //ddlPkgCategory1.DataTextField = Convert.ToString(dt.Columns[1]);
                //ddlPkgCategory1.DataValueField = Convert.ToString(dt.Columns[0]);
                ddlPkgCategory1.DataTextField = Convert.ToString(dt.Columns["SPECIALITYNAME"]);
                ddlPkgCategory1.DataValueField = Convert.ToString(dt.Columns["SUBCATEGORYID"]);
                ddlPkgCategory1.DataBind();
            }
            ddlPkgCategory1.Items.Insert(0, "Select Category");
            ddlPkgCategory1.Items[0].Value = "Select Category";


            if (hidScheme.Value == "130562" && reqtype != "rerequest")
            {
                ddlPkgCategory1.SelectedIndex = ddlPkgCategory1.Items.IndexOf(ddlPkgCategory1.Items.FindByText("CT MRI"));
                ddlPkgCategory1_OnSelectedIndexChanged(null, null);
                ddlPkgCategory1.Enabled = false;
                txtNoOfCyclePkg1.Enabled = false;
            }

        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
    }

    private void fillcategory2(string tpacode)
    {
        DataTable dt = null;
        PreAuthBAL objPreAuthBAL = null;
        objEmpanelMentMasterBAL = new EmpanelMentMasterBAL();
        try
        {
            dt = new DataTable();
            string hospcode = Convert.ToString(Session["entitycode"]);
            objPreAuthBAL = new PreAuthBAL();
            //dt = objPreAuthBAL.fillcategory(tpacode);
            dt = objEmpanelMentMasterBAL.GetEmpaneledSpeciality(hospcode, tpacode);
            if (dt.Rows.Count > 0)
            {
                ddlPkgCategory2.DataSource = dt;
                ddlPkgCategory2.DataTextField = Convert.ToString(dt.Columns["SPECIALITYNAME"]);
                ddlPkgCategory2.DataValueField = Convert.ToString(dt.Columns["SUBCATEGORYID"]);
                ddlPkgCategory2.DataBind();
            }
            ddlPkgCategory2.Items.Insert(0, "Select Category");
            ddlPkgCategory2.Items[0].Value = "Select Category";
            //Commented By Vignesh
            //if (hidScheme.Value == "130562" && reqtype == "rerequest")
            //{
            //    ddlPkgCategory2.SelectedIndex = ddlPkgCategory1.Items.IndexOf(ddlPkgCategory1.Items.FindByText("CT MRI"));
            //    ddlPkgCategory2_OnSelectedIndexChanged(null, null);
            //    ddlPkgCategory2.Enabled = false;
            //    txtNoOfCyclePkg2.Enabled = false;
            //}
            //added on 28-06-2022
            /* if (chkbxAccidentVictims.Checked == true && reqtype != "rerequest" && ddlPkgCategory1.SelectedItem.Text == "ACCIDENT VICTIMS")
             {
                 ddlPkgCategory2.SelectedIndex = ddlPkgCategory2.Items.IndexOf(ddlPkgCategory2.Items.FindByText("ACCIDENT VICTIMS"));
                 ddlPkgCategory2_OnSelectedIndexChanged(null, null);
                 ddlPkgCategory2.Enabled = false;
             }
             else if (chkbxAccidentVictims.Checked == false)
             {
                 ddlPkgCategory2.Items.Remove(ddlPkgCategory2.Items.FindByText("ACCIDENT VICTIMS"));
             }
             //ended
             //added on 31-05-2023
             if (chkbxAcidVictims.Checked == true && reqtype != "rerequest" && ddlPkgCategory1.SelectedItem.Text == "ACID VICTIMS")
             {
                 ddlPkgCategory2.SelectedIndex = ddlPkgCategory2.Items.IndexOf(ddlPkgCategory2.Items.FindByText("ACID VICTIMS"));
                 ddlPkgCategory2_OnSelectedIndexChanged(null, null);
                 ddlPkgCategory2.Enabled = false;
             }
             else if (chkbxAcidVictims.Checked == false)
             {
                 ddlPkgCategory2.Items.Remove(ddlPkgCategory2.Items.FindByText("ACID VICTIMS"));
             }*/
            //ended

        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
    }

    private void fillcategory3(string tpacode)
    {
        DataTable dt = null;
        PreAuthBAL objPreAuthBAL = null;
        objEmpanelMentMasterBAL = new EmpanelMentMasterBAL();
        try
        {
            dt = new DataTable();
            string hospcode = Convert.ToString(Session["entitycode"]);
            objPreAuthBAL = new PreAuthBAL();
            //dt = objPreAuthBAL.fillcategory(tpacode);
            dt = objEmpanelMentMasterBAL.GetEmpaneledSpeciality(hospcode, tpacode);
            if (dt.Rows.Count > 0)
            {
                ddlPkgCategory3.DataSource = dt;
                ddlPkgCategory3.DataTextField = Convert.ToString(dt.Columns["SPECIALITYNAME"]);
                ddlPkgCategory3.DataValueField = Convert.ToString(dt.Columns["SUBCATEGORYID"]);
                ddlPkgCategory3.DataBind();
            }
            ddlPkgCategory3.Items.Insert(0, "Select Category");
            ddlPkgCategory3.Items[0].Value = "Select Category";
            //Commented By Vignesh
            //if (hidScheme.Value == "130562" && reqtype == "rerequest")
            //{
            //    ddlPkgCategory3.SelectedIndex = ddlPkgCategory1.Items.IndexOf(ddlPkgCategory1.Items.FindByText("CT MRI"));
            //    ddlPkgCategory3_OnSelectedIndexChanged(null, null);
            //    ddlPkgCategory3.Enabled = false;
            //    txtNoOfCyclePkg3.Enabled = false;
            //}
            //added on 28-06-2022
            /* if (chkbxAccidentVictims.Checked == true && reqtype != "rerequest" && ddlPkgCategory2.SelectedItem.Text == "ACCIDENT VICTIMS")
             {
                 ddlPkgCategory3.SelectedIndex = ddlPkgCategory3.Items.IndexOf(ddlPkgCategory3.Items.FindByText("ACCIDENT VICTIMS"));
                 ddlPkgCategory3_OnSelectedIndexChanged(null, null);
                 ddlPkgCategory3.Enabled = false;

             }
             else if (chkbxAccidentVictims.Checked == false)
             {
                 ddlPkgCategory3.Items.Remove(ddlPkgCategory3.Items.FindByText("ACCIDENT VICTIMS"));
             }
             //ended
             //added on 31-05-2023
             if (chkbxAcidVictims.Checked == true && reqtype != "rerequest" && ddlPkgCategory2.SelectedItem.Text == "ACID VICTIMS")
             {
                 ddlPkgCategory3.SelectedIndex = ddlPkgCategory3.Items.IndexOf(ddlPkgCategory3.Items.FindByText("ACID VICTIMS"));
                 ddlPkgCategory3_OnSelectedIndexChanged(null, null);
                 ddlPkgCategory3.Enabled = false;

             }
             else if (chkbxAcidVictims.Checked == false)
             {
                 ddlPkgCategory3.Items.Remove(ddlPkgCategory3.Items.FindByText("ACID VICTIMS"));
             }
             //ended*/

        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
    }

    private void fillcategory4(string tpacode)
    {
        DataTable dt = null;
        PreAuthBAL objPreAuthBAL = null;
        objEmpanelMentMasterBAL = new EmpanelMentMasterBAL();
        try
        {
            dt = new DataTable();
            objPreAuthBAL = new PreAuthBAL();
            string hospcode = Convert.ToString(Session["entitycode"]);
            //dt = objPreAuthBAL.fillcategory(tpacode);
            dt = objEmpanelMentMasterBAL.GetEmpaneledSpeciality(hospcode, tpacode);
            if (dt.Rows.Count > 0)
            {
                ddlPkgCategory4.DataSource = dt;
                ddlPkgCategory4.DataTextField = Convert.ToString(dt.Columns["SPECIALITYNAME"]);
                ddlPkgCategory4.DataValueField = Convert.ToString(dt.Columns["SUBCATEGORYID"]);
                ddlPkgCategory4.DataBind();
            }
            ddlPkgCategory4.Items.Insert(0, "Select Category");
            ddlPkgCategory4.Items[0].Value = "Select Category";
            //Commented By Vignesh
            //if (hidScheme.Value == "130562" && reqtype != "rerequest")
            //{
            //    ddlPkgCategory4.SelectedIndex = ddlPkgCategory1.Items.IndexOf(ddlPkgCategory1.Items.FindByText("CT MRI"));
            //    ddlPkgCategory4_OnSelectedIndexChanged(null, null);
            //    ddlPkgCategory4.Enabled = false;
            //}
            //added on 28-06-2022
            /* if (chkbxAccidentVictims.Checked == true && reqtype != "rerequest" && ddlPkgCategory3.SelectedItem.Text == "ACCIDENT VICTIMS")
             {
                 ddlPkgCategory4.SelectedIndex = ddlPkgCategory4.Items.IndexOf(ddlPkgCategory4.Items.FindByText("ACCIDENT VICTIMS"));
                 ddlPkgCategory4_OnSelectedIndexChanged(null, null);
                 ddlPkgCategory4.Enabled = false;

             }
             else if (chkbxAccidentVictims.Checked == false)
             {
                 ddlPkgCategory4.Items.Remove(ddlPkgCategory4.Items.FindByText("ACCIDENT VICTIMS"));
             }
             //ended
             //added on 31-05-2023
             if (chkbxAcidVictims.Checked == true && reqtype != "rerequest" && ddlPkgCategory3.SelectedItem.Text == "ACID VICTIMS")
             {
                 ddlPkgCategory4.SelectedIndex = ddlPkgCategory4.Items.IndexOf(ddlPkgCategory4.Items.FindByText("ACID VICTIMS"));
                 ddlPkgCategory4_OnSelectedIndexChanged(null, null);
                 ddlPkgCategory4.Enabled = false;

             }
             else if (chkbxAcidVictims.Checked == false)
             {
                 ddlPkgCategory4.Items.Remove(ddlPkgCategory4.Items.FindByText("ACID VICTIMS"));
             }
             //ended*/

        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
    }

    private void fillcategory5(string tpacode)
    {
        DataTable dt = null;
        PreAuthBAL objPreAuthBAL = null;
        try
        {
            objEmpanelMentMasterBAL = new EmpanelMentMasterBAL();
            string hospcode = Convert.ToString(Session["entitycode"]);
            dt = new DataTable();
            objPreAuthBAL = new PreAuthBAL();
            //dt = objPreAuthBAL.fillcategory(tpacode);
            dt = objEmpanelMentMasterBAL.GetEmpaneledSpeciality(hospcode, tpacode);
            if (dt.Rows.Count > 0)
            {
                ddlPkgCategory5.DataSource = dt;
                ddlPkgCategory5.DataTextField = Convert.ToString(dt.Columns["SPECIALITYNAME"]);
                ddlPkgCategory5.DataValueField = Convert.ToString(dt.Columns["SUBCATEGORYID"]);
                ddlPkgCategory5.DataBind();
            }
            ddlPkgCategory5.Items.Insert(0, "Select Category");
            ddlPkgCategory5.Items[0].Value = "Select Category";
            //Commented By Vignesh
            //if (hidScheme.Value == "130562" && reqtype != "rerequest")
            //{
            //    ddlPkgCategory1.SelectedIndex = ddlPkgCategory1.Items.IndexOf(ddlPkgCategory1.Items.FindByText("CT MRI"));
            //    ddlPkgCategory1_OnSelectedIndexChanged(null, null);
            //    ddlPkgCategory1.Enabled = false;
            //}
            ////added on 28-06-2022
            //if (chkbxAccidentVictims.Checked == true && reqtype != "rerequest" && ddlPkgCategory4.SelectedItem.Text == "ACCIDENT VICTIMS")
            //{
            //    ddlPkgCategory5.SelectedIndex = ddlPkgCategory5.Items.IndexOf(ddlPkgCategory5.Items.FindByText("ACCIDENT VICTIMS"));
            //    ddlPkgCategory5_OnSelectedIndexChanged(null, null);
            //    ddlPkgCategory5.Enabled = false;

            //}
            //else if (chkbxAccidentVictims.Checked == false)
            //{
            //    ddlPkgCategory5.Items.Remove(ddlPkgCategory5.Items.FindByText("ACCIDENT VICTIMS"));
            //}
            ////ended
            ////added on 31-05-2023
            //if (chkbxAcidVictims.Checked == true && reqtype != "rerequest" && ddlPkgCategory4.SelectedItem.Text == "ACID VICTIMS")
            //{
            //    ddlPkgCategory5.SelectedIndex = ddlPkgCategory5.Items.IndexOf(ddlPkgCategory5.Items.FindByText("ACID VICTIMS"));
            //    ddlPkgCategory5_OnSelectedIndexChanged(null, null);
            //    ddlPkgCategory5.Enabled = false;

            //}
            //else if (chkbxAcidVictims.Checked == false)
            //{
            //    ddlPkgCategory5.Items.Remove(ddlPkgCategory5.Items.FindByText("ACID VICTIMS"));
            //}
            ////ended

        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
    }
    private void fillcategory6(string tpacode)
    {
        DataTable dt = null;
        PreAuthBAL objPreAuthBAL = null;
        try
        {
            objEmpanelMentMasterBAL = new EmpanelMentMasterBAL();
            string hospcode = Convert.ToString(Session["entitycode"]);
            dt = new DataTable();
            objPreAuthBAL = new PreAuthBAL();
            //dt = objPreAuthBAL.fillcategory(tpacode);
            dt = objEmpanelMentMasterBAL.GetEmpaneledSpeciality(hospcode, tpacode);
            if (dt.Rows.Count > 0)
            {
                ddlPkgCategory6.DataSource = dt;
                ddlPkgCategory6.DataTextField = Convert.ToString(dt.Columns["SPECIALITYNAME"]);
                ddlPkgCategory6.DataValueField = Convert.ToString(dt.Columns["SUBCATEGORYID"]);
                ddlPkgCategory6.DataBind();
                ////------
                //ddlPkgCategory7.DataSource = dt;
                //ddlPkgCategory7.DataTextField = Convert.ToString(dt.Columns["SPECIALITYNAME"]);
                //ddlPkgCategory7.DataValueField = Convert.ToString(dt.Columns["SUBCATEGORYID"]);
                //ddlPkgCategory7.DataBind();
                ////---
                //ddlPkgCategory8.DataSource = dt;
                //ddlPkgCategory8.DataTextField = Convert.ToString(dt.Columns["SPECIALITYNAME"]);
                //ddlPkgCategory8.DataValueField = Convert.ToString(dt.Columns["SUBCATEGORYID"]);
                //ddlPkgCategory8.DataBind();
                ////---------
                //ddlPkgCategory9.DataSource = dt;
                //ddlPkgCategory9.DataTextField = Convert.ToString(dt.Columns["SPECIALITYNAME"]);
                //ddlPkgCategory9.DataValueField = Convert.ToString(dt.Columns["SUBCATEGORYID"]);
                //ddlPkgCategory9.DataBind();
                ////---------
                //ddlPkgCategory10.DataSource = dt;
                //ddlPkgCategory10.DataTextField = Convert.ToString(dt.Columns["SPECIALITYNAME"]);
                //ddlPkgCategory10.DataValueField = Convert.ToString(dt.Columns["SUBCATEGORYID"]);
                //ddlPkgCategory10.DataBind();
            }
            ddlPkgCategory6.Items.Insert(0, "Select Category");
            ddlPkgCategory6.Items[0].Value = "Select Category";

            ////added on 28-06-2022
            //if (chkbxAccidentVictims.Checked == true && reqtype != "rerequest" && ddlPkgCategory5.SelectedItem.Text == "ACCIDENT VICTIMS")
            //{
            //    ddlPkgCategory6.SelectedIndex = ddlPkgCategory6.Items.IndexOf(ddlPkgCategory6.Items.FindByText("ACCIDENT VICTIMS"));
            //    ddlPkgCategory6_SelectedIndexChanged(null, null);
            //    ddlPkgCategory6.Enabled = false;

            //}
            //else if (chkbxAccidentVictims.Checked == false)
            //{
            //    ddlPkgCategory6.Items.Remove(ddlPkgCategory6.Items.FindByText("ACCIDENT VICTIMS"));
            //}
            ////ended
            ////added on 28-06-2022
            //if (chkbxAcidVictims.Checked == true && reqtype != "rerequest" && ddlPkgCategory5.SelectedItem.Text == "ACID VICTIMS")
            //{
            //    ddlPkgCategory6.SelectedIndex = ddlPkgCategory6.Items.IndexOf(ddlPkgCategory6.Items.FindByText("ACID VICTIMS"));
            //    ddlPkgCategory6_SelectedIndexChanged(null, null);
            //    ddlPkgCategory6.Enabled = false;

            //}
            //else if (chkbxAcidVictims.Checked == false)
            //{
            //    ddlPkgCategory6.Items.Remove(ddlPkgCategory6.Items.FindByText("ACID VICTIMS"));
            //}
            ////ended

        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
    }
    private void fillcategory7(string tpacode)
    {
        DataTable dt = null;
        PreAuthBAL objPreAuthBAL = null;
        try
        {
            objEmpanelMentMasterBAL = new EmpanelMentMasterBAL();
            string hospcode = Convert.ToString(Session["entitycode"]);
            dt = new DataTable();
            objPreAuthBAL = new PreAuthBAL();
            //dt = objPreAuthBAL.fillcategory(tpacode);
            dt = objEmpanelMentMasterBAL.GetEmpaneledSpeciality(hospcode, tpacode);
            if (dt.Rows.Count > 0)
            {
                //------
                ddlPkgCategory7.DataSource = dt;
                ddlPkgCategory7.DataTextField = Convert.ToString(dt.Columns["SPECIALITYNAME"]);
                ddlPkgCategory7.DataValueField = Convert.ToString(dt.Columns["SUBCATEGORYID"]);
                ddlPkgCategory7.DataBind();

            }
            ddlPkgCategory7.Items.Insert(0, "Select Category");
            ddlPkgCategory7.Items[0].Value = "Select Category";

            ////added on 28-06-2022
            //if (chkbxAccidentVictims.Checked == true && reqtype != "rerequest" && ddlPkgCategory6.SelectedItem.Text == "ACCIDENT VICTIMS")
            //{
            //    ddlPkgCategory7.SelectedIndex = ddlPkgCategory7.Items.IndexOf(ddlPkgCategory7.Items.FindByText("ACCIDENT VICTIMS"));
            //    ddlPkgCategory7_SelectedIndexChanged(null, null);
            //    ddlPkgCategory7.Enabled = false;

            //}
            //else if (chkbxAccidentVictims.Checked == false)
            //{
            //    ddlPkgCategory7.Items.Remove(ddlPkgCategory7.Items.FindByText("ACCIDENT VICTIMS"));
            //}
            ////ended
            ////added on 31-05-2023
            //if (chkbxAcidVictims.Checked == true && reqtype != "rerequest" && ddlPkgCategory6.SelectedItem.Text == "ACID VICTIMS")
            //{
            //    ddlPkgCategory7.SelectedIndex = ddlPkgCategory7.Items.IndexOf(ddlPkgCategory7.Items.FindByText("ACID VICTIMS"));
            //    ddlPkgCategory7_SelectedIndexChanged(null, null);
            //    ddlPkgCategory7.Enabled = false;

            //}
            //else if (chkbxAcidVictims.Checked == false)
            //{
            //    ddlPkgCategory7.Items.Remove(ddlPkgCategory7.Items.FindByText("ACID VICTIMS"));
            //}
            ////ended

        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
    }
    private void fillcategory8(string tpacode)
    {
        DataTable dt = null;
        PreAuthBAL objPreAuthBAL = null;
        try
        {
            objEmpanelMentMasterBAL = new EmpanelMentMasterBAL();
            string hospcode = Convert.ToString(Session["entitycode"]);
            dt = new DataTable();
            objPreAuthBAL = new PreAuthBAL();
            //dt = objPreAuthBAL.fillcategory(tpacode);
            dt = objEmpanelMentMasterBAL.GetEmpaneledSpeciality(hospcode, tpacode);
            if (dt.Rows.Count > 0)
            {
                //---
                ddlPkgCategory8.DataSource = dt;
                ddlPkgCategory8.DataTextField = Convert.ToString(dt.Columns["SPECIALITYNAME"]);
                ddlPkgCategory8.DataValueField = Convert.ToString(dt.Columns["SUBCATEGORYID"]);
                ddlPkgCategory8.DataBind();

            }
            ddlPkgCategory8.Items.Insert(0, "Select Category");
            ddlPkgCategory8.Items[0].Value = "Select Category";

            ////added on 28-06-2022
            //if (chkbxAccidentVictims.Checked == true && reqtype != "rerequest" && ddlPkgCategory7.SelectedItem.Text == "ACCIDENT VICTIMS")
            //{
            //    ddlPkgCategory8.SelectedIndex = ddlPkgCategory8.Items.IndexOf(ddlPkgCategory8.Items.FindByText("ACCIDENT VICTIMS"));
            //    ddlPkgCategory8_SelectedIndexChanged(null, null);
            //    ddlPkgCategory8.Enabled = false;

            //}
            //else if (chkbxAccidentVictims.Checked == false)
            //{
            //    ddlPkgCategory8.Items.Remove(ddlPkgCategory8.Items.FindByText("ACCIDENT VICTIMS"));
            //}
            ////ended
            ////added on 28-06-2022
            //if (chkbxAcidVictims.Checked == true && reqtype != "rerequest" && ddlPkgCategory7.SelectedItem.Text == "ACID VICTIMS")
            //{
            //    ddlPkgCategory8.SelectedIndex = ddlPkgCategory8.Items.IndexOf(ddlPkgCategory8.Items.FindByText("ACID VICTIMS"));
            //    ddlPkgCategory8_SelectedIndexChanged(null, null);
            //    ddlPkgCategory8.Enabled = false;

            //}
            //else if (chkbxAcidVictims.Checked == false)
            //{
            //    ddlPkgCategory8.Items.Remove(ddlPkgCategory8.Items.FindByText("ACID VICTIMS"));
            //}
            ////ended
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
    }
    private void fillcategory9(string tpacode)
    {
        DataTable dt = null;
        PreAuthBAL objPreAuthBAL = null;
        try
        {
            objEmpanelMentMasterBAL = new EmpanelMentMasterBAL();
            string hospcode = Convert.ToString(Session["entitycode"]);
            dt = new DataTable();
            objPreAuthBAL = new PreAuthBAL();
            //dt = objPreAuthBAL.fillcategory(tpacode);
            dt = objEmpanelMentMasterBAL.GetEmpaneledSpeciality(hospcode, tpacode);
            if (dt.Rows.Count > 0)
            {
                //---------
                ddlPkgCategory9.DataSource = dt;
                ddlPkgCategory9.DataTextField = Convert.ToString(dt.Columns["SPECIALITYNAME"]);
                ddlPkgCategory9.DataValueField = Convert.ToString(dt.Columns["SUBCATEGORYID"]);
                ddlPkgCategory9.DataBind();

            }
            ddlPkgCategory9.Items.Insert(0, "Select Category");
            ddlPkgCategory9.Items[0].Value = "Select Category";

            ////added on 28-06-2022
            //if (chkbxAccidentVictims.Checked == true && reqtype != "rerequest" && ddlPkgCategory8.SelectedItem.Text == "ACCIDENT VICTIMS")
            //{
            //    ddlPkgCategory9.SelectedIndex = ddlPkgCategory9.Items.IndexOf(ddlPkgCategory9.Items.FindByText("ACCIDENT VICTIMS"));
            //    ddlPkgCategory9_SelectedIndexChanged(null, null);
            //    ddlPkgCategory9.Enabled = false;

            //}
            //else if (chkbxAccidentVictims.Checked == false)
            //{
            //    ddlPkgCategory9.Items.Remove(ddlPkgCategory9.Items.FindByText("ACCIDENT VICTIMS"));
            //}
            ////ended
            ////added on 28-06-2022
            //if (chkbxAcidVictims.Checked == true && reqtype != "rerequest" && ddlPkgCategory8.SelectedItem.Text == "ACID VICTIMS")
            //{
            //    ddlPkgCategory9.SelectedIndex = ddlPkgCategory9.Items.IndexOf(ddlPkgCategory9.Items.FindByText("ACID VICTIMS"));
            //    ddlPkgCategory9_SelectedIndexChanged(null, null);
            //    ddlPkgCategory9.Enabled = false;

            //}
            //else if (chkbxAcidVictims.Checked == false)
            //{
            //    ddlPkgCategory9.Items.Remove(ddlPkgCategory9.Items.FindByText("ACID VICTIMS"));
            //}
            ////ended

        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
    }
    private void fillcategory10(string tpacode)
    {
        DataTable dt = null;
        PreAuthBAL objPreAuthBAL = null;
        try
        {
            objEmpanelMentMasterBAL = new EmpanelMentMasterBAL();
            string hospcode = Convert.ToString(Session["entitycode"]);
            dt = new DataTable();
            objPreAuthBAL = new PreAuthBAL();
            //dt = objPreAuthBAL.fillcategory(tpacode);
            dt = objEmpanelMentMasterBAL.GetEmpaneledSpeciality(hospcode, tpacode);
            if (dt.Rows.Count > 0)
            {
                //---------
                ddlPkgCategory10.DataSource = dt;
                ddlPkgCategory10.DataTextField = Convert.ToString(dt.Columns["SPECIALITYNAME"]);
                ddlPkgCategory10.DataValueField = Convert.ToString(dt.Columns["SUBCATEGORYID"]);
                ddlPkgCategory10.DataBind();

            }
            ddlPkgCategory10.Items.Insert(0, "Select Category");
            ddlPkgCategory10.Items[0].Value = "Select Category";

            ////added on 28-06-2022
            //if (chkbxAccidentVictims.Checked == true && reqtype != "rerequest" && ddlPkgCategory9.SelectedItem.Text == "ACCIDENT VICTIMS")
            //{
            //    ddlPkgCategory10.SelectedIndex = ddlPkgCategory10.Items.IndexOf(ddlPkgCategory10.Items.FindByText("ACCIDENT VICTIMS"));
            //    ddlPkgCategory10_SelectedIndexChanged(null, null);
            //    ddlPkgCategory10.Enabled = false;

            //}
            //else if (chkbxAccidentVictims.Checked == false)
            //{
            //    ddlPkgCategory10.Items.Remove(ddlPkgCategory10.Items.FindByText("ACCIDENT VICTIMS"));
            //}
            ////ended
            ////added on 31-05-2023
            //if (chkbxAcidVictims.Checked == true && reqtype != "rerequest" && ddlPkgCategory9.SelectedItem.Text == "ACID VICTIMS")
            //{
            //    ddlPkgCategory10.SelectedIndex = ddlPkgCategory10.Items.IndexOf(ddlPkgCategory10.Items.FindByText("ACID VICTIMS"));
            //    ddlPkgCategory10_SelectedIndexChanged(null, null);
            //    ddlPkgCategory10.Enabled = false;

            //}
            //else if (chkbxAcidVictims.Checked == false)
            //{
            //    ddlPkgCategory10.Items.Remove(ddlPkgCategory10.Items.FindByText("ACID VICTIMS"));
            //}
            ////ended
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
    }
    private void SendEmailSmsAlert()
    {
        try
        {
            ObjPreAuthBAL = new PreAuthBAL();
            objSMSEmailFooter = new SMSEmailFooterMsgBAL();
            SMSTemplate objTemplate = new SMSTemplate();
            string subject = "";
            string issms = "N";
            string to = txtmail.Value.Trim();
            string tomobile = txtmobile.Value.Trim();
            string patient_name = txtpname.Value.Trim();
            string patient_TPA = DdlProvider.SelectedItem.Text;
            string appAmt = txttcost.Value.ToString();
            string ddl = "";
            string refno = LBLRefId.Text;
            string hosp_name = ObjPreAuthBAL.getHospitalName(refno);
            string message = "";
            subject = "Preauthorization Request Status";

            if (tomobile.Length > 9)
            {
                // By Madhesh on 11-Oct-2013 for SMS Integration

                string hospcode = Convert.ToString(Session["entitycode"]);
                DataTable AttMobNodt = (DataTable)objTemplate.ATTSMSMOBNO(refno);
                if (AttMobNodt.Rows.Count > 0)
                {
                    if (AttMobNodt.Rows[0][0] != null)
                        tomobile = tomobile + "," + Convert.ToString(AttMobNodt.Rows[0][0]);
                }
                DataTable IsSMSGdt = (DataTable)objTemplate.ISSMSYES(refno);
                if (IsSMSGdt.Rows[0][0] != null)
                    issms = Convert.ToString(IsSMSGdt.Rows[0][0]);

                if (issms.Equals("Y"))
                {
                    string CreatedBy = Convert.ToString(Session["username"]);
                    string msgall = "Patient: " + patient_name + "\nRef ID: " + refno + "\nHospital: " + hosp_name + "\nPayer: " + patient_TPA + "\nStatus: " + "Submitted" + "\nAmount: " + appAmt.ToString() + "";
                    objTemplate.SMSGen("T20121005102", "74247364", tomobile, msgall, "N", "Yes", CreatedBy);
                }
                // END
            }

            if (to.Length > 3)
            {
                string cc = "";

                message = "\n\t\tPATIENT NAME: " + patient_name +
                "\n\t\tHOSPITAL: " + hosp_name +
                "\n\t\tPAYER: " + patient_TPA +
                "\n\t\tPAYER RESPONSE: " + ddl +
               "\n\t\tPREAUTH AMOUNT: " + appAmt.ToString() +
                //"\n\t\tPAYER REMARKS: " + txtaremarks.Value +
                "\n\t\tSUBMIT TIME DATE TIME: " + DateTime.Now.ToString() +
                "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
                "POWERED BY  www.healthsprint.com .\n\n\n" +
                "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third  party or otherwise .The contents of this message may not necessarily represent the views or policies of HealthSprint Networks Pvt. Ltd. Thank you: HealthSprint Networks Pvt. Ltd.";

                //EmailGenerator(to, subject, message);
                objHelperBAL.EmailGenerator(to, cc, subject, message);
            }
        }
        catch (Exception Ex)
        {
            MessageLBL.Text = "Preauth Request is submitted. eMail service not available now, intimation cannot be sent now...";
        }
    }

    private void showPatientPhoto(string refno, string patientPhoto)
    {
        string photoLoc = fBAL.getUploadPath(preauth_filepath) + patientPhoto;
        if (File.Exists(photoLoc))
        {
            System.Drawing.Image Image1 = System.Drawing.Image.FromFile(photoLoc);
            double h1 = Image1.PhysicalDimension.Height;
            double w1 = Image1.PhysicalDimension.Width;
            double ratio = h1 / w1;
            if (w1 > w0)
            {
                w1 = w0;
                h1 = ratio * w0;
            }

            if (h1 > w0)
            {
                h1 = w0;
                w1 = 1 / ratio * w0;
            }
            ImgPhoto.Width = Convert.ToInt32(w1);
            ImgPhoto.Height = Convert.ToInt32(h1);
            Image1.Dispose();
            this.ImgPhoto.Src = "/preauthfiles/PREAUTH/" + patientPhoto;
        }
        else
        {
            //Tr_PatientPhoto.Visible = false;
            //Tr_PatientPhoto1.Visible = true;
        }
    }

    // By Madheshwar(For Treatment Doctor)
    private void fillTreatingDoctorAll(string TreatDetails, string SpecID)
    {
        ObjPreAuthBAL = new PreAuthBAL();
        DataTable dt = null;
        string entitycode = Convert.ToString(Session["entitycode"]);
        try
        {
            dt = new DataTable();
            dt = ObjPreAuthBAL.GetNewTreatingDoctorAllDetails(entitycode, SpecID);
            if (dt.Rows.Count > 0)
            {
                if (TreatDetails == "2")
                {
                    DDlTreatingDoctor2.DataSource = dt;
                    DDlTreatingDoctor2.DataTextField = Convert.ToString(dt.Columns["specialist_name"]);
                    DDlTreatingDoctor2.DataValueField = Convert.ToString(dt.Columns["specialist_ID"]);
                    DDlTreatingDoctor2.DataBind();
                }
                else if (TreatDetails == "3")
                {
                    DDlTreatingDoctor3.DataSource = dt;
                    DDlTreatingDoctor3.DataTextField = Convert.ToString(dt.Columns["specialist_name"]);
                    DDlTreatingDoctor3.DataValueField = Convert.ToString(dt.Columns["specialist_ID"]);
                    DDlTreatingDoctor3.DataBind();
                }
                else if (TreatDetails == "4")
                {
                    DDlTreatingDoctor4.DataSource = dt;
                    DDlTreatingDoctor4.DataTextField = Convert.ToString(dt.Columns["specialist_name"]);
                    DDlTreatingDoctor4.DataValueField = Convert.ToString(dt.Columns["specialist_ID"]);
                    DDlTreatingDoctor4.DataBind();
                }
                else if (TreatDetails == "5")
                {
                    DDlTreatingDoctor5.DataSource = dt;
                    DDlTreatingDoctor5.DataTextField = Convert.ToString(dt.Columns["specialist_name"]);
                    DDlTreatingDoctor5.DataValueField = Convert.ToString(dt.Columns["specialist_ID"]);
                    DDlTreatingDoctor5.DataBind();
                }
                else if (TreatDetails == "6")
                {
                    DDlTreatingDoctor6.DataSource = dt;
                    DDlTreatingDoctor6.DataTextField = Convert.ToString(dt.Columns["specialist_name"]);
                    DDlTreatingDoctor6.DataValueField = Convert.ToString(dt.Columns["specialist_ID"]);
                    DDlTreatingDoctor6.DataBind();
                }
                else if (TreatDetails == "7")
                {
                    DDlTreatingDoctor7.DataSource = dt;
                    DDlTreatingDoctor7.DataTextField = Convert.ToString(dt.Columns["specialist_name"]);
                    DDlTreatingDoctor7.DataValueField = Convert.ToString(dt.Columns["specialist_ID"]);
                    DDlTreatingDoctor7.DataBind();
                }
                else if (TreatDetails == "8")
                {
                    DDlTreatingDoctor8.DataSource = dt;
                    DDlTreatingDoctor8.DataTextField = Convert.ToString(dt.Columns["specialist_name"]);
                    DDlTreatingDoctor8.DataValueField = Convert.ToString(dt.Columns["specialist_ID"]);
                    DDlTreatingDoctor8.DataBind();
                }
                else if (TreatDetails == "9")
                {
                    DDlTreatingDoctor9.DataSource = dt;
                    DDlTreatingDoctor9.DataTextField = Convert.ToString(dt.Columns["specialist_name"]);
                    DDlTreatingDoctor9.DataValueField = Convert.ToString(dt.Columns["specialist_ID"]);
                    DDlTreatingDoctor9.DataBind();
                }
                else if (TreatDetails == "10")
                {
                    DDlTreatingDoctor10.DataSource = dt;
                    DDlTreatingDoctor10.DataTextField = Convert.ToString(dt.Columns["specialist_name"]);
                    DDlTreatingDoctor10.DataValueField = Convert.ToString(dt.Columns["specialist_ID"]);
                    DDlTreatingDoctor10.DataBind();
                }
            }
            if (TreatDetails == "2")
            {
                DDlTreatingDoctor2.Items.Insert(0, "Select Treating Doctor");
            }
            else if (TreatDetails == "3")
            {
                DDlTreatingDoctor3.Items.Insert(0, "Select Treating Doctor");
            }
            else if (TreatDetails == "4")
            {
                DDlTreatingDoctor4.Items.Insert(0, "Select Treating Doctor");
            }
            else if (TreatDetails == "5")
            {
                DDlTreatingDoctor5.Items.Insert(0, "Select Treating Doctor");
            }
            else if (TreatDetails == "6")
            {
                DDlTreatingDoctor6.Items.Insert(0, "Select Treating Doctor");
            }
            else if (TreatDetails == "7")
            {
                DDlTreatingDoctor7.Items.Insert(0, "Select Treating Doctor");
            }
            else if (TreatDetails == "8")
            {
                DDlTreatingDoctor8.Items.Insert(0, "Select Treating Doctor");
            }
            else if (TreatDetails == "9")
            {
                DDlTreatingDoctor9.Items.Insert(0, "Select Treating Doctor");
            }
            else if (TreatDetails == "10")
            {
                DDlTreatingDoctor10.Items.Insert(0, "Select Treating Doctor");
            }
        }
        finally
        {

        }
    }

    private void fillTreatingDoctor()
    {
        ObjPreAuthBAL = new PreAuthBAL();
        DataTable dt = null;
        string entitycode = Convert.ToString(Session["entitycode"]);
        try
        {
            dt = new DataTable();
            //string cachekey = entitycode + "EnableTreatingDoctor";
            //if (Cache[cachekey] == null)
            //{
            // By Madheshwar(For Treatment Doctor)
            //ObjPreAuthBAL.GetNewTreatingDoctor(entitycode);
            //}
            //dt = (DataTable)Cache[cachekey];
            dt = ObjPreAuthBAL.GetNewTreatingDoctor(entitycode);
            if (dt.Rows.Count > 0)
            {
                DDlTreatingDoctor.DataSource = dt;
                DDlTreatingDoctor.DataTextField = Convert.ToString(dt.Columns["specialist_name"]);
                // By Madheshwar(For Treatment Doctor)
                DDlTreatingDoctor.DataValueField = Convert.ToString(dt.Columns["specialist_ID"]);
                DDlTreatingDoctor.DataBind();
            }
            DDlTreatingDoctor.Items.Insert(0, "Select Treating Doctor");
        }
        finally
        {

        }
    }

    private void FillHealthCAmpDetails(string cardno)
    {
        objHCAttendeeBAL = new HCAttendeeBAL();
        DataTable dt = new DataTable();
        try
        {
            string entitycode = Convert.ToString(ViewState["TPACODE"]);

            if (cardno.Trim().Length == 0)
            {
                cardno = txttpaid.Value;
            }
            dt = objHCAttendeeBAL.GetAttendeeData(entitycode, cardno);
            if (dt.Rows.Count > 0)
            {
                tblHealthCampData.Visible = true;
                lblHospName.Text = dt.Rows[0]["HOSPNAME"].ToString();
                lblCampLocation.Text = dt.Rows[0]["HOSP_REF_ADDRESS"].ToString();
                lblCampDistrict.Text = dt.Rows[0]["HC_DISTRICT"].ToString();
                lblCampTaluk.Text = dt.Rows[0]["HC_TALUK"].ToString();

                //TxtReferalId.Text = dt.Rows[0]["REFNO"].ToString();

                //ddlReferrer.ClearSelection();
                //ddlReferrer.Items.FindByText("Health Camp").Selected = true;

            }


        }
        catch (Exception Ex)
        {
            throw;
        }
    }

    private void UpdateRABFiledsEdit(int ControlId, string category, string packagename, int NoOfCycle)
    {
        try
        {
            double dblBasicPackageRate = 0;
            double dblSastShare = 0;
            double dblTotalPackageRate = 0;
            double dblBeneficiaryShare = 0;
            double treatmentCost = 0;
            objPackageBAL = new PackageBAL();
            DataTable dt = new DataTable();
            string refno = LBLRefId.Text;
            string roomType = ddlRoomType.SelectedItem.Text;
            if (!string.IsNullOrEmpty(roomType))
            {
                ddlRoomType.Enabled = false;
            }
            dt = objPackageBAL.UpdateRABFiledsEdit(refno, ControlId, roomType, category, packagename);
            reqtype = Convert.ToString(Request.QueryString["reqtype"]);
            string currentStatus = Convert.ToString(ViewState["PreauthStatus_new"]);
            if (ControlId != 0)
            {
                if (dt.Rows.Count > 0)
                {
                    if (ControlId == 1)
                    {
                        DdlPackageRate.Items.Clear();
                        DdlPackageRate.Items.Add(dt.Rows[0]["PackageRate"].ToString());
                        DdlPackageRate.Items.Insert(0, "Select");
                        if (Convert.ToDouble(ViewState["DdlPackageRate"]) > 0)
                        {
                            if (!string.IsNullOrEmpty(reqtype))
                            {
                                if (reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
                                {
                                    dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate1"]);
                                    dblSastShare = Convert.ToDouble(ViewState["dblSastShare1"]);
                                    dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate1"]);
                                    dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare1"]);
                                    treatmentCost = Convert.ToDouble(ViewState["treatmentCost1"]);


                                }
                                else
                                {
                                    dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate"]);
                                    dblSastShare = Convert.ToDouble(ViewState["dblSastShare"]) - Convert.ToDouble(ViewState["DdlPackageRate"]);
                                    dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate"]);
                                    dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare"]) - Convert.ToDouble(ViewState["DdlPackageRate"]);
                                    treatmentCost = Convert.ToDouble(ViewState["treatmentCost"]) - Convert.ToDouble(ViewState["DdlPackageRate"]);
                                }
                            }
                            else
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare"]) - Convert.ToDouble(ViewState["DdlPackageRate"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare"]) - Convert.ToDouble(ViewState["DdlPackageRate"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost"]) - Convert.ToDouble(ViewState["DdlPackageRate"]);
                            }
                        }
                    }
                    else if (ControlId == 2)
                    {
                        DdlPackageRat1.Items.Clear();
                        DdlPackageRat1.Items.Add(dt.Rows[0]["PackageRate"].ToString());
                        DdlPackageRat1.Items.Insert(0, "Select");
                        if (Convert.ToDouble(ViewState["DdlPackageRate1"]) > 0)
                        {
                            if (!string.IsNullOrEmpty(reqtype))
                            {
                                if (reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
                                {
                                    dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate1"]);
                                    dblSastShare = Convert.ToDouble(ViewState["dblSastShare1"]);
                                    dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate1"]);
                                    dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare1"]);
                                    treatmentCost = Convert.ToDouble(ViewState["treatmentCost1"]);
                                }
                                else
                                {
                                    dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate1"]);
                                    dblSastShare = Convert.ToDouble(ViewState["dblSastShare"]) - Convert.ToDouble(ViewState["DdlPackageRate1"]);
                                    dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate1"]);
                                    dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare"]) - Convert.ToDouble(ViewState["DdlPackageRate1"]);
                                    treatmentCost = Convert.ToDouble(ViewState["treatmentCost"]) - Convert.ToDouble(ViewState["DdlPackageRate1"]);
                                }
                            }
                            else
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate1"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare"]) - Convert.ToDouble(ViewState["DdlPackageRate1"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate1"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare"]) - Convert.ToDouble(ViewState["DdlPackageRate1"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost"]) - Convert.ToDouble(ViewState["DdlPackageRate1"]);
                            }
                        }
                    }
                    else if (ControlId == 3)
                    {
                        DdlPackageRat2.Items.Clear();
                        DdlPackageRat2.Items.Add(dt.Rows[0]["PackageRate"].ToString());
                        DdlPackageRat2.Items.Insert(0, "Select");
                        if (Convert.ToDouble(ViewState["DdlPackageRate2"]) > 0)
                        {
                            if (!string.IsNullOrEmpty(reqtype) && reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate1"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare1"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate1"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare1"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost1"]);
                            }
                            else
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate2"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare"]) - Convert.ToDouble(ViewState["DdlPackageRate2"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate2"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare"]) - Convert.ToDouble(ViewState["DdlPackageRate2"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost"]) - Convert.ToDouble(ViewState["DdlPackageRate2"]);
                            }
                        }
                    }
                    else if (ControlId == 4)
                    {
                        DdlPackageRat3.Items.Clear();
                        DdlPackageRat3.Items.Add(dt.Rows[0]["PackageRate"].ToString());
                        DdlPackageRat3.Items.Insert(0, "Select");
                        if (Convert.ToDouble(ViewState["DdlPackageRate3"]) > 0)
                        {
                            if (!string.IsNullOrEmpty(reqtype) && reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate1"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare1"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate1"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare1"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost1"]);
                            }
                            else
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate3"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare"]) - Convert.ToDouble(ViewState["DdlPackageRate3"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate3"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare"]) - Convert.ToDouble(ViewState["DdlPackageRate3"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost"]) - Convert.ToDouble(ViewState["DdlPackageRate3"]);
                            }
                        }
                    }
                    else if (ControlId == 5)
                    {
                        DdlPackageRat4.Items.Clear();
                        DdlPackageRat4.Items.Add(dt.Rows[0]["PackageRate"].ToString());
                        DdlPackageRat4.Items.Insert(0, "Select");
                        if (Convert.ToDouble(ViewState["DdlPackageRate4"]) > 0)
                        {
                            if (!string.IsNullOrEmpty(reqtype) && reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate1"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare1"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate1"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare1"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost1"]);
                            }
                            else
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate4"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare"]) - Convert.ToDouble(ViewState["DdlPackageRate4"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate4"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare"]) - Convert.ToDouble(ViewState["DdlPackageRate4"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost"]) - Convert.ToDouble(ViewState["DdlPackageRate4"]);
                            }
                        }
                    }
                }
                //if (!reqtype.Equals("rerequest") && !(currentStatus.Equals("APPROVED") || !currentStatus.Equals("ENHANCED")))
                {
                    txtTotalPackageRate.Value = dblTotalPackageRate.ToString();
                    txtBasicPackagerate.Value = dblBasicPackageRate.ToString();
                    txtSASTShare.Value = dblSastShare.ToString();
                    txtBeneficiaryShare.Value = dblBeneficiaryShare.ToString();
                    //txttcost.Value = treatmentCost.ToString();
                    txttcost.Value = txtSASTShare.Value;
                    UpdatePanel36.Update();
                }

            }
            else
            {
                int appcount = Convert.ToInt32(ViewState["approved_count"]);
                TextBox[] packageText;
                DropDownList[] ddlCategory;
                TextBox[] txtNoOfCycle;
                //if (appcount > 1)
                //{
                //     packageText = new TextBox[] {  TxtPackage1, TxtPackage2, TxtPackage3, TxtPackage4 };
                //     ddlCategory = new DropDownList[] {  ddlPkgCategory2, ddlPkgCategory3, ddlPkgCategory4, ddlPkgCategory5 };
                //     txtNoOfCycle = new TextBox[] {  txtNoOfCyclePkg2, txtNoOfCyclePkg3, txtNoOfCyclePkg4, txtNoOfCyclePkg5 };
                //}
                // else
                {
                    packageText = new TextBox[] { TxtPackage, TxtPackage1, TxtPackage2, TxtPackage3, TxtPackage4 };
                    ddlCategory = new DropDownList[] { ddlPkgCategory1, ddlPkgCategory2, ddlPkgCategory3, ddlPkgCategory4, ddlPkgCategory5 };
                    txtNoOfCycle = new TextBox[] { txtNoOfCyclePkg1, txtNoOfCyclePkg2, txtNoOfCyclePkg3, txtNoOfCyclePkg4, txtNoOfCyclePkg5 };
                }







                for (int i = 0; i < packageText.Length; i++)
                {
                    dt = new DataTable();
                    packagename = packageText[i].Text;
                    NoOfCycle = (txtNoOfCycle[i].Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCycle[i].Text));
                    if (packagename.Length > 3)
                    {
                        category = ddlCategory[i].SelectedItem.Text;
                        dt = objPackageBAL.UpdateRABFiledsEdit(refno, ControlId, roomType, category, packagename);
                        if (dt.Rows.Count > 0)
                        {
                            //dblBasicPackageRate = (txtBasicPackagerate.Value.Trim().Length == 0 ? 0 : Convert.ToDouble(txtBasicPackagerate.Value));
                            //dblSastShare = (txtSASTShare.Value.Trim().Length == 0 ? 0 : Convert.ToDouble(txtSASTShare.Value));
                            //dblTotalPackageRate = (txtTotalPackageRate.Value.Trim().Length == 0 ? 0 : Convert.ToDouble(txtTotalPackageRate.Value));
                            //dblBeneficiaryShare = (txtBeneficiaryShare.Value.Trim().Length == 0 ? 0 : Convert.ToDouble(txtBeneficiaryShare.Value));

                            //dblBasicPackageRate = (Convert.ToDouble(dt.Rows[0]["BasicPackageRate"]) * NoOfCycle);
                            //dblSastShare = (Convert.ToDouble(dt.Rows[0]["SastShare"]) * NoOfCycle);
                            //dblTotalPackageRate = (Convert.ToDouble(dt.Rows[0]["TotalPackageRate"]) * NoOfCycle);
                            //dblBeneficiaryShare = (Convert.ToDouble(dt.Rows[0]["BeneficiaryShare"]) * NoOfCycle);
                            //if (reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
                            //{
                            //    dblBasicPackageRate = (dblBasicPackageRate + (Convert.ToDouble(dt.Rows[0]["BasicPackageRate"]) * NoOfCycle)) - previous_package;
                            //    dblSastShare = (dblSastShare + (Convert.ToDouble(dt.Rows[0]["SastShare"]) * NoOfCycle)) - previous_package;
                            //    dblTotalPackageRate = (dblTotalPackageRate + (Convert.ToDouble(dt.Rows[0]["TotalPackageRate"]) * NoOfCycle)) - previous_package;
                            //    dblBeneficiaryShare = (dblBeneficiaryShare + (Convert.ToDouble(dt.Rows[0]["BeneficiaryShare"]) * NoOfCycle)) - previous_package;
                            //}
                            dblBasicPackageRate = (dblBasicPackageRate + (Convert.ToDouble(dt.Rows[0]["BasicPackageRate"]) * NoOfCycle));
                            dblSastShare = (dblSastShare + (Convert.ToDouble(dt.Rows[0]["SastShare"]) * NoOfCycle));
                            dblTotalPackageRate = (dblTotalPackageRate + (Convert.ToDouble(dt.Rows[0]["TotalPackageRate"]) * NoOfCycle));
                            dblBeneficiaryShare = (dblBeneficiaryShare + (Convert.ToDouble(dt.Rows[0]["BeneficiaryShare"]) * NoOfCycle));
                            //if (reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
                            //{
                            //    ViewState["dblBasicPackageRate1"] = dblBasicPackageRate;
                            //    ViewState["dblSastShare1"] = dblSastShare;
                            //    ViewState["dblTotalPackageRate1"] = dblTotalPackageRate;
                            //    ViewState["dblBeneficiaryShare1"] = dblBeneficiaryShare;
                            //}
                            //else
                            {
                                ViewState["dblBasicPackageRate"] = dblBasicPackageRate;
                                ViewState["dblSastShare"] = dblSastShare;
                                ViewState["dblTotalPackageRate"] = dblTotalPackageRate;
                                ViewState["dblBeneficiaryShare"] = dblBeneficiaryShare;
                            }
                        }
                    }
                }

                //int appcount = Convert.ToInt32(ViewState["approved_count"]);

                //if (!string.IsNullOrEmpty(reqtype) && !string.IsNullOrEmpty(currentStatus) && appcount > 1)
                //{
                //   if (reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
                //    {
                //        dblBasicPackageRate = dblBasicPackageRate ;
                //        dblTotalPackageRate = dblTotalPackageRate ;
                //        if (DdlFamilyType.SelectedValue.Equals("35111"))
                //        {
                //            dblSastShare = dblTotalPackageRate * 30 / 100;
                //            dblBeneficiaryShare = dblTotalPackageRate * 70 / 100;
                //        }
                //        else
                //        {
                //            dblSastShare = dblTotalPackageRate;
                //            dblBeneficiaryShare = 0.00;
                //        }
                //    }

                //}

                //txtBasicPackagerate.Value = dblBasicPackageRate.ToString();
                //txtSASTShare.Value = dblSastShare.ToString();
                txtTotalPackageRate.Value = dblTotalPackageRate.ToString();
                //txtBeneficiaryShare.Value = dblBeneficiaryShare.ToString();

                //ViewState["basicpackagerate"] = Convert.ToString(odr["basicpackagerate"]);
                //ViewState["totalpackagerate"] = Convert.ToString(odr["totalpackagerate"]);
                //ViewState["sastshareamount"] = Convert.ToString(odr["sastshareamount"]);
                //ViewState["beneficiaryshare"] = Convert.ToString(odr["beneficiaryshare"]);

                txtBasicPackagerate.Value = Convert.ToString(ViewState["basicpackagerate"]);
                txtSASTShare.Value = Convert.ToString(ViewState["sastshareamount"]);
                //txtTotalPackageRate.Value = Convert.ToString(ViewState["totalpackagerate"]);
                txtBeneficiaryShare.Value = Convert.ToString(ViewState["beneficiaryshare"]);


            }
            //  LOG_ERROR log = new LOG_ERROR();
            // log.log_error("UpdateRABFiledsEdit" + refno + Convert.ToString(dblBasicPackageRate) + "," + Convert.ToString(dblSastShare) + "," + Convert.ToString(dblTotalPackageRate) + "," + Convert.ToString(treatmentCost));
        }
        catch (Exception Ex)
        {
            //throw Ex;
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }

    }

    private void UpdateRABFiledsEdit_add(int ControlId, string category, string packagename, int NoOfCycle)
    {
        try
        {
            double dblBasicPackageRate = 0;
            double dblSastShare = 0;
            double dblTotalPackageRate = 0;
            double dblBeneficiaryShare = 0;
            double dblnhmSHare = 0;
            double dblCovidPackageRate = 0;
            double treatmentCost = 0;
            objPackageBAL = new PackageBAL();
            DataTable dt = new DataTable();
            string refno = LBLRefId.Text;
            string roomType = ddlRoomType.SelectedItem.Text;
            dt = objPackageBAL.UpdateRABFiledsEdit(refno, ControlId, roomType, category, packagename);
            reqtype = Convert.ToString(Request.QueryString["reqtype"]);
            string currentStatus = Convert.ToString(ViewState["PreauthStatus_new"]);

            double dblTotalPackageRate_disabled = 0;
            //ADDED ON 2806-2022
            if (ddlPkgCategory1.SelectedItem.Text == "ACCIDENT VICTIMS" || ddlPkgCategory2.SelectedItem.Text == "ACCIDENT VICTIMS" || ddlPkgCategory3.SelectedItem.Text == "ACCIDENT VICTIMS"
            || ddlPkgCategory4.SelectedItem.Text == "ACCIDENT VICTIMS" || ddlPkgCategory5.SelectedItem.Text == "ACCIDENT VICTIMS" || ddlPkgCategory6.SelectedItem.Text == "ACCIDENT VICTIMS"
            || ddlPkgCategory7.SelectedItem.Text == "ACCIDENT VICTIMS" || ddlPkgCategory8.SelectedItem.Text == "ACCIDENT VICTIMS" || ddlPkgCategory9.SelectedItem.Text == "ACCIDENT VICTIMS"
            || ddlPkgCategory10.SelectedItem.Text == "ACCIDENT VICTIMS")
            {
                hdnaccidentVictims.Value = "1";
            }//ENDED
            if (chkbxAcidVictims.Checked == true)
            {
                hdnAcidVictim.Value = "1";
            }
            if (ControlId != 0)
            {
                if (dt.Rows.Count > 0)
                {
                    if (ControlId == 1)
                    {
                        DdlPackageRate.Items.Clear();
                        DdlPackageRate.Items.Add(dt.Rows[0]["PackageRate"].ToString());
                        DdlPackageRate.Items.Insert(0, "Select");
                        if (Convert.ToDouble(ViewState["DdlPackageRate"]) > 0)
                        {
                            if (!string.IsNullOrEmpty(reqtype) && reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate1"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare1"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate1"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare1"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost1"]);
                            }
                            else
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare"]) - Convert.ToDouble(ViewState["DdlPackageRate"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare"]) - Convert.ToDouble(ViewState["DdlPackageRate"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost"]) - Convert.ToDouble(ViewState["DdlPackageRate"]);
                            }
                        }
                    }
                    else if (ControlId == 2)
                    {
                        DdlPackageRat1.Items.Clear();
                        DdlPackageRat1.Items.Add(dt.Rows[0]["PackageRate"].ToString());
                        DdlPackageRat1.Items.Insert(0, "Select");
                        if (Convert.ToDouble(ViewState["DdlPackageRate1"]) > 0)
                        {
                            if (!string.IsNullOrEmpty(reqtype) && reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate1"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare1"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate1"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare1"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost1"]);
                            }
                            else
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate1"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare"]) - Convert.ToDouble(ViewState["DdlPackageRate1"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate1"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare"]) - Convert.ToDouble(ViewState["DdlPackageRate1"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost"]) - Convert.ToDouble(ViewState["DdlPackageRate1"]);
                            }
                        }
                    }
                    else if (ControlId == 3)
                    {
                        DdlPackageRat2.Items.Clear();
                        DdlPackageRat2.Items.Add(dt.Rows[0]["PackageRate"].ToString());
                        DdlPackageRat2.Items.Insert(0, "Select");
                        if (Convert.ToDouble(ViewState["DdlPackageRate2"]) > 0)
                        {
                            if (!string.IsNullOrEmpty(reqtype) && reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate1"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare1"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate1"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare1"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost1"]);
                            }
                            else
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate2"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare"]) - Convert.ToDouble(ViewState["DdlPackageRate2"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate2"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare"]) - Convert.ToDouble(ViewState["DdlPackageRate2"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost"]) - Convert.ToDouble(ViewState["DdlPackageRate2"]);
                            }
                        }
                    }
                    else if (ControlId == 4)
                    {
                        DdlPackageRat3.Items.Clear();
                        DdlPackageRat3.Items.Add(dt.Rows[0]["PackageRate"].ToString());
                        DdlPackageRat3.Items.Insert(0, "Select");
                        if (Convert.ToDouble(ViewState["DdlPackageRate3"]) > 0)
                        {
                            if (!string.IsNullOrEmpty(reqtype) && reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate1"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare1"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate1"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare1"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost1"]);
                            }
                            else
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate3"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare"]) - Convert.ToDouble(ViewState["DdlPackageRate3"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate3"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare"]) - Convert.ToDouble(ViewState["DdlPackageRate3"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost"]) - Convert.ToDouble(ViewState["DdlPackageRate3"]);
                            }
                        }
                    }
                    else if (ControlId == 5)
                    {
                        DdlPackageRat4.Items.Clear();
                        DdlPackageRat4.Items.Add(dt.Rows[0]["PackageRate"].ToString());
                        DdlPackageRat4.Items.Insert(0, "Select");

                        if (Convert.ToDouble(ViewState["DdlPackageRate4"]) > 0)
                        {
                            if (!string.IsNullOrEmpty(reqtype) && reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate1"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare1"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate1"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare1"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost1"]);
                            }
                            else
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate4"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare"]) - Convert.ToDouble(ViewState["DdlPackageRate4"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate4"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare"]) - Convert.ToDouble(ViewState["DdlPackageRate4"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost"]) - Convert.ToDouble(ViewState["DdlPackageRate4"]);
                            }

                        }
                    }
                    else if (ControlId == 6)
                    {
                        DdlPackageRat5.Items.Clear();
                        DdlPackageRat5.Items.Add(dt.Rows[0]["PackageRate"].ToString());
                        DdlPackageRat5.Items.Insert(0, "Select");

                        if (Convert.ToDouble(ViewState["DdlPackageRate6"]) > 0)
                        {
                            if (!string.IsNullOrEmpty(reqtype) && reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate1"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare1"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate1"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare1"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost1"]);
                            }
                            else
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate6"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare"]) - Convert.ToDouble(ViewState["DdlPackageRate6"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate6"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare"]) - Convert.ToDouble(ViewState["DdlPackageRate6"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost"]) - Convert.ToDouble(ViewState["DdlPackageRate6"]);
                            }

                        }
                    }
                    else if (ControlId == 7)
                    {
                        DdlPackageRat6.Items.Clear();
                        DdlPackageRat6.Items.Add(dt.Rows[0]["PackageRate"].ToString());
                        DdlPackageRat6.Items.Insert(0, "Select");

                        if (Convert.ToDouble(ViewState["DdlPackageRate7"]) > 0)
                        {
                            if (!string.IsNullOrEmpty(reqtype) && reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate1"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare1"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate1"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare1"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost1"]);
                            }
                            else
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate7"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare"]) - Convert.ToDouble(ViewState["DdlPackageRate7"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate7"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare"]) - Convert.ToDouble(ViewState["DdlPackageRate7"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost"]) - Convert.ToDouble(ViewState["DdlPackageRate7"]);
                            }

                        }
                    }
                    else if (ControlId == 8)
                    {
                        DdlPackageRat8.Items.Clear();
                        DdlPackageRat8.Items.Add(dt.Rows[0]["PackageRate"].ToString());
                        DdlPackageRat8.Items.Insert(0, "Select");

                        if (Convert.ToDouble(ViewState["DdlPackageRate8"]) > 0)
                        {
                            if (!string.IsNullOrEmpty(reqtype) && reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate1"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare1"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate1"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare1"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost1"]);
                            }
                            else
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate8"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare"]) - Convert.ToDouble(ViewState["DdlPackageRate8"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate8"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare"]) - Convert.ToDouble(ViewState["DdlPackageRate8"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost"]) - Convert.ToDouble(ViewState["DdlPackageRate8"]);
                            }

                        }
                    }
                    else if (ControlId == 9)
                    {
                        DdlPackageRat9.Items.Clear();
                        DdlPackageRat9.Items.Add(dt.Rows[0]["PackageRate"].ToString());
                        DdlPackageRat9.Items.Insert(0, "Select");

                        if (Convert.ToDouble(ViewState["DdlPackageRate9"]) > 0)
                        {
                            if (!string.IsNullOrEmpty(reqtype) && reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate1"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare1"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate1"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare1"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost1"]);
                            }
                            else
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate9"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare"]) - Convert.ToDouble(ViewState["DdlPackageRate9"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRate9"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare"]) - Convert.ToDouble(ViewState["DdlPackageRate9"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost"]) - Convert.ToDouble(ViewState["DdlPackageRate9"]);
                            }

                        }
                    }
                    else if (ControlId == 10)
                    {
                        DdlPackageRat10.Items.Clear();
                        DdlPackageRat10.Items.Add(dt.Rows[0]["PackageRate"].ToString());
                        DdlPackageRat10.Items.Insert(0, "Select");

                        if (Convert.ToDouble(ViewState["DdlPackageRat10"]) > 0)
                        {
                            if (!string.IsNullOrEmpty(reqtype) && reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate1"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare1"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate1"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare1"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost1"]);
                            }
                            else
                            {
                                dblBasicPackageRate = Convert.ToDouble(ViewState["dblBasicPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRat10"]);
                                dblSastShare = Convert.ToDouble(ViewState["dblSastShare"]) - Convert.ToDouble(ViewState["DdlPackageRat10"]);
                                dblTotalPackageRate = Convert.ToDouble(ViewState["dblTotalPackageRate"]) - Convert.ToDouble(ViewState["DdlPackageRat10"]);
                                dblBeneficiaryShare = Convert.ToDouble(ViewState["dblBeneficiaryShare"]) - Convert.ToDouble(ViewState["DdlPackageRat10"]);
                                treatmentCost = Convert.ToDouble(ViewState["treatmentCost"]) - Convert.ToDouble(ViewState["DdlPackageRat10"]);
                            }

                        }
                    }
                }
                //if (!reqtype.Equals("rerequest") && !(currentStatus.Equals("APPROVED") || !currentStatus.Equals("ENHANCED")))
                {
                    txtTotalPackageRate.Value = dblTotalPackageRate.ToString();
                    txtBasicPackagerate.Value = dblBasicPackageRate.ToString();
                    txtSASTShare.Value = dblSastShare.ToString();
                    txtBeneficiaryShare.Value = dblBeneficiaryShare.ToString();
                    //txttcost.Value = treatmentCost.ToString();
                    txttcost.Value = txtSASTShare.Value;
                    UpdatePanel36.Update();
                    UpdatePanel30.Update();
                }


            }
            else
            {
                TextBox[] packageText = new TextBox[] { TxtPackage, TxtPackage1, TxtPackage2, TxtPackage3, TxtPackage4, TxtPackage6, TxtPackage7, TxtPackage8, TxtPackage9, TxtPackage10 };
                DropDownList[] ddlCategory = new DropDownList[] { ddlPkgCategory1, ddlPkgCategory2, ddlPkgCategory3, ddlPkgCategory4, ddlPkgCategory5, ddlPkgCategory6, ddlPkgCategory7, ddlPkgCategory8, ddlPkgCategory9, ddlPkgCategory10 };
                TextBox[] txtNoOfCycle = new TextBox[] { txtNoOfCyclePkg1, txtNoOfCyclePkg2, txtNoOfCyclePkg3, txtNoOfCyclePkg4, txtNoOfCyclePkg5, txtNoOfCyclePkg6, txtNoOfCyclePkg7, txtNoOfCyclePkg8, txtNoOfCyclePkg9, txtNoOfCyclePkg10 };

                //  double dblTotalPackageRate_disabled = 0;
                for (int z = 0; z < packageText.Length; z++)
                {
                    dt = new DataTable();
                    packagename = packageText[z].Text;
                    NoOfCycle = (txtNoOfCycle[z].Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCycle[z].Text));
                    if (!string.IsNullOrEmpty(reqtype) && reqtype.Equals("rerequest") && (currentStatus.Equals("NEED MORE INFO") || currentStatus.Contains("DENIED")))
                    {
                        category = ddlCategory[z].SelectedItem.Text;
                        if (!string.IsNullOrEmpty(packagename))
                        {
                            dt = objPackageBAL.UpdateRABFiledsEdit(refno, ControlId, roomType, category, packagename);

                            if (packagename.Length > 3 && !packageText[z].Enabled)
                            {
                                dblTotalPackageRate_disabled = (dblTotalPackageRate_disabled + (Convert.ToDouble(dt.Rows[0]["TotalPackageRate"]) * NoOfCycle));

                                // dblTotalPackageRate = Math.Round(dblTotalPackageRate - dblTotalPackageRate_disabled,2);
                            }
                        }
                    }
                }

                for (int i = 0; i < packageText.Length; i++)
                {
                    dt = new DataTable();
                    packagename = packageText[i].Text;
                    NoOfCycle = (txtNoOfCycle[i].Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCycle[i].Text));
                    if (!string.IsNullOrEmpty(reqtype) && reqtype.Equals("rerequest") && (currentStatus.Equals("NEED MORE INFO") || currentStatus.Contains("DENIED")))
                    {
                        category = ddlCategory[i].SelectedItem.Text;
                        if (!string.IsNullOrEmpty(packagename))
                        {
                            dt = objPackageBAL.UpdateRABFiledsEdit(refno, ControlId, roomType, category, packagename);
                            dblTotalPackageRate = (dblTotalPackageRate + (Convert.ToDouble(dt.Rows[0]["TotalPackageRate"]) * NoOfCycle));
                            ViewState["dblTotalPackageRate"] = dblTotalPackageRate;

                            //if (packagename.Length > 3 && !packageText[i].Enabled)
                            //{
                            //    dblTotalPackageRate_disabled = (dblTotalPackageRate_disabled + (Convert.ToDouble(dt.Rows[0]["TotalPackageRate"]) * NoOfCycle));

                            //   // dblTotalPackageRate = Math.Round(dblTotalPackageRate - dblTotalPackageRate_disabled,2);
                            //}

                            if (packagename.Length > 3 && packageText[i].Enabled)
                            {

                                if (dt.Rows.Count > 0)
                                {

                                    dblBasicPackageRate = (dblBasicPackageRate + (Convert.ToDouble(dt.Rows[0]["BasicPackageRate"]) * NoOfCycle));
                                    dblSastShare = (dblSastShare + (Convert.ToDouble(dt.Rows[0]["SastShare"]) * NoOfCycle));

                                    dblBeneficiaryShare = Math.Round((dblBeneficiaryShare + (Convert.ToDouble(dt.Rows[0]["BeneficiaryShare"]) * NoOfCycle)), 2);

                                    ViewState["dblBasicPackageRate"] = dblBasicPackageRate;
                                    ViewState["dblSastShare"] = dblSastShare;

                                    ViewState["dblBeneficiaryShare"] = dblBeneficiaryShare;

                                }
                            }
                        }

                    }
                    else
                    {
                        if (packagename.Length > 3)
                        {
                            category = ddlCategory[i].SelectedItem.Text;
                            dt = objPackageBAL.UpdateRABFiledsEdit(refno, ControlId, roomType, category, packagename);
                            if (dt.Rows.Count > 0)
                            {

                                dblBasicPackageRate = (dblBasicPackageRate + (Convert.ToDouble(dt.Rows[0]["BasicPackageRate"]) * NoOfCycle));
                                dblSastShare = (dblSastShare + (Convert.ToDouble(dt.Rows[0]["SastShare"]) * NoOfCycle));
                                dblTotalPackageRate = (dblTotalPackageRate + (Convert.ToDouble(dt.Rows[0]["TotalPackageRate"]) * NoOfCycle));
                                dblBeneficiaryShare = (dblBeneficiaryShare + (Convert.ToDouble(dt.Rows[0]["BeneficiaryShare"]) * NoOfCycle));

                                //if (category == "COVID")
                                //    dblCovidPackageRate += (Convert.ToDouble(dt.Rows[0]["BasicPackageRate"]) * NoOfCycle);

                                //added on 28-06-2022
                                if (hdnaccidentVictims.Value.Equals("1"))
                                {
                                    dblSastShare = dblBasicPackageRate; //* 30 / 100;
                                    dblBeneficiaryShare = 0.00; //* 70 / 100;

                                }
                                //ended
                                if (hdnAcidVictim.Value.Equals("1"))
                                {
                                    dblSastShare = dblBasicPackageRate; //* 30 / 100;
                                    dblBeneficiaryShare = 0.00; //* 70 / 100;

                                }
                                ViewState["dblBasicPackageRate"] = dblBasicPackageRate;
                                ViewState["dblSastShare"] = dblSastShare;
                                ViewState["dblTotalPackageRate"] = dblTotalPackageRate;
                                ViewState["dblBeneficiaryShare"] = dblBeneficiaryShare;

                            }
                        }
                    }

                }

                if (!string.IsNullOrEmpty(reqtype) && reqtype.Equals("rerequest") && (currentStatus.Equals("NEED MORE INFO") || currentStatus.Contains("DENIED")))
                {
                    dblTotalPackageRate = Math.Round(dblTotalPackageRate - dblTotalPackageRate_disabled, 2);
                }
                if (!string.IsNullOrEmpty(reqtype) && !string.IsNullOrEmpty(currentStatus))
                {
                    if (!string.IsNullOrEmpty(reqtype) && reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
                    {
                        if (dblBasicPackageRate >= previous_package)
                        {
                            dblBasicPackageRate = dblBasicPackageRate - previous_package;
                        }
                        else
                        {
                            dblBasicPackageRate = previous_package - dblBasicPackageRate;
                        }


                        //dblTotalPackageRate = dblTotalPackageRate - previous_package;
                        if (hdn_isCovid.Value == "1")
                        {
                            dblSastShare = dblBasicPackageRate;
                            dblBeneficiaryShare = 0.00;
                        }
                        else if (DdlFamilyType.SelectedItem.Text.Equals("APL"))
                        {
                            dblSastShare = dblBasicPackageRate * 30 / 100;
                            dblBeneficiaryShare = dblBasicPackageRate * 70 / 100;
                        }
                        else
                        {
                            dblSastShare = dblBasicPackageRate;
                            dblBeneficiaryShare = 0.00;
                        }
                        //added on 27-06-2022
                        if (hdnaccidentVictims.Value.Equals("1"))
                        {
                            dblSastShare = dblBasicPackageRate; //* 30 / 100;
                            dblBeneficiaryShare = 0.00; //* 70 / 100;
                            ///hdnaccidentVictims.Value = "0";
                        }
                        //ended
                        if (hdnAcidVictim.Value.Equals("1"))
                        {
                            dblSastShare = dblBasicPackageRate; //* 30 / 100;
                            dblBeneficiaryShare = 0.00; //* 70 / 100;
                            ///hdnaccidentVictims.Value = "0";
                        }
                    }
                    else
                    {
                        //dblBasicPackageRate = Convert.ToDouble(txttcost.Value);
                        //dblTotalPackageRate = txttcost.Value - previous_package;
                        if (hdn_isCovid.Value == "1")
                        {
                            dblSastShare = dblBasicPackageRate;
                            dblBeneficiaryShare = 0.00;
                        }
                        else if (DdlFamilyType.SelectedItem.Text.Equals("APL"))
                        {
                            dblSastShare = dblTotalPackageRate * 30 / 100;
                            dblBeneficiaryShare = dblTotalPackageRate * 70 / 100;
                        }
                        else
                        {
                            dblSastShare = dblTotalPackageRate;
                            dblBeneficiaryShare = 0.00;
                        }
                        //added on 27-06-2022
                        if (hdnaccidentVictims.Value.Equals("1"))
                        {
                            dblSastShare = dblBasicPackageRate; //* 30 / 100;
                            dblBeneficiaryShare = 0.00; //* 70 / 100;
                                                        //hdnaccidentVictims.Value = "0";
                        }
                        //ended
                        if (hdnAcidVictim.Value.Equals("1"))
                        {
                            dblSastShare = dblBasicPackageRate; //* 30 / 100;
                            dblBeneficiaryShare = 0.00; //* 70 / 100;
                                                        //hdnaccidentVictims.Value = "0";
                        }
                    }
                }
                else
                {
                    if (hdn_isCovid.Value == "1")
                    {
                        dblSastShare = dblBasicPackageRate;
                        dblBeneficiaryShare = 0.00;
                    }
                    else if (DdlFamilyType.SelectedItem.Text.Equals("APL"))
                    {
                        dblSastShare = dblTotalPackageRate * 30 / 100;
                        dblBeneficiaryShare = dblTotalPackageRate * 70 / 100;
                    }
                    else
                    {
                        dblSastShare = dblTotalPackageRate;
                        dblBeneficiaryShare = 0.00;
                    }
                    //added on 27-06-2022
                    if (hdnaccidentVictims.Value.Equals("1"))
                    {
                        dblSastShare = dblBasicPackageRate; //* 30 / 100;
                        dblBeneficiaryShare = 0.00; //* 70 / 100;
                                                    //hdnaccidentVictims.Value = "0";
                    }
                    if (hdnAcidVictim.Value.Equals("1"))
                    {
                        dblSastShare = dblBasicPackageRate; //* 30 / 100;
                        dblBeneficiaryShare = 0.00; //* 70 / 100;
                                                    //hdnaccidentVictims.Value = "0";
                    }
                    //ended
                }

                txtBasicPackagerate.Value = dblBasicPackageRate.ToString();
                txtSASTShare.Value = dblSastShare.ToString();
                txtTotalPackageRate.Value = Convert.ToString(Math.Round(dblTotalPackageRate + dblTotalPackageRate_disabled, 0));
                txtBeneficiaryShare.Value = dblBeneficiaryShare.ToString();

                txttcost.Value = txtSASTShare.Value;
                UpdatePanel36.Update();
                UpdatePanel30.Update();
            }
            //bhavya commented for CMRI APL cardtype
            //if (hidScheme.Value.ToString() == "130561")
            //{

            //}
            //else if (hidScheme.Value.ToString() != "130555")
            //{
            //    txttcost.Value = txtBasicPackagerate.Value;
            //    txtSASTShare.Value = txttcost.Value;
            //    txtBeneficiaryShare.Value = "0";
            //    UpdatePanel36.Update();
            //    UpdatePanel30.Update();
            //}

            //added on 05-07-2022
            if (hdnaccidentVictims.Value.Equals("1"))
            {
                txttcost.Value = txtBasicPackagerate.Value;
                txtSASTShare.Value = txttcost.Value;
                txtBeneficiaryShare.Value = "0";
                UpdatePanel36.Update();
                UpdatePanel30.Update();
            }
            //ended
            if (hdnAcidVictim.Value.Equals("1"))
            {
                txttcost.Value = txtBasicPackagerate.Value;
                txtSASTShare.Value = txttcost.Value;
                txtBeneficiaryShare.Value = "0";
                UpdatePanel36.Update();
                UpdatePanel30.Update();
            }
            // LOG_ERROR log = new LOG_ERROR();
            // log.log_error("UpdateRABFiledsEdit_add" + refno +" "+ reqtype + "," + currentStatus + Convert.ToString(dblBasicPackageRate) + "," + Convert.ToString(dblSastShare) + "," + Convert.ToString(dblTotalPackageRate) + "," + Convert.ToString(previous_package));
        }
        catch (Exception Ex)
        {
            throw new Exception(Ex.Message + " " + Ex.StackTrace);
        }

    }

    private void CalculateTreatmentCost(double PackageRate, int NoOfCycle)
    {

        DropDownList[] ddlpackgeRate = new DropDownList[] { DdlPackageRate, DdlPackageRat1, DdlPackageRat2, DdlPackageRat3, DdlPackageRat4, DdlPackageRat5, DdlPackageRat6, DdlPackageRat8, DdlPackageRat9, DdlPackageRat10 };
        TextBox[] txtNoOfCycle = new TextBox[] { txtNoOfCyclePkg1, txtNoOfCyclePkg2, txtNoOfCyclePkg3, txtNoOfCyclePkg4, txtNoOfCyclePkg5, txtNoOfCyclePkg6, txtNoOfCyclePkg7, txtNoOfCyclePkg8, txtNoOfCyclePkg9, txtNoOfCyclePkg10 };
        double treatmentCost = 0;

        double treatmentCost_enabled = 0;
        //int NoOfCycle = 0;
        reqtype = Convert.ToString(Request.QueryString["reqtype"]);
        string currentStatus = Convert.ToString(ViewState["PreauthStatus_new"]);

        for (int i = 0; i < ddlpackgeRate.Length; i++)
        {
            if (ddlpackgeRate[i].SelectedIndex >= 0)
            {
                NoOfCycle = (txtNoOfCycle[i].Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCycle[i].Text));
                treatmentCost = treatmentCost + Convert.ToDouble(ddlpackgeRate[i].SelectedItem.Text) * NoOfCycle;
                // treatmentCost = Convert.ToDouble(ddlpackgeRate[i].SelectedItem.Text) * NoOfCycle;
            }
            if (!string.IsNullOrEmpty(reqtype) && !string.IsNullOrEmpty(currentStatus))
            {
                if (reqtype.Equals("rerequest") && (currentStatus.Equals("NEED MORE INFO") || currentStatus.Contains("DENIED")))
                {
                    if (ddlpackgeRate[i].SelectedIndex >= 0 && ddlpackgeRate[i].Enabled)
                    {
                        NoOfCycle = (txtNoOfCycle[i].Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCycle[i].Text));
                        treatmentCost_enabled = treatmentCost_enabled + Convert.ToDouble(ddlpackgeRate[i].SelectedItem.Text) * NoOfCycle;
                        treatmentCost = treatmentCost_enabled;
                    }
                }
            }
        }



        if (!string.IsNullOrEmpty(reqtype) && !string.IsNullOrEmpty(currentStatus))
        {
            if (reqtype.Equals("rerequest") && (currentStatus.Equals("APPROVED") || currentStatus.Equals("ENHANCED")))
            {
                treatmentCost = treatmentCost - previous_package;
            }
        }
        //double treatmentCost = (txttcost.Value.Trim().Length == 0 ? 0 : Convert.ToDouble(txttcost.Value));
        //txttcost.Value = treatmentCost.ToString();
        ViewState["treatmentCost"] = treatmentCost.ToString();

        //txttcost.Value = txtSASTShare.Value;
    }

    private void gethospitalType()
    {
        //int familyappamount = 0;
        string HospCode = Convert.ToString(Session["entitycode"]);
        try
        {
            hosptype = ObjPreAuthBAL.gethospitalType(HospCode, Convert.ToString(ViewState["TPACODE"]));
        }
        catch (Exception ex)
        {

            throw ex;
        }
        //return familyappamount;
    }

    private void Getfamilyappamount()
    {
        //int familyappamount = 0;
        try
        {
            fmailyappamount = ObjPreAuthBAL.getfamilyappAmount(txttpaid.Value, txtpolno.Value, Convert.ToString(ViewState["TPACODE"]), hidScheme.Value.ToString());
        }
        catch (Exception ex)
        {

            throw ex;
        }
        //return familyappamount;
    }




    #endregion







    protected void LinkButton2_Click(object sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrEmpty(TxtPackage2.Text) && DdlPackageRat2.SelectedValue != "Select" && !string.IsNullOrEmpty(DdlPackageRat2.SelectedValue))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "showpre('TR_Package4');showpre('TR_Package41');showpre('TR_Package42');", true);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "showpre('TR_Package41');", true);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "showpre('TR_Package42');", true);
                //Added By Vignesh
                if (hidScheme.Value == "130562" && Convert.ToString(Request.QueryString["reqtype"]) == "rerequest")
                {
                    ddlPkgCategory4.SelectedIndex = ddlPkgCategory1.Items.IndexOf(ddlPkgCategory1.Items.FindByText("CT MRI"));
                    ddlPkgCategory4_OnSelectedIndexChanged(null, null);
                    ddlPkgCategory4.Enabled = false;
                }
                if (hdn_isCovid.Value == "1")
                {
                    ddlPkgCategory4.SelectedIndex = ddlPkgCategory4.Items.IndexOf(ddlPkgCategory4.Items.FindByText("COVID"));
                    ddlPkgCategory4_OnSelectedIndexChanged(null, null);
                    ddlPkgCategory4.Enabled = false;
                    UpdatePanel34.Update();
                }
                else if (hdn_isCovid.Value != "1" && hidScheme.Value.ToString() != "119735")
                {
                    ddlPkgCategory4.Items.Remove(ddlPkgCategory4.Items.FindByText("COVID"));
                    UpdatePanel34.Update();
                }
                //added on 29-02-2022
                if (chkbxAccidentVictims.Checked == true)
                {
                    ddlPkgCategory4.SelectedIndex = ddlPkgCategory4.Items.IndexOf(ddlPkgCategory4.Items.FindByText("ACCIDENT VICTIMS"));
                    ddlPkgCategory4_OnSelectedIndexChanged(null, null);
                    ddlPkgCategory4.Enabled = false;
                    UpdatePanel34.Update();

                }//ended
                //added on 31-05-2023
                if (chkbxAcidVictims.Checked == true)
                {
                    ddlPkgCategory4.SelectedIndex = ddlPkgCategory4.Items.IndexOf(ddlPkgCategory4.Items.FindByText("ACID VICTIMS"));
                    ddlPkgCategory4_OnSelectedIndexChanged(null, null);
                    ddlPkgCategory4.Enabled = false;
                    UpdatePanel34.Update();

                }//ended
            }
        }
        catch (Exception ex)
        {

            throw;
        }
    }

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrEmpty(TxtPackage1.Text) && DdlPackageRat1.SelectedValue != "Select" && !string.IsNullOrEmpty(DdlPackageRat1.SelectedValue))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "showpre('TR_Package3');showpre('TR_Package31');showpre('TR_Package32');", true);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "showpre('TR_Package41');", true);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "showpre('TR_Package42');", true);
                //Added By Vignesh
                if (hidScheme.Value == "130562" && Convert.ToString(Request.QueryString["reqtype"]) == "rerequest")
                {
                    ddlPkgCategory3.SelectedIndex = ddlPkgCategory1.Items.IndexOf(ddlPkgCategory1.Items.FindByText("CT MRI"));
                    ddlPkgCategory3_OnSelectedIndexChanged(null, null);
                    ddlPkgCategory3.Enabled = false;
                }
                if (hdn_isCovid.Value == "1")
                {
                    ddlPkgCategory3.SelectedIndex = ddlPkgCategory3.Items.IndexOf(ddlPkgCategory3.Items.FindByText("COVID"));
                    ddlPkgCategory3_OnSelectedIndexChanged(null, null);
                    ddlPkgCategory3.Enabled = false;
                    UpdatePanel33.Update();
                }
                else if (hdn_isCovid.Value != "1" && hidScheme.Value.ToString() != "119735")
                {
                    ddlPkgCategory3.Items.Remove(ddlPkgCategory3.Items.FindByText("COVID"));
                    UpdatePanel33.Update();
                }
                //added on 29-02-2022
                if (chkbxAccidentVictims.Checked == true)
                {
                    ddlPkgCategory3.SelectedIndex = ddlPkgCategory3.Items.IndexOf(ddlPkgCategory3.Items.FindByText("ACCIDENT VICTIMS"));
                    ddlPkgCategory3_OnSelectedIndexChanged(null, null);
                    ddlPkgCategory3.Enabled = false;
                    UpdatePanel33.Update();

                }//ended
                 //added on 31-05-2023
                if (chkbxAcidVictims.Checked == true)
                {
                    ddlPkgCategory3.SelectedIndex = ddlPkgCategory3.Items.IndexOf(ddlPkgCategory3.Items.FindByText("ACID VICTIMS"));
                    ddlPkgCategory3_OnSelectedIndexChanged(null, null);
                    ddlPkgCategory3.Enabled = false;
                    UpdatePanel33.Update();

                }//ended

            }
        }
        catch (Exception ex)
        {

            throw;
        }
    }

    protected void Lb1_Click(object sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrEmpty(TxtPackage.Text) && DdlPackageRate.SelectedValue != "Select" && !string.IsNullOrEmpty(DdlPackageRate.SelectedValue))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "showpre('TR_Package2');showpre('TR_Package21');showpre('TR_Package22');", true);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "showpre('TR_Package41');", true);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "showpre('TR_Package42');", true);              
                //Added By Vignesh
                if (hidScheme.Value == "130562" && Convert.ToString(Request.QueryString["reqtype"]) == "rerequest")
                {
                    ddlPkgCategory2.SelectedIndex = ddlPkgCategory1.Items.IndexOf(ddlPkgCategory1.Items.FindByText("CT MRI"));
                    ddlPkgCategory2_OnSelectedIndexChanged(null, null);
                    ddlPkgCategory2.Enabled = false;
                }
                if (hdn_isCovid.Value == "1")
                {
                    ddlPkgCategory2.SelectedIndex = ddlPkgCategory2.Items.IndexOf(ddlPkgCategory2.Items.FindByText("COVID"));
                    ddlPkgCategory2_OnSelectedIndexChanged(null, null);
                    ddlPkgCategory2.Enabled = false;
                    UpdatePanel32.Update();
                }
                else if (hdn_isCovid.Value != "1" && hidScheme.Value.ToString() != "119735")
                {
                    ddlPkgCategory2.Items.Remove(ddlPkgCategory2.Items.FindByText("COVID"));
                    UpdatePanel32.Update();
                }
                //added on 29-02-2022
                if (chkbxAccidentVictims.Checked == true)
                {
                    ddlPkgCategory2.SelectedIndex = ddlPkgCategory2.Items.IndexOf(ddlPkgCategory2.Items.FindByText("ACCIDENT VICTIMS"));
                    ddlPkgCategory2_OnSelectedIndexChanged(null, null);
                    ddlPkgCategory2.Enabled = false;
                    UpdatePanel32.Update();

                }//ended
                if (chkbxAcidVictims.Checked == true)
                {
                    ddlPkgCategory2.SelectedIndex = ddlPkgCategory2.Items.IndexOf(ddlPkgCategory2.Items.FindByText("ACID VICTIMS"));
                    ddlPkgCategory2_OnSelectedIndexChanged(null, null);
                    ddlPkgCategory2.Enabled = false;
                    UpdatePanel32.Update();

                }
            }
        }
        catch (Exception ex)
        {

            throw;
        }
    }

    protected void LinkButton3_Click(object sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrEmpty(TxtPackage3.Text) && DdlPackageRat3.SelectedValue != "Select" && !string.IsNullOrEmpty(DdlPackageRat3.SelectedValue))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "showpre('TR_Package5');showpre('TR_Package51');showpre('TR_Package52');", true);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "showpre('TR_Package41');", true);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "showpre('TR_Package42');", true);
                //Added By Vignesh
                if (hidScheme.Value == "130562" && Convert.ToString(Request.QueryString["reqtype"]) == "rerequest")
                {
                    ddlPkgCategory5.SelectedIndex = ddlPkgCategory1.Items.IndexOf(ddlPkgCategory1.Items.FindByText("CT MRI"));
                    ddlPkgCategory5_OnSelectedIndexChanged(null, null);
                    ddlPkgCategory5.Enabled = false;
                }
                if (hdn_isCovid.Value == "1")
                {
                    ddlPkgCategory5.SelectedIndex = ddlPkgCategory5.Items.IndexOf(ddlPkgCategory5.Items.FindByText("COVID"));
                    ddlPkgCategory5_OnSelectedIndexChanged(null, null);
                    ddlPkgCategory5.Enabled = false;
                    UpdatePanel35.Update();
                }
                else if (hdn_isCovid.Value != "1" && hidScheme.Value.ToString() != "119735")
                {
                    ddlPkgCategory5.Items.Remove(ddlPkgCategory5.Items.FindByText("COVID"));
                    UpdatePanel35.Update();
                }
                //added on 29-02-2022
                if (chkbxAccidentVictims.Checked == true)
                {
                    ddlPkgCategory5.SelectedIndex = ddlPkgCategory5.Items.IndexOf(ddlPkgCategory5.Items.FindByText("ACCIDENT VICTIMS"));
                    ddlPkgCategory5_OnSelectedIndexChanged(null, null);
                    ddlPkgCategory5.Enabled = false;
                    UpdatePanel35.Update();

                }//ended
                if (chkbxAcidVictims.Checked == true)
                {
                    ddlPkgCategory5.SelectedIndex = ddlPkgCategory5.Items.IndexOf(ddlPkgCategory5.Items.FindByText("ACID VICTIMS"));
                    ddlPkgCategory5_OnSelectedIndexChanged(null, null);
                    ddlPkgCategory5.Enabled = false;
                    UpdatePanel35.Update();

                }

            }
        }
        catch (Exception ex)
        {

            throw;
        }
    }

    public void getprev_approved_packageAmount(string refno)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string strQry = string.Empty;
        try
        {
            dt = new DataTable();
            strQry = @"select sum(basicPackagerate) prev_pack_rate,sum(totalpackagerate) totalpackagerate
,sum(sastshareamount) sastshareamount,sum(beneficiaryShare)beneficiaryShare from historytable a,ppn_pataddinfo_hist b 
where a.refno=b.refno and a.historyid=b.hid and a.refno=?
and a.preauthstatus in ('APPROVED','ENHANCED','DENIED') ";

            cmd = new OleDbCommand(strQry, conn);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);

            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];

                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
        }

    }

    protected void ddlPkgCategory6_SelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = Convert.ToString(ddlPkgCategory6.SelectedItem.Value);
        try
        {
            DDlTreatingDoctor6.Items.Clear();
            ddlDoctQualifiation6.Value = "";
            txtdphone6.Value = "";
            txtregno6.Value = "";
            if (ddlPkgCategory5.SelectedIndex > 0)
            {
                FillEmpSpecialistInfoGrid(HospCode, SpecID, "6");
            }
            DDlTreatingDoctor6.Enabled = true;
            txtNoOfCyclePkg6.Enabled = true;
            DdlPackageRat5.Items.Clear();
            TxtPackage6.Text = "";
            TxtHidRebind6.Value = "";
            // GV_Investigation1.Visible = false;
            DdlPackageRat5.Items.Clear();

            if (DdlPackageRat5.SelectedIndex > 0)
            {
                int NoOfCycle = (txtNoOfCyclePkg6.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg6.Text));
                UpdateRABFiledsEdit_add(6, ddlPkgCategory6.SelectedItem.Text, TxtPackage6.Text, NoOfCycle);
            }
            else
            {
                txtTotalPackageRate.Value = Convert.ToString(ViewState["dblTotalPackageRate1"]);
                txtBasicPackagerate.Value = Convert.ToString(ViewState["dblBasicPackageRate1"]);
                txtSASTShare.Value = Convert.ToString(ViewState["dblSastShare1"]);
                txtBeneficiaryShare.Value = Convert.ToString(ViewState["dblBeneficiaryShare1"]);
                //txttcost.Value = Convert.ToString(ViewState["treatmentCost1"]);

                txttcost.Value = txtSASTShare.Value;
            }
            if (hidScheme.Value.ToString() == "119735")
            {
                if (ddlPkgCategory6.SelectedItem.Text == "COVID")
                {
                    divCovid.Visible = true;
                    if (string.IsNullOrEmpty(Convert.ToString(ViewState["covid_ref_id"])))
                        txtCovidRefId.Enabled = true;
                    txtNatIdType.Visible = false;
                    txtNatIdNo.Visible = false;
                    UpdatePanel76.Update();
                }
                else
                {
                    divCovid.Visible = false;
                    txtCovidRefId.Enabled = false;
                    UpdatePanel76.Update();
                }
            }
            //added on 27-06-2022
            if (hidScheme.Value.ToString() == "130555")
            {
                if (ddlPkgCategory6.SelectedItem.Text == "ACCIDENT VICTIMS")
                {
                    hdnaccidentVictims.Value = "1";
                    UpdatePanel76.Update();
                }
                if (ddlPkgCategory6.SelectedItem.Text == "ACID VICTIMS")
                {
                    hdnAcidVictim.Value = "1";
                    UpdatePanel76.Update();
                }
            }
            //ended

        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            txttcost.Value = "0";

            UpdatePanel42.Update();
        }
    }

    protected void TxtPackage6_TextChanged(object sender, EventArgs e)
    {
        try
        {
            fillpackage6grid();
            //ViewState["DdlPackageRate6"] = 0;
            //if ((Request.QueryString["refno"] != null) && (Request.QueryString["reqtype"] != null))
            //{
            //if (TxtPackage4.Text.Trim().Length > 2)
            {
                txtNoOfCyclePkg6.Enabled = true;
                int NoOfCycle = (txtNoOfCyclePkg6.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg6.Text));
                if (hdn_isCovid.Value == "1")
                {
                    BindPackageRate(6, ddlPkgCategory6.SelectedItem.Text, TxtPackage6.Text);
                    CalculateValues();
                }
                else
                {
                    //BindPackageRate(6, ddlPkgCategory6.SelectedItem.Text, TxtPackage6.Text);
                    UpdateRABFiledsEdit_add(6, ddlPkgCategory6.SelectedItem.Text, TxtPackage6.Text, NoOfCycle);
                }
                ViewState["DdlPackageRate6"] = 0;
            }
            //}
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
    }

    protected void LinkButton5_Click(object sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrEmpty(TxtPackage6.Text) && DdlPackageRat5.SelectedValue != "Select" && !string.IsNullOrEmpty(DdlPackageRat5.SelectedValue))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "showpre('TR_Package7');showpre('TR_Package71');showpre('TR_Package72');", true);
                //Added By Vignesh
                if (hidScheme.Value == "130562" && Convert.ToString(Request.QueryString["reqtype"]) == "rerequest")
                {
                    ddlPkgCategory7.SelectedIndex = ddlPkgCategory1.Items.IndexOf(ddlPkgCategory1.Items.FindByText("CT MRI"));
                    ddlPkgCategory7_SelectedIndexChanged(null, null);
                    ddlPkgCategory7.Enabled = false;
                }
                if (hdn_isCovid.Value == "1")
                {
                    ddlPkgCategory7.SelectedIndex = ddlPkgCategory7.Items.IndexOf(ddlPkgCategory7.Items.FindByText("COVID"));
                    ddlPkgCategory7_SelectedIndexChanged(null, null);
                    ddlPkgCategory7.Enabled = false;
                    UpdatePanel48.Update();
                }
                else if (hdn_isCovid.Value != "1" && hidScheme.Value.ToString() != "119735")
                {
                    ddlPkgCategory7.Items.Remove(ddlPkgCategory7.Items.FindByText("COVID"));
                    UpdatePanel48.Update();
                }

                //added on 29-02-2022
                if (chkbxAccidentVictims.Checked == true)
                {
                    ddlPkgCategory7.SelectedIndex = ddlPkgCategory7.Items.IndexOf(ddlPkgCategory7.Items.FindByText("ACCIDENT VICTIMS"));
                    ddlPkgCategory7_SelectedIndexChanged(null, null);
                    ddlPkgCategory7.Enabled = false;
                    UpdatePanel48.Update();

                }//ended
                if (chkbxAcidVictims.Checked == true)
                {
                    ddlPkgCategory7.SelectedIndex = ddlPkgCategory7.Items.IndexOf(ddlPkgCategory7.Items.FindByText("ACID VICTIMS"));
                    ddlPkgCategory7_SelectedIndexChanged(null, null);
                    ddlPkgCategory7.Enabled = false;
                    UpdatePanel48.Update();

                }
            }
        }
        catch (Exception ex)
        {

            throw;
        }
    }

    protected void DdlPackageRat5_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DdlPackageRat5.SelectedIndex > 0)
            {
                double PackageRate = Convert.ToDouble(DdlPackageRat5.SelectedItem.Text);
                TxtSelrate6.Value = PackageRate.ToString();
                int NoOfCycle = (txtNoOfCyclePkg6.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg6.Text));
                ViewState["approved_count"] = 2;
                if (hdn_isCovid.Value == "1")
                {
                    CalculateValues();
                }
                else
                {
                    CalculateTreatmentCost(PackageRate, NoOfCycle);
                    UpdateRABFiledsEdit_add(0, ddlPkgCategory6.SelectedItem.Text, TxtPackage6.Text, NoOfCycle);
                }
                ViewState["DdlPackageRate5"] = Convert.ToDouble(DdlPackageRat5.SelectedItem.Text) * NoOfCycle;
                txtNoOfCyclePkg6.Enabled = false;

                if (hidScheme.Value.ToString() == "130555")
                {
                    txttcost.Value = txtSASTShare.Value;
                }
                else
                {
                    txttcost.Value = txtBasicPackagerate.Value;
                }
                RoundtheValue();
            }
            else
            {
                ViewState["DdlPackageRate5"] = 0;
                txtTotalPackageRate.Value = "0";
                txtBasicPackagerate.Value = "0";
                txtSASTShare.Value = "0";
                txtBeneficiaryShare.Value = "0";
                txttcost.Value = "0";
                txtNoOfCyclePkg6.Enabled = true;
            }

        }
        catch (Exception Ex)
        {
            throw;
        }
    }

    protected void DDlTreatingDoctor6_SelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = DDlTreatingDoctor6.SelectedItem.Value;
        try
        {

            FillTreatmentDetails(HospCode, SpecID, "6");
            if (DDlTreatingDoctor6.SelectedIndex == 0)
            {
                ddlDoctQualifiation6.Value = "";
                txtdphone6.Value = "";
                txtregno6.Value = "";
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
        }
    }
    protected void ddlPkgCategory7_SelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = Convert.ToString(ddlPkgCategory7.SelectedItem.Value);
        try
        {
            DDlTreatingDoctor7.Items.Clear();
            ddlDoctQualifiation7.Value = "";
            txtdphone6.Value = "";
            txtregno6.Value = "";
            if (ddlPkgCategory6.SelectedIndex > 0)
            {
                FillEmpSpecialistInfoGrid(HospCode, SpecID, "7");
            }
            DDlTreatingDoctor7.Enabled = true;
            txtNoOfCyclePkg7.Enabled = true;
            DdlPackageRat6.Items.Clear();
            TxtPackage7.Text = "";
            TxtHidRebind7.Value = "";
            // GV_Investigation1.Visible = false;
            DdlPackageRat6.Items.Clear();

            if (DdlPackageRat6.SelectedIndex > 0)
            {
                int NoOfCycle = (txtNoOfCyclePkg7.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg7.Text));
                UpdateRABFiledsEdit_add(7, ddlPkgCategory7.SelectedItem.Text, TxtPackage7.Text, NoOfCycle);
            }
            else
            {
                txtTotalPackageRate.Value = Convert.ToString(ViewState["dblTotalPackageRate1"]);
                txtBasicPackagerate.Value = Convert.ToString(ViewState["dblBasicPackageRate1"]);
                txtSASTShare.Value = Convert.ToString(ViewState["dblSastShare1"]);
                txtBeneficiaryShare.Value = Convert.ToString(ViewState["dblBeneficiaryShare1"]);
                //txttcost.Value = Convert.ToString(ViewState["treatmentCost1"]);

                txttcost.Value = txtSASTShare.Value;
            }
            if (hidScheme.Value.ToString() == "119735")
            {
                if (ddlPkgCategory7.SelectedItem.Text == "COVID")
                {
                    divCovid.Visible = true;
                    if (string.IsNullOrEmpty(Convert.ToString(ViewState["covid_ref_id"])))
                        txtCovidRefId.Enabled = true;
                    txtNatIdType.Visible = false;
                    txtNatIdNo.Visible = false;
                    UpdatePanel76.Update();
                }
                else
                {
                    divCovid.Visible = false;
                    txtCovidRefId.Enabled = false;
                    UpdatePanel76.Update();
                }
            }
            //added on 27-06-2022
            if (hidScheme.Value.ToString() == "130555")
            {
                if (ddlPkgCategory7.SelectedItem.Text == "ACCIDENT VICTIMS")
                {
                    hdnaccidentVictims.Value = "1";
                    UpdatePanel76.Update();
                }
                if (ddlPkgCategory7.SelectedItem.Text == "ACID VICTIMS")
                {
                    hdnAcidVictim.Value = "1";
                    UpdatePanel76.Update();
                }
            }
            //ended
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            txttcost.Value = "0";

            UpdatePanel42.Update();
        }
    }

    protected void TxtPackage7_TextChanged(object sender, EventArgs e)
    {
        try
        {
            fillpackage7grid();

            //if ((Request.QueryString["refno"] != null) && (Request.QueryString["reqtype"] != null))
            //{
            //if (TxtPackage4.Text.Trim().Length > 2)
            {
                txtNoOfCyclePkg7.Enabled = true;
                int NoOfCycle = (txtNoOfCyclePkg7.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg7.Text));
                if (hdn_isCovid.Value == "1")
                {
                    BindPackageRate(7, ddlPkgCategory7.SelectedItem.Text, TxtPackage7.Text);
                    CalculateValues();
                }
                else
                {
                    //BindPackageRate(7, ddlPkgCategory7.SelectedItem.Text, TxtPackage7.Text);
                    UpdateRABFiledsEdit_add(7, ddlPkgCategory7.SelectedItem.Text, TxtPackage7.Text, NoOfCycle);
                }
                ViewState["DdlPackageRate6"] = 0;
            }
            //}
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
    }

    protected void LinkButton6_Click(object sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrEmpty(TxtPackage7.Text) && DdlPackageRat6.SelectedValue != "Select" && !string.IsNullOrEmpty(DdlPackageRat6.SelectedValue))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "showpre('TR_Package8');showpre('TR_Package81');showpre('TR_Package82');", true);
                //Added By Vignesh
                if (hidScheme.Value == "130562" && Convert.ToString(Request.QueryString["reqtype"]) == "rerequest")
                {
                    ddlPkgCategory8.SelectedIndex = ddlPkgCategory1.Items.IndexOf(ddlPkgCategory1.Items.FindByText("CT MRI"));
                    ddlPkgCategory8_SelectedIndexChanged(null, null);
                    ddlPkgCategory8.Enabled = false;
                }
                if (hdn_isCovid.Value == "1")
                {
                    ddlPkgCategory8.SelectedIndex = ddlPkgCategory8.Items.IndexOf(ddlPkgCategory8.Items.FindByText("COVID"));
                    ddlPkgCategory8_SelectedIndexChanged(null, null);
                    ddlPkgCategory8.Enabled = false;
                    UpdatePanel55.Update();
                }
                else if (hdn_isCovid.Value != "1" && hidScheme.Value.ToString() != "119735")
                {
                    ddlPkgCategory8.Items.Remove(ddlPkgCategory8.Items.FindByText("COVID"));
                    UpdatePanel55.Update();
                }
                //added on 29-02-2022
                if (chkbxAccidentVictims.Checked == true)
                {
                    ddlPkgCategory8.SelectedIndex = ddlPkgCategory8.Items.IndexOf(ddlPkgCategory8.Items.FindByText("ACCIDENT VICTIMS"));
                    ddlPkgCategory8_SelectedIndexChanged(null, null);
                    ddlPkgCategory8.Enabled = false;
                    UpdatePanel55.Update();

                }//ended
                if (chkbxAcidVictims.Checked == true)
                {
                    ddlPkgCategory8.SelectedIndex = ddlPkgCategory8.Items.IndexOf(ddlPkgCategory8.Items.FindByText("ACID VICTIMS"));
                    ddlPkgCategory8_SelectedIndexChanged(null, null);
                    ddlPkgCategory8.Enabled = false;
                    UpdatePanel55.Update();

                }

            }
        }
        catch (Exception ex)
        {

            throw;
        }
    }

    protected void DdlPackageRat6_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DdlPackageRat6.SelectedIndex > 0)
            {
                double PackageRate = Convert.ToDouble(DdlPackageRat6.SelectedItem.Text);
                TxtSelrate7.Value = PackageRate.ToString();
                int NoOfCycle = (txtNoOfCyclePkg7.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg7.Text));
                ViewState["approved_count"] = 2;
                if (hdn_isCovid.Value == "1")
                {
                    CalculateValues();
                }
                else
                {
                    CalculateTreatmentCost(PackageRate, NoOfCycle);
                    UpdateRABFiledsEdit_add(0, ddlPkgCategory7.SelectedItem.Text, TxtPackage7.Text, NoOfCycle);
                }
                ViewState["DdlPackageRate6"] = Convert.ToDouble(DdlPackageRat6.SelectedItem.Text) * NoOfCycle;
                txtNoOfCyclePkg6.Enabled = false;

                if (hidScheme.Value.ToString() == "130555")
                {
                    txttcost.Value = txtSASTShare.Value;
                }
                else
                {
                    txttcost.Value = txtBasicPackagerate.Value;
                }
                RoundtheValue();
            }
            else
            {
                ViewState["DdlPackageRate6"] = 0;
                txtTotalPackageRate.Value = "0";
                txtBasicPackagerate.Value = "0";
                txtSASTShare.Value = "0";
                txtBeneficiaryShare.Value = "0";
                txttcost.Value = "0";
                txtNoOfCyclePkg7.Enabled = true;
            }

        }
        catch (Exception Ex)
        {
            throw;
        }
    }

    protected void DDlTreatingDoctor7_SelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = DDlTreatingDoctor7.SelectedItem.Value;
        try
        {

            FillTreatmentDetails(HospCode, SpecID, "7");
            if (DDlTreatingDoctor7.SelectedIndex == 0)
            {
                ddlDoctQualifiation7.Value = "";
                txtdphone6.Value = "";
                txtregno6.Value = "";
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
        }
    }
    protected void ddlPkgCategory8_SelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = Convert.ToString(ddlPkgCategory8.SelectedItem.Value);
        try
        {
            DDlTreatingDoctor8.Items.Clear();
            ddlDoctQualifiation8.Value = "";
            txtdphone8.Value = "";
            txtregno8.Value = "";
            if (ddlPkgCategory8.SelectedIndex > 0)
            {
                FillEmpSpecialistInfoGrid(HospCode, SpecID, "8");
            }
            DDlTreatingDoctor8.Enabled = true;
            txtNoOfCyclePkg8.Enabled = true;
            DdlPackageRat8.Items.Clear();
            TxtPackage8.Text = "";
            TxtHidRebind8.Value = "";
            // GV_Investigation1.Visible = false;
            DdlPackageRat8.Items.Clear();

            if (DdlPackageRat8.SelectedIndex > 0)
            {
                int NoOfCycle = (txtNoOfCyclePkg8.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg8.Text));
                UpdateRABFiledsEdit_add(8, ddlPkgCategory8.SelectedItem.Text, TxtPackage8.Text, NoOfCycle);
            }
            else
            {
                txtTotalPackageRate.Value = Convert.ToString(ViewState["dblTotalPackageRate1"]);
                txtBasicPackagerate.Value = Convert.ToString(ViewState["dblBasicPackageRate1"]);
                txtSASTShare.Value = Convert.ToString(ViewState["dblSastShare1"]);
                txtBeneficiaryShare.Value = Convert.ToString(ViewState["dblBeneficiaryShare1"]);
                //txttcost.Value = Convert.ToString(ViewState["treatmentCost1"]);

                txttcost.Value = txtSASTShare.Value;
            }
            if (hidScheme.Value.ToString() == "119735")
            {
                if (ddlPkgCategory8.SelectedItem.Text == "COVID")
                {
                    divCovid.Visible = true;
                    if (string.IsNullOrEmpty(Convert.ToString(ViewState["covid_ref_id"])))
                        txtCovidRefId.Enabled = true;
                    txtNatIdType.Visible = false;
                    txtNatIdNo.Visible = false;
                    UpdatePanel76.Update();
                }
                else
                {
                    divCovid.Visible = false;
                    txtCovidRefId.Enabled = false;
                    UpdatePanel76.Update();
                }
            }
            //added on 27-06-2022
            if (hidScheme.Value.ToString() == "130555")
            {
                if (ddlPkgCategory8.SelectedItem.Text == "ACCIDENT VICTIMS")
                {
                    hdnaccidentVictims.Value = "1";
                    UpdatePanel76.Update();
                }
                if (ddlPkgCategory8.SelectedItem.Text == "ACID VICTIMS")
                {
                    hdnAcidVictim.Value = "1";
                    UpdatePanel76.Update();
                }
            }
            //ended
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            txttcost.Value = "0";

            UpdatePanel42.Update();
        }
    }

    protected void TxtPackage8_TextChanged(object sender, EventArgs e)
    {
        try
        {
            fillpackage5grid();

            //if ((Request.QueryString["refno"] != null) && (Request.QueryString["reqtype"] != null))
            //{
            //if (TxtPackage4.Text.Trim().Length > 2)
            {
                txtNoOfCyclePkg8.Enabled = true;
                int NoOfCycle = (txtNoOfCyclePkg8.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg8.Text));
                if (hdn_isCovid.Value == "1")
                {
                    BindPackageRate(8, ddlPkgCategory8.SelectedItem.Text, TxtPackage8.Text);
                    CalculateValues();
                }
                else
                {
                    //BindPackageRate(8, ddlPkgCategory8.SelectedItem.Text, TxtPackage8.Text);
                    UpdateRABFiledsEdit_add(8, ddlPkgCategory8.SelectedItem.Text, TxtPackage8.Text, NoOfCycle);
                }
                ViewState["DdlPackageRate8"] = 0;
            }
            //}
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
    }

    protected void LinkButton7_Click(object sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrEmpty(TxtPackage8.Text) && DdlPackageRat8.SelectedValue != "Select" && !string.IsNullOrEmpty(DdlPackageRat8.SelectedValue))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "showpre('TR_Package9');showpre('TR_Package91');showpre('TR_Package92');", true);
                //Added By Vignesh
                if (hidScheme.Value == "130562" && Convert.ToString(Request.QueryString["reqtype"]) == "rerequest")
                {
                    ddlPkgCategory9.SelectedIndex = ddlPkgCategory1.Items.IndexOf(ddlPkgCategory1.Items.FindByText("CT MRI"));
                    ddlPkgCategory9_SelectedIndexChanged(null, null);
                    ddlPkgCategory9.Enabled = false;
                }
                if (hdn_isCovid.Value == "1")
                {
                    ddlPkgCategory9.SelectedIndex = ddlPkgCategory9.Items.IndexOf(ddlPkgCategory9.Items.FindByText("COVID"));
                    ddlPkgCategory9_SelectedIndexChanged(null, null);
                    ddlPkgCategory9.Enabled = false;
                    UpdatePanel62.Update();
                }
                else if (hdn_isCovid.Value != "1" && hidScheme.Value.ToString() != "119735")
                {
                    ddlPkgCategory9.Items.Remove(ddlPkgCategory9.Items.FindByText("COVID"));
                    UpdatePanel62.Update();
                }

                //added on 29-02-2022
                if (chkbxAccidentVictims.Checked == true)
                {
                    ddlPkgCategory9.SelectedIndex = ddlPkgCategory9.Items.IndexOf(ddlPkgCategory9.Items.FindByText("ACCIDENT VICTIMS"));
                    ddlPkgCategory9_SelectedIndexChanged(null, null);
                    ddlPkgCategory9.Enabled = false;
                    UpdatePanel62.Update();

                }//ended
                if (chkbxAcidVictims.Checked == true)
                {
                    ddlPkgCategory9.SelectedIndex = ddlPkgCategory9.Items.IndexOf(ddlPkgCategory9.Items.FindByText("ACID VICTIMS"));
                    ddlPkgCategory9_SelectedIndexChanged(null, null);
                    ddlPkgCategory9.Enabled = false;
                    UpdatePanel62.Update();

                }
            }
        }
        catch (Exception ex)
        {

            throw;
        }
    }

    protected void DdlPackageRat8_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DdlPackageRat8.SelectedIndex > 0)
            {
                double PackageRate = Convert.ToDouble(DdlPackageRat8.SelectedItem.Text);
                TxtSelrate8.Value = PackageRate.ToString();
                int NoOfCycle = (txtNoOfCyclePkg8.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg8.Text));
                ViewState["approved_count"] = 2;
                if (hdn_isCovid.Value == "1")
                {
                    CalculateValues();
                }
                else
                {
                    CalculateTreatmentCost(PackageRate, NoOfCycle);
                    UpdateRABFiledsEdit_add(0, ddlPkgCategory8.SelectedItem.Text, TxtPackage8.Text, NoOfCycle);
                }
                ViewState["DdlPackageRate8"] = Convert.ToDouble(DdlPackageRat8.SelectedItem.Text) * NoOfCycle;
                txtNoOfCyclePkg6.Enabled = false;

                if (hidScheme.Value.ToString() == "130555")
                {
                    txttcost.Value = txtSASTShare.Value;
                }
                else
                {
                    txttcost.Value = txtBasicPackagerate.Value;
                }
                RoundtheValue();
            }
            else
            {
                ViewState["DdlPackageRate8"] = 0;
                txtTotalPackageRate.Value = "0";
                txtBasicPackagerate.Value = "0";
                txtSASTShare.Value = "0";
                txtBeneficiaryShare.Value = "0";
                txttcost.Value = "0";
                txtNoOfCyclePkg7.Enabled = true;
            }

        }
        catch (Exception Ex)
        {
            throw;
        }
    }

    protected void DDlTreatingDoctor8_SelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = DDlTreatingDoctor8.SelectedItem.Value;
        try
        {

            FillTreatmentDetails(HospCode, SpecID, "8");
            if (DDlTreatingDoctor8.SelectedIndex == 0)
            {
                ddlDoctQualifiation8.Value = "";
                txtdphone6.Value = "";
                txtregno6.Value = "";
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
        }
    }
    protected void ddlPkgCategory9_SelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = Convert.ToString(ddlPkgCategory9.SelectedItem.Value);
        try
        {
            DDlTreatingDoctor9.Items.Clear();
            ddlDoctQualifiation9.Value = "";
            txtdphone9.Value = "";
            txtregno9.Value = "";
            if (ddlPkgCategory9.SelectedIndex > 0)
            {
                FillEmpSpecialistInfoGrid(HospCode, SpecID, "9");
            }
            DDlTreatingDoctor9.Enabled = true;
            txtNoOfCyclePkg9.Enabled = true;
            DdlPackageRat9.Items.Clear();
            TxtPackage9.Text = "";
            TxtHidRebind9.Value = "";
            // GV_Investigation1.Visible = false;
            DdlPackageRat9.Items.Clear();

            if (DdlPackageRat9.SelectedIndex > 0)
            {
                int NoOfCycle = (txtNoOfCyclePkg9.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg9.Text));
                UpdateRABFiledsEdit_add(9, ddlPkgCategory9.SelectedItem.Text, TxtPackage9.Text, NoOfCycle);
            }
            else
            {
                txtTotalPackageRate.Value = Convert.ToString(ViewState["dblTotalPackageRate1"]);
                txtBasicPackagerate.Value = Convert.ToString(ViewState["dblBasicPackageRate1"]);
                txtSASTShare.Value = Convert.ToString(ViewState["dblSastShare1"]);
                txtBeneficiaryShare.Value = Convert.ToString(ViewState["dblBeneficiaryShare1"]);
                //txttcost.Value = Convert.ToString(ViewState["treatmentCost1"]);

                txttcost.Value = txtSASTShare.Value;
            }
            if (hidScheme.Value.ToString() == "119735")
            {
                if (ddlPkgCategory9.SelectedItem.Text == "COVID")
                {
                    divCovid.Visible = true;
                    if (string.IsNullOrEmpty(Convert.ToString(ViewState["covid_ref_id"])))
                        txtCovidRefId.Enabled = true;
                    txtNatIdType.Visible = false;
                    txtNatIdNo.Visible = false;
                    UpdatePanel76.Update();
                }
                else
                {
                    divCovid.Visible = false;
                    txtCovidRefId.Enabled = false;
                    UpdatePanel76.Update();
                }
            }
            //added on 27-06-2022
            if (hidScheme.Value.ToString() == "130555")
            {
                if (ddlPkgCategory9.SelectedItem.Text == "ACCIDENT VICTIMS")
                {
                    hdnaccidentVictims.Value = "1";
                    UpdatePanel76.Update();
                }
                if (ddlPkgCategory9.SelectedItem.Text == "ACID VICTIMS")
                {
                    hdnAcidVictim.Value = "1";
                    UpdatePanel76.Update();
                }
            }
            //ended

        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            txttcost.Value = "0";

            UpdatePanel42.Update();
        }
    }

    protected void TxtPackage9_TextChanged(object sender, EventArgs e)
    {
        try
        {
            fillpackage5grid();

            //if ((Request.QueryString["refno"] != null) && (Request.QueryString["reqtype"] != null))
            //{
            //if (TxtPackage4.Text.Trim().Length > 2)
            {
                txtNoOfCyclePkg9.Enabled = true;
                int NoOfCycle = (txtNoOfCyclePkg9.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg9.Text));
                if (hdn_isCovid.Value == "1")
                {
                    BindPackageRate(9, ddlPkgCategory9.SelectedItem.Text, TxtPackage9.Text);
                    CalculateValues();
                }
                else
                {
                    //BindPackageRate(9, ddlPkgCategory9.SelectedItem.Text, TxtPackage9.Text);
                    UpdateRABFiledsEdit_add(9, ddlPkgCategory9.SelectedItem.Text, TxtPackage9.Text, NoOfCycle);
                }
                ViewState["DdlPackageRate9"] = 0;
            }
            //}
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
    }

    protected void LinkButton8_Click(object sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrEmpty(TxtPackage9.Text) && DdlPackageRat9.SelectedValue != "Select" && !string.IsNullOrEmpty(DdlPackageRat9.SelectedValue))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "showpre('TR_Package10');showpre('TR_Package101');showpre('TR_Package102');", true);
                //Added By Vignesh
                if (hidScheme.Value == "130562" && Convert.ToString(Request.QueryString["reqtype"]) == "rerequest")
                {
                    ddlPkgCategory10.SelectedIndex = ddlPkgCategory1.Items.IndexOf(ddlPkgCategory1.Items.FindByText("CT MRI"));
                    ddlPkgCategory10_SelectedIndexChanged(null, null);
                    ddlPkgCategory10.Enabled = false;
                }
                if (hdn_isCovid.Value == "1")
                {
                    ddlPkgCategory10.SelectedIndex = ddlPkgCategory10.Items.IndexOf(ddlPkgCategory10.Items.FindByText("COVID"));
                    ddlPkgCategory10_SelectedIndexChanged(null, null);
                    ddlPkgCategory10.Enabled = false;
                    UpdatePanel69.Update();
                }
                else if (hdn_isCovid.Value != "1" && hidScheme.Value.ToString() != "119735")
                {
                    ddlPkgCategory10.Items.Remove(ddlPkgCategory10.Items.FindByText("COVID"));
                    UpdatePanel69.Update();
                }

                //added on 29-02-2022
                if (chkbxAccidentVictims.Checked == true)
                {
                    ddlPkgCategory10.SelectedIndex = ddlPkgCategory10.Items.IndexOf(ddlPkgCategory10.Items.FindByText("ACCIDENT VICTIMS"));
                    ddlPkgCategory10_SelectedIndexChanged(null, null);
                    ddlPkgCategory10.Enabled = false;
                    UpdatePanel69.Update();

                }//ended
                if (chkbxAcidVictims.Checked == true)
                {
                    ddlPkgCategory10.SelectedIndex = ddlPkgCategory10.Items.IndexOf(ddlPkgCategory10.Items.FindByText("ACID VICTIMS"));
                    ddlPkgCategory10_SelectedIndexChanged(null, null);
                    ddlPkgCategory10.Enabled = false;
                    UpdatePanel69.Update();

                }
            }
        }
        catch (Exception ex)
        {

            throw;
        }
    }

    protected void DdlPackageRat9_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DdlPackageRat9.SelectedIndex > 0)
            {
                double PackageRate = Convert.ToDouble(DdlPackageRat9.SelectedItem.Text);
                TxtSelrate9.Value = PackageRate.ToString();
                int NoOfCycle = (txtNoOfCyclePkg9.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg9.Text));
                ViewState["approved_count"] = 2;
                if (hdn_isCovid.Value == "1")
                {
                    CalculateValues();
                }
                else
                {
                    CalculateTreatmentCost(PackageRate, NoOfCycle);
                    UpdateRABFiledsEdit_add(0, ddlPkgCategory9.SelectedItem.Text, TxtPackage9.Text, NoOfCycle);
                }
                ViewState["DdlPackageRate9"] = Convert.ToDouble(DdlPackageRat9.SelectedItem.Text) * NoOfCycle;
                txtNoOfCyclePkg6.Enabled = false;

                if (hidScheme.Value.ToString() == "130555")
                {
                    txttcost.Value = txtSASTShare.Value;
                }
                else
                {
                    txttcost.Value = txtBasicPackagerate.Value;
                }
                RoundtheValue();
            }
            else
            {
                ViewState["DdlPackageRate8"] = 0;
                txtTotalPackageRate.Value = "0";
                txtBasicPackagerate.Value = "0";
                txtSASTShare.Value = "0";
                txtBeneficiaryShare.Value = "0";
                txttcost.Value = "0";
                txtNoOfCyclePkg9.Enabled = true;
            }

        }
        catch (Exception Ex)
        {
            throw;
        }
    }

    protected void DDlTreatingDoctor9_SelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = DDlTreatingDoctor9.SelectedItem.Value;
        try
        {

            FillTreatmentDetails(HospCode, SpecID, "9");
            if (DDlTreatingDoctor9.SelectedIndex == 0)
            {
                ddlDoctQualifiation8.Value = "";
                txtdphone6.Value = "";
                txtregno6.Value = "";
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
        }
    }
    protected void ddlPkgCategory10_SelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = Convert.ToString(ddlPkgCategory10.SelectedItem.Value);
        try
        {
            DDlTreatingDoctor10.Items.Clear();
            ddlDoctQualifiation10.Value = "";
            txtdphone10.Value = "";
            txtregno10.Value = "";
            if (ddlPkgCategory10.SelectedIndex > 0)
            {
                FillEmpSpecialistInfoGrid(HospCode, SpecID, "10");
            }
            DDlTreatingDoctor10.Enabled = true;
            txtNoOfCyclePkg10.Enabled = true;
            DdlPackageRat10.Items.Clear();
            TxtPackage10.Text = "";
            TxtHidRebind10.Value = "";
            // GV_Investigation1.Visible = false;
            DdlPackageRat10.Items.Clear();

            if (DdlPackageRat10.SelectedIndex > 0)
            {
                int NoOfCycle = (txtNoOfCyclePkg9.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg10.Text));
                UpdateRABFiledsEdit_add(10, ddlPkgCategory10.SelectedItem.Text, TxtPackage10.Text, NoOfCycle);
            }
            else
            {
                txtTotalPackageRate.Value = Convert.ToString(ViewState["dblTotalPackageRate1"]);
                txtBasicPackagerate.Value = Convert.ToString(ViewState["dblBasicPackageRate1"]);
                txtSASTShare.Value = Convert.ToString(ViewState["dblSastShare1"]);
                txtBeneficiaryShare.Value = Convert.ToString(ViewState["dblBeneficiaryShare1"]);
                //txttcost.Value = Convert.ToString(ViewState["treatmentCost1"]);

                txttcost.Value = txtSASTShare.Value;
            }
            if (hidScheme.Value.ToString() == "119735")
            {
                if (ddlPkgCategory10.SelectedItem.Text == "COVID")
                {
                    divCovid.Visible = true;
                    if (string.IsNullOrEmpty(Convert.ToString(ViewState["covid_ref_id"])))
                        txtCovidRefId.Enabled = true;
                    txtNatIdType.Visible = false;
                    txtNatIdNo.Visible = false;
                    UpdatePanel76.Update();
                }
                else
                {
                    divCovid.Visible = false;
                    txtCovidRefId.Enabled = false;
                    UpdatePanel76.Update();
                }
            }
            //added on 27-06-2022
            if (hidScheme.Value.ToString() == "130555")
            {
                if (ddlPkgCategory10.SelectedItem.Text == "ACCIDENT VICTIMS")
                {
                    hdnaccidentVictims.Value = "1";
                    UpdatePanel76.Update();
                }
                if (ddlPkgCategory10.SelectedItem.Text == "ACID VICTIMS")
                {
                    hdnAcidVictim.Value = "1";
                    UpdatePanel76.Update();
                }
            }
            //ended
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            txttcost.Value = "0";

            UpdatePanel42.Update();
        }
    }

    protected void TxtPackage10_TextChanged(object sender, EventArgs e)
    {
        try
        {
            fillpackage5grid();

            //if ((Request.QueryString["refno"] != null) && (Request.QueryString["reqtype"] != null))
            //{
            //if (TxtPackage4.Text.Trim().Length > 2)
            {
                txtNoOfCyclePkg10.Enabled = true;
                int NoOfCycle = (txtNoOfCyclePkg10.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg10.Text));
                if (hdn_isCovid.Value == "1")
                {
                    BindPackageRate(10, ddlPkgCategory10.SelectedItem.Text, TxtPackage10.Text);
                    CalculateValues();
                }
                else
                {
                    // BindPackageRate(10, ddlPkgCategory10.SelectedItem.Text, TxtPackage10.Text);
                    UpdateRABFiledsEdit_add(10, ddlPkgCategory10.SelectedItem.Text, TxtPackage10.Text, NoOfCycle);
                }
                ViewState["DdlPackageRate9"] = 0;
            }
            //}
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
    }
    protected void DdlPackageRat10_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DdlPackageRat10.SelectedIndex > 0)
            {
                double PackageRate = Convert.ToDouble(DdlPackageRat10.SelectedItem.Text);
                TxtSelrate10.Value = PackageRate.ToString();
                int NoOfCycle = (txtNoOfCyclePkg10.Text.Trim().Length == 0 ? 1 : Convert.ToInt32(txtNoOfCyclePkg10.Text));
                ViewState["approved_count"] = 2;
                if (hdn_isCovid.Value == "1")
                {
                    CalculateValues();
                }
                else
                {
                    CalculateTreatmentCost(PackageRate, NoOfCycle);
                    UpdateRABFiledsEdit_add(0, ddlPkgCategory10.SelectedItem.Text, TxtPackage10.Text, NoOfCycle);
                }
                ViewState["DdlPackageRate10"] = Convert.ToDouble(DdlPackageRat10.SelectedItem.Text) * NoOfCycle;
                txtNoOfCyclePkg6.Enabled = false;

                if (hidScheme.Value.ToString() == "130555")
                {
                    txttcost.Value = txtSASTShare.Value;
                }
                else
                {
                    txttcost.Value = txtBasicPackagerate.Value;
                }
                RoundtheValue();
            }
            else
            {
                ViewState["DdlPackageRate8"] = 0;
                txtTotalPackageRate.Value = "0";
                txtBasicPackagerate.Value = "0";
                txtSASTShare.Value = "0";
                txtBeneficiaryShare.Value = "0";
                txttcost.Value = "0";
                txtNoOfCyclePkg10.Enabled = true;
            }

        }
        catch (Exception Ex)
        {
            throw;
        }
    }

    protected void DDlTreatingDoctor10_SelectedIndexChanged(object sender, EventArgs e)
    {
        string HospCode = Convert.ToString(Session["entitycode"]);
        string SpecID = DDlTreatingDoctor10.SelectedItem.Value;
        try
        {

            FillTreatmentDetails(HospCode, SpecID, "10");
            if (DDlTreatingDoctor10.SelectedIndex == 0)
            {
                ddlDoctQualifiation10.Value = "";
                txtdphone10.Value = "";
                txtregno10.Value = "";
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
        }
    }

    protected void LinkButton4_Click(object sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrEmpty(TxtPackage4.Text) && ddlPkgCategory5.SelectedValue != "Select" && !string.IsNullOrEmpty(ddlPkgCategory5.SelectedValue))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "showpre('TR_Package6');showpre('TR_Package61');showpre('TR_Package62');", true);
                //Added By Vignesh
                if (hidScheme.Value == "130562" && Convert.ToString(Request.QueryString["reqtype"]) == "rerequest")
                {
                    ddlPkgCategory6.SelectedIndex = ddlPkgCategory1.Items.IndexOf(ddlPkgCategory1.Items.FindByText("CT MRI"));
                    ddlPkgCategory6_SelectedIndexChanged(null, null);
                    ddlPkgCategory6.Enabled = false;
                }
                if (hdn_isCovid.Value == "1")
                {
                    ddlPkgCategory6.SelectedIndex = ddlPkgCategory6.Items.IndexOf(ddlPkgCategory6.Items.FindByText("COVID"));
                    ddlPkgCategory6_SelectedIndexChanged(null, null);
                    ddlPkgCategory6.Enabled = false;
                    UpdatePanel41.Update();
                }
                else if (hdn_isCovid.Value != "1" && hidScheme.Value.ToString() != "119735")
                {
                    ddlPkgCategory6.Items.Remove(ddlPkgCategory6.Items.FindByText("COVID"));
                    UpdatePanel41.Update();
                }
                //added on 29-02-2022
                if (chkbxAccidentVictims.Checked == true)
                {
                    ddlPkgCategory6.SelectedIndex = ddlPkgCategory6.Items.IndexOf(ddlPkgCategory6.Items.FindByText("ACCIDENT VICTIMS"));
                    ddlPkgCategory6_SelectedIndexChanged(null, null);
                    ddlPkgCategory6.Enabled = false;
                    UpdatePanel41.Update();

                }//ended
                if (chkbxAcidVictims.Checked == true)
                {
                    ddlPkgCategory6.SelectedIndex = ddlPkgCategory6.Items.IndexOf(ddlPkgCategory6.Items.FindByText("ACID VICTIMS"));
                    ddlPkgCategory6_SelectedIndexChanged(null, null);
                    ddlPkgCategory6.Enabled = false;
                    UpdatePanel41.Update();

                }
            }
        }
        catch (Exception ex)
        {

            throw;
        }
    }
    private void fillpackage6grid()
    {
        string tpacode = "";
        string packagename6 = "";
        DataTable dt = null;
        DataTable dt1 = null;
        PreAuthBAL objPreAuthBAL = null;
        try
        {
            dt = new DataTable();
            objPreAuthBAL = new PreAuthBAL();
            tpacode = DdlProvider.SelectedValue;
            packagename6 = TxtPackage6.Text.Trim();
            dt = objPreAuthBAL.fillpackagegridview(tpacode, packagename6);
            if (dt.Rows.Count > 0)
            {
                GV_Investigation6.DataSource = dt;
                GV_Investigation6.DataBind();
            }
            else
            {
                GV_Investigation6.DataSource = dt1;
                GV_Investigation6.DataBind();
            }
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }
    private void fillpackage7grid()
    {
        string tpacode = "";
        string packagename7 = "";
        DataTable dt = null;
        DataTable dt1 = null;
        PreAuthBAL objPreAuthBAL = null;
        try
        {
            dt = new DataTable();
            objPreAuthBAL = new PreAuthBAL();
            tpacode = DdlProvider.SelectedValue;
            packagename7 = TxtPackage7.Text.Trim();
            dt = objPreAuthBAL.fillpackagegridview(tpacode, packagename7);
            if (dt.Rows.Count > 0)
            {
                GV_Investigation7.DataSource = dt;
                GV_Investigation7.DataBind();
            }
            else
            {
                GV_Investigation7.DataSource = dt1;
                GV_Investigation7.DataBind();
            }
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }
    private void fillpackage8grid()
    {
        string tpacode = "";
        string packagename8 = "";
        DataTable dt = null;
        DataTable dt1 = null;
        PreAuthBAL objPreAuthBAL = null;
        try
        {
            dt = new DataTable();
            objPreAuthBAL = new PreAuthBAL();
            tpacode = DdlProvider.SelectedValue;
            packagename8 = TxtPackage8.Text.Trim();
            dt = objPreAuthBAL.fillpackagegridview(tpacode, packagename8);
            if (dt.Rows.Count > 0)
            {
                GV_Investigation8.DataSource = dt;
                GV_Investigation8.DataBind();
            }
            else
            {
                GV_Investigation8.DataSource = dt1;
                GV_Investigation8.DataBind();
            }
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }
    private void fillpackage9grid()
    {
        string tpacode = "";
        string packagename9 = "";
        DataTable dt = null;
        DataTable dt1 = null;
        PreAuthBAL objPreAuthBAL = null;
        try
        {
            dt = new DataTable();
            objPreAuthBAL = new PreAuthBAL();
            tpacode = DdlProvider.SelectedValue;
            packagename9 = TxtPackage9.Text.Trim();
            dt = objPreAuthBAL.fillpackagegridview(tpacode, packagename9);
            if (dt.Rows.Count > 0)
            {
                GV_Investigation9.DataSource = dt;
                GV_Investigation9.DataBind();
            }
            else
            {
                GV_Investigation9.DataSource = dt1;
                GV_Investigation9.DataBind();
            }
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }
    private void fillpackage10grid()
    {
        string tpacode = "";
        string packagename10 = "";
        DataTable dt = null;
        DataTable dt1 = null;
        PreAuthBAL objPreAuthBAL = null;
        try
        {
            dt = new DataTable();
            objPreAuthBAL = new PreAuthBAL();
            tpacode = DdlProvider.SelectedValue;
            packagename10 = TxtPackage10.Text.Trim();
            dt = objPreAuthBAL.fillpackagegridview(tpacode, packagename10);
            if (dt.Rows.Count > 0)
            {
                GV_Investigation10.DataSource = dt;
                GV_Investigation10.DataBind();
            }
            else
            {
                GV_Investigation10.DataSource = dt1;
                GV_Investigation10.DataBind();
            }
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. !!" + "There seems to be Exception..Please contact IT team  ";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    protected void rbtnTreatementType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbtnTreatementType.Text == "S")
        {
            supsurgeryDt.Visible = true;
        }
        else
        {
            supsurgeryDt.Visible = false;
        }
    }




    protected void lbFile3_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = lbFile3.Text.Trim();
            Download_Click(filename);
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!" + "There seems to be Exception..Please contact IT team  ";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }

    }

    protected void lbFile4_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = lbFile4.Text.Trim();
            Download_Click(filename);
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!" + "There seems to be Exception..Please contact IT team  ";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
    }
    protected void lbFile5_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = lbFile5.Text.Trim();
            Download_Click(filename);
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Problem !!" + "There seems to be Exception..Please contact IT team  ";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be Exception..Please contact IT team  ";
        }
    }

    protected void ImgbtnKutumba_Click(object sender, ImageClickEventArgs e)
    //  protected void ImgbtnKutumba_Click(object sender, EventArgs e)
    {

        if (ddlDistrict.SelectedItem.Text == "Select District")
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('Please Select District !!' );", true);
            UpdatePanel5.Update();
            return;
        }
        if (ddlTaluk.SelectedIndex < 1)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('Please Select Taluk !!' );", true);
            UpdatePanel5.Update();
            return;
        }
        if (txtKutumbaID.Value.Trim().Length < 1)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('Please Enter Family Card No !!' );", true);
            UpdatePanel5.Update();
            return;
        }
        try
        {
            string searchType = string.Empty;
            if (ddlKutumba.SelectedValue.Equals("A"))
            {
                searchType = "A";
            }
            else
            {
                searchType = "R";
            }
            ViewState["KutumbasearchType"] = searchType;
            GetKutumbaDetails(txtKutumbaID.Value, searchType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public void GetKutumbaDetails(string Cardno, string IsAadharRationCard)
    {
        object data = string.Empty;
        string HashedMAc = string.Empty;
        string ClientCode = ConfigurationManager.AppSettings["Kutumba_ClientID"].ToString();
        string HMac_Key = ConfigurationManager.AppSettings["HMac_Key"].ToString();
        string Kutumba_AES_KEY = ConfigurationManager.AppSettings["Kutumba_AES_KEY"].ToString();
        string Kutumba_IV_KEY = ConfigurationManager.AppSettings["Kutumba_IV_KEY"].ToString();
        string URL = ConfigurationManager.AppSettings["Kutumba_URL"].ToString();
        string FinalHashedMAc = string.Empty;
        Kutumba KutumbaMembers = new Kutumba();
        if (IsAadharRationCard.Equals("A"))
        {
            string hashedAadhar = generateHash(Cardno);
            HashedMAc = ClientCode + "___" + hashedAadhar + "_";
            KutumbaMembers.RC_Number = "";

            KutumbaMembers.Aadhar_No = hashedAadhar;
            KutumbaMembers.UIDType = "1";
        }
        else
        {
            HashedMAc = ClientCode + "__" + Cardno + "__";
            KutumbaMembers.RC_Number = Cardno;
            KutumbaMembers.Aadhar_No = "";
            KutumbaMembers.UIDType = "0";
        }
        FinalHashedMAc = HashHMACHex(HMac_Key, HashedMAc);

        KutumbaMembers.DeptID = "";
        KutumbaMembers.BenID = "";
        KutumbaMembers.ClientCode = ClientCode;
        KutumbaMembers.HashedMac = FinalHashedMAc;
        KutumbaMembers.APIVersion = "1.0";
        KutumbaMembers.IsPhotoRequired = "1";
        KutumbaMembers.Member_ID = "";
        KutumbaMembers.Mobile_No = "";
        KutumbaMembers.Request_ID = "0123456789";


        try
        {
            // string  RequestJson = null;
            object RequestJson = Newtonsoft.Json.JsonConvert.SerializeObject(KutumbaMembers);
            HttpWebRequest myWebRequest = (HttpWebRequest)WebRequest.Create(URL);
            myWebRequest.Method = "post";
            myWebRequest.Timeout = 180000;
            myWebRequest.ContentType = "application/json";
            myWebRequest.Accept = "application/json";
            const SslProtocols _Tls12 = (SslProtocols)0x00000C00;
            const SecurityProtocolType Tls12 = (SecurityProtocolType)_Tls12;
            ServicePointManager.SecurityProtocol = Tls12;
            using (var streamWriter = new StreamWriter(myWebRequest.GetRequestStream()))
            {
                streamWriter.Write(RequestJson);
            }
            // myWebRequest.ContentLength = 0;            
            WebResponse response = myWebRequest.GetResponse();
            string responseData = new StreamReader(response.GetResponseStream()).ReadToEnd();
            KutumbaResponse APIResponse = JsonConvert.DeserializeObject<KutumbaResponse>(responseData);
            string Resultdata = APIResponse.EncResultData;
            if (!string.IsNullOrEmpty(Resultdata))
            {
                string DecryptData = DecryptString(Kutumba_AES_KEY, Kutumba_IV_KEY, Resultdata);

                DataTable dtresult = Tabulate(DecryptData);
                //binding
                // ResponseData decyptResponse = JsonConvert.DeserializeObject<ResponseData>(DecryptData);
                // txtAddress.Value = dtresult.Rows[0]["MBR_ADDRESS"].ToString();
                // txtpname.Value= dtresult.Rows[0]["MEMBER_NAME_ENG"].ToString();
                //gvKutumba.DataSource = dtresult;
                //gvKutumba.DataBind();
                //UpdatePanel224.Update();
                //ModalPopupExtender1.Show();
                //updatepanel6.Update();
                //updatepanel8.Update();
                //
                if (dtresult != null && dtresult.Rows.Count > 0)
                {
                    if (dtresult.Rows.Count > 0)
                    {
                        //ddlFamilyCardType.ClearSelection();
                        //btnCapture.Enabled = false;
                        //BtnValidateAadhaar.Enabled = false;
                        //BtnRequestOtp.Enabled = false;
                        //txtOTP.Enabled = false;
                        //BtnValidateotpAadhaar.Enabled = false;


                        DataColumnCollection columns = dtresult.Columns;
                        //  string distcode = ViewState["district_code"].ToString();
                        // if (columns.Contains("LGD_Codes"). ToString().Equals(distcode))

                        if (columns.Contains("ErrorInfo"))
                        {
                            if (dtresult.Rows[0]["ErrorInfo"].ToString() != null)
                            {
                                string msg = dtresult.Rows[0]["ErrorInfo"].ToString();
                                MessageLBL.Text = msg;
                                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('" + msg + "' );", true);
                                UpdatePanel5.Update();
                                return;
                            }
                        }


                        foreach (DataRow row in dtresult.Rows)
                        {
                            //string y = "A";
                            string y = "P";
                            string status = row["Kutumba_ID_status"].ToString();
                            if (y == status)
                            {
                                row["Kutumba_ID_status"] = "Active";
                            }
                            else
                            {
                                row["Kutumba_ID_status"] = "In Active";
                            }
                            dtresult.AcceptChanges();
                        }
                        Boolean columnExists = dtresult.Columns.Contains("MBR_DOB");
                        if (!columnExists)
                        {
                            dtresult.Columns.Add("MBR_DOB");
                        }
                        gvKutumba.DataSource = dtresult;
                        gvKutumba.DataBind();
                        gvKutumba.Visible = true;
                        // ddlmastercast.SelectedItem.Text = dtresult.Rows[0]["MBR_CASTE"].ToString();
                        TxtVillage.Text = dtresult.Rows[0]["MBR_ADDRESS"].ToString();
                        bool isvalid = false;
                        isvalid = isValid(dtresult.Rows[0]["MBR_ADDRESS"].ToString());
                        //if (isvalid)
                        //{
                        //    txtFamilyHeadName.Value = dtresult.Rows[0]["MEMBER_NAME_ENG"].ToString();
                        //}
                        //else
                        //{
                        //    txtFamilyHeadName.Value = dtresult.Rows[0]["MEMBER_NAME_ENG"].ToString();
                        //}
                        //Txt_FamilyHeadDob.Value = dtresult.Rows[0]["MBR_DOB"].ToString();
                        //txtFamilyHeadName.Disabled = true;
                        //ddlDistrict.Enabled = false;
                        //ddlTaluk.Enabled = false;
                        //btnSubmit.Visible = false;
                        //txtFamilyCardNo.Disabled = true;
                        // UpdatePanel224.Update();
                        ModalPopupExtender1.Show();
                        //  updatepanel6.Update();
                        // updatepanel8.Update();
                        UpdatePanel77.Update();
                        UpdatePanel36.Update();

                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('NO Record Found !!' );", true);
                        MessageLBL.Text = "NO Record Found !!";
                        BtnSubmit.Visible = false;
                        // UpdatePanel224.Update();
                        UpdatePanel77.Update();
                        return;
                    }
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('NO Record Found !!' );", true);

                    MessageLBL.Text = "NO Record Found !!";
                    BtnSubmit.Visible = false;
                    UpdatePanel36.Update();
                    UpdatePanel77.Update();
                    return;
                }
            }
            else
            {
                string msg = APIResponse.StatusText.ToString();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ScriptKey", "alert('" + msg + "' );", true);
            }
        }
        catch (Exception ex)
        {
            //string msg = "There seems to be an Exception.  !!" + ex.ToString();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ScriptKey", "alert('The Kutumba Service is not responding. Please try after some time.');", true);

            // MessageLBL.Text = "There seems to be an Exception.  !!" + ex.ToString();
            BtnSubmit.Visible = false;
            UpdatePanel77.Update();
            UpdatePanel36.Update();
        }
        finally
        {
            UpdatePanel77.Update();
            UpdatePanel36.Update();
        }

    }
    protected void btnOK1_Click(object sender, EventArgs e)
    {
        ViewState["BEN_FETCH_CARD_TYPE"] = "kutumba";
        string TPACodeY = DdlProvider.SelectedValue;
        bool res = GetkutumbaMember_Details();

        if (res == false)
        {
            if (ViewState["ActiveUser"].ToString().Equals("Y"))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('Please Select Member To Submit?');", true);
            }
            ModalPopupExtender1.Show();
        }
        else
        {
            //fillcategory1(TPACodeY);
            //fillcategory2(TPACodeY);
            //fillcategory3(TPACodeY);
            //fillcategory4(TPACodeY);
            //fillcategory5(TPACodeY);
            //fillcategory6(TPACodeY);
            //fillcategory7(TPACodeY);
            //fillcategory8(TPACodeY);
            //fillcategory9(TPACodeY);
            //fillcategory10(TPACodeY);
        }
        // UpdatePanel123.Update();
    }
    protected void CheckBox_Load(object sender, EventArgs e)
    {
        try
        {
            ((System.Web.UI.WebControls.CheckBox)sender).Attributes.Add("onclick", "validate_checkbox(this)");
        }
        catch (HttpException ex)
        {
            string msg = ex.ToString() + " There seems to be network problem. Please try again !!";
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('" + msg + "' );", true);
        }

    }
    private static bool isValid(String str)
    {
        return Regex.IsMatch(str, @"[a-zA-Z]");
    }
    private bool GetkutumbaMember_Details()
    {
        ViewState["BEN_FETCH_CARD_TYPE"] = "Kutumba";

        GridViewRowCollection grc = gvKutumba.Rows;
        foreach (GridViewRow gvr in grc)
        {
            int rowindex = gvr.RowIndex;
            if (gvr.RowType == DataControlRowType.DataRow)
            {
                //RadioButton rb = (RadioButton)gvr.Cells[0].FindControl("rdbbener");
                CheckBox rb = (CheckBox)gvr.Cells[0].FindControl("chkSelectK");
                if (rb.Checked)
                {

                    TxtState.Text = "KARNATAKA";
                    TxtState.Enabled = false;
                    //btnSubmit.Visible = true;
                    txtDateOfBirth.Attributes.Remove("readonly");
                    string address = Convert.ToString(gvr.Cells[3].Text).Trim();
                    // Translate(address);
                    string name = Convert.ToString(gvr.Cells[1].Text).Trim();
                    string dob = Convert.ToString(gvr.Cells[6].Text).Trim().Replace("&nbsp;", "");


                    if (!string.IsNullOrEmpty(dob) && dob != "NULL")
                    {
                        string[] formats = { "dd/MM/yyyy", "dd-MMM-yyyy", "yyyy-MM-dd", "dd-MM-yyyy", "M/d/yyyy", "dd MMM yyyy" };
                        string converted = DateTime.ParseExact(dob, formats, CultureInfo.InvariantCulture, DateTimeStyles.None).ToString("MM/dd/yyyy");
                        dob = converted;
                    }
                    string Gender = Convert.ToString(gvr.Cells[5].Text).Trim();
                    string releation = Convert.ToString(gvr.Cells[2].Text).Trim();
                    string card_type = Convert.ToString(gvr.Cells[4].Text).Trim();
                    string status = Convert.ToString(gvr.Cells[7].Text).Trim();
                    string maritalstatus = Convert.ToString(gvr.Cells[8].Text).Trim().Replace("&nbsp;", "");
                    string mobile = Convert.ToString(gvr.Cells[9].Text).Trim().Replace("&nbsp;", "");
                    string pincode = Convert.ToString(gvr.Cells[10].Text).Trim().Replace("&nbsp;", "");
                    string rationcardNo = Convert.ToString(gvr.Cells[12].Text).Trim().Replace("&nbsp;", "");
                    string photo = Convert.ToString(gvr.Cells[11].Text).Trim().Replace("&nbsp;", "");
                    string district_code = Convert.ToString(gvr.Cells[13].Text).Trim().Replace("&nbsp;", "");
                    string district_name = Convert.ToString(gvr.Cells[14].Text).Trim().Replace("&nbsp;", "");
                    string taluk_code = Convert.ToString(gvr.Cells[15].Text).Trim().Replace("&nbsp;", "");
                    string taluk_name = Convert.ToString(gvr.Cells[16].Text).Trim().Replace("&nbsp;", "");
                    hdnlgdDIstCode.Value = district_code;
                    hdnlgdDIstname.Value = district_name;
                    hdnlgdTalukCode.Value = taluk_code;
                    hdnlgdTalukName.Value = taluk_name;
                    //string imreBase64Data = Convert.ToBase64String(photo.ToString());
                    if (!string.IsNullOrEmpty(photo))
                    {
                        string imgDataURL = string.Format("data:image/png;base64,{0}", photo);
                        ViewState["AADHAARIMG"] = imgDataURL;
                        //Passing image data in viewbag to view  
                        ImgPhoto.Src = imgDataURL;
                        FilePatientPhoto.Visible = true;
                    }
                    else
                    {
                        FilePatientPhoto.Visible = true;
                    }
                    bool istrue = false;
                    bool isvalid = false;
                    isvalid = isValid(name);
                    if (card_type == "NPHH")
                    {
                        card_type = "APL";
                    }
                    if (card_type == "PHH" || card_type == "AAY")
                    {
                        card_type = "BPL";
                    }
                    if (!isvalid)
                    {
                        istrue = true;
                        name = Convert.ToString(gvr.Cells[9].Text).Trim();
                        isvalid = isValid(name);
                    }
                    if (!isvalid && istrue)
                    {
                        name = "";
                    }
                    ViewState["ActiveUser"] = "Y";
                    if (status == "In Active")
                    {
                        // btnSubmit.Visible = false;
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('This Member Is Inactive cannot submit Preauth. !!' );", true);
                        ViewState["ActiveUser"] = "N";
                        return false;
                    }


                    if (!string.IsNullOrEmpty(name) && !name.Equals("NA"))
                    {
                        if (name.Length > 3)
                        {
                            txtpname.Value = name;
                            ViewState["Patname"] = name;
                            txtpname.Disabled = true;
                        }
                    }
                    if (!string.IsNullOrEmpty(address) && !address.Equals("NA"))
                    {
                        // txtAddress.Value = "";
                        txtaddr.Value = address;
                        txtaddr.Disabled = true;
                    }
                    if (!string.IsNullOrEmpty(rationcardNo) && !rationcardNo.Equals("NA"))
                    {
                        // txtAddress.Value = "";
                        txtpolno.Value = rationcardNo;

                    }
                    if (!string.IsNullOrEmpty(mobile) && !mobile.Equals("NA"))
                    {
                        // txtAddress.Value = "";
                        txtmobile.Value = mobile;
                        //  txtmobile.Disabled = true;
                    }
                    if (!string.IsNullOrEmpty(pincode) && !pincode.Equals("NA"))
                    {
                        // txtAddress.Value = "";
                        //  txtpin.Text = pincode;
                        //  PostalCodeTB.Enabled = false;
                    }
                    if (!string.IsNullOrEmpty(card_type) && !card_type.Equals("NA"))
                    {
                        foreach (System.Web.UI.WebControls.ListItem rl in DdlFamilyType.Items)
                        {
                            if (rl.Text.ToLower() == card_type.ToLower())
                            {
                                DdlFamilyType.SelectedValue = rl.Value;
                                DdlFamilyType.Enabled = false;
                                break;
                            }
                        }
                        fillCardType();
                    }
                    txtKutumbaID.Disabled = true;
                    ddlKutumba.Enabled = false;
                    if (ViewState["KutumbasearchType"].ToString().Equals("A"))
                    {
                        txttpaid.Value = txtKutumbaID.Value;
                        txttpaid.Disabled = true;
                    }
                    //if (!string.IsNullOrEmpty(releation) && !releation.Equals("NA"))
                    //{
                    //    foreach (System.Web.UI.WebControls.ListItem rl in ddlRelationWithHead.Items)
                    //    {
                    //        if (rl.Text.ToLower() == releation.ToLower())
                    //        {
                    //            ddlRelationWithHead.SelectedValue = rl.Value;
                    //            //ddlRelationWithHead.Enabled = false; 
                    //            ViewState["relation"] = rl.Value;
                    //            relation = 1;
                    //            break;
                    //        }
                    //    }
                    //}


                    DateTime dDate;

                    int days = 0;
                    if (!string.IsNullOrEmpty(dob) && !dob.Equals("NA"))
                    {
                        if (DateTime.TryParse(dob, out dDate))
                        {
                            days = (DateTime.Now.Year) - (dDate.Year);

                            if (days < 200)
                            {
                                String.Format("{0:d/MM/yyyy}", dDate);
                                txtDateOfBirth.Value = Convert.ToDateTime(dDate).ToString("dd/MM/yyyy", enGB);
                                //txtDateOfBirth.Disabled = true;
                                int age = (DateTime.Now.Year) - (dDate.Year);
                                if (age != 0 && !age.Equals("NA"))
                                {
                                    txtage.Value = Convert.ToString(age);
                                    DDlage.SelectedValue = "Years";
                                    //  DDlage.Enabled = false;
                                    // txtage.Disabled = true;
                                }

                            }

                        }


                    }

                    if (!string.IsNullOrEmpty(Gender) && !Gender.Equals("NA"))
                    {

                        foreach (System.Web.UI.WebControls.ListItem sx in ddlsex.Items)
                        {
                            string sex = "Select";
                            if (Gender.ToLower() == "m" || Gender.ToLower() == "male")
                            {
                                sex = "male";
                            }
                            else if (Gender.ToLower() == "f" || Gender.ToLower() == "female")
                            {
                                sex = "female";
                            }
                            if (sx.Text.ToLower() == sex)
                            {
                                ddlsex.SelectedValue = sx.Value;
                                //ddlsex.Enabled = false;
                                break;
                            }
                        }

                    }
                    if (!string.IsNullOrEmpty(maritalstatus) && !maritalstatus.Equals("NA"))
                    {

                        foreach (System.Web.UI.WebControls.ListItem sx in ddlMaritalStatus.Items)
                        {
                            string ms = "Select";
                            if (maritalstatus == "Single" || maritalstatus == "Married" || maritalstatus == "Divorced" || maritalstatus.ToLower() == "Widowed" || maritalstatus.ToLower() == "Separated")
                            {
                                ddlMaritalStatus.SelectedValue = maritalstatus;
                                //ddlGender.Enabled = false;
                                break;
                            }

                        }

                    }
                    else
                    {
                        ddlMaritalStatus.Enabled = true;

                    }


                    return true;
                }
            }
        }
        return false;
    }
    private void fillCardType()
    {
        string familytype = "";
        string cachekey = "";
        string entitycode = "";
        DataTable dt = new DataTable();
        objMasterCardBAL = new MasterCardBAL();
        try
        {
            //ddlFamilyCardType.ClearSelection();
            //entitycode = Convert.ToString(Session["providercode"]);
            //familytype = ddlFamilyType.SelectedItem.Text.Trim();
            //dt = objMasterCardBAL.GetCardType1(entitycode, familytype);
            //ddlFamilyCardType.DataSource = dt;
            //ddlFamilyCardType.DataTextField = Convert.ToString(dt.Columns[1]);
            //ddlFamilyCardType.DataValueField = Convert.ToString(dt.Columns[0]);
            //ddlFamilyCardType.DataBind();
            //ddlFamilyCardType.Items.Insert(0, "Select CardType");
            //ddlFamilyCardType.Items[0].Value = "0";

            DdlFamilyCardType.ClearSelection();
            entitycode = Convert.ToString(Session["providercode"]);
            familytype = DdlFamilyType.SelectedItem.Text.Trim();
            //if (ddlScheme.SelectedItem.Text.Trim().Contains("Yashaswini") || ddlScheme.SelectedItem.Text.Trim().Contains("Yeshasvini") || ddlScheme.SelectedItem.Value == "130543")
            //{
            //    entitycode = "Yesh_001";
            //}
            dt = objMasterCardBAL.GetCardType1(entitycode, familytype);
            DdlFamilyCardType.DataSource = dt;
            DdlFamilyCardType.DataTextField = Convert.ToString(dt.Columns[1]);
            DdlFamilyCardType.DataValueField = Convert.ToString(dt.Columns[0]);
            DdlFamilyCardType.DataBind();
            DdlFamilyCardType.Items.Insert(0, "Select CardType");
            DdlFamilyCardType.Items[0].Value = "0";
            //if (ddlScheme.SelectedItem.Text.Equals("RBSK"))
            //{
            //    ddlFamilyCardType.Items.Remove(ddlFamilyCardType.Items.FindByText("SCHOOL REFERRED"));
            //}
        }
        finally
        {
            objMasterCardBAL = null;
            if (dt != null) dt.Dispose();
        }
    }
    public string generateHash(string cardNumber)
    {
        var crypt = new SHA256Managed();
        string hash = String.Empty;
        byte[] crypto = crypt.ComputeHash(Encoding.ASCII.GetBytes(cardNumber));
        foreach (byte theByte in crypto)
        {
            hash += theByte.ToString("x2");
        }
        return hash.ToUpper();
    }
    public string HashHMACHex(string hMACKey, string InputValue)
    {
        string hashHMACHex = string.Empty;
        try
        {
            ASCIIEncoding encoding = new ASCIIEncoding();
            byte[] keyByte = encoding.GetBytes(hMACKey);
            HMACSHA256 hmacsha1 = new HMACSHA256(keyByte);
            byte[] messageBytes = encoding.GetBytes(InputValue);
            byte[] hash = HashHMAC(keyByte, messageBytes);
            hashHMACHex = HashEncode(hash);
        }
        catch (Exception ex)
        {
            // SimpleLog.Error("Error Message: [" + ex.Message.ToString() + "]");
        }
        finally
        {
        }
        return hashHMACHex;
    }
    public byte[] HashHMAC(byte[] key, byte[] message)
    {
        var hash = new HMACSHA256(key);
        return hash.ComputeHash(message);
    }
    public string HashEncode(byte[] hash)
    {
        return Convert.ToBase64String(hash);
    }
    public string DecryptString(string key, string IV, string cipherText)
    {
        byte[] buffer = Convert.FromBase64String(cipherText);
        using (Aes aes = Aes.Create())
        {
            aes.Key = Encoding.UTF8.GetBytes(key);
            aes.IV = Encoding.UTF8.GetBytes(IV);
            ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            using (MemoryStream memoryStream = new MemoryStream(buffer))
            {
                using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, decryptor,
                CryptoStreamMode.Read))
                {
                    using (StreamReader streamReader = new StreamReader((Stream)cryptoStream))
                    {
                        return streamReader.ReadToEnd();
                    }
                }
            }
        }

    }
    public DataTable Tabulate(string json)
    {
        var jsonLinq = JObject.Parse(json);

        // Find the first array using Linq
        var srcArray = jsonLinq.Descendants().Where(d => d is JArray).First();
        var trgArray = new JArray();
        foreach (JObject row in srcArray.Children<JObject>())
        {
            var cleanRow = new JObject();
            foreach (JProperty column in row.Properties())
            {
                // Only include JValue types
                if (column.Value is JValue)
                {
                    cleanRow.Add(column.Name, column.Value);
                }
            }

            trgArray.Add(cleanRow);
        }

        return JsonConvert.DeserializeObject<DataTable>(trgArray.ToString());
    }
    public string createDraft()
    {
        txtpolno.Value = txtKutumbaID.Value;
        DataTable DtPreauthSubmitted = new DataTable();
        DtPreauthSubmitted = ObjPreAuthBAL.Is_family_claimprocessedHospname(txttpaid.Value.Trim(), txtpolno.Value.Trim(), DdlProvider.SelectedValue.Trim(), hidScheme.Value.Trim());
        if (DtPreauthSubmitted.Rows.Count > 0)
        {
            string prerefno = DtPreauthSubmitted.Rows[0]["refno"].ToString();
            string prehospname = DtPreauthSubmitted.Rows[0]["hospname"].ToString().Replace("'", " ");
            string patDistrict = DtPreauthSubmitted.Rows[0]["PATIENT_DISTRICT"].ToString();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This case has already been Submitted. Refno: " + prerefno + " District: " + patDistrict + " Hospname: " + prehospname + "...');", true);
            return null;
        }


        objPreauthDraftBAL = new PreauthDraftBAL();
        objHelperDateUI = new HelperDateUI();
        objPreauthDraftBO = new PreauthDraftBO();

        OutputBO objOutputBO = new OutputBO();

        string Uplaodfile1 = "";
        string Uploadfile2 = "";
        string subaddress = "";
        string RefRemark = "";
        string Remark1 = "";
        string Remark2 = "";
        string refid = "";
        string inscode = "";
        string[] ArrFileNames = new string[2];
        int UploadFileMaxPhotoSize = 153600;

        string refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());//Convert.ToString(Request.QueryString["refno"]);
        try
        {


            if (FinalDraftValidation())
            {

                // if (refno != null || ddlScheme.SelectedItem.Value == "130555")

                if (Request.QueryString["refno"] != null)
                {
                    objPreauthDraftBO.REFNO = refno;
                }
                else
                {
                    objPreauthDraftBO.REFNO = "";
                }
                objPreauthDraftBO.PATIENTNAME = txtpname.Value.ToString().Trim();
                if (txtDateOfBirth.Value != "")
                {
                    objPreauthDraftBO.DOB = Convert.ToString(txtDateOfBirth.Value.Trim());
                }
                else
                {
                    objPreauthDraftBO.DOB = "";
                }
                objPreauthDraftBO.FAMILYHEADNAME = txtEmpName.Value.ToString().Trim();
                string gender = "";

                gender = ddlsex.SelectedValue.Trim();

                objPreauthDraftBO.GENDER = gender;
                objPreauthDraftBO.HOSPCODE = Convert.ToString(Session["entitycode"]);
                objPreauthDraftBO.TPACODE = DdlProvider.SelectedValue.Trim();
                objPreauthDraftBO.PAYERZONE = DDLtpaZone.SelectedItem.Text.Trim();

                objPreauthDraftBO.FAMILYCARDNO = txtpolno.Value.Trim();
                objPreauthDraftBO.ISCHILD = false;



                //objPreauthDraftBO.PRTPAID = TxtTPAID.Value.ToString().Trim();
                //if (ddlIsChild.SelectedValue.Trim().Equals("1"))
                //{
                //    objPreauthDraftBO.ISCHILD = true;
                //}
                //else
                //{
                //    objPreauthDraftBO.ISCHILD = false;
                //}
                objPreauthDraftBO.ISCHILD = false;

                objPreauthDraftBO.RELATIONWITHHEAD = "";

                if (txtCardIssueDate.Value != "")
                {
                    objPreauthDraftBO.CARDISSUEDATE = Convert.ToString(txtCardIssueDate.Value.Trim());
                }

                else
                {
                    objPreauthDraftBO.CARDISSUEDATE = "";
                }
                if (txtDateReportingNWH.Value != "")
                {
                    objPreauthDraftBO.DATEREPORTINGNWH = Convert.ToString(txtDateReportingNWH.Value.Trim());
                }
                else
                {
                    objPreauthDraftBO.DATEREPORTINGNWH = "";
                }
                if (txtage.Value.ToString().Trim().Length > 0)
                {
                    if (txtage.Value.ToString().Trim().Length == 3)
                    {
                        objPreauthDraftBO.AGE = Convert.ToInt64(txtage.Value.ToString().Substring(0, 2).Trim());
                    }
                    else
                    {
                        objPreauthDraftBO.AGE = Convert.ToInt64(txtage.Value.ToString().Trim());
                    }
                }
                else
                {
                    objPreauthDraftBO.AGE = 0;
                }

                objPreauthDraftBO.AGETIME = DDlage.SelectedItem.Value.Trim();
                objPreauthDraftBO.MOBILE = txtmobile.Value.ToString().Trim();
                objPreauthDraftBO.PATIENTIPNO = TXTIPNum.Value.ToString().Trim();
                objPreauthDraftBO.CASTE = DdlMembCategory.SelectedItem.Text.Trim();
                objPreauthDraftBO.MARITALSTATUS = ddlMaritalStatus.SelectedItem.Text;
                subaddress = txtaddr.Value.ToString().Trim();
                if (subaddress.Length > 100)
                {
                    subaddress = subaddress.Substring(0, 100);
                }
                objPreauthDraftBO.ADDRESS = subaddress;
                if (DdlFamilyType.SelectedIndex > 0)
                {
                    objPreauthDraftBO.FAMILYTYPE = DdlFamilyType.SelectedItem.Text.Trim();
                }
                else
                {
                    objPreauthDraftBO.FAMILYTYPE = "";
                }
                if (DdlFamilyCardType.SelectedIndex > 0)
                {
                    objPreauthDraftBO.FAMILYCARDTYPE = DdlFamilyCardType.SelectedItem.Text.Trim();
                }
                else
                {
                    objPreauthDraftBO.FAMILYCARDTYPE = "";
                }
                objPreauthDraftBO.EMAIL = "";// txtMail.Value.Trim();
                objPreauthDraftBO.PATIENTVILLAGE = TxtVillage.Text.Trim();
                objPreauthDraftBO.PATIENTSTATE = TxtState.Text.Trim();
                objPreauthDraftBO.PATIENTTALUK = ddlTaluk.SelectedItem.Text.ToString();
                objPreauthDraftBO.PATIENTCOUNTRY = "";// TxtCountryTB.Text.Trim();
                objPreauthDraftBO.PINCODE = PostalCodeTB.Text.Trim();

                objPreauthDraftBO.INSURANCECOMPCODE = "";

                objPreauthDraftBO.CREATEDBY = Convert.ToString(Session["userid"]);
                //string flag = btnSubmit.Text;
                if (ddlReferrer.SelectedItem.Value != "Select Referrer Type")
                {
                    objPreauthDraftBO.REFERALTYPE = ddlReferrer.SelectedItem.Text.ToString();
                }
                else
                {
                    objPreauthDraftBO.REFERALTYPE = "";
                }
                RefRemark = txtReferrerRemarks.Text.Trim();
                if (RefRemark.Length > 500)
                {
                    RefRemark = RefRemark.Substring(0, 500);
                }
                objPreauthDraftBO.REFERRERREMARKS = RefRemark;
                if (txtreferaldate.Value != "")
                {
                    objPreauthDraftBO.DATEOFREFERAL = Convert.ToString(txtreferaldate.Value.Trim());
                }
                else
                {
                    objPreauthDraftBO.DATEOFREFERAL = "";
                }
                objPreauthDraftBO.REFERALID = TxtReferalId.Text.Trim();
                objPreauthDraftBO.PATIENTDISTRICT = ddlDistrict.SelectedItem.Text.Trim().ToString();

                objPreauthDraftBO.SmartCardVerifiedBy = "";// hidVerifiedBy.Value;

                objPreauthDraftBO.DEPARTMENT = txtDepartment.Value.Trim();
                objPreauthDraftBO.BASICPAY = txtBasicpay.Value.Trim().Length > 0 ? Convert.ToDecimal(txtBasicpay.Value.Trim()) : 0;
                objPreauthDraftBO.UID_NUMBER = txtUID.Value.Trim();
                objPreauthDraftBO.DESIGNATION = txtDesignation.Value.Trim();
                objPreauthDraftBO.SCHEMEID = "130562";
                objPreauthDraftBO.HEALTH_SCHEME = txtScheme.Value;
                objPreauthDraftBO.KGID = "";// txtKGID.Text.Trim();
                objPreauthDraftBO.Entitled_Facility = "";// hidEntitled_Facility.Value.Trim();


                objPreauthDraftBO.Yashwani_uhid = txtpolno.Value; ;// txtlblyaswani.Text.Trim();
                objPreauthDraftBO.PRTPAID = txttpaid.Value.ToString().Trim();//added on 21-02-2022

                //added on 21-07-2022


                //ended 

                if (Txt_FamilyHeadDob.Value != "")
                {
                    objPreauthDraftBO.FamilyHeadDob = Convert.ToString(Txt_FamilyHeadDob.Value.Trim());
                }
                else
                {
                    objPreauthDraftBO.FamilyHeadDob = "";
                }
                //if (ddlScheme.SelectedItem.Value == "130555" || ddlScheme.SelectedItem.Value == "130559" || ddlScheme.SelectedItem.Value == "119735" || ddlScheme.SelectedItem.Value == "130556" || ddlScheme.SelectedItem.Value == "130558" || ddlScheme.SelectedItem.Value == "130542" || ddlScheme.SelectedItem.Value == "130561")
                //{
                //    hdfValue.Value = "true";
                //}
                //added on 24-06-2022
                if (chkbxAccidentVictims.Checked)
                {
                    objPreauthDraftBO.AccidentVictim = "1";
                }
                else objPreauthDraftBO.AccidentVictim = "0";//ended
                                                            //added on 31/05/2023

                if (chkbxAcidVictims.Checked)
                {
                    objPreauthDraftBO.AcidVictim = "1";
                }
                else objPreauthDraftBO.AcidVictim = "0";//ended
                                                        //ended
                                                        //added on 19-09-2024
                objPreauthDraftBO.IsDengue = "0";
                //ended

                //objPreauthDraftBO.FamilyPhoto = Txt_FamilyHeadDob.Value.Trim();
                objPreauthDraftBO.IsAadharVerified = "";// hdnAadharFlag.Value;
                objPreauthDraftBO.ModeOfVerify = "";// hdnModeofverify.Value;
                objPreauthDraftBO.ABHA_Address = "";// txtabhaAddress.Value;
                objPreauthDraftBO.ABHA_ID = "";// txtABHAID.Value;
                objPreauthDraftBO.IP_OP = "";
                objPreauthDraftBO.BEN_FETCH_CARD_TYPE = ViewState["BEN_FETCH_CARD_TYPE"].ToString();
                objPreauthDraftBO.ORS_ID = TxtReferalId.Text.Trim();
                objPreauthDraftBO.ORS_Ref_from_Hosp = "";
                //added on 06-09-2024
                objPreauthDraftBO.District_code = "";
                objPreauthDraftBO.District_Name = "";
                objPreauthDraftBO.Taluk_code = "";
                objPreauthDraftBO.Taluk_name = "";
                //ended 
                objPreauthDraftBO.NHM_ID = "";// txtNHM.Text.Trim();
                objPreauthDraftBO.ScanType = rbScanType.SelectedValue;
                objOutputBO = objPreauthDraftBAL.SaveUpdatePreAuthDraft(objPreauthDraftBO);
                if (objOutputBO.Message.Length > 2)
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + objOutputBO.Message + "');", true);
                    //Response.Redirect("DraftInbox.aspx");

                }
                else
                {
                    refid = objOutputBO.Refno;
                }

                // }
                ViewState["draftrefno"] = refid;
                ViewState["refno"] = refid;
                ViewState["DraftStatus"] = "DRAFT";
                if (refid.Length > 0)
                {
                    objPreauthDraftBO.UPLOADFILE1 = "";// Convert.ToString(ArrFileNames[0]);
                    objPreauthDraftBO.UPLOADFILE2 = "";// Convert.ToString(ArrFileNames[1]);
                    objPreauthDraftBO.UPLOADFILE1REMARKS = Remark1;
                    objPreauthDraftBO.UPLOADFILE2REMARKS = Remark2;
                    //FileUpload[] FileUploadDoc = new FileUpload[2] { fupUploadFiles1, fupUploadFiles2 };
                    //            ArrFileNames = UploadDocuement(FileUploadDoc, refid);
                    //            if (Convert.ToString(ArrFileNames[0]) != null)
                    //            {
                    //                objPreauthDraftBO.UPLOADFILE1 = Convert.ToString(ArrFileNames[0]);
                    //            }
                    //            else if (LBFile1.Text.Length > 0)
                    //            {
                    //                objPreauthDraftBO.UPLOADFILE1 = LBFile1.Text.Trim();
                    //            }
                    //            else
                    //            {
                    //                objPreauthDraftBO.UPLOADFILE1 = "";
                    //            }

                    //            if (Convert.ToString(ArrFileNames[1]) != null)
                    //            {
                    //                objPreauthDraftBO.UPLOADFILE2 = Convert.ToString(ArrFileNames[1]);
                    //            }
                    //            else if (LBFile2.Text.Length > 0)
                    //            {
                    //                objPreauthDraftBO.UPLOADFILE2 = LBFile2.Text.Trim();
                    //            }
                    //            else
                    //            {
                    //                objPreauthDraftBO.UPLOADFILE2 = "";
                    //            }
                    //            Remark1 = txtUploadFilesRemarks1.Text.Trim();
                    //            if (Remark1.Length > 500)
                    //            {
                    //                Remark1 = Remark1.Substring(0, 500);
                    //            }
                    //            Remark2 = txtUploadFilesRemarks2.Text.Trim();
                    //            if (Remark2.Length > 500)
                    //            {
                    //                Remark2 = Remark2.Substring(0, 500);
                    //            }
                    //            objPreauthDraftBO.UPLOADFILE1REMARKS = Remark1;
                    //            objPreauthDraftBO.UPLOADFILE2REMARKS = Remark2;


                    //string str = "Are you sure to Submit,the Preauth Draft for Patient : " + txtpname.Value + " BPL Card No. " + txtFamilyCardNo.Value;
                    //this.ClientScript.RegisterStartupScript(typeof(Page), "Popup", "ConfirmApproval('" + str + "');", true);

                    objPreauthDraftBAL.SavePreAuthDraftFiles(objPreauthDraftBO, refid);
                    insertUpdatePhatientPhoto(refid, txtpname.Value.ToString().Trim());



                }

                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Photo Size Cannot be More Than 150Kb !!');", true);
                }
            }

        }
        catch (HttpException ex)
        {
            MessageLBL.Text = " There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString();
        }
        return refid;
    }

    private void insertUpdatePhatientPhoto(string refno, string patientname)
    {
        string strPhotoName = "";
        string fext = "";
        int UploadFileMaxSize1 = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
        int UploadFileMaxPhotoSize = 153600;
        string SaveLocationDir = fBAL.getUploadPath(preauth_filepath);
        try
        {
            strPhotoName = refno + ".jpg";
            objPreauthDraftBAL = new PreauthDraftBAL();
            objPreauthDraftBAL.insertUpdatePatientPhoto(refno, strPhotoName);

        }
        catch (Exception ex)
        {
            //throw ex;
            MessageLBL.Text = ex.ToString();
        }
    }
    private void fillPayerDistrict()
    {
        objEntityMemberDistrictBAL = new EntityMemberDistrictBAL();
        string entitycode = DdlProvider.SelectedItem.Value;
        string cachkey = entitycode + "EnablePayerDistrict";
        DataTable dt = null;
        if (HttpRuntime.Cache[cachkey] == null)
        {
            objEntityMemberDistrictBAL.GetPayerDistrict(entitycode);
        }
        string districtenable = Convert.ToString(HttpRuntime.Cache[cachkey]);
        if (districtenable == "Y")
        {
            cachkey = "EntityDistrict_" + entitycode;
            if (HttpRuntime.Cache[cachkey] == null)
            {
                objEntityMemberDistrictBAL.GetPayerDistrict(entitycode);
            }
            dt = (DataTable)HttpRuntime.Cache[cachkey];
            ddlDistrict.DataSource = dt;
            ddlDistrict.DataTextField = Convert.ToString(dt.Columns["DISTRICT"]);
            ddlDistrict.DataBind();
        }
        else
        {
            ddlDistrict.Items.Clear();
        }
        ddlDistrict.Items.Insert(0, "Select District");
        ddlDistrict.Items[0].Value = "0";
    }

    protected void ddlDistrict_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string EnablePayerTaluk = "";
            objentityMemberTalukBAL = new entityMemberTalukBAL();
            string entitycode = DdlProvider.SelectedValue.ToString();
            string districtname = ddlDistrict.SelectedItem.Text.Trim().ToString();
            TxtDistrict.Text = ddlDistrict.SelectedItem.Text.ToString();

            DistrictAffTaluk(entitycode, districtname);

        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }
    private void DistrictAffTaluk(string entitycode, string districtname)
    {
        string EnablePayerTaluk = "";
        objentityMemberTalukBAL = new entityMemberTalukBAL();
        string cachekey = entitycode + "EnablePayerTaluk";
        ddlTaluk.Items.Clear();
        DataTable dt = null;
        objentityMemberTalukBAL.getDistrictAffTaluk(entitycode, districtname);
        EnablePayerTaluk = (string)Cache[cachekey];

        if (EnablePayerTaluk.Equals("Y"))
        {

            string cachekey1 = entitycode + "_" + districtname + "_PayerTaluk";
            dt = (DataTable)Cache[cachekey1];
            if (dt.Rows.Count > 0)
            {
                ddlTaluk.DataSource = dt;
                ddlTaluk.DataTextField = Convert.ToString(dt.Columns["Talukname"]);
                ddlTaluk.DataBind();

            }
        }

        ddlTaluk.Items.Insert(0, "Select Taluk");
        ddlTaluk.Items[0].Value = "0";
    }

    protected void btnDraft_Click(object sender, EventArgs e)
    {
        try
        {
            string refno = createDraft();
            if (!string.IsNullOrEmpty(refno))
            {
                hdnDRaft.Value = "1";
                filldraftDetails();
                MessageLBL.Text = "Beneficiary has saved with refno =" + refno;
                // btnDraft.Visible = false;
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public void filldraftDetails()
    {
        objHelperBAL = new HelperBAL();
        ObjPreAuthBAL = new PreAuthBAL();
        //previous_package = 0;
        GetAffiliatedProvider();
        Specialitynametxt.Value = Convert.ToString(Session["entitycode"]);
        BtnSubmit.Visible = true;
        //CBLIllnessReasons.Attributes.Add("onClick", "return CheckBoxListSelect()");
        //BtnSubmit.Attributes.Add("onclick", "return FinalValidation();");
        //TxtMainMemIncome.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
        ////txtage.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
        //txtmobile.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
        //PostalCodeTB.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
        //txttcost.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
        //ddlsex.Attributes.Add("Onchange", "javascript:return ShowHideMaternity();");
        //TxtMin.Attributes.Add("OnChange", "javascript:return ValidateMinute();");
        //txtICUStay.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
        //txtRoomStay.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
        //txtICUStay.Attributes.Add("onpaste", "JavaScript:return false;");
        //txtRoomStay.Attributes.Add("onpaste", "JavaScript:return false;");
        //txtprothers.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");

        //txtTemperature.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");

        //txtBasicPackagerate.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
        //txtTotalPackageRate.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
        //txtSASTShare.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
        //txtBeneficiaryShare.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");

        //txtNoOfCyclePkg1.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
        //txtNoOfCyclePkg2.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
        //txtNoOfCyclePkg3.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
        //txtNoOfCyclePkg4.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
        //txtNoOfCyclePkg5.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
        //rbtnTreatementType.Attributes.Add("OnClick", "javascript:return ShowHideExpectedDateSurgery();");

        TextBox[] AspTextCharges = new TextBox[] { TxtDiet };
        HtmlInputText[] HtmlTextCharges = new HtmlInputText[] { txtrrent, txtdfee, txtdurstay, Txtdutydoctor, Txtnursingcharges, txticucharge, txtmedicine, txticharge, TxtSurgeonCharges, TxtAsstSurgeon, TxtAnesthesia, txtexpen, TxtImplantCharge, TxtConsumables, TxtBedsidecharges, txtothers };
        for (int i = 0; i < HtmlTextCharges.Length; i++)
        {
            HtmlTextCharges[i].Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            HtmlTextCharges[i].Attributes.Add("onpaste", "javascript:return false;");
        }
        for (int i = 0; i < AspTextCharges.Length; i++)
        {
            AspTextCharges[i].Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            AspTextCharges[i].Attributes.Add("onpaste", "javascript:return false;");
        }

        //  DdlMembCategory.Items.AddRange(objHelperBAL.GetCaste());
        //  ddlMaritalStatus.Items.AddRange(objHelperBAL.GetMaritalStatus());
        // By Madheshwar(For Treatment Doctor)
        //ddlDoctQualifiation.Items.AddRange(objHelperBAL.GetEducation());

        DdlPackageRate.DataBind();
        //DdlRelation.Items.AddRange(objHelperBAL.GetRelation());
        // CBLIllnessReasons.Items.AddRange(objHelperBAL.GetPresentIllnessCause());
        //  CBLAnesthesiaType.Items.AddRange(objHelperBAL.GetTypeofAnesthesia());

        //FillRereralDetails();
        // By Madheshwar(For Treatment Doctor)
        //fillTreatingDoctor();
        if (Request.QueryString["pid"] != null)
        {
            string pid = Convert.ToString(Request.QueryString["pid"]);
            FillPatientDetails(pid);
        }
        else if ((Request.QueryString["refno"] != null) && (Request.QueryString["reqtype"] != null))
        {
            string refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());//Convert.ToString(Request.QueryString["refno"]);
            reqtype = Convert.ToString(Request.QueryString["reqtype"]);
            if ((refno.Length > 5) && (refno.Length <= 30))
            {
                if (objHelperBAL.CheckBlackList(refno))
                {
                    MessageLBL.Text = "Invalid Refno !!";
                }
                else
                {
                    if (!string.IsNullOrEmpty(reqtype))
                    {
                        if (reqtype.Equals("rerequest"))
                        {
                            if (ObjPreAuthBAL.isPayerCoordinatorInfo(refno)) // Disable the payercoordinatior info
                            {
                                DisableLiasonOfficeControl();
                            }
                            a_ppnhome.Visible = true;
                            MessageLBL.Text = "Preauth Re-Request for RefNo: " + refno;
                            ViewState["refno"] = refno;
                            BtnSubmit.Text = "Re-Request";
                            FillReRequestDetails(refno);
                            FillPreauthEarlierRefno(refno);
                            objHelperBAL = new HelperBAL();
                            //  RadioButtonList1.Items.AddRange(objHelperBAL.GetPreauthRequestType());
                        }
                    }
                }

                // if (refno.StartsWith("YASH_H") || refno.StartsWith("VAS") || refno.StartsWith("RAB") || refno.StartsWith("RBSK") || refno.StartsWith("SER"))
                if (refno.StartsWith("YASH_H") || refno.StartsWith("VAS") || refno.StartsWith("RAB") || refno.StartsWith("SER"))
                {
                    BtnSubmit.Visible = false;
                    // btnedit.Visible = false;
                }
            }
            else
            {
                MessageLBL.Text = "Invalid Refno !!";
            }
        }
        else if ((ViewState["draftrefno"].ToString() != null) && (ViewState["DraftStatus"].ToString() != null))
        {
            string refno = ViewState["draftrefno"].ToString();//Convert.ToString(Request.QueryString["refno"]);
            if (objHelperBAL.CheckBlackList(refno))
            {
                MessageLBL.Text = "Invalid Refno !!";
            }
            else
            {
                string DraftStatus = ViewState["DraftStatus"].ToString();
                if (DraftStatus.Equals("SENT"))
                {

                    FillReRequestDetails(refno);
                    FillPreauthEarlierRefno(refno);
                    BtnSubmit.Visible = false;
                    Reset1.Visible = false;
                }
                else
                {
                    PreauthLiasonOfficerInfo(refno);
                    DisableLiasonOfficeControl();
                    //RadioButtonList1.Items.Add("SUBMITTED");
                    //RadioButtonList1.Items.Add("EMERGENCY");
                    //RadioButtonList1.Items.AddRange(objHelperBAL.GetPreauthRequestType());
                }
            }

            if (refno.StartsWith("YASH_H") || refno.StartsWith("VAS") || refno.StartsWith("RAB") || refno.StartsWith("RBSK") || refno.StartsWith("SER"))
                if (refno.StartsWith("YASH_H") || refno.StartsWith("VAS") || refno.StartsWith("RAB") || refno.StartsWith("SER"))

                {
                    BtnSubmit.Visible = false;
                    // btnedit.Visible = false;
                }
        }
        else
        {
            //RadioButtonList1.Items.Add("SUBMITTED");
            //RadioButtonList1.Items.Add("EMERGENCY");
            //  RadioButtonList1.Items.AddRange(objHelperBAL.GetPreauthRequestType());

            if (Request.QueryString["TPACodeY"] != null)
            {
                string TPACodeY = Convert.ToString(Request.QueryString["TPACodeY"]);
                CustomizeLabelHeader(TPACodeY);
                CustomizeLabelText(TPACodeY);
            }
        }


    }





    protected void rbScanType_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlbodyparts.DataSource = null;
        fillCTMRBodyMaster();
    }

    public void fillCTMRBodyMaster()
    {
        ObjPreAuthBAL = new PreAuthBAL();
        DataTable dt = new DataTable();
        try
        {
            dt = ObjPreAuthBAL.CTMRIBodyMaster(rbScanType.SelectedValue.ToString());
            if (dt.Rows.Count > 0)
            {
                ddlbodyparts.DataSource = dt;
                ddlbodyparts.DataTextField = dt.Columns[0].ToString();
                ddlbodyparts.DataValueField = dt.Columns[1].ToString();
                ddlbodyparts.DataBind();

            }
            ddlbodyparts.Items.Insert(0, "Select Body Parts");
            ddlbodyparts.Items[0].Value = "Select Body Parts";
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
    {

        hdnfoodmembersearch.Value = "1";
        Hidserviceenable.Value = "1";
        if (ddlDistrict.SelectedItem.Text == "Select District")
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('Please Select District !!' );", true);
            UpdatePanel5.Update();
            return;
        }
        if (ddlTaluk.SelectedIndex < 1)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('Please Select Taluk !!' );", true);
            UpdatePanel5.Update();
            return;
        }
        if (txtFamilyCardNo.Value.Trim().Length < 1)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('Please Enter Family Card No !!' );", true);
            UpdatePanel5.Update();
            return;
        }
        System.Xml.XmlNode xmlnode = null;
        // XmlDocument xdoc = null;
        DataSet ds = null;
        objentityMemberTalukBAL = new entityMemberTalukBAL();


        try
        {
            string distrct_code = objentityMemberTalukBAL.getDistrict_code(ddlDistrict.SelectedItem.Text.Trim().ToString());
            // taluka_code = objentityMemberTalukBAL.getTaluka_code(ddlTaluk.SelectedItem.Text.ToString());
            //objService = new NIC_KAR_GetRCDetails.Service();
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
            //ServicePointManager.ServerCertificateValidationCallback = delegate(object s, X509Certificate certificate,X509Chain chain, SslPolicyErrors sslPolicyErrors);
            obj = new FCS1.Service();
            xmlnode = obj.GetRCDetailsCommonDist("health", "He#a$lt1h^", distrct_code, txtFamilyCardNo.Value);
            //xmlnode = objService.GetRCDetailsCommon("health", "He#a$lt1h^", distrct_code, taluka_code, txtFamilyCardNo.Value);//"1505", "1505001", "blyi00190691" 
            ds = ConvertXmlNodeToDataSet(xmlnode);
            if (ds != null && ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DdlFamilyType.ClearSelection();



                    DataColumnCollection columns = ds.Tables[0].Columns;
                    if (columns.Contains("ErrorInfo"))
                    {
                        if (ds.Tables[0].Rows[0]["ErrorInfo"].ToString() != null)
                        {
                            string msg = ds.Tables[0].Rows[0]["ErrorInfo"].ToString();
                            MessageLBL.Text = msg;
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('" + msg + "' );", true);
                            UpdatePanel5.Update();
                            return;
                        }
                    }

                    //if (ds.Tables[0].Rows[0]["CARD_TYPE"].ToString() != "BPL" && ddlScheme.SelectedItem.Text.Contains("Vajpayee Arogyashree"))// || ddlScheme.SelectedItem.Text.Contains("Rajiv Arogya Bhagya")
                    //{
                    //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('Please Search Only BPL Card Details For Vajpayee Arogyashree!!! ' );", true);
                    //}
                    //else
                    //    if (ds.Tables[0].Rows[0]["CARD_TYPE"].ToString() != "APL" && ddlScheme.SelectedItem.Text.Contains("Rajiv Arogya Bhagya"))// || 
                    //{
                    //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('Please Search Only APL Card Details For Rajiv Arogya Bhagya!!! ' );", true);
                    //}

                    else
                    {
                        foreach (DataRow row in ds.Tables[0].Rows)
                        {
                            string y = "A";
                            string status = row["RC_STATUS"].ToString();
                            if (y == status)
                            {
                                row["RC_STATUS"] = "Active";
                            }
                            else
                            {
                                row["RC_STATUS"] = "In Active";
                            }
                            ds.Tables[0].AcceptChanges();
                        }
                        Boolean columnExists = ds.Tables[0].Columns.Contains("DOB");
                        if (!columnExists)
                        {
                            ds.Tables[0].Columns.Add("DOB");
                        }
                        gvabhimember.DataSource = ds.Tables[0];
                        gvabhimember.DataBind();


                        TxtVillage.Text = ds.Tables[0].Rows[0]["VILLAGE_NAME_ENG"].ToString();
                        bool isvalid = false;
                        isvalid = isValid(ds.Tables[0].Rows[0]["MBR_NAME_ENG"].ToString());
                        //if (isvalid)
                        //{
                        //    txtFamilyHeadName.Value = ds.Tables[0].Rows[0]["MBR_NAME_ENG"].ToString();
                        //}
                        //else
                        //{
                        //    txtFamilyHeadName.Value = ds.Tables[0].Rows[0]["MBR_NAME_KAN"].ToString();
                        //}
                        Txt_FamilyHeadDob.Value = ds.Tables[0].Rows[0]["DOB"].ToString();


                        //if (string.IsNullOrEmpty(txtMail.Value))
                        //{
                        //    string rsbycardno = ObjpreAuthBAL.getrsbycardno(txtFamilyCardNo.Value);

                        //    if (!string.IsNullOrEmpty(rsbycardno))
                        //    {
                        //        txtMail.Value = rsbycardno;
                        //        txtMail.Disabled = true;
                        //        updatepanelrsbycardno.Update();
                        //    }
                        //}

                        //txtFamilyHeadName.Disabled = true;
                        ddlDistrict.Enabled = false;
                        ddlTaluk.Enabled = false;
                        BtnSubmit.Visible = false;
                        txtFamilyCardNo.Disabled = true;

                        ModalPopupExtender3.Show();

                    }

                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('NO Record Found !!' );", true);
                    MessageLBL.Text = "NO Record Found !!";
                    BtnSubmit.Visible = false;
                    //UpdatePanel224.Update();
                    //  UpdatePanel5.Update();
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('NO Record Found !!' );", true);

                MessageLBL.Text = "NO Record Found !!";
                BtnSubmit.Visible = false;
                // UpdatePanel224.Update();
                // UpdatePanel5.Update();
                return;
            }

        }
        catch (Exception ex)
        {
            string msg = "There seems to be an Exception.  !!" + ex.ToString();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ScriptKey", "alert('The FCS Service does'nt response Please try after some time );", true);
            MessageLBL.Text = "There seems to be an Exception.  !!" + ex.ToString();
            BtnSubmit.Visible = false;
            // UpdatePanel224.Update();
            //  UpdatePanel5.Update();
        }
        finally
        {
            UpdatePanel123.Update();
            UpdatePanel5.Update();
        }

    }

    protected void btnok_Click(object sender, EventArgs e)
    {
        bool res = Getfood_member_Details();

        if (res == false)
        {
            //if (ViewState["ActiveUser"].ToString().Equals("Y"))
            //  {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('Please Select Member To Submit?');", true);
            //}
            ModalPopupExtender3.Show();
        }
        UpdatePanel123.Update();
    }
    private bool Getfood_member_Details()
    {
        ViewState["BEN_FETCH_CARD_TYPE"] = "RC";

        GridViewRowCollection grc = gvabhimember.Rows;
        foreach (GridViewRow gvr in grc)
        {
            int rowindex = gvr.RowIndex;
            if (gvr.RowType == DataControlRowType.DataRow)
            {
                //RadioButton rb = (RadioButton)gvr.Cells[0].FindControl("rdbbener");
                CheckBox rb = (CheckBox)gvr.Cells[0].FindControl("chkSelect");
                if (rb.Checked)
                {
                    BtnSubmit.Visible = true;
                    txtDateOfBirth.Attributes.Remove("readonly");
                    string address = Convert.ToString(gvr.Cells[4].Text).Trim();
                    // Translate(address);
                    string name = Convert.ToString(gvr.Cells[2].Text).Trim();
                    string dob = Convert.ToString(gvr.Cells[7].Text).Trim().Replace("&nbsp;", "");
                    if (!string.IsNullOrEmpty(dob) && dob != "NULL")
                    {
                        string[] formats = { "dd/MM/yyyy", "dd-MMM-yyyy", "yyyy-MM-dd", "dd-MM-yyyy", "M/d/yyyy", "dd MMM yyyy" };
                        string converted = DateTime.ParseExact(dob, formats, CultureInfo.InvariantCulture, DateTimeStyles.None).ToString("MM/dd/yyyy");
                        dob = converted;
                    }
                    string Gender = Convert.ToString(gvr.Cells[6].Text).Trim();
                    string releation = Convert.ToString(gvr.Cells[3].Text).Trim();
                    string card_type = Convert.ToString(gvr.Cells[5].Text).Trim();
                    string status = Convert.ToString(gvr.Cells[8].Text).Trim();
                    bool istrue = false;
                    bool isvalid = false;
                    isvalid = isValid(name);
                    if (card_type == "NPHH")
                    {
                        card_type = "APL";
                    }
                    if (card_type == "PHH" || card_type == "AAY")
                    {
                        card_type = "BPL";
                    }
                    if (!isvalid)
                    {
                        istrue = true;
                        name = Convert.ToString(gvr.Cells[9].Text).Trim();
                        isvalid = isValid(name);
                    }
                    if (!isvalid && istrue)
                    {
                        name = "";
                    }
                    ViewState["ActiveUser"] = "Y";
                    if (status == "In Active")
                    {
                        BtnSubmit.Visible = false;
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('This Member Is Inactive cannot submit Preauth. !!' );", true);
                        ViewState["ActiveUser"] = "N";
                        return false;
                    }
                    if (releation == "Family Head")
                    {
                        if (!string.IsNullOrEmpty(name) && !name.Equals("NA"))
                        {
                            if (name.Length > 3)
                            {
                                // txtFamilyHeadName.Value = name;
                                ViewState["Patname"] = name;
                                releation = "Self/Employee";
                                txtpname.Value = name;
                                txtpname.Disabled = true;
                                // txtFamilyHeadName.Disabled = true;
                            }
                        }

                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(name) && !name.Equals("NA"))
                        {
                            if (name.Length > 3)
                            {
                                txtpname.Value = name;
                                ViewState["Patname"] = name;
                                txtpname.Disabled = true;
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(address) && !address.Equals("NA"))
                    {
                        txtaddr.Value = "";
                        // txtAddress.Disabled = true;
                    }
                    if (!string.IsNullOrEmpty(card_type) && !card_type.Equals("NA"))
                    {
                        foreach (System.Web.UI.WebControls.ListItem rl in DdlFamilyType.Items)
                        {
                            if (rl.Text.ToLower() == card_type.ToLower())
                            {
                                DdlFamilyType.SelectedValue = rl.Value;
                                DdlFamilyType.Enabled = false;
                                break;
                            }
                        }
                        fillCardType();
                    }
                    //if (!string.IsNullOrEmpty(releation) && !releation.Equals("NA"))
                    //{
                    //    foreach (System.Web.UI.WebControls.ListItem rl in ddlRelationWithHead.Items)
                    //    {
                    //        if (rl.Text.ToLower() == releation.ToLower())
                    //        {
                    //            ddlRelationWithHead.SelectedValue = rl.Value;
                    //            //ddlRelationWithHead.Enabled = false; 
                    //            ViewState["relation"] = rl.Value;
                    //            relation = 1;
                    //            break;
                    //        }
                    //    }
                    //}

                    txtpolno.Value = txtFamilyCardNo.Value;
                    DateTime dDate;

                    int days = 0;
                    if (!string.IsNullOrEmpty(dob) && !dob.Equals("NA"))
                    {
                        if (DateTime.TryParse(dob, out dDate))
                        {
                            days = (DateTime.Now.Year) - (dDate.Year);

                            if (days < 200)
                            {
                                String.Format("{0:d/MM/yyyy}", dDate);
                                txtDateOfBirth.Value = Convert.ToDateTime(dDate).ToString("dd/MM/yyyy", enGB);
                                //txtDateOfBirth.Disabled = true;
                                int age = (DateTime.Now.Year) - (dDate.Year);
                                if (age != 0 && !age.Equals("NA"))
                                {
                                    txtage.Value = Convert.ToString(age);
                                    DDlage.SelectedValue = "Years";
                                    //  DDlage.Enabled = false;
                                    // txtage.Disabled = true;
                                }

                            }

                        }


                    }

                    //if (!string.IsNullOrEmpty(Gender) && !Gender.Equals("NA"))
                    //{

                    //    foreach (System.Web.UI.WebControls.ListItem sx in ddlGender.Items)
                    //    {
                    //        string sex = "Select";
                    //        if (Gender.ToLower() == "m" || Gender.ToLower() == "male")
                    //        {
                    //            sex = "male";
                    //        }
                    //        else if (Gender.ToLower() == "f" || Gender.ToLower() == "female")
                    //        {
                    //            sex = "female";
                    //        }
                    //        if (sx.Text.ToLower() == sex)
                    //        {
                    //          //  ddlGender.SelectedValue = sx.Value;
                    //            //ddlGender.Enabled = false;
                    //            break;
                    //        }
                    //    }

                    //}
                    return true;
                }
            }
        }
        return false;
    }
    public static DataSet ConvertXmlNodeToDataSet(XmlNode xmlnodeinput)
    {
        //declaring data set object
        DataSet dataset = null;
        if (xmlnodeinput != null)
        {
            XmlTextReader xtr = new XmlTextReader(xmlnodeinput.OuterXml, XmlNodeType.Element, null);
            dataset = new DataSet();
            dataset.ReadXml(xtr);
        }

        return dataset;
    }

    //Added By Vignesh {For Aadhaar Validation [10-Dec-2024]}
    protected void btnSrchCardNo_Click(object sender, EventArgs e)
    {
        try
        {
            string cardno = TxtAadhaarNo.Value.Trim();
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }
    protected void BtnRequestOtp_Click(object sender, EventArgs e)
    {
        if (rbScanType.SelectedValue == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select the Scan Type');", true);
            return;
        }
        if (!String.IsNullOrEmpty(TxtAadhaarNo.Value.Trim()) && IsNumeric(TxtAadhaarNo.Value.Trim()) == false)
        {
            MessageLBL.Text = "Please Enter Aadhar CardNo in Numbers.";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( 'Please Enter Aadhar CardNo in Numbers.');", true);
            return;
        }
        if (!String.IsNullOrEmpty(TxtAadhaarNo.Value.Trim()) && TxtAadhaarNo.Value.Trim().ToString().Length != 12 && TxtAadhaarNo.Value.Trim().ToString().Length > 0)
        {
            MessageLBL.Text = "Please Enter 12 digit Aadhaar CardNo.";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( 'Please Enter 12 digit Aadhaar CardNo.');", true);
            return;
        }
        if (TxtAadhaarNo.Value.Trim().Length == 12)
        {
            RequestObject request = new RequestObject();
            request.setAadhaarNumber(TxtAadhaarNo.Value);

            request.setTransaction(Util.generateTransactionId(TypeOfRequest.Others));
            string res = Util.generateTransactionId(TypeOfRequest.Others);
            request.setOtpRequestType(OTPRequestType.AADHAAR);
            request.setTimeStamp(Util.getTimeStamp());
            request.setOtpOption(OtpOptions.Only_SMS);
            KRDHConnectorImpl krdhConnector = new KRDHConnectorImpl();
            KYCRequest kYCRequest = new KYCRequest();
            kYCRequest.setAuthenticationType(ResidentAuthenticationType.FINGERPRINT);
            kYCRequest.setDecryptionRequired(false);
            kYCRequest.setLocalLanguageRequired(false);
            kYCRequest.setPrintFormatRequired(false);
            request.setKycRequest(kYCRequest);
            ResponseObject response = krdhConnector.RequestOTP(request);
            Console.WriteLine("Got Response");
            Console.WriteLine(response.getError());
            Console.WriteLine(response.getErrorMessage());

            if (Session["AADHAAROTPTRN"] != null)
            {
                Session["AADHAAROTPTRN"] = null;
            }
            Session["AADHAAROTPTRN"] = response.getTransaction();

            if (response.getStatus().Equals("N"))
            {
                Console.WriteLine("Failed to generate the request.");
                Console.WriteLine(response.getError());
                Console.WriteLine(response.getErrorMessage());
                if (String.IsNullOrEmpty(response.getErrorMessage()))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Failed to generate the otp request');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( '" + response.getErrorMessage() + "');", true);
                }
            }
            else
            {
                Console.WriteLine(response.getTimeStamp());
                Console.WriteLine(response.getTransaction());
                if (response.getResponseStatus().ToLower().Equals("y"))
                {
                    BtnValidateotpAadhaar.Enabled = true;
                    Console.WriteLine("SUCCESS");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('OTP has been sent to your Aadhaar linked mobile no');", true);
                }
                else
                {
                    Console.WriteLine(response.getError());
                    Console.WriteLine(response.getErrorMessage());

                    if (String.IsNullOrEmpty(response.getErrorMessage()))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Failed to generate the otp request');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( '" + response.getErrorMessage() + "');", true);
                    }
                }
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter the Aadhaar no');", true);
        }
    }
    protected void BtnValidateotpAadhaar_Click(object sender, EventArgs e)
    {
        if (rbScanType.SelectedValue == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( 'Please select the Scan Type');", true);
            return;
        }
        if (!String.IsNullOrEmpty(TxtAadhaarNo.Value.Trim()) && IsNumeric(TxtAadhaarNo.Value.Trim()) == false)
        {
            MessageLBL.Text = "Please Enter Aadhar CardNo in Numbers.";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( 'Please Enter Aadhar CardNo in Numbers.');", true);
            return;
        }
        if (!String.IsNullOrEmpty(TxtAadhaarNo.Value.Trim()) && TxtAadhaarNo.Value.Trim().ToString().Length != 12 && TxtAadhaarNo.Value.Trim().ToString().Length > 0)
        {
            MessageLBL.Text = "Please Enter 12 digit Aadhaar CardNo.";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( 'Please Enter 12 digit Aadhaar CardNo.');", true);
            return;
        }
        if (TxtAadhaarNo.Value.Trim().Length == 12 && txtOTP.Text.Trim().Length > 4)
        {
            KYCRequest kYCRequest = new KYCRequest();
            kYCRequest.setAuthenticationType(ResidentAuthenticationType.OTP);
            kYCRequest.setDecryptionRequired(false);
            kYCRequest.setLocalLanguageRequired(false);
            kYCRequest.setPrintFormatRequired(false);
            RequestObject request = new RequestObject();
            request.setAadhaarNumber(TxtAadhaarNo.Value);
            request.setVersion("2.0");
            //request.setUdc("AYU09JAN2019100016");
            request.setUdc("SAS14SEP2020100008");
            request.setTimeStamp(Util.getTimeStamp());
            request.setResidentConsent(true);
            request.setKycRequest(kYCRequest);
            PinValue pv = new PinValue();
            pv.setOtp(txtOTP.Text);

            string txn = string.Empty;
            txn = Session["AADHAAROTPTRN"] != null ? Session["AADHAAROTPTRN"].ToString() : null;

            //String txn = Util.generateTransactionId(TypeOfRequest.Others);
            //request.setTransaction(txn);

            request.setTransaction(txn);
            request.setPinValue(pv);
            KRDHConnectorImpl krdhConnector = new KRDHConnectorImpl();
            ResponseObject response = krdhConnector.requestKYC(request);
            Console.WriteLine("Got Response");
            Console.WriteLine(response.getInfo());
            if (response.getStatus().Equals("N"))
            {
                Console.WriteLine("Failed to generate the request.");
                Console.WriteLine(response.getError());
                Console.WriteLine(response.getErrorMessage());
                if (String.IsNullOrEmpty(response.getErrorMessage()))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Aadhaar otp verification is unsuccessful');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( '" + response.getErrorMessage() + "');", true);
                }
            }
            else
            {

                if (response.getResponseStatus().ToLower().Equals("y"))
                {
                    if (!response.GetKycRes().UidData.Poa.state.ToUpper().Equals("KARNATAKA"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Your aadhar card does not belong to karnataka state.');", true);
                        return;
                    }

                    string auth = Encoding.UTF8.GetString(response.GetKycRes().Rar);
                    Console.WriteLine(auth);

                    ddlKutumba.SelectedValue = "A";
                    txtFamilyCardNo.Disabled = true;
                    FilePatientPhoto.Visible = false;
                    ImageButton2.Enabled = false;
                    ddlKutumba.Enabled = false;
                    ddlKutumba.Items.FindByValue("A").Selected = true;
                    Aadhaar_Freeze();


                    string co = response.GetKycRes().UidData.Poa.co;
                    string country = response.GetKycRes().UidData.Poa.country;
                    string dist = response.GetKycRes().UidData.Poa.dist;
                    string house = response.GetKycRes().UidData.Poa.house;
                    string lm = response.GetKycRes().UidData.Poa.lm;
                    string loc = response.GetKycRes().UidData.Poa.loc;
                    string pc = response.GetKycRes().UidData.Poa.pc;
                    string po = response.GetKycRes().UidData.Poa.po;
                    string state = response.GetKycRes().UidData.Poa.state;
                    string street = response.GetKycRes().UidData.Poa.street;
                    string subdist = response.GetKycRes().UidData.Poa.subdist;
                    string vtc = response.GetKycRes().UidData.Poa.vtc;

                    string name = response.GetKycRes().UidData.Poi.name;
                    string gender = response.GetKycRes().UidData.Poi.gender;
                    string dob = response.GetKycRes().UidData.Poi.dob;

                    string combineall = "-co:--" + co + "-country:--" + country +
                        "-dist:--" + dist + "-house:--" + house
                        + "-lm:--" + lm + "-loc:--" + loc
                        + "-pc:--" + pc + "-po:--" + po
                   + "-state:--" + state + "-street:--" + street
                   + "-subdist:--" + subdist + "-vtc:--" + vtc
                    + "-name:--" + name + "-gender:--" + gender
                     + "-dob:--" + dob;

                    //txtDateOfBirth.Value = response.GetKycRes().UidData.Poi.dob;
                    txtDateOfBirth.Value = DateTime.ParseExact(response.GetKycRes().UidData.Poi.dob, "dd-MM-yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy");
                    try
                    {
                        DateTime dDate; int days = 0;
                        if (!string.IsNullOrEmpty(dob) && !dob.Equals("NA"))
                        {
                            int age = (DateTime.Now.Year) - (DateTime.ParseExact(response.GetKycRes().UidData.Poi.dob, "dd-MM-yyyy", CultureInfo.InvariantCulture).Year);
                            if (age != 0 && !age.Equals("NA"))
                            {
                                txtage.Value = Convert.ToString(age);
                                DDlage.SelectedValue = "Years";
                                //DDlage.Enabled = false;
                                //txtage.Disabled = true;
                            }

                            //if (DateTime.TryParse(DateTime.ParseExact(response.GetKycRes().UidData.Poi.dob, "dd-MM-yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy"), out dDate))
                            //{
                            //    days = (DateTime.Now.Year) - (dDate.Year);
                            //    if (days < 200)
                            //    {
                            //        String.Format("{0:d/MM/yyyy}", dDate);
                            //        //txtDateOfBirth.Value = Convert.ToDateTime(dDate).ToString("dd/MM/yyyy", enGB);
                            //        //txtDateOfBirth.Disabled = true;
                            //        int age = (DateTime.Now.Year) - (dDate.Year);
                            //        if (age != 0 && !age.Equals("NA"))
                            //        {
                            //            txtage.Value = Convert.ToString(age);
                            //            DDlage.SelectedValue = "Years";
                            //            //DDlage.Enabled = false;
                            //            //txtage.Disabled = true;
                            //        }
                            //    }
                            //}
                        }
                    }
                    catch
                    {
                        txtDateOfBirth.Disabled = false;
                        txtage.Disabled = false;
                        DDlage.Enabled = true;
                    }

                    PostalCodeTB.Text = response.GetKycRes().UidData.Poa.pc;
                    txtpname.Value = response.GetKycRes().UidData.Poi.name;
                    try
                    {
                        string strGender = response.GetKycRes().UidData.Poi.gender;
                        if (strGender.ToLower() == "m" || strGender.ToLower() == "male")
                        {
                            ddlsex.SelectedValue = "male";
                        }
                        else if (strGender.ToLower() == "f" || strGender.ToLower() == "female")
                        {
                            ddlsex.SelectedValue = "female";
                        }
                        //ddlsex.SelectedValue = response.GetKycRes().UidData.Poi.gender;
                    }
                    catch
                    {
                        ddlsex.Enabled = false;
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please check the gender.');", true);
                    }
                    txtEmpName.Value = response.GetKycRes().UidData.Poa.co;
                    TxtState.Text = response.GetKycRes().UidData.Poa.state;
                    TxtVillage.Text = response.GetKycRes().UidData.Poa.vtc;
                    txtaddr.Value = house + ", " + street + ", " + vtc + ", " + dist + ", " + state + ", " + country + ".";
                    string imreBase64Data = Convert.ToBase64String(response.GetKycRes().UidData.Pht);
                    string imgDataURL = string.Format("data:image/png;base64,{0}", imreBase64Data);
                    //Passing image data in viewbag to view  
                    ImgPhoto.Src = imgDataURL;
                    string bs64OfBytes = Convert.ToBase64String(response.GetKycRes().UidData.Pht);
                    ViewState["AADHAARIMG"] = bs64OfBytes;
                    ViewState["Patname"] = response.GetKycRes().UidData.Poi.name;
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), "script", "<script type='text/javascript'>Getdateofbirth();</script>", false);

                    try
                    {
                        ddlDistrict.ClearSelection();
                        ddlDistrict.Items.FindByText(dist.ToUpper()).Selected = true;
                        ddlDistrict.Enabled = false;

                    }
                    catch { ddlDistrict.Enabled = true; }
                    try
                    {

                        string entitycode = DdlProvider.SelectedValue.ToString();
                        DistrictAffTaluk(entitycode, dist.ToUpper());
                        ddlTaluk.ClearSelection();
                        ddlTaluk.Items.FindByText(vtc.ToUpper()).Selected = true;
                        ddlTaluk.Enabled = false;
                    }
                    catch { ddlTaluk.Enabled = true; }
                    Console.WriteLine(response.GetKycRes().UidData.uid);
                    Console.WriteLine("SUCCESS");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Aadhaar number is successfully verified');", true);
                    hdnAadharFlag.Value = "1";
                    hdnModeofverify.Value = "OTP";
                    ViewState["BEN_FETCH_CARD_TYPE"] = "AADHAAR";
                }
                else
                {
                    Console.WriteLine(response.getError());
                    Console.WriteLine(response.getErrorMessage());
                    if (String.IsNullOrEmpty(response.getErrorMessage()))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Aadhaar otp verification is unsuccessful');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + response.getErrorMessage() + "');", true);
                    }
                }
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter the Aadhaar no and otp');", true);
        }

    }
    protected void ddlFamilyType_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        objMasterCardBAL = new MasterCardBAL();
        try
        {
            fillCardType();
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }
    protected void Aadhaar_Freeze()
    {
        btnDraft.Visible = true;
        //btnCapture.Enabled = false;
        //BtnValidateAadhaar.Enabled = false;
        BtnRequestOtp.Enabled = false;
        txtOTP.Enabled = false;
        //TxtTPAID.Attributes.Remove("readonly");
        TxtAadhaarNo.Attributes.Add("readonly", "readonly");
        BtnValidateotpAadhaar.Enabled = false;

        txtpname.Disabled = true;
        txtFamilyCardNo.Disabled = true;
        txtEmpName.Disabled = true;

        TxtAadhaarNo.Disabled = true;
        txtDateOfBirth.Disabled = false;//true;
        txtage.Disabled = true;
        // txtDateOfBirth.Attributes.Add("readonly", "readonly");
        txtDateOfBirth.Attributes.Remove("readonly");
        ImgPhoto.Disabled = true;
        TxtState.Enabled = false;
        txtaddr.Disabled = true;
        PostalCodeTB.Enabled = false;
        TxtVillage.Enabled = false;
        ddlsex.Enabled = false;
        //ddlFamilyCardType.Enabled = false;

        DDlage.Enabled = false;

        ddlDistrict.Enabled = false;
        rbScanType.Enabled = false;
        ddlTaluk.Enabled = false;
        //ddlFamilyType.Enabled = false;



    }
    protected void chkbabyof_CheckedChanged(object sender, EventArgs e)
    {
        string patname = Convert.ToString(ViewState["Patname"]);
        if (chkbabyof.Checked && patname.Length > 3)
        {
            txtpname.Value = "Baby Of " + patname;
        }
        else
        {
            txtpname.Value = Convert.ToString(ViewState["Patname"]);
        }
    }
    public static bool IsNumeric(string checkvalue)
    {
        foreach (char c in checkvalue)
        {
            if (!char.IsDigit(c))
            {
                return false;
            }
        }

        return true;
    }
}
public class Kutumba
{
    public string DeptID { get; set; }
    public string BenID { get; set; }
    public string RC_Number { get; set; }
    public string Aadhar_No { get; set; }
    public string ClientCode { get; set; }
    public string HashedMac { get; set; }
    public string APIVersion { get; set; }
    public string IsPhotoRequired { get; set; }
    public string Member_ID { get; set; }
    public string Mobile_No { get; set; }
    public string Request_ID { get; set; }
    public string UIDType { get; set; }

}

public class KutumbaResponse
{
    public int StatusCode { get; set; }
    public string StatusText { get; set; }
    public string EncResultData { get; set; }

}

