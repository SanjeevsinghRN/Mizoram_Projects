using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class HighEnd_HighEndCorpusAmountInbox : System.Web.UI.Page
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
                ObjectDataSource1.TypeName = "HIGHEND_CORPUS_AMOUNT";
                dgrdsearch.DataSourceID = "ObjectDataSource1";

                string Cachekey = "HIGHEND_CORPUS_AMOUNT" + Session.SessionID;
                if (!IsPostBack)
                {
                    objMasterTypeBAL = new MasterTypeBAL();
                    Err_Text = objMasterTypeBAL.GetMasterTypeDataSet("ERROR", "HSPRINT");

                    Page.Form.DefaultButton = ImageButton2.UniqueID;
                    getAffHospitals();

                    getTPAZOne();



                    string entitycode = Session["entitycode"].ToString();
                    string userrole = Convert.ToString(Session["userRole"]);

                    GetAllHighEndPackages(entitycode);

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
                    FillHighEndCorpusGridView();
                    //downloadexcel.Visible = false;
                }
                else
                {
                    Session["msg"] = "";
                    LBLmsg.Text = "";
                }

                int pageIndex = 0;
                if (Session["HIGHEND_CORPUS_AMOUNT"] != null)
                {
                    pageIndex = Convert.ToInt32(Session["HIGHEND_CORPUS_AMOUNT"]);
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
            string Cachekey = "HIGHEND_CORPUS_AMOUNT" + Session.SessionID;
            Cache.Remove(Cachekey);
            FillHighEndCorpusGridView();
            //downloadexcel.Visible = false;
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
            string Cachekey = "HIGHEND_CORPUS_AMOUNT" + Session.SessionID;
            Cache.Remove(Cachekey);
            FillHighEndCorpusGridView();
            //downloadexcel.Visible = true;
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

    //protected void btnall_ServerClick(object sender, EventArgs e)
    //{

    //}

    protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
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
            string subcategory = string.Empty;
            string package = string.Empty;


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
            if (!((userName.Length > 2) || (refno.Length > 2) || (urnNo.Length > 2) || (cardNo.Length > 2) || (ddltpa.SelectedIndex > 0) ||  (ddlPackage.SelectedIndex > 0)))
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
                //if (statusDDL.SelectedIndex != 0)
                //{
                //    status = statusDDL.SelectedItem.Text;
                //}
                if (ddlPackage.SelectedIndex != 0)
                {
                    package = ddlPackage.SelectedItem.Text;
                }


                string entitytype = Session["entitytype"].ToString();
                if (entitytype == "T")
                {
                    entitycode = Session["entitycode"].ToString();
                    ddlTpaStr = ddltpa.SelectedIndex > 0 ? ddltpa.SelectedValue.Trim() : string.Empty;
                }
                else
                {
                    entitycode = ddltpa.SelectedIndex > 0 ? ddltpa.SelectedValue.Trim() : string.Empty;
                    ddlTpaStr = Session["entitycode"].ToString();
                }

                string searchQuery = Convert.ToString(ViewState["searchQuery"]);
                string caseType = "all";
                objHighEndBAL = new HighEndBAL();
                globalDataTable = objHighEndBAL.GetHighEndCorpusAmountInboxSearch(entitycode, userrole, refno, userName, urnNo, cardNo, ddlTpaZoneStr, ddlTpaStr, package);
                string Cachekey = "HIGHEND_CORPUS_AMOUNT" + Session.SessionID;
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
            string Cachekey = "HIGHEND_CORPUS_AMOUNT" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillHighEndCorpusGridView();
            }
            dgrdsearch.PageIndex = e.NewPageIndex;
            Session["Claim_PageIndex"] = e.NewPageIndex;
        }
        
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text = ex.ToString() + "There seems to be an HttpException. Please Inform the IT Team.";
            message.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
            message.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an exception. Please inform the IT Team.");
        }
    }

    protected void dgrdsearch_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink hyper = (HyperLink)e.Row.Cells[2].Controls[0];
            string url = hyper.NavigateUrl.ToString();
            hyper.NavigateUrl = QueryStringModule.Encrypt(url);
        }
    }

    protected void dgrdsearch_RowCommand1(object sender, GridViewCommandEventArgs e)
    {

    }


    //FUNTIONS & METHODS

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

    private void GetAllHighEndPackages(string entitycode)
    {
        try
        {
            DataTable dt = new HighEndBAL().GetAllHighEndPackages(entitycode);
            ddlPackage.Items.Clear();
            ddlPackage.DataSource = dt;
            ddlPackage.DataTextField = Convert.ToString(dt.Columns["PROCEDURENAME"]);
            ddlPackage.DataValueField = Convert.ToString(dt.Columns["PROCEDURENAME"]);
            ddlPackage.DataBind();
            ddlPackage.Items.Insert(0, "Select");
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

    private void FillHighEndCorpusGridView()
    {
        DataTable globalDataTable = null;
        try
        {
            
            string refno = "";
            string hospcode = "";  //Convert.ToString(Session["PPN_HospCode"]);
            string BtnType = Convert.ToString(ViewState["HighEnd_BtnType"]);
            string userid = Convert.ToString(Session["userid"]);
            string entitycode = "";
            string package = "";
            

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

            //if (statusDDL.SelectedIndex != 0)
            //{
            //    status = statusDDL.SelectedItem.Text;
            //}
            if(ddlPackage.SelectedIndex != 0)
            {
                package = ddlPackage.SelectedItem.Text;
            }

            string sess_tpaZone = "";
            if (DDLtpaZone.SelectedIndex > 0)
            {
                sess_tpaZone = DDLtpaZone.SelectedItem.Text.Trim();
            }
            string userrole = Convert.ToString(Session["userRole"]);

            string Cachekey = "HIGHEND_CORPUS_AMOUNT" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                string caseType = userrole.ToLower() == "viewer" ? "nothighend" : "all";
                objHighEndBAL = new HighEndBAL();
                globalDataTable = objHighEndBAL.GetHighEndCorpusAmount(100, entitycode,userrole, BtnType, hospcode, sess_tpaZone,refno, package, userid);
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

    //protected void BTNMIS_Click(object sender, EventArgs e)
    //{

    //}

    //protected void ExcelImageBtn_Click(object sender, EventArgs e)
    //{

    //}

    protected void btnunsubmitted_ServerClick(object sender, EventArgs e)
    {
        try
        {
            ViewState["HighEnd_BtnType"] = "unsubmitted";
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
            string Cachekey = "HIGHEND_CORPUS_AMOUNT" + Session.SessionID;
            Cache.Remove(Cachekey);
            FillHighEndCorpusGridView();
            //downloadexcel.Visible = false;
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnunsubmitted_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnunsubmitted_ServerClick ->  " + ex.ToString() + " There seems to be an exception. Please inform the IT Team.");
        }
    }
}