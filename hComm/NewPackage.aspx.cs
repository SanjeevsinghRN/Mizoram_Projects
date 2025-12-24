using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class hComm_NewPackage : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    PackageBAL objPackageBAL = null;
    HCOMM_BILLPACKAGEBO objHCOMM_BILLPACKAGEBO = null;
    Hcomm_BillPackageItemManageBO objHcomm_BillPackageItemManageBO = null;
    AsscociatedSpecialityBAL objAsscociatedSpecialityBAL = null;
    HelperBAL objHelperBAL = null;
    #endregion

    #region EVENT FUNCTIONS

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                LblMessage.Text = "";
                Lblmsg.Text = "";

                if (!IsPostBack)
                {
                    TxtCharge.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtCharge.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtTotalCharge.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtTotalCharge.Attributes.Add("OnPaste", "javascript:return false;");

                    GetSpeciality();
                    GetWardType();

                    if (Request.QueryString["pkgId"] != null)
                    {
                        TxtPackName.Enabled = false;
                        string pkgId = Convert.ToString(Request.QueryString["pkgId"]).Trim();
                        if (pkgId.Length > 2 && pkgId.Length < 50)
                        {
                            if (objHelperBAL.CheckBlackList(pkgId))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "mykey", "alert(Invalid Bill Package ID !!');window.close();", true);
                            }
                            else
                            {
                                string userrole = Convert.ToString(Session["userrole"]).Trim();
                                if (userrole.Contains("Group") || userrole.Contains("Region") || userrole.Contains("Zone"))
                                {
                                    BtnNewPackage.Visible = false;
                                    GVPkgItem.Columns[4].Visible = false;
                                }
                                else
                                {
                                    BtnActive.Visible = true;
                                    Tab_Items.Visible = true;
                                }
                                LblPkgId.Text = pkgId;
                                FillPackageData();
                                FillPackageItemData();
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "mykey", "alert(Invalid Bill Package ID !!');window.close();", true);
                        }
                    }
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

    protected void BtnNewPackage_OnClick(object sender, EventArgs e)
    {
        objPackageBAL = new PackageBAL();
        objHCOMM_BILLPACKAGEBO = new HCOMM_BILLPACKAGEBO();
        string PackID = "";
        try
        {
            if (FinalPackageValidate())
            {
                string pkgId = LblPkgId.Text.Trim();
                bool emailSend = false;
                string opType = "";
                string msg = "";
                
                if (BtnNewPackage.Text.Trim().Equals("Create New Package"))
                {
                    opType = "save";
                }
                else
                {
                    opType = "update";
                    if (Request.QueryString["pkgId"] != null)
                    {
                        pkgId = Convert.ToString(Request.QueryString["pkgId"]).Trim();
                    }
                    objHCOMM_BILLPACKAGEBO.PackageID = pkgId;
                }
                try
                {
                    objHCOMM_BILLPACKAGEBO.DESCRIPTION = TxtPackDesc.Text.Trim();
                    objHCOMM_BILLPACKAGEBO.ENTITYCODE = Convert.ToString(Session["entitycode"]);
                    objHCOMM_BILLPACKAGEBO.ENTRYBY = Convert.ToString(Session["userid"]);
                    objHCOMM_BILLPACKAGEBO.OPTYPE = opType;
                    objHCOMM_BILLPACKAGEBO.PACKAGENAME = TxtPackName.Text.Trim();
                    objHCOMM_BILLPACKAGEBO.SPECIALITY = DdlMedDept.SelectedValue.Trim();
                    objHCOMM_BILLPACKAGEBO.TotalCharge = Convert.ToDouble(TxtTotalCharge.Text.Trim());
                    objHCOMM_BILLPACKAGEBO.WardType = DdlWardType.SelectedItem.Text.Trim();
                    PackID = objPackageBAL.HCOMM_BILLPACKAGE(objHCOMM_BILLPACKAGEBO);
                    string cachekey = "hCommBillPkg_" + HttpContext.Current.Session.SessionID;
                    Cache.Remove(cachekey);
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
                        objPackageBAL.CreateBillPkgNameCache(Convert.ToString(Session["entitycode"]));
                        if (BtnNewPackage.Text.Trim().Equals("Create New Package"))
                        {
                            LblPkgId.Text = PackID;
                            Tab_Items.Visible = true;
                            BtnNewPackage.Text = "Update Package";
                            BtnActive.Visible = true;
                            Lblmsg.Text = "Bill Package " + TxtPackName.Text + " has been Created !!";
                        }
                        else
                        {
                            Lblmsg.Text = "Bill Package " + TxtPackName.Text + " has been Updated !!";
                        }
                    }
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

    protected void BtnSaveUpdate_OnClick(object sender, EventArgs e)
    {
        objPackageBAL = new PackageBAL();
        objHcomm_BillPackageItemManageBO = new Hcomm_BillPackageItemManageBO();
        try
        {
            if (FinalItemValidate())
            {
                string pkgId = LblPkgId.Text.Trim();
                bool emailSend = false;
                string opType = "";
                string msg = "";
                string itemId = "";

                if (BtnSaveUpdate.Text.Trim().Equals("Add New Item"))
                {
                    opType = "save";
                }
                else
                {
                    opType = "update";
                    itemId = Convert.ToString(GVPkgItem.SelectedDataKey["ITEMID"]);
                }
                string itemName = TxtItem.Text.Trim();
                if (itemName.Length > 500)
                {
                    itemName = itemName.Substring(0, 500);
                }
                string itemDesc = TxtDesc.Text.Trim();
                if (itemDesc.Length > 500)
                {
                    itemDesc = itemDesc.Substring(0, 500);
                }
                string itemRem = TxtRemark.Text.Trim();
                if (itemRem.Length > 500)
                {
                    itemRem = itemRem.Substring(0, 500);
                }

                try
                {
                    objHcomm_BillPackageItemManageBO.PACKAGEID = pkgId;
                    objHcomm_BillPackageItemManageBO.ITEMNAME = itemName;
                    objHcomm_BillPackageItemManageBO.DESCRIPTION = itemDesc;
                    objHcomm_BillPackageItemManageBO.ITEMCHARGE = Convert.ToDouble(TxtCharge.Text.Trim());
                    objHcomm_BillPackageItemManageBO.REMARKS = itemRem;
                    objHcomm_BillPackageItemManageBO.ENTRYBY = Convert.ToString(Session["userid"]);
                    objHcomm_BillPackageItemManageBO.ENTITYCODE = Convert.ToString(Session["entitycode"]);
                    objHcomm_BillPackageItemManageBO.OPTYPE = opType;
                    objHcomm_BillPackageItemManageBO.ITEMID = itemId;
                    objPackageBAL.HCOMM_BILLPACKAGEITEMMANAGE(objHcomm_BillPackageItemManageBO);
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
                        objPackageBAL.CreateBillPkgNameCache(Convert.ToString(Session["entitycode"]));
                        if (BtnSaveUpdate.Text.Trim().Equals("Add New Item"))
                        {
                            LblMessage.Text = "Package Item " + TxtItem.Text + " has been Added !!";
                        }
                        else
                        {
                            LblMessage.Text = "Package Item " + TxtItem.Text + " has been Updated !!";
                        }
                        ClearPackageItemData();
                        FillPackageItemData();
                    }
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

    protected void BtnEnable_OnClick(object sender, EventArgs e)
    {
        objPackageBAL = new PackageBAL();
        try
        {
            string pkgId = LblPkgId.Text.Trim();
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
                objPackageBAL.EnableHCOMM_BILLPACKAGE(status, TxtEnableRem.Text.Trim(), Convert.ToString(Session["userid"]), pkgId, Convert.ToString(Session["entitycode"]));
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
                    //Pharmacy.CreateBillPkgNameCache();
                    objPackageBAL.CreateBillPkgNameCache(Convert.ToString(Session["entitycode"]));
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

                    ModalPopupExtender2.Hide();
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

    protected void BtnClear_OnClick(object sender, EventArgs e)
    {
        try
        {
            ClearPackageItemData();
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

    protected void GVPkgItem_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSaveUpdate.Text = "Update Item";
            TxtItem.Text = Convert.ToString(GVPkgItem.SelectedDataKey["ITEMNAME"]);
            TxtDesc.Text = Convert.ToString(GVPkgItem.SelectedDataKey["DESCRIPTION"]);
            TxtRemark.Text = Convert.ToString(GVPkgItem.SelectedDataKey["REMARKS"]);
            TxtCharge.Text = GVPkgItem.SelectedRow.Cells[2].Text.Trim();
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
    #endregion

    #region PRIVATE METHODS
    private void FillPackageData()
    {
        DataTable dt = null;
        objPackageBAL = new PackageBAL();
        try
        {
            string entityCode = Convert.ToString(Session["entitycode"]);
            string pkgId = LblPkgId.Text.Trim();

            if (pkgId.Length > 2)
            {
                dt = new DataTable();
                dt = objPackageBAL.FillPackageData_hComm(pkgId, entityCode);
                if (dt.Rows.Count > 0)
                {
                    DataRow pkgDr = dt.Rows[0];
                    TxtPackName.Text = Convert.ToString(pkgDr["PACKAGENAME"]);
                    string speciality = Convert.ToString(pkgDr["SPECIALITY"]);
                    if (DdlMedDept.Items.FindByValue(speciality) != null)
                    {
                        DdlMedDept.Items.FindByValue(speciality).Selected = true;
                    }
                    string wardType = Convert.ToString(pkgDr["WARDTYPE"]);
                    if (DdlWardType.Items.FindByText(wardType) != null)
                    {
                        DdlWardType.Items.FindByText(wardType).Selected = true;
                    }
                    TxtTotalCharge.Text = Convert.ToString(pkgDr["TOTALCHARGE"]);
                    TxtPackDesc.Text = Convert.ToString(pkgDr["DESCRIPTION"]);
                    BtnNewPackage.Text = "Update Package";

                    if (Convert.ToString(pkgDr["STATUS"]).Equals("N"))
                    {
                        BtnActive.Text = "Activate";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception !!" + ex.Message;
        }
    }

    private void FillPackageItemData()
    {
        DataTable dt = null;
        try
        {
            string entityCode = Convert.ToString(Session["entitycode"]);
            string pkgId = LblPkgId.Text.Trim();

            if (pkgId.Length > 2)
            {
                dt = new DataTable();
                dt = objPackageBAL.FillPackageItemData_hComm(pkgId, entityCode);
                GVPkgItem.DataSource = dt;
                GVPkgItem.DataBind();
                double totalChage = 0;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i].ItemArray.GetValue(2) != DBNull.Value)
                    {
                        totalChage += Convert.ToDouble(dt.Rows[i].ItemArray.GetValue(2));
                    }
                }

                LblMessage.Text += "<br />The Sum of Package Item Charges: " + totalChage.ToString();
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception !!" + ex.Message;
        }
    }

    private void GetSpeciality()
    {
        objAsscociatedSpecialityBAL = new AsscociatedSpecialityBAL();
        DataTable odt = null;
        objHelperBAL = new HelperBAL();
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachekey = entitycode + "_AffDept";
            if (Cache[cachekey] == null)
            {
                string cachekey1 = "AllAffSpeciality";
                if (Cache[cachekey1] == null)
                {
                    objAsscociatedSpecialityBAL.GetAllAffSpeciality();
                }
                DataTable dt = (DataTable)Cache[cachekey1];
                string specialities = "";
                foreach (DataRow drow in dt.Rows)
                {
                    if (drow["entitycode"].ToString().Equals(entitycode))
                    {
                        specialities = drow["speciality"].ToString().Trim();
                        break;
                    }
                }
                objAsscociatedSpecialityBAL.GetAssocSpeciality(entitycode, specialities);
            }
            DataTable Spdt = (DataTable)Cache[cachekey];
            if (Spdt != null)
            {
                if (Spdt.Rows.Count > 0)
                {
                    DdlMedDept.DataSource = Spdt;
                    DdlMedDept.DataValueField = Spdt.Columns["SPECIALITYID"].ToString();
                    DdlMedDept.DataTextField = Spdt.Columns["SPECIALITYNAME"].ToString();
                    DdlMedDept.DataBind();
                }
                else
                {
                    DdlMedDept.Items.AddRange(objHelperBAL.GetMedicalSpeciality1());
                    DdlMedDept.Items.RemoveAt(0);
                }
            }
            else
            {
                DdlMedDept.Items.AddRange(objHelperBAL.GetMedicalSpeciality1());
                DdlMedDept.Items.RemoveAt(0);
            }

            DdlMedDept.Items.Insert(0, "Select Speciality");
            DdlMedDept.Items[0].Value = "0";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception !!" + ex.Message;
        }
    }

    private void GetWardType()
    {
        DataTable dt = null;
        objPackageBAL = new PackageBAL();
        try
        {
            dt = new DataTable();

            dt = objPackageBAL.GetWardType(Convert.ToString(Session["entitycode"]));
            if (dt != null)
            {
                DdlWardType.DataSource = dt;
                DdlWardType.DataValueField = Convert.ToString(dt.Columns[0]);
                DdlWardType.DataTextField = Convert.ToString(dt.Columns[1]);
                DdlWardType.DataBind();
            }
            DdlWardType.Items.Insert(0, "Select Ward Type");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception !!" + ex.Message;
        }
    }

    private void ClearPackageItemData()
    {
        try
        {
            TxtItem.Text = "";
            TxtDesc.Text = "";
            TxtCharge.Text = "";
            TxtRemark.Text = "";
            BtnSaveUpdate.Text = "Add New Item";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception !!" + ex.Message;
        }
    }

    private bool FinalPackageValidate()
    {
        try
        {
            if (ExistingPkg())
            {
                long fees;
                if (TxtPackName.Text.Trim().Length < 3)
                {
                    Lblmsg.Text = "Please Enter Package Name !!";
                    return false;
                }
                else if (DdlMedDept.SelectedIndex < 1)
                {
                    Lblmsg.Text = "Please Select Speciality !!";
                    return false;
                }

                if (TxtTotalCharge.Text.Trim().Length < 1)
                {
                    Lblmsg.Text = "Please Enter Total Package Charges !!";
                    return false;
                }
                else if (!Int64.TryParse(TxtTotalCharge.Text.Trim(), out fees))
                {
                    Lblmsg.Text = "Please Enter Valid Total Package Charges [ in Number ] !!";
                    return false;
                }

                return true;
            }
            else
            {
                string pkgnam = TxtPackName.Text.Trim();
                Lblmsg.Text = "Package Name " + pkgnam + " is Already Exists !!";
                return false;
            }
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    private bool ExistingPkg()
    {
        objPackageBAL = new PackageBAL();
        DataTable dt = null;
        try
        {
            bool flag = true;
            bool dbCheck = true;

            if (BtnNewPackage.Text.Trim().Equals("Update Package"))
            {
                dbCheck = false;
            }

            if (dbCheck)
            {
                try
                {
                    dt = new DataTable();
                    dt = objPackageBAL.ExistingPkg_hComm(Convert.ToString(Session["entitycode"]),TxtPackName.Text.Trim().ToUpper());
                    if (dt.Rows.Count > 0)
                    {
                        flag = false;
                    }
                }
                finally
                {
                    if (dt != null)
                        dt.Dispose();
                }
            }

            return flag;
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    private bool FinalItemValidate()
    {
        try
        {
            long fees;
            if (TxtItem.Text.Trim().Length < 3)
            {
                LblMessage.Text = "Please Enter Package Item !!";
                return false;
            }
            else if (TxtDesc.Text.Trim().Length < 3)
            {
                LblMessage.Text = "Please Enter Description !!";
                return false;
            }
            if (TxtCharge.Text.Trim().Length < 1)
            {
                LblMessage.Text = "Please Enter Item Charge !! !!";
                return false;
            }
            else if (!Int64.TryParse(TxtCharge.Text.Trim(), out fees))
            {
                LblMessage.Text = "Please Enter Valid Item Charge [ in Number ] !!";
                return false;
            }
            
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
    #endregion
}
