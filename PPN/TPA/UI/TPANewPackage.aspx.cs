using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;
using System.Configuration;

public partial class PPN_TPA_UI_TPAEFT : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    Excel.Application exclApp;
    PackageBAL objPackageBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT FUNCTIONS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            {
                Response.Redirect(logoutUrl);
            }
            else
            {
                MessageLBL.Text = "";
                //PackageRateTable.Visible = false;
                if (!IsPostBack)
                {
                    TxtHospital.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    TxtHospital.Attributes.Add("OnKeyPress", "javascript:ClearHospcode();");
                    TxtHospital.Attributes.Add("OnPaste", "javascript:return false;");
                    PackageRate.Attributes.Add("OnKeyPress", "javascript:return allownumbers(event);");
                    PackageRate.Attributes.Add("OnPaste", "javascript:return false;");

                    loadGrade();
                    //getProviderDetails();
                    DDLGrade.Items.Insert(0, "Select");
                    DDLGrade.Items[0].Value = "0";
                    //Btn_update.Visible = false;
                    Btnnext.Visible = false;
                    PackageRateTable.Visible = false;
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    //protected void HospitalDDL_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        loadGrade();
    //        HospitalDDL.Enabled = false;
    //    }
    //    catch (HttpException ex)
    //    {
    //        MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
    //    }
    //    catch (Exception ex)
    //    {
    //        MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
    //    }
    //}

    protected void UploadBTN_Click(object sender, EventArgs e)
    {
        System.Data.DataTable oDt = null;
        objPackageBAL = new PackageBAL();
        try
        {
            
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void DDLGrade_SelectedIndexChanged(object sender, EventArgs e)
    {
        
        string providercode = "";
        string payercode = Convert.ToString(Session["entitycode"]);
        string packagegrade = DDLGrade.SelectedItem.Text.ToString();
        DataTable dt = null;
        try
        {
            FillSpecialities();
          
            //objPackageBAL = new PackageBAL();
            //dt = new DataTable();
            //if (HospitalDDL.SelectedIndex > 0)
            //{
            //    providercode = HospitalDDL.SelectedItem.Value;
            //    dt = objPackageBAL.FillPayerProviderPackageRatesGrid(payercode, packagegrade);
            //    GridViewPackageFileListing.DataSource = dt;
            //    GridViewPackageFileListing.DataBind();
            //}
            
            //DataTable dt1 = new DataTable();
            //dt1 = objPackageBAL.FillPayerProviderPackageRatesAffiliation(payercode, packagegrade, providercode);
            //if (dt1.Rows.Count > 0)
            //{
            //    GridViewPackageFileListing.Columns[4].Visible = true;
            //    GridViewPackageFileListing.Columns[5].Visible = true;
            //    Btn_update.Text = "UPDATE";
            //}
            //else
            //{
            //    GridViewPackageFileListing.Columns[4].Visible = false;
            //    GridViewPackageFileListing.Columns[5].Visible = false;
            //    Btn_update.Text = "SAVE";
            //}
            TxtHospital.Enabled = false;
            DDLGrade.Enabled = false;
            Btnnext.Visible = true;
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void GridViewPackageFileListing_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSave.Visible = true;
            BTN_Cancel.Visible = true;
            PackageRateTable.Visible = true;
            //ProcedureLBL.Text = GridViewPackageFileListing.SelectedRow.Cells[2].Text;
            //PackageRate.Text = GridViewPackageFileListing.SelectedRow.Cells[3].Text.Replace("&nbsp;", "");

            //ViewState["procedurecode"] = GridViewPackageFileListing.SelectedDataKey.Value.ToString();
            //ViewState["Procedurename"] = GridViewPackageFileListing.SelectedRow.Cells[2].Text;
            //ViewState["selectRowIndex"] = GridViewPackageFileListing.SelectedDataKey.Value.ToString().Substring(1);

            ProcedureLBL.Text = GridViewPackageFileListing.SelectedRow.Cells[3].Text;
            PackageRate.Text = GridViewPackageFileListing.SelectedRow.Cells[4].Text.Replace("&nbsp;", "");

            ViewState["procedurecode"] = GridViewPackageFileListing.SelectedDataKey.Value.ToString();
            ViewState["Procedurename"] = GridViewPackageFileListing.SelectedRow.Cells[3].Text;
            ViewState["selectRowIndex"] = GridViewPackageFileListing.SelectedDataKey.Value.ToString().Substring(1);
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected bool FinalValidation_Upate()
    {
        HelperBAL objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        if (PackageRate.Text.Trim().Length <3)
        {
            MessageLBL.Text = "Please Enter Package Rate.";
            return false;
        }
        if (PackageRate.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkNumeric(PackageRate.Text.Trim()))
            {
                MessageLBL.Text = specialCharError + " in Package Rates";
                return false;
            }
        }

        return true;
    }
    protected void BtnSave_Click(object sender, EventArgs e)
    {
        objPackageBAL = new PackageBAL();
        string providercode = "";
        string payercode = "";
        string packagegrade = "";
        string procedurecode = "";
        string userid = "";
        try
        {
            if (FinalValidation_Upate())
            {
                payercode = Convert.ToString(Session["entitycode"]);
                packagegrade = DDLGrade.SelectedItem.Text.ToString();
                providercode = HidHospcode.Value;
                userid = Convert.ToString(Session["userid"]);
                procedurecode = Convert.ToString(ViewState["procedurecode"]);

                if (PackageRate.Text.Trim().Length > 0 && providercode.Length > 0)
                {
                    objPackageBAL.UpdatePayerProviderPackageRate(payercode, providercode, procedurecode, packagegrade, PackageRate.Text.Trim(), userid);
                }

                //DataTable dt2 = new DataTable();
                //dt2 = objPackageBAL.FillPayerProviderPackageRatesAffiliation(payercode, packagegrade, providercode);
                //ViewState["datatable"] = dt2;

                DataTable dt = new DataTable();
                dt = objPackageBAL.FillPayerProviderPackageRatesGrid(payercode, providercode, packagegrade, "");
                GridViewPackageFileListing.DataSource = dt;
                GridViewPackageFileListing.DataBind();
                PackageRateTable.Visible = false;
                //ViewState["datatable"] = null;
            }
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception." + ex.Message;
        }
        finally
        {
            PackageRate.Text = "";
        }
    }

    protected void Btn_update_Click(object sender, EventArgs e)
    {
        string payercode = Convert.ToString(Session["entitycode"]);
        string entitytype = Convert.ToString(Session["entitytype"]);
        string userid = Convert.ToString(Session["userid"]);
        string providercode = HidHospcode.Value;
        string packagegrade = DDLGrade.SelectedItem.Text.ToString();
        try
        {
            savepackages(GridViewPackageFileListing,payercode,providercode,packagegrade,userid);
            DataTable dt = new DataTable();
            
            //dt = objPackageBAL.FillPayerProviderPackageRatesGrid(payercode, packagegrade);
            dt = objPackageBAL.FillPayerProviderPackageRatesGrid(payercode, providercode, packagegrade, ddlProcFilter.SelectedItem.Value.ToString());
            GridViewPackageFileListing.DataSource = dt;
            GridViewPackageFileListing.DataBind();

            DataTable dt1 = new DataTable();
            dt1 = objPackageBAL.FillPayerProviderPackageRatesAffiliation(payercode, packagegrade, providercode);
            if (dt1.Rows.Count > 0)
            {
                GridViewPackageFileListing.Columns[5].Visible = true;  // false;
                GridViewPackageFileListing.Columns[6].Visible = true;
                Btn_update.Text = "UPDATE";
            }
            else
            {
                GridViewPackageFileListing.Columns[5].Visible = false;
                GridViewPackageFileListing.Columns[6].Visible = false;
                Btn_update.Text = "SAVE";
            }
            MessageLBL.Text = "Package Rates for " + TxtHospital.Text + " has been successfully updated .";

            //Added by Nithya on 14-02-2017 - reload the packages on dmo page
            //string cachekey = payercode + providercode + "_PR";
            objPackageBAL.CreateCategoryPackageRateCache_New(payercode, providercode, packagegrade);

            //string cachekey1 = payercode + "_PackageCodes";
            PackageICD10MappingBAL pkgBAL = new PackageICD10MappingBAL();
            pkgBAL.GetCPTorPackagecode(payercode);
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void GridViewPackageFileListing_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        string providercode = HidHospcode.Value;
        string packagegrade = DDLGrade.SelectedItem.Text.ToString();
        string payercode = Convert.ToString(Session["entitycode"]);
        DataTable dt = new DataTable();
        try
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chkbox = (CheckBox)e.Row.Cells[0].Controls[1];
                chkbox.Checked = false;
                if (chkbox.ToolTip.ToLower() == "yes")
                {
                    chkbox.Checked = true;
                }               
            }

            //dt = (DataTable)ViewState["datatable"];
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    if (dt.Rows.Count > 0)
            //    {
            //        string procedurecode = GridViewPackageFileListing.DataKeys[e.Row.RowIndex].Values[0].ToString();
            //        foreach (DataRow dr in dt.Rows)
            //        {
            //            if (procedurecode == dr[0].ToString())
            //            {
            //                CheckBox chkbox = (CheckBox)e.Row.Cells[0].Controls[1];
            //                chkbox.Checked = true;
            //                //e.Row.Cells[3].Text = dr[1].ToString();
            //                e.Row.Cells[4].Text = dr[1].ToString();
            //            }
            //        }
            //    }
            //}
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void GridViewPackageFileListing_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string procedurecode = "";
        string procedurename = "";
        string payercode = "";
        string packagegrade = "";
        string providercode = "";
        int index = 0;
        objPackageBAL = new PackageBAL();
        try
        {
            providercode = HidHospcode.Value;
            payercode = Convert.ToString(Session["entitycode"]);
            packagegrade = DDLGrade.SelectedItem.Text.ToString();
            if (e.CommandName == "AudiTrial")
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                index = row.RowIndex;
                if (row.RowType == DataControlRowType.DataRow)
                {
                    procedurecode = GridViewPackageFileListing.DataKeys[index].Value.ToString();
                }
                procedurename = row.Cells[2].Text.Trim();
                DataTable dt = new DataTable();
                dt = objPackageBAL.FillPackageRatesAuditrial(payercode, providercode, procedurecode, packagegrade);
                if (dt.Rows.Count > 0)
                {
                    TblPackageRateAuditrial.Visible = true;
                    GridPackageRateAuditrial.DataSource = dt;
                    GridPackageRateAuditrial.DataBind();
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }
    }

    protected void Btnnext_Click(object sender, EventArgs e)
    {
        TR_ProcFilter.Visible = true;
        Btn_update.Visible = true;
        string providercode = "";
        string payercode = Convert.ToString(Session["entitycode"]);
        string packagegrade = DDLGrade.SelectedItem.Text.ToString();
        DataTable dt = null;
        DataTable dt2 = new DataTable();
        try
        {
            saveCategory(GV_Specialities);
            objPackageBAL = new PackageBAL();
            dt = new DataTable();
            if (HidHospcode.Value.Length > 0)
            {

                providercode = HidHospcode.Value;
                //dt2 = objPackageBAL.FillPayerProviderPackageRatesAffiliation(payercode, packagegrade, providercode);
                //ViewState["datatable"] = dt2;
                dt = objPackageBAL.FillPayerProviderPackageRatesGrid(payercode, providercode, packagegrade, ddlProcFilter.SelectedItem.Value.ToString());
                GridViewPackageFileListing.DataSource = dt;
                GridViewPackageFileListing.DataBind();
            }
            else
            {
                MessageLBL.Text = "no items to show";
            }
            DataTable dt1 = new DataTable();
            dt1 = objPackageBAL.FillPayerProviderPackageRatesAffiliation(payercode, packagegrade, providercode);
            if (dt1.Rows.Count > 0)
            {
                GridViewPackageFileListing.Columns[5].Visible = false;
                GridViewPackageFileListing.Columns[6].Visible = true;
                Btn_update.Text = "UPDATE";
            }
            else
            {
                GridViewPackageFileListing.Columns[5].Visible = false;
                GridViewPackageFileListing.Columns[6].Visible = false;
                Btn_update.Text = "SAVE";
            }
            DDLGrade.Enabled = false;
            Tr_specialities.Visible = false;
            Btn_update.Visible = true;
            //ViewState["datatable"] = null;
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void GV_Specialities_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        string providercode = HidHospcode.Value;
        string packagegrade = DDLGrade.SelectedItem.Text.ToString();
        string payercode = Convert.ToString(Session["entitycode"]);
        DataTable dt = new DataTable();

        try
        {
            dt = objPackageBAL.FillPayerPackageCategory(payercode, providercode, packagegrade);
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                string category = GV_Specialities.DataKeys[e.Row.RowIndex].Values[0].ToString();
                foreach (DataRow dr in dt.Rows)
                {
                    if (category == dr[0].ToString())
                    {
                        CheckBox chkbox = (CheckBox)e.Row.Cells[0].Controls[1];
                        chkbox.Checked = true;
                        //e.Row.Cells[3].Text = dr[1].ToString();
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    #endregion

    #region PRIVATE METHODS
    private void getProviderDetails()
    {
        System.Data.DataTable getAffHospDT = new System.Data.DataTable();
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string keyEntityCodeCahe = entitycode + "_AFF";
            if (Cache[keyEntityCodeCahe] != null)
                Cache.Remove(keyEntityCodeCahe);

            if (Cache[keyEntityCodeCahe] == null)
            {
                objNewEntityBAL = new NewEntityBAL();
                getAffHospDT = new System.Data.DataTable();
                getAffHospDT = objNewEntityBAL.getProviderDetails(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(25));
            }
            else
            {
                getAffHospDT = (System.Data.DataTable)Cache[keyEntityCodeCahe];
            }

            //HospitalDDL.DataSource = getAffHospDT;
            //HospitalDDL.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            //HospitalDDL.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            //HospitalDDL.DataBind();
            //HospitalDDL.Items.Insert(0, "All");
            //HospitalDDL.Items[0].Value = "0";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception." + ex.Message;
        }
        finally
        {
            if (getAffHospDT != null)
            {
                getAffHospDT.Dispose();
            }
        }
    }

    private void loadGrade()
    {
        DataTable dt = null;
        EntityGradeMasterBAL objEntityGradeMasterBAL = new EntityGradeMasterBAL();
        try
        {
            dt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            //dt1 = objEntityGradeMasterBAL.FillGrademaster(entitycode);
            dt = objEntityGradeMasterBAL.FillPayerPackageGrade(entitycode);
            DDLGrade.DataSource = dt;
            DDLGrade.DataTextField = Convert.ToString(dt.Columns["PROCEDURE_GRADE"]);
            DDLGrade.DataBind();

            DDLGrade.Items.Insert(0, "Select");
            DDLGrade.Items[0].Value = "0";
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
        }
    }

    private void savepackages(GridView GridViewPackageFileListing,string payercode, string providercode,string packagegrade,string userid) 
    {
        objPackageBAL = new PackageBAL();
        try
        {
            DataTable packagedt = new DataTable();
            packagedt.Columns.Add("IsChecked");
            //packagedt.Columns.Add("PROCEDURE_DESCRIPTION");
            packagedt.Columns.Add("PROCEDURECODE");
            packagedt.Columns.Add("GRADE_RATES");
            foreach (GridViewRow gRow in GridViewPackageFileListing.Rows)
            {
                CheckBox chkRole = (CheckBox)gRow.Cells[0].FindControl("chkSelect");
                DataRow dr = packagedt.NewRow();
                if (chkRole.Checked == true)
                {
                    dr["IsChecked"] = 1;
                    //dr["PROCEDURECODE"] = gRow.Cells[1].Text.Trim().ToString();
                    //dr["GRADE_RATES"] = gRow.Cells[3].Text.Trim().ToString();
                    dr["PROCEDURECODE"] = gRow.Cells[2].Text.Trim().ToString();
                    dr["GRADE_RATES"] = gRow.Cells[4].Text.Trim().ToString();
                    packagedt.Rows.Add(dr);
                }
                //else
                //{
                //    dr["IsChecked"] = 0;
                //    //dr["PROCEDURE_DESCRIPTION"] = gRow.Cells[1].Text.Trim().ToString();
                //    dr["PROCEDURECODE"] = gRow.Cells[1].Text.Trim().ToString();
                //    dr["GRADE_RATES"] = gRow.Cells[3].Text.Trim().ToString();
                //}
                //packagedt.Rows.Add(dr);
            }
            objPackageBAL.SavePayerProviderPackageRatesAff(packagedt, payercode, providercode, packagegrade, userid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    private bool FinalValidation()
    {
        if (HidHospcode.Value.Length==0)
        {
            MessageLBL.Text = "Please Select Provider Name .";
            return false;
        }
        else if (DDLGrade.SelectedIndex < 1)
        {
            MessageLBL.Text = "Please Select Grade .";
            return false;
        }
        else
        {
            return true;
        }
    }

    private void FillSpecialities()
    {
        objPackageBAL = new PackageBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt = new DataTable();
        dt = objPackageBAL.FillSpeciality(entitycode);
        if (dt.Rows.Count > 0)
        {
            GV_Specialities.DataSource = dt;
            GV_Specialities.DataBind();
        }
    }

    private void saveCategory(GridView GV_Specialities)
    {
        objPackageBAL = new PackageBAL();
        string payercode = Convert.ToString(Session["entitycode"]);
        string providercode = HidHospcode.Value;
        string grade = DDLGrade.SelectedItem.Text.ToString();
        try
        {
            DataTable categorydt = new DataTable();
            categorydt.Columns.Add("IsChecked");
            categorydt.Columns.Add("category");
            foreach (GridViewRow gRow in GV_Specialities.Rows)
            {
                CheckBox chkRole = (CheckBox)gRow.Cells[0].FindControl("chkSelect1");
                DataRow dr = categorydt.NewRow();
                if (chkRole.Checked == true)
                {
                    dr["ISCHECKED"] = 1;
                    dr["CATEGORY"] = gRow.Cells[1].Text.Trim().ToString();
                    categorydt.Rows.Add(dr);
                }
            }
            objPackageBAL.SavePayerProviderCategory(categorydt, payercode, providercode, grade);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    protected void ddlProcFilter_SelectedIndexChanged(object sender, EventArgs e)
    {
        string payercode = Convert.ToString(Session["entitycode"]);
        string entitytype = Convert.ToString(Session["entitytype"]);
        string userid = Convert.ToString(Session["userid"]);
        string providercode = HidHospcode.Value;
        string packagegrade = DDLGrade.SelectedItem.Text.ToString();
        try
        {
            objPackageBAL = new PackageBAL();
            DataTable dt = new DataTable();
            dt = objPackageBAL.FillPayerProviderPackageRatesGrid(payercode, providercode, packagegrade, ddlProcFilter.SelectedItem.Value.ToString());
            GridViewPackageFileListing.DataSource = dt;
            GridViewPackageFileListing.DataBind();            
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }
    #endregion
}