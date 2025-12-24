using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class HighEnd_HighEndInbox : System.Web.UI.Page
{
    int CacheExp = 5;
    ZoneBAL objZoneBAL = new ZoneBAL();
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    MasterTypeBAL objMasterTypeBAL = null;
    HighEndBAL objHighEndBAL = null;
    HelperBAL objHelperBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();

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
                message.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "HIGHEND_Inbox";
                dgrdsearch.DataSourceID = "ObjectDataSource1";                 

                string Cachekey = "HIGHEND_Inbox_" + Session.SessionID;
                if (!IsPostBack)
                {
                    objMasterTypeBAL = new MasterTypeBAL();
                    Err_Text = objMasterTypeBAL.GetMasterTypeDataSet("ERROR", "HSPRINT");

                    Page.Form.DefaultButton = ImageButton2.UniqueID;
                    getAffHospitals();
                    getTPAZOne();

                    objHelperBAL = new HelperBAL();
                    statusDDL.Items.AddRange(objHelperBAL.GetAllHighEndStatus());

                    statusDDL.Items.RemoveAt(31);
                    statusDDL.Items.RemoveAt(30);
                    statusDDL.Items.RemoveAt(29);
                    //statusDDL.Items.RemoveAt(28);
                    //statusDDL.Items.RemoveAt(27);
                    //statusDDL.Items.RemoveAt(26);

                    statusDDL.Items.RemoveAt(7);
                    statusDDL.Items.RemoveAt(6);
                    statusDDL.Items.RemoveAt(5);

                    string entitycode = Session["entitycode"].ToString();
                    string userrole = Convert.ToString(Session["userRole"]);                    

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
                    if (Session["tpaZone"].ToString().Length > 0)
                    {
                        DDLtpaZone.SelectedIndex = Convert.ToInt32(Session["zoneIndex"]);
                    }
                    Cache.Remove(Cachekey);  
                    FillHighEndGridView();
                }
                else
                {
                    Session["msg"] = "";
                    LBLmsg.Text = "";
                }

                int pageIndex = 0;
                if (Session["HighEnd_PageIndex"] != null)
                {
                    pageIndex = Convert.ToInt32(Session["HighEnd_PageIndex"]);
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
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BTNunprocessed_ServerClick(object sender, EventArgs e)
    {
        try
        {
            ViewState["HighEnd_BtnType"] = "UnProcessed";
            if (DDLtpaZone.SelectedIndex > 0)
            {
                string tpaZone = DDLtpaZone.SelectedItem.Text;
                tpaZone = tpaZone.Trim();
                int zoneIndex = DDLtpaZone.SelectedIndex;
                Session.Add("tpaZone", tpaZone);
                Session.Add("zoneIndex", zoneIndex);
            }
            else
            {
                Session.Add("tpaZone", "");
            }
            string Cachekey = "HIGHEND_Inbox_" + Session.SessionID;
            Cache.Remove(Cachekey);
            FillHighEndGridView();
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNunprocessed_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNunprocessed_ServerClick ->  " + ex.ToString() + " There seems to be an exception. Please inform the IT Team.");
        }
    }

    protected void BTNprocessed_ServerClick(object sender, EventArgs e)
    {
        try
        {
            ViewState["HighEnd_BtnType"] = "Processed";
            if (DDLtpaZone.SelectedIndex > 0)
            {
                string tpaZone = DDLtpaZone.SelectedItem.Text;
                tpaZone = tpaZone.Trim();
                int zoneIndex = DDLtpaZone.SelectedIndex;
                Session.Add("tpaZone", tpaZone);
                Session.Add("zoneIndex", zoneIndex);
            }
            else
            {
                Session.Add("tpaZone", "");
            }
            string Cachekey = "HIGHEND_Inbox_" + Session.SessionID;
            Cache.Remove(Cachekey);
            FillHighEndGridView();
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNprocessed_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNprocessed_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnall_ServerClick(object sender, EventArgs e)
    {
        try
        {
            ViewState["HighEnd_BtnType"] = "AllTransaction";
            if (DDLtpaZone.SelectedIndex > 0)
            {
                string tpaZone = DDLtpaZone.SelectedItem.Text;
                tpaZone = tpaZone.Trim();
                int zoneIndex = DDLtpaZone.SelectedIndex;
                Session.Add("tpaZone", tpaZone);
                Session.Add("zoneIndex", zoneIndex);
            }
            else
            {
                Session.Add("tpaZone", "");
            }
            string Cachekey = "HIGHEND_Inbox_" + Session.SessionID;
            Cache.Remove(Cachekey);
            FillHighEndGridView();
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnall_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnall_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnsearch_ServerClick(object sender, ImageClickEventArgs e)
    {
        string userrole = Convert.ToString(Session["userRole"]);
        DataTable globalDataTable = null;
        try
        {
            string userName = txtname.Value.Trim().ToUpper();
            string refno = txtRefNo.Value.Trim();
            string cardNo = txtCardNo.Value.Trim();
            string urnNo = txtUrnNo.Value.Trim();
            string category = string.Empty;
            string status = string.Empty;
            string subcategory = string.Empty;

            ViewState["HighEnd_BtnType"] = "Search";
            if (DDLtpaZone.SelectedIndex > 0)
            {
                string tpaZone = DDLtpaZone.SelectedItem.Text;
                tpaZone = tpaZone.Trim();
                int zoneIndex = DDLtpaZone.SelectedIndex;
                Session.Add("tpaZone", tpaZone);
                Session.Add("zoneIndex", zoneIndex);
            }
            else
            {
                Session.Add("tpaZone", "");
            }
            string btntype = Convert.ToString(ViewState["HighEnd_BtnType"]);
            if (!((userName.Length > 2) || (refno.Length > 2) || (urnNo.Length > 2) || (cardNo.Length > 2) || (ddltpa.SelectedIndex > 0) || (statusDDL.SelectedIndex > 0) ))
            {
                message.Text = "Please enter search input with minimum 3 characters or Select Hospital.";
            }
            else
            {                
                string entitycode = string.Empty;   
                string tpaZone = Convert.ToString(Session["tpaZone"]);
                string ddlTpaZoneStr = "";
                string ddlTpaStr = "";
                if (DDLtpaZone.SelectedIndex > 0)
                {
                    ddlTpaZoneStr = DDLtpaZone.SelectedItem.Text.Trim();
                }
                if (statusDDL.SelectedIndex != 0)
                {
                    status = statusDDL.SelectedItem.Text;
                }

                string entitytype = Session["entitytype"].ToString();
                if (entitytype == "T")
                {
                    entitycode = Session["entitycode"].ToString();
                    ddlTpaStr= ddltpa.SelectedIndex > 0 ? ddltpa.SelectedValue.Trim() : string.Empty;
                }
                else
                {
                    entitycode = ddltpa.SelectedIndex > 0 ? ddltpa.SelectedValue.Trim() : string.Empty;
                    ddlTpaStr = Session["entitycode"].ToString();
                }

                string searchQuery = Convert.ToString(ViewState["searchQuery"]);
                string caseType = "all";
                objHighEndBAL = new HighEndBAL();
                globalDataTable = objHighEndBAL.GetHighEndInboxSearch(entitycode, userrole, refno, userName, urnNo, cardNo, ddlTpaZoneStr, ddlTpaStr, status);
                string Cachekey = "HIGHEND_Inbox_" + Session.SessionID;
                Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
                dgrdsearch.AllowSorting = true;
                txtname.Value = "";

                if (globalDataTable.Rows.Count < 1)
                {
                    message.Text = "There is no Item to Show.";
                }
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnsearch_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnsearch_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }

    protected void dgrdsearch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "HIGHEND_Inbox_" + Session.SessionID;

            if (Cache[Cachekey] == null)
            {
                FillHighEndGridView();
            }

            dgrdsearch.PageIndex = e.NewPageIndex;
            Session["HighEnd_PageIndex"] = dgrdsearch.PageIndex;
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
                    Object ob_reffno = DataBinder.Eval(e.Row.DataItem, "refno");
                    string reffno = ob_reffno.ToString();

                    HyperLink hypreffno = (HyperLink)e.Row.Cells[2].Controls[0];
                    hypreffno.NavigateUrl = QueryStringModule.Encrypt(hypreffno.NavigateUrl);

                    //Locking
                    Button lnkUnLock = (Button)e.Row.FindControl("lnkUnLock");
                    lnkUnLock.CommandArgument = e.Row.RowIndex.ToString();
                    string userID = Convert.ToString(Session["userid"]);
                    string userrole = Convert.ToString(Session["userRole"]);
                    System.Web.UI.WebControls.ImageButton imglock = (System.Web.UI.WebControls.ImageButton)e.Row.Cells[1].Controls[1];

                    string cachkey = "HIGHENDDRAFT" + reffno + userrole;
                    if (userrole.Contains("Head"))
                    {
                        cachkey = "HIGHENDDRAFT" + reffno + "Claims Head";
                    }
                    if (Cache[cachkey] != null)
                    {
                        string lockedby = Convert.ToString(Cache[cachkey]);
                        if (lockedby != userID)
                        {
                            imglock.ImageUrl = "~/images/lock.jpg";
                        }
                        else
                        {
                            imglock.Visible = false;
                            lnkUnLock.Visible = true;
                        }
                    }
                    else
                    {
                        imglock.Visible = false;
                    }
                    //Locking


                    //status 
                    if (userrole.ToString() == "HighEnd DMO")
                    {
                        string status = e.Row.Cells[11].Text.Trim();
                        if (status.ToLower().Contains("approved"))
                        {
                            e.Row.Cells[11].Text = "";
                        }
                    }

                }
            }
            catch (HttpException ex)
            {
                LBLmsg.Text = Err_Text;
                appErr.Err_Log_Write("dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
            }
            catch (Exception ex)
            {
                LBLmsg.Text = Err_Text;
                appErr.Err_Log_Write("dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
            if (type.Equals("UnLock"))
            {
                int index = Convert.ToInt32(e.CommandArgument);
                string refno = dgrdsearch.DataKeys[index].Values["refno"].ToString();
                string userrole = Convert.ToString(Session["userRole"]);
                string cachkey = "HIGHENDDRAFT" + refno + userrole;
                Cache.Remove(cachkey);
                LBLmsg.Text = "HighEnd for Ref No: " + refno + " has been Unlocked.";
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_OnRowCommand ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_OnRowCommand ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void FillHighEndGridView()
    {
        DataTable globalDataTable = null;
        try
        {
            string status = "";
            string refno = "";
            string hospcode = "";  //Convert.ToString(Session["PPN_HospCode"]);
            string BtnType = Convert.ToString(ViewState["HighEnd_BtnType"]);
            string userid = Convert.ToString(Session["userid"]);
            string entitycode = "";

            string entitytype = Session["entitytype"].ToString();

            if (entitytype == "H")
            {
                hospcode = Session["entitycode"].ToString();
                if (ddltpa.SelectedIndex > 0)
                {
                    entitycode = ddltpa.SelectedItem.Value;
                }
            }
            else
            {
                entitycode = Session["entitycode"].ToString();
                if (ddltpa.SelectedIndex > 0)
                {
                    hospcode = ddltpa.SelectedItem.Value;
                }
            }

            if (txtRefNo.Value.Length > 3)
            {
                refno = txtRefNo.Value;
            }

            if (statusDDL.SelectedIndex != 0)
            {
                status = statusDDL.SelectedItem.Text;
            }
           
            string sess_tpaZone = "";
            if (DDLtpaZone.SelectedIndex > 0)
            {
                sess_tpaZone = DDLtpaZone.SelectedItem.Text.Trim();
            }
            string userrole = Convert.ToString(Session["userRole"]);
            
            string Cachekey = "HIGHEND_Inbox_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                string caseType = userrole.ToLower() == "viewer" ? "nothighend" : "all";
                objHighEndBAL = new HighEndBAL();
                globalDataTable = objHighEndBAL.GetHighEndInbox(100, entitycode, userrole, BtnType, hospcode, sess_tpaZone, refno, status, userid);
                Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                dgrdsearch.AllowSorting = true;
                if (globalDataTable.Rows.Count < 1)
                {
                    message.Text = "\n There is no Item to Show.";
                }
            }
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }

    private void getAffHospitals()
    {
        DataTable getAffHospDT = null;

        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string entitytype = Convert.ToString(Session["entitytype"]);

            lblProvider.Text = entitytype == "H" ? "Payer" : "Hospital";

            string keyEntityCodeCahe = entitycode + "_AFF";
            getAffHospDT = new DataTable();

            if (Cache[keyEntityCodeCahe] == null)
            {
                new NewEntityBAL().getAffEntities(entitycode, entitytype);
            }

            if (Cache[keyEntityCodeCahe] != null)
            {
                getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
                ddltpa.DataSource = getAffHospDT;
                ddltpa.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
                ddltpa.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
                ddltpa.DataBind();
            }

            ddltpa.Items.Insert(0, "  All ");
        }
        finally
        {
            if (getAffHospDT != null) getAffHospDT.Dispose();
        }
    }

    private void getTPAZOne()
    {
        DataTable zonedt = null;

        try
        {
            string entitycode = Session["entitycode"].ToString();

            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }

            zonedt = new DataTable();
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
}