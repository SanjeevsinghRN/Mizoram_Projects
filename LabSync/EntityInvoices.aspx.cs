using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.IO;
using System.Drawing;
using ICSharpCode.SharpZipLib;
using ICSharpCode.SharpZipLib.Zip;

public partial class LabSync_EntityInvoices : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    EntityInvoicesBAL objEntityInvoicesBAL = null;
    ManageInvoiceBAL objManageInvoiceBAL = null;
    HelperBAL objHelperBAL = null;
    PowerUserBAL objPowerUserBAL = null;
    EntityInvoicePaymentBO objEntityInvoicePaymentBO = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decjobrole = null;
    string decentitycode = null;
    string decentitytype = null;
    //string decEntitytype = null;
    string decentityname = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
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
            try
            {
                if (Request.QueryString["jobrole"] != null)
                {
                    decjobrole = QueryStringModule.DecryptParam("jobrole", Request.QueryString["jobrole"]);
                }
                if (Request.QueryString["entitycode"] != null)
                {
                    decentitycode = QueryStringModule.DecryptParam("entitycode", Request.QueryString["entitycode"]);
                }
                if (Request.QueryString["entitytype"] != null)
                {
                    decentitytype = QueryStringModule.DecryptParam("entitytype", Request.QueryString["entitytype"]);
                }
                //if (Request.QueryString["Entitytype"] != null)
                //{
                //    decEntitytype = QueryStringModule.DecryptParam("Entitytype", Request.QueryString["Entitytype"]);
                //}
                if (Request.QueryString["entityname"] != null)
                {
                    decentityname = QueryStringModule.DecryptParam("entityname", Request.QueryString["entityname"]);
                }
                if (!IsPostBack)
                {
                    TxtMICR.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtCheque.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtPremAmt.Attributes.Add("OnKeyPress", "javascript:return AmountValidate(event);");

                    TxtInvoice.Attributes.Add("OnKeyPress", "javascript:return AmountValidate(event);");
                    TablePayment.Visible = false;
                    string userRole = Session["userrole"].ToString().Trim();
                    objHelperBAL = new HelperBAL();
                    objPowerUserBAL = new PowerUserBAL();
                    objManageInvoiceBAL = new ManageInvoiceBAL();
                    if (userRole.Contains("Admin"))
                    {
                        DivDate.Visible = false;
                        TablePayment.Visible = false;
                        GVInvPayment.Columns[13].Visible = false;

                        TabPlatform.Visible = false;
                        GVPlatformModel.Columns[6].Visible = false;
                        GVPlatformModel.Columns[7].Visible = false;
                        GVPlatformModel.Columns[8].Visible = false;
                        BtnUpdateInvData.Visible = false;
                        BtnCancelrenewal.Visible = false;

                        if (userRole.Contains("Lab"))
                        {
                        }
                        else if (userRole.Contains("Vendor"))
                        {
                        }
                        else
                        {

                        }
                    }
                    else if (userRole.Contains("Power User") || userRole.Contains("Super"))
                    {
                        if (userRole.Contains("LabSync"))
                        {
                            ddlplatform1.Items.AddRange(objPowerUserBAL.PlatformLabSync());
                        }
                        else
                        {
                            ddlplatform1.Items.AddRange(objPowerUserBAL.PlatformPayer());
                        }
                    }
                    else
                    {
                        if (decjobrole != null)
                        {
                            string jobrole = Convert.ToString(decjobrole);
                            if ((jobrole.Length > 2) && (jobrole.Length <= 50))
                            {
                                if (objHelperBAL.CheckBlackList(jobrole))
                                {
                                    Response.Redirect(logoutUrl);
                                }
                                else
                                {
                                    string entitycode = Convert.ToString(Session["entitycode"]);
                                    string cachekey = entitycode + "_HRMJobAsHR";
                                    if (Cache[cachekey] == null)
                                    {
                                        objManageInvoiceBAL.GetHRMJobRoleAsHR(entitycode);
                                    }
                                    if (Cache[cachekey] != null)
                                    {
                                        string jobroleAsHr = Convert.ToString(Cache[cachekey]);
                                        if (jobroleAsHr.Contains(jobrole))
                                        {
                                            //ViewState["jobRoleAsHR"] = true;                                        
                                            ddlplatform1.Items.AddRange(objPowerUserBAL.PlatformPayer());
                                        }
                                    }
                                }
                            }
                            else
                            {
                                Response.Redirect(logoutUrl);
                            }
                        }
                        else
                        {
                            Response.Redirect(logoutUrl);
                        }
                    }
                    DdlTax.Items.AddRange(objPowerUserBAL.GetTaxType());
                    DdlTax2.Items.AddRange(objPowerUserBAL.GetTaxType());
                    DdlTax3.Items.AddRange(objPowerUserBAL.GetTaxType());
                    DdlPayment.Items.AddRange(objHelperBAL.GetPaymentMethod());
                    ddlbusiness1.Items.AddRange(objPowerUserBAL.GetBusinessModel());
                    FillInvoiceData();
                    FillInvoicePaymentData();
                }
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team." + ex.ToString();
            }
            catch (Exception ex)
            {
                Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
            }
            finally
            {
                if (objHelperBAL != null) { objHelperBAL = null; }
                if (objPowerUserBAL != null) { objPowerUserBAL = null; }
                if (objManageInvoiceBAL != null) { objManageInvoiceBAL = null; }
            }
        }
    }

    protected void BtnCancel_Click(object sender, EventArgs e)
    {            
        
    }
    private bool FinalvalidationValidateInvoiceData()
    {
        Lblmsg1.Text="";
        objHelperBAL = new HelperBAL();
        string specialCharError = "";
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        if (ddlplatform1.SelectedIndex < 1)
        {
            Lblmsg1.Text = "Please select Platform.";
            return false;
        }
        else if (ddlbusiness1.SelectedIndex < 1)
        {
            Lblmsg1.Text = "Please select Buisiness Model.";
            return false;
        }
        else if (txtFromDate.Value.Trim().Length != 10)
        {
            Lblmsg1.Text = "Please Enter Service From Date.";
            return false;
        }
        else if (txtFromDate.Value.Trim().Length > 0 && !objHelperBAL.checkDate(txtFromDate.Value.Trim()))
        {
            Lblmsg1.Text = "Please Enter a Valid Service From Date.";
            return false;
        }
        else if (txtToDate.Value.Trim().Length != 10)
        {
            Lblmsg1.Text = "Please Enter Service To Date.";
            return false;
        }
        else if (txtToDate.Value.Trim().Length > 0 && !objHelperBAL.checkDate(txtToDate.Value.Trim()))
        {
            Lblmsg1.Text = "Please Enter a Valid Service To Date.";
            return false;
        }
        else if (TxtInvSDate.Value.Trim().Length > 0 && !objHelperBAL.checkDate(TxtInvSDate.Value.Trim()))
        {
            Lblmsg1.Text = "Please Enter a Valid Invoice Start Date.";
            return false;
        }
        else if (TxtAgent.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtAgent.Text.Trim()))
        {
            Lblmsg1.Text = specialCharError + " in Marketing Partner/Agent.";
            return false;
        }
        else if (TxtBusinessRemark.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtBusinessRemark.Text.Trim()))
        {
            Lblmsg1.Text = specialCharError + " in Remarks.";
            return false;
        }
        return true;
    }
    protected void BtnUpdateInvData_Click(object sender, EventArgs e)
    {
        string platform = ddlplatform1.SelectedItem.Text;
        string busmodel = ddlbusiness1.SelectedItem.Text;

        string servstartdate = txtFromDate.Value.Trim();
        string servenddate = txtToDate.Value.Trim();
        string invsdate = TxtInvSDate.Value.Trim();
        string invfrequency = DdlFrequency.SelectedItem.Text;
        string agent = TxtAgent.Text.Trim();
        string remarks = TxtBusinessRemark.Text.Trim();
        string entitycode = Convert.ToString(decentitycode);
        string entitytype = Convert.ToString(decentitytype);
        if(!FinalvalidationValidateInvoiceData())
        {
            return;
        }

        string flag = "Update";
        if (BtnUpdateInvData.Text.Contains("Renew"))
        {
            flag = "Renew";
        }
        try
        {
            objEntityInvoicesBAL = new EntityInvoicesBAL();
            objPowerUserBAL = new PowerUserBAL();
            objEntityInvoicesBAL.UpdateInvData(flag, entitycode, entitytype, platform, busmodel, servstartdate, servenddate, invsdate, invfrequency, agent, remarks);

            if (platform.Equals("Payer Information System"))
            {
                objPowerUserBAL.isPayerPlatformEnable(entitycode);
            }
            else if (platform.Equals("hComm"))
            {
                objPowerUserBAL.ishCommPlatformEnable(entitycode);
            }
            Lblmsg1.Text = "Invoice data is Updated.";
            FillInvoiceData();
            resetInvoiceData();
        }
        catch (Exception ex)
        {
            Lblmsg1.Text = "There seems to be an Exception.";
        }
        finally
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',2000);", true);
        }
    }

    private bool FinalvalidationValidateCreateInvoice()
    {
        Lblmsg2.Text = "";
        objHelperBAL = new HelperBAL();
        string specialCharError = "";
        double result;
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        if (ddlplatform.SelectedIndex < 1)
        {
            Lblmsg2.Text = "Please select Platform.";
            return false;
        }
        else if (TxtInvoice.Text.Trim().Length < 1)
        {
            Lblmsg2.Text = "Please Enter a Invoice Amt. (INR).";
            return false;
        }
        else if (!Double.TryParse(TxtInvoice.Text.Trim(), out result))
        {
            Lblmsg2.Text = "Please Enter a Valid Invoice Amt.";
            return false;
        }
        else if (DdlTax.SelectedIndex < 1)
        {
            Lblmsg2.Text = "Please select the Tax1.";
            return false;
        }
        else if (DdlTaxRate.SelectedIndex < 1)
        {
            Lblmsg2.Text = "Please select the Tax.";
            return false;
        }
        else if (TxtInvRemark.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtInvRemark.Text.Trim()))
        {
            Lblmsg2.Text = specialCharError + " in Remarks.";
            return false;
        }
        else if (TxtInvoiceDate.Value.Trim().Length !=10 )
        {
            Lblmsg2.Text = "Please Enter a Valid Date.";
            return false;
        }
        else if (TxtInvoiceDate.Value.Trim().Length > 0 && !objHelperBAL.checkDate(TxtInvoiceDate.Value.Trim()))
        {
            Lblmsg2.Text = "Please Enter a Valid Date(Month/Year).";
            return false;
        }

        return true;
    }
    protected void BtnCreateInvoice_Click(object sender, EventArgs e)
    {
        Lblmsg2.Text = "";
        if (!FinalvalidationValidateCreateInvoice())
        {
            return;
        }
        if (ddlplatform.SelectedIndex > 0)
        {
            if (Lblbusiness.Text.Trim().Length > 2)
            {
                if (TxtInvoice.Text.Trim().Length > 0)
                {
                    if (ValidateInvoiceDate())
                    {
                        string platform = ddlplatform.SelectedItem.Text;
                        string busmodel = Lblbusiness.Text;

                        string invoiceamt = TxtInvoice.Text.Trim();
                        string tax = DdlTax.SelectedItem.Text;
                        string remarks = TxtInvRemark.Text.Trim();
                        string invdate = TxtInvoiceDate.Value.Trim();
                        string invmonthyear = invdate.Substring(invdate.IndexOf("/") + 1);

                        string entitycode = Convert.ToString(decentitycode);
                        string entitytype = Convert.ToString(decentitytype);

                        string taxtype = "";
                        string taxrate = "";

                        if ((DdlTax.SelectedIndex > 0) && (DdlTaxRate.SelectedIndex > 0))
                        {
                            taxtype = DdlTax.SelectedItem.Text;
                            taxrate = DdlTaxRate.SelectedItem.Text;
                        }
                        if ((DdlTax2.SelectedIndex > 0) && (DdlTaxRate2.SelectedIndex > 0))
                        {
                            taxtype = taxtype + "|" + DdlTax2.SelectedItem.Text;
                            taxrate = taxrate + "|" + DdlTaxRate2.SelectedItem.Text;
                        }
                        if ((DdlTax3.SelectedIndex > 0) && (DdlTaxRate3.SelectedIndex > 0))
                        {
                            taxtype = taxtype + "|" + DdlTax3.SelectedItem.Text;
                            taxrate = taxrate + "|" + DdlTaxRate3.SelectedItem.Text;
                        }
                     
                        objEntityInvoicePaymentBO = new EntityInvoicePaymentBO();
                        objEntityInvoicePaymentBO.ENTITYCODE = entitycode;
                        objEntityInvoicePaymentBO.ENTITYTYPE = entitytype;
                        objEntityInvoicePaymentBO.PLATFORM=platform;
                        objEntityInvoicePaymentBO.BUS_MODEL=busmodel;
                        objEntityInvoicePaymentBO.INVOICEAMT=invoiceamt;
                        objEntityInvoicePaymentBO.TAX=tax;
                        objEntityInvoicePaymentBO.TOTALAMT="";
                        objEntityInvoicePaymentBO.REMARKS=remarks;
                        objEntityInvoicePaymentBO.INV_MONTHYEAR = invmonthyear;
                        objEntityInvoicePaymentBO.PAY_DATE="";
                        objEntityInvoicePaymentBO.PAY_AMT="";
                        objEntityInvoicePaymentBO.PAY_METHOD="";
                        objEntityInvoicePaymentBO.CHEQUENO="";
                        objEntityInvoicePaymentBO.MICRCODE="";
                        objEntityInvoicePaymentBO.BANKNAME="";
                        objEntityInvoicePaymentBO.UPDATEBY=Convert.ToString(Session["userid"]);
                        objEntityInvoicePaymentBO.INVOICENO="";
                        objEntityInvoicePaymentBO.INVOICEDATE=invdate;
                        objEntityInvoicePaymentBO.TAXTYPE=taxtype;
                        objEntityInvoicePaymentBO.TDSRATE=taxrate;
                        objEntityInvoicePaymentBO.TDSTYPE="";
                        objEntityInvoicePaymentBO.TDSRATE="";
                        objEntityInvoicePaymentBO.OTHERDED="";

                        try
                        {
                            objEntityInvoicesBAL = new EntityInvoicesBAL();                            
                            objEntityInvoicesBAL.CreateInvoice("INSERT",objEntityInvoicePaymentBO);
                            FillInvoicePaymentData();


                            //----------------

                            //EmailInvoice();
                            Lblmsg2.Text = "Invoice for " + platform + " for " + invdate + " has been Created.";
                            //----------------
                            TxtInvoice.Text = "";
                            ddlplatform.ClearSelection();
                            // ddlbusiness.ClearSelection();
                            Lblbusiness.Text = "";
                            TxtInvoiceDate.Value = "";
                            TxtInvRemark.Text = "";
                        }
                        finally
                        { 
                            if (objEntityInvoicesBAL != null)
                            {
                                objEntityInvoicesBAL = null;
                            }
                            if (objEntityInvoicePaymentBO != null) { objEntityInvoicePaymentBO = null; }
                        }
                    }
                }
                else
                {
                    Lblmsg2.Text = "Please Enter Invoice Amt.(INR).";
                }
            }
            else
            {
                Lblmsg2.Text = "Please Select a Business model.";
            }
        }
        else
        {
            Lblmsg2.Text = "Please Select a platform.";
        }
    }

    protected void GVPlatformModel_SelectedIndexChanged(object sender, EventArgs e)
    {
        BtnUpdateInvData.Text = "Renew Invoice Management Data";
        txtFromDate.Value = GVPlatformModel.SelectedRow.Cells[3].Text;
        string platform = GVPlatformModel.SelectedRow.Cells[0].Text;
        ddlplatform1.ClearSelection();
        if (ddlplatform1.Items.FindByText(platform) != null)
        {
            ddlplatform1.Items.FindByText(platform).Selected = true;
        }
        ddlplatform1.Enabled = false;

        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',2000);", true);
    }

    protected void BtnCancelrenewal_Click(object sender, EventArgs e)
    {
        resetInvoiceData();
        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',1000);", true);
    }
    private bool FinalvalidationValidateInvoicePayment()
    {
        Lblmsg.Text = "";
        objHelperBAL = new HelperBAL();
        string specialCharError = "";
        double result;
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        if (TxtPremAmt.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter a Payment Amt. (INR).";
            return false;
        }
        else if (!Double.TryParse(TxtPremAmt.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter a Valid Payment Amt. (INR).";
            return false;
        }
        else if (txtPayDate.Value.Trim().Length != 10)
        {
            Lblmsg.Text = "Please Enter a Payment Date.";
            return false;
        }
        else if (txtPayDate.Value.Trim().Length > 0 && !objHelperBAL.checkDate(txtPayDate.Value.Trim()))
        {
            Lblmsg.Text = "Please Enter a Valid Payment Date.";
            return false;
        }
        else if (TxtCheque.Text.Trim().Length > 0 && !objHelperBAL.checkNumeric(TxtCheque.Text.Trim()))
        {
            Lblmsg.Text = "Please Enter Valid Cheque/EFT No [ in Numbers ].";
            return false;
        }
        else if (TxtMICR.Text.Trim().Length > 0 && !objHelperBAL.checkNumeric(TxtMICR.Text.Trim()))
        {
            Lblmsg.Text = "Please Enter Valid Cheque MICR Code [ in Numbers ].";
            return false;
        }
        else if (TxtBank.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtBank.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Bank Name.";
            return false;
        }
        
        return true;
    }
    protected void BtnUpdatePayment_Click(object sender, EventArgs e)
    {
        try
        {
            Lblmsg.Text = "";
            if(!FinalvalidationValidateInvoicePayment())
            {
                return;
            }
            string platform = Convert.ToString(ViewState["platform"]);
            string busmodel = Convert.ToString(ViewState["Busmodel"]);
            string invdate = Convert.ToString(ViewState["invoiceDate"]);
            string entitycode = Convert.ToString(decentitycode);
            string entitytype = Convert.ToString(decentitytype);
            string paymentdate = txtPayDate.Value.Trim();
            string payamt = TxtPremAmt.Text.Trim();
            string paymethod = DdlPayment.SelectedItem.Text;
            string micrno = TxtMICR.Text.Trim();
            string chequeno = TxtCheque.Text.Trim();
            string bank = TxtBank.Text.Trim();

            objEntityInvoicePaymentBO = new EntityInvoicePaymentBO();
            objEntityInvoicePaymentBO.ENTITYCODE = entitycode;
            objEntityInvoicePaymentBO.ENTITYTYPE = entitytype;
            objEntityInvoicePaymentBO.PLATFORM = platform;
            objEntityInvoicePaymentBO.BUS_MODEL = busmodel;
            objEntityInvoicePaymentBO.INVOICEAMT = "";
            objEntityInvoicePaymentBO.TAX = "";
            objEntityInvoicePaymentBO.TOTALAMT = "";
            objEntityInvoicePaymentBO.REMARKS = "";
            objEntityInvoicePaymentBO.INV_MONTHYEAR = invdate;
            objEntityInvoicePaymentBO.PAY_DATE = paymentdate;
            objEntityInvoicePaymentBO.PAY_AMT = payamt;
            objEntityInvoicePaymentBO.PAY_METHOD = paymethod;
            objEntityInvoicePaymentBO.CHEQUENO = chequeno;
            objEntityInvoicePaymentBO.MICRCODE = micrno;
            objEntityInvoicePaymentBO.BANKNAME = bank;
            objEntityInvoicePaymentBO.UPDATEBY = Convert.ToString(Session["userid"]);
            objEntityInvoicePaymentBO.INVOICENO = "";
            objEntityInvoicePaymentBO.INVOICEDATE = "";
            objEntityInvoicePaymentBO.TAXTYPE = "";
            objEntityInvoicePaymentBO.TDSRATE = "";
            objEntityInvoicePaymentBO.TDSTYPE = "";
            objEntityInvoicePaymentBO.TDSRATE = "";
            objEntityInvoicePaymentBO.OTHERDED = "";

            objEntityInvoicesBAL = new EntityInvoicesBAL();
            objEntityInvoicesBAL.CreateInvoice("UPDATE", objEntityInvoicePaymentBO);
            FillInvoicePaymentData();

            FillInvoicePaymentData();
            Lblmsg.Text = "Payment data has been Updated.";

            TxtPremAmt.Text = "";
            txtPayDate.Value = "";
            TxtCheque.Text = "";
            TxtMICR.Text = "";
            TxtBank.Text = "";
            TablePayment.Visible = false;
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. Please inform IT team. " + ex.ToString();
        }
        finally
        {
            if (objEntityInvoicesBAL != null) { objEntityInvoicesBAL = null; }
            if (objEntityInvoicePaymentBO != null) { objEntityInvoicePaymentBO = null; }
        }

    }

    protected void GVInvPayment_SelectedIndexChanged(object sender, EventArgs e)
    {
        TablePayment.Visible = true;
        ViewState["invoiceDate"] = GVInvPayment.SelectedRow.Cells[0].Text;
        ViewState["platform"] = GVInvPayment.SelectedRow.Cells[1].Text;
        ViewState["Busmodel"] = GVInvPayment.SelectedRow.Cells[2].Text;

        TxtPremAmt.Text = GVInvPayment.SelectedRow.Cells[7].Text.Replace("&nbsp;", "");
        txtPayDate.Value = GVInvPayment.SelectedRow.Cells[6].Text.Replace("&nbsp;", "");

        TxtCheque.Text = GVInvPayment.SelectedRow.Cells[9].Text.Replace("&nbsp;", "");
        TxtMICR.Text = GVInvPayment.SelectedRow.Cells[10].Text.Replace("&nbsp;", "");
        TxtBank.Text = GVInvPayment.SelectedRow.Cells[11].Text.Replace("&nbsp;", "");
    }

    protected void BtnCancel_Click1(object sender, EventArgs e)
    {
        TablePayment.Visible = false;
    }

    protected void ddlplatform_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlplatform.SelectedIndex > 0)
        {
            string regplatform = "";
            foreach (GridViewRow grow in GVPlatformModel.Rows)
            {
                regplatform = grow.Cells[0].Text;
                if (ddlplatform.SelectedItem.Text.Equals(regplatform))
                {
                    Lblbusiness.Text = grow.Cells[1].Text;
                    break;
                }
            }
        }
        else
        {
            Lblbusiness.Text = "";
        }
        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',200);", true);
    }

    protected void BtnView_OnLoad(object sender, EventArgs e)
    {
        //LinkButton lb = (LinkButton)sender;
        //ScriptManager sm = (ScriptManager)Page.FindControl("ScriptManager1");
        //sm.RegisterPostBackControl(lb);  
    }

    protected void GVInvPayment_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Control ctr = e.Row.FindControl("BtnView");
                LinkButton lb = (LinkButton)ctr;
                lb.CommandArgument = e.Row.RowIndex.ToString();
            }
        }
    }

    protected void BtnView_OnClick(object sender, EventArgs e)
    {
        LinkButton linkButton = (LinkButton)sender;
        int rowindex = Convert.ToInt32(linkButton.CommandArgument.ToString());

        string userRole = Session["userrole"].ToString().Trim();
        string entitycode = "";
        if (userRole.Contains("Admin"))
        {
            entitycode = Convert.ToString(Session["entitycode"]);
        }
        else
        {
            entitycode = Convert.ToString(decentitycode);
        }
        string platform = GVInvPayment.Rows[rowindex].Cells[1].Text.Trim();
        string invdate = GVInvPayment.Rows[rowindex].Cells[0].Text.Trim();
        string model = GVInvPayment.Rows[rowindex].Cells[2].Text.Trim();

        string defaultinvfile = "InvoiceDemo.aspx";
        string invfilename = "Invoice" + platform.Replace(" ", "") + ".aspx";
        string invfileurl = "";
        if (File.Exists(Server.MapPath(invfilename).ToString()))
        {
            invfileurl = QueryStringModule.Encrypt(invfilename + "?entitycode=" + entitycode + "&invdate=" + invdate + "&platform=" + platform);
        }
        else
        {
            invfileurl = QueryStringModule.Encrypt(defaultinvfile + "?entitycode=" + entitycode + "&invdate=" + invdate + "&platform=" + platform);
        }
        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "hidecell('select');popup_window=window.open('" + invfileurl + "','_blank','menubar=1,scrollbars=1,resizable=1');", true);
        
    }

    protected void GVInvPayment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

    }

    protected void DdlTax_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        DdlTaxRate.Items.Clear();
        if (DdlTax.SelectedIndex > 0)
        {
            string taxType = DdlTax.SelectedValue.Trim();
            FillTaxRates(taxType, DdlTax.ID);
        }
        DdlTaxRate.Items.Insert(0, "Select Rate");
        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "hidecell('select');", true);
    }

    protected void DdlTax2_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        DdlTaxRate2.Items.Clear();
        if (DdlTax2.SelectedIndex > 0)
        {
            string taxType = DdlTax2.SelectedValue.Trim();
            FillTaxRates(taxType, DdlTax2.ID);
        }
        DdlTaxRate2.Items.Insert(0, "Select Rate");
        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "hidecell('select');", true);
    }

    protected void DdlTax3_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        DdlTaxRate3.Items.Clear();
        if (DdlTax3.SelectedIndex > 0)
        {
            string taxType = DdlTax3.SelectedValue.Trim();
            FillTaxRates(taxType, DdlTax3.ID);
        }
        DdlTaxRate3.Items.Insert(0, "Select Rate");
    }
    
    protected void GVInvPayment_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
    #endregion

    #region PRIVATE METHODS
    private void FillInvoiceData()
    {
        string entitycode = "";
        string entitytype = "";
        string entityname = "";
        DataTable dt =null;
        string userRole = Session["userrole"].ToString().Trim();
        bool isdata = true;
        try
        {
            objHelperBAL = new HelperBAL();
            objEntityInvoicesBAL = new EntityInvoicesBAL();
            if (userRole.Contains("Admin") && !userRole.Contains("HR"))
            {
                entitycode = Convert.ToString(Session["entitycode"]);
                entityname = Convert.ToString(Session["entityname"]);
            }
            else
            {
                if ((decentitycode != null) && (decentitytype != null) && (decentityname != null))
                {
                    entitycode = Convert.ToString(decentitycode);
                    entitytype = Convert.ToString(decentitytype);
                    entityname = Convert.ToString(decentityname);

                    if ((objHelperBAL.CheckBlackList(entitycode)) || (objHelperBAL.CheckBlackList(entitytype)))
                    {
                        isdata = false;
                    }
                }
            }

            if (isdata)
            {
                LblEntity.Text = entityname;
                dt = new DataTable();
                dt = objEntityInvoicesBAL.FillInvoiceData(entitycode);
                GVPlatformModel.DataSource = dt;
                GVPlatformModel.DataBind();

                ddlplatform.Items.Clear();
                string regplatform = "";
                ddlplatform.Items.Add(new ListItem("Select Platform", "0"));
                foreach (GridViewRow grow in GVPlatformModel.Rows)
                {
                    regplatform = grow.Cells[0].Text;
                    ddlplatform.Items.Add(regplatform);
                }
            }
            else
            {
                Lblmsg.Text = "Invalid Entitycode.";
            }
        }
        finally
        {
            if (objHelperBAL != null) { objHelperBAL = null; }
            if (objEntityInvoicesBAL != null) { objEntityInvoicesBAL = null; }
        }
    }

    private void FillInvoicePaymentData()
    {
        string entitycode = "";
        string entitytype = "";
        string entityname = "";
        string userRole = Session["userrole"].ToString().Trim();
        bool isdata = true;
        DataTable dt = null;
        try
        {
            objHelperBAL = new HelperBAL();
            objEntityInvoicesBAL = new EntityInvoicesBAL();
            if (userRole.Contains("Admin") && !userRole.Contains("HR"))
            {
                entitycode = Convert.ToString(Session["entitycode"]);
                entityname = Convert.ToString(Session["entityname"]);
            }
            else
            {
                if ((decentitycode != null) && (decentitytype != null) && (decentityname != null))
                {
                    entitycode = Convert.ToString(decentitycode);
                    entitytype = Convert.ToString(decentitytype);
                    entityname = Convert.ToString(decentityname);

                    if ((objHelperBAL.CheckBlackList(entitycode)) || (objHelperBAL.CheckBlackList(entitytype)))
                    {
                        isdata = false;
                    }
                }
            }
            if (isdata)
            {
                dt = new DataTable();
                dt = objEntityInvoicesBAL.FillInvoicePaymentData(entitycode);
                GVInvPayment.DataSource = dt;
                GVInvPayment.DataBind();

                string cachkey = entitycode + "_PowerEntityInvoice";
                Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            }
            else
            {
                Lblmsg.Text = "Invalid Entitycode.";
            }
        }
        finally
        {
            if (objHelperBAL != null) { objHelperBAL = null; }
            if (objEntityInvoicesBAL != null) { objEntityInvoicesBAL = null; }
        }
    }

    private void resetInvoiceData()
    {
        ddlplatform1.ClearSelection();
        ddlbusiness1.ClearSelection();
        txtFromDate.Value = "";
        txtToDate.Value = "";
        TxtInvSDate.Value = "";
        DdlFrequency.ClearSelection();
        TxtAgent.Text = "";
        TxtBusinessRemark.Text.Trim();

        BtnUpdateInvData.Text = "Update Invoice Management Data";
        ddlplatform1.Enabled = true;

    }

    private void FillTaxRates(string taxType, string ddlid)
    {
        string entityCode = Convert.ToString(Session["entitycode"]);
        objPowerUserBAL = new PowerUserBAL();
        string cacheKey = entityCode + "_TAX";
        if (Cache[cacheKey] == null)
        {
            objPowerUserBAL.GetTaxRates(entityCode);
        }
        DataTable dt = (DataTable)Cache[cacheKey];

        DataView dv = new DataView(dt);
        dv.RowFilter = "TAXTYPE='" + taxType + "'";
        dt = dv.ToTable();

        if (dt.Rows.Count > 0)
        {
            string msg = "";
            int j = 0;
            for (int i = 3; i < dt.Columns.Count; i++)
            {
                if (dt.Rows[0].ItemArray.GetValue(i) != DBNull.Value)
                {
                    switch (ddlid)
                    {
                        case "DdlTax":
                            DdlTaxRate.Items.Insert(j, Convert.ToString(dt.Rows[0].ItemArray.GetValue(i)));
                            break;
                        case "DdlTax2":
                            DdlTaxRate2.Items.Insert(j, Convert.ToString(dt.Rows[0].ItemArray.GetValue(i)));
                            break;
                        case "DdlTax3":
                            DdlTaxRate3.Items.Insert(j, Convert.ToString(dt.Rows[0].ItemArray.GetValue(i)));
                            break;
                    }
                    j++;
                }
            }
        }
    }

    private bool ValidateInvoiceDate()
    {
        bool retval = true;
        if (TxtInvoiceDate.Value.Trim().Length > 3)
        {
            string entitycode = "";
            if (decentitycode != null)
            {
                entitycode = Convert.ToString(decentitycode);
            }
            string cachkey = entitycode + "_PowerEntityInvoice";
            if (Cache[cachkey] == null)
            {
                FillInvoicePaymentData();
            }
            if (Cache[cachkey] != null)
            {
                string platform1 = ddlplatform.SelectedItem.Text;
                string invdate1 = TxtInvoiceDate.Value.Trim();
                string busmodel = Lblbusiness.Text.Trim();
                string platform2 = "";
                string invdate2 = "";
                DataTable dt = (DataTable)Cache[cachkey];
                CultureInfo culture = new CultureInfo("ru-RU");
                TimeSpan difference = DateTime.Now.Subtract(Convert.ToDateTime(invdate1, culture));
                //double totalDays = difference.TotalDays;

                DateTime currentinvDate = Convert.ToDateTime(invdate1, culture);
                DateTime DbinvDate;

                foreach (DataRow invrow in dt.Rows)
                {
                    platform2 = invrow["PLATFORM"].ToString();
                    if (platform1.Equals(platform2))
                    {
                        invdate2 = "25/" + invrow["INV_MONTHYEAR"].ToString();
                        if (invdate1.Equals(invdate2))
                        {
                            Lblmsg2.Text = "Invoice is already Created for " + platform1 + " on " + invdate1 + "";
                            retval = false;
                            break;
                        }
                        else if (busmodel.Equals("Quarterly Subscription"))
                        {
                            DbinvDate = Convert.ToDateTime(invdate2, culture);
                            if (currentinvDate < DbinvDate)
                            {
                                Lblmsg2.Text = "Invoice is already Created for " + platform1 + " for the Period " + DbinvDate.AddMonths(-3).ToString("MM/yyyy") + " to " + DbinvDate.ToString("MM/yyyy");
                                retval = false;
                                break;
                            }
                            else if (currentinvDate < DbinvDate.AddMonths(3))
                            {
                                Lblmsg2.Text = "Invoice is already Created for " + platform1 + " for the Period " + DbinvDate.ToString("MM/yyyy") + " to " + DbinvDate.AddMonths(3).ToString("MM/yyyy");
                                retval = false;
                                break;
                            }
                        }
                        else if (busmodel.Equals("Half Yearly Subscription"))
                        {
                            DbinvDate = Convert.ToDateTime(invdate2, culture);
                            if (currentinvDate < DbinvDate)
                            {
                                Lblmsg2.Text = "Invoice is already Created for " + platform1 + " for the Period " + DbinvDate.AddMonths(-6).ToString("MM/yyyy") + " to " + DbinvDate.ToString("MM/yyyy");
                                retval = false;
                                break;
                            }
                            else if (currentinvDate < DbinvDate.AddMonths(6))
                            {
                                Lblmsg2.Text = "Invoice is already Created for " + platform1 + " for the Period " + DbinvDate.ToString("MM/yyyy") + " to " + DbinvDate.AddMonths(6).ToString("MM/yyyy");
                                retval = false;
                                break;
                            }
                        }
                        else if (busmodel.Equals("Yearly Subscription") || busmodel.Equals("License Model"))
                        {
                            DbinvDate = Convert.ToDateTime(invdate2, culture);
                            if (currentinvDate < DbinvDate)
                            {
                                Lblmsg2.Text = "Invoice is already Created for the Period " + DbinvDate.AddMonths(-12).ToString("MM/yyyy") + " to " + DbinvDate.ToString("MM/yyyy");
                                retval = false;
                                break;
                            }
                            else if (currentinvDate < DbinvDate.AddMonths(12))
                            {
                                Lblmsg2.Text = "Invoice is already Created for the Period " + DbinvDate.ToString("MM/yyyy") + " to " + DbinvDate.AddMonths(12).ToString("MM/yyyy");
                                retval = false;
                                break;
                            }
                        }
                    }
                }

            }
            else
            {
                retval = true;
            }

        }
        else
        {
            Lblmsg2.Text = "Please Enter Invoice Date(Month/Year).";
            retval = false;
        }

        return retval;
    }
    #endregion
}
