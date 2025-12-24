using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AAT_WellnessClinicalInbox : System.Web.UI.Page
{
    int CacheExp = 5;
    ZoneBAL objZoneBAL = new ZoneBAL();
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    MasterTypeBAL objMasterTypeBAL = null;
    //HelperBAL objHelperBAL = null;
    NewEntityBAL objEntityBAL = null;
    Int16 noofdays = 60;
    WellnessBAL CheckupBal = new WellnessBAL();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            else
            {
                string entityType = Session["entitytype"].ToString();
                if (entityType != "AT")
                {
                    Response.Redirect("~/hConnect/Logout.aspx");
                }
                string AADHAARNo = txtAadhaarNo.Text;
                txtAadhaarNo.Attributes.Add("value", AADHAARNo);
                message.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "CheckupReport_Inbox";
                dgrdsearch.DataSourceID = "ObjectDataSource1";

                string Cachekey = "CheckupReport_Inbox_" + Session.SessionID;
                if (!IsPostBack)
                {
                    if (Request.QueryString["REPORTREFNO"] != null)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Report Sucessfully Submitted Report Refno  " + Request.QueryString["REPORTREFNO"].ToString() + "!!!');", true);
                        LBLmsg.Text = "Report Sucessfully Submitted Report Refno   " + Request.QueryString["REPORTREFNO"].ToString() + "!!!";
                    }
                    objMasterTypeBAL = new MasterTypeBAL();
                    Err_Text = objMasterTypeBAL.GetMasterTypeDataSet("ERROR", "HSPRINT");

                    Page.Form.DefaultButton = ImageButton2.UniqueID;
                    //string entitycode = Session["entitycode"].ToString();
                    //string userrole = Convert.ToString(Session["userRole"]);                    

                    if (Convert.ToString(Session["msg"]).Length < 3)
                    {
                        LBLmsg.Text = "";
                    }
                    else
                    {
                        LBLmsg.Text = Session["msg"].ToString();
                        Session["msg"] = "";
                        Cache.Remove(Cachekey);
                    }
                    getaffTPA();
                    Cache.Remove(Cachekey);
                    ViewState["btnType"] = "N";
                    FillGridView();
                }
                else
                {
                    Session["msg"] = "";
                    LBLmsg.Text = "";
                }

                int pageIndex = 0;
                if (Session["CheckupReport_PageIndex"] != null)
                {
                    pageIndex = Convert.ToInt32(Session["CheckupReport_PageIndex"]);
                }
                else
                {
                    pageIndex = 0;
                }
                dgrdsearch.PageIndex = pageIndex;
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
    public void getaffTPA( )
    {
        DataTable getAffTPAdT = null;
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string keyEntityCodeCahe = entitycode + "_AFF";

            objEntityBAL = new NewEntityBAL();
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objEntityBAL.getaffTPA(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(25));
                objEntityBAL.getaffTPA(entitycode);
            }
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            ddltpa.DataSource = getAffTPAdT;
            ddltpa.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            ddltpa.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            ddltpa.DataBind();
            ddltpa.Items.Insert(0, "All");
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
        }
    }
   
    protected void dgrdsearch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "CheckupReport_Inbox_" + Session.SessionID;

            if (Cache[Cachekey] == null)
            {
                FillGridView();
            }

            dgrdsearch.PageIndex = e.NewPageIndex;
            Session["CheckupReport_PageIndex"] = dgrdsearch.PageIndex;
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void dgrdsearch_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            DataTable ageDt = null;
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                                     
                }
            }
            catch (HttpException ex)
            {
                LBLmsg.Text = Err_Text;
                appErr.Err_Log_Write("dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
            }
            catch (Exception ex)
            {
                LBLmsg.Text = Err_Text;
                appErr.Err_Log_Write("dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
            }
            finally
            {
                if (ageDt != null) ageDt.Dispose();
            }
        }
    }

    protected void dgrdsearch_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string type = e.CommandName.ToString().Trim();
            
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_OnRowCommand ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_OnRowCommand ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    private void FillGridView()
    {
        DataTable globalDataTable = new DataTable();
        try
        {

            string Cachekey = "CheckupReport_Inbox_" + Session.SessionID;
            if (Cache[Cachekey] != null)
            {
                Cache.Remove(Cachekey);
            }
            if (Cache[Cachekey] == null)
            {
                //if (ViewState["btnType"].ToString().Equals("Y"))
                //{
                //    noofdays = "0;
                //}
                string refno = txtRefno.Text.Trim();
                string aadhaarNo = txtAadhaarNo.Text.Trim();
                string mobileNo = txtMobile.Text.Trim();
                string patientName = txtPatientName.Text.Trim();
                string reportrefno = txtReportRefno.Text.Trim();
                string hospcode = Convert.ToString(Session["entitycode"]);
                string tpacode = ddltpa.SelectedValue.Trim();
        //        FitnessReportBO.HOSPCODE = Convert.ToString(Session["entitycode"]);
        //FitnessReportBO.TPACODE = DdlProvider.SelectedValue.ToString().Trim();
                globalDataTable = CheckupBal.GetWellness_CheckupReport(noofdays, refno, aadhaarNo, patientName, mobileNo, reportrefno, hospcode,tpacode);
                Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                dgrdsearch.AllowSorting = true;

            }
            if (globalDataTable.Rows.Count < 1)
            {
                LBLmsg.Text = " There is no Item to Show !!";
            }

        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }

    

    
    protected void BtnSearch_Click(object sender, ImageClickEventArgs e)
    {
        if ((txtRefno.Text.ToString().Length > 0 && txtRefno.Text.ToString().Length < 3) || (txtReportRefno.Text.ToString().Length > 0 && txtReportRefno.Text.ToString().Length < 3) || (txtAadhaarNo.Text.ToString().Length > 0 && txtAadhaarNo.Text.ToString().Length < 3) || (txtMobile.Text.ToString().Length > 0 && txtMobile.Text.ToString().Length < 3) || (txtPatientName.Text.ToString().Length > 0 && txtPatientName.Text.ToString().Length < 3))
        {
            LBLmsg.Text = "Please enter search input with minimum 3 characters  !!!";
        }
        else
        {
            ViewState["btnType"] = "Y";
            FillGridView();
        }
    }
}