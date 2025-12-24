using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Configuration;

public partial class LabSync_TaxServiceTDS_Insurance : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    EPaymentTDSBO TDSBO = null;
    EPaymentTDSBAL TDSBAL = null;
    int cachexp = 5;
    HelperBAL HelpBAL = new HelperBAL();
    EntityMemberDistrictBAL DistrictBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e) 
    {
        DataTable dt = null;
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
                TextBox[] floatamnt = new TextBox[] { Txt1, TxtOthercess, Txt2, txtothercess1, txtedu };
                for (int i = 0; i < floatamnt.Length; i++)
                {
                    floatamnt[i].Attributes.Add("OnKeyPress", "javascript:return FloatNoValidate(event);");
                    floatamnt[i].Attributes.Add("onpaste", "JavaScript:return false;");
                }
                if (!IsPostBack)
                {
                    DdlCountry.Items.AddRange(HelpBAL.GetCountryName());

                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("Claims"))
                    {
                        BtnSave.Visible = false;
                    }
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {
                        FillServiceTax();
                        BtnSave.Visible = true;
                    }
                    else if (userRole.Contains("Power User") || userRole.Contains("Finance") || userRole.Equals("Master Viewer"))
                    {
                        string contry = "India";
                        dt = new DataTable();
                        DistrictBAL = new EntityMemberDistrictBAL();
                        dt = DistrictBAL.GetCountry(entitycode);
                        if (dt.Rows.Count > 0)
                        {
                            DataRow gvrow = dt.Rows[0];
                            if (gvrow["COUNTRY"].ToString().Length > 2)
                            {
                                contry = gvrow["COUNTRY"].ToString();
                            }
                            if (DdlCountry.Items.FindByText(contry) != null)
                            {
                                DdlCountry.ClearSelection();
                                DdlCountry.Items.FindByText(contry).Selected = true;
                                DdlCountry.Enabled = false;
                            }
                        }
                        else
                        {
                            DdlCountry.ClearSelection();
                            DdlCountry.Items.FindByText(contry).Selected = true;
                            DdlCountry.Enabled = false;
                        }
                        FillServiceTax();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally 
        { 
            TDSBAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
            DistrictBAL = null;
        }
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        TDSBO = new EPaymentTDSBO();
        TDSBAL = new EPaymentTDSBAL();
        try
        {
            if (FinalValidation())
            {
                TDSBO.Country = DdlCountry.SelectedItem.Text.Trim();
                TDSBO.Finyearfrom = txtFromDate.Value.Trim();
                TDSBO.Finyearto = txtToDate.Value.Trim();
                if (Txt1.Text.Trim() != "")
                {
                    TDSBO.Tdswithpan = Convert.ToDouble(Txt1.Text.Trim());
                }
                else
                {
                    TDSBO.Tdswithpan = 0;
                }

                if (TxtOthercess.Text.Trim() != "")
                {
                    TDSBO.Tdswithoutpan = Convert.ToDouble(TxtOthercess.Text.Trim());
                }
                else
                {
                    TDSBO.Tdswithoutpan = 0;
                }

                if (Txt2.Text.Trim() != "")
                {
                    TDSBO.St = Convert.ToDouble(Txt2.Text.Trim());
                }
                else
                {
                    TDSBO.St = 0;
                }


                if (txtedu.Text.Trim() != "")
                {
                    TDSBO.Educess = Convert.ToDouble(txtedu.Text.Trim());
                }
                else
                {
                    TDSBO.Educess = 0;
                }
                if (txtothercess1.Text.Trim() != "")
                {
                    TDSBO.Othercess = Convert.ToDouble(txtothercess1.Text.Trim());
                }
                else
                {
                    TDSBO.Othercess = 0;
                }

                if (BtnSave.Text == "Save")
                {
                    TDSBAL.GetInsertTaxTDSDetails(TDSBO, "Insert");
                }
                else
                {
                    TDSBAL.GetInsertTaxTDSDetails(TDSBO, "Update");
                    txtFromDate.Disabled = false;
                    txtToDate.Disabled = false;
                }
                Lblmsg.Text = "Service Tax and TDS Master Information has been" + BtnSave.Text + "d !!";
                string cachkey = "PPNTDSMASTER_" + Session.SessionID;
                if (Cache[cachkey] != null)
                {
                    Cache.Remove(cachkey);
                }
                FillServiceTax();
                BtnSave.Text = "Save";
            }
            string userRole = Session["userrole"].ToString().Trim();
            if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
            {
                DdlCountry.ClearSelection();
                DdlCountry.Enabled = true;
            }
            clear();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {          
            TDSBO = null;
            TDSBAL = null;
        }
    }

    protected void GVTaxation_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSave.Text = "Update";
            string country = GVTaxation.SelectedDataKey.Values["COUNTRY"].ToString();
            string fromdate = GVTaxation.SelectedDataKey.Values["FIN_YEAR_FROM"].ToString().Trim();
            string todate = GVTaxation.SelectedDataKey.Values["FIN_YEAR_TO"].ToString().Trim();

            string tdswith = GVTaxation.SelectedRow.Cells[2].Text.Trim();
            string tdswithout = GVTaxation.SelectedRow.Cells[3].Text.Trim();
            string Service = GVTaxation.SelectedRow.Cells[4].Text.Trim();
            string education = GVTaxation.SelectedRow.Cells[5].Text.Trim();
            string others = GVTaxation.SelectedRow.Cells[6].Text.Trim();
            DdlCountry.ClearSelection();
            if (DdlCountry.Items.FindByText(country) != null)
            {
                DdlCountry.Items.FindByText(country).Selected = true;
            }

            DdlCountry.Enabled = false;
            txtFromDate.Value = fromdate;
            txtFromDate.Disabled = true;
            txtToDate.Disabled = true;
            txtToDate.Value = todate;
            Txt1.Text = tdswith;
            TxtOthercess.Text = tdswithout;
            Txt2.Text = Service;
            txtedu.Text = education;
            txtothercess1.Text = others;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS

    private void clear()
    {
        txtFromDate.Value = "";
        txtToDate.Value = "";
        Txt1.Text = "";
        TxtOthercess.Text = "";
        Txt2.Text = "";
        txtothercess1.Text = "";
        txtedu.Text = "";
    }

    private void FillServiceTax()
    {
        TDSBAL = new EPaymentTDSBAL();       
        DataTable columnDt = null;
        try
        {
            string userRole = Session["userrole"].ToString().Trim();
            string Country = DdlCountry.SelectedItem.Text.Trim();
            columnDt = new DataTable();
            columnDt = TDSBAL.GetFillServiceTax(userRole, Country);
            string cachkey = "PPNTDSMASTER_" + Session.SessionID;
            Cache.Insert(cachkey, columnDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
            GVTaxation.DataSource = columnDt;
            GVTaxation.DataBind();
            if (columnDt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        finally
        {
            if (columnDt != null)
            { columnDt.Dispose(); }
            TDSBAL = null;
        }
    }

    private bool FinalValidation()
    {
        DateTime dt1;
        CultureInfo culture = new CultureInfo("ru-RU");
        string cachkey = "PPNTDSMASTER_" + Session.SessionID;
        if (Cache[cachkey] == null)
        {
            FillServiceTax();
        }
        DataTable dt = null;
        dt = (DataTable)Cache[cachkey];
        DateTime FIN_YEAR_TO1;
        DateTime FIN_YEAR_FROM1;
        double result = 0;
        string contry = DdlCountry.SelectedItem.Text;
        if (DdlCountry.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Country !!";
            return false;
        }
        else if (Txt1.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Valid TDS with Income Tax ID (PAN) !!";
            return false;
        }
        else if (!Double.TryParse(Txt1.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter Valid TDS with Income Tax ID (PAN) Value In Number !!";
            return false;
        }
        else if (TxtOthercess.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Valid TDS without Income Tax ID (PAN) !!";
            return false;
        }
        else if (!Double.TryParse(TxtOthercess.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter Valid TDS without Income Tax ID(PAN) Value In Number !!";
            return false;
        }
        else if (Txt2.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Valid Service Tax !!";
            return false;
        }
        else if (!Double.TryParse(Txt2.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter Valid Service Tax Value In Number !!";
            return false;
        }
        else if (txtedu.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Valid Education Cess !!";
            return false;
        }
        else if (!Double.TryParse(txtedu.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter Valid Education Cess Value In Number !!";
            return false;
        }
        else if (txtothercess1.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Valid  Surcharge !!";
            return false;
        }
        else if (!Double.TryParse(txtothercess1.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter Valid Surcharge Value In Number !!";
            return false;
        }
        else if ((txtFromDate.Value.Trim().Length < 10) || (txtToDate.Value.Trim().Length < 10))
        {
            Lblmsg.Text = "Please Enter Valid  Financial Year !!";
            return false;
        }
        else if (!DateTime.TryParse(txtFromDate.Value.Trim(), culture, DateTimeStyles.None, out dt1))
        {
            Lblmsg.Text = "Please Enter Valid  Financial Year date Formate !!";
            return false;
        }
        else if (!DateTime.TryParse(txtToDate.Value.Trim(), culture, DateTimeStyles.None, out dt1))
        {
            Lblmsg.Text = "Please Enter Valid  Financial Year date Formate !!";
            return false;
        }
        else if ((txtFromDate.Value.Trim().Length == 10) && (txtToDate.Value.Trim().Length == 10))
        {
            DateTime txtFromDate1 = Convert.ToDateTime(txtFromDate.Value.Trim(), culture);
            DateTime txtToDate1 = Convert.ToDateTime(txtToDate.Value.Trim(), culture);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    if (BtnSave.Text == "Save")
                    {
                        FIN_YEAR_TO1 = Convert.ToDateTime((dr["FIN_YEAR_TO"]), culture);
                        FIN_YEAR_FROM1 = Convert.ToDateTime((dr["FIN_YEAR_FROM"]), culture);
                        if ((Convert.ToString(dr["COUNTRY"]) == contry) && (((FIN_YEAR_TO1 <= txtFromDate1) && (txtFromDate1 <= FIN_YEAR_FROM1)) || ((FIN_YEAR_TO1 <= txtToDate1) && (txtToDate1 <= FIN_YEAR_FROM1)) || ((txtFromDate1 <= FIN_YEAR_TO1) && (FIN_YEAR_TO1 <= txtToDate1)) || ((txtFromDate1 <= FIN_YEAR_FROM1) && (FIN_YEAR_FROM1 <= txtToDate1))))
                        {
                            Lblmsg.Text = "Country:" + contry + " Overlapping of Financial Year with  " + FIN_YEAR_FROM1.ToString("dd/MM/yyyy") + " To " + FIN_YEAR_TO1.ToString("dd/MM/yyyy");
                            return false;
                        }
                    }
                }
            }
        }
        return true;
    }
    #endregion
}
