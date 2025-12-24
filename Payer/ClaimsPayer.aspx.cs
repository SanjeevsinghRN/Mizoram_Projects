/*'**************************************************************************************************
'   File Name			: ClaimsPayer.aspx.cs
'   Author Name		    : Rex  
'   Date of creation	: 28/02/2011
'   Summary				: Claims Payer Search
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 
' **************************************************************************************************/

using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.WebControls;
using System.Text;

public partial class Payer_ClaimsPayer : System.Web.UI.Page
{
    #region PRIVATE FIELDS

    int CacheExp = 10;
    ZoneBAL objZoneBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    ClaimsBAL objClaimsBAL = null;

    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        objNewEntityBAL = new NewEntityBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "ClaimsPayerSearch";
                GridMember.DataSourceID = "ObjectDataSource1";
                GridMember.Columns[0].Visible = true;
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    string userrole = Session["userrole"].ToString().Trim();
                    string entitytype = Session["entitytype"].ToString();
                    getTPAZOne();
                    getAffHospitals();
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    switch (entitytype)
                    {
                        case "T":
                            ddltpa.Items.Insert(0, "Select TPA");
                            ddltpa.Items[0].Value = "0";
                            ddltpa.Items.Insert(1, Convert.ToString(Session["entityname"]));
                            ddltpa.Items[1].Value = entitycode;
                            ddltpa.Items[1].Selected = true;
                            ddltpa.Items[1].Enabled = false;
                            break;
                        case "I":
                            string cachekey = entitycode + "EnablePayerTPAAff";
                            if (Cache[cachekey] == null)
                            {
                                 objNewEntityBAL.GetPayerTPAAff(entitycode);
                            }
                            string iscompenable = Convert.ToString(Cache[cachekey]);
                            if (iscompenable == "Y")
                            {
                                cachekey = entitycode + "_PayerTPAAff";
                                if (Cache[cachekey] == null)
                                {
                                     objNewEntityBAL.GetPayerTPAAff(entitycode);
                                }
                                dt = (DataTable)Cache[cachekey];
                                ddltpa.DataSource = dt;
                                ddltpa.DataTextField = Convert.ToString(dt.Columns[1]);
                                ddltpa.DataValueField = Convert.ToString(dt.Columns[0]);
                                ddltpa.DataBind();
                                ddltpa.Items.Insert(0, "Select Payer");
                                ddltpa.Items[0].Value = "0";
                            }
                            break;
                    }
                   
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
        finally
        {
            objNewEntityBAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "Search";
            FillsearchclaimsGridView();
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

    protected void BtnProc_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "BtnProc";
            FillsearchclaimsGridView();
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

    protected void BtnUnProc_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "BtnUnProc";
            FillsearchclaimsGridView();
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

    protected void GridMember_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            string Cachekey = "InsCLAIMSInbox_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillsearchclaimsGridView();
            }

            dt = (DataTable)Cache[Cachekey];
            GridMember.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString()+ "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString()+ "There seems to be an Exception. !!";

        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }

    protected void BtnUnSub_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "BtnUnSub";
            FillsearchclaimsGridView();
            GridMember.Columns[0].Visible = false;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString()+ "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();

        }
    }

    protected void BtnExcel_Click(object sender, EventArgs e)
    {
        DataTable soDt = null;
        DataTable oDt = null;
        string Cachkey = "";
        string entitycode = Session["entitycode"].ToString();

        try
        {
            soDt = new DataTable();
            oDt = new DataTable();
            string Cachekey = "ClaimsPayerSearch_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillsearchclaimsGridView();
            }

            soDt = (DataTable)Cache[Cachekey];
            oDt = soDt.Copy();
            oDt.Columns["refno"].ColumnName = "Ref No.";
            oDt.Columns["PR_NAME"].ColumnName = "Patient Name";
            oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
            oDt.Columns["PR_TPA"].ColumnName = "Payer";

            oDt.Columns["TPAZONE"].ColumnName = "Zone";
            oDt.Columns["PR_POLNO"].ColumnName = "Policy/Card No.";
            oDt.Columns["PR_MOBILE"].ColumnName = "Mobile";
            oDt.Columns["EMPLOYEENAME"].ColumnName = "Main Member/ Employee";
            oDt.Columns["PR_CORP"].ColumnName = "Corporate/ Society";
            oDt.Columns["CITY"].ColumnName = "City";
            oDt.Columns["PR_TPAID"].ColumnName = "Member Id";
            oDt.Columns["TOTALAPPAMOUNT"].ColumnName = "PreAuth App Amt.";
            oDt.Columns["AUTHORIZEDTIME"].ColumnName = "PreAuth Process Time";
            oDt.Columns["CLAIMSUBTIME"].ColumnName = "Claim Submit Time";
            oDt.Columns["CLAIMPROTIME"].ColumnName = "Process Time";
            oDt.Columns["treatmentcost"].ColumnName = "Bill Amt";
            oDt.Columns["CLAIMAPPAMOUNT"].ColumnName = "App Amt";
            oDt.Columns["claimstatus"].ColumnName = "Claim Status";

            oDt.Columns.Remove("dateorder");
            oDt.Columns.Remove("dateorder1");
            oDt.Columns.Remove("ClaimProcesTime");

            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=ClaimsPayerMISReport.xls");
            Response.Write(strBody);
            Response.End();
        }

        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. !!";

        }
        finally
        {
            if (oDt != null)
                oDt.Dispose();
            if (soDt != null)
                soDt.Dispose();
        }
    }

    protected void GridMember_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (GridMember.Columns[0].Visible == true)
                {
                    HyperLink rereqlink = (HyperLink)e.Row.Cells[0].Controls[0];
                    rereqlink.Visible = false;
                }
                string claimstatus = e.Row.Cells[17].Text;
                string memberid = e.Row.Cells[3].Text;
                if (claimstatus == "UNSUBMITTED")
                {
                    HyperLink hyperlink = (HyperLink)e.Row.Cells[1].Controls[0];
                    hyperlink.NavigateUrl = "~/CGHS/ClaimSubmit.aspx?refno=" + hyperlink.Text ;
                   
                }

                else if (claimstatus == "NEED MORE INFO")
                {
                    if (GridMember.Columns[0].Visible == true)
                    {
                        HyperLink rereqlink = (HyperLink)e.Row.Cells[0].Controls[0];
                        rereqlink.Visible = true;
                    }
                }
                else if (claimstatus == "DENIED")
                {
                    if (GridMember.Columns[0].Visible == true)
                    {
                        HyperLink rereqlink = (HyperLink)e.Row.Cells[0].Controls[0];
                        rereqlink.Visible = true;
                    }
                }
                else if (claimstatus == "SUBMITTED")
                {
                    if (GridMember.Columns[0].Visible == true)
                    {
                        HyperLink rereqlink = (HyperLink)e.Row.Cells[0].Controls[0];
                        rereqlink.Visible = true;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. !!" ;

        }
    }

    #endregion

    #region PRIVATE METHODS

    public void getAffHospitals()
    {
        objNewEntityBAL = new NewEntityBAL();
        DataTable getAffHospDT = null;
        string entitycode = Convert.ToString(Session["entitycode"]);
        string keyEntityCodeCahe = entitycode + "_AFF";
        try
        {
            getAffHospDT = new DataTable();
            if (Cache[keyEntityCodeCahe] == null)
            {
                objNewEntityBAL.getAffEntities(entitycode, "T");
            }
            getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
            ddlhosp.DataSource = getAffHospDT;
            ddlhosp.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            ddlhosp.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            getAffHospDT.DefaultView.Sort = Convert.ToString(getAffHospDT.Columns[1].ColumnName);
            ddlhosp.DataBind();
            ddlhosp.Items.Insert(0, "  Select Hospital ");
        }
        finally
        {
            objNewEntityBAL = null;
            if (getAffHospDT != null)
                getAffHospDT.Dispose();
        }

    }

    public void getTPAZOne()
    {
        objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;

        try
        {
            zonedt = new DataTable();
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            
            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(entitycode))
                {
                    flag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DDLtpaZone.Items.Insert(i, Zonename[i]);
                        DDLtpaZone.Items[i].Value = Zonename[i];
                    }
                    SortDDL(DDLtpaZone);
                    break;
                }
            }
            if (!flag)
            {
                if (Application["TPAZONE"] == null)
                {
                   Application["TPAZONE"] = (DataTable)Cache["AffZone"];
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataBind();
                SortDDL(DDLtpaZone);
                DDLtpaZone.Items.Insert(0, "Select Payer Zone");
            }
            if (entitycode.Contains("CGHS"))
            {
                DDLtpaZone.Items.Insert(0, "Select CGHS Dispensary");
                DDLtpaZone.Items[0].Value = "0";
            }
            else if (entitycode.Contains("ECHS"))
            {
                DDLtpaZone.Items.Insert(0, "Select ECHS Polyclinics");
                DDLtpaZone.Items[0].Value = "0";
            }
            else
            {
                DDLtpaZone.Items.Insert(0, "Select Payer Zone");
                DDLtpaZone.Items[0].Value = "0";
            }
        }
        finally
        {
            objZoneBAL = null;  
            if (zonedt != null)
                zonedt.Dispose();
        }

    }

    public void FillsearchclaimsGridView()
    {
        objClaimsBAL = new ClaimsBAL();
        DataTable globalDataTable = null;
        string entitycode = Convert.ToString(Session["entitycode"]);
        string btntype = "";
        string hosptname = "";
        string zone = "";
        string Searchkey = "";
        try
        {
            globalDataTable = new DataTable();
            btntype = Convert.ToString(ViewState["btntype"]);

            if (ddlhosp.SelectedIndex > 0)
            {
                hosptname = ddlhosp.SelectedValue.Trim();
            }

            if (DDLtpaZone.SelectedIndex > 0)
            {
               zone = DDLtpaZone.SelectedItem.Text.Trim();
            }
            Searchkey = Textsearch.Text.Trim().ToLower();
            
            globalDataTable= objClaimsBAL.FillPayersearchclaimsGridView(entitycode, btntype, hosptname, zone, Searchkey);
            string Cachekey = "ClaimsPayerSearch_" + Session.SessionID;
            Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (globalDataTable.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Network exception. Please Email nithya.k@remedinet.com !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString()+ "There seems to be an exception. Please Email nithya.k@remedinet.com !!";
        }
        finally
        {
            objClaimsBAL = null;
            if (globalDataTable != null)
                globalDataTable.Dispose();
        }
    }

    private bool ValidateSearch()
    {
        bool result = true;

        string Searchkey = Textsearch.Text.Trim().ToLower();

        if (Searchkey.Length < 4)
        {
            result = false;
            Lblmsg.Text = "Please enter search input of atleast 4 characters !!";
        }

        return result;
    }

    public string DataTable2ExcelString(System.Data.DataTable oDt)
    {
        StringBuilder sbTop = new StringBuilder();
        sbTop.Append("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" ");//excel sheet line
        sbTop.Append("<xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>" + oDt.TableName + "</x:Name><x:WorksheetOptions>");
        sbTop.Append("<x:ProtectStructure>False</x:ProtectStructure><x:ProtectWindows>False</x:ProtectWindows></x:ExcelWorkbook></xml>");
        sbTop.Append("<![endif]--></head><body><table>");
        string bottom = "</table></body></html>";
        StringBuilder sb = new StringBuilder();
        //Header
        sb.Append("<tr>");
        for (int i = 0; i < oDt.Columns.Count; i++)
        {
            sb.Append("<td><b>" + oDt.Columns[i].ColumnName + "</b></td>");
        }
        sb.Append("</tr>");

        //Items
        for (int x = 0; x < oDt.Rows.Count; x++)
        {
            if (x % 2 == 0)
            {
                sb.Append("<tr>");
            }
            else
            {
                sb.Append("<tr>");
            }
            for (int i = 0; i < oDt.Columns.Count; i++)
            {

                sb.Append("<td>" + oDt.Rows[x][i] + "</td>");

            }
            sb.Append("</tr>");
        }
        string SSxml = sbTop.ToString() + sb.ToString() + bottom;
        return SSxml;
    }

    private void SortDDL(DropDownList objDDL)
    {
        ArrayList textList = null;
        ArrayList valueList = null;
        try
        {
            textList = new ArrayList();
            valueList = new ArrayList();
            foreach (ListItem li in objDDL.Items)
            {
                textList.Add(li.Text);
            }
            textList.Sort();
            foreach (object item in textList)
            {
                string value = objDDL.Items.FindByText(item.ToString()).Value;
                valueList.Add(value);
            }
            objDDL.Items.Clear();
            for (int i = 0; i < textList.Count; i++)
            {
                ListItem objItem = new ListItem(textList[i].ToString(), valueList[i].ToString());
                objDDL.Items.Add(objItem);
            }
        }
        finally
        {
            if (textList != null)
                textList = null;
            if (valueList != null)
                valueList = null;

        }
    }

    #endregion

}
