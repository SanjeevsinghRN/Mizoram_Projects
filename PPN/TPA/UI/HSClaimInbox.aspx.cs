using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PPN_Hospital_UI_HospitalClaimInbox : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ClaimsBAL objClaimsBAL =null;
    string datequery = "";
    string filterQuery = "";
    string CachePPNAll = "";
    string CachePPNP = "";
    string CachePPNUP = "";
    string CachePPNS = "";
    string CachePPN_Search = "";   
    int CacheExp = 5;
    int inboxsize = 16;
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
            ObjectDataSource1.TypeName = "HSClaimInbox";
            dgrdsearch.DataSourceID = "ObjectDataSource1";

            if (!IsPostBack)
            {
                getAffHospitalsAndTPA();

                CachePPNAll = Session["entitycode"].ToString() + "_PPNALL_C";
                if (Cache[CachePPNAll] == null)
                {
                    GetClaimAllObj();
                }
                Session.Add("ButtonType", "all");
                ViewState["filterQry"] = "";
            }

        }
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            lblmsg.Text = ex.ToString();
        }
    }    
 
    protected void BTNsub_Click(object sender, EventArgs e)
    {
        DataTable globalDataTable = null;
        DataTable newdt = null;
        try
        {
            Session["ButtonType"] = "submitted";
            CachePPNS = Session["entitycode"].ToString() + "_PPNS_C";
            if (Cache[CachePPNS] == null)
            {
                string filterQuery = "claimstatus='SUBMITTED'";
                string sortexpr = "dateorder asc";
                newdt = new DataTable();
                newdt = GetCacheObject(filterQuery, sortexpr);
                Cache.Insert(CachePPNS, newdt, null, DateTime.Now.AddMinutes(CacheExp), TimeSpan.Zero);
            }
            globalDataTable = new DataTable();
            globalDataTable = (DataTable)Cache[CachePPNS];
            if (ddltpa.SelectedIndex > 0 || Txthospcode.Value.Length > 0)
            {
                GetSearchGDT(globalDataTable);
                CachePPN_Search = "PPNSearch_" + Session.SessionID;
                globalDataTable = (DataTable)Cache[CachePPN_Search];
            }
            if (globalDataTable.Rows.Count < 0)
            {
                lblmsg.Text = "There is no item to show";
            }
        }
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (newdt != null)
            {
                newdt.Dispose();
            }
            if (globalDataTable != null)
            {
                globalDataTable.Dispose();
            }
        }
    }
    
    protected void BTNUnProcessed_Click(object sender, EventArgs e)
    {
        DataTable globalDataTable = null;
        DataTable newdt = null;
        try
        {
            Session["ButtonType"] = "unprocessed";
            CachePPNUP = Session["entitycode"].ToString() + "_PPNUP_C";
            if (Cache[CachePPNUP] == null)
            {
                string filterQuery = "CLAIMRESPSTATUS is Null and CLAIMSTATUS not = 'UNSUBMITTED'";
                ViewState["filterQry"] = filterQuery;
                string sortexpr = "dateorder asc";
                newdt = new DataTable();
                newdt = GetCacheObject(filterQuery, sortexpr);
                Cache.Insert(CachePPNUP, newdt, null, DateTime.Now.AddMinutes(CacheExp), TimeSpan.Zero);
            }
            globalDataTable = new DataTable();
            globalDataTable = (DataTable)Cache[CachePPNUP];

            if (ddltpa.SelectedIndex > 0 || Txthospcode.Value.Length > 0)
            {
                GetSearchGDT(globalDataTable);
                CachePPN_Search = "PPNSearch_" + Session.SessionID;
                globalDataTable = (DataTable)Cache[CachePPN_Search];
            }
        }
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (newdt != null)
            {
                newdt.Dispose();
            }
            if (globalDataTable != null)
            {
                globalDataTable.Dispose();
            }        
        }
   
    }

    protected void BTNProcessed_Click(object sender, EventArgs e)
    {
        DataTable globalDataTable = null;
        DataTable newdt = null;
        try
        {
            Session["ButtonType"] = "processed";
            CachePPNP = Session["entitycode"].ToString() + "_PPNP_C";
            if (Cache[CachePPNP] == null)
            {
                string filterQuery = "CLAIMRESPSTATUS is Not Null";
                string sortexpr = "CLAIMPROCESSTIME desc";
                newdt = new DataTable();
                newdt = GetCacheObject(filterQuery, sortexpr);
                Cache.Insert(CachePPNP, newdt, null, DateTime.Now.AddMinutes(CacheExp), TimeSpan.Zero);
            }
                globalDataTable = new DataTable();
                globalDataTable = (DataTable)Cache[CachePPNP];

            if (ddltpa.SelectedIndex > 0 || Txthospcode.Value.Length > 0)
            {
                GetSearchGDT(globalDataTable);
                CachePPN_Search = "PPNSearch_" + Session.SessionID;

                globalDataTable = (DataTable)Cache[CachePPN_Search];
            }
        }
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (newdt != null)
            {
                newdt.Dispose();
            }
            if (globalDataTable != null)
            {
                globalDataTable.Dispose();
            }
        }
    
    }

    protected void dgrdsearch_PageIndexChanging1(object sender, GridViewPageEventArgs e)
    {      
        DataTable newdt = null;
        DataTable globalDataTable = null;
        string btntype = "";
        try
        {
            if (Session["ButtonType"] != null)
            {
                btntype = Session["ButtonType"].ToString().ToLower();
            }
            switch (btntype)
            {
                case "all":
                    CachePPNAll = Session["entitycode"].ToString() + "_PPNALL_C";
                    if (Cache[CachePPNAll] == null)
                    {
                        GetClaimAllObj();
                    }
                    globalDataTable = (DataTable)Cache[CachePPNAll];
                    break;
                case "processed":
                    CachePPNP = Session["entitycode"].ToString() + "_PPNP_C";
                    if (Cache[CachePPNP] == null)
                    {
                        string filterQuery = "CLAIMRESPSTATUS is Not Null";
                        string sortexpr = "CLAIMPROCESSTIME desc";
                        newdt = GetCacheObject(filterQuery, sortexpr);
                        Cache.Insert(CachePPNP, newdt, null, DateTime.Now.AddMinutes(CacheExp), TimeSpan.Zero);
                    }
                    globalDataTable = (DataTable)Cache[CachePPNP];
                    break;
                case "unprocessed":
                    CachePPNUP = Session["entitycode"].ToString() + "_PPNUP_C";
                    if (Cache[CachePPNUP] == null)
                    {
                        string filterQuery = "CLAIMRESPSTATUS is Null and claimstatus not ='UNSUBMITTED'";
                        string sortexpr = "dateorder asc";
                        newdt = GetCacheObject(filterQuery, sortexpr);
                        Cache.Insert(CachePPNUP, newdt, null, DateTime.Now.AddMinutes(CacheExp), TimeSpan.Zero);
                    }
                    globalDataTable = (DataTable)Cache[CachePPNUP];
                    break;
                case "submitted":
                    CachePPNS = Session["entitycode"].ToString() + "_PPNS_C";
                    if (Cache[CachePPNS] == null)
                    {
                        string filterQuery = "claimstatus='SUBMITTED'";
                        string sortexpr = "dateorder asc";
                        newdt = GetCacheObject(filterQuery, sortexpr);
                        Cache.Insert(CachePPNS, newdt, null, DateTime.Now.AddMinutes(CacheExp), TimeSpan.Zero);
                    }
                    globalDataTable = (DataTable)Cache[CachePPNS];
                    break;

                case "search":
                    CachePPN_Search = "PPNSearch_" + Session.SessionID;
                    if (Cache[CachePPN_Search] == null)
                    {
                        GetClaimAllObj();
                        globalDataTable = (DataTable)Cache[CachePPNAll];
                        if (ddltpa.SelectedIndex > 0 || Txthospcode.Value.Length > 0)
                        {
                            GetSearchGDT(globalDataTable);
                            globalDataTable = (DataTable)Cache[CachePPN_Search];
                        }
                    }
                    else
                    {
                        globalDataTable = (DataTable)Cache[CachePPN_Search];
                    }
                    break;

                default:
                    CachePPNAll = Session["entitycode"].ToString() + "_PPNALL_C";
                    if (Cache[CachePPNAll] == null)
                    {
                        GetClaimAllObj();
                    }
                    globalDataTable = (DataTable)Cache[CachePPNAll];
                    break;

            }
            //  dgrdsearch.DataSource = globalDataTable;
            dgrdsearch.PageIndex = e.NewPageIndex;
            //dgrdsearch.DataBind(); 
        }
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (newdt != null)
            {
                newdt.Dispose();
            }
            if (globalDataTable != null)
            {
                globalDataTable.Dispose();
            }
        }
    }    

    protected void BTNsearch_Click1(object sender, ImageClickEventArgs e)
    {   
        DataTable newdt = null;
        DataTable globalDataTable = null;
        try
        {
            CachePPNAll = Session["entitycode"].ToString() + "_PPNALL_C";
            Session["ButtonType"] = "search";
            string hospcode = Txthospcode.Value;
            string tpacode = ddltpa.SelectedValue.ToString();
            string userName = txtname.Value.Trim().ToUpper();

            if (txtname.Value.Trim() != "")
            {
                if (userName.Contains("'"))
                {
                    userName = userName.Replace("'", "''");
                }
                filterQuery = filterQuery + " pr_name LIKE '%" + userName + "%'";

                if (Txthospcode.Value.Length > 0)
                {
                    filterQuery = filterQuery + " and tpacode='" + tpacode + "'";

                    if (ddltpa.SelectedIndex > 0)
                    {
                        filterQuery = filterQuery + " and tpacode='" + tpacode + "'";
                    }
                }
                else
                {
                    if (ddltpa.SelectedIndex > 0)
                    {
                        filterQuery = filterQuery + " and tpacode='" + tpacode + "'";
                    }
                }
            }
            else
            {
                if (Txthospcode.Value.Length > 0)
                {
                    filterQuery = filterQuery + "hospcode='" + hospcode + "'";

                    if (ddltpa.SelectedIndex > 0)
                    {
                        filterQuery = filterQuery + " and tpacode='" + tpacode + "'";
                    }
                }
                else
                {
                    if (ddltpa.SelectedIndex > 0)
                    {
                        filterQuery = filterQuery + "tpacode='" + tpacode + "'";
                    }
                }
            }

            if (Cache[CachePPNAll] == null)
            {
                GetClaimAllObj();
            }
            newdt = new DataTable();
            globalDataTable = new DataTable();
            globalDataTable = (DataTable)Cache[CachePPNAll];
            newdt = globalDataTable.Clone();

            DataRow[] dr = globalDataTable.Select(filterQuery);
            foreach (DataRow row in dr)
            {
                newdt.ImportRow(row);
            }

            CachePPN_Search = "PPNSearch_" + Session.SessionID;
            Cache.Insert(CachePPN_Search, newdt, null, DateTime.Now.AddMinutes(CacheExp), TimeSpan.Zero);
            if (globalDataTable.Rows.Count < 1)
            {
                lblmsg.Text = "There is no item to show";
            }
        }
        catch (Exception ex)
        {
            lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (newdt != null)
            {
                newdt.Dispose();
            }
            if (globalDataTable != null)
            {
                globalDataTable.Dispose();
            }
        }
    }
    #endregion

    #region PRIVATE METHODS
    public void getAffHospitalsAndTPA()
    {
        DataTable alltpaDT = null;
        try
        {
            alltpaDT = new DataTable();
            alltpaDT = (DataTable)Application["AllTPA"];
            ddltpa.DataSource = alltpaDT;
            ddltpa.DataTextField = Convert.ToString(alltpaDT.Columns[1]);
            ddltpa.DataValueField = Convert.ToString(alltpaDT.Columns[0]);
            ddltpa.DataBind();
            ddltpa.Items.Insert(0, "  All ");
        }
        finally
        {
            if (alltpaDT != null)
            {
                alltpaDT.Dispose();
            }
        }
    }

    protected DataTable GetCacheObject(string filterquery,string sortexpr)
    {
        DataTable newdt = null;
        try
        {
            CachePPNAll = Session["entitycode"].ToString() + "_PPNALL_C";
            if (Cache[CachePPNAll] != null)
            {
                Cache.Remove(CachePPNAll);
            }
            if (Cache[CachePPNAll] == null)
            {
                GetClaimAllObj();
            }
            newdt = new DataTable();
            DataTable globalDataTable = (DataTable)Cache[CachePPNAll];
            newdt = globalDataTable.Clone();
            DataRow[] dr = globalDataTable.Select(filterquery, sortexpr);
            foreach (DataRow row in dr)
            {
                newdt.ImportRow(row);
            }
        }
        catch (Exception ex)
        {
            lblmsg.Text = ex.ToString();
        }
        return newdt;
    }
        
    protected void GetSearchGDT(DataTable Gdt)
    {
        DataTable newdt = null;
        try
        {
            string hospcode = Txthospcode.Value;
            string tpacode = ddltpa.SelectedValue.ToString();
            string query = "";
            if (ddltpa.SelectedIndex > 0 && Txthospcode.Value.Length > 0)
            {
                query = "hospcode='" + hospcode + "' and tpacode='" + tpacode + "'";
            }
            else
            {
                if (ddltpa.SelectedIndex > 0)
                {
                    query = "tpacode='" + tpacode + "'";
                }
                else
                {
                    query = "hospcode='" + hospcode + "'";
                }
            }
            Session["ButtonType"] = "search";
            newdt = new DataTable();
            newdt = Gdt.Clone();
            DataRow[] dr = Gdt.Select(query);
            foreach (DataRow row in dr)
            {
                newdt.ImportRow(row);
            }

            CachePPN_Search = "PPNSearch_" + Session.SessionID;
            Cache.Insert(CachePPN_Search, newdt, null, DateTime.Now.AddMinutes(CacheExp), TimeSpan.Zero);
        }
        finally
        {
            if (newdt != null)
            {
                newdt.Dispose();
            }
        }
    }

    public void GetClaimAllObj()
    {
        string Conditionqry = "";
        DataTable globalDataTable = null;
        objClaimsBAL = new ClaimsBAL();
        try
        {
            globalDataTable = new DataTable();          
            string datequery = " AND CAST(CLAIMSUBTIME as datetime)>GETDATE() -" + inboxsize + " ";
            string orderquery = " Order By dateorder asc";          
            globalDataTable = objClaimsBAL.GetClaimInfoDetails(datequery, orderquery);
            CachePPNAll = Session["entitycode"].ToString() + "_PPNALL_C";
            Cache.Insert(CachePPNAll, globalDataTable, null, DateTime.Now.AddMinutes(CacheExp), TimeSpan.Zero);
            if (globalDataTable.Rows.Count <1)
            {
                lblmsg.Text = "There is no item to show";
            }
        }
        finally
        {
            objClaimsBAL = null;          
        }
    }
    #endregion
}
