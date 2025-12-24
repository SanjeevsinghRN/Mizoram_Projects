using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Windows.Forms;
using System.Configuration;
using System.Collections;
using System.Web.UI.WebControls;
using System.Collections.Generic;


public partial class CGHS_HealthCampPackageNew : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objHelperBAL = null;
    HealthCampPackageNewBAL objHealthCampPackageNewBAL = null;
    HealthCampPackageNewBO objHealthCampPackageNewBO = null;
    HospitalEmpanelmentMasterBAL objHospitalEmpanelmentMasterBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            string logOutURL = "~/hConnect/SessionExpiredhCon.htm";
            string userrole = "";
            if (Session["userid"] == null)
            {
                Response.Redirect(logOutURL);
            }
            else
            {
                if (!IsPostBack)
                {
                    userrole = Convert.ToString(Session["userrole"]);
                    if ((userrole.Contains("Manager")) || (userrole.Contains("HealthCamp")) || (userrole.Contains("Finance")) || (userrole.Contains("Power")))
                    {
                        ModalPopupExtender2.Enabled = true;
                        GetCampType();
                        GetSpecialities();
                        TxtPackName.Enabled = true;
                        if (Request.QueryString["pkgtpaId"] != null)
                        {
                            Tab_Items.Visible = true;
                            BtnNewPackage.Text = "Update";
                            TxtPackName.Enabled = false;
                            BtnActive.Visible = true;
                            BtnClear.Visible = true;
                            string pkgId = Convert.ToString(Request.QueryString["pkgtpaId"]).Trim();
                            if (pkgId.Length > 2 && pkgId.Length < 50)
                            {
                                userrole = Convert.ToString(Session["userrole"]).Trim();
                                if (userrole.Contains("Manager") || userrole.Contains("HealthCamp") || userrole.Contains("Finance") || userrole.Contains("Power"))
                                {
                                    BtnActive.Visible = true;
                                }
                                else
                                {
                                    BtnNewPackage.Visible = false;
                                    GVPkgItem.Columns[4].Visible = false;
                                }
                            }
                            else
                            {
                            }
                            FillPackageData();
                            FillPackageItemData();
                            FillGVPkgTPAPackageData();
                        }
                    }
                    else
                    {
                        Response.Redirect(logOutURL);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
    }

    protected void BtnNewPackage_OnClick(object sender, EventArgs e)
    {
        string entitycode = Convert.ToString(Session["entitycode"]); 
        DataTable dt = null;
        objHealthCampPackageNewBO = new HealthCampPackageNewBO();
        objHealthCampPackageNewBAL = new HealthCampPackageNewBAL();
        string opType = "";
        string pkgId = LblPkgId.Text.Trim();
        string SpecialityID = "";
        bool execute = true;
        try
        {
            if (TxtCharge.Text.Trim().Length > 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Total Package Charges in Numbers !!');", true);
                execute = false;
            }
            int PackID = 0;
            string SpeclizationStr = "";
            objHealthCampPackageNewBO.ENTITYCODE = Convert.ToString(Session["entitycode"]);
            objHealthCampPackageNewBO.PACKAGENAME = TxtPackName.Text.Trim();
            objHealthCampPackageNewBO.CAMPTYPE = DdlCampType.SelectedItem.Text;
            foreach (ListItem item in DdlMedDept.Items)
            {
                if (item.Selected)
                {
                    SpeclizationStr += item.Text.Trim() + ",";
                    SpecialityID += item.Value.Trim() + ",";
                }
            }
            SpeclizationStr = SpeclizationStr.Trim(',');
            SpecialityID = SpecialityID.Trim(',');
            objHealthCampPackageNewBO.SPECIALITYNAME = SpeclizationStr;
            if (SpecialityID != "")
            {
                objHealthCampPackageNewBO.SPECIALITYID = SpecialityID;
            }
            objHealthCampPackageNewBO.TOTALPACKAGECHARGES = Convert.ToDouble(TxtTotalCharge.Text.Trim());
            objHealthCampPackageNewBO.PACKAGEDESCRIPTION = TxtPackDesc.Text.Trim();
            objHealthCampPackageNewBO.STATUS = "Y";
            objHealthCampPackageNewBO.CREATEDBY = Convert.ToString(Session["userid"]);
            dt = new DataTable();
            if (BtnNewPackage.Text.Trim().Equals("Create New Package"))
            {
                opType = "save";
                objHealthCampPackageNewBO.OPTYPE = "save";
            }
            else
            {
                opType = "update";
                if (Request.QueryString["pkgtpaId"] != null)
                {
                    TxtPackName.ReadOnly = true;
                    pkgId = Convert.ToString(Request.QueryString["pkgtpaId"]).Trim();
                    objHealthCampPackageNewBO.OPTYPE = "update";
                }
                objHealthCampPackageNewBO.PACKAGEID = Convert.ToInt32(pkgId);
            }
            if (opType == "save")
            {
                dt = objHealthCampPackageNewBAL.GetExistingPackage(Convert.ToString(Session["entitycode"]), TxtPackName.Text.Trim().ToUpper());
                if (dt.Rows.Count > 0)
                {
                    LblMessage.Text = "Package Name Already Exist.";
                }
                else
                {
                    PackID = objHealthCampPackageNewBAL.SaveUpdateHealthCampPackageNew(objHealthCampPackageNewBO);
                    Tab_Items.Visible = true;
                    BtnNewPackage.Text = "Update Package";
                    BtnActive.Visible = true;
                    Lblmsg.Text = "Package " + TxtPackName.Text + " has been Created !!";
                    HidPackId.Value = Convert.ToString(PackID);
                    ViewState["PACKID"] = HidPackId.Value;
                    string cachekey = "HCCampPackages" + entitycode;
                    if (Cache[cachekey] != null)
                    {
                        Cache.Remove(cachekey);
                    }
                }
            }
            else
            {
                objHealthCampPackageNewBAL.SaveUpdateHealthCampPackageNew(objHealthCampPackageNewBO);
                Lblmsg.Text = "Bill Package " + TxtPackName.Text + " has been Updated !!";
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void BtnSaveUpdate_OnClick(object sender, EventArgs e)
    {
        DataTable dt = null;
        objHealthCampPackageNewBO = new HealthCampPackageNewBO();
        objHealthCampPackageNewBAL = new HealthCampPackageNewBAL();
        string packid = "";
        string PackageItemID = "";
        string PackageAffiliateID = "";
        int iPackID = 0;
        int iPackageItemID = 0;
        int iPackageAffiliateID = 0;
        string CreatedBy = "";
        string opType = "";
        string PackageItem = "";
        string EntityCode = "";
        DataTable dtPackageItem = null;
        DataTable dtPackageAffiliateID = null;
        try
        {
            if (TxtPackageItem.Text != "" && TxtPackageItem.Text != null)
            {
                if (ValidatePackageItem())
                {
                    if (BtnSaveUpdate.Text.Trim().Equals("Add New Item"))
                    {
                        opType = "save";
                    }
                    else
                    {
                        opType = "update";
                    }
                    if (Request.QueryString["pkgtpaId"] != null)
                    {
                        packid = Convert.ToString(Request.QueryString["pkgtpaId"]).Trim();
                        if (ViewState["PackageAffiliateID"] != null)
                        {
                            PackageAffiliateID = Convert.ToString(ViewState["PackageAffiliateID"]);
                            iPackageAffiliateID = Convert.ToInt32(PackageAffiliateID);
                        }
                    }
                    else
                    {
                        packid = HidPackId.Value;
                        packid = ViewState["PACKID"].ToString();
                    }
                    EntityCode = Convert.ToString(Session["entitycode"]);
                    dtPackageItem = new DataTable();
                    dtPackageItem = objHealthCampPackageNewBAL.GetPackageItemAdd(TxtPackageItem.Text, EntityCode);
                    PackageItemID = dtPackageItem.Rows[0][0].ToString();
                    if (packid != "")
                        iPackID = Convert.ToInt32(packid);
                    if (PackageItemID != "")
                        iPackageItemID = Convert.ToInt32(PackageItemID);
                    CreatedBy = Convert.ToString(Session["userid"]);
                    dt = new DataTable();
                    if (opType == "save")
                    {
                        dt = objHealthCampPackageNewBAL.GetExistingPackageITEM(iPackID, iPackageItemID);
                        if (dt.Rows.Count == 0)
                        {
                            objHealthCampPackageNewBAL.SavePackageItemsAffiliate(iPackID, iPackageItemID, CreatedBy, opType, iPackageAffiliateID);
                            LblMessage.Text = "Package Item Added Successfully.";
                            FillPackageItemData();
                        }
                        else
                        {
                            LblMessage.Text = "Package Item Already Exist.";
                        }
                    }
                    else
                    {
                        dt = objHealthCampPackageNewBAL.GetExistingPackageITEM(iPackID, iPackageItemID);
                        if (dt.Rows.Count == 0)
                        {
                            dtPackageAffiliateID = new DataTable();
                            PackageItemID = Convert.ToString(ViewState["PackItemIDs"]);
                            packid = Convert.ToString(ViewState["PackIDs"]);
                            dtPackageAffiliateID = objHealthCampPackageNewBAL.GetPackageAffiliateID(PackageItemID, packid);
                            PackageAffiliateID = dtPackageAffiliateID.Rows[0][0].ToString();
                            if (PackageAffiliateID != null && PackageAffiliateID != "")
                            {
                                objHealthCampPackageNewBAL.SavePackageItemsAffiliate(iPackID, iPackageItemID, CreatedBy, opType, iPackageAffiliateID);
                                LblMessage.Text = "Package Item Updated Successfully.";
                                BtnSaveUpdate.Text = "Add New Item";
                            }
                            else
                            {
                                LblMessage.Text = "Unable to update.";
                            }
                            FillPackageItemData();
                        }
                        else
                        {
                            LblMessage.Text = "Package Item Already Exist.";
                        }
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Package Item !!');", true);
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void BtnClear_OnClick(object sender, EventArgs e)
    {
        TxtPackageItem.Text = "";
        TxtDesc.Text = "";
        TxtCharge.Text = "";
        TxtRemark.Text = "";
    }

    protected void BtnEnable_OnClick(object sender, EventArgs e)
    {
        objHealthCampPackageNewBAL = new HealthCampPackageNewBAL();
        string pkgId = "";
        try
        {
            if ((Request.QueryString["pkgtpaId"]) != null)
            {
                pkgId = Convert.ToString(Request.QueryString["pkgtpaId"]).Trim();
            }
            else
            {
                pkgId = ViewState["PACKID"].ToString();
            }
            bool emailSend = false;
            string status = "";

            if (BtnActive.Text.Trim().Equals("Activate"))
            {
                status = "Y";
            }
            else
            {
                status = "N";
            }

            try
            {
                objHealthCampPackageNewBAL.EnableBILLPACKAGE(status, TxtEnableRem.Text, Convert.ToString(Session["userid"]), pkgId, Convert.ToString(Session["entitycode"]));
                emailSend = true;
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('There Seems to be an Exception. Please Inform the IT Team !!');", true);
            }
            finally
            {
                if (emailSend)
                {
                    objHealthCampPackageNewBAL.CreatePkgNameCache(Convert.ToString(Session["entitycode"]));
                    if (BtnActive.Text.Trim().Equals("Activate"))
                    {
                        Lblmsg.Text = "Package " + TxtPackName.Text + " has been Activated !!";
                        BtnActive.Text = "De-Activate";
                    }
                    else
                    {
                        Lblmsg.Text = "Package " + TxtPackName.Text + " has been De-Activated !!";
                        BtnActive.Text = "Activate";
                    }
                    TxtEnableRem.Text = "";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',500);", true);
                }
            }
        }

        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void TxtPackageItem_TextChanged(object sender, EventArgs e)
    {
        objHealthCampPackageNewBAL = new HealthCampPackageNewBAL();
        DataTable dt = null;
        string PackageITEMIDs = "";
        string PackageIDs = "";
        try
        {
            dt = new DataTable();
            FillPackageItem();
            PackageITEMIDs = HidPackageItemID.Value;
            if (PackageITEMIDs != null && PackageITEMIDs != "")
            {
                dt = objHealthCampPackageNewBAL.GetPackageItembyPackageItemID(PackageITEMIDs);
                TxtDesc.Text = dt.Rows[0][3].ToString();
                TxtCharge.Text = dt.Rows[0][4].ToString();
                TxtRemark.Text = dt.Rows[0][5].ToString();
            }
            else
            {
                LblMessage.Text = "Please Enter valid Package Item.";
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void GVPkgItem_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            FillGVPkgTPAPackageData();
            GVPkgItem.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            LblMessage.Text = "There seems to be a Network problem";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString();
        }
    }

    protected void GVPkgItem_RowCommand(object sender, GridViewCommandEventArgs e)
    {       
        if (e.CommandName == "Delete")
        {
            
        } 
    }

    protected void GVPkgItem_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        objHealthCampPackageNewBAL = new HealthCampPackageNewBAL();     
        try
        {
            string PackageId = Convert.ToString(Request.QueryString["pkgtpaId"]).Trim();
            string packageItemId = Convert.ToString(GVPkgItem.DataKeys[e.RowIndex].Values["PACKAGE_ITEM_ID"]);
            objHealthCampPackageNewBAL.DeletePackageItem(PackageId, packageItemId);
            FillPackageItemData();
        }
        catch (HttpException ex)
        {
            LblMessage.Text = "There seems to be an HttpAException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            objHealthCampPackageNewBAL = null;
        }
    }

    protected void GVPkgItem_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[6].Visible = false;
            e.Row.Cells[0].Visible = false;
        }
        else if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Visible = false;
            e.Row.Cells[6].Visible = false;
            LinkButton lnk = e.Row.FindControl("LinkButton1") as LinkButton;
            lnk.OnClientClick = string.Format("return confirm('Are You Sure To Delete The Package Item?')");
        }
    }
    #endregion

    #region PRIVATE mETHODS
    private void GetCampType()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        objHospitalEmpanelmentMasterBAL = new HospitalEmpanelmentMasterBAL();
        DataTable zonedt = null;
        try
        {
            string cachekey = "HCCampType_" + entitycode;
            if (Cache[cachekey] == null)
            {
                objHospitalEmpanelmentMasterBAL.GetHCType(entitycode);
            }
            zonedt = (DataTable)Cache[cachekey];
            DdlCampType.DataSource = zonedt;
            DdlCampType.DataTextField = Convert.ToString(zonedt.Columns[1]);
            DdlCampType.DataValueField = Convert.ToString(zonedt.Columns[0]);
            DdlCampType.DataBind();

            DdlCampType.Items.Insert(0, "Select Camp Type/Purpose");
            DdlCampType.Items[0].Value = "0";
        }
        finally
        {
            objHospitalEmpanelmentMasterBAL = null;
        }
    }

    //private void GetCampType()
    //{
    //    try
    //    {
    //        objHospitalEmpanelmentMasterBAL = new HospitalEmpanelmentMasterBAL();
    //        objHospitalEmpanelmentMasterBAL.GetHCType(Convert.ToString(Session["entitycode"]));
    //        string cachekey = "HCCampType";
    //        DdlCampType.DataSource = (System.Data.DataTable)Cache[cachekey];
    //        DdlCampType.DataBind();
    //    }
    //    finally
    //    {
    //    }
    //}

    private void GetSpecialities()
    {
        DataTable dtSpecialities = null;
        objHealthCampPackageNewBAL = new HealthCampPackageNewBAL();
        try
        {
            dtSpecialities = objHealthCampPackageNewBAL.GetMedicalSpeciality();
            DdlMedDept.DataSource = dtSpecialities;
            DdlMedDept.DataTextField = Convert.ToString(dtSpecialities.Columns[1]);
            DdlMedDept.DataValueField = Convert.ToString(dtSpecialities.Columns[0]);
            DdlMedDept.DataBind();
        }
        finally
        {

        }
    }

    private void FillPackageItem()
    {
        objHealthCampPackageNewBAL = new HealthCampPackageNewBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHealthCampPackageNewBAL.GetPackageItem(TxtPackageItem.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                HidPackageItemID.Value = dt.Rows[0][0].ToString();
            }
            else
            {
                LblMessage.Text = "Please Enter valid Package Item.";
            }
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
        }
    }

    private bool ValidatePackageItem()
    {
        bool validate = false;
        string PackageItem = "";
        objHealthCampPackageNewBAL = new HealthCampPackageNewBAL();
        string EntityCode = Convert.ToString(Session["entitycode"]);
        DataTable dt = null;
        DataTable dt1 = null;
        string PackageItemID = "";
        if (TxtPackageItem.Text != "")
        {
            PackageItem = TxtPackageItem.Text;
            dt = new DataTable();
            dt = objHealthCampPackageNewBAL.GetValidatePackageItem(EntityCode, PackageItem);
            if (dt.Rows.Count > 0)
                if (dt.Rows.Count > 0)
                {
                    validate = true;
                }
        }
        else
        {
            validate = true;
        }
        return validate;
    }

    private void FillPackageItemData()
    {
        objHealthCampPackageNewBAL = new HealthCampPackageNewBAL();
        DataTable dt = null;
        string PackageItemID = "";
        string pkgId = "";
        try
        {
            string entityCode = Convert.ToString(Session["entitycode"]);
            if (Request.QueryString["pkgtpaId"] != null)
            {
                pkgId = Convert.ToString(Request.QueryString["pkgtpaId"]).Trim();
            }
            else
            {
                pkgId = ViewState["PACKID"].ToString();
            }
            PackageItemID = HidPackageItemID.Value;
            ViewState["PackageItemID"] = PackageItemID;
            dt = new DataTable();
            dt = objHealthCampPackageNewBAL.GetPackageItemData(pkgId, entityCode);
            GVPkgItem.DataSource = dt;
            GVPkgItem.DataBind();
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
        }
    }

    private void FillPackageData()
    {
        DataTable dt = null;
        string entityCode = Convert.ToString(Session["entitycode"]).Trim();
        string pkgtpaId = Convert.ToString(Request.QueryString["pkgtpaId"]).Trim();
        objHealthCampPackageNewBAL = new HealthCampPackageNewBAL();
        try
        {
            dt = objHealthCampPackageNewBAL.GetPackageItemData(pkgtpaId, entityCode);
            if (dt.Rows.Count > 0)
            {
                TxtPackName.Text = dt.Rows[0][11].ToString();
                GetCampType();
                DdlCampType.SelectedItem.Text = dt.Rows[0][3].ToString();
                GetSpecialities();

                foreach (string Speciality in dt.Rows[0][4].ToString().Split(','))
                {
                    if (DdlMedDept.Items.FindByValue(Speciality) != null)
                    {
                        DdlMedDept.Items.FindByValue(Speciality).Selected = true;
                    }
                }
                TxtTotalCharge.Text = dt.Rows[0][13].ToString();
                TxtPackDesc.Text = dt.Rows[0][8].ToString();
                ViewState["PackageAffiliateID"] = dt.Rows[0][12].ToString();
            }
            else
            {
                dt = objHealthCampPackageNewBAL.GetHCPackage(pkgtpaId, entityCode);
                if (dt.Rows.Count > 0)
                {
                    TxtPackName.Text = dt.Rows[0]["PACKAGE_NAME"].ToString();
                    GetCampType();
                    DdlCampType.SelectedItem.Text = dt.Rows[0]["CAMP_TYPE"].ToString();
                    GetSpecialities();

                    foreach (string Speciality in dt.Rows[0]["SPECIALITY_ID"].ToString().Split('|'))
                    {
                        if (DdlMedDept.Items.FindByValue(Speciality) != null)
                        {
                            DdlMedDept.Items.FindByValue(Speciality).Selected = true;
                        }
                    }
                    TxtTotalCharge.Text = dt.Rows[0]["TOTAL_PACKAGE_CHARGES"].ToString();
                    TxtPackDesc.Text = dt.Rows[0]["PACKAGE_DESCRIPTION"].ToString();
                    // ViewState["PackageAffiliateID"] = dt.Rows[0][12].ToString();
                }
            }

        }
        finally
        {
            objHealthCampPackageNewBAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }

    private void FillGVPkgTPAPackageData()
    {
        DataTable dt = null;
        string entityCode = "";
        string pkgtpaId = "";
        string sql = "";
        objHealthCampPackageNewBAL = new HealthCampPackageNewBAL();
        try
        {
            pkgtpaId = Request.QueryString["pkgtpaId"].Trim();
            entityCode = Convert.ToString(Session["entitycode"]);
            if (pkgtpaId != null)
            {
                dt = objHealthCampPackageNewBAL.GetPackageItemData(pkgtpaId, entityCode);

                GVPkgItem.DataSource = dt;
                GVPkgItem.DataBind();
            }
        }
        finally
        {
            objHealthCampPackageNewBAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }

    #endregion
}
