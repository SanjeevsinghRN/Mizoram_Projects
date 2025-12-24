using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Configuration;

public partial class LabSync_TaxMaster : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    TaxMasterBAL ObjTaxBAL = new TaxMasterBAL();
    MASTERTDSBO ObjTdsBO = new MASTERTDSBO();
    MASTERTAXBO ObjTaxBO = new MASTERTAXBO();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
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
                LblTax.Text = "";
                LblTDS.Text = "";

                if (!IsPostBack)
                {
                    TxtTax1.Attributes.Add("OnKeyPress", "javascript:return FloatNoValidate(event);");
                    TxtTax2.Attributes.Add("OnKeyPress", "javascript:return FloatNoValidate(event);");
                    TxtTax3.Attributes.Add("OnKeyPress", "javascript:return FloatNoValidate(event);");
                    TxtTax4.Attributes.Add("OnKeyPress", "javascript:return FloatNoValidate(event);");
                    TxtTax1.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtTax2.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtTax3.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtTax4.Attributes.Add("OnPaste", "javascript:return false;");

                    TxtTDS1.Attributes.Add("OnKeyPress", "javascript:return FloatNoValidate(event);");
                    TxtTDS2.Attributes.Add("OnKeyPress", "javascript:return FloatNoValidate(event);");
                    TxtTDS3.Attributes.Add("OnKeyPress", "javascript:return FloatNoValidate(event);");
                    TxtTDS4.Attributes.Add("OnKeyPress", "javascript:return FloatNoValidate(event);");
                    TxtTDS1.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtTDS2.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtTDS3.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtTDS4.Attributes.Add("OnPaste", "javascript:return false;");

                    TxtCredit.Attributes.Add("OnKeyPress", "javascript:return FloatNoValidate(event);");
                    TxtDebit.Attributes.Add("OnKeyPress", "javascript:return FloatNoValidate(event);");
                    TxtCredit.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtDebit.Attributes.Add("OnPaste", "javascript:return false;");

                    BtnTaxUpdate.Attributes.Add("OnClick", "javascript:return TaxSaveValidation();");
                    BtnTDSUpdate.Attributes.Add("OnClick", "javascript:return TDSSaveValidation();");
                    BtnCard.Attributes.Add("OnClick", "javascript:return CardSaveValidation();");

                    FillTaxRates();
                    FillTDSRates();
                    FillCardCharges();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. !!";
        }
    }

    protected void GVTax_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string entityType = Convert.ToString(Session["entitytype"]);
            if (entityType.Equals("HS"))
            {
                ViewState["ENTITYCODE"] = Convert.ToString(GVTax.SelectedDataKey.Values[1]);
            }

            TblTax.Visible = true;
            LblTaxtype.Text = GVTax.SelectedRow.Cells[0].Text;
            ViewState["TAXTYPE"] = Convert.ToString(GVTax.SelectedDataKey.Values[0]);
            TxtTax1.Text = GVTax.SelectedRow.Cells[1].Text.Replace("&nbsp;", "");
            TxtTax2.Text = GVTax.SelectedRow.Cells[2].Text.Replace("&nbsp;", "");
            TxtTax3.Text = GVTax.SelectedRow.Cells[3].Text.Replace("&nbsp;", "");
            TxtTax4.Text = GVTax.SelectedRow.Cells[4].Text.Replace("&nbsp;", "");
        }
        catch (HttpException ex)
        {
            LblTax.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            LblTax.Text = ex.ToString() + "There seems to be an Exception. !!";
        }
    }

    protected void GVTDS_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string entityType = Convert.ToString(Session["entitytype"]);
            if (entityType.Equals("HS"))
            {
                ViewState["ENTITYCODE"] = Convert.ToString(GVTDS.SelectedDataKey.Values[1]);
            }

            TblTDS.Visible = true;
            LblTDStype.Text = GVTDS.SelectedRow.Cells[0].Text;
            ViewState["TDSTYPE"] = Convert.ToString(GVTDS.SelectedDataKey.Values[0]);
            TxtTDS1.Text = GVTDS.SelectedRow.Cells[1].Text.Replace("&nbsp;", "");
            TxtTDS2.Text = GVTDS.SelectedRow.Cells[2].Text.Replace("&nbsp;", "");
            TxtTDS3.Text = GVTDS.SelectedRow.Cells[3].Text.Replace("&nbsp;", "");
            TxtTDS4.Text = GVTDS.SelectedRow.Cells[4].Text.Replace("&nbsp;", "");
        }
        catch (HttpException ex)
        {
            LblTDS.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblTDS.Text = ex.ToString() + "There seems to be an Exception. !!";
        }
    }

    protected void GVCard_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string entityType = Convert.ToString(Session["entitytype"]);
            if (entityType.Equals("HS"))
            {
                ViewState["ENTITYCODE"] = Convert.ToString(GVCard.SelectedDataKey.Values[0]);
            }

            TblCard.Visible = true;
            TxtCredit.Text = GVCard.SelectedRow.Cells[0].Text.Replace("&nbsp;", "");
            TxtDebit.Text = GVCard.SelectedRow.Cells[1].Text.Replace("&nbsp;", "");
            LblEntity.Text = GVCard.SelectedRow.Cells[2].Text;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. !!";
        }
    }

    protected void BtnTaxUpdate_OnClick(object sender, EventArgs e)
    {
        bool emailSend = false;
        string entityCode = "";
        string msg = "";
        string entityType = Convert.ToString(Session["entitytype"]);
        string taxType = Convert.ToString(ViewState["TAXTYPE"]);
        try
        {
            if (FinalTaxValidate())
            {
                if (entityType.Equals("HS"))
                {
                    entityCode = Convert.ToString(ViewState["ENTITYCODE"]);
                    msg = "Tax Rates Updated for the Tax Type [Entity]: " + LblTaxtype.Text + " [" + GVTax.SelectedRow.Cells[5].Text + "]";
                }
                else
                {
                    entityCode = Convert.ToString(Session["entitycode"]);
                    msg = "Tax Rates Updated for the Tax Type: " + LblTaxtype.Text;
                }
                ObjTaxBO.EntityCode = entityCode;
                ObjTaxBO.TaxType = taxType;
                if (IsDouble(TxtTax1.Text.Trim()))
                {
                    ObjTaxBO.Rate1 = Convert.ToDouble(TxtTax1.Text.Trim());
                }
                if (IsDouble(TxtTax2.Text.Trim()))
                {
                    ObjTaxBO.Rate2 = Convert.ToDouble(TxtTax2.Text.Trim());
                }
                if (IsDouble(TxtTax3.Text.Trim()))
                {
                    ObjTaxBO.Rate3 = Convert.ToDouble(TxtTax3.Text.Trim());
                }
                if (IsDouble(TxtTax4.Text.Trim()))
                {
                    ObjTaxBO.Rate4 = Convert.ToDouble(TxtTax4.Text.Trim());
                }

                ObjTaxBAL.BtnTaxUpdate(ObjTaxBO);
                emailSend = true;
            }
        }
        catch (HttpException ex)
        {
            LblTax.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblTax.Text = ex.ToString() + "There seems to be an Exception. !!";
        }
        finally
        {
            if (emailSend)
            {
                string cacheKey = entityCode + "_TAX";
                Cache.Remove(cacheKey);
                if (entityType.Equals("HS"))
                {
                    string cacheKey1 = Convert.ToString(Session["entitycode"]) + "_HS_TAX";
                    Cache.Remove(cacheKey1);
                }

                FillTaxRates();
                LblTax.Text = msg;
                TblTax.Visible = false;
            }
        }
    }

    protected void BtnTDSUpdate_OnClick(object sender, EventArgs e)
    {
        string entityType = Convert.ToString(Session["entitytype"]);
        string taxType = Convert.ToString(ViewState["TDSTYPE"]);
        bool emailSend = false;
        string entityCode = "";
        string msg = "";
        try
        {
            if (FinalTDSValidate())
            {

                if (entityType.Equals("HS"))
                {
                    entityCode = Convert.ToString(ViewState["ENTITYCODE"]);
                    msg = "TDS Rates Updated for the TDS Type [Entity]: " + LblTDStype.Text + " [" + GVTDS.SelectedRow.Cells[5].Text + "]";
                }
                else
                {
                    entityCode = Convert.ToString(Session["entitycode"]);
                    msg = "TDS Rates Updated for the TDS Type: " + LblTDStype.Text;
                }
                ObjTdsBO.EntityCode = entityCode;
                ObjTdsBO.TdsType = taxType;
                if (IsDouble(TxtTDS1.Text.Trim()))
                {
                    ObjTdsBO.Rate1 = Convert.ToDouble(TxtTDS1.Text.Trim());
                }
                if (IsDouble(TxtTDS2.Text.Trim()))
                {
                    ObjTdsBO.Rate2 = Convert.ToDouble(TxtTDS2.Text.Trim());
                }
                if (IsDouble(TxtTDS3.Text.Trim()))
                {
                    ObjTdsBO.Rate3 = Convert.ToDouble(TxtTDS3.Text.Trim());
                }
                if (IsDouble(TxtTDS4.Text.Trim()))
                {
                    ObjTdsBO.Rate4 = Convert.ToDouble(TxtTDS4.Text.Trim());
                }

                ObjTaxBAL.BtnTDSUpdate(ObjTdsBO);
                emailSend = true;
            }
        }
        catch (HttpException ex)
        {
            LblTDS.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblTDS.Text = ex.ToString() + "There seems to be an Exception. !!";
        }

        finally
        {
            if (emailSend)
            {
                string cacheKey = entityCode + "_TDS";
                Cache.Remove(cacheKey);
                if (entityType.Equals("HS"))
                {
                   string cacheKey1 = Convert.ToString(Session["entitycode"]) + "_HS_TDS";
                    Cache.Remove(cacheKey1);
                }

                FillTDSRates();
                LblTDS.Text = msg;
                TblTDS.Visible = false;
            }
        }
    }

    protected void BtnCard_OnClick(object sender, EventArgs e)
    {
        string entityType = Convert.ToString(Session["entitytype"]);
        bool emailSend = false;
        string entityCode = "";
        string msg = "";
        try
        {
            if (FinalCardValidate())
            {
                if (entityType.Equals("HS"))
                {
                    entityCode = Convert.ToString(ViewState["ENTITYCODE"]);
                    msg = "Credit/Debit Card Charges has been Updated for the Entity: " + LblEntity.Text;
                }
                else
                {
                    entityCode = Convert.ToString(Session["entitycode"]);
                    msg = "Credit/Debit Card Charges has been Updated";
                }
                Double txtDebit = 0;
                if (IsDouble(TxtDebit.Text.Trim()))
                {
                    txtDebit = Convert.ToDouble(TxtDebit.Text.Trim());
                }
                Double txtCredit = 0;
                if (IsDouble(TxtCredit.Text.Trim()))
                {
                   txtCredit = Convert.ToDouble(TxtCredit.Text.Trim());
                }
               // string txtDebit = TxtDebit.Text.Trim();
               // string txtCredit = TxtCredit.Text.Trim();

                ObjTaxBAL.BtnCardUpdate(entityCode, txtDebit, txtCredit);
                emailSend = true;
            }
        }
        catch (HttpException ex)
        {
            LblCard.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            LblCard.Text = ex.ToString() + "There seems to be an Exception. !!";
        }

        finally
        {
            if (emailSend)
            {
                string cacheKey = entityCode + "_CardCharges";
                Cache.Remove(cacheKey);
                if (entityType.Equals("HS"))
                {
                    string cacheKey1 = Convert.ToString(Session["entitycode"]) + "_HS_CardCharges";
                    Cache.Remove(cacheKey1);
                }

                FillCardCharges();
                LblCard.Text = msg;
                TblCard.Visible = false;
            }
        }
    }
    #endregion

    #region PRIVATE METHODS
    private bool FinalTaxValidate()
    {
        double rate;
        string taxRate1 = TxtTax1.Text.Trim();
        if (taxRate1.Length < 1)
        {
            LblTax.Text = "Please Enter Rate 1 (%).";
            return false;
        }
        else if (!Double.TryParse(taxRate1, out rate))
        {
            LblTax.Text = "Please Enter Valid Rate 1 (%).";
            return false;
        }
        if (Convert.ToInt32(TxtTax1.Text.Trim()) >100 )
        {
            LblTax.Text = "Rate 1 Should Not Be Greater Than 100 (%).";
            return false;
        }

        if (TxtTax2.Text.Trim().Length > 0)
        {
            if (!Double.TryParse(TxtTax2.Text.Trim(), out rate))
            {
                LblTax.Text = "Please Enter Valid Rate 2 (%).";
                return false;
            }
        }
        if (Convert.ToInt32(TxtTax2.Text.Trim()) > 100)
        {
            LblTax.Text = "Rate 2 Should Not Be Greater Than 100 (%).";
            return false;
        }

        if (TxtTax3.Text.Trim().Length > 0)
        {
            if (!Double.TryParse(TxtTax3.Text.Trim(), out rate))
            {
                LblTax.Text = "Please Enter Valid Rate 3 (%).";
                return false;
            }
        }
        if (Convert.ToInt32(TxtTax3.Text.Trim()) > 100)
        {
            LblTax.Text = "Rate 3 Should Not Be Greater Than 100 (%).";
            return false;
        }

        if (TxtTax4.Text.Trim().Length > 0)
        {
            if (!Double.TryParse(TxtTax4.Text.Trim(), out rate))
            {
                LblTax.Text = "Please Enter Valid Rate 4 (%).";
                return false;
            }
        }
        if (Convert.ToInt32(TxtTax4.Text.Trim()) > 100)
        {
            LblTax.Text = "Rate 4 Should Not Be Greater Than 100 (%).";
            return false;
        }

        return true;
    }

    private bool FinalTDSValidate()
    {
        double rate;
        string taxRate1 = TxtTDS1.Text.Trim();
        if (taxRate1.Length < 1)
        {
            LblTDS.Text = "Please Enter Rate 1 (%).";
            return false;
        }        

        else if (!Double.TryParse(taxRate1, out rate))
        {
            LblTDS.Text = "Please Enter Valid Rate 1 (%).";
            return false;
        }
        if (Convert.ToInt32(TxtTDS1.Text.Trim()) > 100)
        {
            LblTDS.Text = "Rate 1 Should Not Be Greater Than 100 (%).";
            return false;
        }

        if (TxtTDS2.Text.Trim().Length > 0)
        {
            if (!Double.TryParse(TxtTDS2.Text.Trim(), out rate))
            {
                LblTDS.Text = "Please Enter Valid Rate 2 (%).";
                return false;
            }
        }
        else if (Convert.ToInt32(TxtTDS1.Text.Trim()) > 100)
        {
            LblTDS.Text = "Rate 1 Should Not Be Greater Than 100 (%).";
            return false;
        }
        if (Convert.ToInt32(TxtTDS2.Text.Trim()) > 100)
        {
            LblTDS.Text = "Rate 2 Should Not Be Greater Than 100 (%).";
            return false;
        }

        if (TxtTDS3.Text.Trim().Length > 0)
        {
            if (!Double.TryParse(TxtTDS3.Text.Trim(), out rate))
            {
                LblTDS.Text = "Please Enter Valid Rate 3 (%).";
                return false;
            }
        }
        if (Convert.ToInt32(TxtTDS3.Text.Trim()) > 100)
        {
            LblTDS.Text = "Rate 3 Should Not Be Greater Than 100 (%).";
            return false;
        }
        if (TxtTDS4.Text.Trim().Length > 0)
        {
            if (!Double.TryParse(TxtTDS4.Text.Trim(), out rate))
            {
                LblTDS.Text = "Please Enter Valid Rate 4 (%).";
                return false;
            }
        }
        if (Convert.ToInt32(TxtTDS4.Text.Trim()) > 100)
        {
            LblTDS.Text = "Rate 4 Should Not Be Greater Than 100 (%).";
            return false;
        }

        return true;
    }

    private bool FinalCardValidate()
    {
        double rate;
        string taxRate1 = TxtCredit.Text.Trim();
        if (taxRate1.Length < 1)
        {
            LblCard.Text = "Please Enter Credit Card Charges (%).";
            return false;
        }
        else if (!Double.TryParse(taxRate1, out rate))
        {
            LblCard.Text = "Please Enter Valid Credit Card Charges (%).";
            return false;
        }
        if (Convert.ToInt32(TxtCredit.Text.Trim()) > 100)
        {
            LblCard.Text = "Rate 4 Should Not Be Greater Than 100 (%).";
            return false;
        }

        if (TxtDebit.Text.Trim().Length > 0)
        {
            if (!Double.TryParse(TxtDebit.Text.Trim(), out rate))
            {
                LblCard.Text = "Please Enter Valid Debit Card Charges (%).";
                return false;
            }
        }
        if (Convert.ToInt32(TxtDebit.Text.Trim()) > 100)
        {
            LblCard.Text = "Rate 4 Should Not Be Greater Than 100 (%).";
            return false;
        }

        return true;
    }

    private void FillTaxRates()
    {
        string userRole = Convert.ToString(Session["userrole"]);
        string entityCode = Convert.ToString(Session["entitycode"]);
        DataTable taxDt = new DataTable();
        string cacheKey = "";
        bool dbInsert = false;
        try
        {

            if (userRole.Contains("Power") || userRole.Contains("Super"))
            {
                taxDt = ObjTaxBAL.FillTaxRates(entityCode);
                GVTax.DataSource = taxDt;
                GVTax.DataBind();
            }
            else
            {
                GVTax.Columns[5].Visible = false;
                cacheKey = entityCode + "_TAX";

                if (Cache[cacheKey] == null)
                {
                    dbInsert = true;
                }
                else
                {
                    taxDt = (DataTable)Cache[cacheKey];
                    if (taxDt.Rows.Count < 3)
                    {
                        dbInsert = true;
                    }
                }
                if (dbInsert)
                {
                    string entityName = Convert.ToString(Session["entityname"]);
                    taxDt = ObjTaxBAL.FillTaxRates1(entityName);

                    GVTax.DataSource = taxDt;
                    GVTax.DataBind();
                }
                else
                {
                    taxDt = (DataTable)Cache[cacheKey];
                    GVTax.DataSource = taxDt;
                    GVTax.DataBind();
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (taxDt != null)
            {
                taxDt.Dispose();
            }
        }
    }

    private void FillTDSRates()
    {
        string userRole = Convert.ToString(Session["userrole"]);
        string entityCode = Convert.ToString(Session["entitycode"]);
        DataTable tdsDt = new DataTable();
        string cacheKey = "";
        try
        {
            if (userRole.Contains("Power") || userRole.Contains("Super"))
            {
                tdsDt = ObjTaxBAL.FillTDSRatesPowerUser(entityCode);
                GVTDS.DataSource = tdsDt;
                GVTDS.DataBind();
            }
            else
            {
                GVTDS.Columns[5].Visible = false;
                cacheKey = entityCode + "_TDS";
                if (Cache[cacheKey] == null)
                {
                    string entityName = Convert.ToString(Session["entityname"]);
                    tdsDt = ObjTaxBAL.FillTDSRatesOther(entityCode);
                    GVTDS.DataSource = tdsDt;
                    GVTDS.DataBind();
                }
                else
                {
                    tdsDt = (DataTable)Cache[cacheKey];
                    GVTDS.DataSource = tdsDt;
                    GVTDS.DataBind();
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void FillCardCharges()
    {
        string userRole = Convert.ToString(Session["userrole"]);
        string entityCode = Convert.ToString(Session["entitycode"]);
        DataTable cardDt = new DataTable();
        string cacheKey = "";
        try
        {
            if (userRole.Contains("Power") || userRole.Contains("Super"))
            {
                cardDt = ObjTaxBAL.FillCardChargesPorwe(entityCode);
                GVCard.DataSource = cardDt;
                GVCard.DataBind();
            }
            else
            {
                cacheKey = entityCode + "_CardCharges";
                if (Cache[cacheKey] == null)
                {
                    string entityName = Convert.ToString(Session["entityname"]);
                    cardDt = ObjTaxBAL.FillCardChargesOther(entityCode, entityName);
                }
                else
                {
                    cardDt = (DataTable)Cache[cacheKey];
                    GVCard.DataSource = cardDt;
                    GVCard.DataBind();
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cardDt != null)
            {
                cardDt.Dispose();
            }
        }
    }

    private bool IsDouble(String text)
    {
        double result;
        return (Double.TryParse(text, out result));
    }
    #endregion

}
