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

public partial class LabSync_SalesTaxMaster : System.Web.UI.Page
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    double cacheExp = 10;  //Cache Expiration in Minutes

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
        }
        else
        {
            Lblmsg.Text = "";
            if (!IsPostBack)
            {
                DdlCountry.Items.AddRange(Helper.GetCountryName());
                FillSaleTax();
                GetItemType();
            }
        }
    }
    private void GetItemType()
    {
        string cachkey = "SaleTaxItemType";

        if (Cache[cachkey] == null)
        {
            CreateItemTypeCache();
        }
        DataTable dt = (DataTable)Cache[cachkey];
        DdlItem.DataSource = dt;
        DdlItem.DataTextField = dt.Columns["ITEMTYPE"].ToString();
        DdlItem.DataValueField = dt.Columns["ITEMTYPE"].ToString();
        DdlItem.DataBind();
        DdlItem.Items.Insert(0, "Select Item Type");
    }
    private void CreateItemTypeCache()
    {
        string cachkey = "SaleTaxItemType";

        string sql = "SELECT ITEMTYPE FROM MASTERITEMTYPE";
        OleDbDataAdapter oda = new OleDbDataAdapter(sql, conn);
        DataTable dt = new DataTable();
        oda.Fill(dt);
        Cache.Insert(cachkey, dt, null, DateTime.Now.AddMinutes(cacheExp), TimeSpan.Zero);
    }
    private void FillSaleTax()
    {
       DataTable dt = new DataTable();
       string sql = "SELECT ITEMID,ITEMTYPE,COUNTRY,STATE,DISTRICT,CITY,STATETAX,DISTRICTTAX,CITYTAX,TOTALTAX,ENTRYBY,ENTRYDATE FROM  MASTERSALESTAX";
       OleDbDataAdapter adpt = new OleDbDataAdapter(sql, conn);       
       adpt.Fill(dt);
       GVSalTax.DataSource = dt;
       GVSalTax.DataBind();

       if (dt.Rows.Count < 1)
       {
           Lblmsg.Text = "No Item To Show !!";
       }
       
    }
    protected void BtnUpdate_Click(object sender, EventArgs e)
    {  
        string opType = BtnUpdate.Text.Trim();
        string itemtype = DdlItem.SelectedValue.Trim();
        bool emailSend = false;
        string itemId = "";
        if (opType.Equals("Update"))
        {
            itemId = Convert.ToString(GVSalTax.SelectedDataKey.Values[0]);
        }                    
          string sql = null;
          OleDbCommand cmd = null;
          try
           {
             if (opType.Equals("Save"))
              {
                 sql = "INSERT INTO MASTERSALESTAX(ITEMID,ITEMTYPE,COUNTRY,STATE,DISTRICT,CITY,STATETAX,DISTRICTTAX,CITYTAX,TOTALTAX,ENTRYBY,ENTRYDATE) VALUES(SEQ_HCOMM_OTID.NEXTVAL,:vITEMID,:vITEMTYPE,:vCOUNTRY,:vSTATE,:vDISTRICT,:vCITY,:vSTATETAX,:vDISTRICTTAX,:vCITYTAX,:vTOTALTAX,:vENTRYBY,SYSDATE)";
              }
             else
               {
                 sql = "UPDATE MASTERSALESTAX SET ITEMTYPE=:vITEMTYPE,COUNTRY=:vCOUNTRY,STATE=:vSTATE,DISTRICT=:vDISTRICT,CITY=:vCITY,STATETAX=:vSTATETAX,DISTRICTTAX=:vDISTRICTTAX,CITYTAX=:vCITYTAX,TOTALTAX=:vTOTALTAX,ENTRYBY=:vENTRYBY,ENTRYDATE=sysdate  WHERE ITEMID=:vITEMID ";
               }
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@vITEMTYPE", itemtype);
                cmd.Parameters.AddWithValue("@vCOUNTRY", DdlCountry.SelectedValue.Trim());
                cmd.Parameters.AddWithValue("@vSTATE", DdlState.SelectedValue.Trim());
                cmd.Parameters.AddWithValue("@vDISTRICT", DdlCounty.SelectedValue.Trim());
                cmd.Parameters.AddWithValue("@vCITY", DdlCity.SelectedValue.Trim());
                cmd.Parameters.AddWithValue("@vSTATETAX", TxtStateTax.Text.Trim());
                cmd.Parameters.AddWithValue("@DISTRICTTAX", TxtDistrictTax.Text.Trim());
                cmd.Parameters.AddWithValue("@CITYTAX", TxtCityTax.Text.Trim());
                cmd.Parameters.AddWithValue("@TOTALTAX", TxtTotalTax.Text.Trim());
                cmd.Parameters.AddWithValue("@vENTRYBY", Convert.ToString(Session["userid"]));

              if (opType.Equals("Update"))
               {
                  cmd.Parameters.AddWithValue("@vITEMID", itemId);
               }

                conn.Open();
                cmd.ExecuteNonQuery();
                emailSend = true;
                conn.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform IT Team !!";
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }

                if (emailSend)
                {
                    if (BtnUpdate.Text.Equals("Save"))
                    {
                        Lblmsg.Text = "The Item  Type " + itemtype + "  Has Been Saved !!";
                    }
                    else
                    {
                        Lblmsg.Text = "The Item  Type " + itemtype + "  Has Been Updated !!";
                    }
                    FillSaleTax();
                    ClearFields();
                }
            }
       
    }
    protected void GVSalTax_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        BtnUpdate.Text = "Update";        
        DdlItem.Text = GVSalTax.SelectedRow.Cells[0].Text;
        DdlCounty.Text = GVSalTax.SelectedRow.Cells[1].Text;
        DdlState.Text = GVSalTax.SelectedRow.Cells[2].Text;
        DdlCounty.Text = GVSalTax.SelectedRow.Cells[3].Text;
        DdlCity.Text = GVSalTax.SelectedRow.Cells[4].Text;
        TxtStateTax.Text = GVSalTax.SelectedRow.Cells[5].Text;
        TxtDistrictTax.Text = GVSalTax.SelectedRow.Cells[6].Text;
        TxtCityTax.Text = GVSalTax.SelectedRow.Cells[7].Text;
        TxtTotalTax.Text = GVSalTax.SelectedRow.Cells[8].Text;        
        
    }
    private void ClearFields()
    {
        TxtStateTax.Text = "";
        TxtDistrictTax.Text = "";
        TxtCityTax.Text = "";
        TxtTotalTax.Text = "";
        DdlItem.ClearSelection();
        DdlCounty.ClearSelection();
        DdlState.ClearSelection();
        DdlCounty.ClearSelection();
        DdlCity.ClearSelection();
        
        BtnUpdate.Text = "Save";
    }

}
