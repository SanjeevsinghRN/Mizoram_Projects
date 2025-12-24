using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.IO;

public partial class CGHS_HealthCampIndent : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objHelperBAL = null;
    HealthCampBillRequestBAL objHealthCampBillRequestBAL = null;
    HospitalEmpanelmentBAL objHospitalEmpanelmentBAL = null;
    HealthCampPackageNewBAL objHealthCampPackageNewBAL = null;
    HCScheduleNewBAL objHCScheduleNewBAL = null;
    HealthCampBillRequestBO objHealthCampBillRequestBO = null;
    ItemNameInventoryMasterBAL objItemNameInventoryMasterBAL = null;
    PurposeNameBAL objPurposeNameBAL = null;
    DrugListMasterBAL objDrugListMasterBAL = null;
    HealthCampScheduleHistoryBAL objHealthCampScheduleHistoryBAL = null;
    HCBillDetailBO objHCBillDetailBO = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        string refno = "";
        string Hid = "";
        string ProviderCode = "";
        string logOutURL = "~/hConnect/SessionExpiredhCon.htm";
        try
        {
            objHelperBAL = new HelperBAL();
            objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
            if (Session["userid"] == null)
            {
                Response.Redirect(logOutURL);
            }
            else
            {
                if (!IsPostBack)
                {
                    txtappamount.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtNos.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtNosPromotional.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtPurposeAdministrativeMaterials.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtappamount.Attributes.Add("OnPaste", "javascript:return false;");
                    txtNos.Attributes.Add("OnPaste", "javascript:return false;");
                    txtNosPromotional.Attributes.Add("OnPaste", "javascript:return false;");
                    txtPurposeAdministrativeMaterials.Attributes.Add("OnPaste", "javascript:return false;");

                    string entitytype = Convert.ToString(Session["entitytype"]);
                    string userrole = Convert.ToString(Session["userRole"]);
                    string userid = Convert.ToString(Session["userid"]);
                    string entitycode = Convert.ToString(Session["entitycode"]);

                    if (userrole.Contains("CampCoordinator") || userrole.Contains("CampManager"))
                    {
                        if (Convert.ToString(Request.QueryString["REFNO"]) != null)
                        {
                            refno = Convert.ToString(Request.QueryString["REFNO"]);
                            HyperLinkRefNo.Text = refno;
                            if (refno.Length > 3 && refno.Length < 31)
                            {
                                if (objHelperBAL.CheckBlackList(refno))
                                {
                                    Session["msg"] = "Invalid Ref No.";
                                    Server.Transfer("HealthCampBillInbox.aspx", false);
                                }
                                else
                                {
                                    if (entitytype.Equals("H"))
                                    {
                                        ProviderCode = entitycode;
                                        TR_LabEquipmentLbl.Visible = true;
                                        TR_LabEquipmentLControl.Visible = true;
                                        btnSaveLabEquipment.Visible = true;
                                    }
                                    else
                                    {
                                        ProviderCode = objHealthCampBillRequestBAL.GetHospcode(refno, entitycode);
                                        TR_LabEquipmentLbl.Visible = false;
                                        TR_LabEquipmentLControl.Visible = false;
                                        btnSaveLabEquipment.Visible = false;

                                        TR_AdministrativeMaterialsLbl.Visible = false;
                                        TR_AdministrativeMaterialsControls.Visible = false;
                                        btnAdministrativeMaterials.Visible = false;

                                        btnPromotionalMaterials.Visible = false;
                                        TR_PromotionalMaterialsControls.Visible = false;
                                        TR_PromotionalMaterialsLbl.Visible = false;

                                        btnDrugList.Visible = false;
                                        TR_DrugListControl.Visible = false;
                                        TR_DrugListLbl.Visible = false;

                                        gvLabEquipment.Columns[3].Visible = false;
                                        gvDrugList.Columns[5].Visible = false;
                                        gvPromotionalMaterials.Columns[3].Visible = false;
                                        gvGeneralAndAdministrativeMaterials.Columns[3].Visible = false;
                                    }

                                    if (Convert.ToString(Request.QueryString["HID"]) != null)
                                    {
                                        Hid = Convert.ToString(Request.QueryString["HID"]);
                                        //bool isindent = objHealthCampBillRequestBAL.indenthid(hid, refno);

                                        //if (isindent)
                                        //{
                                        //    Hid = Convert.ToString(Request.QueryString["HID"]);
                                        LBLHistoryId.Text = Hid;
                                        //}
                                        //else
                                        //{
                                        //    Hid = objHealthCampBillRequestBAL.GetmaxIndentId(refno);
                                        //    if (Hid.Equals("0"))
                                        //    {
                                        //        Hid = "0";
                                        //        LBLHistoryId.Text = "";
                                        //    }
                                        //    else
                                        //    {
                                        //        LBLHistoryId.Text = Hid;
                                        //    }
                                        //}
                                        GetHCIndentBillINfo(refno, Hid);
                                    }
                                    FillIndentHistoryGV(refno);
                                    GetFunctionaryDetails(ProviderCode, refno, Hid);
                                    FillEmpSpecialistInfoGrid(ProviderCode, refno, Hid,entitytype);
                                    FillgvOtherStaffDetails(ProviderCode, refno, Hid, entitytype);
                                    GetHCBillingDetails(refno, Hid, ProviderCode, entitytype);
                                    GetHCBillingUploadFilesDetail(refno, Hid, ProviderCode, entitytype);
                                    FillLabEquipmentItemName(ProviderCode);
                                    FillPromotionalMaterialItemName(ProviderCode);
                                    FillGeneralAndAdministrativeItemName(ProviderCode);

                                    FillLabEquipmentItemPurpose(ProviderCode);
                                    FillPromotionalMaterialItemPurpose(ProviderCode);
                                    FillGeneralAndAdministrativeItemPurpose(ProviderCode);
                                    FillGenericDDL(ProviderCode);
                                }
                            }
                        }
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    protected void btnSaveLabEquipment_Click(object sender, EventArgs e)
    {
        if (ValidateLabEquipment())
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            int ITEM_NAME_ID = 0;
            int ITEM_PURPOSE_ID = 0;
            int NOS = 0;
            string ItemName = string.Empty;
            string ItemPurpose = string.Empty;
            try
            {
                dt.Columns.Add("ITEM_NAME");
                dt.Columns.Add("PURPOSE");
                dt.Columns.Add("NOS");
                dt.Columns.Add("ITEM_NAME_ID");
                dt.Columns.Add("ITEM_PURPOSE_ID");
                lblLabEquipment.Text = "";

                ITEM_NAME_ID = Convert.ToInt32(ddlItemName.SelectedValue);
                ITEM_PURPOSE_ID = Convert.ToInt32(ddlPurpose.SelectedValue);
                NOS = Convert.ToInt32(txtNos.Text);
                ItemName = ddlItemName.SelectedItem.Text;
                ItemPurpose = ddlPurpose.SelectedItem.Text;
                if (ViewState["LabEquipmentDt"] != null)
                {
                    dt = (DataTable)ViewState["LabEquipmentDt"];
                }
                dr = dt.NewRow();
                dr["ITEM_NAME"] = ItemName;
                dr["PURPOSE"] = ItemPurpose;
                dr["NOS"] = NOS;
                dr["ITEM_NAME_ID"] = ITEM_NAME_ID;
                dr["ITEM_PURPOSE_ID"] = ITEM_PURPOSE_ID;
                dt.Rows.Add(dr);
                ViewState["LabEquipmentDt"] = dt;
                gvLabEquipment.DataSource = dt;
                gvLabEquipment.DataBind();

                ddlItemName.SelectedIndex = 0;
                ddlPurpose.SelectedIndex = 0;
                txtNos.Text = "";
                lblLabEquipment.Text = "Lab Equipments Added For Item:" + ItemName + " And Purpose:" + ItemPurpose + "!!";
            }
            catch (HttpException ex)
            {
                lblLabEquipment.Text = "There seems to be an HttpException. Please inform the IT Team!!";
            }
            catch (Exception ex)
            {
                lblLabEquipment.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
            }
        }
    }

    protected void gvLabEquipment_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["LabEquipmentDt"];
        try
        {
            if (dt.Rows.Count > 0)
            {
                dt.Rows.RemoveAt(e.RowIndex);
                gvLabEquipment.DataSource = dt;
                gvLabEquipment.DataBind();
                ViewState["LabEquipmentDt"] = dt;
                lblLabEquipment.Text = "Selected Item has been Deleted";
            }
        }
        catch (HttpException ex)
        {
            lblLabEquipment.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblLabEquipment.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
        }
    }

    protected void gvHealthCampBillingDetails_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                RadioButtonList rb24X7 = (RadioButtonList)e.Row.FindControl("rb24X7");
                TextBox TxtBillAmt = ((TextBox)e.Row.FindControl("txtBillAmount"));
                if (rb24X7.ToolTip.Equals("True"))
                {
                    rb24X7.ClearSelection();
                    rb24X7.Items.FindByValue("Y").Selected = true;
                }
                TxtBillAmt.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                TxtBillAmt.Attributes.Add("onchange", "javascript:GetFooterTotal('" + TxtBillAmt.ClientID + "');");
            }
        }
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }

    }

    #region DrugLIst
    protected void btnDrugList_Click(object sender, EventArgs e)
    {
        if (validateDrugListFields())
        {
            DataTable gridDt = new DataTable();
            DataRow dr = null;
            gridDt.Columns.Add("GENERIC_NAME");
            gridDt.Columns.Add("BRAND_NAME");
            gridDt.Columns.Add("CLASSNAME");
            gridDt.Columns.Add("DRUG_LIST_ID");
            gridDt.Columns.Add("STRENGTH");
            gridDt.Columns.Add("QUANTITY");

            try
            {
                lblDrugList.Text = "";
                int GenId = Convert.ToInt32(ddlBrandName.SelectedValue);
                string brand = ddlBrandName.SelectedItem.Text;
                string GenName = ddlGenericName.SelectedItem.Text;
                string cls = ddlClass.SelectedItem.Text;
                string strength = txtStrength.Text;
                string qty = txtQuantity.Text;
                if (ViewState["DrugListDt"] != null)
                {
                    gridDt = (DataTable)ViewState["DrugListDt"];
                }
                dr = gridDt.NewRow();
                dr["BRAND_NAME"] = brand;
                dr["GENERIC_NAME"] = GenName;
                dr["CLASSNAME"] = cls;
                dr["DRUG_LIST_ID"] = GenId;
                dr["STRENGTH"] = strength;
                dr["QUANTITY"] = qty;
                gridDt.Rows.Add(dr);
                ViewState["DrugListDt"] = gridDt;
                gvDrugList.DataSource = gridDt;
                gvDrugList.DataBind();

                ddlGenericName.SelectedIndex = 0;
                ddlBrandName.SelectedIndex = 0;
                ddlClass.SelectedIndex = 0;
                txtStrength.Text = "";
                txtQuantity.Text = "";
                lblDrugList.Text = "Drugs Quantity is Added For Generic Name :" + GenName + " And Brand Name :" + brand + " !!";

            }
            catch (HttpException ex)
            {
                lblDrugList.Text = "There seems to be an HttpException. Please inform the IT Team!!";
            }
            catch (Exception ex)
            {
                lblDrugList.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
            }
        }
    }

    protected void gvDrugList_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["DrugListDt"];

        try
        {
            if (dt.Rows.Count > 0)
            {
                dt.Rows.RemoveAt(e.RowIndex);
                gvDrugList.DataSource = dt;
                gvDrugList.DataBind();
                lblDrugList.Text = "Selected Item has been Deleted";
            }
        }
        catch (HttpException ex)
        {
            lblDrugList.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblDrugList.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    protected void ddlBrandName_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt = null;
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        try
        {
            dt = new DataTable();
            if (ddlBrandName.SelectedIndex > 0)
            {
                dt = objHealthCampBillRequestBAL.FillBrandDDL(ddlBrandName.SelectedValue, entitycode);
                if (dt.Rows.Count > 0)
                {
                    ddlGenericName.Items.Clear();
                    ddlClass.Items.Clear();
                    ddlGenericName.Items.Add(dt.Rows[0]["GENERIC_NAME"].ToString());
                    ddlClass.Items.Add(dt.Rows[0]["CLASS"].ToString());
                }
            }
            else
            {
                ddlBrandName.Items.Insert(0, "Brand Name");
                ddlClass.Items.Insert(0, "Class");
                ddlBrandName.SelectedIndex = 0;
                ddlClass.SelectedIndex = 0;
            }
        }
        catch (HttpException ex)
        {
            lblDrugList.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblDrugList.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }
    #endregion

    #region PromotionalMaterials
    protected void btnPromotionalMaterials_Click(object sender, EventArgs e)
    {
        if (validatePromotionalMaterialsField())
        {
            DataTable gridDt = new DataTable();
            DataRow dr = null;
            gridDt.Columns.Add("NAME");
            gridDt.Columns.Add("NAMEID");
            gridDt.Columns.Add("PURPOSE");
            gridDt.Columns.Add("PURPOSEID");
            gridDt.Columns.Add("QUANTITY");

            try
            {
                lblPromotionalMaterials.Text = "";
                int nameid = Convert.ToInt32(ddlName.SelectedValue);
                string name = ddlName.SelectedItem.Text;
                string purpose = ddlPurposePromotional.SelectedItem.Text;
                int purposeid = Convert.ToInt32(ddlPurposePromotional.SelectedValue);
                string qty = txtNosPromotional.Text;
                if (ViewState["PromotionalDt"] != null)
                {
                    gridDt = (DataTable)ViewState["PromotionalDt"];
                }
                dr = gridDt.NewRow();
                dr["NAME"] = name;
                dr["NAMEID"] = nameid;
                dr["PURPOSE"] = purpose;
                dr["PURPOSEID"] = purposeid;
                dr["QUANTITY"] = qty;
                gridDt.Rows.Add(dr);
                ViewState["PromotionalDt"] = gridDt;
                gvPromotionalMaterials.DataSource = gridDt;
                gvPromotionalMaterials.DataBind();

                ddlName.SelectedIndex = 0;
                ddlPurposePromotional.SelectedIndex = 0;
                txtNosPromotional.Text = "";
                lblPromotionalMaterials.Text = "Promotional Materials Added For Name:" + name + " And Purpose :" + purpose + "!!";

            }
            catch (HttpException ex)
            {
                lblPromotionalMaterials.Text = "There seems to be an HttpException. Please inform the IT Team!!";
            }
            catch (Exception ex)
            {
                lblPromotionalMaterials.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
            }
        }
    }

    protected void gvPromotionalMaterials_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["PromotionalDt"];

        try
        {
            if (dt.Rows.Count > 0)
            {
                dt.Rows.RemoveAt(e.RowIndex);
                gvPromotionalMaterials.DataSource = dt;
                gvPromotionalMaterials.DataBind();
                lblPromotionalMaterials.Text = "Selected Item has been Deleted";
                ViewState["PromotionalDt"] = dt;
            }
        }
        catch (HttpException ex)
        {
            lblPromotionalMaterials.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblPromotionalMaterials.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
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

    #region Administrative Materials
    protected void btnAdministrativeMaterials_Click(object sender, EventArgs e)
    {
        if (validateGeneralAdminFields())
        {
            DataTable gridDt = null;
            DataRow dr = null;

            try
            {
                lblAdministrativeMaterials.Text = "";
                gridDt = new DataTable();
                gridDt.Columns.Add("NAME");
                gridDt.Columns.Add("NAMEID");
                gridDt.Columns.Add("PURPOSE");
                gridDt.Columns.Add("PURPOSEID");
                gridDt.Columns.Add("QUANTITY");
                int nameid = Convert.ToInt32(ddlNameAdministrativeMaterials.SelectedValue);
                string name = ddlNameAdministrativeMaterials.SelectedItem.Text;
                string purpose = ddlPurposeAdministrativeMaterials.SelectedItem.Text;
                int purposeid = Convert.ToInt32(ddlPurposeAdministrativeMaterials.SelectedValue);
                string qty = txtPurposeAdministrativeMaterials.Text;
                if (ViewState["AdministrativeMaterials"] != null)
                {
                    gridDt = (DataTable)ViewState["AdministrativeMaterials"];
                }
                dr = gridDt.NewRow();
                dr["NAME"] = name;
                dr["NAMEID"] = nameid;
                dr["PURPOSE"] = purpose;
                dr["PURPOSEID"] = purposeid;
                dr["QUANTITY"] = qty;
                gridDt.Rows.Add(dr);
                ViewState["AdministrativeMaterials"] = gridDt;
                gvGeneralAndAdministrativeMaterials.DataSource = gridDt;
                gvGeneralAndAdministrativeMaterials.DataBind();

                ddlNameAdministrativeMaterials.SelectedIndex = 0;
                ddlPurposeAdministrativeMaterials.SelectedIndex = 0;
                txtPurposeAdministrativeMaterials.Text = "";
                lblAdministrativeMaterials.Text = "General Administrative Materials Added For Name:" + name + " And Purpose :" + purpose + "!!";
            }
            catch (HttpException ex)
            {
                lblAdministrativeMaterials.Text = "There seems to be an HttpException. Please inform the IT Team!!";
            }
            catch (Exception ex)
            {
                lblAdministrativeMaterials.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
            }
            finally
            {
                if (gridDt != null) { gridDt.Dispose(); }
            }
        }
    }

    protected void gvGeneralAndAdministrativeMaterials_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["AdministrativeMaterials"];

        try
        {
            if (dt.Rows.Count > 0)
            {
                dt.Rows.RemoveAt(e.RowIndex);
                gvGeneralAndAdministrativeMaterials.DataSource = dt;
                gvGeneralAndAdministrativeMaterials.DataBind();
                lblAdministrativeMaterials.Text = "Selected Item has been Deleted";
                ViewState["AdministrativeMaterials"] = dt;
            }
        }
        catch (HttpException ex)
        {
            lblAdministrativeMaterials.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblAdministrativeMaterials.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    protected void btnSubmitHealthCampClaims_Click(object sender, EventArgs e)
    {
        DataTable dtFunctionary = null;
        DataTable dtSpecialist = null;
        DataTable dtOtherStaff = null;
        DataTable dtLabEquipment = null;
        DataTable dtLabEquipmentId = null;
        DataTable dtDrugList = null;
        DataTable dtDrugListId = null;
        DataTable dtPromotional = null;
        DataTable dtPromotionalId = null;
        DataTable dtGenAdministrative = null;
        DataTable dtGenAdministrativeId = null;
        DataTable dtHcBillDetails = null;
        DataTable dtUpoadDoc = null;

        string refno = string.Empty;
        string filename = string.Empty;
        string chargetypeid = string.Empty;
        string strfilename = string.Empty;
        double billamount = 0;
        string billamountword = "";
        try
        {
            refno = Convert.ToString(Request.QueryString["REFNO"]);

            objHCBillDetailBO = new HCBillDetailBO();
            objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();

            #region 1.HEALTH CAMP FUNCTIONARY DETAILS

            dtFunctionary = new DataTable();
            dtFunctionary.Columns.Add("PROVIDER_FUNCTIONARIES_ID");

            foreach (GridViewRow row in GV_Functionary.Rows)
            {
                CheckBox chkSelect = ((CheckBox)row.FindControl("chkSelect"));
                if (chkSelect.Checked)
                {
                    DataRow dRow = dtFunctionary.NewRow();
                    dRow["PROVIDER_FUNCTIONARIES_ID"] = GV_Functionary.DataKeys[row.RowIndex].Value.ToString();
                    dtFunctionary.Rows.Add(dRow);
                }
            }

            #endregion

            #region 2.SPECIALISTS DETAILS
            dtSpecialist = new DataTable();
            dtSpecialist.Columns.Add("SPECIALIST_ID");
            foreach (GridViewRow row in gvSpecialist.Rows)
            {
                CheckBox chkSpecialist = ((CheckBox)row.FindControl("chkSelect"));
                if (chkSpecialist.Checked)
                {
                    DataRow dRow = dtSpecialist.NewRow();
                    dRow["SPECIALIST_ID"] = gvSpecialist.DataKeys[row.RowIndex].Value.ToString();
                    dtSpecialist.Rows.Add(dRow);
                }
            }
            #endregion

            #region 3.OTHER STAFF DETAILS
            dtOtherStaff = new DataTable();
            dtOtherStaff.Columns.Add("STAFFID");
            foreach (GridViewRow row in gvOtherStaffDetails.Rows)
            {
                CheckBox chkOtStaff = ((CheckBox)row.FindControl("chkSelect"));
                if (chkOtStaff.Checked)
                {
                    DataRow dRow = dtOtherStaff.NewRow();
                    dRow["STAFFID"] = gvOtherStaffDetails.DataKeys[row.RowIndex].Values[0].ToString();
                    dtOtherStaff.Rows.Add(dRow);
                }
            }
            #endregion

            #region 4.LAB EQUIPMENT
            dtLabEquipment = new DataTable();
            dtLabEquipmentId = new DataTable();
            dtLabEquipmentId.Columns.Add("ITEM_NAME_ID");
            dtLabEquipmentId.Columns.Add("ITEM_PURPOSE_ID");
            dtLabEquipmentId.Columns.Add("NOS");

            if (ViewState["LabEquipmentDt"] != null)
            {
                dtLabEquipment = (DataTable)ViewState["LabEquipmentDt"];
            }
            foreach (DataRow dr in dtLabEquipment.Rows)
            {
                DataRow dRow = dtLabEquipmentId.NewRow();
                dRow["ITEM_NAME_ID"] = Convert.ToString(dr["ITEM_NAME_ID"]);
                dRow["ITEM_PURPOSE_ID"] = Convert.ToString(dr["ITEM_PURPOSE_ID"]);
                dRow["NOS"] = Convert.ToString(dr["NOS"]);
                dtLabEquipmentId.Rows.Add(dRow);
            }

            #endregion

            #region 5.DRUG LIST
            dtDrugList = new DataTable();
            dtDrugListId = new DataTable();

            dtDrugListId.Columns.Add("DRUG_LIST_MASTER_ID");
            dtDrugListId.Columns.Add("STRENGTH");
            dtDrugListId.Columns.Add("QUANTITY");

            if (ViewState["DrugListDt"] != null)
            {
                dtDrugList = (DataTable)ViewState["DrugListDt"];
            }
            foreach (DataRow dr in dtDrugList.Rows)
            {
                DataRow dRow = dtDrugListId.NewRow();
                dRow["DRUG_LIST_MASTER_ID"] = Convert.ToString(dr["DRUG_LIST_ID"]);
                dRow["STRENGTH"] = Convert.ToString(dr["STRENGTH"]);
                dRow["QUANTITY"] = Convert.ToString(dr["QUANTITY"]);
                dtDrugListId.Rows.Add(dRow);
            }
            #endregion

            #region 6.PROMOTIONAL MATERIALDS
            dtPromotional = new DataTable();
            dtPromotionalId = new DataTable();

            dtPromotionalId.Columns.Add("ITEM_NAME_ID");
            dtPromotionalId.Columns.Add("ITEM_PURPOSE_ID");
            dtPromotionalId.Columns.Add("NOS");

            if (ViewState["PromotionalDt"] != null)
            {
                dtPromotional = (DataTable)ViewState["PromotionalDt"];
            }

            foreach (DataRow dr in dtPromotional.Rows)
            {
                DataRow dRow = dtPromotionalId.NewRow();
                dRow["ITEM_NAME_ID"] = Convert.ToString(dr["NAMEID"]);
                dRow["ITEM_PURPOSE_ID"] = Convert.ToString(dr["PURPOSEID"]);
                dRow["NOS"] = Convert.ToString(dr["QUANTITY"]);
                dtPromotionalId.Rows.Add(dRow);
            }
            #endregion

            #region 7.GENERAL AND ADMINISTRATIVE MATERIALS

            dtGenAdministrative = new DataTable();
            dtGenAdministrativeId = new DataTable();

            dtGenAdministrativeId.Columns.Add("ITEM_NAME_ID");
            dtGenAdministrativeId.Columns.Add("ITEM_PURPOSE_ID");
            dtGenAdministrativeId.Columns.Add("NOS");

            if (ViewState["AdministrativeMaterials"] != null)
            {
                dtGenAdministrative = (DataTable)ViewState["AdministrativeMaterials"];
            }

            foreach (DataRow dr in dtGenAdministrative.Rows)
            {
                DataRow dRow = dtGenAdministrativeId.NewRow();
                dRow["ITEM_NAME_ID"] = Convert.ToString(dr["NAMEID"]);
                dRow["ITEM_PURPOSE_ID"] = Convert.ToString(dr["PURPOSEID"]);
                dRow["NOS"] = Convert.ToString(dr["QUANTITY"]);
                dtGenAdministrativeId.Rows.Add(dRow);
            }

            #endregion

            #region 8.HEALTH CAMP BILLING DETAILS

            long amount;
            int isPartofPackage = 0;
            string strAmount = string.Empty;

            dtHcBillDetails = new DataTable();
            dtHcBillDetails.Columns.Add("CHARGE_TYPE_ID");
            dtHcBillDetails.Columns.Add("DETAILS");
            dtHcBillDetails.Columns.Add("BILL_AMOUNT");
            dtHcBillDetails.Columns.Add("IS_PART_OF_PACKAGE");

            foreach (GridViewRow gvRow in gvHealthCampBillingDetails.Rows)
            {
                isPartofPackage = 0;
                TextBox txtAmount = ((TextBox)gvRow.FindControl("txtBillAmount"));
                strAmount = txtAmount.Text.Trim();

                if (strAmount.Length > 0)
                {
                    TextBox txtgvDetails = ((TextBox)gvRow.FindControl("txtDetails"));
                    RadioButtonList rbl24X7 = ((RadioButtonList)gvRow.FindControl("rb24X7"));
                    if (Int64.TryParse(strAmount, out amount))
                    {
                        DataRow dr = dtHcBillDetails.NewRow();
                        dr["CHARGE_TYPE_ID"] = gvHealthCampBillingDetails.DataKeys[gvRow.RowIndex].Value.ToString();
                        dr["DETAILS"] = txtgvDetails.Text;
                        dr["BILL_AMOUNT"] = Convert.ToString(amount);
                        if (rbl24X7.SelectedValue == "Y")
                        {
                            isPartofPackage = 1;
                        }
                        dr["IS_PART_OF_PACKAGE"] = Convert.ToString(isPartofPackage);
                        dtHcBillDetails.Rows.Add(dr);
                    }

                }
            }

            #endregion

            #region 9.UPLOAD DOCUMENTS
            dtUpoadDoc = new DataTable();
            int hid = Convert.ToInt16(objHealthCampBillRequestBAL.GetmaxIndentId(refno)) + 1;
            dtUpoadDoc.Columns.Add("CHARGE_TYPE_ID");
            dtUpoadDoc.Columns.Add("UPLOAD_DOC");
            dtUpoadDoc.Columns.Add("REMARKS");

            foreach (GridViewRow gRow in gvUploadDocuments.Rows)
            {

                FileUpload file1 = ((FileUpload)gRow.FindControl("flpUploadDoc"));
                Label lblupload = ((Label)gRow.FindControl("lblupload"));
                if (file1.HasFile)
                {
                    chargetypeid = gvUploadDocuments.DataKeys[gRow.RowIndex].Values["CHARGE_TYPE_ID"].ToString();
                    TextBox txtRemarks = ((TextBox)gRow.FindControl("txtRemarks"));
                    strfilename = "HC_Bill_" + chargetypeid + "_" + hid + "_" + refno;
                    filename = UploadDocuement(strfilename, file1);
                    if (filename.Length > 3)
                    {
                        DataRow dr = dtUpoadDoc.NewRow();
                        dr["CHARGE_TYPE_ID"] = chargetypeid;
                        dr["UPLOAD_DOC"] = filename;
                        dr["REMARKS"] = txtRemarks.Text;
                        dtUpoadDoc.Rows.Add(dr);
                    }
                }
                else if (lblupload.Text.Length > 3)
                {
                    TextBox txtRemarks = ((TextBox)gRow.FindControl("txtRemarks"));
                    chargetypeid = gvUploadDocuments.DataKeys[gRow.RowIndex].Values["CHARGE_TYPE_ID"].ToString();
                    DataRow dr = dtUpoadDoc.NewRow();
                    dr["CHARGE_TYPE_ID"] = chargetypeid;
                    dr["UPLOAD_DOC"] = lblupload.Text;
                    dr["REMARKS"] = txtRemarks.Text;
                    dtUpoadDoc.Rows.Add(dr);
                }
            }
            #endregion

            objHCBillDetailBO.REFNO = refno;
            if (txtappamount.Text.Length > 0)
            {
                billamount = Convert.ToDouble(txtappamount.Text);
            }
            objHCBillDetailBO.TOTAL_BILL_AMOUNT = billamount;
            billamountword = txtappinwords.Value;
            if (txtappinwords.Value.Length > 500)
            {
                billamountword = billamountword.Substring(0, 500);
            }
            objHCBillDetailBO.APPROVED_AMOUNT_IN_WORDS = billamountword;
            // objHCBillDetailBO.SUMBIT_STATUS = "";
            objHCBillDetailBO.SUMBIT_BY = Convert.ToString(Session["userid"]);
            //objHCBillDetailBO.PROVIDER_REMARKS = "";
            //objHCBillDetailBO.TOTAL_BILL_AMOUNT = Convert.ToDouble(txtappamount.Text);
            string Btntext = btnSubmitHealthCampClaims.Text;
            objHCBillDetailBO.HID = Convert.ToInt32(Request.QueryString["HID"]);
            //if (Btntext.Equals("Save"))
            //{
            objHealthCampBillRequestBAL.InsertHcBillIndentRequest(dtFunctionary, dtSpecialist, dtOtherStaff, dtLabEquipmentId, dtDrugListId, dtPromotionalId, dtGenAdministrativeId, dtHcBillDetails, dtUpoadDoc, objHCBillDetailBO, Btntext);
            //}
            //else
            //{

            //    objHealthCampBillRequestBAL.InsertHcBillIndentRequest(dtFunctionary, dtSpecialist, dtOtherStaff, dtLabEquipmentId, dtDrugListId, dtPromotionalId, dtGenAdministrativeId, dtHcBillDetails, dtUpoadDoc, objHCBillDetailBO, Btntext);

            //}
            // Session["IS_INDENT"] = true;
            Session["msg"] = "Health Camp Indent Bill request has been " + btnSubmitHealthCampClaims.Text + "d for Refno:" + objHCBillDetailBO.REFNO;
            ClientScript.RegisterStartupScript(typeof(Page), "RefPage", "window.opener.document.getElementById('btnHidden').click();", true);
            Page.RegisterStartupScript("Window", "<script language=\"javascript\"> window.close();</script>");
        }
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            if (dtFunctionary != null) { dtFunctionary.Dispose(); }
            if (dtSpecialist != null) { dtSpecialist.Dispose(); }
            if (dtOtherStaff != null) { dtOtherStaff.Dispose(); }
            if (dtLabEquipment != null) { dtLabEquipment.Dispose(); }
            if (dtLabEquipmentId != null) { dtLabEquipmentId.Dispose(); }
            if (dtDrugList != null) { dtDrugList.Dispose(); }
            if (dtDrugListId != null) { dtDrugListId.Dispose(); }
            if (dtPromotional != null) { dtPromotional.Dispose(); }
            if (dtPromotionalId != null) { dtPromotionalId.Dispose(); }
            if (dtGenAdministrative != null) { dtGenAdministrative.Dispose(); }
            if (dtGenAdministrativeId != null) { dtGenAdministrativeId.Dispose(); }
            if (dtHcBillDetails != null) { dtHcBillDetails.Dispose(); }
            if (dtUpoadDoc != null) { dtUpoadDoc.Dispose(); }
        }
    }

    protected void GV_Functionary_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chkSelFac = (CheckBox)e.Row.FindControl("chkSelect");

                if (chkSelFac.ToolTip != "")
                {
                    chkSelFac.Checked = true;
                }
            }
        }
        catch (HttpException ex)
        {
            lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }

    protected void gvSpecialist_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chkSelFac = (CheckBox)e.Row.FindControl("chkSelect");

                if (chkSelFac.ToolTip != "")
                {
                    chkSelFac.Checked = true;
                }
            }
        }
        catch (HttpException ex)
        {
            lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }

    protected void gvOtherStaffDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chkSelFac = (CheckBox)e.Row.FindControl("chkSelect");

                if (chkSelFac.ToolTip != "")
                {
                    chkSelFac.Checked = true;
                }
            }
        }
        catch (HttpException ex)
        {
            lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }
    #endregion
    #endregion

    #region PRIVATE Methods
    private void GetFunctionaryDetails(string ProviderCode, string refno, string hid)
    {
        DataTable dt = null;
        string entityCode = "";
        string pkgtpaId = "";
        string sql = "";
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        try
        {
            dt = objHealthCampBillRequestBAL.GetFunctionaryDetails(ProviderCode, refno, hid);
            if (dt.Rows.Count < 1)
            {
                LblFunctionary1.Text = "There Are No Functionary Detail !!";
            }
            ViewState["FunctionaryDt"] = dt;
            GV_Functionary.DataSource = dt;
            GV_Functionary.DataBind();
        }
        finally
        {
            objHealthCampBillRequestBAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }

    private void FillEmpSpecialistInfoGrid(string PROVIDER_CODE, string refno, string hid, string entitytype)
    {
        DataTable dt = null;
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        try
        {
            dt = new DataTable();
            dt = objHealthCampBillRequestBAL.FillEmpStaffInfoGrid(PROVIDER_CODE, refno, hid, entitytype);
            ViewState["SpecialistDetails"] = dt;
            gvSpecialist.DataSource = dt;
            gvSpecialist.DataBind();
        }
        finally
        {
            objHealthCampBillRequestBAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void FillgvOtherStaffDetails(string EntityCode, string refno, string hid, string entitytype)
    {
        DataTable dt = null;
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        try
        {
            dt = new DataTable();
            dt = objHealthCampBillRequestBAL.FillOtherStaffDetails(EntityCode, refno, hid, entitytype);
            ViewState["SpecialistDetails"] = dt;
            gvOtherStaffDetails.DataSource = dt;
            gvOtherStaffDetails.DataBind();
        }
        finally
        {
            objHealthCampBillRequestBAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void GetHCBillingDetails(string refno, string hid, string entitycode, string entitytype)
    {
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHealthCampBillRequestBAL.GetHCBillingDetails(refno, hid, entitycode, entitytype);
            gvHealthCampBillingDetails.DataSource = dt;
            gvHealthCampBillingDetails.DataBind();
        }
        finally
        {
            objHealthCampBillRequestBAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void GetHCBillingUploadFilesDetail(string refno, string hid, string entitycode, string entitytype)
    {
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHealthCampBillRequestBAL.GetHCBillingUploadFilesDetail(refno, hid, entitycode, entitytype);
            gvUploadDocuments.DataSource = dt;
            gvUploadDocuments.DataBind();
        }
        finally
        {
            objHealthCampBillRequestBAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private string UploadDocuement(string filename, FileUpload FileUploadDoc)
    {
        string ext = string.Empty;
        string retFilename = string.Empty;

        int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
        string SaveLocation = ConfigurationManager.AppSettings["HCLocation"] + "\\";
        if (FileUploadDoc.HasFile)
        {
            if ((FileUploadDoc.PostedFile.ContentLength > 0) && (FileUploadDoc.PostedFile.ContentLength < UploadFileMaxSize))
            {
                ext = System.IO.Path.GetExtension(FileUploadDoc.PostedFile.FileName);
                filename = filename + ext;
                SaveLocation = SaveLocation + filename;
                FileUploadDoc.PostedFile.SaveAs(SaveLocation);
                retFilename = filename;
            }
        }
        return retFilename;
    }

    private void FillIndentHistoryGV(string refno)
    {
        DataTable dt = null;
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        try
        {
            dt = new DataTable();
            dt = objHealthCampBillRequestBAL.FillIndentHistoryGV(refno);
            GvIndentHistory.DataSource = dt;
            GvIndentHistory.DataBind();
        }
        finally
        {
            objHealthCampBillRequestBAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void GetHCIndentBillINfo(string refno, string hid)
    {
        DataSet HealthCamphData = null;
        // DataTable dtFunctionary = null;
        // DataTable dtSpeaciality = null;
        // DataTable dtSpecialists = null;
        // DataTable dtOtherStaff = null;
        DataTable dtEquipment = null;
        DataTable dtDrugList = null;
        DataTable dtPromotionalMaterials = null;
        DataTable dtGAMaterials = null;
        // DataTable dtAttachDocuments = null;
        DataTable dtBillDetail = null;
        DataTable dtuploadfile = null;
        DataTable dtBillData = null;
        string maxid = "";
        string status = "";
        string Functionary = "";
        string strfunctry = "";
        string entitytype = Convert.ToString(Session["entitytype"]);
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
        try
        {
            HealthCamphData = new DataSet();
            // dtFunctionary = new DataTable();
            //  dtSpeaciality = new DataTable();
            // dtSpecialists = new DataTable();
            // dtOtherStaff = new DataTable();
            dtEquipment = new DataTable();
            dtDrugList = new DataTable();
            dtPromotionalMaterials = new DataTable();
            dtGAMaterials = new DataTable();
            // dtAttachDocuments = new DataTable();
            //  dtBillDetail = new DataTable();
            dtBillData = new DataTable();
            HealthCamphData = objHealthCampBillRequestBAL.GetHCIndentBillINfo1(refno, hid);

            dtEquipment = HealthCamphData.Tables[1];
            gvLabEquipment.DataSource = dtEquipment;
            gvLabEquipment.DataBind();

            dtDrugList = HealthCamphData.Tables[2];
            gvDrugList.DataSource = dtDrugList;
            gvDrugList.DataBind();

            dtPromotionalMaterials = HealthCamphData.Tables[3];
            gvPromotionalMaterials.DataSource = dtPromotionalMaterials;
            gvPromotionalMaterials.DataBind();

            dtGAMaterials = HealthCamphData.Tables[4];
            gvGeneralAndAdministrativeMaterials.DataSource = dtGAMaterials;
            gvGeneralAndAdministrativeMaterials.DataBind();

            // dtBillDetail = HealthCamphData.Tables[5];
            //// gvHealthCampBillingDetails.DataSource = dtBillDetail;
            //// gvHealthCampBillingDetails.DataBind();

            // dtAttachDocuments = HealthCamphData.Tables[6];
            //// gvUploadDocuments.DataSource = dtAttachDocuments;
            //// gvUploadDocuments.DataBind();
            objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
            dtBillData = HealthCamphData.Tables[5];
            //status = Convert.ToString(HealthCamphData.Tables[6].Rows[0]["APPROVE_TIME"]);
            if (dtBillData.Rows.Count > 0)
            {
                txtappamount.Text = dtBillData.Rows[0]["BILL_AMOUNT"].ToString();
                txtappinwords.Value = dtBillData.Rows[0]["BILL_AMOUNT_word"].ToString();
            }
            dtBillDetail = HealthCamphData.Tables[6];
            if (dtBillDetail.Rows.Count > 0)
            {
                status = Convert.ToString(dtBillDetail.Rows[0]["APPROVE_TIME"]);
            }
            //currentstatus = objHealthCampBillRequestBAL.Getststuswithreff(refno,hid);
            if (objHealthCampScheduleHistoryBAL.getMaxHid(refno).Equals(Convert.ToInt32(hid)) && status.ToString() == "" && entitytype.Equals("H"))
            {
                btnSubmitHealthCampClaims.Visible = true;
                if (status.ToString() == "" && !objHealthCampBillRequestBAL.IsinIndenttable(hid, refno))
                {
                    btnSubmitHealthCampClaims.Text = "Save";
                }
                else
                {
                    btnSubmitHealthCampClaims.Text = "UpDate";
                }
            }
            else
            {
                btnSubmitHealthCampClaims.Visible = false;
            }
            HyperLinkRefNo.NavigateUrl = "HealthCampIndent.aspx?REFNO=" + refno + "&HID=" + objHealthCampScheduleHistoryBAL.getMaxHid(refno);
            ViewState["LabEquipmentDt"] = dtEquipment;
            ViewState["DrugListDt"] = dtDrugList;
            ViewState["PromotionalDt"] = dtPromotionalMaterials;
            ViewState["AdministrativeMaterials"] = dtGAMaterials;
        }
        finally
        {
            if (HealthCamphData != null) HealthCamphData.Dispose();
            //if (dtFunctionary != null) dtFunctionary.Dispose();
            // if (dtSpeaciality != null) dtSpeaciality.Dispose();
            // if (dtSpecialists != null) dtSpecialists.Dispose();
            // if (dtOtherStaff != null) dtOtherStaff.Dispose();
            if (dtEquipment != null) dtEquipment.Dispose();
            if (dtDrugList != null) dtDrugList.Dispose();
            if (dtPromotionalMaterials != null) dtPromotionalMaterials.Dispose();
            if (dtGAMaterials != null) dtGAMaterials.Dispose();
            // if (dtAttachDocuments != null) dtAttachDocuments.Dispose();
            if (dtBillData != null) dtBillData.Dispose();
        }
    }


    #region DrugLIst
    private void FillGenericDDL(string entitycode)
    {
        //string entitycode = Convert.ToString(Session["entitycode"]);
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        DataTable zonedt = null;
        try
        {
            if (Cache["HCCampGenericName"] == null)
            {
                objHealthCampBillRequestBAL.FillGenericDDL(entitycode);
            }
            zonedt = (DataTable)Cache["HCCampGenericName"];
            ddlBrandName.DataSource = zonedt;
            ddlBrandName.DataTextField = Convert.ToString(zonedt.Columns[1]);
            ddlBrandName.DataValueField = Convert.ToString(zonedt.Columns[0]);
            ddlBrandName.DataBind();

            ddlBrandName.Items.Insert(0, new ListItem("Select Brand Name", "0"));
            ddlBrandName.Items[0].Value = "0";
        }
        finally
        {
            objHealthCampBillRequestBAL = null;
        }
    }

    private Boolean validateDrugListFields()
    {
        Boolean isvalidate = true;
        //double num;
        if (ddlBrandName.SelectedIndex == 0)
        {
            lblDrugList.Text = "Select Brand Name";
            ddlBrandName.Focus();
            isvalidate = false;
        }
        else if (txtStrength.Text.Trim().Length == 0)
        {
            lblDrugList.Text = "Enter Drug List Strength value";
            txtStrength.Focus();
            isvalidate = false;
        }
        //else if ((!double.TryParse(txtStrength.Text.Trim(), out num)))
        //{
        //    lblDrugList.Text = "Please Enter Strength value In Numbers!!";
        //    return false;
        //}
        else if (txtQuantity.Text.Trim().Length == 0)
        {
            lblDrugList.Text = "Enter Drug List Quantity value";
            txtQuantity.Focus();
            isvalidate = false;
        }
        //else if ((!double.TryParse(txtQuantity.Text.Trim(), out num)))
        //{
        //    lblDrugList.Text = "Please Enter Quantity value In Numbers!!";
        //    return false;
        //}
        return isvalidate;
    }
    #endregion

    #region LAB EQUIPMENT
    private void FillLabEquipmentItemName(string entitycode)
    {
        //string entitycode = null;
        DataTable dt = null;
        try
        {
            // entitycode = Convert.ToString(Session["entitycode"]);
            objItemNameInventoryMasterBAL = new ItemNameInventoryMasterBAL();
            dt = new DataTable();
            dt = objItemNameInventoryMasterBAL.getItemNameFromItemNameInventoryMaster(entitycode, "LAB EQUIPMENT");
            if (dt.Rows.Count > 0)
            {
                ddlItemName.DataSource = dt;
                ddlItemName.DataTextField = Convert.ToString(dt.Columns["ITEM_NAME"]);
                ddlItemName.DataValueField = Convert.ToString(dt.Columns["ITEM_NAME_INVENTORY_MASTER_ID"]);
                ddlItemName.DataBind();
            }
            ddlItemName.Items.Insert(0, "Select Item Name");
            ddlItemName.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void FillLabEquipmentItemPurpose(string entitycode)
    {
        //string entitycode = null;
        DataTable dt = null;
        try
        {
            // entitycode = Convert.ToString(Session["entitycode"]);
            objPurposeNameBAL = new PurposeNameBAL();
            dt = new DataTable();
            dt = objPurposeNameBAL.GetItemPurposeInventoryMaster(entitycode, "LAB EQUIPMENT");
            if (dt.Rows.Count > 0)
            {
                ddlPurpose.DataSource = dt;
                ddlPurpose.DataTextField = Convert.ToString(dt.Columns["PURPOSE"]);
                ddlPurpose.DataValueField = Convert.ToString(dt.Columns["ITEM_PURPOSE_INVENTORY_MASTER_ID"]);
                ddlPurpose.DataBind();
            }
            ddlPurpose.Items.Insert(0, "Select Item Purpose");
            ddlPurpose.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private Boolean ValidateLabEquipment()
    {
        Boolean isvalidate = true;
        // double num;
        if (ddlItemName.SelectedIndex == 0)
        {
            lblLabEquipment.Text = "Select Lab Equipment Item Name !!";
            ddlItemName.Focus();
            isvalidate = false;
        }
        else if (ddlPurpose.SelectedIndex == 0)
        {
            lblLabEquipment.Text = "Select Lab Equipment Purpose !!";
            ddlPurpose.Focus();
            isvalidate = false;
        }
        else if (txtNos.Text.Trim().Length == 0)
        {
            lblLabEquipment.Text = "Select Number of Lab Equipment !!";
            txtNos.Focus();
            isvalidate = false;
        }
        //else if ((!double.TryParse(txtNos.Text.Trim(), out num)))
        //{
        //    lblLabEquipment.Text = "Please Enter Number of Lab Equipment In Numbers!!";
        //    txtNos.Focus();
        //    return false;
        //}
        return isvalidate;
    }

    #endregion

    #region PROMOTIONAL MATERIALS
    private void PromotionalMaterialName()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        DataTable zonedt = null;
        try
        {
            if (Cache["HCPromotionalMaterialName"] == null)
            {
                objHealthCampBillRequestBAL.PromotionalMaterialName(entitycode);
            }
            zonedt = (DataTable)Cache["HCPromotionalMaterialName"];
            ddlName.DataSource = zonedt;
            ddlName.DataTextField = Convert.ToString(zonedt.Columns[1]);
            ddlName.DataValueField = Convert.ToString(zonedt.Columns[0]);
            ddlName.DataBind();

            ddlName.Items.Insert(0, "Select Name");
            ddlName.Items[0].Value = "0";
        }
        finally
        {
            objHealthCampBillRequestBAL = null;
        }
    }

    private void PromotionalMaterialPurpoase()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        DataTable zonedt = null;
        try
        {
            if (Cache["HCPromotionalMaterialPurpoase"] == null)
            {
                objHealthCampBillRequestBAL.PromotionalMaterialPurpoase(entitycode);
            }
            zonedt = (DataTable)Cache["HCPromotionalMaterialPurpoase"];
            ddlPurposePromotional.DataSource = zonedt;
            ddlPurposePromotional.DataTextField = Convert.ToString(zonedt.Columns[1]);
            ddlPurposePromotional.DataValueField = Convert.ToString(zonedt.Columns[0]);
            ddlPurposePromotional.DataBind();

            ddlPurposePromotional.Items.Insert(0, "Select Purpose");
            ddlPurposePromotional.Items[0].Value = "0";
        }
        finally
        {
            objHealthCampBillRequestBAL = null;
        }
    }

    private void FillPromotionalMaterialItemName(string entitycode)
    {
        // string entitycode = null;
        DataTable dt = null;
        try
        {
            //entitycode = Convert.ToString(Session["entitycode"]);
            objItemNameInventoryMasterBAL = new ItemNameInventoryMasterBAL();
            dt = new DataTable();
            dt = objItemNameInventoryMasterBAL.getItemNameFromItemNameInventoryMaster(entitycode, "PROMOTIONAL MATERIALS");
            if (dt.Rows.Count > 0)
            {
                ddlName.DataSource = dt;
                ddlName.DataTextField = Convert.ToString(dt.Columns["ITEM_NAME"]);
                ddlName.DataValueField = Convert.ToString(dt.Columns["ITEM_NAME_INVENTORY_MASTER_ID"]);
                ddlName.DataBind();
            }
            ddlName.Items.Insert(0, "Select Item Name");
            ddlName.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void FillPromotionalMaterialItemPurpose(string entitycode)
    {
        //string entitycode = null;
        DataTable dt = null;
        try
        {
            //entitycode = Convert.ToString(Session["entitycode"]);
            objPurposeNameBAL = new PurposeNameBAL();
            dt = new DataTable();
            dt = objPurposeNameBAL.GetItemPurposeInventoryMaster(entitycode, "PROMOTIONAL MATERIALS");
            if (dt.Rows.Count > 0)
            {
                ddlPurposePromotional.DataSource = dt;
                ddlPurposePromotional.DataTextField = Convert.ToString(dt.Columns["PURPOSE"]);
                ddlPurposePromotional.DataValueField = Convert.ToString(dt.Columns["ITEM_PURPOSE_INVENTORY_MASTER_ID"]);
                ddlPurposePromotional.DataBind();
            }
            ddlPurposePromotional.Items.Insert(0, "Select Item Purpose");
            ddlPurposePromotional.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private Boolean validatePromotionalMaterialsField()
    {
        Boolean isvalidate = true;
        double num;
        if (ddlName.SelectedIndex == 0)
        {
            lblPromotionalMaterials.Text = "Select Promotional Materials Name";
            ddlName.Focus();
            isvalidate = false;
        }
        else if (ddlPurposePromotional.SelectedIndex == 0)
        {
            lblPromotionalMaterials.Text = "Select Promotional Materials Purpose";
            ddlPurposePromotional.Focus();
            isvalidate = false;
        }
        else if (txtNosPromotional.Text.Length == 0)
        {
            lblPromotionalMaterials.Text = "Select Promotional Materials Quantity";
            txtNosPromotional.Focus();
            isvalidate = false;
        }
        //else if ((!double.TryParse(txtNosPromotional.Text.Trim(), out num)))
        //{
        //    lblPromotionalMaterials.Text = "Please Enter Promotional Materials Quantity In Numbers!!";
        //    txtNosPromotional.Focus();
        //    return false;
        //}
        return isvalidate;
    }
    #endregion

    #region  GENERAL AND ADMINISTRATIVE
    private void AdministrativeMaterialName()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        DataTable zonedt = null;
        try
        {
            if (Cache["HCAdministrativeMaterialName"] == null)
            {
                objHealthCampBillRequestBAL.AdministrativeMaterialName(entitycode);
            }
            zonedt = (DataTable)Cache["HCAdministrativeMaterialName"];
            ddlNameAdministrativeMaterials.DataSource = zonedt;
            ddlNameAdministrativeMaterials.DataTextField = Convert.ToString(zonedt.Columns[1]);
            ddlNameAdministrativeMaterials.DataValueField = Convert.ToString(zonedt.Columns[0]);
            ddlNameAdministrativeMaterials.DataBind();

            ddlNameAdministrativeMaterials.Items.Insert(0, "Select Name");
            ddlNameAdministrativeMaterials.Items[0].Value = "0";
        }
        finally
        {
            objHealthCampBillRequestBAL = null;
        }
    }

    private void AdministrativeMaterialPurpoase()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        DataTable zonedt = null;
        try
        {
            if (Cache["HCAdministrativeMaterialPurpoase"] == null)
            {
                objHealthCampBillRequestBAL.AdministrativeMaterialPurpoase(entitycode);
            }
            zonedt = (DataTable)Cache["HCAdministrativeMaterialPurpoase"];
            ddlPurposeAdministrativeMaterials.DataSource = zonedt;
            ddlPurposeAdministrativeMaterials.DataTextField = Convert.ToString(zonedt.Columns[1]);
            ddlPurposeAdministrativeMaterials.DataValueField = Convert.ToString(zonedt.Columns[0]);
            ddlPurposeAdministrativeMaterials.DataBind();

            ddlPurposeAdministrativeMaterials.Items.Insert(0, "Select Purpose");
            ddlPurposeAdministrativeMaterials.Items[0].Value = "0";
        }
        finally
        {
            objHealthCampBillRequestBAL = null;
        }
    }

    private void FillGeneralAndAdministrativeItemName(string entitycode)
    {
        //string entitycode = null;
        DataTable dt = null;
        try
        {
            //entitycode = Convert.ToString(Session["entitycode"]);
            objItemNameInventoryMasterBAL = new ItemNameInventoryMasterBAL();
            dt = new DataTable();
            dt = objItemNameInventoryMasterBAL.getItemNameFromItemNameInventoryMaster(entitycode, "GENERAL AND ADMINISTRATIVE");
            if (dt.Rows.Count > 0)
            {
                ddlNameAdministrativeMaterials.DataSource = dt;
                ddlNameAdministrativeMaterials.DataTextField = Convert.ToString(dt.Columns["ITEM_NAME"]);
                ddlNameAdministrativeMaterials.DataValueField = Convert.ToString(dt.Columns["ITEM_NAME_INVENTORY_MASTER_ID"]);
                ddlNameAdministrativeMaterials.DataBind();
            }
            ddlNameAdministrativeMaterials.Items.Insert(0, "Select Item Name");
            ddlNameAdministrativeMaterials.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void FillGeneralAndAdministrativeItemPurpose(string entitycode)
    {
        //string entitycode = null;
        DataTable dt = null;
        try
        {
            // entitycode = Convert.ToString(Session["entitycode"]);
            objPurposeNameBAL = new PurposeNameBAL();
            dt = new DataTable();
            dt = objPurposeNameBAL.GetItemPurposeInventoryMaster(entitycode, "GENERAL AND ADMINISTRATIVE");
            if (dt.Rows.Count > 0)
            {
                ddlPurposeAdministrativeMaterials.DataSource = dt;
                ddlPurposeAdministrativeMaterials.DataTextField = Convert.ToString(dt.Columns["PURPOSE"]);
                ddlPurposeAdministrativeMaterials.DataValueField = Convert.ToString(dt.Columns["ITEM_PURPOSE_INVENTORY_MASTER_ID"]);
                ddlPurposeAdministrativeMaterials.DataBind();
            }
            ddlPurposeAdministrativeMaterials.Items.Insert(0, "Select Item Purpose");
            ddlPurposeAdministrativeMaterials.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private Boolean validateGeneralAdminFields()
    {
        Boolean isvalidate = true;
        //  double num;
        if (ddlNameAdministrativeMaterials.SelectedIndex == 0)
        {
            lblAdministrativeMaterials.Text = "Select General and Administrative Materials Name";
            ddlNameAdministrativeMaterials.Focus();
            isvalidate = false;
        }
        else if (ddlPurposeAdministrativeMaterials.SelectedIndex == 0)
        {
            lblAdministrativeMaterials.Text = "Select General and Administrative Materials Purpose";
            ddlPurposeAdministrativeMaterials.Focus();
            isvalidate = false;
        }
        else if (txtPurposeAdministrativeMaterials.Text.Trim().Length == 0)
        {
            lblAdministrativeMaterials.Text = "Enter General And Administrative Materials Quantity";
            txtPurposeAdministrativeMaterials.Focus();
            isvalidate = false;
        }
        //else if ((!double.TryParse(txtPurposeAdministrativeMaterials.Text.Trim(), out num)))
        //{
        //    lblAdministrativeMaterials.Text = "Please Enter General And Administrative Materials Quantity In Numbers!!";
        //    txtPurposeAdministrativeMaterials.Focus();
        //    return false;
        //}
        return isvalidate;
    }

    #endregion
    #endregion
}
