using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class CallCenter_HospitalInbox : System.Web.UI.Page
{
    int CacheExp = 5;
    //Int16 noofdays = 60;
    //HelperBAL objHelperBAL = null;
    CallCenterBAL cbal = new CallCenterBAL();
    //string payercode = "T_18193";
    string entitycode = string.Empty;
    string entitytype = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        entitytype = Convert.ToString(Session["entitytype"]);
        entitycode = Convert.ToString(Session["entitycode"]);
        if (Session["userRole"].ToString().Equals("Master Viewer"))
        {
            if (entitycode.Equals("T_18193"))
            {
                entitytype = "CC";
                entitycode = "CC_22110";
            }
            else
            {
                entitytype = "CC";
                entitycode = "CC_22111";
            }
        }
        HidEntitytype.Value = entitytype.ToString();
        Hidentitycode.Value = entitycode.ToString();
        ObjectDataSource1.SelectMethod = "Select";
        ObjectDataSource1.TypeName = "CallCenterHospitalInbox";
        dgrdsearch.DataSourceID = "ObjectDataSource1";
        string Cachekey = "CallCenterHospitalInbox_" + Session.SessionID;

        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }
        else
        {
            if (!(Session["userRole"].ToString().Contains("CallCenter") || Session["userRole"].ToString().Equals("Master Viewer")))
            {
                Response.Redirect("~/UserManagement/Logout.aspx");
            }
            if (Session["userRole"].ToString().Contains("CallCenter Executive"))
            {
                lnk_NewComplaint.Visible = true;
            }
            else
            {
                lnk_NewComplaint.Visible = false;
            }

            if (!IsPostBack)
            {
                
                txtHospitalName.Attributes.Add("onkeyup", "javascript:ClearHospCode1(event);");
                txtHospitalName.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                ViewState["userrole"] = Session["userRole"].ToString();
                if (Session["msg"] == null)
                {
                    Session["msg"] = "";
                }
                if (Session["msg"].ToString().Length < 3)
                {
                    LblMsg.Text = "";
                }
                else
                {
                    LblMsg.Text = Session["msg"].ToString();
                    Session["msg"] = "";
                }


                lblUser.Text = "Welcome " + Session["userid"].ToString();
                ViewState["btnType"] = "unprocessed";
                FillCallCenterGridView();
                int pageIndex = 0;
                if (Session["CallCenterHI_PageIndex"] != null)
                {
                    pageIndex = Convert.ToInt32(Session["CallCenterHI_PageIndex"]);
                }
                else
                {
                    pageIndex = 0;
                }
                dgrdsearch.PageIndex = pageIndex;
            }
        }
    }


    private void FillCallCenterGridView()
    {
        DataTable globalDataTable = new DataTable();
        try
        {

            string Cachekey = "CallCenterHospitalInbox_" + Session.SessionID;
            if (Cache[Cachekey] != null)
            {
                Cache.Remove(Cachekey);
            }
            if (Cache[Cachekey] == null)
            {
                //string caseType = userrole.ToLower() == "viewer" ? "nothighend" : "all";

                //string refno = txtComplainNo.Text.Trim();
                //string comName = txtComplainName.Text.Trim();
                //string mobileNo = txtMobile.Text.Trim();
                //string priority = string.Empty;
                //string patName = txtPatientName.Text.Trim();
                //string status = ddlStatus.SelectedItem.Value.ToString().ToLower();
                //string EsclatedTo = ddlEsclatedto.SelectedItem.Value.ToLower();
                //string SourceComplaint = ddlSourceComplaint.SelectedItem.Value.ToLower();
                //string complaintType = ddlComplainType.SelectedItem.Text.ToLower();

                string FromDate = string.Empty;
                string ToDate = string.Empty;
                string hospcode = string.Empty; 
                string userrole = string.Empty;
                userrole = Session["userrole"].ToString();
                if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
                {
                    FromDate = txtFromDate.Value.Trim();
                    ToDate = txtToDate.Value.Trim();
                }
                else
                {
                    DateTime fromDates = DateTime.Now;
                    //string fromDateyears = fromDates.AddYears(-1).ToString("dd/MM/yyyy");fromDates.AddDays(-16).ToString("dd/MM/yyyy")
                    string fromDateyears = fromDates.AddDays(-16).ToString("dd/MM/yyyy");
                    txtFromDate.Value = fromDateyears;
                    string toDates = DateTime.Now.ToString("dd/MM/yyyy");
                    txtToDate.Value = toDates;
                }
                
                hospcode = TxtHospCode1.Value.Trim();
                //LblMsg.Text = "";
                globalDataTable = cbal.GetCallcenterHospitalInbox( hospcode, entitycode, userrole, FromDate, ToDate);
                Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                dgrdsearch.AllowSorting = true;

            }
            if (globalDataTable.Rows.Count < 1)
            {
                LblMsg.Text = " There is no Item to Show !!";
            }

        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }



    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        LblMsg.Text = "";
        if (txtHospitalName.Text.ToString().Length < 3 && !(txtFromDate.Value.Length == 10) && !(txtToDate.Value.Length == 10))
        {
            LblMsg.Text = "Please enter hospital name or select dates.  !!!";
        }
        else
        {
            FillCallCenterGridView();
        }
    }
    protected void dgrdsearch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "CallCenterHospitalInbox_" + Session.SessionID;

            if (Cache[Cachekey] == null)
            {
                FillCallCenterGridView();
            }

            dgrdsearch.PageIndex = e.NewPageIndex;
            Session["CallCenterHI_PageIndex"] = dgrdsearch.PageIndex;
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = "dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!";
        }
    }



    protected void dgrdsearch_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string FromDate = string.Empty;
        string ToDate = string.Empty;
        if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
        {
            FromDate = txtFromDate.Value.Trim();
            ToDate = txtToDate.Value.Trim();
        }
        //else
        //{
        //    DateTime fromDates = DateTime.Now;
        //    FromDate = fromDates.AddDays(-16).ToString("dd/MM/yyyy");
        //    ToDate = fromDates.AddDays(+1).ToString("dd/MM/yyyy"); 
        //}
        //foreach (GridViewRow row in dgrdsearch.Rows)
        //{
        //    if (row.RowType == DataControlRowType.DataRow)
        //    {
        //        HyperLink grdviewLink = (HyperLink)row.Cells[2].Controls[0];
        //        if (!(grdviewLink.NavigateUrl.Contains("FromDt")) && !(grdviewLink.NavigateUrl.Contains("ToDt")))
        //        {
        //            grdviewLink.NavigateUrl += "&FromDt=" + txtFromDate.Value.ToString().Trim();
        //            grdviewLink.NavigateUrl += "&ToDt=" + txtToDate.Value.ToString().Trim();
        //        }
        //    }
        //}      
        foreach (GridViewRow row in dgrdsearch.Rows)
        {
            if (row.RowType == DataControlRowType.DataRow)
            {
                HyperLink grdviewLink = (HyperLink)row.Cells[2].Controls[0];
                string money_cnt = grdviewLink.Text.Trim();
                HyperLink grdviewLink1 = (HyperLink)row.Cells[3].Controls[0];
                string repeat_cnt = grdviewLink1.Text.Trim();
                if (money_cnt.Equals("0"))
                {
                    grdviewLink.Text = "";
                }
                if (repeat_cnt.Equals("0"))
                {
                    grdviewLink1.Text = "";
                }
                if (!(grdviewLink.NavigateUrl.Contains("FromDt")) && !(grdviewLink.NavigateUrl.Contains("ToDt")))
                {
                    grdviewLink.NavigateUrl += "&FromDt=" + FromDate;
                    grdviewLink.NavigateUrl += "&ToDt=" + ToDate;
                }
                if (!(grdviewLink1.NavigateUrl.Contains("FromDt")) && !(grdviewLink1.NavigateUrl.Contains("ToDt")))
                {
                    grdviewLink1.NavigateUrl += "&FromDt=" + FromDate;
                    grdviewLink1.NavigateUrl += "&ToDt=" + ToDate;
                }
            }
        }
    }
}