using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.IO;

public partial class CGHS_HealthCampBillRequest : System.Web.UI.Page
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
    HealthCampsBAL objHealthCampsBAL = null;
    HCBillDetailBO objHCBillDetailBO = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        string refno = "";
        string Hid = "";
        string ProviderCode = "";
        bool isindent = false;
        string logOutURL = "~/hConnect/SessionExpiredhCon.htm";
        try
        {
            objHelperBAL = new HelperBAL();
            objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();

            txtappamount.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            txtNos.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            txtNosPromotional.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            txtPurposeAdministrativeMaterials.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            txtappamount.Attributes.Add("OnPaste", "javascript:return false;");
            txtNos.Attributes.Add("OnPaste", "javascript:return false;");
            txtNosPromotional.Attributes.Add("OnPaste", "javascript:return false;");
            txtPurposeAdministrativeMaterials.Attributes.Add("OnPaste", "javascript:return false;");

            if (Session["userid"] == null)
            {
                Response.Redirect(logOutURL);
            }
            else
            {
                if (!IsPostBack)
                {
                    ViewState["ISINDENT"] = isindent;
                    string entitytype = Convert.ToString(Session["entitytype"]);
                    string userrole = Convert.ToString(Session["userRole"]);
                    string userid = Convert.ToString(Session["userid"]);
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    if (userrole.Contains("CampCoordinator"))
                    {
                        getStatus();
                        if (Convert.ToString(Request.QueryString["REFNO"]) != null)
                        {
                            refno = Convert.ToString(Request.QueryString["REFNO"]);
                            string hid = Convert.ToString(Request.QueryString["HID"]);
                            if (refno.Length > 3 && refno.Length < 31)
                            {
                                LBLRefNo.Text = refno;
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
                                    }
                                    else
                                    {
                                        ProviderCode = objHealthCampBillRequestBAL.GetHospcode(refno, entitycode);
                                    }

                                        GetHCIndentBillINfo(refno, ProviderCode);
                                        getcampdetail(refno);
                                }
                                double lockval = 15;
                                string cachkey = "HealthCampLockHospBill_" + refno + userrole;
                                if (Cache[cachkey] == null)
                                {
                                    Cache.Insert(cachkey, userid, null, DateTime.Now.AddMinutes(lockval), TimeSpan.Zero);
                                    BtnUnlock.Visible = true;
                                }
                                else
                                {
                                    string lockedby = Convert.ToString(Cache[cachkey]);
                                    if (lockedby != userid)
                                    {
                                        LblLockedBy.Text = "Locked By: " + lockedby;
                                        BtnUnlock.Visible = false;
                                        btnSubmitHealthCampClaims.Visible = false;
                                    }
                                    else
                                    {
                                        BtnUnlock.Visible = true;
                                    }
                                    lockedby = null;
                                }
                                userid = null;
                                cachkey = null;

                            }
                            else
                            {
                                Session["msg"] = "Invalid Ref No.";
                                Server.Transfer("HealthCampBillInbox.aspx", false);
                            }
                        }
                        else
                        {
                            Session["msg"] = "Invalid Ref No.";
                            Server.Transfer("HealthCampBillInbox.aspx", false);
                        }
                        FillLabEquipmentItemName();
                        FillPromotionalMaterialItemName();
                        FillGeneralAndAdministrativeItemName();

                        FillLabEquipmentItemPurpose();
                        FillPromotionalMaterialItemPurpose();
                        FillGeneralAndAdministrativeItemPurpose();
                        FillGenericDDL();
                        ddlGenericName.Items.Insert(0, "Generic Name");
                        ddlClass.Items.Insert(0, "Class");
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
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

    protected void gvLabEquipment_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        DataTable dt = new DataTable();

        try
        {
            lblLabEquipment.Text = "";
            ddlItemName.ClearSelection();
            ddlItemName.Items.FindByText(gvLabEquipment.Rows[e.RowIndex].Cells[0].Text).Selected = true;
            ddlPurpose.ClearSelection();
            ddlPurpose.Items.FindByText(gvLabEquipment.Rows[e.RowIndex].Cells[1].Text).Selected = true;
            txtNos.Text = gvLabEquipment.Rows[e.RowIndex].Cells[2].Text;

            dt = (DataTable)ViewState["LabEquipmentDt"];
            if (dt.Rows.Count > 0)
            {
                dt.Rows.RemoveAt(e.RowIndex);
                ViewState["LabEquipmentDt"] = dt;
                gvLabEquipment.DataSource = dt;
                gvLabEquipment.DataBind();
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

    protected void gvLabEquipment_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = (DataTable)ViewState["LabEquipmentDt"];
            if (dt.Rows.Count > 0)
            {
                dt.Rows.RemoveAt(e.RowIndex);
                gvLabEquipment.DataSource = dt;
                gvLabEquipment.DataBind();
                ViewState["LabEquipmentDt"] = dt;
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
            if (dt != null) { dt.Dispose(); }
        }
    }

    protected void gvPromotionalMaterials_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        DataTable dt = new DataTable();
        try
        {
            lblPromotionalMaterials.Text = "";
            ddlName.ClearSelection();
            ddlName.Items.FindByText(gvPromotionalMaterials.Rows[e.RowIndex].Cells[0].Text).Selected = true;
            ddlPurposePromotional.ClearSelection();
            ddlPurposePromotional.Items.FindByText(gvPromotionalMaterials.Rows[e.RowIndex].Cells[1].Text).Selected = true;
            txtNosPromotional.Text = gvPromotionalMaterials.Rows[e.RowIndex].Cells[2].Text;

            dt = (DataTable)ViewState["PromotionalDt"];
            if (dt.Rows.Count > 0)
            {
                dt.Rows.RemoveAt(e.RowIndex);
                ViewState["PromotionalDt"] = dt;
                gvPromotionalMaterials.DataSource = dt;
                gvPromotionalMaterials.DataBind();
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
            if (dt != null) { dt.Dispose(); }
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

    protected void gvSpecialities_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        objHCScheduleNewBAL = new HCScheduleNewBAL();
        DataTable dt = null;
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chk1 = e.Row.FindControl("chkSpeciality1") as CheckBox;
                CheckBox chk2 = e.Row.FindControl("chkSpeciality2") as CheckBox;
                CheckBox chk3 = e.Row.FindControl("chkSpeciality3") as CheckBox;
                CheckBox chk4 = e.Row.FindControl("chkSpeciality4") as CheckBox;
                if (e.Row.Cells[1].Text.Length < 1 || e.Row.Cells[1].Text == "&nbsp;")
                {
                    e.Row.Cells[0].Visible = false;
                    e.Row.Cells[1].Visible = false;
                }
                else
                {
                    e.Row.Cells[0].Visible = true;
                    e.Row.Cells[1].Visible = true;
                }
                if (e.Row.Cells[3].Text.Length < 1 || e.Row.Cells[3].Text == "&nbsp;")
                {
                    e.Row.Cells[2].Visible = false;
                    e.Row.Cells[3].Visible = false;
                }
                else
                {
                    e.Row.Cells[2].Visible = true;
                    e.Row.Cells[3].Visible = true;
                }
                if (e.Row.Cells[5].Text.Length < 1 || e.Row.Cells[5].Text == "&nbsp;")
                {
                    e.Row.Cells[4].Visible = false;
                    e.Row.Cells[5].Visible = false;
                }
                else
                {
                    e.Row.Cells[4].Visible = true;
                    e.Row.Cells[5].Visible = true;
                }
                if (e.Row.Cells[7].Text.Length < 1 || e.Row.Cells[7].Text == "&nbsp;")
                {
                    e.Row.Cells[6].Visible = false;
                    e.Row.Cells[7].Visible = false;
                }
                else
                {
                    e.Row.Cells[6].Visible = true;
                    e.Row.Cells[7].Visible = true;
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

    protected void gvHealthCampBillingDetails_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            long amount = 0;
            long tot_amount = 0;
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
                TxtBillAmt.Attributes.Add("OnPaste", "javascript:return false;");

                if (TxtBillAmt.Text.Trim().Length > 0)
                {
                    if (Int64.TryParse(TxtBillAmt.Text.Trim(), out amount))
                    {
                        tot_amount = (txtappamount.Text.Trim().Length > 0) ? Convert.ToInt64(txtappamount.Text.Trim()) : 0;
                        tot_amount = tot_amount + amount;
                        txtappamount.Text = Convert.ToString(tot_amount);
                        tot_amount = 0;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            lblHealthCampBillingDetails.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblHealthCampBillingDetails.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }

    }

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
                ddlGenericName.ClearSelection();
                ddlBrandName.SelectedIndex = 0;
                ddlClass.SelectedIndex = 0;
                ddlClass.ClearSelection();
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
            if (dt != null) { dt.Dispose(); }
        }
    }

    protected void gvDrugList_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        DataTable dt = new DataTable();
        try
        {
            lblDrugList.Text = "";
            ddlBrandName.ClearSelection();
            ddlBrandName.Items.FindByText(gvDrugList.Rows[e.RowIndex].Cells[0].Text).Selected = true;
           ddlGenericName.ClearSelection();
           // ddlGenericName.Items.FindByText(gvDrugList.Rows[e.RowIndex].Cells[1].Text).Selected = true;
            //ddlClass.Items.FindByText(gvDrugList.Rows[e.RowIndex].Cells[2].Text).Selected = true;
            ddlGenericName.Items.Add(gvDrugList.Rows[e.RowIndex].Cells[1].Text);
            ddlGenericName.Items.FindByText(gvDrugList.Rows[e.RowIndex].Cells[1].Text).Selected = true;
            ddlClass.ClearSelection();
            ddlClass.Items.Add(gvDrugList.Rows[e.RowIndex].Cells[2].Text);
            ddlClass.Items.FindByText(gvDrugList.Rows[e.RowIndex].Cells[2].Text).Selected = true;
            txtStrength.Text = gvDrugList.Rows[e.RowIndex].Cells[3].Text;
            txtQuantity.Text = gvDrugList.Rows[e.RowIndex].Cells[4].Text;

            dt = (DataTable)ViewState["DrugListDt"];
            if (dt.Rows.Count > 0)
            {
                dt.Rows.RemoveAt(e.RowIndex);
                ViewState["DrugListDt"] = dt;
                gvDrugList.DataSource = dt;
                gvDrugList.DataBind();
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
            if (dt != null) { dt.Dispose(); }
        }
    }

    protected void btnAdministrativeMaterials_Click(object sender, EventArgs e)
    {
        if (validateGeneralAdminFields())
        {
            DataTable gridDt = null;
            DataRow dr = null;

            try
            {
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
                lblGeneralAndAdminMaterials.Text = "General Administrative Materials Added For Name:" + name + " And Purpose :" + purpose + "!!";
            }
            catch (HttpException ex)
            {
                lblGeneralAndAdminMaterials.Text = "There seems to be an HttpException. Please inform the IT Team!!";
            }
            catch (Exception ex)
            {
                lblGeneralAndAdminMaterials.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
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
                lblGeneralAndAdminMaterials.Text = "Selected Item has been Deleted";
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

    protected void gvGeneralAndAdministrativeMaterials_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        DataTable dt = new DataTable();
        try
        {
            lblPromotionalMaterials.Text = "";
            ddlNameAdministrativeMaterials.ClearSelection();
            ddlNameAdministrativeMaterials.Items.FindByText(gvGeneralAndAdministrativeMaterials.Rows[e.RowIndex].Cells[0].Text).Selected = true;
            ddlPurposeAdministrativeMaterials.ClearSelection();
            ddlPurposeAdministrativeMaterials.Items.FindByText(gvGeneralAndAdministrativeMaterials.Rows[e.RowIndex].Cells[1].Text).Selected = true;
            txtPurposeAdministrativeMaterials.Text = gvGeneralAndAdministrativeMaterials.Rows[e.RowIndex].Cells[2].Text;

            dt = (DataTable)ViewState["AdministrativeMaterials"];
            if (dt.Rows.Count > 0)
            {
                dt.Rows.RemoveAt(e.RowIndex);
                ViewState["AdministrativeMaterials"] = dt;
                gvGeneralAndAdministrativeMaterials.DataSource = dt;
                gvGeneralAndAdministrativeMaterials.DataBind();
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
            if (dt != null) { dt.Dispose(); }
        }
    }

    protected void GV_Functionary_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
          //  string refno = Convert.ToString(Request.QueryString["REFNO"]);
          //  string hid = Convert.ToString(Request.QueryString["HID"]);
            if (e.Row.RowType == DataControlRowType.DataRow)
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
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    protected void gvSpecialist_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
          //  string refno = Convert.ToString(Request.QueryString["REFNO"]);
         //   string hid = Convert.ToString(Request.QueryString["HID"]);
            if (e.Row.RowType == DataControlRowType.DataRow)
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
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    protected void gvOtherStaffDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
           // string refno = Convert.ToString(Request.QueryString["REFNO"]);
           // string hid = Convert.ToString(Request.QueryString["HID"]);

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chkSelFac = (CheckBox)e.Row.FindControl("chkSelect");

                if (chkSelFac.ToolTip != "")
                {
                    chkSelFac.Checked = true;
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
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

            #region 2.SPECIALITIES

            //dtSpecialities = new DataTable();
            //dtSpecialities.Columns.Add("SPECIALIST_ID");

            //foreach (GridViewRow row in gvSpecialities.Rows)
            //{
            //    CheckBox chkSpec1 = ((CheckBox)row.FindControl("chkSpeciality1"));
            //    CheckBox chkSpec2 = ((CheckBox)row.FindControl("chkSpeciality2"));
            //    if (chkSpec1.Checked)
            //    {
            //        DataRow dRow1 = dtSpecialities.NewRow();
            //        dRow1["SPECIALIST_ID"] = chkSpec1.ToolTip.ToString();
            //        dtSpecialities.Rows.Add(dRow1);
            //    }
            //    if (chkSpec2.Checked)
            //    {
            //        DataRow dRow2 = dtSpecialities.NewRow();
            //        dRow2["SPECIALIST_ID"] = chkSpec2.ToolTip.ToString();
            //        dtSpecialities.Rows.Add(dRow2);
            //    }
            //}
            #endregion

            #region 3.SPECIALISTS DETAILS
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
                    ViewState["Specialistrow"] = "1";
                }

            }
            #endregion

            #region 4.OTHER STAFF DETAILS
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

            #region 5.LAB EQUIPMENT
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

            #region 6.DRUG LIST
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

            #region 7.PROMOTIONAL MATERIALDS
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

            #region 8.GENERAL AND ADMINISTRATIVE MATERIALS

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

            #region 9.HEALTH CAMP BILLING DETAILS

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
                        ViewState["BillRow"]="1";
                    }

                }
            }

            #endregion

            #region 10.UPLOAD DOCUMENTS
            dtUpoadDoc = new DataTable();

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
                    strfilename = "HC_Bill_" + chargetypeid + "_" + refno;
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
            objHCBillDetailBO.HOSP_CODE = Convert.ToString(Session["entitycode"]);
            objHCBillDetailBO.SUMBIT_STATUS = DdlStatus.SelectedItem.Text;
            objHCBillDetailBO.SUMBIT_BY = Convert.ToString(Session["userid"]);

            objHCBillDetailBO.PROVIDER_REMARKS = txtProviderRemarks.Text.Trim();
            if (txtappamount.Text.Length > 0)
            {
                billamount = Convert.ToDouble(txtappamount.Text);
            }
            objHCBillDetailBO.TOTAL_BILL_AMOUNT = billamount;
            if (FinalValidation())
            {
                objHealthCampBillRequestBAL.InsertHcBillRequest(dtFunctionary, dtSpecialist, dtOtherStaff, dtLabEquipmentId, dtDrugListId, dtPromotionalId, dtGenAdministrativeId, dtHcBillDetails, dtUpoadDoc, objHCBillDetailBO);

                Session["msg"] = "Health Camp Claim\\Bill request has been " + DdlStatus.SelectedItem.Text + " for Refno:" + objHCBillDetailBO.REFNO;
                Response.Redirect("HealthCampHospBillInbox.aspx");
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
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

    protected void BtnUnlock_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            string refno = Convert.ToString(Request.QueryString["refno"]);
            string cachkey = "HealthCampLockHospBill_" + refno + userrole;
            Cache.Remove(cachkey);
            Session["msg"] = "Health Camp for Ref No: " + refno + " has been Unlocked !! ";
            Response.Redirect("~/CGHS/HealthCampHospBillInbox.aspx");
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }
    #endregion

    #region PRIVATE Methods
    private void getStatus()
    {
        DataTable dt = null;
        string userrole = string.Empty;
        try
        {
            userrole = Convert.ToString(Session["userRole"]);
            objHealthCampsBAL = new HealthCampsBAL();
            dt = new DataTable();
            dt = objHealthCampsBAL.GetStatus(userrole, "BILL");
            if (dt.Rows.Count > 0)
            {
                DdlStatus.DataTextField = dt.Columns["STATUS_DETAIL"].ToString();
                DdlStatus.DataValueField = dt.Columns["STATUS_CODE"].ToString();
                DdlStatus.DataSource = dt;
                DdlStatus.DataBind();
            }
            DdlStatus.Items.Insert(0, new ListItem("Select Status", "0"));
            DdlStatus.SelectedIndex = 0;
        }
        finally
        {

        }
    }

    //private void GetFunctionaryDetails(string ProviderCode,string refno, string hid)
    //{
    //    DataTable dt = null;
    //    //string entityCode = "";
    //    string pkgtpaId = "";
    //    string sql = "";
    //    objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
    //    try
    //    {
    //        dt = objHealthCampBillRequestBAL.GetFunctionaryDetails(ProviderCode, refno, hid);
    //        ViewState["FunctionaryDt"] = dt;
    //        GV_Functionary.DataSource = dt;
    //        GV_Functionary.DataBind();
    //    }
    //    finally
    //    {
    //        objHealthCampBillRequestBAL = null;
    //        if (dt != null)
    //            dt.Dispose();
    //    }
    //}

    private void GetSpecialities(string Refno)
    {
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        DataTable SDt = null;
        DataTable dt = new DataTable();
        try
        {
            SDt = new DataTable();
            SDt = objHealthCampBillRequestBAL.GetHospSpeciality(Refno);
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("SPECIALITYID1", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITY1", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITYID2", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITY2", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITYID3", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITY3", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITYID4", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITY4", typeof(string)));
            if (SDt.Rows.Count > 0)
            {
                int k = 0;
                for (int i = 0; i <= 7; i++)
                {
                    dr = dt.NewRow();
                    dr["SPECIALITYID1"] = "";
                    dr["SPECIALITY1"] = "";
                    dr["SPECIALITYID2"] = "";
                    dr["SPECIALITY2"] = "";
                    dr["SPECIALITYID3"] = "";
                    dr["SPECIALITY3"] = "";
                    dr["SPECIALITYID4"] = "";
                    dr["SPECIALITY4"] = "";
                    dt.Rows.Add(dr);
                    int indx = 0;
                    for (int j = 0; j < 8; j++)
                    {
                        if (k >= SDt.Rows.Count)
                        {
                            break;
                        }
                        else
                        {
                            dt.Rows[i][indx] = SDt.Rows[k]["SPECIALITY_ID"].ToString().Replace("&amp;", "");
                            dt.Rows[i][indx + 1] = SDt.Rows[k]["SPECIALITYNAME"].ToString().Replace("&amp;", "");
                            indx = indx + 2;
                            k++;
                        }
                    }
                    if (k >= SDt.Rows.Count)
                    {
                        break;
                    }
                }
            }
            gvSpecialities.Columns[0].Visible = true;
            gvSpecialities.Columns[1].Visible = true;
            gvSpecialities.Columns[2].Visible = true;
            gvSpecialities.Columns[3].Visible = true;
            gvSpecialities.Columns[4].Visible = true;
            gvSpecialities.Columns[5].Visible = true;
            gvSpecialities.Columns[6].Visible = true;
            gvSpecialities.Columns[7].Visible = true;

            gvSpecialities.DataSource = dt;
            gvSpecialities.DataBind();
            foreach (GridViewRow Gr in gvSpecialities.Rows)
            {
                CheckBox chk1 = Gr.FindControl("chkSpeciality1") as CheckBox;
                CheckBox chk2 = Gr.FindControl("chkSpeciality2") as CheckBox;
                CheckBox chk3 = Gr.FindControl("chkSpeciality3") as CheckBox;
                CheckBox chk4 = Gr.FindControl("chkSpeciality4") as CheckBox;
                chk1.Checked = true;
                chk2.Checked = true;
                chk3.Checked = true;
                chk4.Checked = true;
                //int Gc = gvSpecialities.Rows.Count;
                for (int d = 0; d < gvSpecialities.Rows.Count; d++)
                {
                    for (int h = 1; h < 8; h++)
                    {
                        if (Gr.Cells[h].Text.Length < 0)
                        {
                            Gr.Cells[h].Visible = false;
                        }
                        h++;
                    }
                    d++;
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            if (SDt != null)
            {
                SDt.Dispose();
            }
            objHealthCampBillRequestBAL = null;
        }
    }

    //private void FillEmpSpecialistInfoGrid(string PROVIDER_CODE)
    //{
    //    DataTable dt = null;
    //    objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
    //    try
    //    {
    //        dt = new DataTable();
    //        dt = objHealthCampBillRequestBAL.FillEmpStaffInfoGrid(PROVIDER_CODE);
    //        ViewState["SpecialistDetails"] = dt;
    //        gvSpecialist.DataSource = dt;
    //        gvSpecialist.DataBind();
    //    }
    //    finally
    //    {
    //        if (dt != null)
    //        {
    //            dt.Dispose();
    //        }
    //    }
    //}

    //private void FillgvOtherStaffDetails(string EntityCode)
    //{
    //    DataTable dt = null;
    //    objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
    //    try
    //    {
    //        dt = new DataTable();
    //        dt = objHealthCampBillRequestBAL.FillOtherStaffDetails(EntityCode);
    //        ViewState["SpecialistDetails"] = dt;
    //        gvOtherStaffDetails.DataSource = dt;
    //        gvOtherStaffDetails.DataBind();
    //    }
    //    catch (Exception ex)
    //    {

    //    }
    //    finally
    //    {
    //        if (dt != null)
    //        {
    //            dt.Dispose();
    //        }
    //    }
    //}

    private void FillPurposetype()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        objHCScheduleNewBAL = new HCScheduleNewBAL();
        DataTable zonedt = null;
        try
        {
            if (Cache["HCCampType"] == null)
            {
                //objHCScheduleNewBAL.GetHCType(entitycode);
                //objHCScheduleNewBAL.GetHCType("DEMOTPA");
            }
            zonedt = (DataTable)Cache["HCCampType"];
            ddlPurpose.DataSource = zonedt;
            ddlPurpose.DataTextField = Convert.ToString(zonedt.Columns[1]);
            ddlPurpose.DataValueField = Convert.ToString(zonedt.Columns[0]);
            ddlPurpose.DataBind();

            ddlPurpose.Items.Insert(0, "Select Camp Type/Purpose");
            ddlPurpose.Items[0].Value = "0";
        }
        finally
        {
            objHCScheduleNewBAL = null;
        }
    }

    //private void GetHCBillingDetails1(string refno, string entitycode)
    //{
    //    objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
    //    DataTable dt = null;
    //    try
    //    {
    //        dt = new DataTable();
    //        dt = objHealthCampBillRequestBAL.GetHCBillingDetails1(refno, entitycode);
    //        gvHealthCampBillingDetails.DataSource = dt;
    //        gvHealthCampBillingDetails.DataBind();
    //    }
    //    finally
    //    {
    //        objHealthCampBillRequestBAL = null;
    //        if (dt != null)
    //        {
    //            dt.Dispose();
    //        }
    //    }
    //}

    //private void GetHCBillingUploadFilesDetail1(string refno, string entitycode)
    //{
    //    objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
    //    DataTable dt = null;
    //    try
    //    {
    //        dt = new DataTable();
    //        dt = objHealthCampBillRequestBAL.GetHCBillingUploadFilesDetail1(refno, entitycode);
    //        gvUploadDocuments.DataSource = dt;
    //        gvUploadDocuments.DataBind();
    //    }
    //    finally
    //    {
    //        objHealthCampBillRequestBAL = null;
    //        if (dt != null)
    //        {
    //            dt.Dispose();
    //        }
    //    }
    //}

    private void GetHCIndentBillINfo(string refno,string providercode)
    {
        DataSet HealthCamphData = null;
        DataTable dtFunctionary = null;
        DataTable dtSpeaciality = null;
        DataTable dtSpecialists = null;
        DataTable dtOtherStaff = null;
        DataTable dtEquipment = null;
        DataTable dtDrugList = null;
        DataTable dtPromotionalMaterials = null;
        DataTable dtGAMaterials = null;
        DataTable dtAttachDocuments = null;
        DataTable dtBillDetail = null;
        DataTable dtuploadfile = null;
        DataTable dtBillData = null;
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        try
        {
            HealthCamphData = new DataSet();
            dtFunctionary = new DataTable();
            dtSpeaciality = new DataTable();
            dtSpecialists = new DataTable();
            dtOtherStaff = new DataTable();
            dtEquipment = new DataTable();
            dtDrugList = new DataTable();
            dtPromotionalMaterials = new DataTable();
            dtGAMaterials = new DataTable();
            dtAttachDocuments = new DataTable();
            dtBillDetail = new DataTable();
            dtBillData = new DataTable();

            HealthCamphData = objHealthCampBillRequestBAL.GetHCIndentBillINfo(refno, providercode);

            dtFunctionary = HealthCamphData.Tables[0];
            if (dtFunctionary.Rows.Count < 1)
            {
                LblFunctionarymsg.Text = "There Are No Functionary Details !!";
            }
            GV_Functionary.DataSource = dtFunctionary;
            GV_Functionary.DataBind();

            dtSpeaciality = HealthCamphData.Tables[1];
            //gvSpecialities.DataSource = dtSpeaciality;
            //gvSpecialities.DataBind();
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("SPECIALITYID1", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITY1", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITYID2", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITY2", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITYID3", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITY3", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITYID4", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITY4", typeof(string)));
            if (dtSpeaciality.Rows.Count > 0)
            {
                int k = 0;
                for (int i = 0; i <= 7; i++)
                {
                    dr = dt.NewRow();
                    dr["SPECIALITYID1"] = "";
                    dr["SPECIALITY1"] = "";
                    dr["SPECIALITYID2"] = "";
                    dr["SPECIALITY2"] = "";
                    dr["SPECIALITYID3"] = "";
                    dr["SPECIALITY3"] = "";
                    dr["SPECIALITYID4"] = "";
                    dr["SPECIALITY4"] = "";
                    dt.Rows.Add(dr);
                    int indx = 0;
                    int s = 0;
                    for (int j = 0; j < 8; j++)
                    {
                        if (k >= dtSpeaciality.Rows.Count)
                        {
                            break;
                        }
                        if (s ==4)
                        {
                            break;
                        }
                        else
                        {
                            dt.Rows[i][indx] = dtSpeaciality.Rows[k]["SPECIALITY_ID"].ToString().Replace("&amp;", "");
                            dt.Rows[i][indx + 1] = dtSpeaciality.Rows[k]["SPECIALITYNAME"].ToString().Replace("&amp;", "");
                            indx = indx + 2;
                            k++;
                            s++;
                        }
                    }
                    if (k >= dtSpeaciality.Rows.Count)
                    {
                        break;
                    }
                }
            }
            gvSpecialities.Columns[0].Visible = true;
            gvSpecialities.Columns[1].Visible = true;
            gvSpecialities.Columns[2].Visible = true;
            gvSpecialities.Columns[3].Visible = true;
            gvSpecialities.Columns[4].Visible = true;
            gvSpecialities.Columns[5].Visible = true;
            gvSpecialities.Columns[6].Visible = true;
            gvSpecialities.Columns[7].Visible = true;

            gvSpecialities.DataSource = dt;
            gvSpecialities.DataBind();
            foreach (GridViewRow Gr in gvSpecialities.Rows)
            {
                CheckBox chk1 = Gr.FindControl("chkSpeciality1") as CheckBox;
                CheckBox chk2 = Gr.FindControl("chkSpeciality2") as CheckBox;
                CheckBox chk3 = Gr.FindControl("chkSpeciality3") as CheckBox;
                CheckBox chk4 = Gr.FindControl("chkSpeciality4") as CheckBox;
                chk1.Checked = true;
                chk2.Checked = true;
                chk3.Checked = true;
                chk4.Checked = true;
                //int Gc = gvSpecialities.Rows.Count;
                for (int d = 0; d < gvSpecialities.Rows.Count; d++)
                {
                    for (int h = 1; h < 8; h++)
                    {
                        if (Gr.Cells[h].Text.Length < 0)
                        {
                            Gr.Cells[h].Visible = false;
                        }
                        h++;
                    }
                    d++;
                }
            }

            dtSpecialists = HealthCamphData.Tables[2];
            gvSpecialist.DataSource = dtSpecialists;
            gvSpecialist.DataBind();

            dtOtherStaff = HealthCamphData.Tables[3];
            gvOtherStaffDetails.DataSource = dtOtherStaff;
            gvOtherStaffDetails.DataBind();

            dtEquipment = HealthCamphData.Tables[4];
            gvLabEquipment.DataSource = dtEquipment;
            gvLabEquipment.DataBind();

            dtDrugList = HealthCamphData.Tables[5];
            gvDrugList.DataSource = dtDrugList;
            gvDrugList.DataBind();

            dtPromotionalMaterials = HealthCamphData.Tables[6];
            gvPromotionalMaterials.DataSource = dtPromotionalMaterials;
            gvPromotionalMaterials.DataBind();

            dtGAMaterials = HealthCamphData.Tables[7];
            gvGeneralAndAdministrativeMaterials.DataSource = dtGAMaterials;
            gvGeneralAndAdministrativeMaterials.DataBind();

            dtBillDetail = HealthCamphData.Tables[8];
            gvHealthCampBillingDetails.DataSource = dtBillDetail;
            gvHealthCampBillingDetails.DataBind();

            dtAttachDocuments = HealthCamphData.Tables[9];
            gvUploadDocuments.DataSource = dtAttachDocuments;
            gvUploadDocuments.DataBind();

            dtBillData = HealthCamphData.Tables[10];
            if (dtBillData.Rows.Count > 0)
            {
                string status = Convert.ToString(dtBillData.Rows[0]["CURRENT_STATUS"]);
                txtProviderRemarks.Text = dtBillData.Rows[0]["PROVIDER_REMARKS"].ToString();
                txtappamount.Text = dtBillData.Rows[0]["TOTAL_BILL_AMOUNT"].ToString().Replace(".00","");
                txtappinwords.Value = dtBillData.Rows[0]["APPROVED_AMOUNT_IN_WORDS"].ToString();
                if (status.Equals("NEED MORE INFO"))
                {
                    DdlStatus.ClearSelection();
                    DdlStatus.Items.FindByText("INFO SUBMITTED").Selected = true;
                    DdlStatus.Enabled = false;
                }
                else if (status.Equals("DENIED"))
                {
                    DdlStatus.ClearSelection();
                    DdlStatus.Items.FindByText("REREQUEST").Selected = true;
                    DdlStatus.Enabled = false;
                }
            }
            else
            {
                DdlStatus.ClearSelection();
                DdlStatus.Items.FindByText("SUBMITTED").Selected = true;
                DdlStatus.Enabled = false;
            }
            ViewState["LabEquipmentDt"] = dtEquipment;
            ViewState["DrugListDt"] = dtDrugList;
            ViewState["PromotionalDt"] = dtPromotionalMaterials;
            ViewState["AdministrativeMaterials"] = dtGAMaterials;


        }
        finally
        {
            if (HealthCamphData != null) HealthCamphData.Dispose();
            if (dtFunctionary != null) dtFunctionary.Dispose();
            if (dtSpeaciality != null) dtSpeaciality.Dispose();
            if (dtSpecialists != null) dtSpecialists.Dispose();
            if (dtOtherStaff != null) dtOtherStaff.Dispose();
            if (dtEquipment != null) dtEquipment.Dispose();
            if (dtDrugList != null) dtDrugList.Dispose();
            if (dtPromotionalMaterials != null) dtPromotionalMaterials.Dispose();
            if (dtGAMaterials != null) dtGAMaterials.Dispose();
            if (dtAttachDocuments != null) dtAttachDocuments.Dispose();
            if (dtBillDetail != null) dtBillDetail.Dispose();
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

    private void FillGenericDDL()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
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
        if (ddlBrandName.SelectedIndex == 0)
        {
            lblDrugList.Text = "Select Generic Name";
            ddlBrandName.Focus();
            isvalidate = false;
        }
        else if (txtStrength.Text.Trim().Length == 0)
        {
            lblDrugList.Text = "Enter Drug List Strength value";
            txtStrength.Focus();
            isvalidate = false;
        }
        else if (txtQuantity.Text.Trim().Length == 0)
        {
            lblDrugList.Text = "Enter Drug List Quantity value";
            txtQuantity.Focus();
            isvalidate = false;
        }
        return isvalidate;
    }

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

            ddlNameAdministrativeMaterials.Items.Insert(0, new ListItem("Select Name", "0"));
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

            ddlPurposeAdministrativeMaterials.Items.Insert(0, new ListItem("Select Purpose", "0"));
            ddlPurposeAdministrativeMaterials.Items[0].Value = "0";
        }
        finally
        {
            objHealthCampBillRequestBAL = null;
        }
    }

    private void FillLabEquipmentItemName()
    {
        string entitycode = null;
        DataTable dt = null;
        try
        {
            entitycode = Convert.ToString(Session["entitycode"]);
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
            ddlItemName.Items.Insert(0, new ListItem("Select Item Name", "0"));
            ddlItemName.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void FillLabEquipmentItemPurpose()
    {
        string entitycode = null;
        DataTable dt = null;
        try
        {
            entitycode = Convert.ToString(Session["entitycode"]);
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
            ddlPurpose.Items.Insert(0, new ListItem("Select Item Purpose", "0"));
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
        if (ddlItemName.SelectedIndex == 0)
        {
            lblLabEquipment.Text = "Select Lab Equipment Item Name";
            ddlItemName.Focus();
            isvalidate = false;
        }
        else if (ddlPurpose.SelectedIndex == 0)
        {
            lblLabEquipment.Text = "Select Lab Equipment Purpose";
            ddlPurpose.Focus();
            isvalidate = false;
        }
        else if (txtNos.Text.Trim().Length == 0)
        {
            lblLabEquipment.Text = "Select Lab Equipment Purpose";
            txtNos.Focus();
            isvalidate = false;
        }
        return isvalidate;
    }

    private void FillPromotionalMaterialItemName()
    {
        string entitycode = null;
        DataTable dt = null;
        try
        {
            entitycode = Convert.ToString(Session["entitycode"]);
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
            ddlName.Items.Insert(0, new ListItem("Select Item Name", "0"));
            ddlName.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void FillPromotionalMaterialItemPurpose()
    {
        string entitycode = null;
        DataTable dt = null;
        try
        {
            entitycode = Convert.ToString(Session["entitycode"]);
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
            ddlPurposePromotional.Items.Insert(0, new ListItem("Select Item Purpose", "0"));
            ddlPurposePromotional.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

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

            ddlName.Items.Insert(0, new ListItem("Select Name", "0"));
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

    private Boolean validatePromotionalMaterialsField()
    {
        Boolean isvalidate = true;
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
        return isvalidate;
    }

    private void FillGeneralAndAdministrativeItemName()
    {
        string entitycode = null;
        DataTable dt = null;
        try
        {
            entitycode = Convert.ToString(Session["entitycode"]);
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

    private void FillGeneralAndAdministrativeItemPurpose()
    {
        string entitycode = null;
        DataTable dt = null;
        try
        {
            entitycode = Convert.ToString(Session["entitycode"]);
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
        return isvalidate;
    }

    private void getcampdetail(string refno)
    {
        DataTable dthospinfo = null;
         objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        try
        {
            dthospinfo = new DataTable();
            dthospinfo = objHealthCampBillRequestBAL.getcampdetail(refno); 
            if (dthospinfo.Rows.Count > 0)
            {
                DataRow drhospinfo = dthospinfo.Rows[0];
                LblScheme.Text = drhospinfo["HEALTHSCHEME"].ToString();
                LblHcType.Text = drhospinfo["HEALTH_CAMP_TYPE"].ToString();
                LblDistrict.Text = drhospinfo["HC_DISTRICT"].ToString();
                LblFrom.Text = drhospinfo["HC_DATE_FROM"].ToString();
                LblTo.Text = drhospinfo["HC_DATE_TO"].ToString();
                LblTaluk.Text = drhospinfo["HC_TALUK"].ToString();
                LblDuration.Text = drhospinfo["DURATION"].ToString();
                LblTime.Text = drhospinfo["HC_TIME"].ToString();
                LblTime2.Text = drhospinfo["HC_ENDTIME"].ToString();
                Lblvillage.Text = drhospinfo["HC_VILLAGE"].ToString();
                LblHospName.Text = drhospinfo["HOSPNAME"].ToString();
                LblHealthCampDr.Text = drhospinfo["DOCNAME"].ToString();
                LblContact.Text = drhospinfo["CONTACT_NO"].ToString();
                LblHCAddress.Text = drhospinfo["HC_ADDRESS"].ToString();
                Lblhczone.Text = drhospinfo["HOSPITAL_ZONE"].ToString();

            }
        }
        finally
        {
        }
    }

    private bool FinalValidation()
    {
        long num;
        if (ViewState["Specialistrow"] != "1")
        {
            LblMsg.Text = "Please Select At Least one Specialist !!";
            return false;
        }
        else if (ViewState["BillRow"] != "1")
        {
            LblMsg.Text = "Please Fill At Least one Serviec Charge !!";
            return false;
        }
        else if (DdlStatus.SelectedIndex < 1)
        {
            LblMsg.Text = "Please Select Status !!";
            return false;
        }
        else if (txtappamount.Text.Trim().Length <1)
        {
            LblMsg.Text = "Please Enter Bill Amount !!";
            return false;
        }
        else if (!Int64.TryParse(txtappamount.Text.Trim(), out num))
        {
            LblMsg.Text = "Please Enter Bill Amount In Number !!";
            return false;
        }
        else
        {
          return true;
        }
    }
    #endregion
}
