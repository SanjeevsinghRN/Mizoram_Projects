using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading;
using System.Globalization;
using System.EnterpriseServices;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using System.IO;
using System.Text;
using System.ComponentModel;
using System.Data.OleDb;
using System.Web.UI.HtmlControls;

public partial class HighEnd_HighEndSetting_Investigation : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();

    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelperBAL = null;
    HighEndBAL objHighEndBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        objHelperBAL = new HelperBAL();       
        DataTable gdt = new DataTable();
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
                if (!IsPostBack)
                {
                    string entitytype = Convert.ToString(Session["entitytype"]);
                    string entityname = Session["entityName"].ToString();
                    string entitycode = Session["entitycode"].ToString();

                    if (entitytype == "H")
                    {
                        LblPayerProvider.Text = "TPA/Payer";
                        FillTpaDdl();
                        GetAllHighEndPackages(DdlProvider.SelectedItem.Value);
                    }
                    else if (entitytype == "T")
                    {
                        ListItem[] payer = new ListItem[2];
                        payer[0] = new ListItem("Select", "0");
                        payer[1] = new ListItem(entityname, entitycode);
                        DdlProvider.Items.AddRange(payer);

                        DdlProvider.ClearSelection();
                        DdlProvider.SelectedIndex = 1;                        
                        DdlProvider.Enabled = false;

                        GetAllHighEndPackages(entitycode);
                    }

                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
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
        lblMessage.Text = "";

        if (Session["userrole"].ToString().ToLower() != "highend admin")
        {
            lblMessage.Text = "Invalid login. Please logout and try again !";
            return false;
        }

        if(ddlPackage.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Package !";
            return false;
        }
      
        return true;

    }

    private void FillTpaDdl()
    {
        DataTable getAffTPAdT = null;
        string entitycode = "";
        string keyEntityCodeCahe = "";
        try
        {
            objNewEntityBAL = new NewEntityBAL();
            entitycode = Convert.ToString(Session["entitycode"]);
            keyEntityCodeCahe = entitycode + "_AFF";
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.GetPayerTPAAff2(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffTPAdT;
            DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            getAffTPAdT.DefaultView.Sort = Convert.ToString(getAffTPAdT.Columns[1].ColumnName);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "  All ");

            if (DdlProvider.Items.Count < 3)
            {
                DdlProvider.ClearSelection();
                DdlProvider.Enabled = false;
                DdlProvider.SelectedIndex = 1;                
            }
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
        }
    }
    private void GetAllHighEndPackages(string entitycode)
    {
        try
        {
            DataTable dt = new HighEndBAL().GetAllHighEndPackages(entitycode);
            ddlPackage.Items.Clear();
            ddlPackage.DataSource = dt;
            ddlPackage.DataTextField = Convert.ToString(dt.Columns["PROCEDURENAME"]);
            ddlPackage.DataValueField = Convert.ToString(dt.Columns["PROCEDURENAME"]);
            ddlPackage.DataBind();
            ddlPackage.Items.Insert(0, "Select");
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void DdlProvider_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string entitytype = Session["entitytype"].ToString();
            if (entitytype.Equals("H"))
            {
                string entitycode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedItem.Value.ToString().Trim() : String.Empty;
                GetAllHighEndPackages(entitycode);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("DdlProvider_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("DdlProvider_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void ddlPackage_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            getHighEndLetter();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlPackage_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlPackage_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GV_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkProc = (CheckBox)e.Row.FindControl("checkAvailable");

                    if (chkProc.ToolTip.ToString().Equals("Y"))
                        chkProc.Checked = true;
                    else
                        chkProc.Checked = false;
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            lblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    private void getHighEndLetter()
    {
        try
        {
            ddlDonor.SelectedIndex = 0;
            ddlStage.SelectedIndex = 0;
            ddlBmt.SelectedIndex = 0;
            ddlTransplantType.SelectedIndex = 0;           
            txtTransplantType.Text = "";
            txtProcedureShortName.Text = "";
            txtPackageRate.Text = "";

            if (DdlProvider.SelectedIndex == 0)
            {
                lblMessage.Text = "Select Payer and Proceed.";
            }
            else if (ddlPackage.SelectedIndex == 0)
            {
                lblMessage.Text = "Select Package and Proceed.";
            }
            else
            {
                if (DdlProvider.SelectedIndex > 0)
                {
                    string entitycode = DdlProvider.SelectedItem.Value;                   
                    string package = ddlPackage.SelectedIndex > 0 ? ddlPackage.SelectedItem.Text : string.Empty;

                    objHighEndBAL = new HighEndBAL();
                    DataSet ds = objHighEndBAL.GetHighendSetting_Investigation(entitycode, package);

                    GVRecipient.DataSource = ds.Tables[1];
                    GVRecipient.DataBind();

                    GVDonor.DataSource = ds.Tables[2];
                    GVDonor.DataBind();

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DataRow drow = ds.Tables[0].Rows[0];

                        if (ddlDonor.Items.FindByValue(drow["DONOR"].ToString().Trim()) != null)
                        {
                            ddlDonor.ClearSelection();
                            ddlDonor.Items.FindByValue(drow["DONOR"].ToString().Trim()).Selected = true;
                        }

                        if (ddlStage.Items.FindByValue(drow["STAGE"].ToString().Trim()) != null)
                        {
                            ddlStage.ClearSelection();
                            ddlStage.Items.FindByValue(drow["STAGE"].ToString().Trim()).Selected = true;
                        }

                        if (ddlBmt.Items.FindByValue(drow["BMT"].ToString().Trim()) != null)
                        {
                            ddlBmt.ClearSelection();
                            ddlBmt.Items.FindByValue(drow["BMT"].ToString().Trim()).Selected = true;
                        }

                        if (ddlTransplantType.Items.FindByValue(drow["TRANSPLANTTYPE"].ToString().Trim()) != null)
                        {
                            ddlTransplantType.ClearSelection();
                            ddlTransplantType.Items.FindByValue(drow["TRANSPLANTTYPE"].ToString().Trim()).Selected = true;
                        }

                        txtTransplantType.Text = drow["TRANSPLANTTYPE_NAME"].ToString();
                        txtProcedureShortName.Text = drow["PROCEDURE_SHORTNAME"].ToString();
                        txtPackageRate.Text = drow["COMMITTEE_PACKAGE_RATE"].ToString();
                    }
                }
                else
                {
                    lblMessage.Text = "Invalid Parameters";
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("getHighEndLetter ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("getHighEndLetter ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void ddlLetterType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            getHighEndLetter();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlLetterType_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlLetterType_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }


    private bool FinalValidationReceipt()
    {
        lblMessage.Text = "";

        if (Session["userrole"].ToString().ToLower() != "highend admin")
        {
            lblMessage.Text = "Invalid login. Please logout and try again !";
            return false;
        }

        if (ddlPackage.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Package !";
            return false;
        }

        if (txtReceiptTestName.Text.Trim().Length == 0)
        {
            lblMessage.Text = "Please Enter Receipt Test Name.";
            return false;
        }

        if (txtReceiptDisplayOrder.Text.Trim().Length == 0)
        {
            lblMessage.Text = "Please Enter Receipt Display Order.";
            return false;
        }

        if (txtReceiptDisplayOrder.Text.Trim().Length > 0 && !IsNumeric(txtReceiptDisplayOrder.Text.Trim()))
        {
            lblMessage.Text = "Please Enter Receipt Display Order in Numbers.";
            return false;
        }

        return true;

    }

    protected void BtnAddReceiptTest_Click(object sender, EventArgs e)
    {
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Convert.ToString(Session["entitytype"]);
            string submitBy = Session["userid"].ToString();
            string userrole = Session["userrole"].ToString();

            if (FinalValidationReceipt())
            {
                string package = ddlPackage.SelectedItem.Value;

                HighEndInvestigationBO objMeetingBO = new HighEndInvestigationBO();
                objMeetingBO.PATIENT_TYPE = "Recipient";
                objMeetingBO.ENTITYCODE = entitycode;
                objMeetingBO.PROCEDURENAME = package;                
                objMeetingBO.TESTNAME = txtReceiptTestName.Text.Trim();
                int order = 0;
                Int32.TryParse(txtReceiptDisplayOrder.Text.ToString().Trim(), out order);
                objMeetingBO.DISPLAYORDER = order.ToString();
                objMeetingBO.ACTIVE = "Y";
                objMeetingBO.CREATEDBY = submitBy;
                objHighEndBAL = new HighEndBAL();
                objHighEndBAL.AddHighendSetting_Investigation(userrole, objMeetingBO);

                lblMessage.Text = "Added Successfully";

                objHighEndBAL = new HighEndBAL();
                DataSet ds = objHighEndBAL.GetHighendSetting_Investigation(entitycode, package);

                GVRecipient.DataSource = ds.Tables[1];
                GVRecipient.DataBind();

            }

        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnAddReceiptTest_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnAddReceiptTest_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }


    private bool FinalValidationDonor()
    {
        lblMessage.Text = "";

        if (Session["userrole"].ToString().ToLower() != "highend admin")
        {
            lblMessage.Text = "Invalid login. Please logout and try again !";
            return false;
        }

        if (ddlPackage.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Package !";
            return false;
        }

        if (txtDonorTestName.Text.Trim().Length == 0)
        {
            lblMessage.Text = "Please Enter Donor Test Name.";
            return false;
        }

        if (txtDonorDisplayOrder.Text.Trim().Length == 0)
        {
            lblMessage.Text = "Please Enter Donor Display Order.";
            return false;
        }

        if (txtDonorDisplayOrder.Text.Trim().Length > 0 && !IsNumeric(txtDonorDisplayOrder.Text.Trim()))
        {
            lblMessage.Text = "Please Enter Donor Display Order in Numbers.";
            return false;
        }

        return true;

    }


    protected void BtnAddDonorTest_Click(object sender, EventArgs e)
    {
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Convert.ToString(Session["entitytype"]);
            string submitBy = Session["userid"].ToString();
            string userrole = Session["userrole"].ToString();

            if (FinalValidationDonor())
            {
                string package = ddlPackage.SelectedItem.Value;

                HighEndInvestigationBO objMeetingBO = new HighEndInvestigationBO();
                objMeetingBO.PATIENT_TYPE = "Donor";
                objMeetingBO.ENTITYCODE = entitycode;
                objMeetingBO.PROCEDURENAME = package;
                objMeetingBO.TESTNAME = txtDonorTestName.Text.Trim();
                int order = 0;
                Int32.TryParse(txtDonorDisplayOrder.Text.ToString().Trim(), out order);
                objMeetingBO.DISPLAYORDER = order.ToString();
                objMeetingBO.ACTIVE = "Y";
                objMeetingBO.CREATEDBY = submitBy;
                objHighEndBAL = new HighEndBAL();
                objHighEndBAL.AddHighendSetting_Investigation(userrole, objMeetingBO);

                lblMessage.Text = "Added Successfully";

                objHighEndBAL = new HighEndBAL();
                DataSet ds = objHighEndBAL.GetHighendSetting_Investigation(entitycode, package);

                GVDonor.DataSource = ds.Tables[2];
                GVDonor.DataBind();

            }

        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnAddReceiptTest_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnAddReceiptTest_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BtnUpdateReceiptTest_Click(object sender, EventArgs e)
    {
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Convert.ToString(Session["entitytype"]);
            string submitBy = Session["userid"].ToString();
            string userrole = Session["userrole"].ToString();

            if (FinalValidation())
            {

                //Recipient
                DataTable dtRecipient = new DataTable();
                dtRecipient.Columns.Add("INVESTIGATION_ID");
                dtRecipient.Columns.Add("PATIENT_TYPE");
                dtRecipient.Columns.Add("PROCEDURENAME");               
                dtRecipient.Columns.Add("TESTNAME");
                dtRecipient.Columns.Add("ACTIVE");
                dtRecipient.Columns.Add("DISPLAYORDER");

                foreach (GridViewRow row in GVRecipient.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtTest = ((TextBox)row.FindControl("txtTestName"));
                    TextBox TxtOrder = ((TextBox)row.FindControl("txtDisplayOrder"));

                    DataRow dr = dtRecipient.NewRow();
                    dr["PATIENT_TYPE"] = "Recipient";
                    dr["INVESTIGATION_ID"] = GVRecipient.DataKeys[row.RowIndex].Values[1].ToString();
                    dr["PROCEDURENAME"] = GVRecipient.DataKeys[row.RowIndex].Values[0].ToString();
                    dr["TESTNAME"] = TxtTest.Text.Trim();

                    if (chkAvail.Checked == true)
                        dr["ACTIVE"] = "Y";
                    else
                        dr["ACTIVE"] = "N";

                    int order = 0;
                    Int32.TryParse(TxtOrder.Text.ToString().Trim(), out order);
                    dr["DISPLAYORDER"] = order.ToString();

                    dtRecipient.Rows.Add(dr);                   
                }

                objHighEndBAL = new HighEndBAL();
                objHighEndBAL.UpdateHighendSetting_Investigation(entitycode, submitBy, dtRecipient);


                DataSet ds = objHighEndBAL.GetHighendSetting_Investigation(entitycode, ddlPackage.SelectedItem.Text);
                GVRecipient.DataSource = ds.Tables[1];
                GVRecipient.DataBind();
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnUpdateReceiptTest_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnUpdateReceiptTest_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }


    protected void BtnUpdateDonorTest_Click(object sender, EventArgs e)
    {
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Convert.ToString(Session["entitytype"]);
            string submitBy = Session["userid"].ToString();
            string userrole = Session["userrole"].ToString();

            if (FinalValidation())
            {

                DataTable dtDonor = new DataTable();
                dtDonor.Columns.Add("INVESTIGATION_ID");
                dtDonor.Columns.Add("PATIENT_TYPE");
                dtDonor.Columns.Add("PROCEDURENAME");
                dtDonor.Columns.Add("TESTNAME");
                dtDonor.Columns.Add("ACTIVE");
                dtDonor.Columns.Add("DISPLAYORDER");

                foreach (GridViewRow row in GVDonor.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtTest = ((TextBox)row.FindControl("txtTestName"));
                    TextBox TxtOrder = ((TextBox)row.FindControl("txtDisplayOrder"));

                    DataRow dr = dtDonor.NewRow();
                    dr["PATIENT_TYPE"] = "Donor";
                    dr["INVESTIGATION_ID"] = GVDonor.DataKeys[row.RowIndex].Values[1].ToString();
                    dr["PROCEDURENAME"] = GVDonor.DataKeys[row.RowIndex].Values[0].ToString();
                    dr["TESTNAME"] = TxtTest.Text.Trim();

                    if (chkAvail.Checked == true)
                        dr["ACTIVE"] = "Y";
                    else
                        dr["ACTIVE"] = "N";

                    int order = 0;
                    Int32.TryParse(TxtOrder.Text.ToString().Trim(), out order);
                    dr["DISPLAYORDER"] = order.ToString();

                    dtDonor.Rows.Add(dr);
                }


                objHighEndBAL = new HighEndBAL();
                objHighEndBAL.UpdateHighendSetting_Investigation(entitycode, submitBy, dtDonor);

                DataSet ds = objHighEndBAL.GetHighendSetting_Investigation(entitycode, ddlPackage.SelectedItem.Text);
                GVDonor.DataSource = ds.Tables[2];
                GVDonor.DataBind();
            }

        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnUpdateDonorTest_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnUpdateDonorTest_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }


    private bool FinalValidationHighEndSetting()
    {
        lblMessage.Text = "";

        if (Session["userrole"].ToString().ToLower() != "highend admin")
        {
            lblMessage.Text = "Invalid login. Please logout and try again !";
            return false;
        }

        if (ddlPackage.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Package !";
            return false;
        }

        if (ddlDonor.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Donor !";
            return false;
        }

        if (ddlStage.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Stage !";
            return false;
        }

        if (ddlBmt.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select BMT !";
            return false;
        }

        if (ddlTransplantType.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Transplant Type !";
            return false;
        }

        return true;

    }

    protected void btnUpdateSetting_Click(object sender, EventArgs e)
    {
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Convert.ToString(Session["entitytype"]);
            string submitBy = Session["userid"].ToString();
            string userrole = Session["userrole"].ToString();

            if (FinalValidationHighEndSetting())
            {
                string package = ddlPackage.SelectedItem.Value;

                HighEndInvestigationSettingBO objMeetingBO = new HighEndInvestigationSettingBO();
                objMeetingBO.ENTITYCODE = entitycode;
                objMeetingBO.PROCEDURENAME = package;
                objMeetingBO.DONOR = ddlDonor.SelectedItem.Value;
                objMeetingBO.STAGE = ddlStage.SelectedItem.Value;
                objMeetingBO.BMT = ddlBmt.SelectedItem.Value;
                objMeetingBO.TRANSPLANTTYPE = ddlTransplantType.SelectedItem.Value;
                objMeetingBO.TRANSPLANTTYPE_NAME = txtTransplantType.Text.Trim();
                objMeetingBO.COMMITTEE_PACKAGE_RATE = txtPackageRate.Text.Trim();
                objMeetingBO.PROCEDURE_SHORTNAME = txtProcedureShortName.Text.Trim();
                objMeetingBO.CREATEDBY = submitBy;

                objHighEndBAL = new HighEndBAL();
                objHighEndBAL.SaveHighendSetting_Investigation(userrole, objMeetingBO);

                lblMessage.Text = "Added Successfully";

            }

        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnUpdateSetting_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnUpdateSetting_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

}