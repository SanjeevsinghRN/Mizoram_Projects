using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LabSync_BulkImportPackagehComm : System.Web.UI.Page
{
    PackageBAL objPackageBAL = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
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
                    string userrole = Convert.ToString(Session["userrole"]);
                    if (userrole.Contains("Admin") || userrole.Contains("Manager") || userrole.Contains("Power") || userrole.Contains("Super"))
                    {
                        //TxtPayer.Attributes.Add("onchange", "javascript:return PayerTextChange('payer');");
                        //TxtCorporate.Attributes.Add("onchange", "javascript:return PayerTextChange('corp');");
                    }
                    else
                    {
                        BtnImport.Visible = false;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void BtnImport_OnClick(object sender, EventArgs e)
    {
        string entityCode = Convert.ToString(Session["entitycode"]);
        bool emailSend = false;
        objPackageBAL = new PackageBAL();
        string vResult = "";
        string vResult1 = "";
        try
        {
            if (HidCorpId.Value.Trim().Length > 0)
            {
                vResult = objPackageBAL.Hcomm_PackageBulkImport(HidPayerId.Value.Trim(), HidCorpId.Value.Trim(), Convert.ToString(Session["userid"]), entityCode);
            }
            if (HidPayerId1.Value.Trim().Length > 0)
            {
                vResult1 = objPackageBAL.Hcomm_PackageBulkImportTPA(HidPayerId.Value.Trim(), HidPayerId1.Value.Trim(), Convert.ToString(Session["entitycode"]), entityCode);
            }
            emailSend = true;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
        finally
        {
            if (emailSend)
            {
                objPackageBAL = null;
                string PkgCntpayer = "";
                string PkgCntcorp = "";
                if (HidCorpId.Value.Trim().Length > 0)
                {
                    PkgCntcorp = vResult;
                }
                if (HidPayerId1.Value.Trim().Length > 0)
                {
                    PkgCntpayer = vResult1;
                }
                if (PkgCntcorp != "")
                {
                    if (PkgCntcorp.Equals("0"))
                    {
                        Lblmsg.Text = "No Packages to Import from the Payer: " + TxtPayer.Text + " to the Corporate: " + TxtCorporate.Text;
                    }
                    else
                    {
                        Lblmsg.Text = "Packages (Total: " + PkgCntcorp + ") are Imported from Payer: " + TxtPayer.Text + " to the Corporate: " + TxtCorporate.Text;
                    }
                }
                if (PkgCntpayer != "")
                {
                    if (PkgCntpayer.Equals("0"))
                    {
                        Lblmsg.Text = "No Packages to Import from the Payer: " + TxtPayer.Text + " to the Payer: " + TxtPayer1.Text;
                    }
                    else
                    {
                        Lblmsg.Text = "Packages (Total: " + PkgCntpayer + ") are Imported from Payer: " + TxtPayer.Text + " to the Payer: " + TxtPayer1.Text;
                    }
                }
                if (PkgCntcorp != "" & PkgCntpayer != "")
                {
                    Lblmsg.Text = "Packages (Total: " + PkgCntpayer + ") are Imported from Payer: " + TxtPayer.Text + " to the Payer: " + TxtPayer1.Text + " And " +
                                  "  Packages (Total: " + PkgCntcorp + ") are Imported from Payer: " + TxtPayer.Text + " to the Corporate: " + TxtCorporate.Text;
                }
            }
        }
    }
}