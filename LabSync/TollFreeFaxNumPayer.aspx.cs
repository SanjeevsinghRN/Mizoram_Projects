/*'**************************************************************************************************
'   File Name			: LabSync_TollFreeFaxNumPayer.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: Toll Free FaxNumPayer  Details Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 *     10/06/2011       Rekha singh
' **************************************************************************************************/

using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.OleDb;

public partial class LabSync_TollFreeFaxNumPayer : System.Web.UI.Page
{ 
#region
    TollFreeFaxNumPayerBO objbo =null;
    TollFreeFaxNumPayerBAL objbal = null;
    int cachexp = 5;
#endregion
#region PRIVATE FIELDS
    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    string cachekey = "TollFreeFaxNumPayer";
    
#endregion
#region PRIVATE PROPERTY
    private SortDirection GridViewSortDirection
    {
        get
        {
            if (ViewState["sortDirection"] == null)
                ViewState["sortDirection"] = SortDirection.Ascending;
            return (SortDirection)ViewState["sortDirection"];
        }
        set { ViewState["sortDirection"] = value; }
    }

    private String CurrentSortField
    {
        get
        {
            if (ViewState["CurrentSortField"] == null)
                ViewState["CurrentSortField"] = "TPANAME";
            return ViewState["CurrentSortField"].ToString();
        }
        set { ViewState["CurrentSortField"] = value; }
    }

    private String CurrentSortDirection
    {
        get
        {
            if (ViewState["CurrentSortDirection"] == null)
                ViewState["CurrentSortDirection"] = " ASC";
            return ViewState["CurrentSortDirection"].ToString();
        }
        set { ViewState["CurrentSortDirection"] = value; }
    }
    #endregion
#region Event Methods
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
        }
        else
        {
            Lblmsg.Text = "";
            if (!IsPostBack)
            {
                TxtTollFree.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                TxtTelNo.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                string userRole = Session["userrole"].ToString().Trim();
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {
                    try
                    {
                        BindPayerDDL();
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
                else
                {
                    TR_Payerhead.Visible = false;
                    TR_Payerhead1.Visible = false;
                    TR_PayerSave.Visible = false;
                    GVHealthScheme.Columns[6].Visible = false;
                    GVHealthScheme.Columns[7].Visible = false;
                    GVHealthScheme.Columns[8].Visible = false;
                }
                FillGrid();
            }
        }
    }
    protected void DdlPayer_OnSelectedIndexChanged(object sender, EventArgs e)
    {  
        GetPayerZoneDDL();
    }
    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {
        long result;
        objbo = new TollFreeFaxNumPayerBO();
        objbal = new TollFreeFaxNumPayerBAL();
        DataTable dt = new DataTable();
        try
        {
            string opType = BtnSaveUpdate.Text.Trim();
            DdlPayer.Enabled = true;
            DdlState.Enabled = true;
            objbo.PAYERCODE = DdlPayer.SelectedItem.Value.ToString();
            objbo.ZONE1 = DdlState.SelectedItem.Value.ToString();
            if (objbo.ZONE1 == "0")
            {
                objbo.ZONE1 = "All";
            }
            objbo.TOLLFREEFAXNO = TxtTollFree.Text.ToString();
            objbo.TELNO = Convert.ToInt64(TxtTelNo.Text.ToString());
            objbo.PREAUTHEMAILID = TxtEmail.Text.ToString();
            objbo.UPDATEDBY = Convert.ToString(Session["userid"]);
              #region check for existing Record
                if (objbal.CheckPayerZone(DdlPayer.SelectedValue, objbo.ZONE1) == true && opType != "Update")
                {
                    Lblmsg.Text = "The  " + objbo.PAYERCODE + ":Record is Already Exists !!";
                }
                #endregion
                else if (opType.Equals("Save"))
                {
                    objbal.InsertUpdatePayerFaxInfo(objbo, true);
                    Lblmsg.Text = "The  " + objbo.PAYERCODE + ":Record is Inserted !!";
                }
                else
                {
                    objbal.InsertUpdatePayerFaxInfo(objbo, false);
                    Lblmsg.Text = "The  " + objbo.PAYERCODE + ":Record is Updated !!";
                }
           
            string cachekey = "TollFreeFaxNumPayer";
            objbal.GetPayerZoneTable();
            dt = (DataTable)Cache[cachekey];
            GVHealthScheme.DataSource = dt;
            GVHealthScheme.DataBind();
            DdlPayer.Enabled = true;
            DdlPayer.Enabled = true;
           
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            if (objbal != null) { objbal = null; }
            if (dt != null) { dt.Dispose(); }
            
        }
    }
    protected void BtnClear_Click(object sender, EventArgs e)
    {
        ClearInput();
    }
    protected void GVHealthScheme_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        DataView dv = null;
        objbal = new TollFreeFaxNumPayerBAL();
        try
        {
            string cachekey = "TollFreeFaxNumPayer";
            if (Cache[cachekey] == null)
            {
                objbal.GetPayerZoneTable();
            }
            dt = (DataTable)Cache[cachekey];
            dv = new DataView(dt);
            dv.Sort = CurrentSortField + CurrentSortDirection;
            GVHealthScheme.PageIndex = e.NewPageIndex;
            GVHealthScheme.DataSource = dv;
            GVHealthScheme.DataBind();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {   
            if (dt != null) dt.Dispose();
            if (dv != null) dv.Dispose();
            if (objbal != null) objbal=null;

        }
    }
    protected void GVHealthScheme_Sorting(object sender, GridViewSortEventArgs e)
    {
        try
        {
            string sortExpression = e.SortExpression;
            if (GridViewSortDirection == SortDirection.Ascending)
            {
                GridViewSortDirection = SortDirection.Descending;
                CurrentSortDirection = " DESC";
                CurrentSortField = sortExpression;
                SortGridView(sortExpression,DESCENDING);
            }
            else
            {
                GridViewSortDirection = SortDirection.Ascending;
                CurrentSortDirection = " ASC";
                CurrentSortField = sortExpression;
                SortGridView(sortExpression,ASCENDING);
            }
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team!!";
        }

    }
    protected void GVHealthScheme_SelectedIndexChanged(object sender, EventArgs e)
     {
        BtnSaveUpdate.Text = "Update";
        GetPayerZoneDDL();
        DdlPayer.SelectedItem.Text = GVHealthScheme.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        DdlState.SelectedItem.Text = GVHealthScheme.SelectedRow.Cells[2].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&").ToString();
        TxtTollFree.Text = GVHealthScheme.SelectedRow.Cells[3].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        TxtTelNo.Text = GVHealthScheme.SelectedRow.Cells[4].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        TxtEmail.Text = GVHealthScheme.SelectedRow.Cells[5].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        DdlPayer.SelectedItem.Value = GVHealthScheme.SelectedDataKey.Value.ToString();
        DdlState.SelectedItem.Value = GVHealthScheme.SelectedRow.Cells[2].Text.ToString();
        DdlState.Enabled = false;
        DdlPayer.Enabled = false;
    }
  #endregion

#region PRIVATE METHODS

    private void FillGrid()
    {
        DataTable dt = new DataTable();
        objbal = new TollFreeFaxNumPayerBAL();
        try
        {
            string cachekey = "TollFreeFaxNumPayer";
            if (Cache[cachekey] == null)
            {
                objbal.GetPayerZoneTable();
            }
            dt = (DataTable)Cache[cachekey];
            if (dt.Rows.Count > 0)
            {
                GVHealthScheme.DataSource = dt;
                GVHealthScheme.DataBind();
            }
            else
            {
                Lblmsg.Text = "No Item To Show !!";
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            if (objbal != null) { objbal = null; }
            if (dt != null) { dt.Dispose(); }
        }
    }
    private void ClearInput()
    {
        BtnSaveUpdate.Text = "Save";
        DdlPayer.Enabled = true;
        DdlState.Enabled = true;
        DdlState.SelectedItem.Value = "ALL";
        DdlPayer.SelectedItem.Value = "0";
        DdlPayer.ClearSelection();
        DdlState.ClearSelection();
        TxtEmail.Text = "";
        TxtTollFree.Text = "";
        TxtTelNo.Text = "";
    }
    private void SortGridView(string sortExpression, string direction)
    {
        DataTable dt = null; 
        DataView dv = null;
        objbal = new TollFreeFaxNumPayerBAL();
        try
        {
            string cachekey = "TollFreeFaxNumPayer";
            dt = new DataTable();
            if (Cache[cachekey] == null)
            {
                objbal.GetPayerZoneTable();
            }
            dt = (DataTable)Cache[cachekey];
            dv = new DataView(dt);
            dv.Sort = sortExpression + direction;
            GVHealthScheme.DataSource = dv;
            GVHealthScheme.DataBind();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            if (objbal != null) { objbal = null; }
            if (dt != null) { dt.Dispose(); }
            if (dv != null) { dv.Dispose(); }
        }
    }
    private void GetPayerZoneDDL()
    {
        string cachekey = "AffZone";
        DdlState.Items.Clear();
        bool isPayerZone = false;
        string PayerCode = DdlPayer.SelectedValue.ToString();
        int i = 0;
        if (Cache["AffZone"] == null)
        {
            Helper.GetAffZone();
        }
        DataTable zonedt = (DataTable)Cache["AffZone"];
        foreach (DataRow row in zonedt.Rows)
        {
            if (row["PAYERCODE"].ToString().Equals(PayerCode))
            {
                isPayerZone = true;
                string[] Zonename = row["ZONENAME"].ToString().Split('|');

                for (int j = 0; j < Zonename.Length; j++)
                {
                    DdlState.Items.Insert(j, Zonename[j]);
                    DdlState.Items[j].Value = Zonename[j];
                }

                break;
            }
        }
        if (!isPayerZone)
        {
           
            if (Application["TPAZONE"] == null)
            {
                Application["TPAZONE"] = Helper.GetTPAZone();
            }
            zonedt = (DataTable)Application["TPAZONE"];
            DdlState.DataSource = zonedt;
            DdlState.DataTextField = zonedt.Columns[0].ToString();
            DdlState.DataValueField = zonedt.Columns[0].ToString();
            DdlState.DataBind();

        }
        DdlState.Items.Insert(0, "ALL");
        DdlState.Items[0].Value = "0";
       
    }
    private void BindPayerDDL()
    {
        if (Application["AllTPA"] == null)
        {
            Application["AllTPA"] = Helper.GetALLTPA();
        }
        DataTable PayerDt = (DataTable)Application["AllTPA"];
        DdlPayer.DataSource = PayerDt;
        DdlPayer.DataTextField = Convert.ToString(PayerDt.Columns["ENTITYNAME"].ToString());
        DdlPayer.DataValueField = Convert.ToString(PayerDt.Columns["ENTITYCODE"].ToString());
        DdlPayer.DataBind();
        DdlPayer.Items.Insert(0, new ListItem("Select Payer", "0"));
    }
       
#endregion

    
}
