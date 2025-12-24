using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Oracle.ManagedDataAccess.Client;
using System.Globalization;
public partial class LabSync_HealthInsuranceScheme : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelperBAL = null;
    HealthInsuranceSchemeBAL objHealthInsuranceSchemeBAL = null;
    HealthInsuranceSchemeBO objHealthInsuranceSchemeBO=null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        objNewEntityBAL = new NewEntityBAL();
        objHelperBAL = new HelperBAL();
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
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    TxtSum.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {
                        if (Application["AllTPA"] == null)
                        {
                            Application["AllTPA"] = objNewEntityBAL.GetALLTPA();
                        }
                        DataTable PayerDt = (DataTable)Application["AllTPA"];
                        DdlPayer.DataSource = PayerDt;
                        DdlPayer.DataTextField = Convert.ToString(PayerDt.Columns[1]);
                        DdlPayer.DataValueField = Convert.ToString(PayerDt.Columns[0]);
                        DdlPayer.DataBind();
                        DdlPayer.Items.Insert(0, new ListItem("Select Payer", "0"));

                        DdlState.Items.AddRange(objHelperBAL.GetStateName());
                        FillPayerHealthScheme();

                    }
                    else
                    {
                        Response.Redirect(logoutUrl);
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
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
        finally
        {
            objNewEntityBAL = null;
                objHelperBAL = null;
        }
    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        try
        {
            resetfields();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }

    protected void GVHealthScheme_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSaveUpdate.Text = "Update";
            string payercode = GVHealthScheme.SelectedDataKey.Values[0].ToString();
            if (DdlPayer.Items.FindByValue(payercode) != null)
            {
                DdlPayer.ClearSelection();
                DdlPayer.Items.FindByValue(payercode).Selected = true;
                DdlPayer.Enabled = false;
            }
            FillSchemeDetails();
            string policyid = GVHealthScheme.SelectedDataKey.Values[1].ToString();
            ViewState["oldShemeId"] = policyid;
            if (DdlPolicy.Items.FindByValue(policyid) != null)
            {
                DdlPolicy.ClearSelection();
                DdlPolicy.Items.FindByValue(policyid).Selected = true;
                DdlPolicy.Enabled = false;
            }
            if (DdlState.Items.FindByValue(GVHealthScheme.SelectedRow.Cells[7].Text.Trim()) != null)
            {
                DdlState.ClearSelection();
                DdlState.Items.FindByValue(GVHealthScheme.SelectedRow.Cells[7].Text.Trim()).Selected = true;
            }
            txtFromDate.Value = GVHealthScheme.SelectedRow.Cells[2].Text.Trim();
            txtToDate.Value = GVHealthScheme.SelectedRow.Cells[3].Text.Trim();
            TxtSum.Text = GVHealthScheme.SelectedRow.Cells[5].Text.Trim();
            TxtRemark.Text = GVHealthScheme.SelectedRow.Cells[8].Text.Trim().Replace("&nbsp;", "");
            TxtGroupPolicyNo.Text = GVHealthScheme.SelectedRow.Cells[4].Text.Trim();
            TxtBufAmount.Text = GVHealthScheme.SelectedRow.Cells[6].Text.Trim();
            ViewState["UID"] = Convert.ToInt32(GVHealthScheme.SelectedDataKey.Values[2].ToString());
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }

    protected void DdlPayer_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillSchemeDetails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {
        string entitycode = DdlPayer.SelectedValue;
        objHealthInsuranceSchemeBAL = new HealthInsuranceSchemeBAL();
        objHealthInsuranceSchemeBO = new HealthInsuranceSchemeBO();
        string isShemeExst = "";
        if (Finalvalidation())
        {
            objHealthInsuranceSchemeBO.ENTITYCODE = DdlPayer.SelectedValue;
            objHealthInsuranceSchemeBO.SCHEMEID = DdlPolicy.SelectedValue;
            objHealthInsuranceSchemeBO.HEALTHSCHEME = DdlPolicy.SelectedItem.Text;
            objHealthInsuranceSchemeBO.FROMDATE = txtFromDate.Value.Trim();
            objHealthInsuranceSchemeBO.TODATE = txtToDate.Value.Trim();
            objHealthInsuranceSchemeBO.SUM_ASSURED = Convert.ToDouble(TxtSum.Text.Trim());

            if(DdlState.SelectedItem.Text.Trim().Equals("Select State"))
            {
                objHealthInsuranceSchemeBO.STATE = "";
            }
            else
            {
                objHealthInsuranceSchemeBO.STATE = DdlState.SelectedItem.Text;
            }
            objHealthInsuranceSchemeBO.REMARKS = TxtRemark.Text.Trim();
            objHealthInsuranceSchemeBO.GROUPPOLICYNO =Convert.ToString(TxtGroupPolicyNo.Text.Trim());
            objHealthInsuranceSchemeBO.BUFFERCOVERAGE = Convert.ToDouble(TxtBufAmount.Text.Trim());
            if (objHealthInsuranceSchemeBO.REMARKS.Length > 500)
            {
                objHealthInsuranceSchemeBO.REMARKS = objHealthInsuranceSchemeBO.REMARKS.Substring(0, 500);
            }
            objHealthInsuranceSchemeBO.UPDATEBY = Convert.ToString(Session["userid"]);
            if (ViewState["UID"] != null)
            {
                if (ViewState["UID"].ToString().Length > 0)
                {
                    if (Convert.ToInt32(ViewState["UID"]) > 0)
                    {
                        objHealthInsuranceSchemeBO.UID = Convert.ToInt32(ViewState["UID"]);
                    }
                }
            }
            string OldSchemeID = Convert.ToString(ViewState["oldShemeId"]);
            string btntype = BtnSaveUpdate.Text.Trim();
            string msg = "";
            if (btntype.Equals("Save"))
            {

                ViewState["oldShemeId"] = "";
                OldSchemeID = "";
            }

            try
            {
                isShemeExst = objHealthInsuranceSchemeBAL.SaveUpdate(btntype, objHealthInsuranceSchemeBO, OldSchemeID);

                objHealthInsuranceSchemeBAL.GetHealthschemeSumAssured(DdlPayer.SelectedItem.Text);
                if (isShemeExst.Equals("true"))
                {
                    msg = "Payer Health Scheme " + DdlPolicy.SelectedItem.Text + " is already been Added to Payer " + DdlPayer.SelectedItem.Text + "";
                }
                else
                {
                    
                    string cachekey1 = "HealthInsuranceScheme_" + entitycode;
                    if (Cache[cachekey1] != null)
                    {
                        Cache.Remove(cachekey1);
                    }
                    FillPayerHealthScheme();
                    msg = "Payer Health Scheme " + DdlPolicy.SelectedItem.Text + " for " + DdlPayer.SelectedItem.Text + " has been " + BtnSaveUpdate.Text + "d !!";
                    //By Raj Sharma on 08-Jan-13
                    // "resetfields()" method moved here because it was showing wrong insert message
                    resetfields();
                    //End
                }

                Lblmsg.Text = msg;

            }
            catch (Exception ex)
            {
                Lblmsg.Text = "There seems to be an Exception !!";
            }
            finally
            {

            }
        }
    }

    #endregion

    #region PRIVATE METHODS
    private void FillPayerHealthScheme()
    {
        string entitycode = DdlPayer.SelectedValue;
        objHealthInsuranceSchemeBAL = new HealthInsuranceSchemeBAL();
        DataTable Gdt = null;
        try
        {
            Gdt = new DataTable();

            Gdt = objHealthInsuranceSchemeBAL.FillPayerHealthScheme();
            string cachekey = "HealthInsuranceScheme_" + entitycode;
            if (Gdt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, Gdt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            GVHealthScheme.DataSource = Gdt;
            GVHealthScheme.DataBind();
        }
        finally
        {
            objHealthInsuranceSchemeBAL = null;
            if (Gdt != null)
            {
                Gdt.Dispose();
            }
        } 
    }

    private void FillSchemeDetails()
    {
        DataTable PolicyDt = null;
        objHealthInsuranceSchemeBAL = new HealthInsuranceSchemeBAL();
        try
        {
            PolicyDt = new DataTable();
            DdlPolicy.Items.Clear();
            if (DdlPayer.SelectedIndex > 0)
            {
                string entitycode = DdlPayer.SelectedValue;
                string cachekey = entitycode + "_PayerPolicy";
                if (Cache[cachekey] == null)
                {
                    objHealthInsuranceSchemeBAL.GetPayerPolicyScheme(entitycode);
                }
                 PolicyDt = (DataTable)Cache[cachekey];
                if (PolicyDt != null)
                {
                    DdlPolicy.DataSource = PolicyDt;
                    DdlPolicy.DataValueField = PolicyDt.Columns["POLICYID"].ToString();
                    DdlPolicy.DataTextField = PolicyDt.Columns["POLICYNAME"].ToString();
                    DdlPolicy.DataBind();
                }
            }
            DdlPolicy.Items.Insert(0, new ListItem("Select Scheme", "0"));
        }
        finally
        {
            objHealthInsuranceSchemeBAL = null;
            if (PolicyDt != null)
            {
                PolicyDt.Dispose();
            }
        } 
    }

    private void resetfields()
    {
        BtnSaveUpdate.Text = "Save";
        ViewState["oldShemeId"] = "";
        DdlPayer.ClearSelection();
        DdlPolicy.ClearSelection();
        DdlState.ClearSelection();
        txtFromDate.Value = "";
        txtToDate.Value = "";
        TxtSum.Text = "";
        TxtRemark.Text = "";
        TxtGroupPolicyNo.Text = "";
        TxtBufAmount.Text = "";
        ViewState["UID"] = "";
        DdlPolicy.Enabled = true;
        DdlPayer.Enabled = true;

    }

    private bool Finalvalidation()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = "";
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        if (DdlPayer.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Payer.";
            return false;
        }
        else if (DdlPolicy.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select a Health Sheme.";
            return false;
        }
        else if (txtFromDate.Value.Trim().Length != 10)
        {
            Lblmsg.Text = "Please Enter From Date.";
            return false;
        }
        else if (txtFromDate.Value.Trim().Length > 0 && !objHelperBAL.checkDate(txtFromDate.Value.Trim()))
        {
            Lblmsg.Text = "Please Enter a Valid From Date.";
            return false;
        }
        else if (txtToDate.Value.Trim().Length != 10)
        {
            Lblmsg.Text = "Please Enter To Date.";
            return false;
        }
        else if (txtToDate.Value.Trim().Length > 0 && !objHelperBAL.checkDate(txtToDate.Value.Trim()))
        {
            Lblmsg.Text = "Please Enter a Valid To Date.";
            return false;
        }
        else if (TxtGroupPolicyNo.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Group Policy No.";
            return false;
        }
        else if (TxtGroupPolicyNo.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtGroupPolicyNo.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Insurance Company.";
            return false;
        }
        else if (TxtSum.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Sum Assured.";
            return false;
        }
        else if (TxtSum.Text.Trim().Length > 0 && !objHelperBAL.checkNumeric(TxtSum.Text.Trim()))
        {
            Lblmsg.Text = "Please Enter Valid Sum Assured [ in Numbers ].";
            return false;
        }
        //else if (DdlState.SelectedIndex < 1)
        //{
        //    Lblmsg.Text = "Please Select State !!";
        //    return false;
        //}
        else if (TxtBufAmount.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Buffer Coverage/Family !!";
            return false;
        }
        else if (TxtBufAmount.Text.Trim().Length > 0 && !objHelperBAL.checkNumeric(TxtBufAmount.Text.Trim()))
        {
            Lblmsg.Text = "Please Enter Valid Buffer Coverage/Family [ in Numbers ].";
            return false;
        }
        else
        {
            DateTime dt;
            CultureInfo culture = new CultureInfo("ru-RU");
            long sumassured = 0;
            if (!DateTime.TryParse(txtFromDate.Value.Trim(), culture, DateTimeStyles.None, out dt))
            {
                Lblmsg.Text = "Please Enter Valid From Date [ Format: DD/MM/YYYY ].";
                return false;
            }
            else if (!DateTime.TryParse(txtToDate.Value.Trim(), culture, DateTimeStyles.None, out dt))
            {
                Lblmsg.Text = "Please Enter Valid From Date [ Format: DD/MM/YYYY ].";
                return false;
            }
            else if (!Int64.TryParse(TxtSum.Text.Trim(), out sumassured))
            {
                Lblmsg.Text = "Please Enter Sum Assured in Numbers.";
                return false;
            }
            else if (!Int64.TryParse(TxtBufAmount.Text.Trim(), out sumassured))
            {
                Lblmsg.Text = "Please Enter Buffer Coverage/Family in Numbers.";
                return false;
            }
            else
            {
                return true;
            }
        }
    }
    #endregion

    }
