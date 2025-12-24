using RN.CLAIM_MODEL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class HospEmpanel_HEM_Incentive_Scoring_Details : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HEM_Model objHospitalEmpanelment = new HEM_Model();
    Common_Model objCommon = new Common_Model();
    Err_Log appErr = new Err_Log();
    HospitalEmpanelPackageRateListBAL objHospitalEmpanelPackageRateListBAL = null;
    int cachexp = 5;
    string DefaultPayerCode = ConfigurationManager.AppSettings["DefaultPayerCode"].ToString();
    string DefaultPayerSchemeCode = ConfigurationManager.AppSettings["DefaultPayerSchemeCode"].ToString();
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                BindIncentiveCategory();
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

                    }
                    else
                    {
                        Lbldemographic.Text = "Invalid Ref Id.";
                    }
                }
            }
            catch (Exception ex)
            {
                Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
                appErr.Err_Log_Write("HEM_Incentive_Scoring_Details-Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
            appErr.Err_Log_Write("FillHospitalType ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Details-DdlHospitaltype_SelectedIndexChanged HttpException -> " + ex.ToString());
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Details-DdlHospitaltype_SelectedIndexChanged Exception -> " + ex.ToString());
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
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Details-fillMasterTypeData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    public void GetCurrentStatus(String strRefId, string strHid)
    {
        try
        {
            objHospitalEmpanelment.GetCurrentStatus(strRefId, strHid);

        }
        catch (Exception Ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Details-GetCurrentStatus ->  " + Ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    private void GetEmpanelmentData(String strRefId, String strHid)
    {
        try
        {
            string strCurrentStatus = string.Empty;
            string strPayerScheme = string.Empty;
            DataTable dtTable = null;
            DataTable dt = null;
            dtTable = new DataTable();
            dtTable = objHospitalEmpanelment.GetEmpanelmentData(strRefId, strHid);
            if (dtTable.Rows.Count > 0)
            {
                DataRow dr = dtTable.Rows[0];
                ViewState["HID"] = Convert.ToString(strHid);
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

                    if (dr["PROVIDER_OWNERSHIP"].ToString() == "Public")
                    {
                        div_RF.Visible = true;
                    }
                    else
                    {
                        div_RF.Visible = false;
                    }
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
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Details-GetEmpanelmentData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    private void BindIncentiveCategory()
    {
        try
        {
            string strRefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
            DataTable dt = objHospitalEmpanelment.GetIncentiveMaster(strRefno);
            ViewState["IncentiveData"] = dt;

            if (dt != null && dt.Rows.Count > 0)
            {
                ViewState["IncentiveData"] = dt;
                var distinctCategories = dt.DefaultView.ToTable(true, "CATEGORY_NAME");
                IncentiveCategory.DataSource = distinctCategories;
                IncentiveCategory.DataTextField = "CATEGORY_NAME";
                IncentiveCategory.DataValueField = "CATEGORY_NAME";
                IncentiveCategory.DataBind();
                IncentiveCategory.Items.Insert(0, new ListItem("--Select Category--", ""));
            }
            else
            {
                IncentiveCategory.Items.Clear();
                IncentiveCategory.Items.Insert(0, new ListItem("--No Data Found--", ""));
                ViewState["IncentiveData"] = null;
            }
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Details-BindIncentiveCategory ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    protected void IncentiveCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ViewState["IncentiveData"] != null)
            {
                DataTable dt = ViewState["IncentiveData"] as DataTable;
                string selectedCategory = IncentiveCategory.SelectedValue;
                DataView dv = dt.DefaultView;
                dv.RowFilter = "CATEGORY_NAME = '" + selectedCategory.Replace("'", "''") + "'";
                IncentivePercentage.DataSource = dv.ToTable();
                IncentivePercentage.DataTextField = "INCENTIVE_PERCENT";
                IncentivePercentage.DataValueField = "INCENTIVE_PERCENT";
                IncentivePercentage.DataBind();
            }
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Details-IncentiveCategory_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Details-GV_Employee_RowDataBound HttpException -> " + ex.ToString());
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Details-GV_Employee_RowDataBound Exception -> " + ex.ToString());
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
        catch (Exception Ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Details-FillDistrict Exception -> " + Ex.ToString());
        }
        finally
        {
            if (objDistrictBAL != null)
                objDistrictBAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }
    protected void BtnCommand_Click(object sender, CommandEventArgs e)
    {
        try
        {
            string refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
            string selectedValue = IncentivePercentage.SelectedValue.Replace("%", "").Trim();
            decimal incentivePercentage;

            if (!string.IsNullOrEmpty(selectedValue) && decimal.TryParse(selectedValue, out incentivePercentage))
            {

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select a valid Incentive Percentage.');", true);
                return;
            }

            int revolvingFund = 0;
            if (!int.TryParse(txtRF_amt.Text.Trim(), out revolvingFund))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter a valid Revolving Fund amount.');", true);
                return;
            }

            UpdateIncentiveScoring objHospitalEmpanelmentDataBO = new UpdateIncentiveScoring
            {
                Refno = refno,
                Categoryname = IncentiveCategory.SelectedValue,
                IncentivePercentage = incentivePercentage,
                Revovling_Fund = revolvingFund
            };
            string isSuccess = objHospitalEmpanelment.UpdateIncentiveScoring(objHospitalEmpanelmentDataBO);
            isSuccess = isSuccess.Replace("\"", "");

            string message = isSuccess.Equals("success", StringComparison.OrdinalIgnoreCase) ?
                         "Record Updated successfully!" :
                         "Failed to update the record!";
            if (isSuccess.Equals("success", StringComparison.OrdinalIgnoreCase))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                    "alert('Record Updated successfully!'); window.location.href='HEM_Incentive_Scoring_Dashboard.aspx';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Failed to update the record!');", true);
            }
        }
        catch (Exception ex)
        {
            string errorMessage = "An error occurred: " + ex.Message;
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('" + errorMessage + "');", true);
            Lbldemographic.Text = "An error occurred while saving data. Please inform the IT Team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Details-BtnCommand_Click Error -> " + ex.ToString());
        }
    }
}