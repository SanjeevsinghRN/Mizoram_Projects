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
using System.Data.OleDb;public partial class LabSync_ClaimsMetaDataKeywordsPharmacy : System.Web.UI.Page
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    double cachexp = 5;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
        }
        else
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["type"] != null && Request.QueryString["refno"] != null)
                {
                    string refno = Convert.ToString(Request.QueryString["refno"]);
                    string type = Convert.ToString(Request.QueryString["type"]);

                    if (type.Equals("P"))
                    {
                        LblPreAuthClaim.Text = "Preauth: " + refno;
                    }
                    else
                    {
                        LblPreAuthClaim.Text = "Claims: " + refno;
                    }
                    FillMetaData(refno);
                }
            }
        }
    }

    private void FillMetaData(string refNo)
    {
        try
        {
            string sql = "SELECT a.KEYWORD_ID,b.KEYWORD,'1' OCCURENCE,(a.PAGE_NUMBER||' / '||COORDINATES_INFO) PAGE_NUMBER,CONFIDENCE FROM CLHSSvc.KEYWORD_SEARCH_DATA a,CLHSSvc.SEARCH_KEYWORD_LIST b WHERE a.KEYWORD_ID=b.KEYWORD_ID AND a.PAGE_NUMBER>0 AND TO_CHAR(DOCUMENT_REF_ID)=(SELECT QUEUE_ID FROM CLHSSvc.CASE_QUEUE WHERE CASE_ID=?)";

            OleDbCommand cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vREFNO", refNo);
            OleDbDataAdapter da = new OleDbDataAdapter(cmd);
            DataTable keyDt = new DataTable();
            da.Fill(keyDt);
            GVKeyword.DataSource = keyDt;
            GVKeyword.DataBind();

            sql = "SELECT ROWNUM,ITEM_CODE,ITEM_UNITS,ITEM_PRICE,ITEM_DESCRIPTION FROM CLHSSvc.PHARMACY_BILLING_DATA WHERE DOCUMENT_REF_ID=(SELECT QUEUE_ID FROM CLHSSvc.CASE_QUEUE WHERE CASE_ID=?)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vREFNO", refNo);
            da = new OleDbDataAdapter(cmd);
            DataTable itemDt = new DataTable();
            da.Fill(itemDt);

            if (itemDt.Rows.Count > 0)
            {
                sql = "";
                string aidStr = null;
                DataRow dRow = null;
                for (int i = 0; i < itemDt.Rows.Count; i++)
                {
                    dRow = itemDt.Rows[i];
                    aidStr = Convert.ToString(dRow["ITEM_CODE"]).Replace(",", "','");
                    if (i > 0)
                    {
                        sql += " UNION ALL ";
                    }
                    sql += "SELECT AID,ANAME," + Convert.ToString(dRow["ITEM_UNITS"]) + " QTY,PRICEPERSTRIP/NVL(PICSPERORDER,1) PRICE," + Convert.ToString(dRow["ITEM_PRICE"]) + " LISTPRICE,NULL PAGE_NUMBER FROM MASTERPHARMAPRODUCT WHERE AID IN ('" + aidStr + "')";
                }
                sql = "SELECT AID,ANAME,QTY,PRICE,LISTPRICE,(LISTPRICE-PRICE) GAP,NULL PAGE_NUMBER FROM (" + sql + ") ORDER BY LOWER(ANAME)";

                da = new OleDbDataAdapter(sql, conn);
                DataTable articleDt = new DataTable();
                da.Fill(articleDt);

                GVPharmacy.DataSource = articleDt;
                GVPharmacy.DataBind();
            }

            da.Dispose();
            cmd.Dispose();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('There Seems to be an Exception ... Please Infor the IT Team !!');", true);
        }
    }

}