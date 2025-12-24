using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using RN.CLAIM_MODEL;

public partial class HospEmpanel_HEM_RegistrationDetails : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HEM_Model objHospitalEmpanelment = new HEM_Model();
    Err_Log appErr = new Err_Log();
    HospitalEmpanelPackageRateListBAL objHospitalEmpanelPackageRateListBAL = null;
    int cachexp = 5;
    string DefaultPayerCode = ConfigurationManager.AppSettings["DefaultPayerCode"].ToString();
    string DefaultPayerSchemeCode = ConfigurationManager.AppSettings["DefaultPayerSchemeCode"].ToString();
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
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
                                    //objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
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

                    SetInitialRow();
                }

                if (Request.QueryString["refno"] != null)
                {
                    DdlHospitaltype.Enabled = false;
                    strRefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString()); //Request.QueryString["refno"].ToString();
                    if (objHospitalEmpanelment.CheckBlackList(strRefno) != true)
                    {
                        //ViewState["REFNO"] = hidBasicInfo.Value = strRefno;
                        if (Request.QueryString["HID"] != null)
                        {
                            strHid = QueryStringModule.DecryptParam("HID", Request.QueryString["HID"].ToString()); //Request.QueryString["HID"].ToString();
                        }
                        else
                        {
                            //objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
                            strHid = objHospitalEmpanelment.GetHidwithdraft(strRefno);
                        }
                        ViewState["HID"] = Convert.ToString(strHid);
                        GetEmpanelmentData(strRefno, strHid);

                    }
                    else
                    {
                        ///divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "Invalid Ref Id.";
                    }
                }

            }
        }
        catch(Exception ex)
        {
            Lbldemographic.Text = "An error occurred while loading the page.";
            appErr.Err_Log_Write("HEM_RegistrationDetails-Page_Load Error -> " + ex.ToString());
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
            appErr.Err_Log_Write("HEM_RegistrationDetails-FillHospitalType Error -> " + ex.ToString());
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
            Lbldemographic.Text = "There seems to be an HTTP error. Please inform the IT team. Details: ";
            appErr.Err_Log_Write("HEM_RegistrationDetails-DdlHospitaltype_SelectedIndexChanged HttpException -> " + ex.ToString());
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team. Details: ";
            appErr.Err_Log_Write("HEM_RegistrationDetails-DdlHospitaltype_SelectedIndexChanged Exception -> " + ex.ToString());
        }
        finally
        {
            objHospitalEmpanelment = null;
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
            //objHelperBAL = new HelperBAL();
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
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team. Details: ";
            appErr.Err_Log_Write("HEM_RegistrationDetails-fillMasterTypeData Exception -> " + ex.ToString());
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
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team. Details: ";
            appErr.Err_Log_Write("HEM_RegistrationDetails-GetCurrentStatus Exception -> " + ex.ToString());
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
                string districtValue = dr["DISTRICT"].ToString().Trim();
                if (ddlDistrict.Items.Count == 0)
                {
                    ddlDistrict.Items.Add(new ListItem(districtValue, districtValue));
                    ddlDistrict.SelectedIndex = 0;
                }
                else
                {
                    ListItem matchedItem = ddlDistrict.Items.FindByText(districtValue);
                    if (matchedItem != null)
                    {
                        ddlDistrict.ClearSelection();
                        matchedItem.Selected = true;
                    }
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
                string userRole = Session["userRole"] != null ? Session["userRole"].ToString() : "";
                TxtRemarks.Text = dr["VERIFIER_REMARKS"].ToString();
                bool isApproved = dr["IsRegistrationApproved"] != DBNull.Value && Convert.ToBoolean(dr["IsRegistrationApproved"]);
                bool isRejected = dr["IsRegistrationRejected"] != DBNull.Value && Convert.ToBoolean(dr["IsRegistrationRejected"]);
                if (userRole != "")
                {
                    if (userRole == "SHA HCP Verifier")
                    {
                        if (isApproved || isRejected)
                        {
                            TxtRemarks.Enabled = false;
                            BtnApprove.Visible = false;
                            BtnReject.Visible = false;
                        }
                        else
                        {
                            TxtRemarks.Enabled = true;
                            BtnApprove.Visible = true;
                            BtnReject.Visible = true;
                        }
                    }
                    else
                    {
                        TxtRemarks.Visible = true;
                        BtnApprove.Visible = false;
                        BtnReject.Visible = false;
                    }
                }
                else
                {
                    TxtRemarks.Visible = true;
                    BtnApprove.Visible = false;
                    BtnReject.Visible = false;
                    TxtRemarks.Enabled = false;
                }
            }
            dt = new DataTable();
            dt = objHospitalEmpanelment.GetEmpanelmentData_Employee(strRefId, strHid);
            if (dt.Rows.Count > 0)
            {
                ViewState["CurrentTable"] = dt;
                GV_Employee.DataSource = dt;
                GV_Employee.DataBind();
                GV_Employee.Visible = false;
                SetPreviousData();
            }
            else
            {
                SetInitialRow();
            }
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team. Details: ";
            appErr.Err_Log_Write("HEM_RegistrationDetails-GetEmpanelmentData Exception -> " + ex.ToString());
        }
    }


    private void SetInitialRow()
    {
        try
        {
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
            GV_Employee.Visible = false;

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
            Lbldemographic.Text = "An unexpected error occurred. Please inform the IT team. Details: ";
            appErr.Err_Log_Write("HEM_RegistrationDetails-SetInitialRow Exception -> " + ex.ToString());
        }
    }

    private void AddNewRowToGrid()
    {
        try
        {
            int rowIndex = 0;
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                    {
                        // Extract the TextBox and DropDownList values 
                        DropDownList box1 = (DropDownList)GV_Employee.Rows[rowIndex].Cells[1].FindControl("ddlEmpDesignation");
                        TextBox box2 = (TextBox)GV_Employee.Rows[rowIndex].Cells[2].FindControl("txtEmpDept");
                        TextBox box3 = (TextBox)GV_Employee.Rows[rowIndex].Cells[2].FindControl("txtEmpName");
                        TextBox box4 = (TextBox)GV_Employee.Rows[rowIndex].Cells[3].FindControl("txtEmpMobile");
                        TextBox box5 = (TextBox)GV_Employee.Rows[rowIndex].Cells[4].FindControl("txtEmpEmail");
                        TextBox box6 = (TextBox)GV_Employee.Rows[rowIndex].Cells[5].FindControl("txtEmpFax");
                        drCurrentRow = dtCurrentTable.NewRow();
                        drCurrentRow["RowNumber"] = i + 1;
                        dtCurrentTable.Rows[i - 1]["Column1"] = box1.SelectedValue;
                        dtCurrentTable.Rows[i - 1]["Column2"] = box2.Text;
                        dtCurrentTable.Rows[i - 1]["Column3"] = box3.Text;
                        dtCurrentTable.Rows[i - 1]["Column4"] = box4.Text;
                        dtCurrentTable.Rows[i - 1]["Column5"] = box5.Text;
                        dtCurrentTable.Rows[i - 1]["Column6"] = box6.Text;
                        rowIndex++;
                    }
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable"] = dtCurrentTable;
                    GV_Employee.DataSource = dtCurrentTable;
                    GV_Employee.DataBind();
                    GV_Employee.Visible = false;
                }
            }
            else
            {
                Response.Write("ViewState is null");
            }
            SetPreviousData();
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An error occurred while adding a new row. Please inform the IT Team.";
            appErr.Err_Log_Write("HEM_RegistrationDetails-AddNewRowToGrid Error -> " + ex.ToString());
        }
    }

    private void SetPreviousData()
    {
        try
        {
            int rowIndex = 0;
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DropDownList box1 = (DropDownList)GV_Employee.Rows[rowIndex].Cells[1].FindControl("ddlEmpDesignation");
                        TextBox box2 = (TextBox)GV_Employee.Rows[rowIndex].Cells[2].FindControl("txtEmpDept");
                        TextBox box3 = (TextBox)GV_Employee.Rows[rowIndex].Cells[2].FindControl("txtEmpName");
                        TextBox box4 = (TextBox)GV_Employee.Rows[rowIndex].Cells[3].FindControl("txtEmpMobile");
                        TextBox box5 = (TextBox)GV_Employee.Rows[rowIndex].Cells[4].FindControl("txtEmpEmail");
                        TextBox box6 = (TextBox)GV_Employee.Rows[rowIndex].Cells[5].FindControl("txtEmpFax");
                        DataTable dt1 = objHospitalEmpanelment.GetMasterTypeDate(ViewState["PayerCode"].ToString(), "H", "HDG");
                        if (dt1.Rows.Count > 0)
                        {
                            box1.DataSource = dt1;
                            box1.DataTextField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
                            box1.DataValueField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
                            box1.DataBind();
                        }
                        if (box1.Items.FindByValue(dt.Rows[i]["Column1"].ToString()) != null)
                        {
                            box1.ClearSelection();
                            box1.Items.FindByValue(dt.Rows[i]["Column1"].ToString()).Selected = true;
                        }
                        box2.Text = dt.Rows[i]["Column2"].ToString();
                        box3.Text = dt.Rows[i]["Column3"].ToString();
                        box4.Text = dt.Rows[i]["Column4"].ToString();
                        box5.Text = dt.Rows[i]["Column5"].ToString();
                        GV_Employee.Rows[rowIndex].Cells[0].Text = (rowIndex + 1).ToString();
                        rowIndex++;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An error occurred while adding a new row. Please inform the IT Team.";
            appErr.Err_Log_Write("HEM_RegistrationDetails-SetPreviousData Error -> " + ex.ToString());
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
            Lbldemographic.Text = "An error occurred while adding a new row. Please inform the IT Team.";
            appErr.Err_Log_Write("HEM_RegistrationDetails-btnAddRow_Click Error -> " + ex.ToString());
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
            Lbldemographic.Text = "There seems to be an HTTP error. Please inform the IT team. Details: ";
            appErr.Err_Log_Write("HEM_RegistrationDetails-GV_Employee_RowDataBound HttpException -> " + ex.ToString());
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An error occurred while adding a new row. Please inform the IT Team.";
            appErr.Err_Log_Write("HEM_RegistrationDetails-GV_Employee_RowDataBound Error -> " + ex.ToString());
        }
    }
    protected void GV_Employee_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            SetRowData();

            if (ViewState["CurrentTable"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable"];
                DataRow drCurrentRow = null;
                int rowIndex = Convert.ToInt32(e.RowIndex);

                if (dt.Rows.Count > 1)
                {
                    dt.Rows.RemoveAt(rowIndex);
                    drCurrentRow = dt.NewRow();

                    ViewState["CurrentTable"] = dt;
                    GV_Employee.DataSource = dt;
                    GV_Employee.DataBind();
                    GV_Employee.Visible = false;

                    SetPreviousData();
                }
            }
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An error occurred while deleting the row. Please inform the IT Team.";
            appErr.Err_Log_Write("HEM_RegistrationDetails-GV_Employee_RowDeleting Error -> " + ex.ToString());
        }
    }


    private void SetRowData()
    {
        try
        {
            int rowIndex = 0;

            if (ViewState["CurrentTable"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
                DataRow drCurrentRow = null;

                if (dtCurrentTable.Rows.Count > 0)
                {
                    for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                    {
                        DropDownList box1 = (DropDownList)GV_Employee.Rows[rowIndex].Cells[1].FindControl("ddlEmpDesignation");
                        TextBox box2 = (TextBox)GV_Employee.Rows[rowIndex].Cells[2].FindControl("txtEmpDept");
                        TextBox box3 = (TextBox)GV_Employee.Rows[rowIndex].Cells[2].FindControl("txtEmpName");
                        TextBox box4 = (TextBox)GV_Employee.Rows[rowIndex].Cells[3].FindControl("txtEmpMobile");
                        TextBox box5 = (TextBox)GV_Employee.Rows[rowIndex].Cells[4].FindControl("txtEmpEmail");
                        TextBox box6 = (TextBox)GV_Employee.Rows[rowIndex].Cells[5].FindControl("txtEmpFax");

                        drCurrentRow = dtCurrentTable.NewRow();
                        drCurrentRow["RowNumber"] = i + 1;

                        dtCurrentTable.Rows[i - 1]["Column1"] = box1.SelectedValue;
                        dtCurrentTable.Rows[i - 1]["Column2"] = box2.Text;
                        dtCurrentTable.Rows[i - 1]["Column3"] = box3.Text;
                        dtCurrentTable.Rows[i - 1]["Column4"] = box4.Text;
                        dtCurrentTable.Rows[i - 1]["Column5"] = box5.Text;
                        dtCurrentTable.Rows[i - 1]["Column6"] = box6.Text;

                        rowIndex++;
                    }

                    ViewState["CurrentTable"] = dtCurrentTable;
                }
            }
            else
            {
                Response.Write("ViewState is null");
            }
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An error occurred while saving data. Please inform the IT Team.";
            appErr.Err_Log_Write("HEM_RegistrationDetails-SetRowData Error -> " + ex.ToString());
        }
    }


    public Boolean ValidateDemographicFields()
    {
        string specialCharError = objHospitalEmpanelment.SpecialCharacterErrorMsg();

        if (TxtEntityname.Text.Trim().Length < 3 || TxtEntityname.Text.Contains("Enter"))
        {
            TxtEntityname.Focus();
            return false;
        }
        if (TxtEntityname.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkSpecialChar(TxtEntityname.Text.Trim()))
            {
                return false;
            }
        }

        if (HidPayerCode.Value.Trim().Length < 3 && HidPayer.Value.Trim().Length < 3)
        {
            TxtEntityname.Focus();
            return false;
        }

        if (TxtPayerScheme.Text.Trim().Length < 3 || TxtPayerScheme.Text.Contains("Enter"))
        {
            TxtPayerScheme.Focus();
            return false;
        }
        if (hidpayerscheme.Value.Trim().Length < 3)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "Please Enter Scheme Name.";
            TxtPayerScheme.Focus();
            return false;
        }
        if (DdlHospitaltype.SelectedItem.Text.ToUpper() == "HOSPITAL")
        {
            if (DdlHospitalSpeciality.SelectedIndex < 1)
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "Please Select Hospital Speciality.";
                return false;
            }

            if (ddlHospSubType.SelectedIndex < 1)
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "Please Select Hospital Type.";
                return false;
            }
        }

        if (TxtAddress.Text.Trim().Length < 3)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "Please Enter Address .";
            TxtAddress.Focus();
            return false;
        }
        if (TxtAddress.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkSpecialChar(TxtAddress.Text.Trim()))
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = specialCharError + " in Address.";
                return false;
            }
        }

        if (TxtCity.Text.Trim().Length < 3 || TxtCity.Text.Contains("Enter"))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "Please Enter City/Location .";
            TxtCity.Focus();
            return false;
        }
        if (TxtCity.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkSpecialChar(TxtCity.Text.Trim()))
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = specialCharError + " in City/Location.";
                return false;
            }
        }

        if (ddlDistrict.SelectedIndex == 0)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "Please Select District.";
            return false;
        }

        if (TxtLandmark.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkSpecialChar(TxtLandmark.Text.Trim()))
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = specialCharError + " in Landmark.";
                return false;
            }
        }

        if (ddlState.SelectedIndex == 0)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "Please Select State.";
            return false;
        }

        if (Txtcountry.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkSpecialChar(Txtcountry.Text.Trim()))
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = specialCharError + " in Country.";
                return false;
            }
        }

        if (Txtpincode.Text.Trim().Length < 6)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "Please Enter Pincode .";
            Txtpincode.Focus();
            return false;
        }
        if (Txtpincode.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkNumeric(Txtpincode.Text.Trim()))
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "Pincode should be numeric.";
                return false;
            }
        }

        if (TxtEntityphone.Text.Trim().Length < 8)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "Please Enter Telephone .";
            TxtEntityphone.Focus();
            return false;
        }
        if (TxtEntityphone.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkNumeric(TxtEntityphone.Text.Trim()))
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "Telephone should be numeric.";
                return false;
            }
        }
        if (TxtEntitymobile.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkNumeric(TxtEntitymobile.Text.Trim()))
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "Mobile should be numeric.";
                return false;
            }
        }
        if (TxtEntityfax.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkNumeric(TxtEntityfax.Text.Trim()))
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "Fax should be numeric.";
                return false;
            }
        }

        if (TxtEntityemail.Text.Trim().Length < 5)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "Please Enter Email .";
            TxtEntityemail.Focus();
            return false;
        }
        if (TxtEntityemail.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.IsEmail(TxtEntityemail.Text.Trim()))
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = specialCharError + " in Email.";
                return false;
            }
        }
        if (TxtAltContactno.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkNumeric(TxtAltContactno.Text.Trim()))
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "Alternate Contact No should be numeric.";
                return false;
            }
        }
        if (TxtAltEmail.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.IsEmail(TxtAltEmail.Text.Trim()))
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = specialCharError + " in Alternate Email.";
                return false;
            }
        }
        if (TxtAltAddress.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkSpecialChar(TxtAltAddress.Text.Trim()))
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = specialCharError + " in Alternate Communication Address.";
                return false;
            }
        }
        if (TxtWeb.Text.Trim().Length > 0)
        {
            if (!objHospitalEmpanelment.checkSpecialChar(TxtWeb.Text.Trim()))
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = specialCharError + " in Web Address.";
                return false;
            }
        }
        foreach (GridViewRow row in GV_Employee.Rows)
        {
            DropDownList txtDesg = ((DropDownList)row.FindControl("ddlEmpDesignation"));
            TextBox txtDept = ((TextBox)row.FindControl("txtEmpDept"));
            TextBox txtName = ((TextBox)row.FindControl("txtEmpName"));
            TextBox txtPh = ((TextBox)row.FindControl("txtEmpMobile"));
            TextBox txtEmail = ((TextBox)row.FindControl("txtEmpEmail"));
            TextBox txtFax = ((TextBox)row.FindControl("txtEmpFax"));

            if (txtName.Text.Trim().Length > 3)
            {
                if (txtDesg.SelectedIndex == 0)
                {
                    divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "Please Select Designation.";
                    return false;
                }
                if (txtDept.Text.Trim().Length > 0)
                {
                    if (!objHospitalEmpanelment.checkSpecialChar(txtDept.Text.Trim()))
                    {
                        divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = specialCharError + " in Department.";
                        return false;
                    }
                }
                if (!objHospitalEmpanelment.checkSpecialChar(txtName.Text.Trim()))
                {
                    divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = specialCharError + " in Name.";
                    return false;
                }

                if (txtPh.Text.Trim().Length > 0)
                {
                    if (!objHospitalEmpanelment.checkNumeric(txtPh.Text.Trim()))
                    {
                        divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "Mobile should be numeric.";
                        return false;
                    }
                }

                if (txtEmail.Text.Trim().Length > 0)
                {
                    if (!objHospitalEmpanelment.IsEmail(txtEmail.Text.Trim()))
                    {
                        divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = specialCharError + " in Email.";
                        return false;
                    }
                }

                if (txtFax.Text.Trim().Length > 0)
                {
                    if (!objHospitalEmpanelment.checkNumeric(txtFax.Text.Trim()))
                    {
                        divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "Fax should be numeric.";
                        return false;
                    }
                }
            }
        }

        return true;
    }

    private void SendRegistrationStatusEmailToHospital(string refno, string action)
    {
        string subject = "";
        string message = "";
        string entityname = "";
        string passmsg = "";
        string cc = "";
        string to = TxtEntityemail.Text.Trim();
        string reqtime = DateTime.Now.ToString("dd/MM/yyyy hh:mm tt");
        entityname = TxtEntityname.Text.Trim();
        string payername = txtPayerName.Text.Trim();
        string providertype = DdlHospitaltype.SelectedItem.Text.Trim().ToString();
        string hcp_subtype = ddlHospSubType.SelectedItem.Text.Trim();
        string mobile = TxtEntitymobile.Text.Trim();
        string shahcp_remarks = TxtRemarks.Text.Trim();

        string baseUrl = Request.Url.GetLeftPart(UriPartial.Authority) + Request.ApplicationPath;
        string absUrl = baseUrl + "/hConnect/Login.aspx";
        if (action.ToUpper() == "APPROVE")
        {
            subject = "Empanelment Registration Has Been Approved – Access & Login Instructions";
            message = "Dear " + entityname + ",\n\n" +
            "We are pleased to inform you that your request for empanelment Registration of the " + hcp_subtype +
            " and Reference ID :" + refno + "  has been successfully Approved in the MUHCS Health ERP System.\n\n" +
            "Below are your login details and assigned roles:\n\n" +

            "User Profile Details\n" +
            "• Name: " + entityname + "\n" +
            "• Mobile Number (Login ID): " + mobile + "\n" +
            "• Email ID: " + to + "\n" +
            "• Default Role: Hospital Empanelment Officer\n" +
            "• Assigned Roles:\n" +
            "• Entity: " + providertype + "\n\n" +

            "How to Log In:\n" +
            "1. Go to the login page: " + absUrl + "\n" +
            "2. Select Operator as the user type\n" +
            "3. Enter your registered mobile number\n" +
            "4. You will receive an OTP on your mobile\n" +
            "5. Enter the OTP to access your account\n" +
            "No password is required — your mobile number and OTP will be used to securely log in.\n\n" +

            "Need Help?\n" +
            "For assistance or support, please contact our helpdesk at 0389-2328223.\n" +
            "We’re glad to have you on board!\n\n" +
            "Warm regards,\n" +
            "MUHCS ERP Support Team\n" +
            "mizoramuat@gmail.com" +
            "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
            "Welcome...!!\n" +
            "POWERED BY\n" +
            "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third party or otherwise." +
            "Thank you:";
        }
        else if (action.ToUpper() == "REJECT")
        {
            subject = "Empanelment Registration Has Been Rejected.";
            message = "Dear " + entityname + ",\n\n" +
            "We hereby inform you that your request for empanelment Registration of the " + hcp_subtype + "  with Reference ID as " + refno + " has been Rejected in the MUHCS Health ERP System.\n\n" +
            "Remarks for the Rejection: " + shahcp_remarks + "\n" +
            "Thank you for your cooperation.\n" +

            "Need Help?\n" +
            "For assistance or support, please contact our helpdesk at 0389-2328223.\n" +
            "We’re glad to have you on board!\n\n" +
            "Warm regards,\n" +
            "MUHCS ERP Support Team\n" +
            "mizoramuat@gmail.com" +
            "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
            "Welcome...!!\n" +
            "POWERED BY\n" +
            "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third party or otherwise." +
            "Thank you:";
        }


        //if (ViewState["PayerCode"] != null && ViewState["PayerCode"].ToString().Trim().Equals("T_18193"))
        //{
        //    cc = "siyer@mdindia.com,sridevia@mdindia.com,rmohanapreetham@mdindia.com,kramakrishna@mdindia.com,cmchs_pm1@mdindia.com,drprem@vidalhealthtpa.com,cmchisempanelment@vidalhealthtpa.com,ganesh.balachandran@mediassist.in,yogesh.neelakandan@mediassist.in,empanellement@mediassist.in";
        //}

        new HelperBAL().EmailGenerator(to, cc, subject, message);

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
                string cachkey = "EmpanelProviderStatus_" + ReffNo + "_" + strHid;
                if (Cache[cachkey] == null)
                {
                    GetCurrentStatus(ReffNo, strHid);
                }
                strCurrentStatus = (String)Cache[cachkey];
                if (strCurrentStatus.Equals("NEED MORE INFO") || strCurrentStatus.Equals("DENIED") || strCurrentStatus.Equals("APPROVED"))
                {
                    divmessage.Attributes.Add("class", "alert alert-success"); Lbldemographic.Text = "Hospital Empanelment Request is  Saved. Ref No is " + ViewState["REFNO"].ToString();
                }
                else
                {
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
                    objHospitalEmpanelmentDataBO.MOBILE = TxtEntitymobile.Text;
                    objHospitalEmpanelmentDataBO.FAX = TxtEntityfax.Text;
                    objHospitalEmpanelmentDataBO.EMAIL = TxtEntityemail.Text.Trim().ToString();
                    objHospitalEmpanelmentDataBO.ALTERNATE_CONTACT_NO = TxtAltContactno.Text.Trim().ToString();
                    objHospitalEmpanelmentDataBO.ALTERNATE_EMAIL = TxtAltEmail.Text;
                    objHospitalEmpanelmentDataBO.ALTERNATE_COM_ADDRESS = TxtAltAddress.Text.ToString();
                    objHospitalEmpanelmentDataBO.WEB_ADDRESS = TxtWeb.Text.Trim().ToString();
                    objHospitalEmpanelmentDataBO.REFNO = Convert.ToString(ViewState["REFNO"]);
                    objHospitalEmpanelmentDataBO.HID = hid;
                    objHospitalEmpanelmentDataBO.NABH_GOI_STANDARD = optNABH_GOI_Standard.SelectedItem.Value.Trim();
                    strValue = objHospitalEmpanelment.InsertHospitalEmpanelmentDemographic(objHospitalEmpanelmentDataBO);
                    //if (ReffNo == null || ReffNo == "")
                    //{
                    //    if (Request.QueryString["refno"] == null)
                    //    {
                    //        try
                    //        {
                    //            SendEmailToCEO(Convert.ToString(strValue[0]));
                    //        }
                    //        catch (Exception ex)
                    //        {
                    //            Lbldemographic.Text = "An error occurred while saving data. Please inform the IT Team.";
                    //            appErr.Err_Log_Write("HEM_RegistrationDetails-SendEmailToCEO Error -> " + ex.ToString());
                    //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('There seems to be Network Exception.Mail Sending is Fail,Please Try Again.')", true);
                    //        }
                    //    }
                    //}
                    ViewState["REFNO"] = hidBasicInfo.Value = Convert.ToString(strValue[0]);
                    ViewState["HID"] = Convert.ToString(strValue[1]);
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
                                Email = txtEmail.Text.Trim(),
                                Fax = txtFax.Text.Trim()
                            };

                            employeeList.Add(employee);
                        }
                    }
                    objHospitalEmpanelment.InsertHospitalEmpanelEmployee(employeeList, Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]));
                    divmessage.Attributes.Add("class", "alert alert-success"); Lbldemographic.Text = "Hospital Empanelment Request is  Saved. Ref No is " + Convert.ToString(ViewState["REFNO"]);
                    DdlHospitaltype.Enabled = false;
                    ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=2") + "'; </script>");
                }
            }

        }
        catch (HttpException Ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "There seems to be Network Exception. Please inform the IT Team.";
            appErr.Err_Log_Write("HEM_RegistrationDetails-BtnSaveDemographic_Click Error -> " + Ex.ToString());
        }
        catch (Exception Ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lbldemographic.Text = "There seems to be an Exception. Please inform the IT Team.";
            appErr.Err_Log_Write("HEM_RegistrationDetails-BtnSaveDemographic_Click Error -> " + Ex.ToString());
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
                    FillDistrict(ViewState["PayerCode"].ToString());
                }
            }
            else if (ddlState.SelectedItem.Text != "TAMILNADU")
            {
                ddlDistrict.Items.AddRange(objHospitalEmpanelment.GetDistrict(ddlState.SelectedItem.Text));
            }

        }
        catch (HttpException ex)
        {
            Lbldemographic.Text = "An error occurred while fetching data. Please inform the IT Team.";
            appErr.Err_Log_Write("HEM_RegistrationDetails-ddlState_SelectedIndexChanged Error -> " + ex.ToString());
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An error occurred while saving data. Please inform the IT Team.";
            appErr.Err_Log_Write("HEM_RegistrationDetails-ddlState_SelectedIndexChanged Error -> " + ex.ToString());
        }
        finally
        {
            if (objHospitalEmpanelment != null) objHospitalEmpanelment = null;
        }

    }

    private void FillDistrict(string entitycode)
    {
        DataTable dt = null;
        HEM_Model objDistrictBAL = null;
        try
        {
            string cachekey = "EntityDistrict_" + entitycode;
            objDistrictBAL = new HEM_Model();
            if (Cache[cachekey] == null)
            {
                objDistrictBAL.GetPayerDistrict(entitycode);
            }
            dt = (DataTable)Cache[cachekey];
            ddlDistrict.Items.Clear();
            ddlDistrict.DataSource = dt;

            if (dt != null)
            {
                ddlDistrict.DataTextField = Convert.ToString(dt.Columns[0]);
                ddlDistrict.DataValueField = Convert.ToString(dt.Columns[0]);
                ddlDistrict.DataBind();
            }
            ddlDistrict.Items.Insert(0, "SELECT");
            ddlDistrict.Items[0].Value = "SELECT";
        }
        catch (Exception ex)
        {
            Lbldemographic.Text = "An error occurred while saving data. Please inform the IT Team.";
            appErr.Err_Log_Write("HEM_RegistrationDetails-FillDistrict Error -> " + ex.ToString());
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
            string action = e.CommandName;
            string remarks = TxtRemarks.Text.Trim();
            if (string.IsNullOrEmpty(remarks))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                    "alert('Remarks are required for this action.');", true);
                return;
            }

            UpdateRegistrationStatus objHospitalEmpanelmentDataBO = new UpdateRegistrationStatus
            {
                Refno = refno,
                Action = action,
                Remarks = remarks

            };
            string isSuccess = objHospitalEmpanelment.UpdateRegistrationStatus(objHospitalEmpanelmentDataBO);
            isSuccess = isSuccess.Replace("\"", "");

            string message = isSuccess.Equals("success", StringComparison.OrdinalIgnoreCase) ?
                         "Record " + action + " successfully!" :
                         "Failed to update the record!";
            if (isSuccess.Equals("success", StringComparison.OrdinalIgnoreCase))
            {
                if (refno != null || refno != "")
                {
                    try
                    {
                        SendRegistrationStatusEmailToHospital(Convert.ToString(refno), action);
                    }
                    catch (Exception ex)
                    {
                        divmessage.Attributes.Add("class", "alert alert-danger");
                        Lbldemographic.Text = "There seems to be an Exception. Please inform the IT Team.";
                        appErr.Err_Log_Write("HEM_RegistrationDetails-SendRegistrationStatusEmailToHospital Error -> " + ex.ToString());
                    }
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "alert","alert('Record " + action + " successfully!'); window.location.href='HEM_Registration_Dashboard.aspx';", true);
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
            appErr.Err_Log_Write("HEM_RegistrationDetails-BtnCommand_Click Error -> " + ex.ToString());
        }
    }
}