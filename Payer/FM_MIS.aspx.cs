using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Configuration;
using System.Threading;
using System.Globalization;

public partial class Payer_FM_MIS : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    int CacheExp = 5;
    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelperBAL = null;
    EntityMemberDistrictBAL objEntityMemberDistrictBAL = null;
    MemberClaimEPaymentBAL objMemberClaimEPaymentBAL = null;
    ZoneBAL objZoneBAL = null;
    HelperUI objHelperUI=null;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    #endregion

    #region PRIVATE METHODS

    public void getAffHospitals()
    {
        string entitycode = "";
        string entitytype = "";
        string keyEntityCodeCahe = "";
        DataTable getAffHospDT = null;

        try
        {
            objNewEntityBAL = new NewEntityBAL();
            entitycode = Convert.ToString(Session["entitycode"]);
            entitytype = Convert.ToString(Session["entitytype"]);
            keyEntityCodeCahe = entitycode + "_AFF";
            getAffHospDT = new DataTable();
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffHospDT = objNewEntityBAL.GetAffHospitals(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffHospDT;
            DdlProvider.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "  All ");
        }
        finally
        {
            if (getAffHospDT != null) getAffHospDT.Dispose();
        }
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
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
        }
    }

    public void getTPAZOne()
    {
        string entitycode = "";
        string entitytype = "";
        DataTable zonedt = null;
        try
        {
            objZoneBAL = new ZoneBAL();
            entitycode = Convert.ToString(Session["entitycode"]);
            entitytype = Convert.ToString(Session["entitytype"]);
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            if (entitycode.Contains("CGHS"))
            {
                DDLtpaZone.Items.Insert(i, "Select CGHS Dispensary");
                DDLtpaZone.Items[i].Value = "0";
            }
            else if (entitycode.Contains("ECHS"))
            {
                DDLtpaZone.Items.Insert(i, "Select ECHS Polyclinics");
                DDLtpaZone.Items[i].Value = "0";
            }
            else
            {
                DDLtpaZone.Items.Insert(i, "Select Payer Zone");
                DDLtpaZone.Items[i].Value = "0";
            }
            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(entitycode))
                {
                    flag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DDLtpaZone.Items.Insert(i + 1, Zonename[i]);
                        DDLtpaZone.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
            if (!flag)
            {
                if (Application["TPAZONE"] == null)
                {
                    Application["TPAZONE"] = objZoneBAL.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataBind();
                DDLtpaZone.Items.Insert(0, "Select Payer Zone");
            }
        }
        finally
        {
            if (zonedt != null) zonedt.Dispose();
        }
    }

    private string ValidateDates()
    {
        string msg = "";
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        objHelperUI = new HelperUI();
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
            if (objHelperUI.IsDate(calender1, calender2))
            {
                msg = "This is the report between " + calender1 + " and " + calender2 + "";
                return msg;
            }
            else
            {
                msg = " Please Select Valid Date Format !!";
            }
        }
        else
        {
            msg = " This is the default 15 days report !!";
            return msg;
        }
        return msg;
    }

    private void GenerateMIS()
    {
        string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
        string userid = Convert.ToString(Session["userid"]);
        DataTable gdt = null;
        string condition = "";
        string query = "";
        string provider = "";
        string TPAZone = "";
        string status = "";
        string district = "";
        string entitycode = "";
        string entitytype = "";
        string calender1 = "";
        string calender2 = "";
        string cachkey = "";
		string reqtype = "";
        try
        {
            objMemberClaimEPaymentBAL = new MemberClaimEPaymentBAL();
            gdt = new DataTable();
            entitycode = Convert.ToString(Session["entitycode"]);
            entitytype = Convert.ToString(Session["entitytype"]);
	    reqtype = Convert.ToString(ViewState["reqtype"]);

            if (txtFromDate.Value.Trim().Length > 0)
            {
                string dformat = "dd/MM/yyyy";
                DateTime dDate;
                if (DateTime.TryParseExact(txtFromDate.Value.Trim(), dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
                {
                }
                else
                {
                    Lblmsg.Text = "From Date format is wrong";
                    return;
                }
            }
            if (txtToDate.Value.Trim().Length > 0)
            {
                string dformat = "dd/MM/yyyy";
                DateTime dDate;
                if (DateTime.TryParseExact(txtToDate.Value.Trim(), dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
                {
                }
                else
                {
                    Lblmsg.Text = "To Date format is wrong";
                    return;
                }
            }

            Lblmsg.Text = ValidateDates();
            calender1 = txtFromDate.Value.Trim();
            calender2 = txtToDate.Value.Trim();
            bool flage = false;
            string userrole = Convert.ToString(Session["userrole"]);
            if (DdlProvider.SelectedIndex > 0)
            {
                provider = DdlProvider.SelectedValue.Trim();
            }
            if (DDLtpaZone.SelectedIndex > 0)
            {
                TPAZone = DDLtpaZone.Text.Trim();
            }
            if (DdlStatus.SelectedIndex > 0)
            {
                status = DdlStatus.Text.Trim();
            }
            if (entitytype == "T")
            {
                if (DdlDistrict.SelectedIndex > 0)
                {
                    district = DdlDistrict.SelectedItem.Text.Trim();
                }
            }
            
            //Commented by Nithya on 15/04/2014 - followup tab
            //if (reqtype.Equals("highend"))
            //{
            //    gdt = objMemberClaimEPaymentBAL.GenerateHighEndMIS(entitycode, entitytype, provider, TPAZone, status, district, calender1, calender2, UserZoneGroupAffEnable, userid);
            //}
            //else
            //{
            //    gdt = objMemberClaimEPaymentBAL.GenerateMIS(entitycode, entitytype, provider, TPAZone, status, district, calender1, calender2, UserZoneGroupAffEnable, userid);
            //}
            //END
            
            //Added by Nithya on 15/04/2014 - followup tab
            string reportType = Request.QueryString["reqtype"] != null ? Request.QueryString["reqtype"].ToString() : string.Empty;
            //gdt = objMemberClaimEPaymentBAL.GenerateMIS(entitycode, entitytype, provider, TPAZone, status, district, calender1, calender2, UserZoneGroupAffEnable, userid, reportType, userrole);
            //END

            //Added by Nithya on 10/04/2018 - convert to procedure
            if (entitytype == "H")
            {
                entitycode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedItem.Value.ToString() : string.Empty;
                provider = Session["entitycode"].ToString();
            }
            else
            {
                entitycode = Session["entitycode"].ToString();
                provider = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedItem.Value.ToString() : string.Empty;
            }
            gdt = objMemberClaimEPaymentBAL.GeneratePaymentMis(reportType, entitytype, entitycode, provider, district, TPAZone, status, UserZoneGroupAffEnable, userid, userrole, calender1, calender2);

            cachkey = "FM_MIS" + Session.SessionID;
            Cache.Insert(cachkey, gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no data to display !!"; ;
            }
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GenerateMIS ->  " + userid + "->" + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if(gdt != null) gdt.Dispose();
        }
    }

    private void ResetGenerateMIS()
    {
        string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
        string userid = Convert.ToString(Session["userid"]);
        DataTable gdt = null;
        string condition = "";
        string query = "";
        string provider = "";
        string TPAZone = "";
        string status = "";
        string district = "";
        string entitycode = "";
        string entitytype = "";
        string calender1 = "";
        string calender2 = "";
        string cachkey = "";
        try
        {
            objMemberClaimEPaymentBAL = new MemberClaimEPaymentBAL();
            gdt = new DataTable();
            entitycode = Convert.ToString(Session["entitycode"]);
            entitytype = Convert.ToString(Session["entitytype"]);
            Lblmsg.Text = ValidateDates();
            calender1 = txtFromDate.Value.Trim();
            calender2 = txtToDate.Value.Trim();
            bool flage = false;
            if (DdlProvider.SelectedIndex > 0)
            {
                provider = DdlProvider.SelectedValue.Trim();
            }
            if (DDLtpaZone.SelectedIndex > 0)
            {
                TPAZone = DDLtpaZone.Text.Trim();
            }
            if (DdlStatus.SelectedIndex > 0)
            {
                status = DdlStatus.Text.Trim();
            }
            if (entitytype == "T")
            {
                if (DdlDistrict.SelectedIndex > 0)
                {
                    district = DdlDistrict.Text.Trim();
                }
            }
            gdt = objMemberClaimEPaymentBAL.ResetGenerateMIS(entitycode, entitytype, provider, TPAZone, status, district, calender1, calender2, UserZoneGroupAffEnable, userid);
 //cachkey = "RESET_FM_MIS" + Session.SessionID;

            cachkey = "FM_MIS" + Session.SessionID;
            Cache.Insert(cachkey, gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no data to display !!"; ;
            }
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ResetGenerateMIS ->  "  + userid + "->" + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (gdt != null) gdt.Dispose();
        }
    }

    private void GenerateDeductionMIS()
    {
        string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
        string userid = Convert.ToString(Session["userid"]);
        DataTable gdt = null;
        string condition = "";
        string query = "";
        string provider = "";
        string TPAZone = "";
        string status = "";
        string district = "";
        string entitycode = "";
        string entitytype = "";
        string calender1 = "";
        string calender2 = "";
        string cachkey = "";
        try
        {
            objMemberClaimEPaymentBAL = new MemberClaimEPaymentBAL();
            gdt = new DataTable();
            entitycode = Convert.ToString(Session["entitycode"]);
            entitytype = Convert.ToString(Session["entitytype"]);
            Lblmsg.Text = ValidateDates();
            calender1 = txtFromDate.Value.Trim();
            calender2 = txtToDate.Value.Trim();
            bool flage = false;
            if (DdlProvider.SelectedIndex > 0)
            {
                provider = DdlProvider.SelectedValue.Trim();
            }
            if (DDLtpaZone.SelectedIndex > 0)
            {
                TPAZone = DDLtpaZone.Text.Trim();
            }
            if (DdlStatus.SelectedIndex > 0)
            {
                status = DdlStatus.Text.Trim();
            }
            if (entitytype == "T")
            {
                if (DdlDistrict.SelectedIndex > 0)
                {
                    district = DdlDistrict.Text.Trim();
                }
            }
            gdt = objMemberClaimEPaymentBAL.GenerateDeductionMIS(entitycode, entitytype, provider, TPAZone, status, district, calender1, calender2, UserZoneGroupAffEnable, userid);
            cachkey = "FM_MIS" + Session.SessionID;
            Cache.Insert(cachkey, gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no data to display !!"; ;
            }
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GenerateDeductionMIS ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (gdt != null) gdt.Dispose();
        }
    }
    
#endregion

    #region EVENT FUNCTIONS

    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;

        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                Lblmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "FM_MIS";
                MisGridView.DataSourceID = "ObjectDataSource1";
                string entitytype = Convert.ToString(Session["entitytype"]);
                string entitycode = Convert.ToString(Session["entitycode"]);
				string requesttype = "";
                if (!IsPostBack)
                {
                    if (Request.QueryString["reqtype"] != null)
                    {
                        requesttype = Convert.ToString(Request.QueryString["reqtype"]);
                        ViewState["reqtype"] = requesttype;
                    }
                    switch (entitytype)
                    {
                        case "H":
                            LblPayerProvider.Text = "TPA/Payer";
                            FillTpaDdl();
                            MisGridView.Columns[2].HeaderText = "Payer";
                            MisGridView.Columns[20].Visible = false;
                            MisGridView.Columns[21].Visible = false;
                            break;
                        case "T":
                            getAffHospitals();
                            LblPayerProvider.Text = "Hospital"; 
                    //        distid.Visible = true;
                    //        string cachekey = "EntityDistrict_" + entitycode;
                    //        if (Cache[cachekey] == null)
                    //        {
                    //            objEntityMemberDistrictBAL = new EntityMemberDistrictBAL();
                    //            objEntityMemberDistrictBAL.GetEntityDistrict(entitycode);
                    //        }

                    //        dt = new DataTable();
                    //        dt = (DataTable)Cache[cachekey];
                    //        DdlDistrict.DataSource = dt;
                    //        DdlDistrict.DataTextField = Convert.ToString(dt.Columns[0]);
                    //        DdlDistrict.DataValueField = Convert.ToString(dt.Columns[0]);
                    //        DdlDistrict.DataBind();
                    //        DdlDistrict.Items.Insert(0, "Select District");
                    //        DdlDistrict.Items[0].Value = "0";
                            break;
                    }
                    string cachkey = "FM_MIS" + Session.SessionID;
                    if (Cache[cachkey] != null)
                    {
                        Cache.Remove(cachkey);
                    }
                    ExcelImageBtn.Attributes.Add("OnClick", "javascript:return ValidateAppTypeSelORNot('btnexcel');");
                    getAffHospitals();
                    getTPAZOne();
                    objHelperBAL = new HelperBAL();
                    DdlDistrict.Items.AddRange(objHelperBAL.GetCity());
                    DdlStatus.Items.AddRange(objHelperBAL.GetFMStatus());
                }
                  string userRole = Session["userRole"].ToString();
                  if (userRole.Contains("PreAuthorizer"))
                  {
                      MisGridView.Columns[12].Visible = false;
                      //MisGridView.Columns[12].Visible = false;
                      MisGridView.Columns[13].Visible = false;
                      MisGridView.Columns[14].Visible = false;
                      MisGridView.Columns[15].Visible = false;
                      MisGridView.Columns[16].Visible = false;
                      MisGridView.Columns[17].Visible = false;
                      MisGridView.Columns[18].Visible = false;
                  }
                                    else if (userRole.Equals("FinanceManager"))
                  {
                      MisGridView.Columns[1].Visible = false;
                  }
				  else if (userRole.Equals("Viewer"))
                  {
                      MisGridView.Columns[1].Visible = false;
                      BtnresetMis.Visible = false;
                      //BtnDeductnMIS.Visible = false;
                  }
            }
            string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
            if (UserZoneGroupAffEnable == "Y")
            {
                int count = Convert.ToInt16(Session["UserZoneGroupCount"].ToString());
                if (count == 0)
                {
                    Lblmsg.Text = "You are not affiliated to any of the Zones. You'll have limited access to the platform. Please contact your Manager...";
                }
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void BTNMIS_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                MisGridView.Columns[1].Visible = false;
                MisGridView.Columns[9].Visible = false; //changes done by Nithya on 25/6/2014
                MisGridView.Columns[10].Visible = true;
                MisGridView.Columns[11].Visible = true;
                MisGridView.Columns[12].Visible = false;
                string userRole = Session["userRole"].ToString();
                if (userRole.Equals("FinanceManager"))
                {
                    MisGridView.Columns[1].Visible = false;
                }
                GenerateMIS();
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNMIS_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNMIS_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BtnresetMis_Click(object sender, EventArgs e)
    {
        DataTable oDt = null;
        DataTable soDt = null;
        string entitytype = "";
        string cachkey = "";
        string strBody = "";
        try
        {
            cachkey = "RESET_FM_MIS" + Session.SessionID;
            entitytype = Session["entitytype"].ToString();
            objHelperBAL = new HelperBAL();
            //if (Cache[cachkey] == null)
            //{
                ResetGenerateMIS();
            //}
                oDt = new DataTable();
            soDt = (DataTable)Cache[cachkey];
            oDt = soDt.Copy();
           // oDt.Columns["prerefno"].ColumnName = "Ref Id";
            oDt.Columns["REFNO"].ColumnName = "Resettle Ref Id";
            oDt.Columns["PR_NAME"].ColumnName = "Patient";
            if (entitytype == "H")
            {
                oDt.Columns["ENTITYNAME"].ColumnName = "Payer";
            }
            else
            {
                oDt.Columns["ENTITYNAME"].ColumnName = "Hospital";
            }
            oDt.Columns["TPAZONE"].ColumnName = "Zone";
            oDt.Columns["PR_TPAID"].ColumnName = "Patient Payer Id";
            oDt.Columns["BILLTOT"].ColumnName = "Bill Amt.";
            oDt.Columns["CLAIMAPPAMOUNT"].ColumnName = "App. Amt.";
            oDt.Columns["CLAIMPROTIME1"].ColumnName = "Claim Process Time";
            oDt.Columns["CREATIONTIME1"].ColumnName = "EFT Creation Time";
            oDt.Columns["CREATEDBY"].ColumnName = "EFT Created By";
            oDt.Columns["CONFIRMBY"].ColumnName = "Payment Confirmed By";
            oDt.Columns["CONFIRMTIME1"].ColumnName = "Payment Confirmation Time";
            oDt.Columns["banktrnid"].ColumnName = "Bank EFT Ref Id.";   
            oDt.Columns["STATUS"].ColumnName = "Status";
            oDt.Columns["CLAIMSTATUS"].ColumnName = "ClaimStatus";
            oDt.Columns["timediff"].ColumnName = "TAT";
            oDt.Columns.Remove("CLAIMPROTIME");
            oDt.Columns.Remove("HOSPCODE");
            oDt.Columns.Remove("EFTFILEID");
            oDt.Columns.Remove("CREATIONTIME");
            oDt.Columns.Remove("CONFIRMTIME");
            oDt.Columns.Remove("TPACODE");
            oDt.Columns.Remove("timediff1");
            oDt.Columns.Remove("PR_TPACODE");
            oDt.Columns.Remove("PRID");
            oDt.Columns.Remove("claimtype");
            oDt.Columns.Remove("CITY");
            strBody = objHelperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=FM_MISReport.xls");
            Response.Write(strBody);
            Response.End();          
        } 
        finally
        {
            if (oDt != null) oDt.Dispose();
            if (soDt != null) soDt.Dispose();
        }
    }

    protected void MisGridView_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        string cachkey = "";
        try
        {
            cachkey = "FM_MIS" + Session.SessionID;
            if (Cache[cachkey] == null)
            {
                GenerateMIS();
            }
            dt = (DataTable)Cache[cachkey];
            MisGridView.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("MisGridView_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("MisGridView_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        DataTable oDt = null;
        DataTable soDt = null;
        string entitytype = "";
        string cachkey = "";
        string strBody = "";
        try
        {
            cachkey = "FM_MIS" + Session.SessionID;
            entitytype = Session["entitytype"].ToString();
            objHelperBAL = new HelperBAL();
            if (Cache[cachkey] == null)
            {
                GenerateMIS();
            }
            soDt = (DataTable)Cache[cachkey];
            oDt = soDt.Copy();
            oDt.Columns["REFNO"].ColumnName = "Ref Id";
            oDt.Columns["PR_NAME"].ColumnName = "Patient";
            if (entitytype == "H")
            {
                if (oDt.Columns.Contains("ENTITYNAME"))
                    oDt.Columns["ENTITYNAME"].ColumnName = "Payer";
                if (oDt.Columns.Contains("HOSPNAME"))
                    oDt.Columns.Remove("HOSPNAME");

                oDt.Columns.Remove("CREATEDBY");
                oDt.Columns.Remove("CONFIRMBY");
                oDt.Columns.Remove("PKGNAME_CODE");
                oDt.Columns.Remove("PACKAGE_RATE1");
                oDt.Columns.Remove("PACKAGE_PROC2");
                oDt.Columns.Remove("PACKAGE_RATE2");
                oDt.Columns.Remove("PACKAGE_PROC3");
                oDt.Columns.Remove("PACKAGE_RATE3");
                oDt.Columns.Remove("PACKAGE_PROC4");
                oDt.Columns.Remove("PACKAGE_RATE4");
                oDt.Columns.Remove("PACKAGE_PROC5");
                oDt.Columns.Remove("PACKAGE_RATE5");
            }
            else
            {
                if (oDt.Columns.Contains("HOSPNAME"))
                    oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
                if (oDt.Columns.Contains("ENTITYNAME"))
                    oDt.Columns.Remove("ENTITYNAME");

                oDt.Columns["CREATEDBY"].ColumnName = "EFT Created By";
                oDt.Columns["CONFIRMBY"].ColumnName = "Payment Confirmed By";
            }
            oDt.Columns["TPAZONE"].ColumnName = "Zone";
            oDt.Columns["PR_TPAID"].ColumnName = "Patient Payer Id";
            oDt.Columns["BILLTOT"].ColumnName = "Bill Amt.";
            oDt.Columns["CLAIMAPPAMOUNT"].ColumnName = "App. Amt.";
            oDt.Columns["CLAIMPROTIME1"].ColumnName = "Claim Process Time";
            oDt.Columns["CREATIONTIME1"].ColumnName = "EFT Creation Time";
            oDt.Columns["CONFIRMTIME1"].ColumnName = "Payment Confirmation Time";
            oDt.Columns["banktrnid"].ColumnName = "Bank EFT Ref Id.";            
            oDt.Columns["STATUS"].ColumnName = "Status";
            oDt.Columns["CLAIMSTATUS"].ColumnName = "ClaimStatus";
            oDt.Columns["CLAIMPROCESSFEE"].ColumnName = "Claim Process Fee";
            oDt.Columns["OTHER_DEDUCTION_AMT"].ColumnName = "Corpus Fund";
            oDt.Columns["timediff"].ColumnName = "TAT";
            oDt.Columns.Remove("CLAIMPROTIME");
            oDt.Columns.Remove("HOSPCODE");
            oDt.Columns.Remove("EFTFILEID");
            oDt.Columns.Remove("CREATIONTIME");
            oDt.Columns.Remove("CONFIRMTIME");
            oDt.Columns.Remove("TPACODE");
            oDt.Columns.Remove("timediff1");
            oDt.Columns.Remove("PR_TPACODE");
            oDt.Columns.Remove("PRID");
            oDt.Columns.Remove("claimtype");
            oDt.Columns.Remove("CITY");
            strBody = objHelperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=FM_MISReport.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (oDt != null) oDt.Dispose();
            if (soDt != null) soDt.Dispose();
        }
    }
    ////protected void BTNChart_Click(object sender, EventArgs e)
    ////{

    ////    string msg = "";
    ////    string sql = "";
    ////    string condition = "";
    ////    string fromdate = txtFromDate.Value.Trim();
    ////    string todate = txtToDate.Value.Trim();
    ////    string dateQuery = ValidateDates();
    ////    string entitycode = Convert.ToString(Session["entitycode"]);
    ////    string entitytype = Convert.ToString(Session["entitytype"]);
    ////    if (DdlProvider.SelectedIndex > 0)
    ////    {
    ////        if (entitytype == "H")
    ////        {
    ////            condition += " AND tpacode=? ";
    ////            msg = " Payer : " + DdlProvider.SelectedItem.Text.Replace("'", "").Replace("&", "and");
    ////        }
    ////        else
    ////        {

    ////            condition += " AND hospcode=? ";
    ////            msg = " Hospital : " + DdlProvider.SelectedItem.Text.Replace("'", "").Replace("&", "and");
    ////        }
    ////    }
    ////    if (DDLtpaZone.SelectedIndex > 0)
    ////    {
    ////        condition += " AND TPAZONE=? ";
    ////        msg += " , Zone  : " + DDLtpaZone.SelectedItem.Text;
    ////    }
    ////    if (DdlStatus.SelectedIndex > 0)
    ////    {
    ////        condition += " AND STATUS=? ";
    ////        msg += " , Status  : " + DdlStatus.SelectedItem.Text;
    ////    }
    ////    if (entitytype == "T")
    ////    {
    ////        if (DdlDistrict.SelectedIndex > 0)
    ////        {
    ////            condition += " AND MEMB_DISTRICT=? ";
    ////            msg += " , District  : " + DdlDistrict.SelectedItem.Text;
    ////        }
    ////    }
    ////    if (fromdate.Length == 10 && todate.Length == 10)
    ////    {
    ////        msg = " wise App.Amt for " + msg + " between " + fromdate + " and " + todate;
    ////    }
    ////    else
    ////    {
    ////        msg = " wise App.Amt of  last 100 days " + msg;
    ////    }

    ////    if (entitytype == "H")
    ////    {
    ////        if (DdlProvider.SelectedIndex > 0)
    ////        {
    ////            if ((DdlStatus.SelectedIndex > 0) && (DDLtpaZone.SelectedIndex > 0))
    ////            {
    ////                sql = "SELECT TO_CHAR(CLAIMPROTIME,'MONTH')AS MONTH,SUM(CLAIMAPPAMOUNT)COUNT,MAX(TO_CHAR(CLAIMPROTIME,'MM')) orderdata FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS FROM(SELECT a.*,b.EFTFILEID FROM (SELECT refno,HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM(SELECT a.refno,HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND hospcode=?  )) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)   ORDER BY CLAIMPROTIME DESC )xy LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xy.tpacode=yz.ENTITYCODE AND xy.PR_TPAID=yz.MEMBERID )) WHERE REFNO IS NOT NULL " + condition + " " + dateQuery + "  GROUP BY TO_CHAR(CLAIMPROTIME,'MONTH')";
    ////                msg = " MONTH " + msg;
    ////            }
    ////            else if (DdlStatus.SelectedIndex > 0)
    ////            {
    ////                sql = "SELECT TPAZONE,SUM(CLAIMAPPAMOUNT)COUNT FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS FROM(SELECT a.*,b.EFTFILEID FROM (SELECT REFNO,HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM(SELECT a.REFNO REFNO,HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND hospcode=?  )) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)   ORDER BY CLAIMPROTIME DESC )xy LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xy.tpacode=yz.ENTITYCODE AND xy.PR_TPAID=yz.MEMBERID ))WHERE REFNO IS NOT NULL " + condition + " " + dateQuery + "  GROUP BY TPAZONE";
    ////                msg = " Zone  " + msg;
    ////            }
    ////            else
    ////            {
    ////                sql = " SELECT status,SUM(CLAIMAPPAMOUNT)COUNT FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS FROM(SELECT a.*,b.EFTFILEID FROM (SELECT REFNO,HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM(SELECT a.REFNO REFNO,HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND hospcode=?  )) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)ORDER BY CLAIMPROTIME DESC )xy LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xy.tpacode=yz.ENTITYCODE AND xy.PR_TPAID=yz.MEMBERID ))WHERE REFNO IS NOT NULL " + condition + " " + dateQuery + "  GROUP BY status ";
    ////                msg = " Status " + msg;
    ////            }
    ////        }
    ////        else
    ////        {
    ////            sql = "SELECT MAX(HOSPNAME)HOSPNAME,SUM(CLAIMAPPAMOUNT)COUNT,tpacode FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS FROM(SELECT a.*,b.EFTFILEID FROM (SELECT REFNO,HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM(SELECT a.REFNO REFNO,PR_TPA HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND HOSPCODE=?   )) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) ORDER BY CLAIMPROTIME DESC )xy LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xy.tpacode=yz.ENTITYCODE AND xy.PR_TPAID=yz.MEMBERID ))WHERE REFNO IS NOT NULL " + condition + " " + dateQuery + " GROUP BY tpacode ORDER BY HOSPNAME";
    ////            msg = " Payer " + msg;
    ////        }
    ////    }
    ////    else
    ////    {
    ////        if (DdlProvider.SelectedIndex > 0)
    ////        {
    ////            if ((DdlStatus.SelectedIndex > 0) && (DDLtpaZone.SelectedIndex > 0))
    ////            {
    ////                sql = "SELECT TO_CHAR(CLAIMPROTIME,'MONTH')AS MONTH,SUM(CLAIMAPPAMOUNT)COUNT,MAX(TO_CHAR(CLAIMPROTIME,'MM')) orderdata FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS FROM(SELECT a.*,b.EFTFILEID FROM (SELECT refno,HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM(SELECT a.refno,HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=?  )) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)   ORDER BY CLAIMPROTIME DESC )xy LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xy.tpacode=yz.ENTITYCODE AND xy.PR_TPAID=yz.MEMBERID )) WHERE REFNO IS NOT NULL  " + condition + " " + dateQuery + " GROUP BY TO_CHAR(CLAIMPROTIME,'MONTH') ";
    ////                msg = " MONTH " + msg;
    ////            }
    ////            else if (DdlStatus.SelectedIndex > 0)
    ////            {
    ////                sql = " SELECT TPAZONE,SUM(CLAIMAPPAMOUNT)COUNT FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS FROM(SELECT a.*,b.EFTFILEID FROM (SELECT REFNO,HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM(SELECT a.REFNO REFNO,HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=?  )) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)   ORDER BY CLAIMPROTIME DESC )xy LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xy.tpacode=yz.ENTITYCODE AND xy.PR_TPAID=yz.MEMBERID )) WHERE REFNO IS NOT NULL " + condition + " " + dateQuery + " GROUP BY TPAZONE";
    ////                msg = " Zone  " + msg;
    ////            }
    ////            else
    ////            {
    ////                sql = "SELECT status,SUM(CLAIMAPPAMOUNT)COUNT FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS FROM(SELECT a.*,b.EFTFILEID FROM (SELECT REFNO,HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM(SELECT a.REFNO REFNO,HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=?  )) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)   ORDER BY CLAIMPROTIME DESC ) xy LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xy.tpacode=yz.ENTITYCODE AND xy.PR_TPAID=yz.MEMBERID ))WHERE REFNO IS NOT NULL " + condition + " " + dateQuery + "  GROUP BY status ";
    ////                msg = " Status " + msg;
    ////            }
    ////        }
    ////        else
    ////        {
    ////            sql = "SELECT MAX(HOSPNAME)HOSPNAME,SUM(CLAIMAPPAMOUNT)COUNT,hospcode FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS FROM(SELECT a.*,b.EFTFILEID FROM (SELECT REFNO,HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM(SELECT a.REFNO REFNO,HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )) a  LEFT OUTER JOIN  PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)   ORDER BY CLAIMPROTIME DESC )xy LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xy.tpacode=yz.ENTITYCODE AND xy.PR_TPAID=yz.MEMBERID ))WHERE REFNO IS NOT NULL " + condition + " " + dateQuery + " GROUP BY hospcode ORDER BY HOSPNAME ";
    ////            msg = " Hospital " + msg;
    ////        }
    ////    }
    ////    OleDbCommand piecmd = new OleDbCommand(sql, conn);
    ////    OleDbDataAdapter pieadpt = new OleDbDataAdapter(piecmd);
    ////    # region parameterized code
    ////    piecmd.Parameters.AddWithValue("vTPACODE", entitycode);
    ////    if (DdlProvider.SelectedIndex > 0)
    ////    {
    ////        piecmd.Parameters.AddWithValue("vhospcode", DdlProvider.SelectedValue.Trim());
    ////    }
    ////    if (DDLtpaZone.SelectedIndex > 0)
    ////    {
    ////        piecmd.Parameters.AddWithValue("vtpazone", DDLtpaZone.SelectedItem.Text.Trim());
    ////    }
    ////    if (DdlStatus.SelectedIndex > 0)
    ////    {
    ////        piecmd.Parameters.AddWithValue("vstaus", DdlStatus.SelectedItem.Text.Trim());
    ////    }
    ////    if (entitytype == "T")
    ////    {
    ////        if (DdlDistrict.SelectedIndex > 0)
    ////        {
    ////            piecmd.Parameters.AddWithValue("vDdlDistrict", DdlDistrict.SelectedItem.Text);
    ////        }
    ////    }
    ////    if ((txtFromDate.Value.Trim().Length == 10) && (txtToDate.Value.Trim().Length == 10))
    ////    {
    ////        piecmd.Parameters.AddWithValue("@fromparam", txtFromDate.Value.Trim());
    ////        piecmd.Parameters.AddWithValue("@tillparam", txtToDate.Value.Trim());
    ////    }
    ////    # endregion
    ////    DataTable piedt = new DataTable();
    ////    try
    ////    {
    ////        if (sql.Length > 3)
    ////        {
    ////            pieadpt.Fill(piedt);
    ////        }
    ////        string cachkey = "FM_MISPIECHART" + Session.SessionID;
    ////        Cache.Insert(cachkey, piedt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
    ////        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('FM_MISPIE.aspx?msg=" + msg + "','Form','menubar=2,scrollbars=0,resizable=0,height=500,width=700');", true);
    ////    }
    ////    catch (Exception ex)
    ////    {
    ////        Lblmsg.Text = "There seems to be an Exception !!";
    ////    }
    ////    finally
    ////    {
    ////        piecmd.Dispose();
    ////        pieadpt.Dispose();
    ////        piedt.Dispose();
    ////    }

    ////}

    ////protected void BTNBar_Click(object sender, EventArgs e)
    ////{
    ////    string msg = "";
    ////    string sql = "";
    ////    string condition = "";
    ////    string fromdate = txtFromDate.Value.Trim();
    ////    string todate = txtToDate.Value.Trim();
    ////    string status = DdlStatus.SelectedItem.Text;
    ////    string zone = DDLtpaZone.SelectedItem.Text;
    ////    string hospcode = DdlProvider.SelectedValue.Trim();
    ////    string hospname = DdlProvider.SelectedItem.Text.Trim().Replace("&", "and").Replace("'", "");
    ////    string entitycode = Convert.ToString(Session["entitycode"]);
    ////    string entitytype = Convert.ToString(Session["entitytype"]);
    ////    string dateQuery = ValidateDates();

    ////    string district = "";
    ////    if (entitytype == "T")
    ////    {
    ////        district = DdlDistrict.SelectedItem.Text;
    ////    }

    ////    if (DdlProvider.SelectedIndex > 0)
    ////    {
    ////        if (entitytype == "H")
    ////        {
    ////            condition += " AND tpacode=? ";
    ////            msg = " Payer : " + DdlProvider.SelectedItem.Text.Replace("'", "").Replace("&", "and");

    ////        }
    ////        else
    ////        {
    ////            condition += " AND hospcode=? ";
    ////            msg = " Hospital : " + DdlProvider.SelectedItem.Text.Replace("'", "").Replace("&", "and");
    ////        }
    ////    }
    ////    if (DDLtpaZone.SelectedIndex > 0)
    ////    {
    ////        condition += " AND TPAZONE=? ";
    ////        msg += " , Zone  : " + DDLtpaZone.SelectedItem.Text;
    ////    }
    ////    if (DdlStatus.SelectedIndex > 0)
    ////    {
    ////        condition += " AND STATUS=? ";
    ////        msg += " , Status  : " + DdlStatus.SelectedItem.Text;
    ////    }
    ////    if (entitytype == "T")
    ////    {
    ////        if (DdlDistrict.SelectedIndex > 0)
    ////        {
    ////            condition += " AND MEMB_DISTRICT=? ";
    ////            msg += " , District  : " + DdlDistrict.SelectedItem.Text;
    ////        }
    ////    }
    ////    if (fromdate.Length == 10 && todate.Length == 10)
    ////    {
    ////        msg = " Month wise App.Amt for " + msg + " between " + fromdate + " and " + todate;
    ////    }
    ////    else
    ////    {
    ////        msg = " Month wise App.Amt of  last 100 days " + msg;
    ////    }
    ////    if (entitytype == "H")
    ////    {
    ////        sql = "SELECT TO_CHAR(CLAIMPROTIME,'MONTH')AS MONTH,MAX(TO_CHAR(CLAIMPROTIME,'yyyy'))AS YEAR,SUM(CLAIMAPPAMOUNT)COUNT,MAX(TO_CHAR(CLAIMPROTIME,'yyyy/MM')) orderdata FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS FROM(SELECT a.*,b.EFTFILEID FROM (SELECT REFNO,HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM(SELECT a.REFNO REFNO,HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND hospcode=?  )) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)   ORDER BY CLAIMPROTIME DESC )xy LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xy.tpacode=yz.ENTITYCODE AND xy.PR_TPAID=yz.MEMBERID )) WHERE REFNO IS NOT NULL  " + condition + " " + dateQuery + " GROUP BY TO_CHAR(CLAIMPROTIME,'MONTH'),TO_CHAR(CLAIMPROTIME,'yyyy/MM') ORDER BY orderdata ASC ";
    ////    }
    ////    else
    ////    {
    ////        sql = "SELECT TO_CHAR(CLAIMPROTIME,'MONTH')AS MONTH,MAX(TO_CHAR(CLAIMPROTIME,'yyyy'))AS YEAR,SUM(CLAIMAPPAMOUNT)COUNT,MAX(TO_CHAR(CLAIMPROTIME,'yyyy/MM')) orderdata FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS FROM(SELECT a.*,b.EFTFILEID FROM (SELECT REFNO,HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM(SELECT a.REFNO REFNO,HOSPNAME,TPAZONE,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=?  )) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)   ORDER BY CLAIMPROTIME DESC ) xy LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xy.tpacode=yz.ENTITYCODE AND xy.PR_TPAID=yz.MEMBERID )) WHERE REFNO IS NOT NULL  " + condition + " " + dateQuery + "  GROUP BY TO_CHAR(CLAIMPROTIME,'MONTH'),TO_CHAR(CLAIMPROTIME,'yyyy/MM') ORDER BY orderdata ASC ";
    ////    }
    ////    OleDbCommand barcmd = new OleDbCommand(sql, conn);
    ////    OleDbDataAdapter baradpt = new OleDbDataAdapter(barcmd);
    ////    # region parameterized code
    ////    barcmd.Parameters.AddWithValue("vTPACODE", entitycode);
    ////    if (DdlProvider.SelectedIndex > 0)
    ////    {
    ////        barcmd.Parameters.AddWithValue("vhospcode", DdlProvider.SelectedValue.Trim());
    ////    }
    ////    if (DDLtpaZone.SelectedIndex > 0)
    ////    {
    ////        barcmd.Parameters.AddWithValue("vtpazone", DDLtpaZone.SelectedItem.Text.Trim());
    ////    }
    ////    if (DdlStatus.SelectedIndex > 0)
    ////    {
    ////        barcmd.Parameters.AddWithValue("vstaus", DdlStatus.SelectedItem.Text.Trim());
    ////    }
    ////    if (entitytype == "T")
    ////    {
    ////        if (DdlDistrict.SelectedIndex > 0)
    ////        {
    ////            barcmd.Parameters.AddWithValue("vDdlDistrict", DdlDistrict.SelectedItem.Text);
    ////        }
    ////    }
    ////    if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
    ////    {
    ////        barcmd.Parameters.AddWithValue("@fromparam", txtFromDate.Value.Trim());
    ////        barcmd.Parameters.AddWithValue("@tillparam", txtToDate.Value.Trim());
    ////    }
    ////    # endregion
    ////    DataTable bardt = new DataTable();
    ////    try
    ////    {
    ////        if (sql.Length > 2)
    ////        {
    ////            baradpt.Fill(bardt);
    ////        }
    ////        string cachkey = "FM_MISBARGRAPH" + Session.SessionID;
    ////        Cache.Insert(cachkey, bardt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
    ////        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('FM_MISBarGraph.aspx?msg=" + msg + "&fromdate=" + fromdate + "&todate=" + todate + "&status=" + status + "&zone=" + zone + "&hospcode=" + hospcode + "&hospname=" + hospname + "&District=" + district + "','Form','menubar=1,scrollbars=1,resizable=1,height=500,width=700');", true);
    ////    }
    ////    catch (Exception ex)
    ////    {
    ////        Lblmsg.Text = "There seems to be an Exception !!";
    ////    }
    ////    finally
    ////    {
    ////        barcmd.Dispose();
    ////        baradpt.Dispose();
    ////        bardt.Dispose();
    ////    }

    ////}

    ////protected void BTNTAT_Click(object sender, EventArgs e)
    ////{
    ////    string msg = "";
    ////    string sql = "";
    ////    string condition = "";
    ////    string fromdate = txtFromDate.Value.Trim();
    ////    string todate = txtToDate.Value.Trim();
    ////    string dateQuery = ValidateDates();
    ////    string entitycode = Convert.ToString(Session["entitycode"]);
    ////    string entitytype = Convert.ToString(Session["entitytype"]);
    ////    if (DdlProvider.SelectedIndex > 0)
    ////    {
    ////        if (entitytype == "H")
    ////        {
    ////            condition += " AND tpacode=? ";
    ////            msg = " Payer : " + DdlProvider.SelectedItem.Text.Replace("'", "").Replace("&", "and");
    ////        }
    ////        else
    ////        {
    ////            condition += " AND hospcode=? ";
    ////            msg = " Hospital : " + DdlProvider.SelectedItem.Text.Replace("'", "").Replace("&", "and");
    ////        }
    ////    }
    ////    if (DDLtpaZone.SelectedIndex > 0)
    ////    {
    ////        condition += " AND TPAZONE=? ";
    ////        msg += " , Zone  : " + DDLtpaZone.SelectedItem.Text;
    ////    }
    ////    if (DdlStatus.SelectedIndex > 0)
    ////    {
    ////        condition += " AND STATUS=? ";
    ////        msg += " , Status  : " + DdlStatus.SelectedItem.Text;
    ////    }
    ////    if (entitytype == "T")
    ////    {
    ////        if (DdlDistrict.SelectedIndex > 0)
    ////        {
    ////            condition += " AND MEMB_DISTRICT=? ";
    ////            msg += " , District  : " + DdlDistrict.SelectedItem.Text;
    ////        }
    ////    }
    ////    if (fromdate.Length == 10 && todate.Length == 10)
    ////    {
    ////        msg = "TAT wise Monthly case volume for " + msg + " between " + fromdate + " and " + todate;
    ////    }
    ////    else
    ////    {
    ////        msg = "TAT wise Monthly case volume for last 100 days  " + msg;
    ////    }
    ////    if (entitytype == "H")
    ////    {
    ////        sql = " SELECT MAX(TO_CHAR(CLAIMPROTIME,'MON'))as MONTH,MAX(TO_CHAR(CLAIMPROTIME,'yyyy')) as YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(CLAIMPROTIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER(CREATIONTIME-CLAIMPROTIME)*1440))timediff,('TAT < 1 Days')TAT FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(CREATIONTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(CLAIMPROTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM'))) timediff,b.CREATIONTIME FROM (SELECT a.*,b.EFTFILEID FROM (SELECT REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,tpacode,PR_TPAID FROM(SELECT a.REFNO REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,tpacode,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND hospcode=?   )) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)   ORDER BY CLAIMPROTIME DESC ) xa  LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC )yz ON( xa.PR_TPAID=yz.MEMBERID ) WHERE REFNO IS NOT NULL " + condition + " " + dateQuery + "  )WHERE ROUND(TO_NUMBER((CREATIONTIME)-((CLAIMPROTIME)))*1440) < 1440 GROUP BY (TO_CHAR(CLAIMPROTIME,'yyyy/MM')) " +
    ////                " UNION  SELECT MAX(TO_CHAR(CLAIMPROTIME,'MON'))as MONTH,MAX(TO_CHAR(CLAIMPROTIME,'yyyy')) as YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(CLAIMPROTIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER(CREATIONTIME-CLAIMPROTIME)*1440))timediff,('TAT 1 to 7 Days')TAT FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,b.CREATIONTIME,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(CREATIONTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(CLAIMPROTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM'))) timediff FROM(SELECT a.*,b.EFTFILEID FROM (SELECT REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,tpacode,PR_TPAID FROM(SELECT a.REFNO REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,tpacode,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND hospcode=?  )) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)   ORDER BY CLAIMPROTIME DESC ) xa  LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC   )yz ON( xa.PR_TPAID=yz.MEMBERID ) WHERE REFNO IS NOT NULL " + condition + " " + dateQuery + "   )WHERE ROUND(TO_NUMBER((CREATIONTIME)-((CLAIMPROTIME)))*1440) BETWEEN 1440 AND 10080 GROUP BY (TO_CHAR(CLAIMPROTIME,'yyyy/MM'))" +
    ////                " UNION SELECT MAX(TO_CHAR(CLAIMPROTIME,'MON')) as MONTH,MAX(TO_CHAR(CLAIMPROTIME,'yyyy')) as YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(CLAIMPROTIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER(CREATIONTIME-CLAIMPROTIME)*1440))timediff,('TAT 7 to 14 Days')TAT FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,b.CREATIONTIME,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(CREATIONTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(CLAIMPROTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM'))) timediff FROM (SELECT a.*,b.EFTFILEID FROM (SELECT REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,tpacode,PR_TPAID FROM(SELECT a.REFNO REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,tpacode,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND hospcode=?  )) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)   ORDER BY CLAIMPROTIME DESC ) xa  LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC   )yz ON( xa.PR_TPAID=yz.MEMBERID ) WHERE REFNO IS NOT NULL " + condition + " " + dateQuery + " )WHERE ROUND(TO_NUMBER((CREATIONTIME)-((CLAIMPROTIME)))*1440) BETWEEN 10080 AND 20160 GROUP BY (TO_CHAR(CLAIMPROTIME,'yyyy/MM')) " +
    ////                " UNION SELECT MAX(TO_CHAR(CLAIMPROTIME,'MON'))as MONTH,MAX(TO_CHAR(CLAIMPROTIME,'yyyy')) as YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(CLAIMPROTIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER(CREATIONTIME-CLAIMPROTIME)*1440))timediff,('TAT 14 to 30 Days')TAT FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,b.CREATIONTIME,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(CREATIONTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(CLAIMPROTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM'))) timediff FROM (SELECT a.*,b.EFTFILEID FROM (SELECT REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,tpacode,PR_TPAID FROM(SELECT a.REFNO REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,tpacode,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND hospcode=?  )) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)   ORDER BY CLAIMPROTIME DESC ) xa  LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC   )yz ON( xa.PR_TPAID=yz.MEMBERID ) WHERE REFNO IS NOT NULL " + condition + " " + dateQuery + "   )WHERE ROUND(TO_NUMBER((CREATIONTIME)-((CLAIMPROTIME)))*1440) BETWEEN 20160 AND 43200 GROUP BY (TO_CHAR(CLAIMPROTIME,'yyyy/MM')) " +
    ////                " UNION SELECT MAX(TO_CHAR(CLAIMPROTIME,'MON'))as MONTH,MAX(TO_CHAR(CLAIMPROTIME,'yyyy')) as YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(CLAIMPROTIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER(CREATIONTIME-CLAIMPROTIME)*1440))timediff,('TAT > 30 Days')TAT FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,b.CREATIONTIME,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(CREATIONTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(CLAIMPROTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM'))) timediff FROM(SELECT a.*,b.EFTFILEID FROM (SELECT REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,tpacode,PR_TPAID FROM(SELECT a.REFNO REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,tpacode,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND hospcode=?  )) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)   ORDER BY CLAIMPROTIME DESC ) xa  LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC   )yz ON( xa.PR_TPAID=yz.MEMBERID ) WHERE REFNO IS NOT NULL " + condition + " " + dateQuery + "  )WHERE ROUND(TO_NUMBER((CREATIONTIME)-((CLAIMPROTIME)))*1440) >43200 GROUP BY (TO_CHAR(CLAIMPROTIME,'yyyy/MM')) ORDER BY orderdata ASC ";
    ////    }
    ////    else
    ////    {
    ////        sql = " SELECT MAX(TO_CHAR(CLAIMPROTIME,'MON'))as MONTH,MAX(TO_CHAR(CLAIMPROTIME,'yyyy')) as YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(CLAIMPROTIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER(CREATIONTIME-CLAIMPROTIME)*1440))timediff,('TAT < 1 Days')TAT FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(CREATIONTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(CLAIMPROTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM'))) timediff,b.CREATIONTIME FROM (SELECT a.*,b.EFTFILEID FROM (SELECT REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,PR_TPAID FROM(SELECT a.REFNO REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=?  )) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)   ORDER BY CLAIMPROTIME DESC )xa  LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC   )yz ON( xa.PR_TPAID=yz.MEMBERID ) WHERE REFNO IS NOT NULL " + condition + " " + dateQuery + "  )WHERE ROUND(TO_NUMBER((CREATIONTIME)-((CLAIMPROTIME)))*1440) < 1440 GROUP BY (TO_CHAR(CLAIMPROTIME,'yyyy/MM')) " +
    ////              " UNION  SELECT MAX(TO_CHAR(CLAIMPROTIME,'MON'))as MONTH,MAX(TO_CHAR(CLAIMPROTIME,'yyyy')) as YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(CLAIMPROTIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER(CREATIONTIME-CLAIMPROTIME)*1440))timediff,('TAT 1 to 7 Days')TAT FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,b.CREATIONTIME,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(CREATIONTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(CLAIMPROTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM'))) timediff FROM(SELECT a.*,b.EFTFILEID FROM (SELECT REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,PR_TPAID FROM(SELECT a.REFNO REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=?  )) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)   ORDER BY CLAIMPROTIME DESC ) xa  LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC   )yz ON( xa.PR_TPAID=yz.MEMBERID ) WHERE REFNO IS NOT NULL " + condition + " " + dateQuery + "   )WHERE ROUND(TO_NUMBER((CREATIONTIME)-((CLAIMPROTIME)))*1440) BETWEEN 1440 AND 10080 GROUP BY (TO_CHAR(CLAIMPROTIME,'yyyy/MM'))" +
    ////              " UNION SELECT MAX(TO_CHAR(CLAIMPROTIME,'MON')) as MONTH,MAX(TO_CHAR(CLAIMPROTIME,'yyyy')) as YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(CLAIMPROTIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER(CREATIONTIME-CLAIMPROTIME)*1440))timediff,('TAT 7 to 14 Days')TAT FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,b.CREATIONTIME,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(CREATIONTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(CLAIMPROTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM'))) timediff FROM (SELECT a.*,b.EFTFILEID FROM (SELECT REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,PR_TPAID FROM(SELECT a.REFNO REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE= ?  )) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)   ORDER BY CLAIMPROTIME DESC ) xa  LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC   )yz ON( xa.PR_TPAID=yz.MEMBERID ) WHERE REFNO IS NOT NULL " + condition + " " + dateQuery + " )WHERE ROUND(TO_NUMBER((CREATIONTIME)-((CLAIMPROTIME)))*1440) BETWEEN 10080 AND 20160 GROUP BY (TO_CHAR(CLAIMPROTIME,'yyyy/MM')) " +
    ////              " UNION SELECT MAX(TO_CHAR(CLAIMPROTIME,'MON'))as MONTH,MAX(TO_CHAR(CLAIMPROTIME,'yyyy')) as YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(CLAIMPROTIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER(CREATIONTIME-CLAIMPROTIME)*1440))timediff,('TAT 14 to 30 Days')TAT FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,b.CREATIONTIME,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(CREATIONTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(CLAIMPROTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM'))) timediff FROM (SELECT a.*,b.EFTFILEID FROM (SELECT REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,PR_TPAID FROM(SELECT a.REFNO REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE= ?   )) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)   ORDER BY CLAIMPROTIME DESC ) xa  LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC   )yz ON( xa.PR_TPAID=yz.MEMBERID ) WHERE REFNO IS NOT NULL " + condition + " " + dateQuery + "   )WHERE ROUND(TO_NUMBER((CREATIONTIME)-((CLAIMPROTIME)))*1440) BETWEEN 20160 AND 43200 GROUP BY (TO_CHAR(CLAIMPROTIME,'yyyy/MM')) " +
    ////              " UNION SELECT MAX(TO_CHAR(CLAIMPROTIME,'MON'))as MONTH,MAX(TO_CHAR(CLAIMPROTIME,'yyyy')) as YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(CLAIMPROTIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER(CREATIONTIME-CLAIMPROTIME)*1440))timediff,('TAT > 30 Days')TAT FROM(SELECT * FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,b.CREATIONTIME,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(CREATIONTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(CLAIMPROTIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM'))) timediff FROM(SELECT a.*,b.EFTFILEID FROM (SELECT REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,PR_TPAID FROM(SELECT a.REFNO REFNO,HOSPNAME,TPAZONE,CLAIMPROTIME,hospcode,PR_TPAID FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=?  )) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)   ORDER BY CLAIMPROTIME DESC ) xa  LEFT OUTER JOIN (SELECT MEMBERID,MEMB_DISTRICT,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC   )yz ON( xa.PR_TPAID=yz.MEMBERID ) WHERE REFNO IS NOT NULL " + condition + " " + dateQuery + "  )WHERE ROUND(TO_NUMBER((CREATIONTIME)-((CLAIMPROTIME)))*1440) >43200 GROUP BY (TO_CHAR(CLAIMPROTIME,'yyyy/MM')) ORDER BY orderdata ASC ";
    ////    }
    ////    OleDbCommand tatcmd = new OleDbCommand(sql, conn);
    ////    OleDbDataAdapter tatadpt = new OleDbDataAdapter(tatcmd);
    ////    # region parameterized code
    ////    tatcmd.Parameters.AddWithValue("vTPACODE", entitycode);

    ////    if (DdlProvider.SelectedIndex > 0)
    ////    {
    ////        tatcmd.Parameters.AddWithValue("vhospcode", DdlProvider.SelectedValue.Trim());
    ////    }
    ////    if (DDLtpaZone.SelectedIndex > 0)
    ////    {
    ////        tatcmd.Parameters.AddWithValue("vtpazone", DDLtpaZone.SelectedItem.Text.Trim());
    ////    }
    ////    if (DdlStatus.SelectedIndex > 0)
    ////    {
    ////        tatcmd.Parameters.AddWithValue("vstaus", DdlStatus.SelectedItem.Text.Trim());
    ////    }
    ////    if (entitytype == "T")
    ////    {
    ////        if (DdlDistrict.SelectedIndex > 0)
    ////        {
    ////            tatcmd.Parameters.AddWithValue("vDdlDistrict", DdlDistrict.SelectedItem.Text);
    ////        }
    ////    }
    ////    if ((txtFromDate.Value.Trim().Length == 10) && (txtToDate.Value.Trim().Length == 10))
    ////    {
    ////        tatcmd.Parameters.AddWithValue("@fromparam", txtFromDate.Value.Trim());
    ////        tatcmd.Parameters.AddWithValue("@tillparam", txtToDate.Value.Trim());
    ////    }
    ////    tatcmd.Parameters.AddWithValue("vTPACODE", entitycode);

    ////    if (DdlProvider.SelectedIndex > 0)
    ////    {
    ////        tatcmd.Parameters.AddWithValue("vhospcode", DdlProvider.SelectedValue.Trim());
    ////    }
    ////    if (DDLtpaZone.SelectedIndex > 0)
    ////    {
    ////        tatcmd.Parameters.AddWithValue("vtpazone", DDLtpaZone.SelectedItem.Text.Trim());
    ////    }
    ////    if (DdlStatus.SelectedIndex > 0)
    ////    {
    ////        tatcmd.Parameters.AddWithValue("vstaus", DdlStatus.SelectedItem.Text.Trim());
    ////    }
    ////    if (entitytype == "T")
    ////    {
    ////        if (DdlDistrict.SelectedIndex > 0)
    ////        {
    ////            tatcmd.Parameters.AddWithValue("vDdlDistrict", DdlDistrict.SelectedItem.Text);
    ////        }
    ////    }
    ////    if ((txtFromDate.Value.Trim().Length == 10) && (txtToDate.Value.Trim().Length == 10))
    ////    {
    ////        tatcmd.Parameters.AddWithValue("@fromparam", txtFromDate.Value.Trim());
    ////        tatcmd.Parameters.AddWithValue("@tillparam", txtToDate.Value.Trim());
    ////    }
    ////    tatcmd.Parameters.AddWithValue("vTPACODE", entitycode);

    ////    if (DdlProvider.SelectedIndex > 0)
    ////    {
    ////        tatcmd.Parameters.AddWithValue("vhospcode", DdlProvider.SelectedValue.Trim());
    ////    }
    ////    if (DDLtpaZone.SelectedIndex > 0)
    ////    {
    ////        tatcmd.Parameters.AddWithValue("vtpazone", DDLtpaZone.SelectedItem.Text.Trim());
    ////    }
    ////    if (DdlStatus.SelectedIndex > 0)
    ////    {
    ////        tatcmd.Parameters.AddWithValue("vstaus", DdlStatus.SelectedItem.Text.Trim());
    ////    }
    ////    if (entitytype == "T")
    ////    {
    ////        if (DdlDistrict.SelectedIndex > 0)
    ////        {
    ////            tatcmd.Parameters.AddWithValue("vDdlDistrict", DdlDistrict.SelectedItem.Text);
    ////        }
    ////    }
    ////    if ((txtFromDate.Value.Trim().Length == 10) && (txtToDate.Value.Trim().Length == 10))
    ////    {
    ////        tatcmd.Parameters.AddWithValue("@fromparam", txtFromDate.Value.Trim());
    ////        tatcmd.Parameters.AddWithValue("@tillparam", txtToDate.Value.Trim());
    ////    }
    ////    tatcmd.Parameters.AddWithValue("vTPACODE", entitycode);

    ////    if (DdlProvider.SelectedIndex > 0)
    ////    {
    ////        tatcmd.Parameters.AddWithValue("vhospcode", DdlProvider.SelectedValue.Trim());
    ////    }
    ////    if (DDLtpaZone.SelectedIndex > 0)
    ////    {
    ////        tatcmd.Parameters.AddWithValue("vtpazone", DDLtpaZone.SelectedItem.Text.Trim());
    ////    }
    ////    if (DdlStatus.SelectedIndex > 0)
    ////    {
    ////        tatcmd.Parameters.AddWithValue("vstaus", DdlStatus.SelectedItem.Text.Trim());
    ////    }
    ////    if (entitytype == "T")
    ////    {
    ////        if (DdlDistrict.SelectedIndex > 0)
    ////        {
    ////            tatcmd.Parameters.AddWithValue("vDdlDistrict", DdlDistrict.SelectedItem.Text);
    ////        }
    ////    }
    ////    if ((txtFromDate.Value.Trim().Length == 10) && (txtToDate.Value.Trim().Length == 10))
    ////    {
    ////        tatcmd.Parameters.AddWithValue("@fromparam", txtFromDate.Value.Trim());
    ////        tatcmd.Parameters.AddWithValue("@tillparam", txtToDate.Value.Trim());
    ////    }
    ////    tatcmd.Parameters.AddWithValue("vTPACODE", entitycode);

    ////    if (DdlProvider.SelectedIndex > 0)
    ////    {
    ////        tatcmd.Parameters.AddWithValue("vhospcode", DdlProvider.SelectedValue.Trim());
    ////    }
    ////    if (DDLtpaZone.SelectedIndex > 0)
    ////    {
    ////        tatcmd.Parameters.AddWithValue("vtpazone", DDLtpaZone.SelectedItem.Text.Trim());
    ////    }
    ////    if (DdlStatus.SelectedIndex > 0)
    ////    {
    ////        tatcmd.Parameters.AddWithValue("vstaus", DdlStatus.SelectedItem.Text.Trim());
    ////    }
    ////    if (entitytype == "T")
    ////    {
    ////        if (DdlDistrict.SelectedIndex > 0)
    ////        {
    ////            tatcmd.Parameters.AddWithValue("vDdlDistrict", DdlDistrict.SelectedItem.Text);
    ////        }
    ////    }
    ////    if ((txtFromDate.Value.Trim().Length == 10) && (txtToDate.Value.Trim().Length == 10))
    ////    {
    ////        tatcmd.Parameters.AddWithValue("@fromparam", txtFromDate.Value.Trim());
    ////        tatcmd.Parameters.AddWithValue("@tillparam", txtToDate.Value.Trim());
    ////    }
    ////    # endregion
    ////    DataTable tatdt = new DataTable();
    ////    try
    ////    {
    ////        tatadpt.Fill(tatdt);
    ////        string cachkey = "FM_MISTATGRAPH" + Session.SessionID;
    ////        Cache.Insert(cachkey, tatdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
    ////        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('FM_MISTAT.aspx?msg=" + msg + "','Form','menubar=1,scrollbars=1,resizable=1,height=500,width=700');", true);
    ////    }
    ////    catch (Exception ex)
    ////    {
    ////        Lblmsg.Text = "There seems to be an Exception !!";
    ////    }
    ////    finally
    ////    {
    ////        tatcmd.Dispose();
    ////        tatadpt.Dispose();
    ////        tatdt.Dispose();
    ////    }
    ////}

    #endregion
}
