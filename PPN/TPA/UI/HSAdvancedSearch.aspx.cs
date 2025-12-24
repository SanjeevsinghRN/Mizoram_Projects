using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PPN_TPA_UI_AdvancedSearchTPA : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int CacheExp = 5;
    HelperBAL objHelperBAL = null;
    PreAuthBAL objPreAuthBAL = null;
    ClaimsBAL objClaimsBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            ObjectDataSource1.SelectMethod = "Select";
            ObjectDataSource1.TypeName = "HSSearch";
            dgrdsearch.DataSourceID = "ObjectDataSource1";

            Lblmsg.Text = "";
            if (!Page.IsPostBack)
            {
                TxtPname.Attributes.Add("OnKeyPress", "JavaScript:return charactervalidate(event);");
                TxtPname.Attributes.Add("onpaste", "JavaScript:return false;");
                RefNoTB.Attributes.Add("OnKeyPress", "JavaScript:return numcharvalidate(event);");
                RefNoTB.Attributes.Add("onpaste", "JavaScript:return false;");
                string Cachekey = "HSASearch_" + Session.SessionID;
                //if (Cache[Cachekey] != null)
                //{
                //    Cache.Remove(Cachekey);
                //}
                getAffHospitalsAndTPA();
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

    protected void AdvSearchBTN_Click(object sender, EventArgs e)
    {
        try
        {
            FillHSGridView();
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

    protected void dgrdsearch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "HSASearch_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillHSGridView();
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

    protected void RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if ((e.Row != null) && (e.Row.RowType == DataControlRowType.DataRow))
            {
                Control ctr = e.Row.Cells[0].Controls[0];
                HyperLink link = (HyperLink)ctr;
                string refno = link.Text;
                if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
                {
                    link.NavigateUrl = "HSClaimshistory.aspx?refno=" + refno + "&historyid=1";
                }
                else
                {
                    link.NavigateUrl = "HShistoryView.aspx?refno=" + refno + "&historyid=1";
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
    #endregion

    #region PRIVATE METHODS
    public void getAffHospitalsAndTPA()
    {
        DataTable alltpaDT = null;
        DataTable allhospDT = null;
        objHelperBAL = new HelperBAL();
        try
        {
            alltpaDT = (DataTable)Application["AllTPA"];
            ddlTPA.DataSource = alltpaDT;
            ddlTPA.DataTextField = Convert.ToString(alltpaDT.Columns[1]);
            ddlTPA.DataValueField = Convert.ToString(alltpaDT.Columns[0]);
            ddlTPA.DataBind();
            ddlTPA.Items.Insert(0, new ListItem(" All ","0"));

            allhospDT = (DataTable)Application["AllHospitals"];
            HospitalDDL.DataSource = allhospDT;
            HospitalDDL.DataTextField = Convert.ToString(allhospDT.Columns[1]);
            HospitalDDL.DataValueField = Convert.ToString(allhospDT.Columns[0]);
            HospitalDDL.DataBind();
            HospitalDDL.Items.Insert(0, new ListItem(" All ", "0"));

            ListItem[] status = objHelperBAL.GetTpastatus();
            foreach (ListItem item in status)
            {
                statusDDL.Items.Add(item.Text);
            }
            status = objHelperBAL.GetHospitalStatus();
            foreach (ListItem item in status)
            {
                statusDDL.Items.Add(item.Text);
            }
            statusDDL.Items.Insert(0, new ListItem("All status","0"));
        }
        finally
        {
            if (alltpaDT != null)
            {
                alltpaDT.Dispose();
            }
            if (allhospDT != null)
            {
                allhospDT.Dispose();
            }
            objHelperBAL = null;
        }
    }

    public void FillHSGridView()
    {
        DataTable globalDataTable = null;
        //string condition = "";
        string Hospital = HospitalDDL.SelectedValue.Trim().ToString();
        string DdlTPA = ddlTPA.SelectedValue.Trim().ToString();
        string userName = TxtPname.Text.Trim().ToUpper().Replace("'", "''");
        string refno = RefNoTB.Text.Trim().ToUpper();
        string status = statusDDL.SelectedValue.Trim().ToString();
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        objClaimsBAL = new ClaimsBAL();
        objPreAuthBAL = new PreAuthBAL();

        try
        {

            globalDataTable = new DataTable();

            if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
            {
               globalDataTable= objClaimsBAL.FillHSClaimSearchGridView(Hospital, DdlTPA, userName, refno, status, calender1, calender2);
            }
            else
            {
                globalDataTable = objPreAuthBAL.FillHSPreAuthSearchGridView(Hospital, DdlTPA, userName, refno, status, calender1, calender2);
            }

            string Cachekey = "HSASearch_" + Session.SessionID;
            Cache.Insert(Cachekey, globalDataTable, null, DateTime.Now.AddMinutes(CacheExp), TimeSpan.Zero);
            dgrdsearch.AllowSorting = true;

            if (globalDataTable.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
            else
            {
                Lblmsg.Text = "Search Results for given input and selected options!!";
            }
        }
        finally
        {
            if (globalDataTable != null)
            {
                globalDataTable.Dispose();
            }
            objClaimsBAL = null;
            objPreAuthBAL = null;
        }
    }

    //protected string ValidateDates()
    //{
    //    string dateQuery = "";
    //    string calender1 = txtFromDate.Value.Trim();
    //    string calender2 = txtToDate.Value.Trim();
    //    if ((calender1.Length == 10) && (calender2.Length == 10))
    //    {
    //        string[] fdateArr = calender1.Split('/');
    //        string[] tdareArr = calender2.Split('/');
    //        //string fromdate = fdateArr[0].ToString() + "/" + fdateArr[1].ToString() + "/" + fdateArr[2].ToString();
    //        //string tilldate = tdareArr[0].ToString() + "/" + tdareArr[1].ToString() + "/" + tdareArr[2].ToString();
    //        if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
    //        {
    //            string fromdate = fdateArr[0].ToString() + "/" + fdateArr[1].ToString() + "/" + fdateArr[2].ToString();
    //            string tilldate = tdareArr[0].ToString() + "/" + tdareArr[1].ToString() + "/" + tdareArr[2].ToString();

    //            dateQuery = @" and claimsubtime between CONVERT(DATETIME,'" + fromdate + "',103) and CONVERT(DATETIME,'" + tilldate + "',103) ORDER BY dateorder DESC";
    //        }
    //        else
    //        {
    //            string fromdate = fdateArr[1].ToString() + "/" + fdateArr[0].ToString() + "/" + fdateArr[2].ToString();
    //            string tilldate = tdareArr[1].ToString() + "/" + tdareArr[0].ToString() + "/" + tdareArr[2].ToString();

    //            dateQuery = @" and CAST(DATETIME1 AS DATE) between  CAST('" + fromdate + "'as DATE) and CAST('" + tilldate + "'as DATE) ORDER BY dateorder DESC";
    //        }
    //    }
    //    else
    //    {
    //        if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
    //        {
    //            dateQuery = " ORDER BY dateorder DESC";
    //        }
    //        else
    //        {
    //            dateQuery = " ORDER BY dateorder DESC";
    //        }
    //    }
    //    return dateQuery;
    //}
    #endregion

}
