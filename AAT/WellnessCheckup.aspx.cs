using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AAT_WellnessCheckup : System.Web.UI.Page
{
    WellnessBO WellnessCheckupBO = new WellnessBO();
    WellnessBAL objWellnessBAL = new WellnessBAL();
    NewEntityBAL objNewEntityBAL = null;
    //string payercode = "T_18193";  
    protected void Page_Load(object sender, EventArgs e)
    {
        
        if (Session["userid"] == null)
        {
        	Response.Redirect("~/hConnect/LoginPPN.aspx");
        }
        string entityType = Session["entitytype"].ToString();
        if (entityType != "AT")
        {
            Response.Redirect("~/hConnect/Logout.aspx");
        }
        string AADHAARNo = txtAadhaarNo.Text;
        txtAadhaarNo.Attributes.Add("value", AADHAARNo);
        string FetchAADHAARNo = txtFetchAadhaarNo.Text;
        txtFetchAadhaarNo.Attributes.Add("value", FetchAADHAARNo);
        string dateofbirth = Request.Form["txtDateOfBirth"];
        ObjectDataSource1.SelectMethod = "Select";
        ObjectDataSource1.TypeName = "Checkup_Inbox";
        dgrdsearch.DataSourceID = "ObjectDataSource1";
        txtDateOfBirth.Text = dateofbirth;

        string AADHAARNos = Request.Form["txtAadhaarNo"];
        txtAadhaarNo.Attributes.Add("value", AADHAARNos);
        string fetchAADHAARNos = Request.Form["txtFetchAadhaarNo"];
        txtFetchAadhaarNo.Attributes.Add("value", fetchAADHAARNos);
            
       
        if (!IsPostBack)
        {
           
            //txtVillage.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
            //TxtDistrict.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
            txtTaluk.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
            txtMobileNo.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtAadhaarNo.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtUrnNo.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtFetchAadhaarNo.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtAge.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtPincode.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtFetchPincode.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtFetchUrnNo.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtDateOfBirth.Attributes.Add("onchange", "javascript:Getdateofbirth();");
            txtAge.Attributes.Add("onchange", "javascript:GetAge();");
            txtAge.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            AATFillZone();
            GetAffiliatedProvider();
            //fillUserDetails(Convert.ToString(Session["entitycode"]).ToString());
            UserGroupAAtHospDetails();
            if (lblUserGroup.Text.Trim().Equals("DPH"))
            {
                DMS1.Visible = true;
                DMS2.Visible = true;
            }
            if (Request.QueryString["REFNO"] != null)
            {
                loadPatientData();
            }
        }


    }
    protected void  UserGroupAAtHospDetails()
    {
        if (DdlProvider.SelectedIndex != 0)
        {
            DataTable dtHosp = objWellnessBAL.getUserGroupAAtHospDetails(Convert.ToString(Session["entitycode"]));
            if (dtHosp.Rows.Count > 0)
            {
                lblUserGroup.Text = dtHosp.Rows[0]["SERVICETYPE"].ToString();
                if (ddlEntityDistrict.Items.FindByText(dtHosp.Rows[0]["DISTRICT_CODE"].ToString().ToUpper()) != null)
                {
                    ddlEntityDistrict.ClearSelection();
                    ddlEntityDistrict.Items.FindByText(dtHosp.Rows[0]["DISTRICT_CODE"].ToString().ToUpper()).Selected = true;
                }
                AATFillBlock(ddlEntityDistrict.SelectedValue);
                ddlBlock.ClearSelection();
                //txtDistrict.Text = dtHosp.Rows[0]["LOC"].ToString();
                //txtService.Text = dtHosp.Rows[0]["HOSP_SERVICE"].ToString();
                //txtDepartment.Text = dtHosp.Rows[0]["HOSP_DEPARTMENT"].ToString();
            }
        }
    }
    //protected void fillUserDetails(string userID)
    //{
    //    NewUserBAL BAL = new NewUserBAL();
    //    logindetails BO = new logindetails();
    //    ////AATFillZone();
    //    BO = BAL.RetrivePowerUser(userID);
    //    if (BO != null)
    //    {
    //        ////ddlDistrict.ClearSelection();
    //        ////ddlDistrict.SelectedValue = BO.AAT_DISTRICT;
    //        AATFillBlock(BO.DISTRICT);
    //        ddlBlock.ClearSelection();
    //        ddlBlock.SelectedValue = BO.BLOCK;
    //    }
    //    fillPHCName(BO.DISTRICT, BO.AAT_BLOCK);
    //    fillHSCName(BO.AAT_DISTRICT, BO.AAT_BLOCK);
    //}
    private void AATFillBlock(string dist_code)
    {
        DataTable getAffBlockdT = null;
        try
        {
            ddlBlock.Items.Clear();
            WellnessBAL objWellnessBAL = new WellnessBAL();
            getAffBlockdT = objWellnessBAL.GetAATAffBlock(dist_code);
            ddlBlock.DataSource = getAffBlockdT;
            ddlBlock.DataTextField = Convert.ToString(getAffBlockdT.Columns[1]);
            ddlBlock.DataValueField = Convert.ToString(getAffBlockdT.Columns[0]);
            ddlBlock.DataBind();
            ddlBlock.Items.Insert(0, "Select");
            ddlBlock.Items[0].Value = "0";
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void GetAffiliatedProvider()
    {
        DataTable AffInsDT = null;
        DataTable getAffTPAdT = null;
        objNewEntityBAL = new NewEntityBAL();
        //string TPACodeY = "";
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
            }
            //if (DdlProvider.Items.Count == 1)
            //{
            //    ViewState["TPAPAYER"] = "Y";
            //}

        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
            if (AffInsDT != null) AffInsDT.Dispose();
            objNewEntityBAL = null;
        }
    }


    private void AATFillZone()
    {
        DataTable getAffAATdT = null;
        try
        {
            ddlDistrict.Items.Clear();
            if (Cache["AATAffZone"] == null)
            {
                objWellnessBAL.GetAATAffZone();
            }
            getAffAATdT = new DataTable();
            getAffAATdT = (DataTable)Cache["AATAffZone"];
            ddlDistrict.DataSource = getAffAATdT;
            ddlDistrict.DataTextField = Convert.ToString(getAffAATdT.Columns[1]);
            ddlDistrict.DataValueField = Convert.ToString(getAffAATdT.Columns[0]);
            ddlDistrict.DataBind();
            ddlDistrict.Items.Insert(0, "--- Select ---");
            ddlDistrict.Items[0].Value = "0";

            ddlFetchDistrict.Items.Clear();
            ddlFetchDistrict.DataSource = getAffAATdT;
            ddlFetchDistrict.DataTextField = Convert.ToString(getAffAATdT.Columns[1]);
            ddlFetchDistrict.DataValueField = Convert.ToString(getAffAATdT.Columns[0]);
            ddlFetchDistrict.DataBind();
            ddlFetchDistrict.Items.Insert(0, "--- Select ---");
            ddlFetchDistrict.Items[0].Value = "0";

            ddlEntityDistrict.Items.Clear();
            ddlEntityDistrict.DataSource = getAffAATdT;
            ddlEntityDistrict.DataTextField = Convert.ToString(getAffAATdT.Columns[1]);
            ddlEntityDistrict.DataValueField = Convert.ToString(getAffAATdT.Columns[0]);
            ddlEntityDistrict.DataBind();
            ddlEntityDistrict.Items.Insert(0, "--- Select ---");
            ddlEntityDistrict.Items[0].Value = "0";

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblFetchMsg.Text = "";
        String changesFound = "N";
        lblMsg.Text = "";
        string refid = string.Empty;
        if (!FinalValidation())
        {
            return;
        }
        DataTable CompareDt = null;
        CompareDt = (DataTable)ViewState["CompareData"];
        if (CompareDt != null)
        {
            DataRow wellnessinfo = CompareDt.Rows[0];
            if (!(lblPin.Text.Trim().Equals(wellnessinfo["refno"].ToString())))
            {
                changesFound = "Y";
            }
            else if (!(txtPatientName.Text.Trim().Equals(wellnessinfo["PATIENT_NAME"].ToString())))
            {
                changesFound = "Y";
            }
            else if (!(txtDateOfBirth.Text.Trim().Equals(wellnessinfo["DATE_OF_BIRTH1"].ToString())))
            {
                changesFound = "Y";
            }
            else if (!(txtAge.Text.Trim().Equals(wellnessinfo["AGE"].ToString())))
            {
                changesFound = "Y";
            }
            else if (!(DDlage.SelectedValue.Trim().Equals(wellnessinfo["AGE_TIME"].ToString())) && (string.IsNullOrEmpty(wellnessinfo["AGE_TIME"].ToString())) && DDlage.SelectedIndex > 0)
            {
                changesFound = "Y";
            }
            else if (!(ddlGender.SelectedValue.Trim().Equals(wellnessinfo["GENDER"].ToString())))
            {
                changesFound = "Y";
            }
            else if (!(DdlProvider.SelectedValue.Trim().Equals(wellnessinfo["TPA_CODE"].ToString())))
            {
                changesFound = "Y";
            }
            else if (!(txtMobileNo.Text.Trim().Equals(wellnessinfo["MOBILE"].ToString())))
            {
                changesFound = "Y";
            }
            else if (!(txtAddress.Text.Trim().Equals(wellnessinfo["ADDRESS"].ToString())))
            {
                changesFound = "Y";
            }
            else if (!(txtTaluk.Text.Trim().Equals(wellnessinfo["PATIENT_TALUK"].ToString())))
            {
                changesFound = "Y";
            }
            else if (!(ddlDistrict.SelectedValue.Trim().Equals(wellnessinfo["PATIENT_DISTRICT"].ToString())))
            {
                changesFound = "Y";
            }           
            else if (!(txtState.Text.Trim().Equals(wellnessinfo["PATIENT_STATE"].ToString())))
            {
                changesFound = "Y";
            }
            else if (!(txtCountry.Text.Trim().Equals(wellnessinfo["PATIENT_COUNTRY"].ToString())))
            {
                changesFound = "Y";
            }
            else if (!(txtPincode.Text.Trim().Equals(wellnessinfo["PINCODE"].ToString())))
            {
                changesFound = "Y";
            }
            else if (!(ddlLocalityType.SelectedItem.Text.Trim().Equals(wellnessinfo["LOCALITY_TYPE"].ToString())))
            {
                changesFound = "Y";
            }
            else if (!(ddlVillageTownCity.SelectedValue.Trim().Equals(wellnessinfo["PATIENT_VILLAGE"].ToString())))
            {
                changesFound = "Y";
            }
            else if (!(txtAadhaarNo.Text.Trim().Equals(wellnessinfo["AADHAARNO"].ToString())))
            {
                changesFound = "Y";
            }
            else if (!(txtFamilyCardNo.Text.Trim().Equals(wellnessinfo["FAMILY_CARD_NO"].ToString())))
            {
                changesFound = "Y";
            }
            else if (!(txtUrnNo.Text.Trim().Equals(wellnessinfo["CMCHISTNNO"].ToString())))
            {
                changesFound = "Y";
            }
            else if (!(txtHmisNo.Text.Trim().Equals(wellnessinfo["HMISNO"].ToString())))
            {
                changesFound = "Y";
            }
            if (!(ddlBlock.SelectedValue.Trim().Equals(wellnessinfo["BLOCK"].ToString())) && ddlBlock.SelectedIndex > 0)
            {
                changesFound = "Y";
            }
            else if (!(ddlPHC.SelectedValue.Trim().Equals(wellnessinfo["PHC"].ToString())) && ddlPHC.SelectedIndex > 0)
            {
                changesFound = "Y";
            }
            else if (!(ddlHSC.SelectedValue.Trim().Equals(wellnessinfo["HSC"].ToString())) && ddlHSC.SelectedIndex > 0)
            {
                changesFound = "Y";
            }
            else if (!(txtVHN.Text.Trim().Equals(wellnessinfo["VHN"].ToString()))  )
            {
                changesFound = "Y";
            }
        }
        else
        {
            changesFound = "Y";
        }


        if (changesFound.Equals("Y"))
        {
            WellnessCheckupBO.REFNO = lblPin.Text.Trim();
            WellnessCheckupBO.HOSPCODE = Convert.ToString(Session["entitycode"]);
            WellnessCheckupBO.TPACODE = DdlProvider.SelectedValue.ToString().Trim();
            WellnessCheckupBO.PATIENT_NAME = txtPatientName.Text.Trim();
            if (txtDateOfBirth.Text.Length > 0)
            {
                WellnessCheckupBO.DATE_OF_BIRTH = Convert.ToString(txtDateOfBirth.Text.Trim());
            }
            else
            {
                WellnessCheckupBO.DATE_OF_BIRTH = "";
            }
            if (txtAge.Text.ToString().Trim().Length > 0)
            {
                WellnessCheckupBO.AGE = Convert.ToInt32(txtAge.Text.ToString().Trim());
            }
            else
            {
                WellnessCheckupBO.AGE = 0;
            }
            WellnessCheckupBO.AGE_TIME = DDlage.SelectedValue.Trim();
            WellnessCheckupBO.GENDER = ddlGender.SelectedValue.Trim();
            WellnessCheckupBO.MOBILE = txtMobileNo.Text.Trim();
            WellnessCheckupBO.ADDRESS = txtAddress.Text.Trim();
            WellnessCheckupBO.PATIENT_VILLAGE = ddlVillageTownCity.SelectedValue.ToString().Trim();
            WellnessCheckupBO.PATIENT_TALUK = txtTaluk.Text.Trim();
            WellnessCheckupBO.PATIENT_DISTRICT = ddlDistrict.SelectedValue.ToString().Trim();
            WellnessCheckupBO.PATIENT_STATE = txtState.Text.Trim();
            WellnessCheckupBO.PATIENT_COUNTRY = txtCountry.Text.Trim();
            WellnessCheckupBO.PINCODE = txtPincode.Text.Trim();
            WellnessCheckupBO.LOCALITY_TYPE = ddlLocalityType.SelectedItem.Text.ToString();
            string aadhaarno = String.IsNullOrEmpty(Request.Form["txtAadhaarNo"]) ? txtAadhaarNo.Text.Trim() : Request.Form["txtAadhaarNo"];
            if (aadhaarno.Length > 0)
            {
                WellnessCheckupBO.AADHAARNO = Convert.ToInt64(aadhaarno.Trim());
            }
            WellnessCheckupBO.FAMILY_CARD_NO = txtFamilyCardNo.Text.Trim();
            WellnessCheckupBO.CMCHISTNNO = txtUrnNo.Text.Trim();
            WellnessCheckupBO.HMISNO = txtHmisNo.Text.Trim();
            if (ddlBlock.SelectedIndex > 0)
            {
                WellnessCheckupBO.BLOCK = ddlBlock.SelectedValue.ToString().Trim();
            }
            if (ddlPHC.SelectedIndex > 0)
            {
                WellnessCheckupBO.PHC = ddlPHC.SelectedValue.ToString().Trim();
            }
            if (ddlHSC.SelectedIndex > 0)
            {
                WellnessCheckupBO.HSC = ddlHSC.SelectedValue.ToString().Trim();
            }
            WellnessCheckupBO.VHN = txtVHN.Text.Trim();
            WellnessCheckupBO.USERROLE = Convert.ToString(Session["userRole"]);
            WellnessCheckupBO.SUBMIT_BY = Convert.ToString(Session["userid"]);

            string refnoprefix = "";

            refid = objWellnessBAL.Wellness_Insert(WellnessCheckupBO, refnoprefix);
        }
        else
        {
            refid = lblPin.Text.Trim();
        }
        Response.Redirect("WellnessClinical.aspx?REFNO=" + refid + "&Entry=Y");
        if (lblPin.Text.Trim().Length > 3)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Updated Sucessfully for Refno " + refid + "!!!');", true);
            lblMsg.Text = "Updated Sucessfully for Refno " + refid + "!!!";
            btnSave.Enabled = false;
        }
    }
    private void FillGridView()
    {
        DataTable globalDataTable = new DataTable();
        try
        {

            string Cachekey = "Checkup_Inbox_" + Session.SessionID;
            if (Cache[Cachekey] != null)
            {
                Cache.Remove(Cachekey);
            }
            if (Cache[Cachekey] == null)
            {
                string refno = txtFetchPIN.Text.Trim();
                string aadhaarNo = String.IsNullOrEmpty(Request.Form["txtFetchAadhaarNo"]) ? txtFetchAadhaarNo.Text.Trim() : Request.Form["txtFetchAadhaarNo"];
                string rationcardno = txtFetchFamilyCardNo.Text.Trim();
                string patientName = txtFetchPatientName.Text.Trim();
                string mobileNo = txtFetchMobileNo.Text.Trim();
                string urnno = txtFetchUrnNo.Text.Trim();
                string district = string.Empty;
                string localitytype = string.Empty;
                string villagetowncity = string.Empty;
                if (ddlFetchDistrict.SelectedIndex != 0)
                {
                    district = ddlFetchDistrict.SelectedValue.ToString().Trim();
                }
                if (ddlFetchLocalityType.SelectedIndex != 0)
                {
                    localitytype = ddlFetchLocalityType.SelectedValue.ToString().Trim();
                }
                if (ddlFetchVillageTownCity.SelectedIndex != 0)
                {
                    villagetowncity = ddlFetchVillageTownCity.SelectedValue.ToString().Trim();
                }
                string taluk = txtFetchTaluk.Text.Trim();
                string pincode = txtPincode.Text.Trim();
                string gender = ddlFetchGender.SelectedValue.ToString().Trim();
                string hmisipno = txtHmisNo.Text.Trim();
                //string tpacode = DdlProvider.SelectedValue.ToString().Trim();
                string tpacode = string.Empty;
                string hospcode = Session["entitycode"].ToString();
                //Int16 noofdays = 60;
                int CacheExp = 5;
                //lblFetchMsg.Text = refno + "---rn" + aadhaarNo + "---an" + rationcardno + "---rc" + patientName + "---pn" + mobileNo + "---mn" + urnno + "---urn" + district + "---di" + localitytype + "---lt" + villagetowncity + "---v" + taluk + "---t" + pincode + "---pc" + gender + "---gen" + hmisipno + "---hmi" + tpacode + "---tpa" + hospcode + "---hos";
                globalDataTable = objWellnessBAL.GetWellness_Checkup(refno, aadhaarNo, rationcardno, patientName, mobileNo, urnno, district, localitytype, villagetowncity, taluk, pincode, gender, hmisipno, tpacode, hospcode);
                Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                dgrdsearch.AllowSorting = true;

            }
            if (globalDataTable.Rows.Count < 1)
            {
                //LBLmsg.Text = " There is no Item to Show !!";
                lblFetchMsg.Text = "Data Not Found";
            }
            else 
            {
                ModalPopupExtender3.Show();
            }
             
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }
   
    protected void btnFetch_Click(object sender, EventArgs e)
    {
        lblFetchMsg.Text = "";
        lblMsg.Text = "";
        
        
        //Panel1.Visible = true;
        //ModalPopupExtenderID.Show();
        if (!FetchValidation())
        {
            return;
        }
        string Cachekey = "Checkup_Inbox_" + Session.SessionID;
        Cache.Remove(Cachekey);
        FillGridView();

        ////dhtmlwindow.open("googlebox", "iframe", "../AAT/WellnessCheckupInbox.aspx?refno=" + refno + "", "Claims Resettlement Process", "width=1000px,height=450px,resize=1,scrolling=1,center=1", "recal")
        ////ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../AAT/WellnessCheckupInbox.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
        //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../AAT/WellnessCheckupInbox.aspx?refno=sdd&hid=cxc','popup_window','menubar=0,scrollbars=1,resizable=1,height=600,width=850');popup_window.focus();", true);

        //DataSet wellnessData = null;
        //wellnessData = new DataSet();
        //DataTable wellnessDT = null;
        //wellnessData = objWellnessBAL.GetWellnessrDisplay(txtFetchPIN.Text.Trim(), "0", txtFetchAadhaarNo.Text.Trim());
        //wellnessDT = wellnessData.Tables[0];
        //if (wellnessDT.Rows.Count > 0)
        //{
        //    txtFetchPIN.Enabled = false;
        //    txtFetchAadhaarNo.Enabled = false;
        //    btnFetch.Enabled = false;
        //    DataRow wellnessinfo = wellnessDT.Rows[0];
        //    lblPin.Text = wellnessinfo["refno"].ToString();
        //    txtPatientName.Text = wellnessinfo["PATIENT_NAME"].ToString();
        //    txtDateOfBirth.Text = wellnessinfo["DATE_OF_BIRTH"].ToString();
        //    txtAge.Text = wellnessinfo["AGE"].ToString();
        //    if (DDlage.Items.FindByValue(wellnessinfo["AGE_TIME"].ToString()) != null)
        //    {
        //        DDlage.ClearSelection();
        //        DDlage.Items.FindByValue(wellnessinfo["AGE_TIME"].ToString()).Selected = true;
        //    }
        //    if (ddlGender.Items.FindByValue(wellnessinfo["GENDER"].ToString()) != null)
        //    {
        //        ddlGender.ClearSelection();
        //        ddlGender.Items.FindByValue(wellnessinfo["GENDER"].ToString()).Selected = true;
        //    }
        //    txtMobileNo.Text = wellnessinfo["MOBILE"].ToString();

        //    txtAddress.Text = wellnessinfo["ADDRESS"].ToString();
        //    //txtVillage.Text = wellnessinfo["PATIENT_VILLAGE"].ToString();
        //    txtTaluk.Text = wellnessinfo["PATIENT_TALUK"].ToString();
        //    //TxtDistrict.Text = wellnessinfo["PATIENT_DISTRICT"].ToString();
        //    //if (ddlDistrict.Items.FindByValue(wellnessinfo["PATIENT_DISTRICT"].ToString()) != null)
        //    //{
        //    //    ddlDistrict.ClearSelection();
        //    //    ddlDistrict.Items.FindByValue(wellnessinfo["PATIENT_DISTRICT"].ToString()).Selected = true;
        //    //}
        //    //if (ddlBlock.Items.FindByValue(wellnessinfo["BLOCK"].ToString()) != null)
        //    //{
        //    //    ddlBlock.ClearSelection();
        //    //    ddlBlock.Items.FindByValue(wellnessinfo["BLOCK"].ToString()).Selected = true;
        //    //}
        //    txtState.Text = wellnessinfo["PATIENT_STATE"].ToString();
        //    txtCountry.Text = wellnessinfo["PATIENT_COUNTRY"].ToString();
        //    txtPincode.Text = wellnessinfo["PINCODE"].ToString();
        //    if (ddlLocalityType.Items.FindByText(wellnessinfo["LOCALITY_TYPE"].ToString()) != null)
        //    {
        //        ddlLocalityType.ClearSelection();
        //        ddlLocalityType.Items.FindByText(wellnessinfo["LOCALITY_TYPE"].ToString()).Selected = true;
        //    }
        //    VillageTownCity(ddlLocalityType.SelectedItem.Text.ToString(), ddlDistrict.SelectedValue.ToString().Trim());
        //    if (ddlVillageTownCity.Items.FindByValue(wellnessinfo["PATIENT_VILLAGE"].ToString()) != null)
        //    {
        //        ddlVillageTownCity.ClearSelection();
        //        ddlVillageTownCity.Items.FindByValue(wellnessinfo["PATIENT_VILLAGE"].ToString()).Selected = true;
        //    }
        //    txtAadhaarNo.Text = wellnessinfo["AADHAARNO"].ToString();
        //    txtFamilyCardNo.Text = wellnessinfo["FAMILY_CARD_NO"].ToString();
        //    txtCmchistn.Text = wellnessinfo["CMCHISTNNO"].ToString();
        //    if (ddlPHC.Items.FindByValue(wellnessinfo["PHC"].ToString()) != null)
        //    {
        //        ddlPHC.ClearSelection();
        //        ddlPHC.Items.FindByValue(wellnessinfo["PHC"].ToString()).Selected = true;
        //    }
        //    if (ddlHSC.Items.FindByValue(wellnessinfo["HSC"].ToString()) != null)
        //    {
        //        ddlHSC.ClearSelection();
        //        ddlHSC.Items.FindByValue(wellnessinfo["HSC"].ToString()).Selected = true;
        //    }
        //    txtVHN.Text = wellnessinfo["VHN"].ToString();
        //}
        //else
        //{
        //    lblFetchMsg.Text = "Data Not Found !!!";
        //}pa
    }

    protected void loadPatientData()
    {
        DataSet wellnessData = null;
        wellnessData = new DataSet();
        DataTable wellnessDT = null;
        wellnessData = objWellnessBAL.GetWellnessrDisplay(Request.QueryString["REFNO"].ToString(), "0", lblUserGroup.Text.Trim());
        wellnessDT = wellnessData.Tables[0];
        if (wellnessDT.Rows.Count > 0)
        {
            txtFetchPIN.Enabled = false;
            txtFetchAadhaarNo.Enabled = false;
            txtFetchFamilyCardNo.Enabled = false;
            txtFetchPatientName.Enabled = false;
            txtFetchMobileNo.Enabled = false;
            txtFetchUrnNo.Enabled = false;
            ddlFetchDistrict.Enabled = false;
            ddlFetchLocalityType.Enabled = false;
            ddlFetchVillageTownCity.Enabled = false;
            txtFetchTaluk.Enabled = false;
            txtFetchPincode.Enabled = false;
            ddlFetchGender.Enabled = false;
            txtFetchHmisNo.Enabled = false;
            btnFetch.Enabled = false;
            DataRow wellnessinfo = wellnessDT.Rows[0];
            lblPin.Text = wellnessinfo["refno"].ToString();
            txtPatientName.Text = wellnessinfo["PATIENT_NAME"].ToString();
            txtDateOfBirth.Text = wellnessinfo["DATE_OF_BIRTH1"].ToString();
            txtAge.Text = wellnessinfo["AGE"].ToString();
            if (DDlage.Items.FindByValue(wellnessinfo["AGE_TIME"].ToString()) != null)
            {
                DDlage.ClearSelection();
                DDlage.Items.FindByValue(wellnessinfo["AGE_TIME"].ToString()).Selected = true;
            }
            if (ddlGender.Items.FindByValue(wellnessinfo["GENDER"].ToString()) != null)
            {
                ddlGender.ClearSelection();
                ddlGender.Items.FindByValue(wellnessinfo["GENDER"].ToString()).Selected = true;
            }
            if (DdlProvider.Items.FindByValue(wellnessinfo["TPA_CODE"].ToString()) != null)
            {
                DdlProvider.ClearSelection();
                DdlProvider.Items.FindByValue(wellnessinfo["TPA_CODE"].ToString()).Selected = true;
            }
            txtMobileNo.Text = wellnessinfo["MOBILE"].ToString();

            txtAddress.Text = wellnessinfo["ADDRESS"].ToString();
            //txtVillage.Text = wellnessinfo["PATIENT_VILLAGE"].ToString();
            txtTaluk.Text = wellnessinfo["PATIENT_TALUK"].ToString();
            //TxtDistrict.Text = wellnessinfo["PATIENT_DISTRICT"].ToString();
            if (ddlDistrict.Items.FindByValue(wellnessinfo["PATIENT_DISTRICT"].ToString()) != null)
            {
                ddlDistrict.ClearSelection();
                ddlDistrict.Items.FindByValue(wellnessinfo["PATIENT_DISTRICT"].ToString()).Selected = true;
                ddlLocalityType.Items.Clear();
                ddlLocalityType.Items.AddRange(objWellnessBAL.GetAllLocalityType());
            }
          
            txtState.Text = wellnessinfo["PATIENT_STATE"].ToString();
            txtCountry.Text = wellnessinfo["PATIENT_COUNTRY"].ToString();
            txtPincode.Text = wellnessinfo["PINCODE"].ToString();

            if (ddlLocalityType.Items.FindByText(wellnessinfo["LOCALITY_TYPE"].ToString()) != null)
            {
                ddlLocalityType.ClearSelection();
                ddlLocalityType.Items.FindByText(wellnessinfo["LOCALITY_TYPE"].ToString()).Selected = true;
            }
            VillageTownCity(ddlLocalityType.SelectedItem.Text.ToString(), ddlDistrict.SelectedValue.ToString().Trim());
            if (ddlVillageTownCity.Items.FindByValue(wellnessinfo["PATIENT_VILLAGE"].ToString()) != null)
            {
                ddlVillageTownCity.ClearSelection();
                ddlVillageTownCity.Items.FindByValue(wellnessinfo["PATIENT_VILLAGE"].ToString()).Selected = true;
            }
            //txtAadhaarNo.Text = wellnessinfo["AADHAARNO"].ToString();
            string AADHAARNos = wellnessinfo["AADHAARNO"].ToString();
            txtAadhaarNo.Attributes.Add("value", AADHAARNos);
            txtFamilyCardNo.Text = wellnessinfo["FAMILY_CARD_NO"].ToString();
            txtUrnNo.Text = wellnessinfo["CMCHISTNNO"].ToString();
            txtHmisNo.Text = wellnessinfo["HMISNO"].ToString();
            if (lblUserGroup.Text.Trim().Equals("DPH"))
            {
                if (ddlBlock.Items.FindByValue(wellnessinfo["BLOCK"].ToString()) != null)
                {
                    ddlBlock.ClearSelection();
                    ddlBlock.Items.FindByValue(wellnessinfo["BLOCK"].ToString()).Selected = true;
                }
                fillPHCName(ddlEntityDistrict.SelectedValue, ddlBlock.SelectedValue);
                fillHSCName(ddlEntityDistrict.SelectedValue, ddlBlock.SelectedValue);

                if (ddlPHC.Items.FindByValue(wellnessinfo["PHC"].ToString()) != null)
                {
                    ddlPHC.ClearSelection();
                    ddlPHC.Items.FindByValue(wellnessinfo["PHC"].ToString()).Selected = true;
                }
                if (ddlHSC.Items.FindByValue(wellnessinfo["HSC"].ToString()) != null)
                {
                    ddlHSC.ClearSelection();
                    ddlHSC.Items.FindByValue(wellnessinfo["HSC"].ToString()).Selected = true;
                }
                txtVHN.Text = wellnessinfo["VHN"].ToString();
            }
            ViewState["CompareData"] = wellnessDT;
        }
        else
        {
            lblFetchMsg.Text = "Data Not Found !!!";
        }
    }

    private bool FetchValidation()
    {
        txtFetchAadhaarNo.Text = String.IsNullOrEmpty(Request.Form["txtFetchAadhaarNo"]) ? txtFetchAadhaarNo.Text.Trim() : Request.Form["txtFetchAadhaarNo"];
        if (txtFetchPIN.Text.Length < 3 && txtFetchAadhaarNo.Text.Length < 3 && txtFetchFamilyCardNo.Text.Length < 3 && txtFetchPatientName.Text.Length < 3 && txtFetchMobileNo.Text.Length < 3 && txtFetchUrnNo.Text.Length < 3 && ddlFetchDistrict.SelectedIndex == 0 && ddlFetchLocalityType.SelectedIndex == 0 && ddlFetchVillageTownCity.SelectedIndex == 0 && txtFetchTaluk.Text.Length < 3 && txtFetchPincode.Text.Length < 3 && ddlFetchGender.SelectedIndex == 0 && txtFetchHmisNo.Text.Length < 3)
        {
            lblFetchMsg.Text = "Please give values to Fetch Data !!!";
            return false;
        }
        else if (IsNumeric(txtFetchAadhaarNo.Text.Trim()) == false && txtFetchAadhaarNo.Text.Length > 0)
        {
            lblFetchMsg.Text = "Please Enter Aadhar CardNo in Numbers to Fetch Data !!!";
            return false;
        }
        else if (Convert.ToInt32(txtFetchAadhaarNo.Text.Length) != 12 && txtFetchAadhaarNo.Text.Length > 0)
        {
            lblFetchMsg.Text = "Please Enter 12 digit Aadhar CardNo to Fetch Data !!!";
            return false;
        }
        else if (IsNumeric(txtFetchMobileNo.Text.Trim()) == false && txtFetchMobileNo.Text.Length > 0)
        {
            lblMsg.Text = "Please Enter Mobile No in Numbers !!!";
            return false;
        }
        else if (txtFetchMobileNo.Text.Length != 10 && txtFetchMobileNo.Text.Length > 0)
        {
            lblMsg.Text = "Please Enter 10 digit Mobile No !!!";
            return false;
        }
        else if (IsNumeric(txtFetchPincode.Text.Trim()) == false && txtFetchPincode.Text.Length > 0)
        {
            lblMsg.Text = "Please Enter Pincode in Numbers !!!";
            return false;
        }
        else if (txtFetchPincode.Text.Length != 6 && txtFetchPincode.Text.Length > 0)
        {
            lblMsg.Text = "Please Enter 6 digit Pincode !!!";
            return false;
        }
        return true;
    }
    public static bool IsNumeric(string checkvalue)
    {
        foreach (char c in checkvalue)
        {
            if (!char.IsDigit(c) && c != '.')
            {
                return false;
            }
        }

        return true;
    }
    private bool FinalValidation()
    {
        txtAadhaarNo.Text = String.IsNullOrEmpty(Request.Form["txtAadhaarNo"]) ? txtAadhaarNo.Text.Trim() : Request.Form["txtAadhaarNo"];
        if (txtPatientName.Text.Length < 3)
        {
            lblMsg.Text = "Please enter the Patient name !!!";
            return false;
        }
        else if (ddlGender.SelectedIndex == 0)
        {
            lblMsg.Text = "Please Select the Gender !!!";
            return false;
        }
        if (DDlage.SelectedIndex == 0 && txtDateOfBirth.Text.Length == 0 && txtAge.Text.Length == 0)
        {
            lblMsg.Text = "Please Select the Age or Date of Birth !!!";
            return false;
        }
        else if (DDlage.SelectedIndex != 0 && txtAge.Text.Length == 0)
        {
            lblMsg.Text = "Please Enter the Age !!!";
            return false;
        }
        else if (DDlage.SelectedIndex == 0 && txtAge.Text.Length > 0)
        {
            lblMsg.Text = "Please Select the Age in years/months/days !!!";
            return false;
        }
        else if (DDlage.SelectedIndex != 0 && IsNumeric(txtAge.Text.Trim()) == false)
        {
            lblMsg.Text = "Please Enter the Age in Numbers !!!";
            return false;
        }
        //else if (DDlage.SelectedIndex != 0 && txtDateOfBirth.Text.Length > 0 && txtAge.Text.Length > 0)
        //{
        //    lblMsg.Text = "Please Select any one Age or Date of Birth !!!";
        //    txtDateOfBirth.Text = string.Empty;
        //    txtAge.Text = string.Empty;
        //    DDlage.SelectedIndex = 0;
        //    return false;
        //}
        else if (DdlProvider.SelectedIndex == 0 )
        {
            lblMsg.Text = "Please Select the TPA/Payer !!!";
            return false;
        }
        //else if (txtAge.Text.Length != 0 && txtDateOfBirth.Text.Length != 0)
        //{
        //    lblMsg.Text = "Please Select the Age or Date of Birth don't select the both !!!";
        //    return false;
        //}         
        else if (txtMobileNo.Text.Length != 10)
        {
            lblMsg.Text = "Please Enter 10 digit Mobile No !!!";
            return false;
        }
        else if (IsNumeric(txtMobileNo.Text.Trim()) == false && txtMobileNo.Text.Length > 0)
        {
            lblMsg.Text = "Please Enter Mobile No in Numbers !!!";
            return false;
        }
        //else if (txtTaluk.Text.Length < 3)
        //{
        //    lblMsg.Text = "Please Enter the Taluk !!!";
        //    return false;
        //}
        else if (ddlDistrict.SelectedIndex == 0)
        {
            lblMsg.Text = "Please Select the District !!!";
            return false;
        }
        else if (ddlLocalityType.SelectedIndex == 0)
        {
            lblMsg.Text = "Please Select the Locality Type !!!";
            return false;
        }
        else if (ddlVillageTownCity.SelectedIndex == 0)
        {
            lblMsg.Text = "Please Select the Village Town City !!!";
            return false;
        }
        else if (txtAddress.Text.Length < 3)
        {
            lblMsg.Text = "Please Enter the Address !!!";
            return false;
        }
        //else if (txtPincode.Text.Length < 3)
        //{
        //    lblMsg.Text = "Please Enter the pincode !!!";
        //    return false;
        //}
        else if (IsNumeric(txtAadhaarNo.Text.Trim()) == false && txtAadhaarNo.Text.Length > 0)
        {
            lblMsg.Text = "Please Enter Aadhar CardNo in Numbers !!!";
            return false;
        }
        else if (txtAadhaarNo.Text.Length != 12 && txtAadhaarNo.Text.Length > 0)
        {
            lblMsg.Text = "Please Enter 12 digit Aadhar CardNo !!!";
            return false;
        }
        else if (IsNumeric(txtUrnNo.Text.Trim()) == false && txtUrnNo.Text.Length > 0)
        {
            lblMsg.Text = "Please Enter URN No in Numbers !!!";
            return false;
        }
        else if (txtUrnNo.Text.Length != 22 && txtUrnNo.Text.Length > 0)
        {
            lblMsg.Text = "Please Enter 22 digit URN No !!!";
            return false;
        }
        if (lblUserGroup.Text.Trim().Equals("DPH"))
        {
            if (ddlBlock.SelectedIndex == 0)
            {
                lblMsg.Text = "Please Select the Block !!!";
                return false;
            }
            if (ddlPHC.SelectedIndex == 0)
            {
                lblMsg.Text = "Please Select the PHC !!!";
                return false;
            }
            if (ddlHSC.SelectedIndex == 0)
            {
                lblMsg.Text = "Please Select the HSC !!!";
                return false;
            }
            else if (txtVHN.Text.Length < 3)
            {
                lblMsg.Text = "Please Enter the VHN !!!";
                return false;
            }
        }
        if (txtDateOfBirth.Text.Trim().Length > 0)
        {
            DateTime selectedDate;
            string dformat = "dd/MM/yyyy";
            string ddDate = txtDateOfBirth.Text.Trim();
            if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out selectedDate))
            {
            }
            DateTime curDate;
            string cDate = DateTime.Now.ToString(dformat);
            if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
            {
            }

            if (selectedDate > curDate)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Date of birth should be Less than or equal to current date !!!');", true);
                lblMsg.Text = "Date of birth should be Less than or equal to current date !!!";
                return false;
            }
        }

        return true;
    }
    protected void VillageTownCity(string type, string dist_code)
    {
        if (type.Equals("Village"))
        {
            DataTable getAffVillagedT = null;
            try
            {
                ddlVillageTownCity.Items.Clear();
                if (Cache["AATAffVillage"] != null)
                {
                    Cache.Remove("AATAffVillage");
                }
                if (Cache["AATAffVillage"] == null)
                {
                    objWellnessBAL.GetAATAffVillage(dist_code);
                }
                getAffVillagedT = new DataTable();
                getAffVillagedT = (DataTable)Cache["AATAffVillage"];
                ddlVillageTownCity.DataSource = getAffVillagedT;
                ddlVillageTownCity.DataTextField = Convert.ToString(getAffVillagedT.Columns[1]);
                ddlVillageTownCity.DataValueField = Convert.ToString(getAffVillagedT.Columns[0]);
                ddlVillageTownCity.DataBind();
                ddlVillageTownCity.Items.Insert(0, "--- Select ---");
                ddlVillageTownCity.Items[0].Value = "0";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        else if (type.Equals("Town"))
        {
            DataTable getAffTowndT = null;
            try
            {
                ddlVillageTownCity.Items.Clear();
                if (Cache["AATAffTown"] != null)
                {
                    Cache.Remove("AATAffTown");
                }
                if (Cache["AATAffTown"] == null)
                {
                    objWellnessBAL.GetAATAffTown(dist_code);
                }
                getAffTowndT = new DataTable();
                getAffTowndT = (DataTable)Cache["AATAffTown"];
                ddlVillageTownCity.DataSource = getAffTowndT;
                ddlVillageTownCity.DataTextField = Convert.ToString(getAffTowndT.Columns[1]);
                ddlVillageTownCity.DataValueField = Convert.ToString(getAffTowndT.Columns[0]);
                ddlVillageTownCity.DataBind();
                ddlVillageTownCity.Items.Insert(0, "--- Select ---");
                ddlVillageTownCity.Items[0].Value = "0";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        else if (type.Equals("City"))
        {
            DataTable getAffCitydT = null;
            try
            {
                ddlVillageTownCity.Items.Clear();
                if (Cache["AATAffCity"] != null)
                {
                    Cache.Remove("AATAffCity");
                }
                if (Cache["AATAffCity"] == null)
                {
                    objWellnessBAL.GetAATAffCity(dist_code);
                }
                getAffCitydT = new DataTable();
                getAffCitydT = (DataTable)Cache["AATAffCity"];
                ddlVillageTownCity.DataSource = getAffCitydT;
                ddlVillageTownCity.DataTextField = Convert.ToString(getAffCitydT.Columns[1]);
                ddlVillageTownCity.DataValueField = Convert.ToString(getAffCitydT.Columns[0]);
                ddlVillageTownCity.DataBind();
                ddlVillageTownCity.Items.Insert(0, "--- Select ---");
                ddlVillageTownCity.Items[0].Value = "0";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
    protected void ddlLocalityType_SelectedIndexChanged(object sender, EventArgs e)
    {
        VillageTownCity(ddlLocalityType.SelectedItem.Text.ToString(), ddlDistrict.SelectedValue.ToString().Trim());
    }

    protected void fillPHCName(string dist_code, string block_code)
    {
        DataTable getPHCNamedT = null;
        try
        {
            ddlPHC.Items.Clear();
            getPHCNamedT = new DataTable();
            getPHCNamedT = objWellnessBAL.GetPHCName(dist_code, block_code);
            ddlPHC.DataSource = getPHCNamedT;
            ddlPHC.DataTextField = Convert.ToString(getPHCNamedT.Columns[1]);
            ddlPHC.DataValueField = Convert.ToString(getPHCNamedT.Columns[0]);
            ddlPHC.DataBind();
            ddlPHC.Items.Insert(0, "--- Select ---");
            ddlPHC.Items[0].Value = "0";
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    protected void fillHSCName(string dist_code, string block_code)
    {
        DataTable getHSCNamedT = null;
        try
        {
            ddlHSC.Items.Clear();
            getHSCNamedT = new DataTable();
            getHSCNamedT = objWellnessBAL.GetHSCName(dist_code, block_code);
            ddlHSC.DataSource = getHSCNamedT;
            ddlHSC.DataTextField = Convert.ToString(getHSCNamedT.Columns[1]);
            ddlHSC.DataValueField = Convert.ToString(getHSCNamedT.Columns[0]);
            ddlHSC.DataBind();
            ddlHSC.Items.Insert(0, "--- Select ---");
            ddlHSC.Items[0].Value = "0";
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    protected void ddlFetchLocalityType_SelectedIndexChanged(object sender, EventArgs e)
    {
        FetchVillageTownCity(ddlFetchLocalityType.SelectedItem.Text.ToString(), ddlFetchDistrict.SelectedValue.ToString().Trim());
    }
    protected void FetchVillageTownCity(string type, string dist_code)
    {
        if (type.Equals("Village"))
        {
            DataTable getAffVillagedT = null;
            try
            {
                ddlFetchVillageTownCity.Items.Clear();
                if (Cache["AATAffVillage"] != null)
                {
                    Cache.Remove("AATAffVillage");
                }
                if (Cache["AATAffVillage"] == null)
                {
                    objWellnessBAL.GetAATAffVillage(dist_code);
                }
                getAffVillagedT = new DataTable();
                getAffVillagedT = (DataTable)Cache["AATAffVillage"];
                ddlFetchVillageTownCity.DataSource = getAffVillagedT;
                ddlFetchVillageTownCity.DataTextField = Convert.ToString(getAffVillagedT.Columns[1]);
                ddlFetchVillageTownCity.DataValueField = Convert.ToString(getAffVillagedT.Columns[0]);
                ddlFetchVillageTownCity.DataBind();
                ddlFetchVillageTownCity.Items.Insert(0, "--- Select ---");
                ddlFetchVillageTownCity.Items[0].Value = "0";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        else if (type.Equals("Town"))
        {
            DataTable getAffTowndT = null;
            try
            {
                ddlFetchVillageTownCity.Items.Clear();
                if (Cache["AATAffTown"] != null)
                {
                    Cache.Remove("AATAffTown");
                }
                if (Cache["AATAffTown"] == null)
                {
                    objWellnessBAL.GetAATAffTown(dist_code);
                }
                getAffTowndT = new DataTable();
                getAffTowndT = (DataTable)Cache["AATAffTown"];
                ddlFetchVillageTownCity.DataSource = getAffTowndT;
                ddlFetchVillageTownCity.DataTextField = Convert.ToString(getAffTowndT.Columns[1]);
                ddlFetchVillageTownCity.DataValueField = Convert.ToString(getAffTowndT.Columns[0]);
                ddlFetchVillageTownCity.DataBind();
                ddlFetchVillageTownCity.Items.Insert(0, "--- Select ---");
                ddlFetchVillageTownCity.Items[0].Value = "0";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        else if (type.Equals("City"))
        {
            DataTable getAffCitydT = null;
            try
            {
                ddlFetchVillageTownCity.Items.Clear();
                if (Cache["AATAffCity"] != null)
                {
                    Cache.Remove("AATAffCity");
                }
                if (Cache["AATAffCity"] == null)
                {
                    objWellnessBAL.GetAATAffCity(dist_code);
                }
                getAffCitydT = new DataTable();
                getAffCitydT = (DataTable)Cache["AATAffCity"];
                ddlFetchVillageTownCity.DataSource = getAffCitydT;
                ddlFetchVillageTownCity.DataTextField = Convert.ToString(getAffCitydT.Columns[1]);
                ddlFetchVillageTownCity.DataValueField = Convert.ToString(getAffCitydT.Columns[0]);
                ddlFetchVillageTownCity.DataBind();
                ddlFetchVillageTownCity.Items.Insert(0, "--- Select ---");
                ddlFetchVillageTownCity.Items[0].Value = "0";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
    protected void btn_click1(object sender, EventArgs e)
    {
        Response.Redirect("WellnessCheckup.aspx");
    }
    //protected void DdlProvider_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    UserGroupAAtHospDetails();
    //}
    protected void ddlDistrict_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlLocalityType.Items.Clear();
        ddlLocalityType.Items.AddRange(objWellnessBAL.GetAllLocalityType());
        ddlVillageTownCity.Items.Clear();
    }
    protected void ddlFetchDistrict_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlFetchLocalityType.Items.Clear();
        ddlFetchLocalityType.Items.AddRange(objWellnessBAL.GetAllLocalityType());
        ddlVillageTownCity.Items.Clear();
    }
    protected void ddlBlock_SelectedIndexChanged(object sender, EventArgs e)
    {
        fillPHCName(ddlEntityDistrict.SelectedValue, ddlBlock.SelectedValue);
        fillHSCName(ddlEntityDistrict.SelectedValue, ddlBlock.SelectedValue);
    }
}
