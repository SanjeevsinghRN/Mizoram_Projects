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
using System.Text;
using RN.CLAIM_MODEL;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Web.Script.Serialization;

public partial class HospEmpanel_Stage1 : BasePage
{
    #region PRIVATE FIELDS
    Err_Log appErr = new Err_Log();
    HEM_Model objHospitalEmpanelment = new HEM_Model();
    Common_Model objModel_Common = new Common_Model();
    int cachexp = 5;
    string DefaultPayerCode = ConfigurationManager.AppSettings["DefaultPayerCode"].ToString();
    string DefaultPayerSchemeCode = ConfigurationManager.AppSettings["DefaultPayerSchemeCode"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string status = string.Empty;
    string userRole = string.Empty;
    bool isRegistrationApproved = false;
    readonly UserBAL objuser = new UserBAL();

    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            //ShowMessage_DOM("Test By Vignesh", "", "", "");
            if (!IsPostBack)
            {
                ChklPayerScheme.Enabled = false;
                if (ChklPayerScheme.Items.Count > 0)
                {
                    ChklPayerScheme.Items[0].Selected = true;
                }

                string userRole = Session["userid"] != null ? Session["userid"].ToString() : string.Empty;
                lblusername.Text = userRole;

                if (userRole == "")
                {
                    GV_Employee.Visible = false;
                    pnlVerifierRemarks.Visible = false;
                    userdetails.Visible = false;
                }
                else
                {
                    GV_Employee.Visible = true;
                    pnlVerifierRemarks.Visible = true;
                    userdetails.Visible = true;
                }

                string ref_no = Request.QueryString["refno"] != null ? Request.QueryString["refno"].ToString().Trim() : string.Empty;
                if (string.IsNullOrEmpty(ref_no))
                {
                    anh_searchtab9.Visible = false;
                    anh_searchtab2.Visible = false;
                    anh_searchtab3.Visible = false;
                    anh_searchtab4.Visible = false;
                    anh_searchtab5.Visible = false;
                    anh_searchtab6.Visible = false;
                    anh_searchtab7.Visible = false;
                    anh_searchtab8.Visible = false;
                    btnNext.Visible = false;
                    TxtEntityemail.Enabled = true;
                }
                else if (Request.QueryString["refno"] != null)
                {
                    TxtEntityemail.Enabled = false;
                    //string refno = Request.QueryString["refno"].ToString().Trim().Replace("+", "%2b");
                    //myIframe2.Attributes["src"] = "../HospEmpanel/Stage2.aspx?refno=" + refno + "&page=2";
                    //myIframe3.Attributes["src"] = "../HospEmpanel/Stage3.aspx?refno=" + refno + "&page=3";
                    //myIframe4.Attributes["src"] = "../HospEmpanel/StageTest.aspx?refno=" + refno + "&page=4";
                    //myIframe5.Attributes["src"] = "../HospEmpanel/Stage4.aspx?refno=" + refno + "&page=5";
                    //myIframe6.Attributes["src"] = "../HospEmpanel/Stage5.aspx?refno=" + refno + "&page=6";
                    //myIframe7.Attributes["src"] = "../HospEmpanel/Stage6.aspx?refno=" + refno + "&page=7";
                    //myIframe8.Attributes["src"] = "../HospEmpanel/Stage7.aspx?refno=" + refno + "&page=8";
                    //myIframe9.Attributes["src"] = "../HospEmpanel/Stage8.aspx?refno=" + refno + "&page=9";
                    string refno = Request.QueryString["refno"].ToString().Trim().Replace("+", "%2b");
                    string hid = Request.QueryString["HID"].ToString().Trim().Replace("+", "%2b");

                    myIframe2.Attributes["src"] = "../HospEmpanel/Stage2.aspx?refno=" + refno + "&HID=" + hid + "&page=2";
                    myIframe3.Attributes["src"] = "../HospEmpanel/Stage3.aspx?refno=" + refno + "&HID=" + hid + "&page=3";
                    myIframe4.Attributes["src"] = "../HospEmpanel/StageTest.aspx?refno=" + refno + "&HID=" + hid + "&page=4";
                    myIframe5.Attributes["src"] = "../HospEmpanel/Stage4.aspx?refno=" + refno + "&HID=" + hid + "&page=5";
                    myIframe6.Attributes["src"] = "../HospEmpanel/Stage5.aspx?refno=" + refno + "&HID=" + hid + "&page=6";
                    myIframe7.Attributes["src"] = "../HospEmpanel/Stage6.aspx?refno=" + refno + "&HID=" + hid + "&page=7";
                    myIframe8.Attributes["src"] = "../HospEmpanel/Stage7.aspx?refno=" + refno + "&HID=" + hid + "&page=8";
                    myIframe9.Attributes["src"] = "../HospEmpanel/Stage8.aspx?refno=" + refno + "&HID=" + hid + "&page=9";


                    if (Request.QueryString["page"] != null)
                    {
                        TxtEntityemail.Enabled = false;
                        string pageno = Request.QueryString["page"].ToString();
                        string tabID = string.Empty;
                        searchtab1.Attributes.Add("class", searchtab1.Attributes["class"].ToString().Replace("active", ""));
                        searchtab2.Attributes.Add("class", searchtab1.Attributes["class"].ToString().Replace("active", ""));
                        searchtab3.Attributes.Add("class", searchtab1.Attributes["class"].ToString().Replace("active", ""));
                        searchtab4.Attributes.Add("class", searchtab1.Attributes["class"].ToString().Replace("active", ""));
                        searchtab5.Attributes.Add("class", searchtab1.Attributes["class"].ToString().Replace("active", ""));
                        searchtab6.Attributes.Add("class", searchtab1.Attributes["class"].ToString().Replace("active", ""));
                        searchtab7.Attributes.Add("class", searchtab1.Attributes["class"].ToString().Replace("active", ""));
                        searchtab8.Attributes.Add("class", searchtab1.Attributes["class"].ToString().Replace("active", ""));
                        searchtab9.Attributes.Add("class", searchtab1.Attributes["class"].ToString().Replace("active", ""));
                        switch (pageno)
                        {
                            case "1":
                                searchtab1.Attributes.Add("class", searchtab1.Attributes["class"].ToString().Replace("active", ""));
                                searchtab1.Attributes.Add("class", "container-fluid tab-pane active");
                                tabID = "anh_searchtab1";
                                anh_searchtab1.Attributes.Add("class", "nav-link active");
                                anh_searchtab2.Attributes.Add("class", anh_searchtab1.Attributes["class"].ToString().Replace("active", ""));
                                break;
                            case "2":
                                searchtab2.Attributes.Add("class", "container-fluid tab-pane active");
                                tabID = "anh_searchtab2";
                                anh_searchtab2.Attributes.Add("class", "nav-link active");
                                anh_searchtab1.Attributes.Add("class", anh_searchtab1.Attributes["class"].ToString().Replace("active", ""));
                                break;
                            case "3":
                                searchtab1.Attributes.Add("class", searchtab1.Attributes["class"].ToString().Replace("active", ""));
                                searchtab3.Attributes.Add("class", "container-fluid tab-pane active");
                                tabID = "anh_searchtab3";
                                anh_searchtab3.Attributes.Add("class", "nav-link active");
                                anh_searchtab1.Attributes.Add("class", anh_searchtab1.Attributes["class"].ToString().Replace("active", ""));
                                break;
                            case "4":
                                searchtab4.Attributes.Add("class", "container-fluid tab-pane active");
                                tabID = "anh_searchtab4";
                                anh_searchtab4.Attributes.Add("class", "nav-link active");
                                anh_searchtab1.Attributes.Add("class", anh_searchtab1.Attributes["class"].ToString().Replace("active", ""));
                                break;
                            case "5":
                                searchtab5.Attributes.Add("class", "container-fluid tab-pane active");
                                tabID = "anh_searchtab5";
                                anh_searchtab5.Attributes.Add("class", "nav-link active");
                                anh_searchtab1.Attributes.Add("class", anh_searchtab1.Attributes["class"].ToString().Replace("active", ""));
                                break;
                            case "6":
                                searchtab6.Attributes.Add("class", "container-fluid tab-pane active");
                                tabID = "anh_searchtab6";
                                anh_searchtab6.Attributes.Add("class", "nav-link active");
                                anh_searchtab1.Attributes.Add("class", anh_searchtab1.Attributes["class"].ToString().Replace("active", ""));
                                break;
                            case "7":
                                searchtab7.Attributes.Add("class", "container-fluid tab-pane active");
                                tabID = "anh_searchtab7";
                                anh_searchtab7.Attributes.Add("class", "nav-link active");
                                anh_searchtab1.Attributes.Add("class", anh_searchtab1.Attributes["class"].ToString().Replace("active", ""));
                                break;
                            case "8":
                                searchtab8.Attributes.Add("class", "container-fluid tab-pane active");
                                tabID = "anh_searchtab8";
                                anh_searchtab8.Attributes.Add("class", "nav-link active");
                                anh_searchtab1.Attributes.Add("class", anh_searchtab1.Attributes["class"].ToString().Replace("active", ""));
                                break;
                            case "9":
                                searchtab9.Attributes.Add("class", "container-fluid tab-pane active");
                                tabID = "anh_searchtab9";
                                anh_searchtab9.Attributes.Add("class", "nav-link active");
                                anh_searchtab1.Attributes.Add("class", anh_searchtab1.Attributes["class"].ToString().Replace("active", ""));
                                break;
                        }
                    }
                }

                string payercode = string.Empty;
                string payerSchemecode = string.Empty;
                string strRefno = string.Empty;
                string strHid = string.Empty;
                ViewState["HID"] = "0";

                payercode = Request.QueryString["payercode"] != null ? QueryStringModule.DecryptParam("payercode", Request.QueryString["payercode"].ToString()) : DefaultPayerCode;
                payerSchemecode = Request.QueryString["payerschemecode"] != null ? QueryStringModule.DecryptParam("payerschemecode", Request.QueryString["payerschemecode"].ToString()) : DefaultPayerSchemeCode;


                if (payercode.Length > 2)
                {
                    payercode = payercode.Trim();
                    bool flag = false;
                    string payername = objHospitalEmpanelment.GetEntityName(payercode);

                    flag = objHospitalEmpanelment.CheckAvailabePayerCode(payercode);
                    if (objHospitalEmpanelment.CheckBlackList(payercode) || flag == false)
                    {
                        Session["msg"] = "Payer is not valid.";
                        Response.Redirect("SearchOnlineEmpanellmentRequest.aspx", false);
                    }
                    else
                    {

                        txtPayerName.Text = payername;
                        txtPayerName.Enabled = false;
                        HidPayerCode.Value = payercode;
                        ViewState["PayerCode"] = payercode;

                        FillHospitalType();
                        fillMasterTypeData(ViewState["PayerCode"].ToString(), DdlHospitaltype.SelectedItem.Text.ToString(), "HT");
                        ddlState.Items.AddRange(objHospitalEmpanelment.GetState());
                        ListItem items = ddlState.Items.FindByValue("MIZORAM");
                        if (items != null)
                        {
                            ddlState.ClearSelection();
                            items.Selected = true;
                        }

                        ddlState.Enabled = false;

                        if (payerSchemecode.Length > 2)
                        {
                            payerSchemecode = payerSchemecode.Trim();
                            payerSchemecode = payerSchemecode.Replace(" ", "");
                            payerSchemecode = payerSchemecode.Replace("<", "");
                            payerSchemecode = payerSchemecode.Replace("?", "");
                            if (objHospitalEmpanelment.CheckBlackList(payerSchemecode))
                            {
                                Session["msg"] = "Payer Scheme is not valid.";
                                Response.Redirect("SearchOnlineEmpanellmentRequest.aspx", false);
                            }
                            else
                            {
                                DataTable dt = objHospitalEmpanelment.GetPayerHealthScheme(payercode);

                                if (dt != null && dt.Rows.Count > 0)
                                {
                                    DataRow[] dr = dt.Select("SCHEMEID = '" + payerSchemecode + "'");
                                    ChklPayerScheme.DataSource = dt;
                                    ChklPayerScheme.DataTextField = "healthscheme";
                                    ChklPayerScheme.DataValueField = "SCHEMEID";
                                    ChklPayerScheme.DataBind();
                                    foreach (ListItem item in ChklPayerScheme.Items)
                                    {
                                        if (item.Value == payerSchemecode)
                                        {
                                            item.Selected = true;
                                            break;
                                        }
                                    }

                                    hidpayerscheme.Value = payerSchemecode;
                                }
                            }
                            FillDistrict();
                        }
                    }
                    if (Session["userRole"] == null)
                    {
                        TxtRemarks.Enabled = false;
                    }
                    SetInitialRow();
                }

                if (Request.QueryString["refno"] != null)
                {
                    DdlHospitaltype.Enabled = false;
                    strRefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                    if (objHospitalEmpanelment.CheckBlackList(strRefno) != true)
                    {
                        ViewState["REFNO"] = hidBasicInfo.Value = strRefno;
                        if (Request.QueryString["HID"] != null)
                        {
                            strHid = QueryStringModule.DecryptParam("HID", Request.QueryString["HID"].ToString());
                        }
                        else
                        {
                            strHid = objHospitalEmpanelment.GetHidwithdraft(strRefno);
                            strHid = strHid.Trim('"');
                        }
                        ViewState["HID"] = Convert.ToString(strHid);

                        GetEmpanelmentData(strRefno, strHid);
                        TxtEntitymobile.Enabled = false;
                    }
                    else
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger");
                        //Lbldemographic.Text = "Invalid Ref Id.";
                        ShowMessage_DOM("", "", "Invalid Ref Id.", "");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Lbldemographic.Text = "An error occurred while loading the page.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage1-Page_Load Error -> " + ex.ToString());
        }
    }

    private void FillHospitalType()
    {
        try
        {
            DataTable hospDT = objHospitalEmpanelment.GetMasterTypeDate(ViewState["PayerCode"].ToString(), "H", "HS");
            DdlHospitalSpeciality.DataSource = hospDT;
            DdlHospitalSpeciality.DataTextField = Convert.ToString(hospDT.Columns["MASTER_TYPE_DATA"]);
            DdlHospitalSpeciality.DataValueField = Convert.ToString(hospDT.Columns["MASTER_TYPE_DATA"]);
            DdlHospitalSpeciality.DataBind();
            DdlHospitalSpeciality.ClearSelection();
            DdlHospitalSpeciality.Items.Insert(0, new ListItem("Select Speciality", "0"));
        }
        catch (Exception ex)
        {
            //Lbldemographic.Text = "An error occurred while loading the hospital type.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage1-FillHospitalType ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void DdlHospitaltype_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            fillMasterTypeData(ViewState["PayerCode"].ToString(), DdlHospitaltype.SelectedItem.Text, "HT");
        }
        catch (HttpException ex)
        {
            // Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage1-DdlHospitaltype_SelectedIndexChanged HttpException -> " + ex.ToString());
        }
        catch (Exception ex)
        {
            //Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage1-DdlHospitaltype_SelectedIndexChanged Exception -> " + ex.ToString());
        }
        finally
        {
            if (objHospitalEmpanelment != null) objHospitalEmpanelment = null;
        }

    }

    private void fillMasterTypeData(string entitycode, string entityType, string MasterType)
    {
        try
        {
            if (entityType == "DIAGNOSTIC CENTER")
            {
                entityType = "D";
            }
            else if (entityType == "AUTISM TREATING CENTER")
            {
                entityType = "A";
            }
            else if (entityType == "EAELY INTERVENTION CENTRE/DAY CARE CENTRE/SPECIAL SCHOOLS/REHABILITATION HOMES/OTHERS" || entityType == "EAELY INTERVENTION CENTRE/DAY CARE" || entityType == "EAELY INTERVENTION CENTRE/DAY")
            {
                entityType = "R";
            }
            else
            {
                entityType = "H";
            }
            DataTable hospDT = objHospitalEmpanelment.GetMasterTypeDate(entitycode, entityType, MasterType);
            ddlHospSubType.DataSource = hospDT;

            ddlHospSubType.DataTextField = Convert.ToString(hospDT.Columns["MASTER_TYPE_DATA"]);
            ddlHospSubType.DataValueField = Convert.ToString(hospDT.Columns["MASTER_TYPE_DATA"]);
            ddlHospSubType.DataBind();

            ddlHospSubType.ClearSelection();
            ddlHospSubType.Items.Insert(0, new ListItem("Select Hospital Type", "0"));
        }
        catch (Exception ex)
        {
            //Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage1-fillMasterTypeData Exception -> " + ex.ToString());
        }
    }

    public void GetCurrentStatus(String strRefId, string strHid)
    {
        try
        {
            objHospitalEmpanelment.GetCurrentStatus(strRefId, strHid);

        }
        catch (Exception ex)
        {
            //Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage1-GetCurrentStatus Exception -> " + ex.ToString());
        }
    }

    private void GetEmpanelmentData(String strRefId, String strHid)
    {
        try
        {
            string strCurrentStatus = string.Empty;
            string strPayerScheme = string.Empty;
            DataTable dtTable = null;
            dtTable = new DataTable();
            DataTable dt_emp = null;
            dt_emp = new DataTable();
            dtTable = objHospitalEmpanelment.GetEmpanelmentData(strRefId, strHid);
            if (dtTable.Rows.Count > 0)
            {
                DataRow dr = dtTable.Rows[0];
                refno.InnerText = strRefId;
                ViewState["REFNO"] = hidBasicInfo.Value = Convert.ToString(strRefId);
                ViewState["HID"] = Convert.ToString(strHid);
                ViewState["PayerCode"] = Convert.ToString(dr["PAYER_CODE"].ToString());
                FillHospitalType();
                string pro_type = dr["PROVIDER_TYPE"].ToString().Trim();
                fillMasterTypeData(Convert.ToString(dr["PAYER_CODE"].ToString()), pro_type, "HT");
                txtPayerName.Text = dr["ENTITYNAME"].ToString();
                txtPayerName.Enabled = false;
                HidPayerCode.Value = dr["PAYER_CODE"].ToString();
                strPayerScheme = dr["HEALTHSCHEME"].ToString();
                hidpayerscheme.Value = dr["SCHEMEID"].ToString();
                if (ChklPayerScheme.Items.Count == 0 && strPayerScheme.Length > 2)
                {
                    ChklPayerScheme.DataSource = dtTable;
                    ChklPayerScheme.DataTextField = "HEALTHSCHEME";
                    ChklPayerScheme.DataValueField = "SCHEMEID";
                    ChklPayerScheme.DataBind();
                }
                //new 
                foreach (ListItem item in ChklPayerScheme.Items)
                {
                    DataRow[] rows = dtTable.Select("SCHEMEID = '" + item.Value + "' AND HEALTHSCHEME IS NOT NULL AND SCHEMEID IS NOT NULL");
                    if (rows.Length > 0)
                    {
                        item.Selected = true;

                    }
                    else
                    {
                        item.Selected = false;
                    }
                }
                TxtEntityname.Text = dr["PROVIDER_ENTITY_NAME"].ToString();
                if (DdlProvOwnership.Items.FindByText(dr["PROVIDER_OWNERSHIP"].ToString()) != null)
                {
                    DdlProvOwnership.ClearSelection();
                    DdlProvOwnership.Items.FindByText(dr["PROVIDER_OWNERSHIP"].ToString()).Selected = true;
                }
                string providertype = dr["PROVIDER_TYPE"].ToString().Trim();
                if (providertype == "EAELY INTERVENTION CENTRE/DAY" || providertype == "EAELY INTERVENTION CENTRE/DAY CARE CENTRE/SPECIAL SCHOOLS/REHABILITATION HOMES/OTHERS" || providertype == "EAELY INTERVENTION CENTRE/DAY CARE")
                {
                    DdlHospitaltype.ClearSelection();
                    DdlHospitaltype.Items.FindByValue("R").Selected = true;
                }
                else
                {
                    if (DdlHospitaltype.Items.FindByText(dr["PROVIDER_TYPE"].ToString()) != null)
                    {
                        DdlHospitaltype.ClearSelection();
                        DdlHospitaltype.Items.FindByText(dr["PROVIDER_TYPE"].ToString()).Selected = true;
                    }
                    else
                    {
                        DdlHospitaltype.ClearSelection();
                        DdlHospitaltype.Items.FindByValue("H").Selected = true;
                    }
                }
                if (DdlHospitalSpeciality.Items.FindByText(dr["HOSP_SPECIALITY"].ToString()) != null)
                {
                    DdlHospitalSpeciality.ClearSelection();
                    DdlHospitalSpeciality.Items.FindByText(dr["HOSP_SPECIALITY"].ToString()).Selected = true;
                }
                else
                {
                    DdlHospitalSpeciality.ClearSelection();
                    DdlHospitalSpeciality.Items.FindByValue("0").Selected = true;
                }

                if (ddlHospSubType.Items.FindByText(dr["HOSP_TYPE"].ToString()) != null)
                {
                    ddlHospSubType.ClearSelection();
                    ddlHospSubType.Items.FindByText(dr["HOSP_TYPE"].ToString()).Selected = true;
                    ddlHospSubType.Enabled = false;
                }
                else
                {
                    ddlHospSubType.ClearSelection();
                    ddlHospSubType.Items.FindByValue("0").Selected = true;
                    ddlHospSubType.Enabled = true;
                }
                TxtAddress.Text = dr["ADDRESS"].ToString();
                TxtCity.Text = dr["CITY"].ToString();
                Txtpincode.Text = dr["PINCODE"].ToString();
                if (ddlDistrict.Items.FindByText(dr["DISTRICT"].ToString()) != null)
                {
                    ddlDistrict.ClearSelection();
                    ddlDistrict.Items.FindByText(dr["DISTRICT"].ToString()).Selected = true;
                }
                TxtLandmark.Text = dr["LANDMARK"].ToString();
                if (ddlState.Items.FindByText(dr["STATE"].ToString()) != null)
                {
                    ddlState.ClearSelection();
                    ddlState.Items.FindByText(dr["STATE"].ToString()).Selected = true;
                }
                Txtcountry.Text = String.IsNullOrEmpty(dr["COUNTRY"].ToString()) ? "INDIA" : dr["COUNTRY"].ToString();
                TxtEntityphone.Text = dr["TELEPHONE"].ToString();
                TxtEntitymobile.Text = dr["MD_MOBILE"].ToString();
                TxtEntityemail.Text = dr["EMAIL"].ToString();
                TxtAltContactno.Text = dr["ALTERNATE_CONTACT_NO"].ToString();
                TxtAltEmail.Text = dr["ALTERNATE_EMAIL"].ToString();
                TxtAltAddress.Text = dr["ALTERNATE_COM_ADDRESS"].ToString();
                TxtWeb.Text = dr["WEB_ADDRESS"].ToString();
                if (dr["REGISTRATION_NO"].ToString().Length > 2)
                {
                    ViewState["HospReg"] = dr["REGISTRATION_NO"].ToString();
                }
                TxtRemarks.Text = dr["VERIFIER_REMARKS"].ToString();
                TxtRemarks.Enabled = false;
                bool isRegistrationApproved = false;

                if (dr["ISREGISTRATIONAPPROVED"] != DBNull.Value && dr["ISREGISTRATIONAPPROVED"] != null)
                {
                    isRegistrationApproved = Convert.ToBoolean(dr["ISREGISTRATIONAPPROVED"]);
                }
                userRole = Session["userRole"] != null ? Session["userRole"].ToString() : string.Empty;

                status = dr["CURRENT_STATUS"].ToString().Trim();
                if (isRegistrationApproved)
                {
                    bool isDraftOrNeedMoreInfo = status == "DRAFT" || status == "NEED MORE INFO";
                    bool isEmpanelmentOfficer = userRole == "Hospital Empanelment Officer";

                    if (isRegistrationApproved && isDraftOrNeedMoreInfo)
                    {
                        BtnSaveDemographic.Text = "Save & Next";
                        BtnSaveDemographic.Visible = true;
                        btnNext.Visible = false;
                    }
                    if (status == "")
                    {
                        BtnSaveDemographic.Text = "Save & Next";
                        BtnSaveDemographic.Visible = true;
                        btnNext.Visible = false;
                    }
                }
            }
            if (objHospitalEmpanelment == null)
            {
                objHospitalEmpanelment = new HEM_Model();
            }
            //Fill Employee Details
            dt_emp = objHospitalEmpanelment.GetEmpanelmentData_Employee(strRefId, strHid);
            if (dt_emp.Rows.Count > 0)
            {
                ViewState["CurrentTable"] = dt_emp;
                GV_Employee.DataSource = dt_emp;
                GV_Employee.DataBind();
                SetPreviousData();
            }
            else
            {
                SetInitialRow();
            }
            if (userRole.Contains("DVC") || userRole.Contains("SVC"))
            {
                ControlHelper.DisableControls(Page.Controls);
            }
            if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
            {
                ControlHelper.DisableControls(Page.Controls);
            }
        }
        catch (Exception ex)
        {
            //Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage1-GetEmpanelmentData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void SetInitialRow()
    {
        try
        {

            if (objHospitalEmpanelment == null)
            {
                objHospitalEmpanelment = new HEM_Model();
            }
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("Column1", typeof(string)));
            dt.Columns.Add(new DataColumn("Column2", typeof(string)));
            dt.Columns.Add(new DataColumn("Column3", typeof(string)));
            dt.Columns.Add(new DataColumn("Column4", typeof(string)));
            dt.Columns.Add(new DataColumn("Column5", typeof(string)));
            dt.Columns.Add(new DataColumn("Column6", typeof(string)));

            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dt.Rows.Add(dr);
            //Store the DataTable in ViewState 
            ViewState["CurrentTable"] = dt;
            GV_Employee.DataSource = dt;
            GV_Employee.DataBind();
            DropDownList box1 = (DropDownList)GV_Employee.Rows[0].Cells[1].FindControl("ddlEmpDesignation");
            DataTable dt1 = objHospitalEmpanelment.GetMasterTypeDate(ViewState["PayerCode"].ToString(), "H", "HDG");
            if (dt1.Rows.Count > 0)
            {
                box1.DataSource = dt1;
                box1.DataTextField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
                box1.DataValueField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
                box1.DataBind();
            }
        }
        catch (Exception ex)
        {
            //Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage1-SetInitialRow ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    //private void AddNewRowToGrid()
    //{
    //    try
    //    {

    //        int rowIndex = 0;

    //        if (ViewState["CurrentTable"] != null)
    //        {
    //            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
    //            DataRow drCurrentRow = null;
    //            if (dtCurrentTable.Rows.Count > 0)
    //            {
    //                for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
    //                {
    //                    //extract the TextBox values 
    //                    DropDownList box1 = (DropDownList)GV_Employee.Rows[rowIndex].Cells[1].FindControl("ddlEmpDesignation");
    //                    TextBox box2 = (TextBox)GV_Employee.Rows[rowIndex].Cells[2].FindControl("txtEmpDept");
    //                    TextBox box3 = (TextBox)GV_Employee.Rows[rowIndex].Cells[2].FindControl("txtEmpName");
    //                    TextBox box4 = (TextBox)GV_Employee.Rows[rowIndex].Cells[3].FindControl("txtEmpMobile");
    //                    TextBox box5 = (TextBox)GV_Employee.Rows[rowIndex].Cells[4].FindControl("txtEmpEmail");
    //                    TextBox box6 = (TextBox)GV_Employee.Rows[rowIndex].Cells[5].FindControl("txtEmpFax");

    //                    drCurrentRow = dtCurrentTable.NewRow();
    //                    drCurrentRow["RowNumber"] = i + 1;

    //                    dtCurrentTable.Rows[i - 1]["Column1"] = box1.SelectedValue;
    //                    dtCurrentTable.Rows[i - 1]["Column2"] = box2.Text;
    //                    dtCurrentTable.Rows[i - 1]["Column3"] = box3.Text;
    //                    dtCurrentTable.Rows[i - 1]["Column4"] = box4.Text;
    //                    dtCurrentTable.Rows[i - 1]["Column5"] = box5.Text;
    //                    rowIndex++;
    //                }
    //                dtCurrentTable.Rows.Add(drCurrentRow);
    //                ViewState["CurrentTable"] = dtCurrentTable;

    //                GV_Employee.DataSource = dtCurrentTable;
    //                GV_Employee.DataBind();
    //            }
    //        }
    //        else
    //        {
    //            Response.Write("ViewState is null");
    //        }
    //        SetPreviousData();
    //    }
    //    catch (Exception ex)
    //    {
    //        Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
    //        appErr.Err_Log_Write("Stage1-AddNewRowToGrid ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
    //    }
    //}

    private void AddNewRowToGrid()
    {
        try
        {
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
                DataRow drCurrentRow = null;

                // Only loop through the rows currently visible in the GridView
                for (int rowIndex = 0; rowIndex < GV_Employee.Rows.Count; rowIndex++)
                {
                    DropDownList box1 = (DropDownList)GV_Employee.Rows[rowIndex].FindControl("ddlEmpDesignation");
                    TextBox box2 = (TextBox)GV_Employee.Rows[rowIndex].FindControl("txtEmpDept");
                    TextBox box3 = (TextBox)GV_Employee.Rows[rowIndex].FindControl("txtEmpName");
                    TextBox box4 = (TextBox)GV_Employee.Rows[rowIndex].FindControl("txtEmpMobile");
                    TextBox box5 = (TextBox)GV_Employee.Rows[rowIndex].FindControl("txtEmpEmail");

                    // Calculate actual index in the DataTable
                    int actualIndex = (GV_Employee.PageIndex * GV_Employee.PageSize) + rowIndex;

                    if (actualIndex < dtCurrentTable.Rows.Count)
                    {
                        dtCurrentTable.Rows[actualIndex]["Column1"] = box1.SelectedValue;
                        dtCurrentTable.Rows[actualIndex]["Column2"] = box2.Text;
                        dtCurrentTable.Rows[actualIndex]["Column3"] = box3.Text;
                        dtCurrentTable.Rows[actualIndex]["Column4"] = box4.Text;
                        dtCurrentTable.Rows[actualIndex]["Column5"] = box5.Text;
                    }
                }

                // Add new blank row
                drCurrentRow = dtCurrentTable.NewRow();
                drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                dtCurrentTable.Rows.Add(drCurrentRow);

                ViewState["CurrentTable"] = dtCurrentTable;
                GV_Employee.DataSource = dtCurrentTable;
                GV_Employee.DataBind();

                SetPreviousData();
            }
            else
            {
                Response.Write("ViewState is null");
            }
        }
        catch (Exception ex)
        {
            //Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage1-AddNewRowToGrid ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    //private void SetPreviousData()
    //{
    //    try
    //    {
    //        int rowIndex = 0;
    //        if (ViewState["CurrentTable"] != null)
    //        {
    //            DataTable dt = (DataTable)ViewState["CurrentTable"];
    //            if (dt.Rows.Count > 0)
    //            {
    //                for (int i = 0; i < dt.Rows.Count; i++)
    //                {
    //                    DropDownList box1 = (DropDownList)GV_Employee.Rows[rowIndex].Cells[1].FindControl("ddlEmpDesignation");
    //                    TextBox box2 = (TextBox)GV_Employee.Rows[rowIndex].Cells[2].FindControl("txtEmpDept");
    //                    TextBox box3 = (TextBox)GV_Employee.Rows[rowIndex].Cells[2].FindControl("txtEmpName");
    //                    TextBox box4 = (TextBox)GV_Employee.Rows[rowIndex].Cells[3].FindControl("txtEmpMobile");
    //                    TextBox box5 = (TextBox)GV_Employee.Rows[rowIndex].Cells[4].FindControl("txtEmpEmail");
    //                    TextBox box6 = (TextBox)GV_Employee.Rows[rowIndex].Cells[5].FindControl("txtEmpFax");

    //                    DataTable dt1 = objHospitalEmpanelment.GetMasterTypeDate(ViewState["PayerCode"].ToString(), "H", "HDG");
    //                    if (dt1.Rows.Count > 0)
    //                    {
    //                        box1.DataSource = dt1;
    //                        box1.DataTextField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
    //                        box1.DataValueField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
    //                        box1.DataBind();
    //                    }
    //                    if (box1.Items.FindByValue(dt.Rows[i]["Column1"].ToString()) != null)
    //                    {
    //                        box1.ClearSelection();
    //                        box1.Items.FindByValue(dt.Rows[i]["Column1"].ToString()).Selected = true;
    //                    }

    //                    box2.Text = dt.Rows[i]["Column2"].ToString();
    //                    box3.Text = dt.Rows[i]["Column3"].ToString();
    //                    box4.Text = dt.Rows[i]["Column4"].ToString();
    //                    box5.Text = dt.Rows[i]["Column5"].ToString();
    //                    GV_Employee.Rows[rowIndex].Cells[0].Text = (rowIndex + 1).ToString();
    //                    rowIndex++;
    //                }
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
    //        appErr.Err_Log_Write("Stage1-SetPreviousData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
    //    }
    //}

    private void SetPreviousData()
    {
        try
        {
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable"];

                for (int rowIndex = 0; rowIndex < GV_Employee.Rows.Count; rowIndex++)
                {
                    // Calculate correct index in DataTable
                    int actualIndex = (GV_Employee.PageIndex * GV_Employee.PageSize) + rowIndex;
                    if (actualIndex >= dt.Rows.Count)
                        continue;

                    DropDownList box1 = (DropDownList)GV_Employee.Rows[rowIndex].FindControl("ddlEmpDesignation");
                    TextBox box2 = (TextBox)GV_Employee.Rows[rowIndex].FindControl("txtEmpDept");
                    TextBox box3 = (TextBox)GV_Employee.Rows[rowIndex].FindControl("txtEmpName");
                    TextBox box4 = (TextBox)GV_Employee.Rows[rowIndex].FindControl("txtEmpMobile");
                    TextBox box5 = (TextBox)GV_Employee.Rows[rowIndex].FindControl("txtEmpEmail");

                    // Optional: if you don't use fax, you can remove this
                    TextBox box6 = GV_Employee.Rows[rowIndex].Cells.Count > 5
                                   ? (TextBox)GV_Employee.Rows[rowIndex].FindControl("txtEmpFax")
                                   : null;

                    // Bind designation dropdown
                    DataTable dt1 = objHospitalEmpanelment.GetMasterTypeDate(ViewState["PayerCode"].ToString(), "H", "HDG");
                    if (dt1.Rows.Count > 0)
                    {
                        box1.DataSource = dt1;
                        box1.DataTextField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
                        box1.DataValueField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
                        box1.DataBind();
                    }

                    if (box1.Items.FindByValue(dt.Rows[actualIndex]["Column1"].ToString()) != null)
                    {
                        box1.ClearSelection();
                        box1.Items.FindByValue(dt.Rows[actualIndex]["Column1"].ToString()).Selected = true;
                    }

                    box2.Text = dt.Rows[actualIndex]["Column2"].ToString();
                    box3.Text = dt.Rows[actualIndex]["Column3"].ToString();
                    box4.Text = dt.Rows[actualIndex]["Column4"].ToString();
                    box5.Text = dt.Rows[actualIndex]["Column5"].ToString();
                    if (box6 != null && dt.Columns.Contains("Column6"))
                        box6.Text = dt.Rows[actualIndex]["Column6"].ToString();

                    GV_Employee.Rows[rowIndex].Cells[0].Text = (actualIndex + 1).ToString();
                }
            }
        }
        catch (Exception ex)
        {
            //Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage1-SetPreviousData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }


    protected void btnAddRow_Click(object sender, EventArgs e)
    {
        try
        {
            AddNewRowToGrid();
        }
        catch (Exception ex)
        {
            //Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage1-btnAddRow_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }


    protected void GV_Employee_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            userRole = Session["userRole"] != null ? Session["userRole"].ToString() : string.Empty;

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                TextBox TotMobile = (TextBox)e.Row.FindControl("txtEmpMobile");
                if (TotMobile != null)
                {
                    TotMobile.Attributes.Add("onkeypress", "javascript:return HandleNumberInput(event, this, 10);");
                    TotMobile.Attributes.Add("onpaste", "javascript:return HandleNumberInput(event, this, 10);");
                }
                if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
                {
                    DropDownList ddlDesignation = (DropDownList)e.Row.FindControl("ddlEmpDesignation");
                    if (ddlDesignation != null)
                    {
                        ddlDesignation.Enabled = false;
                    }

                    TextBox txtDept = (TextBox)e.Row.FindControl("txtEmpDept");
                    if (txtDept != null)
                    {
                        txtDept.Enabled = false;
                    }

                    TextBox txtName = (TextBox)e.Row.FindControl("txtEmpName");
                    if (txtName != null)
                    {
                        txtName.Enabled = false;
                    }

                    TextBox txtMobile = (TextBox)e.Row.FindControl("txtEmpMobile");
                    if (txtMobile != null)
                    {
                        txtMobile.Enabled = false;
                    }

                    TextBox txtEmail = (TextBox)e.Row.FindControl("txtEmpEmail");
                    if (txtEmail != null)
                    {
                        txtEmail.Enabled = false;
                    }
                    if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
                    {
                        foreach (Control control in e.Row.Controls)
                        {
                            DataControlFieldCell cell = control as DataControlFieldCell;
                            if (cell != null)
                            {
                                foreach (Control innerControl in cell.Controls)
                                {
                                    LinkButton btn = innerControl as LinkButton;
                                    if (btn != null && btn.CommandName == "Delete")
                                    {
                                        btn.Visible = false;
                                    }
                                }
                            }
                        }
                    }

                }

                if (userRole.ToUpper() != "HOSPITAL EMPANELMENT OFFICER")
                {
                    if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
                    {
                        foreach (Control control in e.Row.Controls)
                        {
                            DataControlFieldCell cell = control as DataControlFieldCell;
                            if (cell != null)
                            {
                                foreach (Control innerControl in cell.Controls)
                                {
                                    LinkButton btn = innerControl as LinkButton;
                                    if (btn != null && btn.CommandName == "Delete")
                                    {
                                        btn.Visible = false;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            if (e.Row.RowType == DataControlRowType.Footer)
            {
                if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
                {
                    Button btnAdd = (Button)e.Row.FindControl("btnAddRow");
                    if (btnAdd != null)
                    {
                        btnAdd.Visible = false;
                    }
                }
                if (userRole.ToUpper() != "HOSPITAL EMPANELMENT OFFICER")
                {
                    Button btnAdd = (Button)e.Row.FindControl("btnAddRow");
                    if (btnAdd != null)
                    {
                        btnAdd.Visible = false;
                    }
                }

            }
        }
        catch (HttpException ex)
        {
            //Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage1-GV_Employee_RowDataBound HttpException -> " + ex.ToString());
        }
        catch (Exception ex)
        {
            //Lbldemographic.Text = "An error occurred while adding a new row. Please inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage1-GV_Employee_RowDataBound Error -> " + ex.ToString());
        }
    }


    //protected void GV_Employee_RowDeleting(object sender, GridViewDeleteEventArgs e)
    //{
    //    try
    //    {

    //        SetRowData();
    //        if (ViewState["CurrentTable"] != null)
    //        {
    //            DataTable dt = (DataTable)ViewState["CurrentTable"];
    //            DataRow drCurrentRow = null;
    //            int rowIndex = Convert.ToInt32(e.RowIndex);
    //            if (dt.Rows.Count > 1)
    //            {
    //                dt.Rows.Remove(dt.Rows[rowIndex]);
    //                drCurrentRow = dt.NewRow();
    //                ViewState["CurrentTable"] = dt;
    //                GV_Employee.DataSource = dt;
    //                GV_Employee.DataBind();

    //                SetPreviousData();
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        Lbldemographic.Text = "An error occurred while deleting a new row. Please inform the IT Team.";
    //        appErr.Err_Log_Write("Stage1-GV_Employee_RowDeleting ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
    //    }
    //}

    //private void SetRowData()
    //{
    //    try
    //    {

    //        int rowIndex = 0;

    //        if (ViewState["CurrentTable"] != null)
    //        {
    //            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
    //            DataRow drCurrentRow = null;
    //            if (dtCurrentTable.Rows.Count > 0)
    //            {
    //                for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
    //                {
    //                    DropDownList box1 = (DropDownList)GV_Employee.Rows[rowIndex].Cells[1].FindControl("ddlEmpDesignation");
    //                    TextBox box2 = (TextBox)GV_Employee.Rows[rowIndex].Cells[2].FindControl("txtEmpDept");
    //                    TextBox box3 = (TextBox)GV_Employee.Rows[rowIndex].Cells[2].FindControl("txtEmpName");
    //                    TextBox box4 = (TextBox)GV_Employee.Rows[rowIndex].Cells[3].FindControl("txtEmpMobile");
    //                    TextBox box5 = (TextBox)GV_Employee.Rows[rowIndex].Cells[4].FindControl("txtEmpEmail");
    //                    TextBox box6 = (TextBox)GV_Employee.Rows[rowIndex].Cells[5].FindControl("txtEmpFax");

    //                    drCurrentRow = dtCurrentTable.NewRow();
    //                    drCurrentRow["RowNumber"] = i + 1;
    //                    dtCurrentTable.Rows[i - 1]["Column1"] = box1.SelectedValue;
    //                    dtCurrentTable.Rows[i - 1]["Column2"] = box2.Text;
    //                    dtCurrentTable.Rows[i - 1]["Column3"] = box3.Text;
    //                    dtCurrentTable.Rows[i - 1]["Column4"] = box4.Text;
    //                    dtCurrentTable.Rows[i - 1]["Column5"] = box5.Text;
    //                    rowIndex++;
    //                }

    //                ViewState["CurrentTable"] = dtCurrentTable;
    //            }
    //        }
    //        else
    //        {
    //            Response.Write("ViewState is null");
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        Lbldemographic.Text = "An error occurred while deleting a new row. Please inform the IT Team.";
    //        appErr.Err_Log_Write("Stage1-SetRowData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
    //    }
    //}

    protected void GV_Employee_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            SetRowData();

            if (ViewState["CurrentTable"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable"];

                int actualIndex = (GV_Employee.PageIndex * GV_Employee.PageSize) + e.RowIndex;

                if (dt.Rows.Count > 1 && actualIndex < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(actualIndex);

                    ViewState["CurrentTable"] = dt;
                    GV_Employee.DataSource = dt;
                    GV_Employee.DataBind();

                    SetPreviousData();
                }
            }
        }
        catch (Exception ex)
        {
            //Lbldemographic.Text = "An error occurred while deleting a new row. Please inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage1-GV_Employee_RowDeleting -> " + ex.ToString());
        }
    }

    private void SetRowData()
    {
        try
        {
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];

                for (int rowIndex = 0; rowIndex < GV_Employee.Rows.Count; rowIndex++)
                {
                    int actualIndex = (GV_Employee.PageIndex * GV_Employee.PageSize) + rowIndex;
                    if (actualIndex >= dtCurrentTable.Rows.Count)
                        continue;

                    DropDownList box1 = (DropDownList)GV_Employee.Rows[rowIndex].FindControl("ddlEmpDesignation");
                    TextBox box2 = (TextBox)GV_Employee.Rows[rowIndex].FindControl("txtEmpDept");
                    TextBox box3 = (TextBox)GV_Employee.Rows[rowIndex].FindControl("txtEmpName");
                    TextBox box4 = (TextBox)GV_Employee.Rows[rowIndex].FindControl("txtEmpMobile");
                    TextBox box5 = (TextBox)GV_Employee.Rows[rowIndex].FindControl("txtEmpEmail");

                    dtCurrentTable.Rows[actualIndex]["Column1"] = box1.SelectedValue;
                    dtCurrentTable.Rows[actualIndex]["Column2"] = box2.Text;
                    dtCurrentTable.Rows[actualIndex]["Column3"] = box3.Text;
                    dtCurrentTable.Rows[actualIndex]["Column4"] = box4.Text;
                    dtCurrentTable.Rows[actualIndex]["Column5"] = box5.Text;
                }

                ViewState["CurrentTable"] = dtCurrentTable;
            }
            else
            {
                Response.Write("ViewState is null");
            }
        }
        catch (Exception ex)
        {
            //Lbldemographic.Text = "An error occurred while setting data before delete. Please inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage1-SetRowData ->  " + ex.ToString());
        }
    }

    public Boolean ValidateDemographicFields()
    {
        string specialCharError = objHospitalEmpanelment.SpecialCharacterErrorMsg();
        //divmessage.Attributes.Remove("class");
        //divmessage.Attributes.Add("class", "alert alert-danger"); //Lbldemographic.Text = "";


        if (TxtEntityname.Text.Trim().Length < 3 || TxtEntityname.Text.Contains("Enter"))
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            //Lbldemographic.Text = "Please Enter Provider Entity Name.";
            ShowMessage_DOM("", "", "Please Enter Provider Entity Name.", "");
            TxtEntityname.Focus();
            return false;
        }
        if (TxtEntityname.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkSpecialChar(TxtEntityname.Text.Trim()))
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage_DOM("", "", specialCharError + " in Hospital/Provider Entity Name.", "");
                //Lbldemographic.Text = specialCharError + " in Hospital/Provider Entity Name.";
                return false;
            }
        }

        if (HidPayerCode.Value.Trim().Length < 3 && HidPayer.Value.Trim().Length < 3)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage_DOM("", "", "Please Enter Provider Entity Name.", "");
            //Lbldemographic.Text = "Please Enter Provider Entity Name.";
            TxtEntityname.Focus();
            return false;
        }
        if (ChklPayerScheme.Items.Count > 0)
        {
            bool isSelected = false;
            foreach (ListItem item in ChklPayerScheme.Items)
            {
                if (item.Selected)
                {
                    isSelected = true;
                }
            }
            if (!isSelected)
            {
                ShowMessage_DOM("", "", "Please Enter Scheme Name !!!", "");
                //Lbldemographic.Text = "Please Enter Scheme Name !!!";
                ChklPayerScheme.Focus();
                return false;
            }
        }
        if (hidpayerscheme.Value.Trim().Length < 3)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage_DOM("", "", "Please Enter Scheme Name.", "");
            //Lbldemographic.Text = "Please Enter Scheme Name.";
            ChklPayerScheme.Focus();
            return false;
        }
        if (DdlHospitaltype.SelectedItem.Text.ToUpper() == "HOSPITAL")
        {
            if (DdlHospitalSpeciality.SelectedIndex < 1)
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage_DOM("", "", "Please Select Hospital Speciality.", "");
                //Lbldemographic.Text = "Please Select Hospital Speciality.";
                return false;
            }

            if (ddlHospSubType.SelectedIndex < 1)
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage_DOM("", "", "Please Select Hospital Type.", "");
                //Lbldemographic.Text = "Please Select Hospital Type.";
                return false;
            }
        }
        if (TxtAddress.Text.Trim().Length < 3)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage_DOM("", "", "Please Enter Address .", "");
            //Lbldemographic.Text = "Please Enter Address .";
            TxtAddress.Focus();
            return false;
        }
        if (TxtAddress.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkSpecialChar(TxtAddress.Text.Trim()))
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage_DOM("", "", specialCharError + " in Address.", "");
                //Lbldemographic.Text = specialCharError + " in Address.";
                return false;
            }
        }

        if (TxtCity.Text.Trim().Length < 3 || TxtCity.Text.Contains("Enter"))
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage_DOM("", "", "Please Enter City/Location .", "");
            //Lbldemographic.Text = "Please Enter City/Location .";
            TxtCity.Focus();
            return false;
        }
        if (TxtCity.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkSpecialChar(TxtCity.Text.Trim()))
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage_DOM("", "", specialCharError + " in City/Location.", "");
                //Lbldemographic.Text = specialCharError + " in City/Location.";
                return false;
            }
        }

        if (ddlDistrict.SelectedIndex == 0)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage_DOM("", "", "Please Select District.", "");
            // Lbldemographic.Text = "Please Select District.";
            return false;
        }

        if (TxtLandmark.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkSpecialChar(TxtLandmark.Text.Trim()))
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage_DOM("", "", specialCharError + " in Landmark.", "");
                //Lbldemographic.Text = specialCharError + " in Landmark.";
                return false;
            }
        }

        if (ddlState.SelectedIndex == 0)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage_DOM("", "", "Please Select State.", "");
            //Lbldemographic.Text = "Please Select State.";
            return false;
        }

        if (Txtcountry.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkSpecialChar(Txtcountry.Text.Trim()))
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage_DOM("", "", specialCharError + " in Country.", "");
                //Lbldemographic.Text = specialCharError + " in Country.";
                return false;
            }
        }

        if (Txtpincode.Text.Trim().Length < 6)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage_DOM("", "", "Please Enter Pincode .", "");
            //Lbldemographic.Text = "Please Enter Pincode .";
            Txtpincode.Focus();
            return false;
        }
        if (Txtpincode.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkNumeric(Txtpincode.Text.Trim()))
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage_DOM("", "", "Pincode should be numeric.", "");
                // Lbldemographic.Text = "Pincode should be numeric.";
                return false;
            }
        }

        if (TxtEntityphone.Text.Trim().Length < 8)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage_DOM("", "", "Please Enter Telephone .", "");
            //Lbldemographic.Text = "Please Enter Telephone .";
            TxtEntityphone.Focus();
            return false;
        }
        if (TxtEntityphone.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkNumeric(TxtEntityphone.Text.Trim()))
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage_DOM("", "", "Telephone should be numeric.", "");
                //Lbldemographic.Text = "Telephone should be numeric.";
                return false;
            }
        }
        if (TxtEntitymobile.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkNumeric(TxtEntitymobile.Text.Trim()))
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage_DOM("", "", "Mobile should be numeric.", "");
                //Lbldemographic.Text = "Mobile should be numeric.";
                return false;
            }
            string mobile = TxtEntitymobile.Text.Trim();
            if (mobile.Length != 10)
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage_DOM("", "", "Please Enter Valid Mobile Number.", "");
                //Lbldemographic.Text = "Please Enter Valid Mobile Number.";
                return false;
            }
        }
        if (TxtEntityemail.Text.Trim().Length < 5)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage_DOM("", "", "Please Enter Email .", "");
            // Lbldemographic.Text = "Please Enter Email .";
            TxtEntityemail.Focus();
            return false;
        }
        if (TxtEntityemail.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.IsEmail(TxtEntityemail.Text.Trim()))
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage_DOM("", "", specialCharError + " in Email.", "");
                //Lbldemographic.Text = specialCharError + " in Email.";
                return false;
            }
        }
        if (TxtAltContactno.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkNumeric(TxtAltContactno.Text.Trim()))
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage_DOM("", "", "Alternate Contact No should be numeric.", "");
                // Lbldemographic.Text = "Alternate Contact No should be numeric.";
                return false;
            }
        }
        if (TxtAltEmail.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.IsEmail(TxtAltEmail.Text.Trim()))
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage_DOM("", "", specialCharError + " in Alternate Email.", "");
                //Lbldemographic.Text = specialCharError + " in Alternate Email.";
                return false;
            }
        }
        if (TxtAltAddress.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkSpecialChar(TxtAltAddress.Text.Trim()))
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage_DOM("", "", specialCharError + " in Alternate Communication Address.", "");
                //Lbldemographic.Text = specialCharError + " in Alternate Communication Address.";
                return false;
            }
        }
        if (TxtWeb.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkSpecialChar(TxtWeb.Text.Trim()))
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage_DOM("", "", specialCharError + " in Web Address.", "");
                //Lbldemographic.Text = specialCharError + " in Web Address.";
                return false;
            }
        }
        bool empOfficerExists = false;

        foreach (GridViewRow row in GV_Employee.Rows)
        {
            DropDownList ddlDesignation = (DropDownList)row.FindControl("ddlEmpDesignation");
            TextBox txtDept = (TextBox)row.FindControl("txtEmpDept");
            TextBox txtName = (TextBox)row.FindControl("txtEmpName");
            TextBox txtPh = (TextBox)row.FindControl("txtEmpMobile");
            TextBox txtEmail = (TextBox)row.FindControl("txtEmpEmail");
            TextBox txtFax = (TextBox)row.FindControl("txtEmpFax");

            string designation = (ddlDesignation != null) ? ddlDesignation.SelectedValue : null;
            if (designation == "Hospital Empanelment Officer")
            {
                empOfficerExists = true;
                if (string.IsNullOrWhiteSpace(txtDept.Text))
                {
                    //divmessage.Attributes.Add("class", "alert alert-danger");
                    ShowMessage_DOM("", "", "Department is required for Hospital Empanelment Officer.", "");
                    //Lbldemographic.Text = "Department is required for Hospital Empanelment Officer.";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    //divmessage.Attributes.Add("class", "alert alert-danger");
                    ShowMessage_DOM("", "", "Name is required for Hospital Empanelment Officer.", "");
                    //Lbldemographic.Text = "Name is required for Hospital Empanelment Officer.";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtPh.Text) || !objHospitalEmpanelment.checkNumeric(txtPh.Text.Trim()))
                {
                    //divmessage.Attributes.Add("class", "alert alert-danger");
                    ShowMessage_DOM("", "", "Valid Mobile number is required for Hospital Empanelment Officer.", "");
                    //Lbldemographic.Text = "Valid Mobile number is required for Hospital Empanelment Officer.";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtEmail.Text) || !objHospitalEmpanelment.IsEmail(txtEmail.Text.Trim()))
                {
                    //divmessage.Attributes.Add("class", "alert alert-danger");
                    ShowMessage_DOM("", "", "Valid Email is required for Hospital Empanelment Officer.", "");
                    //Lbldemographic.Text = "Valid Email is required for Hospital Empanelment Officer.";
                    return false;
                }
                hdnMDEmail.Value = txtEmail.Text.Trim();
                hdnMobileMD.Value = txtPh.Text.Trim();
                hdnMD_CEO.Value = ddlDesignation.SelectedValue;
                hdnMDName.Value = txtName.Text.Trim();
                hdnMDDept.Value = txtDept.Text.Trim();
            }
            if (!string.IsNullOrWhiteSpace(txtName.Text))
            {
                if (ddlDesignation.SelectedIndex == 0)
                {
                    //divmessage.Attributes.Add("class", "alert alert-danger");
                    ShowMessage_DOM("", "", "Please select a Designation.", "");
                    //Lbldemographic.Text = "Please select a Designation.";
                    return false;
                }

                if (!string.IsNullOrWhiteSpace(txtDept.Text) && !objHospitalEmpanelment.checkSpecialChar(txtDept.Text.Trim()))
                {
                    //divmessage.Attributes.Add("class", "alert alert-danger");
                    ShowMessage_DOM("", "", specialCharError + " in Department.", "");
                    //Lbldemographic.Text = specialCharError + " in Department.";
                    return false;
                }

                if (!objHospitalEmpanelment.checkSpecialChar(txtName.Text.Trim()))
                {
                    //divmessage.Attributes.Add("class", "alert alert-danger");
                    ShowMessage_DOM("", "", specialCharError + " in Name.", "");
                    //Lbldemographic.Text = specialCharError + " in Name.";
                    return false;
                }

                if (!string.IsNullOrWhiteSpace(txtPh.Text) && !objHospitalEmpanelment.checkNumeric(txtPh.Text.Trim()))
                {
                    //divmessage.Attributes.Add("class", "alert alert-danger");
                    ShowMessage_DOM("", "", "Mobile should be numeric.", "");
                    //Lbldemographic.Text = "Mobile should be numeric.";
                    return false;
                }

                if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !objHospitalEmpanelment.IsEmail(txtEmail.Text.Trim()))
                {
                    //divmessage.Attributes.Add("class", "alert alert-danger");
                    ShowMessage_DOM("", "", specialCharError + " in Email.", "");
                    //Lbldemographic.Text = specialCharError + " in Email.";
                    return false;
                }
            }
        }
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!empOfficerExists)
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage_DOM("", "", "Hospital Empanelment Officer is mandatory.", "");
                //Lbldemographic.Text = "Hospital Empanelment Officer is mandatory.";
                return false;
            }
        }
        return true;
    }

    private void SendDraftCreationEmailToHospital(string refno)
    {
        try
        {
            string subject = "Empanelment Registration Submitted Successfully.";
            string entityname = TxtEntityname.Text.Trim();
            string hcp_subtype = ddlHospSubType.SelectedItem.Text.Trim();
            string to = TxtEntityemail.Text.Trim();
            string cc = "";
            string reqtime = DateTime.Now.ToString("dd/MM/yyyy hh:mm tt");

            string message = "Dear " + entityname + ",\n\n" +
            "We are pleased to inform you that your request for empanelment registration of the " + hcp_subtype +
            " has been successfully submitted in the MUHCS Health ERP System.\n\n" +
            "Your HCP Reference ID is: " + refno + "\n\n" +
            "Please note that our team will review your submission shortly. You will receive a confirmation and " +
            "further instructions via email once the review process is complete.\n\n" +
            "Thank you for your cooperation.\n\n\n" +

            "Need Help?\n" +
            "For assistance or support, please contact our helpdesk at 0389-2328223.\n" +
            "We’re glad to have you on board!\n" +
            "Warm regards,\n" +
            "MUHCS ERP Support Team\n" +
            "mizoramuat@gmail.com\n" +
            "\n\n" +
            "---------------------------------------------------------------------------------------------------------------------------------------------------------------\n\n" +
            "Welcome...!!\n" +
            "POWERED BY\n\n" +
            "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. " +
            "Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, " +
            "or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. " +
            "The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third party or otherwise.\n\n" +
            "Thank you:";

            new HelperBAL().EmailGenerator(to, cc, subject, message);
        }
        catch (HttpException Ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            //Lbldemographic.Text = "There seems to be Network Exception. Please inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage1-SendDraftCreationEmailToHospital Error -> " + Ex.ToString());
        }
    }


    protected void BtnSaveDemographic_Click(object sender, EventArgs e)
    {
        string[] strValue = new string[2];
        int hid = 0;
        string ReffNo = string.Empty;
        string strHid = string.Empty;
        string strCurrentStatus = string.Empty;
        string entity_type = string.Empty;
        string createdby = string.Empty;

        ReffNo = Convert.ToString(ViewState["REFNO"]);
        strHid = Convert.ToString(ViewState["HID"]);

        try
        {
            if (ValidateDemographicFields())
            {
                if (ReffNo.Length == 0)
                {
                    DataTable dt_isEmpanel = objHospitalEmpanelment.isEmpanelmentExists(TxtEntitymobile.Text, TxtEntityemail.Text); //TxtMobileMD.Text, TxtMDEmail.Text
                    if (dt_isEmpanel.Rows.Count > 0)
                    {
                        if (dt_isEmpanel.Rows[0]["SOURCE"].ToString() == "EXISTS IN HOSPITAL_EMPANELMENT_DATA")
                        {
                            //ShowMessage_DOM("", "", "", "Hospital Empanelment Request Already Exists.Please Contact Empanelment Team.<br /> RefNo is <b>" + dt_isEmpanel.Rows[0]["REFNO"].ToString() + "</b>");
                            ShowMessage_DOM("", "", "", "Hospital Empanelment Request already exists with the same Mobile Number or Email ID. Please Contact Empanelment Team.");
                        }
                        else if (dt_isEmpanel.Rows[0]["SOURCE"].ToString() == "EXISTS IN LOGINDETAILS")
                        {
                            ShowMessage_DOM("", "", "", "The Email ID or Mobile Number you entered is already associated with an Operator login. Please Contact Empanelment Team.");
                        }
                        else
                        {
                            ShowMessage_DOM("", "", "", "Hospital Empanelment Request already exists with the same Mobile Number or Email ID. Please Contact Empanelment Team.");
                        }
                        ////divmessage.Attributes.Add("class", "alert alert-danger");                        
                        //Lbldemographic.Text = "Hospital Empanelment Request Already Exists. RefNo is " + dt_isEmpanel.Rows[0]["REFNO"].ToString() + ".Contact Empanelment Team.";
                        return;
                    }
                }
                if (!string.IsNullOrWhiteSpace(ReffNo) && !string.IsNullOrWhiteSpace(strHid))
                {
                    string cachkey = "EmpanelProviderStatus_" + ReffNo + "_" + strHid;

                    if (Cache[cachkey] == null)
                    {
                        GetCurrentStatus(ReffNo, strHid);
                    }
                    strCurrentStatus = (String)Cache[cachkey];
                    strCurrentStatus = strCurrentStatus.Replace("\\", "").Trim('"');
                }

                HospitalEmpanelmentDataBO_v1 objHospitalEmpanelmentDataBO = new HospitalEmpanelmentDataBO_v1();

                if (int.TryParse(ViewState["HID"].ToString(), out hid))
                {
                }
                objHospitalEmpanelmentDataBO.PAYER_CODE = HidPayerCode.Value.Trim().ToString();
                objHospitalEmpanelmentDataBO.PAYER_SCHEME = hidpayerscheme.Value.Trim().ToString();
                objHospitalEmpanelmentDataBO.PROVIDER_ENTITY_NAME = TxtEntityname.Text.Trim().ToString();
                objHospitalEmpanelmentDataBO.PROVIDER_OWNERSHIP = DdlProvOwnership.SelectedItem.Text.Trim().ToString();


                objHospitalEmpanelmentDataBO.IS_PROVIDER_NEW = false;

                if (DdlHospitaltype.SelectedValue == "0")
                {
                    objHospitalEmpanelmentDataBO.PROVIDER_TYPE = "";
                }
                else
                {
                    objHospitalEmpanelmentDataBO.PROVIDER_TYPE = DdlHospitaltype.SelectedItem.Text.ToString();
                }

                if (DdlHospitalSpeciality.SelectedValue == "0")
                {
                    objHospitalEmpanelmentDataBO.HOSP_SPECIALITY = "";
                }
                else
                {
                    objHospitalEmpanelmentDataBO.HOSP_SPECIALITY = DdlHospitalSpeciality.SelectedItem.Text.ToString();
                }

                if (ddlHospSubType.SelectedValue == "0")
                {
                    objHospitalEmpanelmentDataBO.HOSP_TYPE = "";
                }
                else
                {
                    objHospitalEmpanelmentDataBO.HOSP_TYPE = ddlHospSubType.SelectedItem.Text.ToString();
                }

                objHospitalEmpanelmentDataBO.ADDRESS = TxtAddress.Text;
                objHospitalEmpanelmentDataBO.CITY = TxtCity.Text;

                objHospitalEmpanelmentDataBO.PINCODE = Txtpincode.Text.ToString();
                objHospitalEmpanelmentDataBO.DISTRICT = ddlDistrict.SelectedItem.Text;
                objHospitalEmpanelmentDataBO.LANDMARK = TxtLandmark.Text.Trim().ToString();
                objHospitalEmpanelmentDataBO.STATE = ddlState.SelectedItem.Text;

                objHospitalEmpanelmentDataBO.COUNTRY = Txtcountry.Text.ToString();
                objHospitalEmpanelmentDataBO.TELEPHONE = TxtEntityphone.Text.ToString();
                objHospitalEmpanelmentDataBO.EMAIL = TxtEntityemail.Text.Trim().ToString();
                objHospitalEmpanelmentDataBO.ALTERNATE_CONTACT_NO = TxtAltContactno.Text.Trim().ToString();
                objHospitalEmpanelmentDataBO.ALTERNATE_EMAIL = TxtAltEmail.Text;
                objHospitalEmpanelmentDataBO.ALTERNATE_COM_ADDRESS = TxtAltAddress.Text.ToString();
                objHospitalEmpanelmentDataBO.MD_MOBILE = TxtEntitymobile.Text;
                objHospitalEmpanelmentDataBO.WEB_ADDRESS = TxtWeb.Text.Trim().ToString();
                objHospitalEmpanelmentDataBO.MD_NAME = hdnMDName.Value;
                objHospitalEmpanelmentDataBO.MOBILE = hdnMobileMD.Value;
                objHospitalEmpanelmentDataBO.MD_EMAIL = hdnMDEmail.Value;
                objHospitalEmpanelmentDataBO.MD_DEPARTMENT = hdnMDDept.Value.ToString();
                objHospitalEmpanelmentDataBO.REFNO = Convert.ToString(ViewState["REFNO"]);
                objHospitalEmpanelmentDataBO.HID = hid;
                objHospitalEmpanelmentDataBO.CURRENT_STATUS = strCurrentStatus;

                List<Employee> employeeList = new List<Employee>();

                foreach (GridViewRow row in GV_Employee.Rows)
                {
                    DropDownList txtDesg = ((DropDownList)row.FindControl("ddlEmpDesignation"));
                    TextBox txtDept = ((TextBox)row.FindControl("txtEmpDept"));
                    TextBox txtName = ((TextBox)row.FindControl("txtEmpName"));
                    TextBox txtPh = ((TextBox)row.FindControl("txtEmpMobile"));
                    TextBox txtEmail = ((TextBox)row.FindControl("txtEmpEmail"));
                    TextBox txtFax = ((TextBox)row.FindControl("txtEmpFax"));
                    if (txtName.Text.Length > 3)
                    {
                        Employee employee = new Employee
                        {
                            Designation = txtDesg.Text,
                            Department = txtDept.Text,
                            Name = txtName.Text.Trim(),
                            Mobile = txtPh.Text.Trim(),
                            Email = txtEmail.Text.Trim()
                        };
                        employeeList.Add(employee);
                    }
                }
                string empanelmentcachkey = "EmpanelData_" + ReffNo + "_" + strHid;
                string approverstatus = string.Empty;
                string verifierstatus = string.Empty;
                string validatorstatus = string.Empty;

                if (HttpRuntime.Cache[empanelmentcachkey] != null)
                {
                    dynamic cachedData = HttpRuntime.Cache[empanelmentcachkey];

                    if (cachedData != null)
                    {
                        var columnValues = cachedData.GetType().GetProperty("columnValues").GetValue(cachedData, null);

                        List<Dictionary<string, string>> columnValuesList = columnValues as List<Dictionary<string, string>>;

                        if (columnValuesList != null)
                        {
                            foreach (var rowValues in columnValuesList)
                            {
                                approverstatus = rowValues["APPROVE_STATUS"];
                                verifierstatus = rowValues["VERIFIER_STATUS"];
                                validatorstatus = rowValues["VALIDATOR_STATUS"];
                            }
                        }
                    }

                }
                string userRole = Session["userid"] != null ? Session["userid"].ToString() : string.Empty;

                if (userRole == "")
                {
                    strValue = objHospitalEmpanelment.InsertHospitalEmpanelmentDemographic(objHospitalEmpanelmentDataBO);
                    ViewState["REFNO"] = hidBasicInfo.Value = Convert.ToString(strValue[0].Trim('"'));
                    ViewState["HID"] = Convert.ToString(strValue[1].Trim('"'));

                    DdlHospitaltype.Enabled = false;
                    BtnSaveDemographic.Visible = false;
                    //divmessage.Attributes.Add("class", "alert alert-success");
                    ShowMessage_DOM("Hospital Empanelment Request is  Saved. Ref No is " + Convert.ToString(ViewState["REFNO"]), "", "", "", "window.location.href = '../hConnect/Login.aspx';");
                    //Lbldemographic.Text = "Hospital Empanelment Request is  Saved. Ref No is " + Convert.ToString(ViewState["REFNO"]);
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "window.location.href = '../hConnect/Login.aspx';", true);
                    if (ReffNo == null || ReffNo == "")
                    {
                        if (Request.QueryString["refno"] == null)
                        {
                            try
                            {
                                SendDraftCreationEmailToHospital(Convert.ToString(strValue[0].Trim('"')));
                            }
                            catch (Exception ex)
                            {
                                //divmessage.Attributes.Add("class", "alert alert-danger");
                                ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
                                //Lbldemographic.Text = "There seems to be an Exception. Please inform the IT Team.";
                                appErr.Err_Log_Write("Stage1-SendDraftCreationEmailToHospital Error -> " + ex.ToString());
                            }
                        }
                    }
                }
                else if (!string.IsNullOrWhiteSpace(strCurrentStatus) && strCurrentStatus.Equals("DRAFT", StringComparison.OrdinalIgnoreCase))
                {
                    strValue = objHospitalEmpanelment.InsertHospitalEmpanelmentDemographic(objHospitalEmpanelmentDataBO);
                    ViewState["REFNO"] = hidBasicInfo.Value = Convert.ToString(strValue[0].Trim('"'));
                    ViewState["HID"] = Convert.ToString(strValue[1].Trim('"'));

                    string refNo = ViewState["REFNO"].ToString();
                    int _hid = Convert.ToInt32(strValue[1].Trim('"'));
                    string url = "Stage1.aspx?refno=" + refNo + "&HID=" + _hid;
                    string encryptedUrl = QueryStringModule.Encrypt(url);
                    encryptedUrl = encryptedUrl + "&page=9";

                    if (!string.IsNullOrWhiteSpace(strCurrentStatus))
                    {
                        if (employeeList.Count != 0)
                        {
                            objHospitalEmpanelment.InsertHospitalEmpanelEmployee(employeeList, Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]));
                            DdlHospitaltype.Enabled = false;
                            BtnSaveDemographic.Visible = false;
                            //divmessage.Attributes.Add("class", "alert alert-success");
                            ShowMessage_DOM("Hospital Empanelment Request is  Saved. Ref No is " + Convert.ToString(ViewState["REFNO"]), "", "", "", "window.location.href ='" + encryptedUrl + "';");
                            //Lbldemographic.Text = "Hospital Empanelment Request is  Saved. Ref No is " + Convert.ToString(ViewState["REFNO"]);
                            //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + encryptedUrl + "';</script>");
                            //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=9") + "'; </script>");
                        }
                        //divmessage.Attributes.Add("class", "alert alert-success");
                        ShowMessage_DOM("Hospital Empanelment Request is  Saved. Ref No is " + Convert.ToString(ViewState["REFNO"]), "", "", "", "window.location.href ='" + encryptedUrl + "';");
                        //Lbldemographic.Text = "Hospital Empanelment Request is  Saved. Ref No is " + Convert.ToString(ViewState["REFNO"]);
                        //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=9") + "'; </script>");                   
                        //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + encryptedUrl + "';</script>");
                    }
                }
                else if (string.IsNullOrWhiteSpace(strCurrentStatus))
                {
                    strValue = objHospitalEmpanelment.InsertHospitalEmpanelmentDemographic(objHospitalEmpanelmentDataBO);
                    if (employeeList.Count != 0)
                    {
                        objHospitalEmpanelment.InsertHospitalEmpanelEmployee(employeeList, Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]));
                    }
                    string refNo = strValue[0].Trim('"').ToString();
                    int _hid = Convert.ToInt32(strValue[1].Trim('"'));
                    string url = "Stage1.aspx?refno=" + refNo + "&HID=" + _hid;
                    string encryptedUrl = QueryStringModule.Encrypt(url);
                    encryptedUrl = encryptedUrl + "&page=9";
                    ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + encryptedUrl + "';</script>");

                    //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=9") + "'; </script>");
                }

            }

        }
        catch (HttpException Ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            //Lbldemographic.Text = "There seems to be Network Exception. Please inform the IT Team.";
            appErr.Err_Log_Write("Stage1-BtnSaveDemographic_Click Error -> " + Ex.ToString());
        }
        catch (Exception Ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + Ex.Message);
            //Lbldemographic.Text = "There seems to be an Exception. Please inform the IT Team.";
            appErr.Err_Log_Write("Stage1-BtnSaveDemographic_Click Error -> " + Ex.ToString());
        }
    }


    protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {

            ddlDistrict.Items.Clear();
            if (ddlState.SelectedItem.Text == "TAMILNADU")
            {
                if (ViewState["PayerCode"] != null)
                {
                    FillDistrict();
                }
            }
            else if (ddlState.SelectedItem.Text != "TAMILNADU")
            {
                ddlDistrict.Items.AddRange(objHospitalEmpanelment.GetDistrict(ddlState.SelectedItem.Text));
            }

        }
        catch (HttpException ex)
        {
            // Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage1-ddlState_SelectedIndexChanged HttpException -> " + ex.ToString());
        }
        catch (Exception ex)
        {
            //Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage1-ddlState_SelectedIndexChanged Exception -> " + ex.ToString());
        }
        finally
        {
            if (objHospitalEmpanelment != null) objHospitalEmpanelment = null;
        }

    }
    private void FillDistrict()
    {
        DataTable dt = null;
        try
        {
            DataTable DtResponse_District = new DataTable();
            string strResponse_District = objModel_Common.GetAllDistrict("15", out DtResponse_District);
            if (strResponse_District.ToLower() == "success")
            {
                if (DtResponse_District.Rows.Count > 0)
                {
                    ViewState["BIS_DISTRICT"] = DtResponse_District;
                    ddlDistrict.DataSource = DtResponse_District;
                    ddlDistrict.DataTextField = "DISTRICT_NAME";
                    ddlDistrict.DataValueField = "DISTRICT_CODE";
                    ddlDistrict.DataBind();
                    ddlDistrict.Items.Insert(0, new ListItem("Select", "0"));
                    ddlDistrict.SelectedValue = "0";
                }
            }
        }
        catch (Exception ex)
        {
            //Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage1-FillDistrict ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (objHospitalEmpanelment != null) objHospitalEmpanelment = null;
            if (dt != null) dt.Dispose();
        }
    }
    protected void btnNext_Click(object sender, EventArgs e)
    {
        try
        {
            // ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=9") + "'; </script>");
            ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString() + "&HID=" + ViewState["HID"].ToString()) + "&page=9") + "'; </script>");
        }
        catch (Exception ex)
        {
            //Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage1-btnNext_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    protected void ButtonHome_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string userRole = Session["userRole"] != null ? Session["userRole"].ToString() : string.Empty;
            if (userRole == "Hospital Empanelment Officer")
            {
                Response.Redirect("~/HospEmpanel/HospitalEmpanellmentRequest.aspx");
            }
            else if (userRole == "SVC")
            {
                Response.Redirect("~/HospEmpanel/HEM_ApproverPanel_Dashboard.aspx");
            }
            else if (userRole == "DVC")
            {
                Response.Redirect("~/HospEmpanel/HEM_ValidationPanel_Dashboard.aspx");
            }
            else if (userRole == "SHA HCP Verifier")
            {
                Response.Redirect("~/HospEmpanel/HEM_Registration_Dashboard.aspx");
            }
        }
        catch (Exception ex)
        {
            //Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage1-ButtonHome_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    protected void lnkSwitchRole_Click(object sender, EventArgs e)
    {
        string strUserID = Session["userid"].ToString();
        DataTable DtResponse = new DataTable();
        //string strResponse = objModel_Common.Common_GetUserMenuList(strUserID, out DtResponse);
        //if (strResponse.ToLower() == "success")
        //{
        //    if (DtResponse.Rows.Count > 0)
        //    {
        //        string StrRoles = DtResponse.Rows[0]["USERROLE"].ToString();
        //        if (StrRoles.Length > 0)
        //        {
        //            string[] StrAryRole = StrRoles.Split(',');
        //            Ddl_UserRole.DataSource = StrAryRole;
        //            Ddl_UserRole.DataBind();
        //            Ddl_UserRole.ClearSelection();
        //            Ddl_UserRole.Items.Insert(0, new ListItem("Select", ""));
        //            Ddl_UserRole.SelectedValue = "";
        //        }
        //    }
        //}
        //else
        //{
        //}

        //MPE_ChangeRole.Show();
    }

    protected void lnkLogout_Click(object sender, EventArgs e)
    {
        try
        {
            Session.Abandon();
            Response.Redirect(logoutUrlSession);
        }
        catch (Exception ex)
        {
            // Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage1-lnkLogout_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void ClearForm()
    {
        // TextBoxes
        txtPayerName.Text = string.Empty;
        TxtEntityname.Text = string.Empty;
        TxtAddress.Text = string.Empty;
        Txtcountry.Text = "INDIA";
        Txtpincode.Text = string.Empty;
        TxtCity.Text = string.Empty;
        TxtLandmark.Text = string.Empty;
        TxtEntityemail.Text = string.Empty;
        TxtEntityphone.Text = string.Empty;
        TxtEntitymobile.Text = string.Empty;
        TxtAltContactno.Text = string.Empty;
        TxtAltEmail.Text = string.Empty;
        TxtAltAddress.Text = string.Empty;
        TxtWeb.Text = string.Empty;
        TxtRemarks.Text = string.Empty;
        // DropDownLists
        DdlProvOwnership.ClearSelection();
        DdlHospitaltype.ClearSelection();
        DdlHospitalSpeciality.ClearSelection();
        ddlHospSubType.ClearSelection();
        ddlState.ClearSelection();
        ddlDistrict.ClearSelection();
        // Hidden fields
        HidPayer.Value = string.Empty;
        HidPayerCode.Value = string.Empty;
        HidEtityCheck.Value = string.Empty;
        hdnMD_CEO.Value = string.Empty;
        hdnMDName.Value = string.Empty;
        hdnMDDept.Value = string.Empty;
        hdnMobileMD.Value = string.Empty;
        hdnMDEmail.Value = string.Empty;
        // CheckBoxList
        foreach (ListItem item in ChklPayerScheme.Items)
        {
            item.Selected = false;
        }
        // GridView reset (if needed)
        GV_Employee.DataSource = null;
        GV_Employee.DataBind();
    }

    protected void GV_Employee_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        // AddNewRowToGrid();

        GV_Employee.PageIndex = e.NewPageIndex;

        if (ViewState["CurrentTable"] != null)
        {
            GV_Employee.DataSource = (DataTable)ViewState["CurrentTable"];
            GV_Employee.DataBind();
            SetPreviousData();
        }
    }
    protected void Btn_RoleChange_Click(object sender, EventArgs e)
    {
        if (Ddl_UserRole.SelectedValue != "")
        {
            if (userRole != null)
            {
                Session["userRole"] = Ddl_UserRole.SelectedValue.Trim();
                //Reload Page After Role Change
                ApplicationRoleChange();
            }
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('Please select Role.');", true);
            MPE_ChangeRole.Show();
        }
    }
    protected void btnRedirectPage_Click(object sender, EventArgs e)
    {
        //if (hdnRedirectUrl.Value != string.Empty)
        //{
        //    Session[SessionConstants.ActiveMenuID] = hdnActiveMenunid.Value;
        //    Session[SessionConstants.CLAIM_ID] = 0;
        //    Session[SessionConstants.CLAIM_INBOX_TYPE_ID] = null;
        //    Session[SessionConstants.CLAIM_INBOX_SELECTED_DASHBOARD] = null;
        //    Session[SessionConstants.ClaimPayerId] = null;
        //    Session[SessionConstants.ClaimProviderId] = null;
        //    Session[SessionConstants.MenuDisplayName] = hdnMenuDisplayName.Value;
        //    if (hdnMenuDisplayName.Value.Contains("Pre Discharge"))
        //    {
        //        Session[SessionConstants.CLAIM_INBOX_TYPE_ID] = Enumerations.InboxType.PreSubmitted.ToString();
        //    }
        //    else if (hdnMenuDisplayName.Value.Contains("Claim"))
        //    {
        //        Session[SessionConstants.CLAIM_INBOX_TYPE_ID] = Enumerations.InboxType.Submitted.ToString();
        //    }
        //    else if (hdnMenuDisplayName.Value.Contains("ECV DashBoard"))
        //    {
        //        Session[SessionConstants.CLAIM_INBOX_TYPE_ID] = Enumerations.InboxType.ECV_Submitted.ToString();
        //    }
        //Response.Redirect(hdnRedirectUrl.Value); -- hidden
        //}
    }


    private void ApplicationRoleChange()
    {
        string reDirectURL = string.Empty;
        reDirectURL = objuser.GetUrl(Session["entitytype"].ToString(), Session["userRole"].ToString());
        if (reDirectURL != "")
        {
            string RedirectURL = QueryStringModule.Encrypt(reDirectURL);
            Response.Redirect(RedirectURL);
        }
    }

    protected void Btn_RoleClosePopup_Click(object sender, EventArgs e)
    {

    }
    protected void BtnReset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl);
    }
    protected void lblheader_Click(object sender, EventArgs e)
    {
        RedirectToHomePage();
    }
    protected void RedirectToHomePage()
    {

        try
        {
            string userRole = Session["userRole"] != null ? Session["userRole"].ToString() : string.Empty;
            if (userRole == "Hospital Empanelment Officer")
            {
                Response.Redirect("~/HospEmpanel/HospitalEmpanellmentRequest.aspx");
            }
            else if (userRole == "SVC")
            {
                Response.Redirect("~/HospEmpanel/HEM_ApproverPanel_Dashboard.aspx");
            }
            else if (userRole == "DVC")
            {
                Response.Redirect("~/HospEmpanel/HEM_ValidationPanel_Dashboard.aspx");
            }
            else if (userRole == "SHA HCP Verifier")
            {
                Response.Redirect("~/HospEmpanel/HEM_Registration_Dashboard.aspx");
            }
            else
            {
                Response.Redirect("~/HospEmpanel/Stage1.aspx");
            }
        }
        catch (Exception ex)
        {
            //Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            ShowMessage_DOM("", "", "", "An unexpected error occurred. Please inform the IT team.");
            appErr.Err_Log_Write("Stage1-ButtonHome_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        ////  Response.Redirect("~/CGHS/DraftInbox.aspx");
        //string reDirectURL = "";
        //try
        //{
        //    reDirectURL = objuser.GetUrl(Convert.ToString(Session["entitytype"]), userRole);
        //}
        //catch (Exception ex)
        //{
        //    Response.Write("ERROR: RedirectPageFunction  " + ex.ToString());
        //}
        //reDirectURL = QueryStringModule.Encrypt(reDirectURL);
        //Response.Redirect(reDirectURL, false);
    }
    protected void Img1_Click(object sender, ImageClickEventArgs e)
    {
        RedirectToHomePage();
    }

    protected void hconlogo_Click(object sender, ImageClickEventArgs e)
    {
        RedirectToHomePage();
    }
    //public Label MasterHeaderLabel
    //{
    //    get { return this.lblheader; }
    //}

}