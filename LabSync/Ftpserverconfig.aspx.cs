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
using System.Configuration;

public partial class LabSync_Ftpserverconfig : System.Web.UI.Page
{
    #region PRIVATE FIELSD
    PayerBankAccountBAL objbankaccountBAL = null;
    NewEntityBAL objEntityBAL = null;
    FtpServersettingBO objFtpServersettingBO = null;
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
                Lblmsg.Text = "";
                string entitycode = ddlEntity.SelectedValue.ToString();
                if (!IsPostBack)
                {
                    FillEntityname();
                    fill_bankinfo(entitycode);
                    GetFtpdeatail();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void DDLEntitytype_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlEntity.SelectedIndex > 0)
            {
                string entitycode = ddlEntity.SelectedValue.ToString();
                fill_bankinfo(entitycode);
                // FillEntityname();
            }
            else
            {
                // ddlEntity.Items.Clear();
                DdlBankInfo.Items.Clear();
                DdlBankInfo.Items.Insert(0, "Select");
                DdlBankInfo.Items[0].Value = "0";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void BtnSaveEdit_Click(object sender, EventArgs e)
    {
        objFtpServersettingBO = new FtpServersettingBO();
        objbankaccountBAL = new PayerBankAccountBAL();
        string Bankdetail = "";
        string[] bankarr = null;
        string[] banknamearr = null;
        string userid = Convert.ToString(Session["userid"]);
        string entityname = "";
        string bankname = "";
        string Btntext = BtnSave.Text;
        string Hid = "";
        try
        {
            if (FinalValidation())
            {
                Hid = identitycolum.Value;
                entityname = ddlEntity.SelectedItem.Text.Trim();
                banknamearr = DdlBankInfo.SelectedItem.Text.Split('-');
                bankname = banknamearr[1].ToString();
                Bankdetail = DdlBankInfo.SelectedValue.ToString();
                bankarr = Bankdetail.Split('-');
                objFtpServersettingBO._BANKACCOUNT = bankarr[0].ToString().Trim();
                objFtpServersettingBO._BANKCODE = bankarr[1].ToString().Trim();
                objFtpServersettingBO._ENTITYCODE = ddlEntity.SelectedValue.ToString();
                objFtpServersettingBO._FTPSERVER = TxtFTPServer.Text.Trim();
                objFtpServersettingBO._FTPLOGINID = TxtLoginId.Text.Trim();
                objFtpServersettingBO._FTPPASSWORD = TxtPasswd.Text.Trim();
                objFtpServersettingBO._FTPFOLDERNAME = TxtFolderName.Text.Trim();
                if (!objbankaccountBAL.Existingdetail(objFtpServersettingBO._ENTITYCODE, objFtpServersettingBO._BANKCODE, objFtpServersettingBO._BANKACCOUNT, Btntext))
                {
                    objbankaccountBAL.Fill_Ftpserverdetail(objFtpServersettingBO, userid, Btntext, Hid);
                    resetfield();

                    Lblmsg.Text = "Ftp Detail "+BtnSave.Text+"d For Entity :'" + entityname + "' And Bank Name :'" + bankname + "'  And Bank Account :'" + objFtpServersettingBO._BANKACCOUNT+"'";
                    objbankaccountBAL.GetFtpdeatail();
                    BtnSave.Text = "Save";
                }
                else
                {
                    Lblmsg.Text = "This Combination Allready Exixt.";
                }
                GetFtpdeatail();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void GVHealthScheme_SelectedIndexChanged(object sender, EventArgs e)
    {
        string BankInfo = "";
        try
        {
            BtnSave.Text = "Update";
            FillEntityname();
            identitycolum.Value = GVHealthScheme.SelectedDataKey["id"].ToString();
            if (ddlEntity.Items.FindByValue(GVHealthScheme.SelectedDataKey["entitycode"].ToString().Trim()) != null)
            {
                ddlEntity.SelectedValue = GVHealthScheme.SelectedDataKey["entitycode"].ToString();
            }
            BankInfo = GVHealthScheme.SelectedDataKey["bankaccount"].ToString() + "-" + GVHealthScheme.SelectedDataKey["bankcode"].ToString();
            fill_bankinfo(GVHealthScheme.SelectedDataKey["entitycode"].ToString());
            if (DdlBankInfo.Items.FindByValue(BankInfo.Trim()) != null)
            {
                DdlBankInfo.SelectedValue = BankInfo.Trim();
            }
            TxtFTPServer.Text = GVHealthScheme.SelectedRow.Cells[3].Text.Trim();
            TxtLoginId.Text = GVHealthScheme.SelectedRow.Cells[5].Text.Trim();
            TxtFolderName.Text = GVHealthScheme.SelectedRow.Cells[4].Text.Trim();
            TxtPasswd.Attributes.Add("value", GVHealthScheme.SelectedDataKey["Ftppassword"].ToString());

           // TxtMailAs.Text = GVHealthScheme.SelectedRow.Cells[2].Text.Trim();
           // TxtSMTPhost.Text = GVHealthScheme.SelectedRow.Cells[3].Text.Trim();
          //  TxtPort.Text = GVHealthScheme.SelectedRow.Cells[4].Text.Trim();
          //  TxtSMTPUser.Text = GVHealthScheme.SelectedRow.Cells[5].Text.Trim();
          //  TxtPasswd.Attributes.Add("value", GVHealthScheme.SelectedDataKey["SMTPPASS"].ToString());
          //  TxtTestmail.Text = GVHealthScheme.SelectedDataKey["TESTMAIL"].ToString(); ;

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be exception.";
        }
    }
    #endregion

    #region PRIVATE METHODS
    public void fill_bankinfo(string entitycode)
    {
        DataTable Dtbank = null;
        DataTable dt = null;
        try
        {
            Dtbank = new DataTable();
            Dtbank = getbankcode_accountinfo(entitycode);
            if (Dtbank != null)
            {
                DdlBankInfo.DataSource = Dtbank;
                DdlBankInfo.DataTextField = Convert.ToString(Dtbank.Columns[0]);
                DdlBankInfo.DataValueField = Convert.ToString(Dtbank.Columns[1]);
                DdlBankInfo.DataBind();
                DdlBankInfo.Items.Insert(0, "Select");
                DdlBankInfo.Items[0].Value = "0";
            }
            else
            {
                DdlBankInfo.Items.Clear();
                DdlBankInfo.Items.Insert(0, "Select");
                DdlBankInfo.Items[0].Value = "0";
            }
        }
        finally
        {
            if (Dtbank != null)
            {
                Dtbank.Dispose();
            }
        }
    }

    public DataTable getbankcode_accountinfo(string entitycode)
    {
        DataTable dt = new DataTable();
        string[,] DataArray = null;
        objbankaccountBAL = new PayerBankAccountBAL();
        string Strbankinfotext = "";
        string Strbankinfovalu = "";
        DataTable Dt1 = null;
        DataRow dr = null;
        try
        {
            dt = objbankaccountBAL.getbankcode_accountinfo(entitycode);
            DataArray = new string[dt.Rows.Count, dt.Columns.Count];

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                Dt1 = new DataTable();
                Dt1.Columns.Add("Banktext", typeof(string));
                Dt1.Columns.Add("Bankvale", typeof(string));
                for (int col = 0; col < dt.Columns.Count; col++)
                {
                    DataArray[i, col] = dt.Rows[i][col].ToString();

                    if (col == 2 || col == 5 || col == 8 || col == 11 || col == 14)
                    {
                        dr = Dt1.NewRow();
                        if (DataArray[0, col - 1] != null && DataArray[0, col - 1] != "")
                        {
                            dr["Banktext"] = DataArray[0, col - 1] + "-" + DataArray[0, col];
                            dr["Bankvale"] = DataArray[0, col - 1] + "-" + DataArray[0, col - 2];
                            Dt1.Rows.Add(dr);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {

            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
        return Dt1;
    }

    public void FillEntityname()
    {
        try
        {
            DataTable EntitynameDT = new DataTable();

            if (Application["AllTPA"] == null)
            {
                Application["AllTPA"] = objEntityBAL.GetALLTPA();
            }
            EntitynameDT = (DataTable)Application["AllTPA"];
            if (EntitynameDT != null)
            {
                if (EntitynameDT.Rows.Count > 0)
                {
                    ddlEntity.DataSource = EntitynameDT;
                    ddlEntity.DataTextField = Convert.ToString(EntitynameDT.Columns[1]);
                    ddlEntity.DataValueField = Convert.ToString(EntitynameDT.Columns[0]);
                    ddlEntity.DataBind();
                }
            }
            ddlEntity.Items.Insert(0, "Select");
            ddlEntity.Items[0].Value = "0";

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private bool FinalValidation()
    {
        HelperBAL objHelperBAL = new HelperBAL();
        string specialCharError = "";
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        long num;
        if (ddlEntity.SelectedValue.Equals('0'))
        {
            Lblmsg.Text = "Please Select Entity.";
            return false;
        }
        else if (DdlBankInfo.SelectedValue.Equals('0'))
        {
            Lblmsg.Text = "Please Select Bank detail.";
            return false;
        }
        else if (TxtFTPServer.Text.Length < 3)
        {
            Lblmsg.Text = "Please Enter Ftp Server Detail.";
            return false;
        }
        else if (TxtFTPServer.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtFTPServer.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Ftp Server Detail.";
            return false;
        }
        else if (TxtFolderName.Text.Length < 3)
        {
            Lblmsg.Text = "Please Enter Ftp Folder Name.";
            return false;
        }
        else if (TxtFolderName.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtFolderName.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Ftp Folder Name.";
            return false;
        }
        else if (TxtLoginId.Text.Length < 3)
        {
            Lblmsg.Text = "Please Enter Login ID.";
            return false;
        }
        else if (TxtLoginId.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtLoginId.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Login ID.";
            return false;
        }
        else if (TxtPasswd.Text.Length < 3)
        {
            Lblmsg.Text = "Please Enter Password.";
            return false;
        }
        else
        {
            return true;
        }
    }

    public void resetfield()
    {
        ddlEntity.SelectedIndex = 0;
        DdlBankInfo.SelectedIndex = 0;
        TxtFTPServer.Text = "";
        TxtLoginId.Text = "";
        TxtPasswd.Text = "";
        TxtFolderName.Text = "";
    }

    public void GetFtpdeatail()
    {
        objbankaccountBAL = new PayerBankAccountBAL();
        DataTable dt = new DataTable();
        try
        {
             string cacheKey = "FtpTpaDetail";
             if (Cache[cacheKey] == null)
             {
                objbankaccountBAL.GetFtpdeatail();   
             }
             dt = (DataTable)Cache[cacheKey]; 
             GVHealthScheme.DataSource = dt;
             GVHealthScheme.DataBind(); 
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }
    #endregion

}
