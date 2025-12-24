using RN.CLAIM_MODEL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class HospEmpanel_HEM_MOU_Details : System.Web.UI.Page
{

    #region Private Method
    HEM_Model objHospitalEmpanelment = new HEM_Model();
    HelperDateUI objHelperDateUI = new HelperDateUI();
    Common_Model objCommon = new Common_Model();
    int cachexp = 5;
    string DefaultPayerCode = ConfigurationManager.AppSettings["DefaultPayerCode"].ToString();
    string DefaultPayerSchemeCode = ConfigurationManager.AppSettings["DefaultPayerSchemeCode"].ToString();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    Err_Log appErr = new Err_Log();

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                if (Request.QueryString["refno"] != null)
                {
                    string refno = Request.QueryString["refno"].ToString().Trim().Replace("+", "%2b");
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
                                string cachekey = "HCPayerHealthScheme_" + payercode;
                                if (Cache[cachekey] == null)
                                {
                                    objHospitalEmpanelment.GetPayerHealthScheme(payercode);
                                }
                                DataTable dt = (DataTable)Cache[cachekey];
                                DataRow[] dr = dt.Select(" SCHEMEID='" + payerSchemecode + "'");
                                string schemename = dr[0]["healthscheme"].ToString();
                                TxtPayerScheme.Text = payerSchemecode;
                                TxtPayerScheme.Text = schemename;
                                TxtPayerScheme.Enabled = false;
                                hidpayerscheme.Value = payerSchemecode;
                            }
                        }
                    }
                }
                if (Request.QueryString["refno"] != null)
                {
                    DdlHospitaltype.Enabled = false;
                    strRefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                    if (objHospitalEmpanelment.CheckBlackList(strRefno) != true)
                    {
                        if (Request.QueryString["HID"] != null)
                        {
                            strHid = QueryStringModule.DecryptParam("HID", Request.QueryString["HID"].ToString());
                        }
                        else
                        {
                            strHid = objHospitalEmpanelment.GetHidwithdraft(strRefno);
                        }
                        ViewState["HID"] = Convert.ToString(strHid);
                        GetEmpanelmentData(strRefno, strHid);
                        Display_MOU_Saved_Records();
                        Grid_MOU_Saved_Details.Visible = true;
                    }
                    else
                    {
                        Lbldemographic.Text = "Invalid Ref Id.";
                    }
                }
            }
            catch (Exception ex)
            {
                Lbldemographic.Text = "An error occurred while loading data.";
                appErr.Err_Log_Write("HEM_MOU_Details-Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
            }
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
            Lbldemographic.Text = "An error occurred while loading the hospital type.";
            appErr.Err_Log_Write("HEM_MOU_Details-FillHospitalType ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_MOU_Details-DdlHospitaltype_SelectedIndexChanged HttpException -> " + ex.ToString());
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_MOU_Details-DdlHospitaltype_SelectedIndexChanged Exception -> " + ex.ToString());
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
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_MOU_Details-fillMasterTypeData Exception -> " + ex.ToString());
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
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_MOU_Details-GetCurrentStatus ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void GetEmpanelmentData(String strRefId, String strHid)
    {
        string strCurrentStatus = string.Empty;
        string strPayerScheme = string.Empty;

        DataTable dtTable = null;
        DataTable dt = null;
        dtTable = new DataTable();
        try
        {
            dtTable = objHospitalEmpanelment.GetEmpanelmentData(strRefId, strHid);
            if (dtTable.Rows.Count > 0)
            {
                DataRow dr = dtTable.Rows[0];
                ViewState["HID"] = Convert.ToString(strHid);
                ViewState["REFNO"] = strRefId;
                ViewState["PayerCode"] = Convert.ToString(dr["PAYER_CODE"].ToString());
                FillHospitalType();
                string pro_type = dr["PROVIDER_TYPE"].ToString().Trim();
                fillMasterTypeData(Convert.ToString(dr["PAYER_CODE"].ToString()), pro_type, "HT");
                txtPayerName.Text = dr["ENTITYNAME"].ToString();
                txtPayerName.Enabled = false;
                HidPayerCode.Value = dr["PAYER_CODE"].ToString();
                TxtPayerScheme.Text = dr["HEALTHSCHEME"].ToString();
                strPayerScheme = dr["HEALTHSCHEME"].ToString();
                hidpayerscheme.Value = dr["SCHEMEID"].ToString();
                if (strPayerScheme.Length > 2)
                {
                    TxtPayerScheme.Text = dr["HEALTHSCHEME"].ToString();
                    hidpayerscheme.Value = dr["SCHEMEID"].ToString();
                    TxtPayerScheme.Enabled = false;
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
                }
                else
                {
                    ddlHospSubType.ClearSelection();
                    ddlHospSubType.Items.FindByValue("0").Selected = true;
                }
                TxtAddress.Text = dr["ADDRESS"].ToString();
                TxtCity.Text = dr["CITY"].ToString();
                Txtpincode.Text = dr["PINCODE"].ToString();
                FillDistrict();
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
                TxtEntityfax.Text = dr["FAX"].ToString();
                TxtEntityemail.Text = dr["EMAIL"].ToString();
                TxtAltContactno.Text = dr["ALTERNATE_CONTACT_NO"].ToString();

                TxtAltEmail.Text = dr["ALTERNATE_EMAIL"].ToString();
                TxtAltAddress.Text = dr["ALTERNATE_COM_ADDRESS"].ToString();
                TxtWeb.Text = dr["WEB_ADDRESS"].ToString();
                if (dr["REGISTRATION_NO"].ToString().Length > 2)
                {
                    ViewState["HospReg"] = dr["REGISTRATION_NO"].ToString();
                }
            }
            dt = objHospitalEmpanelment.GetProviderCode(strRefId, strHid);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                ViewState["PAYER_CODE"] = dr["PAYER_CODE"].ToString();
                ViewState["PROVIDER_CODE"] = dr["PROVIDER_CODE"].ToString();
            }
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_MOU_Details-GetEmpanelmentData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
     }

    protected void GV_Employee_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                TextBox TotMobile = (TextBox)e.Row.FindControl("txtEmpMobile");

                TotMobile.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                TotMobile.Attributes.Add("OnPaste", "javascript:return false;");
            }
        }
        catch (HttpException ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_MOU_Details-GV_Employee_RowDataBound HttpException -> " + ex.ToString());
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An error occurred while adding a new row. Please inform the IT Team.";
            appErr.Err_Log_Write("HEM_MOU_Details-GV_Employee_RowDataBound Error -> " + ex.ToString());
        }
    }

    protected void GV_Employee_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable"];
                DataRow drCurrentRow = null;
                int rowIndex = Convert.ToInt32(e.RowIndex);
                if (dt.Rows.Count > 1)
                {
                    dt.Rows.Remove(dt.Rows[rowIndex]);
                    drCurrentRow = dt.NewRow();
                    ViewState["CurrentTable"] = dt;
                }
            }
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An error occurred while deleting a new row. Please inform the IT Team.";
            appErr.Err_Log_Write("HEM_MOU_Details-GV_Employee_RowDeleting ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }

    }

    private void FillDistrict()
    {
        DataTable dt = null;
        HEM_Model objDistrictBAL = null;
        try
        {
            DataTable DtResponse_District = new DataTable();
            string strResponse_District = objCommon.GetAllDistrict("15", out DtResponse_District);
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
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_MOU_Details-FillDistrict ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (objDistrictBAL != null)
                objDistrictBAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }

    protected void MOU_Update_Click(object sender, EventArgs e)
    {
        try
        {
            string SaveLocationDir = "";
            string FileExt = "";
            if (ValidateMOUInfo()) 
            {
                
                string refno = ViewState["REFNO"].ToString();
                int Hid = Convert.ToInt32(ViewState["HID"]);
                string payer_code = Convert.ToString(ViewState["PAYER_CODE"]);
                string provider_code = Convert.ToString(ViewState["PROVIDER_CODE"]);
                string start_date = string.Empty;
                string end_date = string.Empty;


                if (TxtstartDate.Text.Trim().Length == 0)
                {
                    start_date = "";
                }
                else
                {
                    start_date = objHelperDateUI.IndiaToUS(TxtstartDate.Text).ToString();
                }
                if (TxtendDate.Text.Trim().Length == 0)
                {
                    end_date = "";
                }
                else
                {
                    end_date = objHelperDateUI.IndiaToUS(TxtendDate.Text).ToString();
                }

                UpdateMOUDetails objMou = new UpdateMOUDetails
                {
                    Refno = refno,
                    Hid = Hid,
                    Mou_Start_Date = start_date,
                    Mou_End_Date = end_date,
                    Mou_Remarks = txtMOURemarks.Text,
                    Mou_PayerCode = payer_code,
                    Mou_ProviderCode = provider_code
                };

                if (FileuploadMou.HasFile)
                {
                    SaveLocationDir = ConfigurationManager.AppSettings["MOUDoc"];
                    if ((FileuploadMou.PostedFile != null) && (FileuploadMou.PostedFile.ContentLength > 0))
                    {
                        FileExt = Path.GetExtension(FileuploadMou.PostedFile.FileName);
                        string fileName = Path.GetFileNameWithoutExtension(FileuploadMou.FileName);
                        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                        string sanitizedFileName = "MOU_Certificate"+ timestamp + fileName;
                        SaveLocationDir = Path.Combine(SaveLocationDir, sanitizedFileName);
                        string directoryPath = Path.GetDirectoryName(SaveLocationDir);
                        if (!Directory.Exists(directoryPath))
                        {
                            Directory.CreateDirectory(directoryPath);
                        }
                        FileuploadMou.SaveAs(SaveLocationDir);
                        objMou.Mou_Certificate_File = sanitizedFileName;
                    }
                    else
                    {
                        objMou.Mou_Certificate_File = "";
                    }
                }
                string isSuccess = objHospitalEmpanelment.UpdateMOUDetails(objMou);
                isSuccess = isSuccess.Replace("\"", "");

                string message = isSuccess.Equals("success", StringComparison.OrdinalIgnoreCase) ? "Record Updated successfully!" : "Failed to update the record!";
                if (isSuccess.Equals("success", StringComparison.OrdinalIgnoreCase))
                {
                    Display_MOU_Saved_Records();
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Record Updated successfully!'); window.location.href='HEM_MOU_Dashboard.aspx';", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Failed to update the record!');", true);
                }
            }
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_MOU_Details-FillDistrict ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
            string errorMessage = "An error occurred: " + ex.Message;
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('" + errorMessage + "');", true);
        }
    }

    public Boolean ValidateMOUInfo()
    {
        if (TxtstartDate.Text == null || TxtstartDate.Text.Trim().Length < 2)
        {
            divmessage.Attributes.Add("class", "alert alert-danger");
            LBLmsg.Text = "Please Select MOU Start Date.";
            return false;
        }
       
        if (TxtendDate.Text == null || TxtendDate.Text.Trim().Length < 2)
        {
            divmessage.Attributes.Add("class", "alert alert-danger");
            LBLmsg.Text = "Please Select MOU End Date.";
            return false;
        }
        return true;
    }
    protected void MOUSaved_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    string userRole = Session["userRole"] != null ? Session["userRole"].ToString() : string.Empty;
                   // string status = e.Row.Cells[7].Text.Trim();

                    HyperLink hypreffno = (HyperLink)e.Row.Cells[1].Controls[0];
                    string rrefno = hypreffno.Text.Trim();

                    if (userRole == "SVC")
                    {
                        string url = "../HospEmpanel/HEM_MOU_Details.aspx?refno=" + rrefno;
                        hypreffno.NavigateUrl = QueryStringModule.Encrypt(url);
                    }
                }
            }
        }
        catch (ThreadAbortException ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_MOU_Details-dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (HttpException ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_MOU_Details-dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_MOU_Details-dgrdsearch_RowDataBound -> " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    protected void MOUSaved_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            ViewState["PageIndex"] = e.NewPageIndex;
            Grid_MOU_Saved_Details.PageIndex = e.NewPageIndex;
        }
        catch (ThreadAbortException ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_MOU_Details-MOUSaved_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (HttpException ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_MOU_Details-MOUSaved_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_MOU_Details-MOUSaved_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    protected void MOUSaved_PageIndexChanged(object sender, EventArgs e)
    {

    }
    private void Display_MOU_Saved_Records()
    {
        DataTable globalDataTable = null;
        try
        {
            string payer_code = Convert.ToString(ViewState["PAYER_CODE"]);
            string hosp_code = Convert.ToString(ViewState["PROVIDER_CODE"]);
            
            if (!string.IsNullOrEmpty(payer_code) && !string.IsNullOrEmpty(hosp_code))
            {
                globalDataTable = objHospitalEmpanelment.GetMOUSavedRecords(payer_code, hosp_code);
                if (globalDataTable != null && globalDataTable.Rows.Count > 0)
                {
                    Grid_MOU_Saved_Details.DataSource = globalDataTable;
                    Grid_MOU_Saved_Details.DataBind();
                    Grid_MOU_Saved_Details.Visible = true;
                }
                
            }
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_MOU_Details-Display_MOU_Saved_Records ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        finally
        {
            if (globalDataTable != null)
            {
                globalDataTable.Dispose();
            }
        }
    }

    protected void BtnMOUUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            string payer_code = Convert.ToString(ViewState["PAYER_CODE"]);
            string provider_code = Convert.ToString(ViewState["PROVIDER_CODE"]);
            DataTable dt_mou_details = objHospitalEmpanelment.GetMOUSavedRecords(payer_code, provider_code);
            if (dt_mou_details != null && dt_mou_details.Rows.Count > 0)
            {
                DataRow row = dt_mou_details.Rows[0];
                if (row["MOU_SDATE"].ToString().Length > 2)
                {
                    string startdate = row["MOU_SDATE"].ToString();
                    DateTime strstartDate;

                    if (DateTime.TryParseExact(startdate, "yyyy-MM-dd HH:mm:ss",
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out strstartDate))
                    {
                        TxtstartDate.Text = objHelperDateUI.USToindia(strstartDate);
                    }
                    else
                    {
                        TxtstartDate.Text = "Invalid date format";
                    }
                }
                if (row["MOU_ENDDATE"].ToString().Length > 2)
                {
                    string enddate = row["MOU_ENDDATE"].ToString();
                    DateTime strendDate;

                    if (DateTime.TryParseExact(enddate, "yyyy-MM-dd HH:mm:ss",
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out strendDate))
                    {
                        TxtendDate.Text = objHelperDateUI.USToindia(strendDate);
                    }
                    else
                    {
                        TxtendDate.Text = "Invalid date format";
                    }
                }
                LnkFileMou.Text = row["MOUFILE"] != DBNull.Value ? row["MOUFILE"].ToString() : string.Empty;
                txtMOURemarks.Text = row["MOUREMARKS"] != DBNull.Value ? row["MOUREMARKS"].ToString() : string.Empty;
            }
        }
        catch (Exception ex)
        {
            string errorMessage = "An error occurred: " + ex.Message;
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('" + errorMessage + "');", true);
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_MOU_Details-BtnMOUUpdate_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
    }
    protected void BtnMOUDelete_Click(object sender, EventArgs e)
    {
        try
        {
            string payer_code = Convert.ToString(ViewState["PAYER_CODE"]);
            string provider_code = Convert.ToString(ViewState["PROVIDER_CODE"]);
            string refno = ViewState["REFNO"].ToString();
            string Hid = ViewState["HID"].ToString();
            UpdateMOUDetails objMou = new UpdateMOUDetails
            {
                Refno = refno,
                Hid = Convert.ToInt32(Hid),
                Mou_PayerCode = payer_code,
                Mou_ProviderCode = provider_code
            };
            string return_status = objHospitalEmpanelment.DeleteMOUDetails(objMou);
            if (return_status != null)
            {
                if (return_status.Equals("success", StringComparison.OrdinalIgnoreCase))
                {
                    Display_MOU_Saved_Records();
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Record Deleted successfully!'); window.location.href='HEM_MOU_Dashboard.aspx';", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Failed to Delete the record!');", true);
                }
            }
        }
        catch (Exception ex)
        {
            string errorMessage = "An error occurred: " + ex.Message;
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('" + errorMessage + "');", true);
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_MOU_Details-BtnMOUDelete_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
    }

}