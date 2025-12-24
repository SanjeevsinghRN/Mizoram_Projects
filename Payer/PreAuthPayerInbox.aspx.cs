/*'*************************************************************************************************
File Name			    : PreAuthPayerInbox.aspx.cs
Author Name		        : Shyjith.KV  
Date of creation	    : 26/02/2011
Summary				    : PreAuthPayerInbox is used to search all PreAuth request 
Revision History        :
Date                Changed By              Summary
--------------------------------------------------------------------------------------------------
[date changed]      [name]           		[summary of change made. You can place the 
                                                        Issue number if change is made against any
                                                        Issue else place a summary of change made.]
 
**************************************************************************************************/

using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Text;

public partial class Payer_PreAuthPayerInbox : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int CacheExp = 10;
    PreAuthBAL objPreAuthBAL = null;
    HelperBAL objHelperBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    ZoneBAL objZoneBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;

        try
        {
            objNewEntityBAL = new NewEntityBAL();

            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PreAuthPayerInbox";
                GridMember.DataSourceID = "ObjectDataSource1";

                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    string userrole = Session["userrole"].ToString().Trim();
                    string entitytype = Session["entitytype"].ToString();
                    if ((entitytype != "I") && (entitytype != "T"))
                    {
                        Response.Redirect("~/hConnect/LoginPPN.aspx");
                    }
                    else
                    {
                        getAffHospitals();
                        getTPAZOne();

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

                                    dt = (System.Data.DataTable)Cache[cachekey];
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
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. !!" + ex.Message;
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.Message;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            if (((Textsearch.Text.Length > 3)))
            {
                ViewState["searchQuery"] = "";
              FillsearchPreAuthGridView();   
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!"+ex.ToString();

        }
    }

    protected void BtnProc_Click(object sender, EventArgs e)
    {
         try
        {
            ViewState["selectQuery"] = @" and  TPARESPONSE is Not Null Order By dateorder1 desc";
            ViewState["searchQuery"] = " and CONVERT(DATETIME,datetime1,101) >= GETDATE()-30  ";
            FillProcessUnprocessPreAuth();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!";
        }
    }

    protected void BtnUnProc_Click(object sender, EventArgs e)
    {
         try
        {
            ViewState["selectQuery"] = @" and  TPARESPONSE is  Null Order By dateorder asc";
            ViewState["searchQuery"] = " and CONVERT(DATETIME,datetime1,101) >=GETDATE()-30  ";
            FillProcessUnprocessPreAuth();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!";
        }
    }

    protected void GridMember_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;

        try
        {
            string Cachekey = "PreAuthPayerInbox_" + Session.SessionID;

            if (Cache[Cachekey] == null)
            {
                FillsearchPreAuthGridView();
            }

            dt = (DataTable)Cache[Cachekey];
            GridMember.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. !!" + ex.Message;
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!";
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void BtnExcel_Click(object sender, EventArgs e)
    {
        DataTable soDt = null;
        DataTable oDt= null;
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Session["entitycode"].ToString();
       
        try
        {
            string Cachekey = "PreAuthPayerInbox_" + Session.SessionID;

            if (Cache[Cachekey] == null)
            {
              
                FillProcessUnprocessPreAuth();
            }

            soDt = (DataTable)Cache[Cachekey];
            oDt = soDt.Copy();
            oDt.Columns["refno"].ColumnName = "Ref ID";
            oDt.Columns["pr_name"].ColumnName = "Patient";
            oDt.Columns["hospname"].ColumnName = "Hospital";
            oDt.Columns["PR_TPAID"].ColumnName = "Member Id";
            oDt.Columns["PR_POLNO"].ColumnName = "Policy/Card No.";
            oDt.Columns["PR_MOBILE"].ColumnName = "Mobile";
            oDt.Columns["EMPLOYEENAME"].ColumnName = "Main Member/ Employee";
            oDt.Columns["PR_CORP"].ColumnName = "Corporate/ Society";
            oDt.Columns["TPAZONE"].ColumnName = "Zone";
            oDt.Columns["TOTALAPPAMOUNT"].ColumnName = "PreAuth App Amt.";
            oDt.Columns["AUTHORIZEDTIME"].ColumnName = "PreAuth Process Time";
            oDt.Columns["preauthstatus"].ColumnName = "PreAuth Status";
            oDt.Columns.Remove("CLAIMSTATUS");
            oDt.Columns.Remove("dateorder1");
            oDt.Columns.Remove("dateorder");

            objHelperBAL = new HelperBAL();
            string strBody = objHelperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=PreAuthPayerMISReport.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text =  "There seems to be an Exception. !!";
        }
        finally
        {
        if (oDt != null)
            oDt.Dispose();
        if (soDt != null)
            soDt.Dispose();
        objHelperBAL = null;
        }
    }

    protected void GridMember_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink Hlink = (HyperLink)e.Row.Cells[0].Controls[0];
                if (((GridView)sender).DataKeys[e.Row.RowIndex].Values[0].ToString() != "UNSUBMITTED")
                {
                    Hlink.Visible = false;
                }
                else
                {
                    Hlink.Visible = true;
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. !!" + ex.Message;
        }
        catch (System.Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. Please Email nithya.k@remedinet.com !!" + ex.Message;
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void getAffHospitals()
    {
        DataTable allhospDT = null;
        string entitycode = Session["entitycode"].ToString();
        string keyEntityCodeCahe = entitycode + "_AFF";

        try
        {
            objNewEntityBAL = new NewEntityBAL();

            if (Cache[keyEntityCodeCahe] == null)
            {
                objNewEntityBAL.getAffEntities(entitycode, "T");
            }

            allhospDT = (DataTable)Cache[keyEntityCodeCahe];
            ddlhosp.DataSource = allhospDT;
            ddlhosp.DataTextField = Convert.ToString(allhospDT.Columns[1]);
            ddlhosp.DataValueField = Convert.ToString(allhospDT.Columns[0]);
            allhospDT.DefaultView.Sort = Convert.ToString(allhospDT.Columns[1].ColumnName);
            ddlhosp.DataBind();
            ddlhosp.Items.Insert(0, "  Select Hospital ");
        }
        finally
        {
            if (allhospDT != null)
            {
                allhospDT.Dispose();
            }

            objNewEntityBAL = null;
        }
    }

    private void getTPAZOne()
    {
        DataTable zonedt = null;

        try
        {
            objZoneBAL = new ZoneBAL();
            string entitycode = Session["entitycode"].ToString();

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

            SortDDL(ref DDLtpaZone);
        }
        finally
        {
            if (zonedt != null) zonedt.Dispose();
        }
    }

    private void SortDDL(ref DropDownList objDDL)
    {
        //************** This function is used sort all DropDownList values **************
        ArrayList textList = null;
        ArrayList valueList = null;

        try
        {
            textList = new ArrayList();
            valueList = new ArrayList();
            string strSelect = objDDL.Items[0].Text;
            objDDL.Items.Remove(objDDL.Items[0]);

            foreach (ListItem li in objDDL.Items)
            {
                textList.Add(li.Text);
            }

            textList.Sort();
            foreach (object item in textList)
            {
                string value = DDLtpaZone.Items.FindByText(item.ToString()).Value;
                valueList.Add(value);
            }
            DDLtpaZone.Items.Clear();

            for (int i = 0; i < textList.Count; i++)
            {
                ListItem objItem = new ListItem(textList[i].ToString(), valueList[i].ToString());
                objDDL.Items.Add(objItem);
            }

            DDLtpaZone.Items.Insert(0, strSelect);
        }
        finally
        {
            if (textList != null)
                textList = null;
            if (valueList != null)
                valueList = null;
        }
    }
    
    private void FillProcessUnprocessPreAuth()  
    {
        DataTable globalDataTable = null;
        String TPAZone = "";
        String HospitalCode = "";
        string entitycode = Convert.ToString(Session["entitycode"]);

        try
        {
            globalDataTable = new DataTable();

            if (DDLtpaZone.SelectedIndex > 0)
            {
                TPAZone = DDLtpaZone.SelectedItem.Text.Trim();
            }
            if (ddlhosp.SelectedIndex > 0)
            {
                HospitalCode = ddlhosp.SelectedValue.Trim();
            }

            objPreAuthBAL = new PreAuthBAL();
            globalDataTable = objPreAuthBAL.FillProcessUnprocessPreAuth(ViewState["searchQuery"].ToString(), ViewState["selectQuery"].ToString(), entitycode, TPAZone, HospitalCode);

            string Cachekey = "PreAuthPayerInbox_" + Session.SessionID;
            Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (globalDataTable.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        finally
        {
            if(globalDataTable!=null) globalDataTable.Dispose();
            objPreAuthBAL = null;
        }
    }

    private void FillsearchPreAuthGridView()
    {
        objPreAuthBAL = new PreAuthBAL();
        DataTable globalDataTable = null;
        Int32 Num;
        String TPAZone = "";
        String HospitalCode = "";

        string entitycode = Convert.ToString(Session["entitycode"]);

        try
        {
           
            string userName = Textsearch.Text.Trim().ToLower();
            if (userName.Contains("'"))
            {
                userName = userName.Replace("'", "''");
            }

            if (DDLtpaZone.SelectedIndex > 0)
            {
                TPAZone = DDLtpaZone.SelectedItem.Text.Trim();
            }
            if (ddlhosp.SelectedIndex > 0)
            {
                HospitalCode = ddlhosp.SelectedValue.Trim();
            }

             globalDataTable = new DataTable();
            globalDataTable = objPreAuthBAL.FillSearchPreAuthGridView(ViewState["searchQuery"].ToString(), userName, entitycode, TPAZone, HospitalCode);
           
            string Cachekey = "PreAuthPayerInbox_" + Session.SessionID;
            Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));

            if (globalDataTable.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }
    #endregion
}