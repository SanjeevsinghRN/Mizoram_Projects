using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;

public partial class Payer_FM_MIS_Resettlement : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    int CacheExp = 5;
    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelperBAL = null;
    EntityMemberDistrictBAL objEntityMemberDistrictBAL = null;
    MemberClaimEPaymentBAL objMemberClaimEPaymentBAL = null;
    ZoneBAL objZoneBAL = null;
    HelperUI objHelperUI=null;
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
            gdt = objMemberClaimEPaymentBAL.GenerateResettlementMIS(entitytype, entitycode, userid, TPAZone, provider, status, district, calender1, calender2);
            cachkey = "FM_MIS_Resettlement" + Session.SessionID;
            Cache.Insert(cachkey, gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no data to display !!"; ;
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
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
                ObjectDataSource1.TypeName = "FM_MIS_Resettlement";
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
                            break;
                        case "T":
                            getAffHospitals();
                            LblPayerProvider.Text = "Hospital";                  
                            break;
                    }
                    string cachkey = "FM_MIS_Resettlement" + Session.SessionID;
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
                  //if (userRole.Contains("PreAuthorizer"))
                  //{
                  //    MisGridView.Columns[12].Visible = false;
                  //    //MisGridView.Columns[12].Visible = false;
                  //    MisGridView.Columns[13].Visible = false;
                  //    MisGridView.Columns[14].Visible = false;
                  //    MisGridView.Columns[15].Visible = false;
                  //    MisGridView.Columns[16].Visible = false;
                  //    MisGridView.Columns[17].Visible = false;
                  //    MisGridView.Columns[18].Visible = false;
                  //}
                  //else if (userRole.Equals("FinanceManager"))
                  //{
                  //    MisGridView.Columns[1].Visible = false;
                  //}
                  //else if (userRole.Equals("Viewer"))
                  //{
                  //    MisGridView.Columns[1].Visible = false;
                  //}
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
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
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
            //MisGridView.Columns[1].Visible = false;
            //MisGridView.Columns[9].Visible = false; //changes done by Nithya on 25/6/2014
            //MisGridView.Columns[10].Visible = true; 
            //MisGridView.Columns[11].Visible = true;
            //MisGridView.Columns[12].Visible = false;
            string userRole = Session["userRole"].ToString();
            if (userRole.Equals("FinanceManager"))
            {
                MisGridView.Columns[1].Visible = false;
            }
            GenerateMIS();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    

    protected void MisGridView_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        string cachkey = "";
        try
        {
            cachkey = "FM_MIS_Resettlement" + Session.SessionID;
            if (Cache[cachkey] == null)
            {
                GenerateMIS();
            }
            dt = (DataTable)Cache[cachkey];
            MisGridView.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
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
            cachkey = "FM_MIS_Resettlement" + Session.SessionID;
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
            oDt.Columns["Resetclaimtime1"].ColumnName = "Resettlement Process Time";
            oDt.Columns["CLAIMPROTIME1"].ColumnName = "Claim Process Time";
            oDt.Columns["CREATIONTIME1"].ColumnName = "EFT Creation Time";
            oDt.Columns["CREATEDBY"].ColumnName = "EFT Created By";
            oDt.Columns["CONFIRMBY"].ColumnName = "Payment Confirmed By";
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
            oDt.Columns.Remove("Resetclaimtime");
            strBody = objHelperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=FM_MIS_ResettlementReport.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
            if (oDt != null) oDt.Dispose();
            if (soDt != null) soDt.Dispose();
        }
    }
   
    #endregion
}
