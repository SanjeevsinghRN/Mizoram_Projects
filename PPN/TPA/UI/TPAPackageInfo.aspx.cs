using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PPN_TPA_UI_TPAEFT : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    PackageBAL objPackageBAL = null;
    int CacheExp = 5;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    HelperBAL objHelperBAL = null;
    #endregion

    #region EVENT FUNCTIONS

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
                ObjectDataSource1.TypeName = "PkgRateInbx";
                GridViewUploadPaymentFileListing.DataSourceID = "ObjectDataSource1";
                string userrole = Convert.ToString(Session["userrole"]);
                string entitycode = Session["entitycode"].ToString();
                string cachekey = entitycode + "_PRateIbx";
                
                if (!IsPostBack)
                {
                    BTNunPaid.Attributes.Add("onclick", "javascript:return PkgSelectedOrNot();");
                    BTNRemove.Attributes.Add("onclick", "javascript:return PkgRemoveConfirm();");
                    //string entitycode = Session["entitycode"].ToString();
                    //string cachekey = entitycode + "_PRateIbx";
                    Cache.Remove(cachekey);
                    //if (Cache[cachekey] == null)
                    {
                        ShowProviderInfo();
                    }
                    // GridViewUploadPaymentFileListing.DataSource = (DataTable)Cache[cachekey];            
                    // GridViewUploadPaymentFileListing.DataBind();   
                    if (userrole.ToLower().Contains("viewer"))
                    {
                        GridViewUploadPaymentFileListing.Columns[0].Visible = false;
                        BTNunPaid.Visible = false;
                        BTNRemove.Visible = false;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void BTNunPaid_ServerClick(object sender, EventArgs e)
    {
        try
        {
            string providercode = "";
            string providername = "";
            string payercode = Session["entitycode"].ToString();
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
                    providercode = GridViewUploadPaymentFileListing.DataKeys[i].Value.ToString();
                    grade_length = row.Cells[2].Text.Trim().Length;
                    grade = row.Cells[3].Text.Trim();
                    break;
                }
            }
            if (isChecked)
            {
                string a = QueryStringModule.Encrypt("TPAPackageFileData.aspx?Providercode=" + providercode + "&Providername=" + providername + "&Grade=" + grade);
                Response.Redirect(a);
            }
            else
            {
                MessageLBL.Text = "Select a Provider/Package.";
            }
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception." + ex.Message;
        }
    }

    protected void CheckBox_Load(object sender, EventArgs e)
    {
        try
        {
            ((System.Web.UI.WebControls.CheckBox)sender).Attributes.Add("onclick", "validate_checkbox(this)");
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void BTNRemove_ServerClick(object sender, EventArgs e)
    {
        objPackageBAL = new PackageBAL();
        try
        {
            string provider = "";
            string providername = "";
            string payer = Session["entitycode"].ToString();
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
                    grade = row.Cells[3].Text.Trim();
                    break;
                }
            }
            if (isChecked)
            {
                //objPackageBAL.RemovePackage(payer, provider);
                objPackageBAL.RemovePayerProviderPackage(payer, provider, grade);
                MessageLBL.Text = "Package Rate for ' " + providername + " ' has been Removed";
            }
            else
            {
                MessageLBL.Text = "Select a Provider Packag.";
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
        finally
        {
            ShowProviderInfo();
        }
    }

    protected void GridViewUploadPaymentFileListing_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string cachekey = entitycode + "_PRateIbx";
            if (Cache[cachekey] == null)
            {
                ShowProviderInfo();
            }
            GridViewUploadPaymentFileListing.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }
    
    protected void BtnUpdateGrade_Click(object sender, EventArgs e)
    {
        objPackageBAL = new PackageBAL();
        try
        {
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
                    objPackageBAL.UpdatePackageGrade(DDLGrade.SelectedItem.Text, payercode, providercode);
                    MessageLBL.Text = "Grade for Provider " + hl.Text + " has been Updated.";
                    ShowProviderInfo();
                    DDLGrade.ClearSelection();
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            objHelperBAL = new HelperBAL();
            string searchstr = Textsearch.Text.Trim();
            string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            
            if (searchstr.Length > 2)
            {
                if (Textsearch.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(Textsearch.Text.Trim()))
                {
                    MessageLBL.Text = specialCharError + " in Search.";
                    return;
                }
                SearchDetails();
            }
            else
            {
                MessageLBL.Text = "Please Enter Atleast 3 Characters to Start Search.";
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void GridViewUploadPaymentFileListing_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink hplink = (HyperLink)e.Row.Cells[1].Controls[0];
                    string Providercode = GridViewUploadPaymentFileListing.DataKeys[e.Row.RowIndex].Values[0].ToString();
                    string Providername = GridViewUploadPaymentFileListing.DataKeys[e.Row.RowIndex].Values[1].ToString();
                    string Grade = GridViewUploadPaymentFileListing.DataKeys[e.Row.RowIndex].Values[2].ToString(); 
                    //Providercode={0}&amp;Providername={1}&amp;Grade={2}
                    hplink.NavigateUrl = QueryStringModule.Encrypt("TPAPackageFileData.aspx?Providercode=" + Providercode + "&Providername=" + Providername + "&Grade=" + Grade);
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception." + ex.ToString();
        }
    }
    
    #endregion

    #region  PRIVATE METHODS
    protected void ShowProviderInfo()
    {
        string entitycode = Session["entitycode"].ToString();
        System.Data.DataTable oDt = new System.Data.DataTable();
        objPackageBAL = new PackageBAL();
        try
        {
            oDt = objPackageBAL.ShowProviderInfo(entitycode);
            //oDt = objPackageBAL.ShowPayerProviderPackageInfo(entitycode);
            string cachekey = entitycode + "_PRateIbx";
            Cache.Insert(cachekey, oDt, null, DateTime.Now.AddMinutes(CacheExp), TimeSpan.Zero);
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception." + ex.Message;
        }
        finally
        {
            if (oDt != null)    
                oDt.Dispose();
        }
    }

    private void SearchDetails()
    {
        objPackageBAL = new PackageBAL();
        DataTable dt = null;
        string searchstr = Textsearch.Text.Trim().ToUpper();
        try
        {
            dt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            dt = objPackageBAL.FillSearchDetail(searchstr, entitycode);
            string cachekey = entitycode + "_PRateIbx";
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (dt.Rows.Count < 1)
            {
                Cache.Remove(cachekey);
                MessageLBL.Text = "There Is No Item To Show.";
            }
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
        finally
        {
            Textsearch.Text = "";
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    #endregion
}
