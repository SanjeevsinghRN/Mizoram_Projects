using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Expenditure_AddExpenses : System.Web.UI.Page
{
    ExpenditureInsertBO objExpenBO = new ExpenditureInsertBO();
    ExpenditureBAL objExpenBAL = new ExpenditureBAL();
    DownloadBAL fBAL = new DownloadBAL();
    UnZipFile objUnZipFile = new UnZipFile();
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]); // Added by karthi 28/04/2014
    int Uploadinmb = 0;
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
    string hospcode=string.Empty;
    string userid = string.Empty;
    //string entitycode = string.Empty;
    Int64 currentbedcnt=0;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hconnect/SessionExpiredhCon.htm");
        }
        //string chequedt = Request.Form["txtChequeDate"];
        //txtChequeDate.Text = chequedt;
        //string Bankdt = Request.Form["txtBankDate"];
        //txtBankDate.Text = Bankdt;
        //string proposaldt = Request.Form["txtProposalon"];
        //txtProposalon.Text = proposaldt;
        //string FTDate = Request.Form["txtFTDate"];
        //txtFTDate.Text = FTDate;
        //string ATDate = Request.Form["txtATDate"];
        //txtATDate.Text = ATDate;
        //string denieddt = Request.Form["txtDeniedDate"];
        //txtDeniedDate.Text = denieddt;
        hospcode = Session["entitycode"].ToString();
        //entitycode = "T_18193";
        userid = Session["userid"].ToString();
        if (!IsPostBack)
        {
            ViewState["BEDPREVIOUSENTRTY"] = "0";
            ViewState["NOOFBED"] = "0";
            ViewState["BEDCURRENTENTRTY"] = "0";
            ddlCategory.Items.AddRange(objExpenBAL.GetCategory());
            //Session["hospOwnertype"] = dtHosp.Rows[0]["OWNERTYPE"].ToString();
            //Session["hospLoc"] = dtHosp.Rows[0]["LOC"].ToString();
            //Session["hospService"] = dtHosp.Rows[0]["SERVICETYPE"].ToString();
            //Session["hospDepartment"] = dtHosp.Rows[0]["DEPARTMENT"].ToString();

            txtHospital.Text = Session["entityname"].ToString();
                txtDistrict.Text = Session["hospLoc"].ToString();
                txtService.Text = Session["hospService"].ToString();
                txtDepartment.Text =  Session["hospDepartment"].ToString();
                
                string entityType = Session["entitytype"].ToString();
                if (!(entityType == "H" || entityType == "HD"))
            	{
                	Response.Redirect(logoutUrl);
            	}
            	if (entityType == "H" || entityType == "HD")
            	{
                	if (!(Session["hospOwnertype"].ToString().ToLower() == "government"))
                	{
                    Response.Redirect(logoutUrl);
                	}
            	}

                if (txtService.Text.Length > 0 && txtDepartment.Text.Length > 0 && !(string.IsNullOrEmpty(txtService.Text.Trim())) && !(string.IsNullOrEmpty(txtDepartment.Text.Trim())))
                {
                    ddlCategory.Enabled = true;
                }
                else
                {
                    ddlCategory.Enabled = false;
                }
            FillZone("");

            //currentbedcnt = objExpenBAL.GetCurrentBedCount(hospcode, "DEMOHOSP");


            txtBedsAfter.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtBedsCount.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtBedsPrev.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtChequeNo.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtAmount.Attributes.Add("onkeypress", "javascript:return isNumberKey(event);");
            txtFundsTransfer.Attributes.Add("onkeypress", "javascript:return isNumberKey(event);");
            txtAmountTransfer.Attributes.Add("onkeypress", "javascript:return isNumberKey(event);");
            GetAffiliatedProvider();
            if (Request.QueryString["REFNO"] != null)
            {
                display(Request.QueryString["REFNO"].ToString());
            }
            
        }
    }

    private void GetAffiliatedProvider()
    {
        DataTable AffInsDT = null;
        DataTable getAffTPAdT = null;
        NewEntityBAL objNewEntityBAL = new NewEntityBAL();
        string TPACodeY = "";
        try
        {

            string entitycode = Session["entitycode"].ToString();
            string keyEntityCodeCahe = entitycode + "_AFF";

            string entitytype = Session["entitytype"].ToString();
            if (entitytype == "HD")
            {
                //if (Cache[keyEntityCodeCahe] == null)
                {
                    getAffTPAdT = objNewEntityBAL.getaffTPA_Dean(entitycode);
                    Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
                }
            }
            else
            {
                if (Cache[keyEntityCodeCahe] == null)
                {
                    getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode);
                    Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
                }
            }
            getAffTPAdT = new DataTable();
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffTPAdT;
            DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "Select TPA");
            DdlProvider.Items[0].Value = "0";
            DdlProvider.SelectedIndex = 0;

            if (DdlProvider.Items.Count < 3)
            {
                DdlProvider.ClearSelection();
                DdlProvider.Enabled = false;
                DdlProvider.SelectedIndex = 1;
            }
            if (DdlProvider.Items.Count == 1)
            {
                ViewState["TPAPAYER"] = "Y";
            }

        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
            if (AffInsDT != null) AffInsDT.Dispose();
            objNewEntityBAL = null;
        }
    }

    public void display(string refno)
    {
        DataSet ExpenseData = null;
        ExpenseData = new DataSet();
        DataTable ExpenseDt = null;
        ExpenseData = objExpenBAL.GetExpensesDisplay(refno, userid);
        ExpenseDt = ExpenseData.Tables[0];
        if (ExpenseDt.Rows.Count > 0)
        {
            DataRow Expenseinfo = ExpenseDt.Rows[0];
            txtService.Text = Expenseinfo["GH_SERVICE"].ToString();
            txtDistrict.Text = Expenseinfo["HOSPITAL_ZONE"].ToString();
            txtHospital.Text = Expenseinfo["HOSPNAME"].ToString();
            txtDepartment.Text = Expenseinfo["HOSPITAL_DEPARTMENT"].ToString();
            if (ddlCategory.Items.FindByText(Expenseinfo["EXPENSECATEGORY"].ToString()) != null)
            {
                ddlCategory.Items.FindByText(Expenseinfo["EXPENSECATEGORY"].ToString()).Selected = true;
                ddlCategoryCommon();
            }

            if (ddlCategory.SelectedItem.Text.ToString().Equals("Consumables"))
            {
                if (ddlSubCategory.Items.Count >= 1)
                {
                    ddlSubCategory.DataSource = null;
                    ddlSubCategory.Items.Clear();
                }
                ddlSubCategory.Items.AddRange(objExpenBAL.GetConsumables());
                if (ddlSubCategory.Items.FindByText(Expenseinfo["SUBCATEGORY"].ToString()) != null)
                {
                    ddlSubCategory.Items.FindByText(Expenseinfo["SUBCATEGORY"].ToString()).Selected = true;
                    //SubCategory.Visible = true;
                    ddlSubCategoryCommon();
                }
            }
            else if (ddlCategory.SelectedItem.Text.ToString().Equals("Infrastructure"))
            {
                if (ddlSubCategory.Items.Count >= 1)
                {
                    ddlSubCategory.DataSource = null;
                    ddlSubCategory.Items.Clear();
                }
                ddlSubCategory.Items.AddRange(objExpenBAL.GetInfrastructure());
                if (ddlSubCategory.Items.FindByText(Expenseinfo["SUBCATEGORY"].ToString()) != null)
                {
                    ddlSubCategory.Items.FindByText(Expenseinfo["SUBCATEGORY"].ToString()).Selected = true;
                    //SubCategory1.Visible = true;
                    ddlSubCategoryCommon();
                }

                DataTable dt = objExpenBAL.GetCurrentBedCount(DdlProvider.SelectedValue.ToString().Trim(), hospcode, ddlSubCategory.SelectedItem.Text.Trim());
                if (dt.Rows.Count > 0 && !String.IsNullOrEmpty(dt.Rows[0]["BEDCOUNT"].ToString()))
                {
                    Int64 prevbed, bedsafter = 0;
                    prevbed = Convert.ToInt64(dt.Rows[0]["BEDCOUNT"].ToString()) - Convert.ToInt64(Expenseinfo["NOOFBED"].ToString());
                    txtBedsPrev.Text = prevbed.ToString();
                    txtBedsCount.Text = Expenseinfo["NOOFBED"].ToString();
                    bedsafter = Convert.ToInt64(txtBedsPrev.Text.Trim()) + Convert.ToInt64(txtBedsCount.Text.Trim());
                    txtBedsAfter.Text = bedsafter.ToString();

                    ViewState["BEDPREVIOUSENTRTY"] = txtBedsPrev.Text.Trim();
                    ViewState["NOOFBED"] = txtBedsCount.Text.Trim();
                    ViewState["BEDCURRENTENTRTY"] = txtBedsAfter.Text.Trim();

                }
            }
            else if (Expenseinfo["EXPENSECATEGORY"].ToString().Equals("Bank Interests"))
            {
                if (ddlSubCategory.Items.Count >= 1)
                {
                    ddlSubCategory.DataSource = null;
                    ddlSubCategory.Items.Clear();
                }
                ddlSubCategory.Items.AddRange(objExpenBAL.GetBankInterest());
                if (ddlSubCategory.Items.FindByText(Expenseinfo["SUBCATEGORY"].ToString()) != null)
                {
                    ddlSubCategory.Items.FindByText(Expenseinfo["SUBCATEGORY"].ToString()).Selected = true;
                    ddlSubCategoryCommon();
                }
            }
            else if (Expenseinfo["EXPENSECATEGORY"].ToString().Equals("Others"))
            {
                if (ddlSubCategory.Items.Count >= 1)
                {
                    ddlSubCategory.DataSource = null;
                    ddlSubCategory.Items.Clear();
                }
                /*if (ddlIssuedType.Items.Count >= 1)
                {
                    ddlIssuedType.DataSource = null;
                    ddlIssuedType.Items.Clear();
                }*/
                ddlSubCategory.Items.AddRange(objExpenBAL.GetOtherIncomeExpenses());
                //ddlIssuedType.Items.AddRange(objExpenBAL.GetOtherIncomeExpensesType());
                if (ddlSubCategory.Items.FindByText(Expenseinfo["SUBCATEGORY"].ToString()) != null)
                {
                    ddlSubCategory.Items.FindByText(Expenseinfo["SUBCATEGORY"].ToString()).Selected = true;
                    ddlSubCategoryCommon();
                }
                /*if (ddlIssuedType.Items.FindByText(Expenseinfo["ISSUEDTOWHOM"].ToString()) != null)
                {
                    ddlIssuedType.Items.FindByText(Expenseinfo["ISSUEDTOWHOM"].ToString()).Selected = true; 
                }*/
                 ddlIssuedType.Text = Expenseinfo["ISSUEDTOWHOM"].ToString();
            }
            else if (Expenseinfo["EXPENSECATEGORY"].ToString().Equals("Funds Transfer"))
            {
                //if (ddlHospital.Items.Count >= 1)
                //{
                //    ddlHospital.SelectedIndex = 0;
                //}
                //else
                //{
                    ddlHospital.DataSource = null;
                    ddlHospital.Items.Clear();
                //}
                //if (ddlDepartment.Items.Count >= 1)
                //{
                //    ddlDepartment.SelectedIndex = 0;
                //}
                //else
                //{
                    ddlDepartment.DataSource = null;
                    ddlDepartment.Items.Clear();
                //}
                FillAllHosp();
                //getHospDepartment();
                TransferDistrict.Visible = true;

            }
            txtChequeDate.Value = Expenseinfo["CHEQUEISSUEDATE1"].ToString();
            //ChequeDate.Visible = true;
            txtBankDate.Value = Expenseinfo["CHEQUEISSUEDATE1"].ToString();
            txtProposalon.Value = Expenseinfo["PRO_SUBMITTEDON1"].ToString();
            if (Expenseinfo["CHEQUETYPE"].ToString().Equals("Cheque"))
            {
                ddlChequeType.Items.FindByText(Expenseinfo["CHEQUETYPE"].ToString()).Selected = true;
                txtChequeNo.Visible = true;
                txtNeft.Visible = false;
                txtChequeNo.Text = Expenseinfo["CHEQUENO"].ToString();
                ChequeNo.Visible = true;
            }
            else if (Expenseinfo["CHEQUETYPE"].ToString().Equals("NEFT"))
            {
                ddlChequeType.Items.FindByText(Expenseinfo["CHEQUETYPE"].ToString()).Selected = true;
                txtChequeNo.Visible = false;
                txtNeft.Visible = true;
                txtNeft.Text = Expenseinfo["CHEQUENO"].ToString();
                ChequeNo.Visible = true;
            }
            else
            {
                txtChequeNo.Visible = false;
                txtNeft.Visible = false;
                ChequeNo.Visible = false;
            }
            txtAmount.Text = Expenseinfo["EXPENSEAMOUNT"].ToString();
            if (!ddlCategory.SelectedItem.Text.ToString().Equals("Others"))
            {
                txtIssued.Text = Expenseinfo["ISSUEDTOWHOM"].ToString();
            }
            txtItem.Text = Expenseinfo["PRO_ITEM"].ToString();
            if (ddlStatus.Items.FindByText(Expenseinfo["PRO_STATUS"].ToString()) != null)
            {
                ddlStatus.Items.FindByText(Expenseinfo["PRO_STATUS"].ToString()).Selected = true;
                //Status.Visible = true;
                ddlStatusCommon();
            }
            txtFundsTransfer.Text = Expenseinfo["PRO_APP_FUNDSTRANSFER"].ToString();
            txtFTDate.Value = Expenseinfo["PRO_APP_FTDATE1"].ToString();
            txtPurpose.Text = Expenseinfo["PURPOSE"].ToString();
            txtAmountTransfer.Text = Expenseinfo["PRO_APP_TRANSFERBACK"].ToString();
            txtATDate.Value = Expenseinfo["PRO_APP_TBDATE1"].ToString();
            txtDeniedDate.Value = Expenseinfo["PRO_DEN_DATE1"].ToString();
            txtRemarks.Text = Expenseinfo["PRO_DEN_REMARKS"].ToString();
            LBFile1.Text = Expenseinfo["EXPENSES_FILE"].ToString();
            if (DdlProvider.Items.FindByValue(Expenseinfo["ENTITYCODE"].ToString()) != null)
            {
                DdlProvider.ClearSelection();
                DdlProvider.Items.FindByValue(Expenseinfo["ENTITYCODE"].ToString()).Selected = true;
            }
            
            
            if (DDLtpaZone.Items.FindByText(Expenseinfo["FUNDSTRANSFER_HOSPITAL_ZONE"].ToString()) != null)
            {
                DDLtpaZone.Items.FindByText(Expenseinfo["FUNDSTRANSFER_HOSPITAL_ZONE"].ToString()).Selected = true;
               
            }
            if (ddlHospital.Items.FindByValue(Expenseinfo["FUNDSTRANSFER_HOSPCODE"].ToString()) != null)
            {
                ddlHospital.Items.FindByValue(Expenseinfo["FUNDSTRANSFER_HOSPCODE"].ToString()).Selected = true;
                Hospital.Visible = true;
                getHospDepartment();
            }
            if (ddlDepartment.Items.FindByText(Expenseinfo["FUNDSTRANSFER_DEPARTMENT"].ToString()) != null)
            {
                ddlDepartment.Items.FindByText(Expenseinfo["FUNDSTRANSFER_DEPARTMENT"].ToString()).Selected = true;
                Department.Visible = true; 
            }

           
            

            btnSave.Text = "Update";

            // through url if they ht refno it will redirect to 
            string str_submitDate = Expenseinfo["CREATEDDATE"].ToString();
            DateTime submit_dt = DateTime.Parse(str_submitDate);
            DateTime btnEdit_Time = submit_dt.AddMinutes(120);
            if (btnEdit_Time < DateTime.Now)
            {
                Response.Redirect("ExpensesInbox.aspx");
            }
        }
    }
    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DdlProvider.SelectedIndex == 0 && ViewState["TPAPAYER"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the TPA/Payer.');", true);
            ddlCategory.SelectedIndex = 0;
        }
        else
        {
            ddlCategoryCommon();
            if (ddlSubCategory.Items.Count >= 1)
            {
                ddlSubCategory.SelectedIndex = 0;
            }
            else
            {
                ddlSubCategory.DataSource = null;
                ddlSubCategory.Items.Clear();
            } 
            //ddlSubCategory1.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
            ddlChequeType.SelectedIndex = 0;
            //ddlBankInterestType.SelectedIndex = 0;
            //DDLtpaZone.SelectedIndex = 0;
            if (ddlHospital.Items.Count >= 1)
            { 
                ddlHospital.SelectedIndex = 0;
            }
            else
            {
                ddlHospital.DataSource = null;
                ddlHospital.Items.Clear();
            }
            if (ddlDepartment.Items.Count >= 1)
            { 
                ddlDepartment.SelectedIndex = 0;
            }
            else
            {
                ddlDepartment.DataSource = null;
                ddlDepartment.Items.Clear();
            }
            /*if (ddlIssuedType.Items.Count >= 1)
            {
                ddlIssuedType.SelectedIndex = 0;
            }
            else
            {
                ddlIssuedType.DataSource = null;
                ddlIssuedType.Items.Clear();
            }*/
            ddlIssuedType.Text="";
        }
    }
    protected void ddlCategoryCommon()
    {
        //txtIssued.Enabled = true;
        lblUploads.Visible = true;
        ChequeNo.Visible = false;
        if (ddlCategory.SelectedIndex == 0)
        {
            SubCategory.Visible = false;
            //SubCategory1.Visible = false;
            //BankInterestType.Visible = false;
            BedsPrev.Visible = false;
            txtBedsPrev.Text = "";
            BedsCount.Visible = false;
            txtBedsCount.Text = "";
            BedsAfter.Visible = false;
            txtBedsAfter.Text = "";
            ChequeDate.Visible = false;
            txtChequeDate.Value = "";
            Proposedon.Visible = false;
            txtProposalon.Value = "";
            //ChequeNo.Visible = false;
            Paymentmode.Visible = false;
            //ddlChequeType.SelectedIndex = 0;
            txtChequeNo.Text = "";
            txtNeft.Text = "";
            Amount.Visible = false;
            txtAmount.Text = "";
            Issued.Visible = false;
            txtIssued.Text = "";
            txtIssued.Visible = true;
            ddlIssuedType.Visible = false;
            Item.Visible = false;
            txtItem.Text = "";
            Status.Visible = false;
            FundsTransfer.Visible = false;
            txtFundsTransfer.Text = "";
            FTDate.Visible = false;
            txtFTDate.Value = "";
            Purpose.Visible = false;
            txtPurpose.Text = "";
            AmountTransfer.Visible = false;
            txtAmountTransfer.Text = "";
            ATDate.Visible = false;
            txtATDate.Value = "";
            DeniedDate.Visible = false;
            txtDeniedDate.Value = "";
            Remarks.Visible = false;
            txtRemarks.Text = "";
            BankDate.Visible = false;
            Upload.Visible = false;
            txtBankDate.Value = "";
            TransferDistrict.Visible = false;
            Hospital.Visible = false;
            Department.Visible = false;
            btnSave.Enabled = false;
        }
        else if (ddlCategory.SelectedItem.Text.ToString().Equals("Incentive") || ddlCategory.SelectedItem.Text.ToString().Equals("Funds Transfer"))
        {
            TransferDistrict.Visible = false;
            Hospital.Visible = false;
            Department.Visible = false;
            //if (ddlCategory.SelectedItem.Text.ToString().Equals("Others"))
            //{
            //    txtIssued.Text = "DEAN";
            //    txtIssued.Enabled = false;
            //}
            //else
            //{
            //    txtIssued.Text = "";
            //    txtIssued.Enabled = true;
            //}
            if (ddlCategory.SelectedItem.Text.ToString().Equals("Funds Transfer"))
            {
                //FillMainHospDdl(txtService.Text.Trim(), txtDistrict.Text.Trim());
                FillAllHosp();
                Hospital.Visible = true;
                TransferDistrict.Visible = true;
                Hospital.Visible = true;
                Department.Visible = true;
            }

            SubCategory.Visible = false;
            //SubCategory1.Visible = false;
            //BankInterestType.Visible = false;
            BedsPrev.Visible = false;
            txtBedsPrev.Text = "";
            BedsCount.Visible = false;
            txtBedsCount.Text = "";
            BedsAfter.Visible = false;
            txtBedsAfter.Text = "";
            ChequeDate.Visible = true;
            Proposedon.Visible = false;
            txtProposalon.Value = "";
            //ChequeNo.Visible = true;
            Paymentmode.Visible = true;
            Amount.Visible = true;
            Issued.Visible = true;
            txtIssued.Text = "";
            txtIssued.Visible = true;
            ddlIssuedType.Visible = false;
            Item.Visible = false;
            txtItem.Text = "";
            Status.Visible = false;
            FundsTransfer.Visible = false;
            txtFundsTransfer.Text = "";
            FTDate.Visible = false;
            txtFTDate.Value = "";
            Purpose.Visible = true;
            AmountTransfer.Visible = false;
            txtAmountTransfer.Text = "";
            ATDate.Visible = false;
            txtATDate.Value = ""; ;
            DeniedDate.Visible = false;
            txtDeniedDate.Value = "";
            Remarks.Visible = false;
            txtRemarks.Text = "";
            Upload.Visible = true;
            BankDate.Visible = false;
            txtBankDate.Value = "";
            btnSave.Enabled = true;
        }
        else if (ddlCategory.SelectedItem.Text.ToString().Equals("Others"))
        {
            if (ddlSubCategory.Items.Count >= 1)
            {
                ddlSubCategory.DataSource = null;
                ddlSubCategory.Items.Clear();
            }
            /*if (ddlIssuedType.Items.Count >= 1)
            {
                ddlIssuedType.DataSource = null;
                ddlIssuedType.Items.Clear();
            }*/
		ddlIssuedType.Text="";
            ddlSubCategory.Items.AddRange(objExpenBAL.GetOtherIncomeExpenses());
            //ddlIssuedType.Items.AddRange(objExpenBAL.GetOtherIncomeExpensesType());
            SubCategory.Visible = true;
            //SubCategory1.Visible = false;
            //BankInterestType.Visible = false;
            BedsPrev.Visible = false;
            txtBedsPrev.Text = "";
            BedsCount.Visible = false;
            txtBedsCount.Text = "";
            BedsAfter.Visible = false;
            txtBedsAfter.Text = "";
            ChequeDate.Visible = false;
            txtChequeDate.Value = "";
            Proposedon.Visible = false;
            txtProposalon.Value = "";
            //ChequeNo.Visible = false;
            Paymentmode.Visible = false;
            //ddlChequeType.SelectedIndex = 0;
            txtChequeNo.Text = "";
            txtNeft.Text = "";
            Amount.Visible = false;
            txtAmount.Text = "";
            Issued.Visible = false;
            txtIssued.Text = "";
            txtIssued.Visible = false;
            ddlIssuedType.Visible = true;
            Item.Visible = false;
            txtItem.Text = "";
            Status.Visible = false;
            FundsTransfer.Visible = false;
            txtFundsTransfer.Text = "";
            FTDate.Visible = false;
            txtFTDate.Value = "";
            Purpose.Visible = false;
            txtPurpose.Text = "";
            AmountTransfer.Visible = false;
            txtAmountTransfer.Text = "";
            ATDate.Visible = false;
            txtATDate.Value = "";
            DeniedDate.Visible = false;
            txtDeniedDate.Value = "";
            Remarks.Visible = false;
            txtRemarks.Text = "";
            Upload.Visible = false;
            BankDate.Visible = false;
            txtBankDate.Value = "";
            TransferDistrict.Visible = false;
            Hospital.Visible = false;
            Department.Visible = false;
            btnSave.Enabled = false;
        }
        else if (ddlCategory.SelectedItem.Text.ToString().Equals("Consumables"))
        {
            if (ddlSubCategory.Items.Count >= 1)
            {
                ddlSubCategory.DataSource = null;
                ddlSubCategory.Items.Clear();
            }
            ddlSubCategory.Items.AddRange(objExpenBAL.GetConsumables());
            SubCategory.Visible = true;
            //SubCategory1.Visible = false;
            //BankInterestType.Visible = false;
            BedsPrev.Visible = false;
            txtBedsPrev.Text = "";
            BedsCount.Visible = false;
            txtBedsCount.Text = "";
            BedsAfter.Visible = false;
            txtBedsAfter.Text = "";
            ChequeDate.Visible = false;
            txtChequeDate.Value = "";
            Proposedon.Visible = false;
            txtProposalon.Value = "";
            //ChequeNo.Visible = false;
            Paymentmode.Visible = false;
            //ddlChequeType.SelectedIndex = 0;
            txtChequeNo.Text = "";
            txtNeft.Text = "";
            Amount.Visible = false;
            txtAmount.Text = "";
            Issued.Visible = false;
            txtIssued.Text = "";
            txtIssued.Visible = true;
            ddlIssuedType.Visible = false;
            Item.Visible = false;
            txtItem.Text = "";
            Status.Visible = false;
            FundsTransfer.Visible = false;
            txtFundsTransfer.Text = "";
            FTDate.Visible = false;
            txtFTDate.Value = "";
            Purpose.Visible = false;
            txtPurpose.Text = "";
            AmountTransfer.Visible = false;
            txtAmountTransfer.Text = "";
            ATDate.Visible = false;
            txtATDate.Value = "";
            DeniedDate.Visible = false;
            txtDeniedDate.Value = "";
            Remarks.Visible = false;
            txtRemarks.Text = "";
            Upload.Visible = false;
            BankDate.Visible = false;
            txtBankDate.Value = "";
            TransferDistrict.Visible = false;
            Hospital.Visible = false;
            Department.Visible = false;
            btnSave.Enabled = false;
        }
        else if (ddlCategory.SelectedItem.Text.ToString().Equals("Infrastructure"))
        {
            if (ddlSubCategory.Items.Count >= 1)
            {
                ddlSubCategory.DataSource = null;
                ddlSubCategory.Items.Clear();
            }
            ddlSubCategory.Items.AddRange(objExpenBAL.GetInfrastructure());
            SubCategory.Visible = true;
            //SubCategory1.Visible = true;
            //BankInterestType.Visible = false;
            BedsPrev.Visible = false;
            txtBedsPrev.Text = "";
            BedsCount.Visible = false;
            txtBedsCount.Text = "";
            BedsAfter.Visible = false;
            txtBedsAfter.Text = "";
            ChequeDate.Visible = false;
            txtChequeDate.Value = "";
            Proposedon.Visible = false;
            txtProposalon.Value = "";
            //ChequeNo.Visible = false;
            Paymentmode.Visible = false;
            //ddlChequeType.SelectedIndex = 0;
            txtChequeNo.Text = "";
            txtNeft.Text = "";
            Amount.Visible = false;
            txtAmount.Text = "";
            Issued.Visible = false;
            txtIssued.Text = "";
            txtIssued.Visible = true;
            ddlIssuedType.Visible = false;
            Item.Visible = false;
            txtItem.Text = "";
            Status.Visible = false;
            FundsTransfer.Visible = false;
            txtFundsTransfer.Text = "";
            FTDate.Visible = false;
            txtFTDate.Value = "";
            Purpose.Visible = false;
            txtPurpose.Text = "";
            AmountTransfer.Visible = false;
            txtAmountTransfer.Text = "";
            ATDate.Visible = false;
            txtATDate.Value = "";
            DeniedDate.Visible = false;
            txtDeniedDate.Value = "";
            Remarks.Visible = false;
            txtRemarks.Text = "";
            Upload.Visible = false;
            BankDate.Visible = false;
            txtBankDate.Value = "";
            TransferDistrict.Visible = false;
            Hospital.Visible = false;
            Department.Visible = false;
            btnSave.Enabled = false;
        }
        else if (ddlCategory.SelectedItem.Text.ToString().Equals("Bank Interests"))
        {
            if (ddlSubCategory.Items.Count >= 1)
            {
                ddlSubCategory.DataSource = null;
                ddlSubCategory.Items.Clear();
            }
            ddlSubCategory.Items.AddRange(objExpenBAL.GetBankInterest());
            SubCategory.Visible = true;
            //SubCategory1.Visible = false;
            //BankInterestType.Visible = true;
            BedsPrev.Visible = false;
            txtBedsPrev.Text = "";
            BedsCount.Visible = false;
            txtBedsCount.Text = "";
            BedsAfter.Visible = false;
            txtBedsAfter.Text = "";
            ChequeDate.Visible = false;
            txtChequeDate.Value = "";
            Proposedon.Visible = false;
            txtProposalon.Value = "";
            //ChequeNo.Visible = false;
            Paymentmode.Visible = false;
            //ddlChequeType.SelectedIndex = 0;
            txtChequeNo.Text = "";
            txtNeft.Text = "";
            Amount.Visible = false;
            txtAmount.Text = "";
            Issued.Visible = false;
            txtIssued.Text = "";
            txtIssued.Visible = true;
            ddlIssuedType.Visible = false;
            Item.Visible = false;
            txtItem.Text = "";
            Status.Visible = false;
            FundsTransfer.Visible = false;
            txtFundsTransfer.Text = "";
            FTDate.Visible = false;
            txtFTDate.Value = "";
            Purpose.Visible = false;
            txtPurpose.Text = "";
            AmountTransfer.Visible = false;
            txtAmountTransfer.Text = "";
            ATDate.Visible = false;
            txtATDate.Value = "";
            DeniedDate.Visible = false;
            txtDeniedDate.Value = "";
            Remarks.Visible = false;
            txtRemarks.Text = "";
            Upload.Visible = false;
            BankDate.Visible = false;
            txtBankDate.Value = "";
            TransferDistrict.Visible = false;
            Hospital.Visible = false;
            Department.Visible = false;
            btnSave.Enabled = false;
        }
        else
        {
            SubCategory.Visible = false;
            //SubCategory1.Visible = false;
            //BankInterestType.Visible = false;
            BedsPrev.Visible = false;
            txtBedsPrev.Text = "";
            BedsCount.Visible = false;
            txtBedsCount.Text = "";
            BedsAfter.Visible = false;
            txtBedsAfter.Text = "";
            ChequeDate.Visible = false;
            txtChequeDate.Value = "";
            Proposedon.Visible = false;
            txtProposalon.Value = "";
            //ChequeNo.Visible = false;
            Paymentmode.Visible = false;
            //ddlChequeType.SelectedIndex = 0;
            txtChequeNo.Text = "";
            txtNeft.Text = "";
            Amount.Visible = true;
            Issued.Visible = false;
            txtIssued.Text = "";
            txtIssued.Visible = true;
            ddlIssuedType.Visible = false;
            Item.Visible = false;
            txtItem.Text = "";
            Status.Visible = false;
            FundsTransfer.Visible = false;
            txtFundsTransfer.Text = "";
            FTDate.Visible = false;
            txtFTDate.Value = "";
            Purpose.Visible = true;
            txtPurpose.Text = "";
            AmountTransfer.Visible = false;
            txtAmountTransfer.Text = "";
            ATDate.Visible = false;
            txtATDate.Value = "";
            DeniedDate.Visible = false;
            txtDeniedDate.Value = "";
            Remarks.Visible = false;
            txtRemarks.Text = "";
            Upload.Visible = true;
            BankDate.Visible = true;
            txtBankDate.Value = "";
            btnSave.Enabled = true;
            TransferDistrict.Visible = false;
            Hospital.Visible = false;
            Department.Visible = false;
            lblUploads.Visible = false;
        }    
	lblPurpose.Text="Purpose";
	if (ddlCategory.SelectedItem.Text.ToString().Equals("Incentive") || ddlCategory.SelectedItem.Text.ToString().Equals("Others"))
       {
		lblPurpose.Text="Remarks";
       }

    }
    protected void ddlSubCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlSubCategoryCommon();
         
        ddlStatus.SelectedIndex = 0;
        ddlChequeType.SelectedIndex = 0;
    }
    protected void ddlSubCategoryCommon()
    {
        if (ddlSubCategory.SelectedIndex == 0)
        {
            BedsPrev.Visible = false;
            txtBedsPrev.Text = "";
            BedsCount.Visible = false;
            txtBedsCount.Text = "";
            BedsAfter.Visible = false;
            txtBedsAfter.Text = "";
            ChequeDate.Visible = false;
            txtChequeDate.Value = "";
            Proposedon.Visible = false;
            txtProposalon.Value = "";
            //ChequeNo.Visible = false;
            Paymentmode.Visible = false;
            //ddlChequeType.SelectedIndex = 0;
            txtChequeNo.Text = "";
            txtNeft.Text = "";
            Amount.Visible = false;
            txtAmount.Text = "";
            Issued.Visible = false;
            txtIssued.Text = "";
            txtIssued.Visible = true;
            ddlIssuedType.Visible = false;
            Item.Visible = false;
            txtItem.Text = "";
            Status.Visible = false;
            FundsTransfer.Visible = false;
            txtFundsTransfer.Text = "";
            FTDate.Visible = false;
            txtFTDate.Value = "";
            Purpose.Visible = false;
            txtPurpose.Text = "";
            AmountTransfer.Visible = false;
            txtAmountTransfer.Text = "";
            ATDate.Visible = false;
            txtATDate.Value = "";
            DeniedDate.Visible = false;
            txtDeniedDate.Value = "";
            Remarks.Visible = false;
            txtRemarks.Text = "";
            Upload.Visible = false;
            BankDate.Visible = false;
            txtBankDate.Value = "";
            btnSave.Enabled = false;
        }
        else if (ddlSubCategory.SelectedItem.Text.ToString().Equals("Proposals-PWD") || ddlSubCategory.SelectedItem.Text.ToString().Equals("Proposals-TNMSC"))
        {
            BedsPrev.Visible = false;
            txtBedsPrev.Text = "";
            BedsCount.Visible = false;
            txtBedsCount.Text = "";
            BedsAfter.Visible = false;
            txtBedsAfter.Text = "";
            ChequeDate.Visible = false;
            txtChequeDate.Value = "";
            Proposedon.Visible = true;
            //ChequeNo.Visible = true;
            Paymentmode.Visible = true;
            Amount.Visible = true;
            Issued.Visible = false;
            txtIssued.Text = "";
            txtIssued.Visible = true;
            ddlIssuedType.Visible = false;
            Item.Visible = true;
            Status.Visible = true;
            FundsTransfer.Visible = false;
            txtFundsTransfer.Text = "";
            FTDate.Visible = false;
            txtFTDate.Value = "";
            Purpose.Visible = false;
            txtPurpose.Text = "";
            AmountTransfer.Visible = false;
            txtAmountTransfer.Text = "";
            ATDate.Visible = false;
            txtATDate.Value = "";
            DeniedDate.Visible = false;
            txtDeniedDate.Value = "";
            Remarks.Visible = false;
            txtRemarks.Text = "";
            Upload.Visible = true;
            BankDate.Visible = false;
            txtBankDate.Value = "";
            btnSave.Enabled = false;
        }
        else if (ddlSubCategory.SelectedItem.Text.ToString().Equals("Beds"))
        {
            DataTable dt = new DataTable();
            dt = objExpenBAL.GetCurrentBedCount(DdlProvider.SelectedValue.ToString().Trim(), hospcode, ddlSubCategory.SelectedItem.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                //if (Request.QueryString["REFNO"] != null)
                //{
                //    if (txtBedsAfter.Text.Length == 0)
                //    {
                //        txtBedsPrev.Text = ViewState["BEDPREVIOUSENTRTY"].ToString();
                //        txtBedsCount.Text = ViewState["NOOFBED"].ToString();
                //        txtBedsAfter.Text = ViewState["BEDCURRENTENTRTY"].ToString();
                //    }                     
                //    if (Convert.ToInt64(txtBedsAfter.Text.Trim()) != Convert.ToInt64(dt.Rows[0]["BEDCURRENTENTRTY"].ToString()))
                //    {
                //        Int64 newValue;
                //        newValue = (Convert.ToInt64(dt.Rows[0]["BEDCURRENTENTRTY"].ToString()) - Convert.ToInt64(txtBedsAfter.Text.Trim()));
                //        newValue = Convert.ToInt64(txtBedsPrev.Text.Trim()) + newValue;
                //        txtBedsPrev.Text = newValue.ToString();
                //        Int64 BedsAfterss = Convert.ToInt64(txtBedsPrev.Text.Trim()) + Convert.ToInt64(txtBedsCount.Text.Trim());
                //        txtBedsAfter.Text = BedsAfterss.ToString();
                //    }                    
                //}
                //else
                //{
                //    txtBedsPrev.Text = dt.Rows[0]["BEDCURRENTENTRTY"].ToString();
                //    txtBedsAfter.Text = dt.Rows[0]["BEDCURRENTENTRTY"].ToString();
                //}
                if (Request.QueryString["REFNO"] != null)
                {
                    if (txtBedsAfter.Text.Length == 0)
                    {
                        txtBedsPrev.Text = ViewState["BEDPREVIOUSENTRTY"].ToString();
                        txtBedsCount.Text = ViewState["NOOFBED"].ToString();
                        txtBedsAfter.Text = ViewState["BEDCURRENTENTRTY"].ToString();
                    }
                    //if (Convert.ToInt64(txtBedsAfter.Text.Trim()) != Convert.ToInt64(ViewState["BEDCURRENTENTRTY"].ToString()))
                    //{
                    //    Int64 newValue;
                    //    newValue = (Convert.ToInt64(dt.Rows[0]["BEDCURRENTENTRTY"].ToString()) - Convert.ToInt64(txtBedsAfter.Text.Trim()));
                    //    newValue = Convert.ToInt64(txtBedsPrev.Text.Trim()) + newValue;
                    //    txtBedsPrev.Text = newValue.ToString();
                    //    Int64 BedsAfterss = Convert.ToInt64(txtBedsPrev.Text.Trim()) + Convert.ToInt64(txtBedsCount.Text.Trim());
                    //    txtBedsAfter.Text = BedsAfterss.ToString();
                    //}
                }
                else
                {
                    txtBedsPrev.Text = dt.Rows[0]["BEDCOUNT"].ToString();
                    txtBedsAfter.Text = dt.Rows[0]["BEDCOUNT"].ToString();
                }

            }
            else
            {
                txtBedsPrev.Text = "0";
                txtBedsAfter.Text = "0";
            }

            BedsPrev.Visible = true;
            BedsCount.Visible = true;
            BedsAfter.Visible = true;
            ChequeDate.Visible = true;
            Proposedon.Visible = false;
            txtProposalon.Value = "";
            //ChequeNo.Visible = true;
            Paymentmode.Visible = true;
            Amount.Visible = true;
            Issued.Visible = true;
            txtIssued.Text = "";
            txtIssued.Visible = true;
            ddlIssuedType.Visible = false;
            Item.Visible = false;
            txtItem.Text = "";
            Status.Visible = false;
            FundsTransfer.Visible = false;
            txtFundsTransfer.Text = "";
            FTDate.Visible = false;
            txtFTDate.Value = "";
            Purpose.Visible = true;
            AmountTransfer.Visible = false;
            txtAmountTransfer.Text = "";
            ATDate.Visible = false;
            txtATDate.Value = "";
            DeniedDate.Visible = false;
            txtDeniedDate.Value = "";
            Remarks.Visible = false;
            txtRemarks.Text = "";
            Upload.Visible = true;
            BankDate.Visible = false;
            txtBankDate.Value = "";
            btnSave.Enabled = true;
        }
        else if (ddlSubCategory.SelectedItem.Text.ToString().Equals("Interest Credited in Hospital Account"))
        {
            BedsPrev.Visible = false;
            txtBedsPrev.Text = "";
            BedsCount.Visible = false;
            txtBedsCount.Text = "";
            BedsAfter.Visible = false;
            txtBedsAfter.Text = "";
            ChequeDate.Visible = false;
            txtChequeDate.Value = "";
            Proposedon.Visible = false;
            txtProposalon.Value = "";
            //ChequeNo.Visible = false;
            Paymentmode.Visible = false;
            //ddlChequeType.SelectedIndex = 0;
            txtChequeNo.Text = "";
            txtNeft.Text = "";
            Amount.Visible = true;
            Issued.Visible = false;
            txtIssued.Text = "";
            txtIssued.Visible = true;
            ddlIssuedType.Visible = false;
            Item.Visible = false;
            txtItem.Text = "";
            Status.Visible = false;
            FundsTransfer.Visible = false;
            txtFundsTransfer.Text = "";
            FTDate.Visible = false;
            txtFTDate.Value = "";
            Purpose.Visible = false;
            txtPurpose.Text = "";
            AmountTransfer.Visible = false;
            txtAmountTransfer.Text = "";
            ATDate.Visible = false;
            txtATDate.Value = "";
            DeniedDate.Visible = false;
            txtDeniedDate.Value = "";
            Remarks.Visible = false;
            txtRemarks.Text = "";
            Upload.Visible = false;
            BankDate.Visible = true;
            txtBankDate.Value = "";
            btnSave.Enabled = true;
            TransferDistrict.Visible = false;
            Hospital.Visible = false;
            Department.Visible = false;
            lblUploads.Visible = false;
        }
        else
        {
            BedsPrev.Visible = false;
            txtBedsPrev.Text = "";
            BedsCount.Visible = false;
            txtBedsCount.Text = "";
            BedsAfter.Visible = false;
            txtBedsAfter.Text = "";
            ChequeDate.Visible = true;
            Proposedon.Visible = false;
            txtProposalon.Value = "";
            //ChequeNo.Visible = true;
            Paymentmode.Visible = true;
            Amount.Visible = true;
            Issued.Visible = true;
             
            Item.Visible = false;
            txtItem.Text = "";
            Status.Visible = false;
            FundsTransfer.Visible = false;
            txtFundsTransfer.Text = "";
            FTDate.Visible = false;
            txtFTDate.Value = "";
            Purpose.Visible = true;
            AmountTransfer.Visible = false;
            txtAmountTransfer.Text = "";
            ATDate.Visible = false;
            txtATDate.Value = "";
            DeniedDate.Visible = false;
            txtDeniedDate.Value = "";
            Remarks.Visible = false;
            txtRemarks.Text = "";
            Upload.Visible = true;
            BankDate.Visible = false;
            txtBankDate.Value = "";
            btnSave.Enabled = true;
        }

lblIssued.Text="Issued to whom";
	if (ddlSubCategory.SelectedItem.Text.ToString().Equals("Income"))
	{
	lblIssued.Text="Received from";
	}

    }
    protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlStatusCommon();
    }
    protected void ddlStatusCommon()
    {
        if (ddlStatus.SelectedIndex==0)
        {
            FundsTransfer.Visible = false;
            txtFundsTransfer.Text = "";
            FTDate.Visible = false;
            txtFTDate.Value = "";
            Purpose.Visible = false;
            txtPurpose.Text = "";
            AmountTransfer.Visible = false;
            txtAmountTransfer.Text = "";
            ATDate.Visible = false;
            txtATDate.Value = "";
            DeniedDate.Visible = false;
            txtDeniedDate.Value = "";
            Remarks.Visible = false;
            txtRemarks.Text = "";
            btnSave.Enabled = false;
        }
        else if (ddlStatus.SelectedItem.Text.ToString().Equals("Approved"))
        {
            FundsTransfer.Visible = true;
            FTDate.Visible = true;
            Purpose.Visible = true;
            AmountTransfer.Visible = true;
            ATDate.Visible = true;
            DeniedDate.Visible = false;
            txtDeniedDate.Value = "";
            Remarks.Visible = false;
            txtRemarks.Text = "";
            btnSave.Enabled = true;
        }
        else
        {
            FundsTransfer.Visible = false;
            txtFundsTransfer.Text = "";
            FTDate.Visible = false;
            txtFTDate.Value = "";
            Purpose.Visible = false;
            txtPurpose.Text = "";
            AmountTransfer.Visible = false;
            txtAmountTransfer.Text = "";
            ATDate.Visible = false;
            txtATDate.Value = "";
            DeniedDate.Visible = true;
            Remarks.Visible = true;
            btnSave.Enabled = true;
        }
    }
    protected void ddlSubCategory1_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlSubCategory1Common();
        ddlStatus.SelectedIndex = 0;
        ddlChequeType.SelectedIndex = 0;
    }
    protected void ddlSubCategory1Common()
    {
        if (ddlSubCategory.SelectedIndex==0)
        {
            BedsPrev.Visible = false;
            txtBedsPrev.Text = "";
            BedsCount.Visible = false;
            txtBedsCount.Text = "";
            BedsAfter.Visible = false;
            txtBedsAfter.Text = "";
            ChequeDate.Visible = false;
            txtChequeDate.Value = "";
            Proposedon.Visible = false;
            txtProposalon.Value = "";
            //ChequeNo.Visible = false;
            Paymentmode.Visible = false;
            //ddlChequeType.SelectedIndex = 0;
            txtChequeNo.Text = "";
            txtNeft.Text = "";
            Amount.Visible = false;
            txtAmount.Text = "";
            Issued.Visible = false;
            txtIssued.Text = "";
            Item.Visible = false;
            txtItem.Text = "";
            Status.Visible = false;
            FundsTransfer.Visible = false;
            txtFundsTransfer.Text = "";
            FTDate.Visible = false;
            txtFTDate.Value = "";
            Purpose.Visible = false;
            txtPurpose.Text = "";
            AmountTransfer.Visible = false;
            txtAmountTransfer.Text = "";
            ATDate.Visible = false;
            txtATDate.Value = "";
            DeniedDate.Visible = false;
            txtDeniedDate.Value = "";
            Remarks.Visible = false;
            txtRemarks.Text = "";
            Upload.Visible = false;
            BankDate.Visible = false;
            txtBankDate.Value = "";
            btnSave.Enabled = false;
        }
        else if (ddlSubCategory.SelectedItem.Text.ToString().Equals("Proposals-PWD") || ddlSubCategory.SelectedItem.Text.ToString().Equals("Proposals-TNMSC"))
        {
            BedsPrev.Visible = false;
            txtBedsPrev.Text = "";
            BedsCount.Visible = false;
            txtBedsCount.Text = "";
            BedsAfter.Visible = false;
            txtBedsAfter.Text = "";
            ChequeDate.Visible = false;
            txtChequeDate.Value = "";
            Proposedon.Visible = true;
            //ChequeNo.Visible = true;
            Paymentmode.Visible = true;
            Amount.Visible = true;
            Issued.Visible = false;
            txtIssued.Text = "";
            Item.Visible = true;
            Status.Visible = true;
            FundsTransfer.Visible = false;
            txtFundsTransfer.Text = "";
            FTDate.Visible = false;
            txtFTDate.Value = "";
            Purpose.Visible = false;
            txtPurpose.Text = "";
            AmountTransfer.Visible = false;
            txtAmountTransfer.Text = "";
            ATDate.Visible = false;
            txtATDate.Value = "";
            DeniedDate.Visible = false;
            txtDeniedDate.Value = "";
            Remarks.Visible = false;
            txtRemarks.Text = "";
            Upload.Visible = true;
            BankDate.Visible = false;
            txtBankDate.Value = "";
            btnSave.Enabled = false;
        }
        else if (ddlSubCategory.SelectedItem.Text.ToString().Equals("Beds"))
        {
            DataTable dt = new DataTable();
            dt = objExpenBAL.GetCurrentBedCount(DdlProvider.SelectedValue.ToString().Trim(), hospcode, ddlSubCategory.SelectedItem.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                //if (Request.QueryString["REFNO"] != null)
                //{
                //    if (txtBedsAfter.Text.Length == 0)
                //    {
                //        txtBedsPrev.Text = ViewState["BEDPREVIOUSENTRTY"].ToString();
                //        txtBedsCount.Text = ViewState["NOOFBED"].ToString();
                //        txtBedsAfter.Text = ViewState["BEDCURRENTENTRTY"].ToString();
                //    }                     
                //    if (Convert.ToInt64(txtBedsAfter.Text.Trim()) != Convert.ToInt64(dt.Rows[0]["BEDCURRENTENTRTY"].ToString()))
                //    {
                //        Int64 newValue;
                //        newValue = (Convert.ToInt64(dt.Rows[0]["BEDCURRENTENTRTY"].ToString()) - Convert.ToInt64(txtBedsAfter.Text.Trim()));
                //        newValue = Convert.ToInt64(txtBedsPrev.Text.Trim()) + newValue;
                //        txtBedsPrev.Text = newValue.ToString();
                //        Int64 BedsAfterss = Convert.ToInt64(txtBedsPrev.Text.Trim()) + Convert.ToInt64(txtBedsCount.Text.Trim());
                //        txtBedsAfter.Text = BedsAfterss.ToString();
                //    }                    
                //}
                //else
                //{
                //    txtBedsPrev.Text = dt.Rows[0]["BEDCURRENTENTRTY"].ToString();
                //    txtBedsAfter.Text = dt.Rows[0]["BEDCURRENTENTRTY"].ToString();
                //}
                if (Request.QueryString["REFNO"] != null)
                {
                    if (txtBedsAfter.Text.Length == 0)
                    {
                        txtBedsPrev.Text = ViewState["BEDPREVIOUSENTRTY"].ToString();
                        txtBedsCount.Text = ViewState["NOOFBED"].ToString();
                        txtBedsAfter.Text = ViewState["BEDCURRENTENTRTY"].ToString();
                    }
                    //if (Convert.ToInt64(txtBedsAfter.Text.Trim()) != Convert.ToInt64(ViewState["BEDCURRENTENTRTY"].ToString()))
                    //{
                    //    Int64 newValue;
                    //    newValue = (Convert.ToInt64(dt.Rows[0]["BEDCURRENTENTRTY"].ToString()) - Convert.ToInt64(txtBedsAfter.Text.Trim()));
                    //    newValue = Convert.ToInt64(txtBedsPrev.Text.Trim()) + newValue;
                    //    txtBedsPrev.Text = newValue.ToString();
                    //    Int64 BedsAfterss = Convert.ToInt64(txtBedsPrev.Text.Trim()) + Convert.ToInt64(txtBedsCount.Text.Trim());
                    //    txtBedsAfter.Text = BedsAfterss.ToString();
                    //}
                }
                else
                {                   
                    txtBedsPrev.Text = dt.Rows[0]["BEDCOUNT"].ToString();
                    txtBedsAfter.Text = dt.Rows[0]["BEDCOUNT"].ToString();  
                }

            }
            else
            {
                txtBedsPrev.Text = "0";
                txtBedsAfter.Text = "0";
            }

            BedsPrev.Visible = true;
            BedsCount.Visible = true;
            BedsAfter.Visible = true;
            ChequeDate.Visible = true;
            Proposedon.Visible = false;
            txtProposalon.Value = "";
            //ChequeNo.Visible = true;
            Paymentmode.Visible = true;
            Amount.Visible = true;
            Issued.Visible = true;
            Item.Visible = false;
            txtItem.Text = "";
            Status.Visible = false;
            FundsTransfer.Visible = false;
            txtFundsTransfer.Text = "";
            FTDate.Visible = false;
            txtFTDate.Value = "";
            Purpose.Visible = true;
            AmountTransfer.Visible = false;
            txtAmountTransfer.Text = "";
            ATDate.Visible = false;
            txtATDate.Value = "";
            DeniedDate.Visible = false;
            txtDeniedDate.Value = "";
            Remarks.Visible = false;
            txtRemarks.Text = "";
            Upload.Visible = true;
            BankDate.Visible = false;
            txtBankDate.Value = "";
            btnSave.Enabled = true;
        }
        else
        {
            BedsPrev.Visible = false;
            txtBedsPrev.Text = "";
            BedsCount.Visible = false;
            txtBedsCount.Text = "";
            BedsAfter.Visible = false;
            txtBedsAfter.Text = "";
            ChequeDate.Visible = true;
            Proposedon.Visible = false;
            txtProposalon.Value = "";
            //ChequeNo.Visible = true;
            Paymentmode.Visible = true;
            Amount.Visible = true;
            Issued.Visible = true;
            Item.Visible = false;
            txtItem.Text = "";
            Status.Visible = false;
            FundsTransfer.Visible = false;
            txtFundsTransfer.Text = "";
            FTDate.Visible = false;
            txtFTDate.Value = "";
            Purpose.Visible = true;
            AmountTransfer.Visible = false;
            txtAmountTransfer.Text = "";
            ATDate.Visible = false;
            txtATDate.Value = "";
            DeniedDate.Visible = false;
            txtDeniedDate.Value = "";
            Remarks.Visible = false;
            txtRemarks.Text = "";
            Upload.Visible = true;
            BankDate.Visible = false;
            txtBankDate.Value = "";
            btnSave.Enabled = true;
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        string refnoprefix = "";
        string mastertypedata = "POLYN";
        if (finalvalidation())
        {
            MasterTypeBAL objMasterTypeBAL = new MasterTypeBAL();
            refnoprefix = objMasterTypeBAL.GetMasterTypeDataSet(mastertypedata, DdlProvider.SelectedValue.Trim());
            if (refnoprefix.Length <= 10)
            {
                objExpenBO.REFNO_PREFIX = refnoprefix;
                objExpenBO.REFNO = string.Empty;
                if (Request.QueryString["REFNO"] != null)
                {
                    objExpenBO.REFNO = Request.QueryString["REFNO"].Trim().ToString();
                }
                objExpenBO.USERID = userid;
                objExpenBO.ENTITYCODE = DdlProvider.SelectedValue.ToString().Trim();
                objExpenBO.SERVICE = txtService.Text.Trim();
                objExpenBO.DISTRICT = txtDistrict.Text.Trim();
                objExpenBO.HOSPCODE = hospcode;
                objExpenBO.DEPARTMENT = txtDepartment.Text.Trim();
                objExpenBO.CATEGORY = ddlCategory.SelectedItem.Text.ToString();
                if (ddlCategory.SelectedItem.Text.ToString().Equals("Consumables"))
                {
                    objExpenBO.SUBCATEGORY = ddlSubCategory.SelectedItem.Text.ToString();
                }
                else if (ddlCategory.SelectedItem.Text.ToString().Equals("Infrastructure"))
                {
                    objExpenBO.SUBCATEGORY = ddlSubCategory.SelectedItem.Text.ToString();
                }
                else if (ddlCategory.SelectedItem.Text.ToString().Equals("Bank Interests"))
                {
                    objExpenBO.SUBCATEGORY = ddlSubCategory.SelectedItem.Text.ToString(); 
                }
                else if (ddlCategory.SelectedItem.Text.ToString().Equals("Others"))
                {
                    objExpenBO.SUBCATEGORY = ddlSubCategory.SelectedItem.Text.ToString();
                }
                else
                {
                    objExpenBO.SUBCATEGORY = string.Empty;
                }
                //Int32 Bedsprev;
                //if (Int32.TryParse(txtBedsPrev.Text.Trim().ToString(), out Bedsprev))
                //{
                //    objExpenBO.BEDSPREV = Bedsprev;
                //}
                Int32 Bedscount;
                if (Int32.TryParse(txtBedsCount.Text.Trim().ToString(), out Bedscount))
                {
                    objExpenBO.BEDSCOUNT = Bedscount;
                }
                //Int32 Bedsafter;
                //if (Int32.TryParse(txtBedsAfter.Text.Trim().ToString(), out Bedsafter))
                //{
                //    objExpenBO.BEDSAFTER = Bedsafter;
                //}
                if (txtChequeDate.Value.Length > 5)
                {
                    DateTime chequedt;
                    string dformat = "dd/MM/yyyy";
                    string ddDate = txtChequeDate.Value.Trim();
                    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out chequedt))
                    {
                    }
                    objExpenBO.CHEQUEDATE = chequedt.ToString();
                }
                else if (txtBankDate.Value.Length > 5)
                {
                    DateTime bankdt;
                    string dformat = "dd/MM/yyyy";
                    string ddDate = txtBankDate.Value.Trim();
                    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out bankdt))
                    {
                    }
                    objExpenBO.CHEQUEDATE = bankdt.ToString();
                }
                if (txtProposalon.Value.Length > 5)
                {
                    DateTime Proposalondt;
                    string dformat = "dd/MM/yyyy";
                    string ddDate = txtProposalon.Value.Trim();
                    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out Proposalondt))
                    {
                    }
                    objExpenBO.PROPOSALON = Proposalondt.ToString();
                }
                //Int64 Chequeno;
                //if (Int64.TryParse(txtChequeNo.Text.Trim().ToString(), out Chequeno))
                //{
                //    objExpenBO.CHEQUENO = txtChequeNo.Text.Trim().ToString();
                //}
                if (ddlChequeType.SelectedItem.Text.ToString().Equals("Cheque"))
                {
                    objExpenBO.CHEQUENO = txtChequeNo.Text.Trim().ToString();
                    objExpenBO.CHEQUETYPE = ddlChequeType.SelectedItem.Text.ToString().Trim();
                }
                else if (ddlChequeType.SelectedItem.Text.ToString().Equals("NEFT"))
                {
                    objExpenBO.CHEQUENO = txtNeft.Text.Trim().ToString();
                    objExpenBO.CHEQUETYPE = ddlChequeType.SelectedItem.Text.ToString().Trim();
                } 
                //objExpenBO.AMOUNT = Convert.ToDouble(txtAmount.Text.Trim());
                double amtExpenses;
                if (Double.TryParse(txtAmount.Text.Trim().ToString(), out amtExpenses))
                {
                    objExpenBO.AMOUNT = amtExpenses;
                }
                if (ddlCategory.SelectedItem.Text.ToString().Equals("Others"))
                {
                    objExpenBO.ISSUED = ddlIssuedType.Text.ToString().Trim();
                }
                else
                {
                    objExpenBO.ISSUED = txtIssued.Text.Trim();
                }
                objExpenBO.ITEM = txtItem.Text.Trim();
                if (!(ddlStatus.SelectedIndex ==0))
                {
                    objExpenBO.STATUS = ddlStatus.SelectedItem.Text.ToString();
                }
                double Ftransfer;
                if (Double.TryParse(txtFundsTransfer.Text.Trim().ToString(), out Ftransfer))
                {
                    objExpenBO.FUNDSTRANSFER = Ftransfer;
                }
                if (txtFTDate.Value.Length > 5)
                {
                    DateTime FTdate;
                    string dformat = "dd/MM/yyyy";
                    string ddDate = txtFTDate.Value.Trim();
                    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out FTdate))
                    {
                    }
                    objExpenBO.FTDATE = FTdate.ToString();
                }
                objExpenBO.PURPOSE = txtPurpose.Text.Trim();
                double Atransfer;
                if (Double.TryParse(txtAmountTransfer.Text.Trim().ToString(), out Atransfer))
                {
                    objExpenBO.AMOUNTTRANSFER = Atransfer;
                }
                if (txtATDate.Value.Length > 5)
                {
                    DateTime ATdate;
                    string dformat = "dd/MM/yyyy";
                    string ddDate = txtATDate.Value.Trim();
                    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out ATdate))
                    {
                    }
                    objExpenBO.ATDATE = ATdate.ToString();
                }
                if (txtDeniedDate.Value.Length > 5)
                {
                    DateTime deniedDt;
                    string dformat = "dd/MM/yyyy";
                    string ddDate = txtDeniedDate.Value.Trim();
                    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out deniedDt))
                    {
                    }
                    objExpenBO.DENIEDDATE = deniedDt.ToString();
                }
                objExpenBO.REMARKS = txtRemarks.Text.Trim();

                if (ddlHospital.Items.Count > 0 && ddlDepartment.Items.Count > 0)
                {
                    objExpenBO.FUNDTRANSFERDISTRICT = DDLtpaZone.SelectedItem.Text.ToString().Trim();
                    objExpenBO.FUNDTRANSFERHOSPCODE = ddlHospital.SelectedValue.Trim();
                    objExpenBO.FUNDTRANSFERDEPARTMENT = ddlDepartment.SelectedItem.Text.ToString().Trim();
                }


                string refno = objExpenBAL.Expenditure_Insert(objExpenBO);
                refno = !(string.IsNullOrEmpty(refno)) ? refno.ToString() : objExpenBO.REFNO;
                string[] ArrFileNames = new string[1];
                if (!String.IsNullOrEmpty(refno)) //Condition added by Nithya on 6/5/2014 - incomplete REFNO
                {

                    FileUpload[] FileUploadDoc = new FileUpload[1] { ftpUploadFiles1 };
                    ArrFileNames = UploadDocuement(FileUploadDoc, refno);
                    if (Convert.ToString(ArrFileNames[0]) != null)
                    {
                        objExpenBO.UPLOADFILE = Convert.ToString(ArrFileNames[0]);
                    }
                    else if (LBFile1.Text.Length > 0)
                    {
                        objExpenBO.UPLOADFILE = LBFile1.Text.Trim();
                    }
                    else
                    {
                        objExpenBO.UPLOADFILE = "";
                    }
                    objExpenBAL.SaveExpenditureFiles(objExpenBO.UPLOADFILE, refno);
                }
                if (btnSave.Text.Trim().Equals("Save"))
                {
                    Session["msg"] = "Expenses Added Sucessfully.";
                }
                else
                {
                    Session["msg"] = "Expenses Updated Sucessfully.";
                }
                Response.Redirect("~/Expenditure/ExpensesInbox.aspx");

            }
            else
            {
                Session["msg"] = "POLICY YEAR NUMBER PREFIX should be less than or equal to 10 characters. ";
            }
        }
    }

    private string[] UploadDocuement(FileUpload[] FileUploadDoc, string reffno)
    {
        string ext = string.Empty;
        string[] ArrFileNames = new string[1];
        string strFilename = string.Empty;
        int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
        for (int i = 0; i < FileUploadDoc.Length; i++)
        {
            if (FileUploadDoc[i].HasFile)
            {
                string SaveLocation = fBAL.getUploadPath("EXPENDITURE"); //added by Karthick on 15-12-2014 - file upload download
                strFilename = "";
                ext = System.IO.Path.GetExtension(FileUploadDoc[i].PostedFile.FileName);
                strFilename = System.IO.Path.GetFileName(FileUploadDoc[i].PostedFile.FileName);
                strFilename = objUnZipFile.ReplaceSpecialCharacters(strFilename);
                
                //strFilename = reffno + "_" + hid + "_" + strFilename;
                strFilename = reffno + "_1_" + strFilename;
                if (strFilename.Length > 200)
                {
                    strFilename = strFilename.Substring(0, 196);
                    strFilename = strFilename + "...";
                }
                if ((FileUploadDoc[i].PostedFile.ContentLength > 0) && (FileUploadDoc[i].PostedFile.ContentLength < UploadFileMaxSize))
                {
                    SaveLocation = SaveLocation + strFilename;
                    FileUploadDoc[i].PostedFile.SaveAs(SaveLocation);
                    ArrFileNames[i] = strFilename;
                    strFilename = "";
                }
                else
                {
                    ArrFileNames[i] = "";
                }
            }
        }
        return ArrFileNames;
    }
    protected bool finalvalidation()
    {
        FileUpload[] upfileControls = { ftpUploadFiles1  };
        string chkname = "";
        string refno = string.Empty;
        if (Request.QueryString["refno"] != null)
        {
            refno = Request.QueryString["refno"].ToString().Trim();
        }
        
        for (int i = 0; i < 1; i++)
        {
            if (upfileControls[i].PostedFile != null)
            {
                chkname = System.IO.Path.GetFileName(upfileControls[i].PostedFile.FileName);
                if (chkname != "")
                {
                    //added by Karthick on 25-06-2015 - file upload validation same file name
                    //for (int k = 0; k < 1; k++)
                    //{
                    //    if (i != k && upfileControls[k].PostedFile != null)
                    //    {
                    //        if (upfileControls[i].PostedFile.FileName.ToLower().Equals(upfileControls[k].PostedFile.FileName.ToLower()))
                    //        {
                    //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[k].PostedFile.FileName + " contains dupliacte....');", true);
                    //            return false;
                    //        }
                    //    }
                    //}
                    if (upfileControls[i].PostedFile.FileName.Length > upload_filelength)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload....');", true);
                        return false;
                    }
                    // preauth draft
                    //int hid = 1;
                    //if (ViewState["CC_HISTORYID"] != null)
                    //{
                    //    hid = Convert.ToInt32(ViewState["CC_HISTORYID"]) + 1;
                    //}
                    //if (Request.QueryString["reqtype"] == null && (LBFile1.Text.ToLower().Equals(refno.ToLower() + "_" + hid + "_" + upfileControls[i].PostedFile.FileName.ToLower()) || LBFile2.Text.ToLower().Equals(refno.ToLower() + "_" + hid + "_" + upfileControls[i].PostedFile.FileName.ToLower()) || LBFile3.Text.ToLower().Equals(refno.ToLower() + "_" + hid + "_" + upfileControls[i].PostedFile.FileName.ToLower())))
                    //{
                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName already uploaded....');", true);
                    //    return false;
                    //}
                    if ((upfileControls[i].PostedFile.ContentLength > 0) && (upfileControls[i].PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        //string fileExt = System.IO.Path.GetExtension(upfileControls[i].PostedFile.FileName);
                        if (objUnZipFile.CheckFileExtension(upfileControls[i]) == false)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpg and jpeg File Format is Allowed. Please check file " + upfileControls[i].PostedFile.FileName + ".!!!');", true);
                            return false;
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB !!!');", true);
                        return false;
                    }
                }
            }

        }
        //END


        HtmlInputText[] validatedate = new HtmlInputText[6] { txtChequeDate, txtBankDate, txtProposalon, txtFTDate, txtATDate, txtDeniedDate };
        for (int i = 0; i < 6; i++)
        {
            if (validatedate[i].Value.Trim().Length > 0)
            {
                DateTime selectedDate;
                string dformat = "dd/MM/yyyy";
                string ddDate = validatedate[i].Value.Trim();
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
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Date should be Less than or equal to current date.');", true);
                    return false;
                }

                DateTime freezDate;
                string fDate = "11/01/2012";
                if (DateTime.TryParseExact(fDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out freezDate))
                {
                }

                if (selectedDate < freezDate)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Date should be Greater than or equal to 11/01/2012.');", true);
                    return false;
                }



            }
        }

        if (ddlCategory.SelectedIndex == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Expense Category.');", true);
            return false;
        }
        else if (ddlCategory.SelectedItem.Text.ToString().Equals("Incentive") || ddlCategory.SelectedItem.Text.ToString().Equals("Others"))
        {
            return commoncheck1();
        }
        else if (DdlProvider.SelectedIndex == 0 && ViewState["TPAPAYER"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the TPA/Payer.');", true);
            return false;
        }
        else if (ddlCategory.SelectedItem.Text.ToString().Equals("Consumables"))
        {
            if (ddlSubCategory.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Sub Category.');", true);
                return false;
            }
            else if (ddlSubCategory.SelectedItem.Text.ToString().Equals("Proposals-TNMSC"))
            {
                return commoncheck2();
            }
            else
            {
                return commoncheck1();
            }

        }
        else if (ddlCategory.SelectedItem.Text.ToString().Equals("Infrastructure"))
        {
            if (ddlSubCategory.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Sub Category.');", true);
                return false;
            }
            else if (ddlSubCategory.SelectedItem.Text.ToString().Equals("Proposals-PWD") || ddlSubCategory.SelectedItem.Text.ToString().Equals("Proposals-TNMSC"))
            {
                return commoncheck2();
            }
            else if (ddlSubCategory.SelectedItem.Text.ToString().Equals("Beds"))
            {
                //BedsPrev.Visible = true;
                //BedsCount.Visible = true;
                //BedsAfter.Visible = true;
                Int64 BedsPrev, BedsCount, BedsAfter;
                if (!Int64.TryParse(txtBedsPrev.Text.Trim().ToString(), out BedsPrev) && txtBedsPrev.Text.Trim().Length > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Numeric Value in Number of beds till previous entry.');", true);
                    return false;
                }
                if (!Int64.TryParse(txtBedsCount.Text.Trim().ToString(), out BedsCount) && txtBedsCount.Text.Trim().Length > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Numeric Value in Number of Bed.');", true);
                    return false;
                }
                if (!Int64.TryParse(txtBedsAfter.Text.Trim().ToString(), out BedsAfter) && txtBedsAfter.Text.Trim().Length > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Numeric Value in Number of beds after current entry.');", true);
                    return false;
                }
                return commoncheck1();
            }
            else
            {
                return commoncheck1();
            }
        }
        else if (ddlCategory.SelectedItem.Text.ToString().Equals("Funds Transfer"))
        {
            if (DDLtpaZone.SelectedItem.Text.ToString().Equals("All") || DDLtpaZone.SelectedItem.Text.ToString().Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Trnansfer District.');", true);
                return false;
            }
            if (ddlHospital.Items.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Affilate the Hospital to Transer Fund.');", true);
                return false;
            }
            else
            {
                if (ddlHospital.SelectedItem.Text.ToString().Equals("All") || ddlHospital.SelectedItem.Text.ToString().Length == 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Hospital to Transer Fund.');", true);
                    return false;
                }
            }
            if (ddlDepartment.Items.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Affilate the Department to Transer Fund.');", true);
                return false;

            }
            else
            {
                if (ddlDepartment.SelectedItem.Text.ToString().Equals("All") || ddlDepartment.SelectedItem.Text.ToString().Length == 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Department to Transer Fund.');", true);
                    return false;
                }
            }
            return commoncheck1();
        }
        else if (ddlCategory.SelectedItem.Text.ToString().Equals("Bank Interests") && ddlSubCategory.SelectedItem.Text.ToString().Equals("Interest Sent to TNHSP"))
        {
            return commoncheck1();
        }
        else
        {
            Double amount;
            if (txtBankDate.Value.Trim().Length < 5)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Date.');", true);
                return false;
            }
            else if (txtAmount.Text.Trim().Length < 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Amount.');", true);
                return false;
            }
            else if (!Double.TryParse(txtAmount.Text.Trim().ToString(), out amount) && txtAmount.Text.Trim().Length > 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Numeric Value in Amount.');", true);
                return false;
            }
            else if (Convert.ToDouble(txtAmount.Text.Trim()) < 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Amount.');", true);
                return false;
            }

            return true;
        }

       
    }
    protected bool commoncheck1()
    {
        Double amount,cheque;
        Int64 neft;      
        if (txtChequeDate.Value.Trim().Length < 5)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Cheque Date.');", true);
            return false;
        }
        if (ddlChequeType.SelectedItem.Text.ToString().Equals("Select"))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Cheque / Neft Type.');", true);
            return false;
        }
        else if (ddlChequeType.SelectedItem.Text.ToString().Equals("Cheque"))
        {
            if (txtChequeNo.Text.Trim().Length != 6)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the 6 Digit Cheque No.');", true);
                return false;
            }
            else if (!Double.TryParse(txtChequeNo.Text.Trim().ToString(), out cheque) && txtChequeNo.Text.Trim().Length > 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Numeric Value in Cheque No.');", true);
                return false;
            }
            else if (Convert.ToInt64(txtChequeNo.Text.Trim()) == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Valid Cheque No.');", true);
                return false;
            }
        }
        else if (ddlChequeType.SelectedItem.Text.ToString().Equals("NEFT"))
        {
            if (txtNeft.Text.Trim().Length <= 10)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the More than 10 Digit Neft No.');", true);
                return false;
            }
            else if (Int64.TryParse(txtNeft.Text.Trim().ToString(), out neft) && txtNeft.Text.Trim().Length > 1)
            {
                if (Convert.ToInt64(txtNeft.Text.Trim()) == 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Valid Neft No.');", true);
                    return false;
                }
            }
        }        
        if (txtAmount.Text.Trim().Length < 1)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Amount.');", true);
            return false;
        }
        else if (!Double.TryParse(txtAmount.Text.Trim().ToString(), out amount) && txtAmount.Text.Trim().Length > 1)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Numeric Value in Amount.');", true);
            return false;
        }
        else if (Convert.ToDouble(txtAmount.Text.Trim()) < 1)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Amount.');", true);
            return false;
        }
        else if ((txtIssued.Text.Trim().Length < 3 && !ddlCategory.SelectedItem.Text.ToString().Equals("Others")) || (ddlIssuedType.Text.Length == 0 && ddlCategory.SelectedItem.Text.ToString().Equals("Others")))
        {
            if (ddlIssuedType.Text.Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Issued to Whom.');", true);                
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Issued to Whom.');", true);
            }

            return false;
        }
        else if (ftpUploadFiles1.PostedFile.FileName == "" && LBFile1.Text.Trim().Length ==0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Upload File(s).');", true);
            return false;
        }
        return true;
    }

    protected bool commoncheck2()
    {
        Double amount, cheque, ftransfer,atransfer;
        if (txtProposalon.Value.Trim().Length < 5)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Proposal Submitted on.');", true);
            return false;
        }
        if (ddlChequeType.SelectedItem.Text.ToString().Equals("Select"))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Cheque / Neft Type.');", true);
            return false;
        }
        else if (ddlChequeType.SelectedItem.Text.ToString().Equals("Cheque"))
        {
            if (txtChequeNo.Text.Trim().Length != 6)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the 6 Digit Cheque No.');", true);
                return false;
            }
            else if (!Double.TryParse(txtChequeNo.Text.Trim().ToString(), out cheque) && txtChequeNo.Text.Trim().Length > 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Numeric Value in Cheque No.');", true);
                return false;
            }
            else if (Convert.ToInt64(txtChequeNo.Text.Trim()) == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Valid Cheque No.');", true);
                return false;
            }
        }
        else if (ddlChequeType.SelectedItem.Text.ToString().Equals("NEFT"))
        {
            if (txtNeft.Text.Trim().Length <= 10)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the More than 10 Digit Neft No.');", true);
                return false;
            }
        }       
        if (txtAmount.Text.Trim().Length < 1)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Amount.');", true);
            return false;
        }
        else if (!Double.TryParse(txtAmount.Text.Trim().ToString(), out amount) && txtAmount.Text.Trim().Length > 1)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Numeric Value in Amount.');", true);
            return false;
        }
        else if (Convert.ToDouble(txtAmount.Text.Trim()) < 1)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Amount.');", true);
            return false;
        }
        else if (ddlStatus.SelectedIndex == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Status.');", true);
            return false;
        }
        if (ddlStatus.SelectedItem.Text.ToString().Equals("Approved"))
        {
            if (ddlStatus.SelectedItem.Text.ToString().Equals("Approved") && txtFundsTransfer.Text.Trim().Length < 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Funds Transfer Amount.');", true);
                return false;
            }
            else if (!Double.TryParse(txtFundsTransfer.Text.Trim().ToString(), out ftransfer) && txtFundsTransfer.Text.Trim().Length > 1 && ddlStatus.SelectedItem.Text.ToString().Equals("Approved"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Numeric Value in Funds Transfer Amount.');", true);
                return false;
            }
            else if (Convert.ToDouble(txtFundsTransfer.Text.Trim()) < 1 && ddlStatus.SelectedItem.Text.ToString().Equals("Approved"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Funds Transfer Amount.');", true);
                return false;
            }
            else if (ddlStatus.SelectedItem.Text.ToString().Equals("Approved") && !Double.TryParse(txtAmountTransfer.Text.Trim().ToString(), out atransfer) && txtAmountTransfer.Text.Trim().Length > 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Numeric Value in  Amount Transfer Back.');", true);
                return false;
            }
            else if (ddlStatus.SelectedItem.Text.ToString().Equals("Approved") && txtFTDate.Value.Trim().Length < 5)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Funds Transfer Date.');", true);
                return false;
            }
            else if (Convert.ToDouble(txtAmount.Text.Trim()) < Convert.ToDouble(txtFundsTransfer.Text.Trim()) && ddlStatus.SelectedItem.Text.ToString().Equals("Approved"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Claim amount should be greater than Funds Transferred Amount.');", true);
                return false;
            }
            else if (txtAmountTransfer.Text.Trim().Length > 1)
            {
                if (Convert.ToDouble(txtFundsTransfer.Text.Trim()) < Convert.ToDouble(txtAmountTransfer.Text.Trim()) && ddlStatus.SelectedItem.Text.ToString().Equals("Approved"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Funds Transferred should be greater than Funds Tranferred Back.');", true);
                    return false;
                }
            }
        }
        if (ftpUploadFiles1.PostedFile.FileName == "" && LBFile1.Text.Trim().Length ==0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Upload File(s).');", true);
            return false;
        }
        
        return true;
    }


   
    protected void txtBedsCount_TextChanged(object sender, EventArgs e)
    {
        Int64 BedsCount;
        if (!Int64.TryParse(txtBedsCount.Text.Trim().ToString(), out BedsCount) && txtBedsCount.Text.Trim().Length > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter the Numeric Value in Number of Bed.');", true);
            return;
        }
        if (txtBedsPrev.Text.Length > 0)
        {
            Int64 noofbeds = Convert.ToInt64(txtBedsPrev.Text.Trim()) + Convert.ToInt64(txtBedsCount.Text.Trim());
            txtBedsAfter.Text = noofbeds.ToString();
        }
        else
        {
            Int64 noofbeds = Convert.ToInt64(ViewState["BEDPREVIOUSENTRTY"].ToString().Trim()) + Convert.ToInt64(txtBedsCount.Text.Trim());
            txtBedsAfter.Text = noofbeds.ToString();
            txtBedsPrev.Text = ViewState["BEDPREVIOUSENTRTY"].ToString().Trim();
        }
        
    }
    protected void LBFile1_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LBFile1.Text.Trim();
            Download_Click(filename);
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //LblMsg.Text = Err_Text;
            //appErr.Err_Log_Write("LBFile1_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //LblMsg.Text = Err_Text;
            //appErr.Err_Log_Write("LBFile1_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    protected void Download_Click(string filename)
    {
        byte[] returnFile = fBAL.downloadFiles("EXPENDITURE", filename);   //added by Karthick on 15-12-2014 - file upload download
		if (returnFile != null)
        {
            string result = System.Text.Encoding.ASCII.GetString(returnFile);
            if (result.Equals("FileServerDown"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
            }
            else
            {
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + filename);
                Response.AddHeader("Content-Length", returnFile.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.BinaryWrite(returnFile);
                Response.End();
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server!!');", true);
        }
    }
    protected void DdlProvider_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DdlProvider.SelectedIndex == 0 )
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the TPA/Payer.');", true);
            SubCategory.Visible = false;
            //SubCategory1.Visible = false;
            BedsPrev.Visible = false;
            txtBedsPrev.Text = "";
            BedsCount.Visible = false;
            txtBedsCount.Text = "";
            BedsAfter.Visible = false;
            txtBedsAfter.Text = "";
            ChequeDate.Visible = false;
            txtChequeDate.Value = "";
            Proposedon.Visible = false;
            txtProposalon.Value = "";
            //ChequeNo.Visible = false;
            Paymentmode.Visible = false;
            //ddlChequeType.SelectedIndex = 0;
            txtChequeNo.Text = "";
            txtNeft.Text = "";
            Amount.Visible = false;
            txtAmount.Text = "";
            Issued.Visible = false;
            txtIssued.Text = "";
            Item.Visible = false;
            txtItem.Text = "";
            Status.Visible = false;
            FundsTransfer.Visible = false;
            txtFundsTransfer.Text = "";
            FTDate.Visible = false;
            txtFTDate.Value = "";
            Purpose.Visible = false;
            txtPurpose.Text = "";
            AmountTransfer.Visible = false;
            txtAmountTransfer.Text = "";
            ATDate.Visible = false;
            txtATDate.Value = "";
            DeniedDate.Visible = false;
            txtDeniedDate.Value = "";
            Remarks.Visible = false;
            txtRemarks.Text = "";
            BankDate.Visible = false;
            Upload.Visible = false;
            txtBankDate.Value = "";
            btnSave.Enabled = false;
            ddlCategory.SelectedIndex = 0;
        }
        //else
        //{
        //    ddlCategoryCommon();
        //    ddlSubCategory.SelectedIndex = 0;
        //    ddlSubCategory1.SelectedIndex = 0;
        //    ddlStatus.SelectedIndex = 0;
        //}
    }
    protected void ddlChequeType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlChequeType.SelectedItem.Text.ToString().Equals("Cheque"))
        {
            txtChequeNo.Visible = true;
            txtNeft.Visible = false;
            txtChequeNo.Text = string.Empty;
            txtNeft.Text = string.Empty;
            ChequeNo.Visible = true;
            lblChequeDate.Text = "Select Cheque Issue Date";
            lblChequeNo.Text = "Cheque No";
        }
        else if (ddlChequeType.SelectedItem.Text.ToString().Equals("NEFT"))
        {
            txtChequeNo.Visible = false;
            txtNeft.Visible = true;
            txtChequeNo.Text = string.Empty;
            txtNeft.Text = string.Empty;
            ChequeNo.Visible = true;
            lblChequeDate.Text = "Select NEFT Issue Date";
            lblChequeNo.Text = "NEFT Transaction No";
        }
        else
        {
            txtChequeNo.Visible = false;
            txtNeft.Visible = false;
            txtChequeNo.Text = string.Empty;
            txtNeft.Text = string.Empty;
            ChequeNo.Visible = false;
            lblChequeDate.Text = "Select Cheque / NEFT Issue Date";
            lblChequeNo.Text = "Cheque No / NEFT Transaction No";
        }
    }

     

    protected void BankInterestTypeCommon()
    {
        if (ddlSubCategory.SelectedIndex == 0)
        {
            Paymentmode.Visible = false;
            BankDate.Visible = false;
            ChequeDate.Visible = false;
            ChequeNo.Visible = false;
            Amount.Visible = false;
            Purpose.Visible = false;
            Upload.Visible = false;
            btnSave.Enabled = false;
            Issued.Visible = false;
            txtIssued.Text = "";
            lblUploads.Visible = false;
        }
        else if (ddlSubCategory.SelectedItem.Text.ToString().Equals("Interest Sent to TNHSP"))
        {
            Paymentmode.Visible = true;
            ChequeDate.Visible = true;
            BankDate.Visible = false;
            Amount.Visible = true;
            Purpose.Visible = true;
            Upload.Visible = true;
            btnSave.Enabled = true;
            Issued.Visible = true;
            txtIssued.Text = "TNHSP";
            txtIssued.Enabled = false;
            lblUploads.Visible = true;
        }
        else
        {
            Paymentmode.Visible = false;
            ChequeNo.Visible = false;
            ChequeDate.Visible = false;
            BankDate.Visible = true;
            Amount.Visible = true;
            Purpose.Visible = true;
            Upload.Visible = true;
            Issued.Visible = false;
            txtIssued.Text = "";
            btnSave.Enabled = true;
            lblUploads.Visible = false;

        }
    }
    protected void CategoryOthers()
    {
        if (ddlSubCategory.SelectedIndex == 0)
        {
            Paymentmode.Visible = false;
            BankDate.Visible = false;
            ChequeDate.Visible = false;
            ChequeNo.Visible = false;
            Amount.Visible = false;
            Purpose.Visible = false;
            Upload.Visible = false;
            btnSave.Enabled = false;
            Issued.Visible = false;
            txtIssued.Text = "";
            lblUploads.Visible = false;
        }
        else 
        {
            Paymentmode.Visible = true;
            ChequeDate.Visible = true;
            BankDate.Visible = false;
            Amount.Visible = true;
            Purpose.Visible = true;
            Upload.Visible = true;
            btnSave.Enabled = true;
            Issued.Visible = true;
            //txtIssued.Text = "TNHSP";
            //txtIssued.Enabled = false;
            lblUploads.Visible = true;
        }
    }
    private void getHospDepartment()
    {
        DataTable dt = null;
        DataTable getAffDepartDT = null;
        //NewEntityBAL objNewEntityBAL = new NewEntityBAL();
        try
        {

            string entitycode = "HSPRINT";
            string entityType = Session["entitytype"].ToString();
            string service = txtService.Text.Trim();

            //string keyEntityCodeCahe = entitycode + "_DepartAFF";

            //if (Cache[keyEntityCodeCahe] == null)
            //{
            getAffDepartDT = objExpenBAL.GetAffDepartment(entitycode,DDLtpaZone.SelectedItem.Text.Trim(), service, "All", ddlHospital.SelectedValue.ToString());
            //    Cache.Insert(keyEntityCodeCahe, getAffDepartDT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            //}
            //getAffDepartDT = (DataTable)Cache[keyEntityCodeCahe];
           
            //if (txtService.Text.Trim().ToUpper().Equals("DME"))
            //{
            //    for (int i = 0; i < getAffDepartDT.Columns.Count; i++)
            //    {
            //        if (getAffDepartDT.Rows[0]["MASTER_TYPE_DATA"].ToString().Equals(txtDepartment.Text.Trim()))
            //        {
            //            getAffDepartDT.Rows[i].Delete();
            //            getAffDepartDT.AcceptChanges();
            //        }
            //    }
            //}
            ddlDepartment.Items.Clear();
            ddlDepartment.DataSource = getAffDepartDT;
            //ddlDepartment.DataTextField = Convert.ToString(getAffDepartDT.Columns[0]);
            //ddlDepartment.DataValueField = Convert.ToString(getAffDepartDT.Columns[0]);
            //getAffDepartDT.DefaultView.Sort = Convert.ToString(getAffDepartDT.Columns[0].ColumnName);

            //ddlPriority.DataSource = dt;
            ddlDepartment.DataTextField = Convert.ToString(getAffDepartDT.Columns["MASTER_TYPE_DATA"]);
            ddlDepartment.DataValueField = Convert.ToString(getAffDepartDT.Columns["MASTER_TYPE_DATA"]);
            ddlDepartment.DataBind();

            //if (getAffDepartDT.Rows.Count <= 1)
            //{
            //    ddlDepartment.ClearSelection();
            //    ddlDepartment.Enabled = false;
            //}
            //else
            //{
            //    ddlDepartment.ClearSelection();
            //    ddlDepartment.Items.Insert(0, "All");
            //    ddlDepartment.Enabled = true;
            //}

            if (getAffDepartDT.Rows.Count > 1)
            {
                ddlDepartment.ClearSelection();
                ddlDepartment.Items.Insert(0, "All");
                ddlDepartment.Enabled = true;
            }
            else
            {
                ddlDepartment.ClearSelection();
                ddlDepartment.Enabled = false;
            }
            //if (getAffDepartDT.Rows.Count == 0)
            //{
            //    ImageButton3.Enabled = false;
            //    Expandmis.Enabled = false;
            //    //ddlService.Enabled = false;
            //    message.Text = "There is no data available.";
            //}

        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (getAffDepartDT != null)
                getAffDepartDT.Dispose();


        }
    }

    private void FillAllHosp()
    {
        NewEntityBAL objNewEntityBAL = new NewEntityBAL();
        DataTable tempDt = null;
        try
        {
            if (Application["AllHospitalWithDean"] == null)
            {
                Application["AllHospitalWithDean"] = objNewEntityBAL.GetAllHospitalWithDean();
            }
            tempDt = (DataTable)Application["AllHospitalWithDean"];

            DataView dvhospital = new DataView(tempDt);
             
            
            if (txtService.Text.Trim().ToUpper().Equals("DME"))
            {
                dvhospital.RowFilter = "LOC = '" + DDLtpaZone.SelectedItem.Text.Trim() + "' and ENTITYCODE not in( '" + Session["entitycode"].ToString() + "' )  and ownertype='Government' and servicetype='" + txtService.Text.Trim() + "' and Groupid = '" + Session["hospGroupid"].ToString() + "' ";
            }
            else
            {
                dvhospital.RowFilter = "LOC = '" + DDLtpaZone.SelectedItem.Text.Trim() + "' and ENTITYCODE not in( '" + Session["entitycode"].ToString() + "' )  and ownertype='Government' and servicetype='" + txtService.Text.Trim() + "' ";
            }
            tempDt = dvhospital.ToTable();
            ddlHospital.DataSource = dvhospital.ToTable();
            ddlHospital.DataTextField = Convert.ToString(tempDt.Columns[1]);
            ddlHospital.DataValueField = Convert.ToString(tempDt.Columns[0]);
            tempDt.DefaultView.Sort = Convert.ToString(tempDt.Columns[1].ColumnName);
            ddlHospital.DataBind();
            //if (tempDt.Rows.Count > 1)
            //{
                ddlHospital.Items.Insert(0, "All");
            //}
            
            //if (txtService.Text.Trim().ToUpper().Equals("DME"))
            //{
            //    ddlHospital.SelectedValue = Session["entitycode"].ToString();
            //    ddlHospital.Enabled = false;
            //}
        }
        finally
        {
            if (tempDt != null)
                tempDt.Dispose();
        }
    }
   
    protected void ddlHospital_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlDepartment.DataSource = null;
        ddlDepartment.Items.Clear();
        getHospDepartment();
    }

    protected void DDLtpaZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillAllHosp();
    }

    public void FillZone(string userid)
    {
        DataTable zonedt = null;
        try
        {
            //zonedt = (DataTable)Application["TPAZONE"];
            //DDLtpaZone.DataSource = zonedt;
            //DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
            //zonedt.DefaultView.Sort = Convert.ToString(zonedt.Columns[0].ColumnName);
            //DDLtpaZone.DataBind();
            //DDLtpaZone.Items.Insert(0, "All");

            DDLtpaZone.Items.Clear();
            string entitycode = Convert.ToString(Session["entitycode"]);
            //string keyEntityCodeCahe = entitycode + "_ExpenZoneAFF"; 
            //DataTable getAffHospDT = null;
            //if (Cache[keyEntityCodeCahe] == null)
            //{
            zonedt = objExpenBAL.GetHospitalZone(userid);
            //Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            //}
            //getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
            DDLtpaZone.DataSource = zonedt;
            DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
            DDLtpaZone.DataValueField = Convert.ToString(zonedt.Columns[0]);
            zonedt.DefaultView.Sort = Convert.ToString(zonedt.Columns[0].ColumnName);
            DDLtpaZone.DataBind();
            if (zonedt.Rows.Count > 1)
            {
                DDLtpaZone.Items.Insert(0, "All");
            }
            //if (zonedt.Rows.Count == 0)
            //{
            //    return "Error";
            //}

            //if (zonedt.Rows.Count > 1)
            //{
            //    DDLtpaZone.ClearSelection();
            //    DDLtpaZone.Items.Insert(0, "All");
            //    DDLtpaZone.Enabled = true;
            //}
            //else
            //{
            //    DDLtpaZone.ClearSelection();
            //    DDLtpaZone.Enabled = false;
            //}


            if (DDLtpaZone.Items.FindByText(txtDistrict.Text.Trim().ToUpper()) != null)
            {
                DDLtpaZone.Items.FindByText(txtDistrict.Text.Trim().ToUpper()).Selected = true;
                DDLtpaZone.Enabled = false;
            }
        }
        finally
        {

            //if (zonedt != null)
            //    zonedt.Dispose();
        }
        
    }

    
}