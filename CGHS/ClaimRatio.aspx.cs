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

public partial class CGHS_ClaimRation : System.Web.UI.Page
{
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    HelperBAL objHelper = new HelperBAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                FillMemberClaimRatio();
            }
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + Ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");

        }
    }
    protected void btnDownloadExcel_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable soDt = (DataTable)ViewState["MemberClaimRatio"];
            DataTable oDt = soDt.Copy();
            oDt.Columns["MEMB_DISTRICT"].ColumnName = "District";
            oDt.Columns["MEMB_COUNT"].ColumnName = "Member Count";
            oDt.Columns["PREAUTH_COUNT"].ColumnName = "Preauth Count";

            string strBody = objHelper.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
            Response.Write(strBody);
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + Ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
    }

    protected void GridMemberClaims_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                decimal MemberCount = Convert.ToDecimal(e.Row.Cells[1].Text);
                decimal PreauthCount = Convert.ToDecimal(e.Row.Cells[2].Text);
                if (PreauthCount > MemberCount)
                {
                    e.Row.ForeColor = System.Drawing.Color.Red;
                }
            }
                    
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + Ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
    }

    private void FillMemberClaimRatio()
    {
        MemberClaimBAL objMemberClaimBAL = new MemberClaimBAL();
        try
        {
            string EntityCode = Convert.ToString(Session["entitycode"]);
            DataTable dt = objMemberClaimBAL.FillMemberClaimsRatio(EntityCode);
            if (dt.Rows.Count > 0)
            {
                GridMemberClaims.DataSource = dt;
                GridMemberClaims.DataBind();

                ViewState["MemberClaimRatio"] = dt;
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    
}
