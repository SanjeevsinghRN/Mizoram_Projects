/*'**************************************************************************************************************************************************************
'   File Name        : OP_TPAPackageInfo.aspx.cs
'   Author Name      : Santhosh 
'   Date of creation : 11/07/2012
'   Summary          : OP_TPAPackageInfo  Page
'   Revision History
'   Date                Changed By              Summary
 * 
 * 
'-------------------------------------------------------------------------------------------------------------------------------------------------------------
'   [date changed]      [name]                  [summary of change made. You can place the
'   Issue number if change is made against any
'   Issue else place a summary of change made.]
*   
*
* * *************************************************************************************************************************************************************/
using System;
using System.Configuration;
using System.Data;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class OP_PPN_OP_TPAPackageInfo : System.Web.UI.Page
{

    #region PRIVATE VARIABLES
    OPPackageBAL objOPPackageBAL = null;
    int CacheExp = 5;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS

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
                MessageLBL.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "OPPkgRateInbx";
                GridViewUploadPaymentFileListing.DataSourceID = "ObjectDataSource1";
                string userrole = Convert.ToString(Session["userrole"]);
                if (!IsPostBack)
                {
                    BTNunPaid.Attributes.Add("onclick", "javascript:return PkgSelectedOrNot();");
                    BTNRemove.Attributes.Add("onclick", "javascript:return PkgRemoveConfirm();");
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    string cachekey = entitycode + "_OP_PRateIbx";
                    Cache.Remove(cachekey);
                    ShowProviderInfo();
                    loadGrade();
                    if (userrole.Equals("Hospital Power User Viewer"))
                    {
                        GridViewUploadPaymentFileListing.Columns[0].Visible = false;
                        BTNunPaid.Visible = false;
                        BTNRemove.Visible = false;
                        BtnGrade.Visible = false;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void BTNunPaid_ServerClick(object sender, EventArgs e)
    {
        try
        {
            string providercode = "";
            string providername = "";
            string payercode = Convert.ToString(Session["entitycode"]);
            bool isChecked = false;
            int grade_length = 0;
            for (int i = 0; i < GridViewUploadPaymentFileListing.Rows.Count; i++)
            {
                GridViewRow row = GridViewUploadPaymentFileListing.Rows[i];
                isChecked = ((System.Web.UI.WebControls.CheckBox)row.FindControl("chkSelect")).Checked;

                if (isChecked)
                {
                    Control c = row.Cells[1].Controls[0];
                    HyperLink hl = new HyperLink();
                    hl = (HyperLink)c;
                    providername = QueryStringModule.EncryptParam("Providername", hl.Text);
                    providercode = QueryStringModule.EncryptParam("Providercode", GridViewUploadPaymentFileListing.DataKeys[i].Value.ToString());
                    grade_length = row.Cells[2].Text.Trim().Length;
                    break;
                }
            }
            if (isChecked)
            {
                Response.Redirect("OP_TpaHospPackageData.aspx?Providercode=" + providercode + "&Providername=" + providername);
            }
            else
            {
                MessageLBL.Text = "Select a Provider/Package !!";
            }
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception !!" + ex.Message;
        }
    }

    protected void BTNRemove_ServerClick(object sender, EventArgs e)
    {
        objOPPackageBAL = new OPPackageBAL();
        try
        {
            string provider = "";
            string providername = "";
            string payer = Convert.ToString(Session["entitycode"]);
            string userid = Convert.ToString(Session["userid"]);
            bool isChecked = false;
            int grade_length = 0;
            string grade = "";
            for (int i = 0; i < GridViewUploadPaymentFileListing.Rows.Count; i++)
            {
                GridViewRow row = GridViewUploadPaymentFileListing.Rows[i];
                isChecked = ((System.Web.UI.WebControls.CheckBox)row.FindControl("chkSelect")).Checked;
                if (isChecked)
                {
                    Control c = row.Cells[1].Controls[0];
                    HyperLink hl = new HyperLink();
                    hl = (HyperLink)c;
                    providername = hl.Text;
                    provider = GridViewUploadPaymentFileListing.DataKeys[i].Value.ToString();
                    grade_length = row.Cells[2].Text.Trim().Length;
                    grade = row.Cells[2].Text.Trim();
                    break;
                }
            }
            //OracleConnection conn = new OracleConnection(connectionString);        

            if (isChecked)
            {
                objOPPackageBAL.RemovePackage(payer, provider,userid);
                MessageLBL.Text = "Package Rate for ' " + providername + " ' has been Removed";
            }
            else
            {
                MessageLBL.Text = "Select a Provider Package!!";
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
        finally
        {
            ShowProviderInfo();
        }
    }

    //protected void BtnGrade_Click(object sender, EventArgs e)
    //{

    //}

    protected void GridViewUploadPaymentFileListing_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string cachekey = entitycode + "_OP_PRateIbx";
        if (Cache[cachekey] == null)
        {
            ShowProviderInfo();
        }
        GridViewUploadPaymentFileListing.PageIndex = e.NewPageIndex;
    }

    protected void CheckBox_Load(object sender, EventArgs e)
    {
        try
        {
            ((System.Web.UI.WebControls.CheckBox)sender).Attributes.Add("onclick", "validate_checkbox(this)");
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void BtnUpdateGrade_Click(object sender, EventArgs e)
    {
        objOPPackageBAL = new OPPackageBAL();
        ModalPopupExtender1.Hide();
        string appId = "";
        bool isChecked = false;
        GridViewRow row = null;
        for (int i = 0; i < GridViewUploadPaymentFileListing.Rows.Count; i++)
        {
            row = GridViewUploadPaymentFileListing.Rows[i];
            isChecked = ((System.Web.UI.WebControls.CheckBox)row.FindControl("chkSelect")).Checked;

            if (isChecked)
            {
                Control c = row.Cells[1].Controls[0];
                HyperLink hl = new HyperLink();
                hl = (HyperLink)c;
                string payercode = Session["entitycode"].ToString();
                string providercode = GridViewUploadPaymentFileListing.DataKeys[i].Value.ToString();
                objOPPackageBAL.UpdatePackageGrade(DDLGrade.SelectedItem.Text, payercode, providercode);
                MessageLBL.Text = "Grade for Provider " + hl.Text + " has been Updated !!";
                ShowProviderInfo();
                DDLGrade.ClearSelection();
            }
        }
    }

    #endregion

    #region  PRIVATE METHODS

    protected void ShowProviderInfo()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        System.Data.DataTable oDt = new System.Data.DataTable();
        objOPPackageBAL = new OPPackageBAL();
        try
        {
            oDt = objOPPackageBAL.ShowProviderInfo(entitycode,"");
            string cachekey = entitycode + "_OP_PRateIbx";
            Cache.Insert(cachekey, oDt, null, DateTime.Now.AddMinutes(CacheExp), TimeSpan.Zero);
            //if (oDt.Rows.Count > 0)
            //{
            //    GridViewUploadPaymentFileListing.DataSource = oDt;
            //    GridViewUploadPaymentFileListing.DataBind();
            //}
            //else
            //{
            //    MessageLBL.Text = "There is no item to show !!";
            //}
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception !!" + ex.Message;
        }
        finally
        {
            if (oDt != null)
            {
                oDt.Dispose();
            }
        }
    }

    private void loadGrade()
    {
        System.Data.DataTable dt1 = null;
        EntityGradeMasterBAL objEntityGradeMasterBAL = new EntityGradeMasterBAL();
        try
        {
            dt1 = new System.Data.DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            dt1 = objEntityGradeMasterBAL.FillDiagnosticCenterGrademaster(entitycode);
            DDLGrade.DataSource = dt1;
            DDLGrade.DataTextField = Convert.ToString(dt1.Columns["GRADE"]);
            DDLGrade.DataBind();
        }
        finally
        {
            if (dt1 != null) { dt1.Dispose(); }
        }

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        System.Data.DataTable oDt = new System.Data.DataTable();
        objOPPackageBAL = new OPPackageBAL();
        try
        {
            if (txtHospital.Text.Trim().Length > 3)
            {
                oDt = objOPPackageBAL.ShowProviderInfo(entitycode, txtHospital.Text);
                string cachekey = entitycode + "_OP_PRateIbx";
                Cache.Insert(cachekey, oDt, null, DateTime.Now.AddMinutes(CacheExp), TimeSpan.Zero);
            }
            else
            {
                MessageLBL.Text = "Hospital length should be greater than equal to 3 !";
            }
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception !!" + ex.Message;
        }
        finally
        {
            if (oDt != null)
            {
                oDt.Dispose();
            }
        }
    }

    #endregion

    protected void GridViewUploadPaymentFileListing_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hyper = (HyperLink)e.Row.Cells[1].Controls[0];
                string url = hyper.NavigateUrl.ToString();
                hyper.NavigateUrl = QueryStringModule.Encrypt(url);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            //appErr.Err_Log_Write("GridCardData_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            //appErr.Err_Log_Write("GridCardData_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
}
