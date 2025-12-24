using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class LabSync_ICDPCSRateStayDocICUPharmaValidation : System.Web.UI.Page
{
    #region private fields
    int cachexp = 5;
    ICDPCSRateStayDocICUPharmaValidationBAL ICDBAL = null;
    PPNPACKAGEICDRULESBO ICDPkgBO = null;
    HelperBAL HelpBAL = new HelperBAL();
    NewEntityBAL EntityBAL = new NewEntityBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion 

    #region Event methods
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable tpadt = null;
        DataTable allinsdt = null;
        DataTable payerdt = null;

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
                TxtCPT1.Attributes.Add("onfocus", "javascript:SetContextKey('onload');");
                TxtCPT1.Attributes.Add("onkeyup", "javascript:ValidatePackageAval();");
                TxtCPT1.Attributes.Add("onBlur", "javascript:ValidatePackagename();");
                TextBox[] BillAmnt = new TextBox[] { TextBox1, TextBox2, TextBox3, TextBox4, TextBox5, TextBox6, TextBox7, TextBox8, TextBox10, TextBox11, TextBox12, TextBox13, TextBox14, TextBox15, TextBox16, TextBox17, TextBox18, TextBox19, TextBox20, TextBox21, TextBox22, TextBox23, TextBox24, TextBox25, TextBox26, TextBox27, TextBox28, TextBox29, TextBox30, TextBox31, TextBox32, TextBox33, TextBox34, TextBox35, TextBox36, TextBox37, TextBox38, TextBox39, TextBox40, TextBox41, TextBox42, TextBox43, TextBox44, TextBox45, TextBox46, TextBox47, TextBox48, TextBox49, TextBox50, TextBox51, TextBox52, TextBox53, TextBox54, TextBox55, TextBox56, TextBox57, TextBox58, TextBox59, TextBox60, TextBox61, TextBox62, TextBox63, TextBox64, TextBox65, TextBox66, TextBox67, TextBox68, TextBox69, TextBox70, TextBox71, TextBox72, TextBox73, TextBox74, TextBox75, TextBox76, TextBox77, TextBox78, TextBox79, TextBox80, TextBox81, TextBox82, TextBox83, TextBox84, TextBox85, TextBox86, TextBox87, TextBox88, TextBox89 };
                TextBox[] floatamnt = new TextBox[] { TextBox90, TextBox91, TextBox92, TextBox93, TextBox94, TextBox95, TextBox96, TextBox97, TextBox98, TextBox99, TextBox100, TextBox101, TextBox102, TextBox103, TextBox104, TextBox105, TextBox106, TextBox107, TextBox108, TextBox109, TextBox110, TxtMinDays, TextBox9 };
                for (int i = 0; i < BillAmnt.Length; i++)
                {
                    BillAmnt[i].Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    BillAmnt[i].Attributes.Add("OnPaste", "javascript:return false;");
                }
                for (int i = 0; i < floatamnt.Length; i++)
                {
                    floatamnt[i].Attributes.Add("OnKeyPress", "javascript:return FloatNoValidate(event);");
                    floatamnt[i].Attributes.Add("OnPaste", "javascript:return false;");
                }
                if (!IsPostBack)
                {
                    FillIC10PCS();
                    if (Application["AllTPA"] == null)
                    {
                        Application["AllTPA"] = EntityBAL.GetALLTPA();
                    }
                    if (Application["AllInsuranceCompany"] == null)
                    {
                        Application["AllInsuranceCompany"] = EntityBAL.GetALLInsuranceCompany();
                    }

                    tpadt = new DataTable();
                    tpadt = (DataTable)Application["AllTPA"];
                    allinsdt = new DataTable();
                    allinsdt = (DataTable)Application["AllInsuranceCompany"];
                    payerdt = new DataTable();

                    payerdt.Merge(tpadt);
                    payerdt.Merge(allinsdt);
                    ddlTPA.DataSource = payerdt;
                    ddlTPA.DataTextField = payerdt.Columns[1].ToString();
                    ddlTPA.DataValueField = payerdt.Columns[0].ToString();
                    payerdt.DefaultView.Sort = payerdt.Columns[1].ColumnName;
                    ddlTPA.DataBind();
                    ddlTPA.Items.Insert(0, "Select Payer");
                    ddlTPA.Items[0].Value = "0";
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {
                    }
                    else if (userRole.Contains("Hospital Power User") || userRole.Contains("Admin") || userRole.Contains("Manager"))
                    {
                        string entitycode = Session["entitycode"].ToString();
                        if (ddlTPA.Items.FindByValue(entitycode) != null)
                        {
                            ddlTPA.ClearSelection();
                            ddlTPA.Items.FindByValue(entitycode).Selected = true;
                            ddlTPA.Enabled = false;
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
                    DdlCity.Items.AddRange(HelpBAL.GetCity());
                    DdlAgeGroup.Items.AddRange(HelpBAL.GetAgeGroup());
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (tpadt != null) { tpadt.Dispose(); }
            if (allinsdt != null) { allinsdt.Dispose(); }
            if (payerdt != null) { payerdt.Dispose(); }         
        }
    }
  
    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        ICDPkgBO = new PPNPACKAGEICDRULESBO();
        ICDBAL = new ICDPCSRateStayDocICUPharmaValidationBAL();
        string  msg = "";
        if (FinalValidation())
        {
            try
            {
            ICDPkgBO.ENTITYCODE = ddlTPA.SelectedValue.Trim();          
            ICDPkgBO.PKGICDCODE = TxtHidRebind.Value.Trim();
            ICDPkgBO.PKGICDDESC = TxtCPT1.Text.Trim();
            ICDPkgBO.PROVIDERCITY = DdlCity.SelectedItem.Text.Trim();
            string[] StrPkgRules = new string[111]{TextBox1.Text.Trim(),TextBox5.Text.Trim(),TextBox2.Text.Trim(),TextBox6.Text.Trim(),TextBox3.Text.Trim(),TextBox7.Text.Trim(),TextBox4.Text.Trim(),TextBox8.Text.Trim(),TxtMinDays.Text.Trim(),TextBox9.Text.Trim(),TextBox110.Text.Trim(),TextBox90.Text.Trim(),TextBox91.Text.Trim(),TextBox14.Text.Trim(),TextBox15.Text.Trim(),TextBox16.Text.Trim(),TextBox17.Text.Trim(),TextBox18.Text.Trim(),TextBox19.Text.Trim(),TextBox20.Text.Trim(),TextBox21.Text.Trim(),TextBox92.Text.Trim(),TextBox93.Text.Trim(),TextBox10.Text.Trim(),TextBox11.Text.Trim(),TextBox22.Text.Trim(),TextBox23.Text.Trim(),TextBox24.Text.Trim(),TextBox25.Text.Trim(),TextBox26.Text.Trim(),TextBox27.Text.Trim(),TextBox94.Text.Trim(),TextBox95.Text.Trim(),TextBox12.Text.Trim(),TextBox13.Text.Trim(),TextBox28.Text.Trim(),TextBox29.Text.Trim(),TextBox30.Text.Trim(),TextBox31.Text.Trim(),TextBox32.Text.Trim(),TextBox33.Text.Trim(),TextBox96.Text.Trim(),TextBox97.Text.Trim(),TextBox50.Text.Trim(),TextBox51.Text.Trim(),TextBox52.Text.Trim(),TextBox53.Text.Trim(),TextBox54.Text.Trim(),TextBox55.Text.Trim(),TextBox56.Text.Trim(),TextBox57.Text.Trim(),TextBox98.Text.Trim(),TextBox99.Text.Trim(),TextBox34.Text.Trim(),TextBox35.Text.Trim(),TextBox36.Text.Trim(),TextBox37.Text.Trim(),TextBox38.Text.Trim(),TextBox39.Text.Trim(),TextBox40.Text.Trim(),TextBox41.Text.Trim(),TextBox100.Text.Trim(),TextBox101.Text.Trim(),TextBox42.Text.Trim(),TextBox43.Text.Trim(),TextBox44.Text.Trim(),TextBox45.Text.Trim(),TextBox46.Text.Trim(),TextBox47.Text.Trim(),TextBox48.Text.Trim(),TextBox49.Text.Trim(),TextBox102.Text.Trim(),TextBox103.Text.Trim(),TextBox58.Text.Trim(),TextBox59.Text.Trim(),TextBox60.Text.Trim(),TextBox61.Text.Trim(),TextBox62.Text.Trim(),TextBox63.Text.Trim(),TextBox64.Text.Trim(),TextBox65.Text.Trim(),TextBox104.Text.Trim(),
               TextBox105.Text.Trim(),TextBox66.Text.Trim(),TextBox67.Text.Trim(),TextBox68.Text.Trim(),TextBox69.Text.Trim(),TextBox70.Text.Trim(),TextBox71.Text.Trim(),TextBox72.Text.Trim(),TextBox73.Text.Trim(),TextBox106.Text.Trim(),TextBox107.Text.Trim(),TextBox74.Text.Trim(),TextBox83.Text.Trim(),TextBox84.Text.Trim(),TextBox85.Text.Trim(),TextBox86.Text.Trim(),TextBox87.Text.Trim(),TextBox88.Text.Trim(),TextBox89.Text.Trim(),TextBox108.Text.Trim(),TextBox109.Text.Trim(),TextBox75.Text.Trim(),TextBox76.Text.Trim(),TextBox77.Text.Trim(),TextBox78.Text.Trim(),TextBox79.Text.Trim(),TextBox80.Text.Trim(),TextBox81.Text.Trim(),TextBox82.Text.Trim()};
            ICDPkgBO.GENDER = ddlsex.SelectedItem.Text.ToString();
            ICDPkgBO.AGEGROUP = DdlAgeGroup.SelectedItem.Text.ToString();
                if (BTNUpdate.Text == "Save")
                {
                    ICDBAL.GetInsertPackageRule(ICDPkgBO, "INSERT",StrPkgRules);
                }
                else
                {
                    ICDBAL.GetInsertPackageRule(ICDPkgBO, "UPDATE", StrPkgRules);
                }
                string cachkey = "ICDPCSRULES" + Session.SessionID;
                if (Cache[cachkey] != null)
                {
                    Cache.Remove(cachkey);
                }                  

                FillIC10PCS();
                msg = "Treatment Package Validation/Alerts Rules has been " + BTNUpdate.Text + "d.";

                BTNUpdate.Text = "Save";
                DdlCity.Enabled = true;
                DdlCity.ClearSelection();
                ddlsex.Enabled = true;
                ddlsex.ClearSelection();
                DdlAgeGroup.Enabled = true;
                DdlAgeGroup.ClearSelection();
                string userRole = Session["userrole"].ToString().Trim();
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {
                    ddlTPA.Enabled = true;
                }
                TxtCPT1.Enabled = true;
                TxtCPT1.Text = "";
                TxtHidRebind.Value = "";
                ResetFields();
                Lblmsg.Text = msg;
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = "There seems to be a Network Problem.";
            }
            catch (Exception ex)
            {
                Lblmsg.Text = ex.ToString();
            }
            finally
            {
                ICDBAL = null;
                ICDPkgBO = null;
            }
        }
    }

    protected void GV1_SelectedIndexChanged(object sender, EventArgs e)
    {
        ICDBAL = new ICDPCSRateStayDocICUPharmaValidationBAL();
        DataTable dt = null;
        BTNUpdate.Text = "Update";
        string cptcode = GV1.SelectedDataKey.Values["PKGICDCODE"].ToString();
        string city = GV1.SelectedRow.Cells[1].Text.Trim();
        string gender = GV1.SelectedRow.Cells[2].Text.Trim();
        string group = GV1.SelectedRow.Cells[3].Text.Trim();
        string entitycode = GV1.SelectedDataKey.Values["ENTITYCODE"].ToString();
        ViewState["index"] = GV1.SelectedDataKey.Values["ROWNUM"].ToString();
        try
        {
            dt = new DataTable();
            dt = ICDBAL.GetPackageRuleData(entitycode, city, cptcode, gender, group);
            if (dt.Rows.Count > 0)
            {
                DataRow gvrow = dt.Rows[0];
                if (DdlCity.Items.FindByText(city) != null)
                {
                    DdlCity.ClearSelection();
                    DdlCity.Items.FindByText(city).Selected = true;
                }
                DdlCity.Enabled = false;
                if (ddlTPA.Items.FindByValue(entitycode) != null)
                {
                    ddlTPA.ClearSelection();
                    ddlTPA.Items.FindByValue(entitycode).Selected = true;
                }
                ddlTPA.Enabled = false;
                if (DdlAgeGroup.Items.FindByText(group) != null)
                {
                    DdlAgeGroup.ClearSelection();
                    DdlAgeGroup.Items.FindByText(group).Selected = true;
                }
                DdlAgeGroup.Enabled = false;
                if (ddlsex.Items.FindByText(gender) != null)
                {
                    ddlsex.ClearSelection();
                    ddlsex.Items.FindByText(gender).Selected = true;
                }
                ddlsex.Enabled = false;
                TxtHidRebind.Value = cptcode;
                TxtCPT1.Text = gvrow["PKGICDDESC"].ToString();
                TxtCPT1.Enabled = false;
                TextBox1.Text = gvrow["PKG_GAMIN"].ToString();
                TextBox5.Text = gvrow["PKG_GAMAX"].ToString();
                TextBox2.Text = gvrow["PKG_GBMIN"].ToString();
                TextBox6.Text = gvrow["PKG_GBMAX"].ToString();
                TextBox3.Text = gvrow["PKG_GCMIN"].ToString();
                TextBox7.Text = gvrow["PKG_GCMAX"].ToString();
                TextBox4.Text = gvrow["PKG_GDMIN"].ToString();
                TextBox8.Text = gvrow["PKG_GDMAX"].ToString();
                TxtMinDays.Text = gvrow["STAYDURMIN"].ToString();
                TextBox9.Text = gvrow["STAYDURMAX"].ToString();
                TextBox110.Text = gvrow["TOTALBILL"].ToString();
                TextBox90.Text = gvrow["ROOMRENT_MIN"].ToString();
                TextBox91.Text = gvrow["ROOMRENT_MAX"].ToString();
                TextBox14.Text = gvrow["ROOMRENT_GAMIN"].ToString();
                TextBox15.Text = gvrow["ROOMRENT_GAMAX"].ToString();
                TextBox16.Text = gvrow["ROOMRENT_GBMIN"].ToString();
                TextBox17.Text = gvrow["ROOMRENT_GBMAX"].ToString();
                TextBox18.Text = gvrow["ROOMRENT_GCMIN"].ToString();
                TextBox19.Text = gvrow["ROOMRENT_GCMAX"].ToString();
                TextBox20.Text = gvrow["ROOMRENT_GDMIN"].ToString();
                TextBox21.Text = gvrow["ROOMRENT_GDMAX"].ToString();
                TextBox92.Text = gvrow["ICU_MIN"].ToString();
                TextBox93.Text = gvrow["ICU_MAX"].ToString();
                TextBox10.Text = gvrow["ICU_GAMIN"].ToString();
                TextBox11.Text = gvrow["ICU_GAMAX"].ToString();
                TextBox22.Text = gvrow["ICU_GBMIN"].ToString();
                TextBox23.Text = gvrow["ICU_GBMAX"].ToString();
                TextBox24.Text = gvrow["ICU_GCMIN"].ToString();
                TextBox25.Text = gvrow["ICU_GCMAX"].ToString();
                TextBox26.Text = gvrow["ICU_GDMIN"].ToString();
                TextBox27.Text = gvrow["ICU_GDMAX"].ToString();
                TextBox94.Text = gvrow["SURGEONFEE_MIN"].ToString();
                TextBox95.Text = gvrow["SURGEONFEE_MAX"].ToString();
                TextBox12.Text = gvrow["SURGEONFEE_GAMIN"].ToString();
                TextBox13.Text = gvrow["SURGEONFEE_GAMAX"].ToString();
                TextBox28.Text = gvrow["SURGEONFEE_GBMIN"].ToString();
                TextBox29.Text = gvrow["SURGEONFEE_GBMAX"].ToString();
                TextBox30.Text = gvrow["SURGEONFEE_GCMIN"].ToString();
                TextBox31.Text = gvrow["SURGEONFEE_GCMAX"].ToString();
                TextBox32.Text = gvrow["SURGEONFEE_GDMIN"].ToString();
                TextBox33.Text = gvrow["SURGEONFEE_GDMAX"].ToString();
                TextBox96.Text = gvrow["DOCFEE_MIN"].ToString();
                TextBox97.Text = gvrow["DOCFEE_MAX"].ToString();
                TextBox50.Text = gvrow["DOCFEE_GAMIN"].ToString();
                TextBox51.Text = gvrow["DOCFEE_GAMAX"].ToString();
                TextBox52.Text = gvrow["DOCFEE_GBMIN"].ToString();
                TextBox53.Text = gvrow["DOCFEE_GBMAX"].ToString();
                TextBox54.Text = gvrow["DOCFEE_GCMIN"].ToString();
                TextBox55.Text = gvrow["DOCFEE_GCMAX"].ToString();
                TextBox56.Text = gvrow["DOCFEE_GDMIN"].ToString();
                TextBox57.Text = gvrow["DOCFEE_GDMAX"].ToString();
                TextBox98.Text = gvrow["NURSEFEE_MIN"].ToString();
                TextBox99.Text = gvrow["NURSEFEE_MAX"].ToString();
                TextBox34.Text = gvrow["NURSEFEE_GAMIN"].ToString();
                TextBox35.Text = gvrow["NURSEFEE_GAMAX"].ToString();
                TextBox36.Text = gvrow["NURSEFEE_GBMIN"].ToString();
                TextBox37.Text = gvrow["NURSEFEE_GBMAX"].ToString();
                TextBox38.Text = gvrow["NURSEFEE_GCMIN"].ToString();
                TextBox39.Text = gvrow["NURSEFEE_GCMAX"].ToString();
                TextBox40.Text = gvrow["NURSEFEE_GDMIN"].ToString();
                TextBox41.Text = gvrow["NURSEFEE_GDMAX"].ToString();
                TextBox100.Text = gvrow["PHARMA_MIN"].ToString();
                TextBox101.Text = gvrow["PHARMA_MAX"].ToString();
                TextBox42.Text = gvrow["PHARMA_GAMIN"].ToString();
                TextBox43.Text = gvrow["PHARMA_GAMAX"].ToString();
                TextBox44.Text = gvrow["PHARMA_GBMIN"].ToString();
                TextBox45.Text = gvrow["PHARMA_GBMAX"].ToString();
                TextBox46.Text = gvrow["PHARMA_GCMIN"].ToString();
                TextBox47.Text = gvrow["PHARMA_GCMAX"].ToString();
                TextBox48.Text = gvrow["PHARMA_GDMIN"].ToString();
                TextBox49.Text = gvrow["PHARMA_GDMAX"].ToString();
                TextBox102.Text = gvrow["LAB_MIN"].ToString();
                TextBox103.Text = gvrow["LAB_MAX"].ToString();
                TextBox58.Text = gvrow["LAB_GAMIN"].ToString();
                TextBox59.Text = gvrow["LAB_GAMAX"].ToString();
                TextBox60.Text = gvrow["LAB_GBMIN"].ToString();
                TextBox61.Text = gvrow["LAB_GBMAX"].ToString();
                TextBox62.Text = gvrow["LAB_GCMIN"].ToString();
                TextBox63.Text = gvrow["LAB_GCMAX"].ToString();
                TextBox64.Text = gvrow["LAB_GDMIN"].ToString();
                TextBox65.Text = gvrow["LAB_GDMAX"].ToString();
                TextBox104.Text = gvrow["IMPLANT_MIN"].ToString();
                TextBox105.Text = gvrow["IMPLANT_MAX"].ToString();
                TextBox66.Text = gvrow["IMPLANT_GAMIN"].ToString();
                TextBox67.Text = gvrow["IMPLANT_GAMAX"].ToString();
                TextBox68.Text = gvrow["IMPLANT_GBMIN"].ToString();
                TextBox69.Text = gvrow["IMPLANT_GBMAX"].ToString();
                TextBox70.Text = gvrow["IMPLANT_GCMIN"].ToString();
                TextBox71.Text = gvrow["IMPLANT_GCMAX"].ToString();
                TextBox72.Text = gvrow["IMPLANT_GDMIN"].ToString();
                TextBox73.Text = gvrow["IMPLANT_GDMAX"].ToString();
                TextBox106.Text = gvrow["OT_MIN"].ToString();
                TextBox107.Text = gvrow["OT_MAX"].ToString();
                TextBox74.Text = gvrow["OT_GAMIN"].ToString();
                TextBox83.Text = gvrow["OT_GAMAX"].ToString();
                TextBox84.Text = gvrow["OT_GBMIN"].ToString();
                TextBox85.Text = gvrow["OT_GBMAX"].ToString();
                TextBox86.Text = gvrow["OT_GCMIN"].ToString();
                TextBox87.Text = gvrow["OT_GCMAX"].ToString();
                TextBox88.Text = gvrow["OT_GDMIN"].ToString();
                TextBox89.Text = gvrow["OT_GDMAX"].ToString();
                TextBox108.Text = gvrow["DIALYSIS_MIN"].ToString();
                TextBox109.Text = gvrow["DIALYSIS_MAX"].ToString();
                TextBox75.Text = gvrow["DIALYSIS_GAMIN"].ToString();
                TextBox76.Text = gvrow["DIALYSIS_GAMAX"].ToString();
                TextBox77.Text = gvrow["DIALYSIS_GBMIN"].ToString();
                TextBox78.Text = gvrow["DIALYSIS_GBMAX"].ToString();
                TextBox79.Text = gvrow["DIALYSIS_GCMIN"].ToString();
                TextBox80.Text = gvrow["DIALYSIS_GCMAX"].ToString();
                TextBox81.Text = gvrow["DIALYSIS_GDMIN"].ToString();
                TextBox82.Text = gvrow["DIALYSIS_GDMAX"].ToString();

                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('setFocustoTxt()',300);", true);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (dt != null){ dt.Dispose(); }
            ICDBAL = null;
        }
    }

    protected void GV1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;

        try
        {
            string cachkey = "ICDPCSRULES" + Session.SessionID;
            if (Cache[cachkey] == null)
            {
                FillIC10PCS();
            }
            dt = new DataTable();
            dt = (DataTable)Cache[cachkey];
            GV1.PageIndex = e.NewPageIndex;
            GV1.DataSource = dt;
            GV1.DataBind();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();

        }
        finally 
        {
            if (dt != null) { dt.Dispose(); }
        }
    }
#endregion

    #region private methods
    private void FillIC10PCS()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userRole = Session["userrole"].ToString().Trim();
        string sql = "";
        bool flag = false;
        DataTable columnDt = null;
        ICDBAL = new ICDPCSRateStayDocICUPharmaValidationBAL();
        try
        {
            columnDt = new DataTable();
            if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
            {
                columnDt = ICDBAL.FillIC10PCS("");
            }
            else
            {
                flag = true;
                columnDt = ICDBAL.FillIC10PCS(entitycode);
            }

            string cachkey = "ICDPCSRULES" + Session.SessionID;
            Cache.Insert(cachkey, columnDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
            GV1.DataSource = columnDt;
            GV1.DataBind();
            if (columnDt.Rows.Count < 0)
            {
                Lblmsg.Text = "There is no Item to Show";
            }
        }
        finally
        {
            ICDBAL = null;
            if (columnDt != null) { columnDt.Dispose(); }
        }
    }

    private void ResetFields()
    {
        TextBox[] BillAmnt = new TextBox[] { TextBox1, TextBox2, TextBox3, TextBox4, TextBox5, TextBox6, TextBox7, TextBox8, TextBox10, TextBox11, TextBox12, TextBox13, TextBox14, TextBox15, TextBox16, TextBox17, TextBox18, TextBox19, TextBox20, TextBox21, TextBox22, TextBox23, TextBox24, TextBox25, TextBox26, TextBox27, TextBox28, TextBox29, TextBox30, TextBox31, TextBox32, TextBox33, TextBox34, TextBox35, TextBox36, TextBox37, TextBox38, TextBox39, TextBox40, TextBox41, TextBox42, TextBox43, TextBox44, TextBox45, TextBox46, TextBox47, TextBox48, TextBox49, TextBox50, TextBox51, TextBox52, TextBox53, TextBox54, TextBox55, TextBox56, TextBox57, TextBox58, TextBox59, TextBox60, TextBox61, TextBox62, TextBox63, TextBox64, TextBox65, TextBox66, TextBox67, TextBox68, TextBox69, TextBox70, TextBox71, TextBox72, TextBox73, TextBox74, TextBox75, TextBox76, TextBox77, TextBox78, TextBox79, TextBox80, TextBox81, TextBox82, TextBox83, TextBox84, TextBox85, TextBox86, TextBox87, TextBox88, TextBox89 };
        TextBox[] floatamnt = new TextBox[] { TextBox90, TextBox91, TextBox92, TextBox93, TextBox94, TextBox95, TextBox96, TextBox97, TextBox98, TextBox99, TextBox100, TextBox101, TextBox102, TextBox103, TextBox104, TextBox105, TextBox106, TextBox107, TextBox108, TextBox109, TextBox110, TxtMinDays, TextBox9 };
        for (int i = 0; i < BillAmnt.Length; i++)
        {
            BillAmnt[i].Text = "";
        }
        for (int i = 0; i < floatamnt.Length; i++)
        {
            floatamnt[i].Text = "";
        }
    }

    private bool FinalValidation()
    {
        string cachkey = "ICDPCSRULES" + Session.SessionID;
        if (Cache[cachkey] == null)
        {
            FillIC10PCS();
        }
        DataTable dt = null;
        dt = (DataTable)Cache[cachkey];

        TextBox[] BillAmnt = new TextBox[] { TextBox1, TextBox2, TextBox3, TextBox4, TextBox5, TextBox6, TextBox7, TextBox8, TextBox10, TextBox11, TextBox12, TextBox13, TextBox14, TextBox15, TextBox16, TextBox17, TextBox18, TextBox19, TextBox20, TextBox21, TextBox22, TextBox23, TextBox24, TextBox25, TextBox26, TextBox27, TextBox28, TextBox29, TextBox30, TextBox31, TextBox32, TextBox33, TextBox34, TextBox35, TextBox36, TextBox37, TextBox38, TextBox39, TextBox40, TextBox41, TextBox42, TextBox43, TextBox44, TextBox45, TextBox46, TextBox47, TextBox48, TextBox49, TextBox50, TextBox51, TextBox52, TextBox53, TextBox54, TextBox55, TextBox56, TextBox57, TextBox58, TextBox59, TextBox60, TextBox61, TextBox62, TextBox63, TextBox64, TextBox65, TextBox66, TextBox67, TextBox68, TextBox69, TextBox70, TextBox71, TextBox72, TextBox73, TextBox74, TextBox75, TextBox76, TextBox77, TextBox78, TextBox79, TextBox80, TextBox81, TextBox82, TextBox83, TextBox84, TextBox85, TextBox86, TextBox87, TextBox88, TextBox89 };
        TextBox[] floatamnt = new TextBox[] { TextBox90, TextBox91, TextBox92, TextBox93, TextBox94, TextBox95, TextBox96, TextBox97, TextBox98, TextBox99, TextBox100, TextBox101, TextBox102, TextBox103, TextBox104, TextBox105, TextBox106, TextBox107, TextBox108, TextBox109, TextBox110, TxtMinDays, TextBox9 };
        TextBox[] RoomRent = new TextBox[] { TextBox90, TextBox91, TextBox14, TextBox15};
        TextBox[] DoctorFees = new TextBox[] { TextBox96, TextBox97, TextBox50, TextBox51};
        TextBox[] Nursing = new TextBox[] { TextBox98, TextBox99, TextBox34, TextBox35};
        TextBox[] Pharmacy = new TextBox[] { TextBox100, TextBox101, TextBox42, TextBox43};
        TextBox[] Lab = new TextBox[]{TextBox102, TextBox103, TextBox58, TextBox59};

        long result1;
        double result = 0;
        if (ddlTPA.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Payer.";
            return false;
        }
        else if (TxtCPT1.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter ICD PCS or Package Name.";
            return false;
        }
        for (int i = 0; i < BillAmnt.Length; i++)
        {
            if (BillAmnt[i].Text.Trim().Length > 0)
            {
                if (!double.TryParse(BillAmnt[i].Text.Trim(), out result))
                {
                    Lblmsg.Text = "Enter valid Amount in numbers " + BillAmnt[i].Text.Trim() + ".";
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter valid Amount in numbers " + BillAmnt[i].Text.Trim() + ".');", true);
                    return false;
                }
            }
        }
        for (int i = 0; i < floatamnt.Length; i++)
        {
            if (floatamnt[i].Text.Trim().Length > 0)
            {
                if (!Double.TryParse(floatamnt[i].Text.Trim(), out result))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter valid Amount in numbers " + floatamnt[i].Text.Trim() + ".');", true);
                    return false;
                }
            }
        }
        for (int i = 0; i < RoomRent.Length; i = i + 2)
        {
            if ((RoomRent[i].Text.Trim().Length < 1) || (RoomRent[i + 1].Text.Trim().Length < 1))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Room Rent Charges/Day.');", true);
                return false;
            }
            else
            {
                if ((float.Parse(RoomRent[i].Text.Trim())) > (float.Parse(RoomRent[i + 1].Text.Trim())))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter  RoomRent Grade Upper value should be greater than  RoomRent Grade Lower value.');", true);
                    return false;
                }
            }
        }

        for (int j = 0; j < DoctorFees.Length; j = j + 2)
        {
            if ((DoctorFees[j].Text.Trim().Length < 1) || (DoctorFees[j + 1].Text.Trim().Length < 1))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Doctor Fees.');", true);
                return false;
            }
            else
            {
                if ((float.Parse(DoctorFees[j].Text.Trim())) > (float.Parse(DoctorFees[j + 1].Text.Trim())))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter  Doctor Fees Upper value should be greater than  Doctor Fees Lower value.');", true);
                    return false;
                }
            }
        }
        for (int i = 0; i < Nursing.Length; i = i + 2)
        {
            if ((Nursing[i].Text.Trim().Length < 1) || (Nursing[i + 1].Text.Trim().Length < 1))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Nursing Charges/Day.');", true);
                return false;
            }
            else
            {
                if ((float.Parse(Nursing[i].Text.Trim())) > (float.Parse(Nursing[i + 1].Text.Trim())))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter  Nursing Charges Upper value should be greater than  Nursing Charges Lower value.');", true);
                    return false;
                }
            }
        }

        for (int i = 0; i < Pharmacy.Length; i = i + 2)
        {
            if ((Pharmacy[i].Text.Trim().Length < 1) || (Pharmacy[i + 1].Text.Trim().Length < 1))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Pharmacy Charges.');", true);
                return false;
            }
            else
            {
                if ((float.Parse(Pharmacy[i].Text.Trim())) > (float.Parse(Pharmacy[i + 1].Text.Trim())))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter  Pharmacy Charges Upper value should be greater than  Pharmacy Charges Lower value.');", true);
                    return false;
                }
            }
        }
        for (int i = 0; i < Lab.Length; i = i + 2)
        {
            if ((Lab[i].Text.Trim().Length < 1) || (Lab[i + 1].Text.Trim().Length < 1))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Investigation/Lab Charges.');", true);
                return false;
            }
            else
            {
                if ((float.Parse(Lab[i].Text.Trim())) > (float.Parse(Lab[i + 1].Text.Trim())))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter  Investigation/Lab Charges Upper value should be greater than  Investigation/Lab Charges Lower value.');", true);
                    return false;
                }
            }
        }
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {
                if (BTNUpdate.Text == "Save")
                {
                    if ((Convert.ToString(dr["ENTITYCODE"]) == ddlTPA.SelectedItem.Value.Trim()) && (Convert.ToString(dr["PROVIDERCITY"]) == DdlCity.SelectedItem.Text) && (Convert.ToString(dr["GENDER"]) == ddlsex.SelectedItem.Text) && (Convert.ToString(dr["AGEGROUP"]) == DdlAgeGroup.SelectedItem.Text) && (Convert.ToString(dr["PKGICDCODE"]) == TxtHidRebind.Value.Trim()))
                    {
                        Lblmsg.Text = "Treatment Package Validation/Alerts Rules already Added.";
                        return false;
                    }
                }
            }
        }
        return true;
    }
  
    #endregion
}
