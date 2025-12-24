/*'**************************************************************************************************************************************************************
'   File Name        : OP_BulkImportPackagePPN.aspx
'   Author Name      : Santhosh 
'   Date of creation : 13/07/2012
'   Summary          : OP_BulkImportPackagePPN  Page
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
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class OP_LabSync_OP_BulkImportPackagePPN : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    OPPackageBAL objOPPackageBAL = new OPPackageBAL();
    double CacheExp = 5;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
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
                string entitycode = Convert.ToString(Session["entitycode"]);
                PayerEntityCode.Value = entitycode;

                TxtHospital1.Attributes.Add("onfocus", "javascript:SetMasterContextKey('onload');");
                TxtHospital2.Attributes.Add("onfocus", "javascript:SetMasterContextKey('onload');");
                BtnImport.Attributes.Add("onclick", "javascript:return ValidateHospcode(event);");
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void BtnImport_OnClick(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            bool availCheck = false;  //Change to 'true' to enable Confirmation Check, if Package Rate Already Exists for the Destination Hosp. 
            string hospCode1 = TxtHospCode1.Value.Trim();
            string hospCode2 = TxtHospCode2.Value.Trim();
            if (hospCode1.Length < 3 || TxtHospital1.Text.Trim().Length < 3)
            {
                Lblmsg.Text = "Please Enter Source Hospital.";
            }
            else if (hospCode2.Length < 3 || TxtHospital2.Text.Trim().Length < 3)
            {
                Lblmsg.Text = "Please Enter Destination Hospital.";
            }
            else if (hospCode1 == hospCode2)
            {
                Lblmsg.Text = "Source Hospital and Destination Hospital Should Be Different.";
            }
            else
            {
                bool importFlag = true;
                string entityCode = Convert.ToString(Session["entitycode"]);
                string hospCode = TxtHospital2.Text.Trim();
                string cacheKey = entityCode + "_OP_PRateIbx";
                if (Cache[cacheKey] == null)
                {
                    ShowProviderInfo(entityCode);
                }
                dt = (DataTable)Cache[cacheKey];
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        bool avaiFlag = false;
                        foreach (DataRow dRow in dt.Rows)
                        {
                            if ((Convert.ToString(dRow["PAYER_CODE"]).Equals(entityCode)) && (Convert.ToString(dRow["DCLABCODE"]).Equals(hospCode1)))
                            {
                                avaiFlag = true;
                                break;
                            }
                        }
                        if (avaiFlag)
                        {
                            if (availCheck)
                            {
                                foreach (DataRow dRow in dt.Rows)
                                {
                                    if ((Convert.ToString(dRow["PAYER_CODE"]).Equals(entityCode)) && (Convert.ToString(dRow["DCLABCODE"]).Equals(hospCode2)))
                                    {
                                        importFlag = false;
                                        LblHosp.Text = TxtHospital2.Text;
                                        ModalPopupExtender2.Show();
                                    }
                                }
                            }
                        }
                        else
                        {
                            importFlag = false;
                            Lblmsg.Text = "Package Rate is Not Available for the Hospital : " + TxtHospital1.Text;
                        }
                    }
                }

                if (importFlag)
                {
                    BulkImport();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    protected void BtnOK_OnClick(object sender, EventArgs e)
    {
        try
        {
            BulkImport();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    #endregion

    #region  PRIVATE METHODS
    
    protected void ShowProviderInfo(string entityCode)
    {
        DataTable oDt = new DataTable();
        try
        {
            oDt = objOPPackageBAL.ShowProviderInfo(entityCode,"");
            string cachekey = entityCode + "_OP_PRateIbx";
            Cache.Insert(cachekey, oDt, null, DateTime.Now.AddMinutes(CacheExp), TimeSpan.Zero);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        finally
        {
            if (oDt != null)
            {
                oDt.Dispose();
            }
        }
    }

    private void BulkImport()
    {
        string entityCode = "";
        string hospCode1 = "";
        string hospCode2 = "";
        string userid = "";
        bool emailSend = false;
        string vRESULT = "";
        try
        {
            entityCode = Convert.ToString(Session["entitycode"]);
            userid = Convert.ToString(Session["userid"]);
            hospCode1 = TxtHospCode1.Value.Trim();
            hospCode2 = TxtHospCode2.Value.Trim();
            vRESULT = objOPPackageBAL.BulkPackageImport(entityCode, hospCode1, hospCode2,userid);
            emailSend = true;
        }
        catch (Exception ex)
        {

            Lblmsg.Text = "There Seems to be an Exception ... Please Inform the IT Team.";
        }
        finally
        {
            if (emailSend)
            {
                string Result = vRESULT;
                if (Result.Equals("insert"))
                {
                    Lblmsg.Text = "Package Rate has been Successfully Imported from " + TxtHospital1.Text + " to " + TxtHospital2.Text + ".";
                }
                else if (Result.Equals("update"))
                {
                    ModalPopupExtender2.Hide();
                    Lblmsg.Text = "Package Rate has been Updated for " + TxtHospital2.Text + " with " + TxtHospital1.Text + " Package Rate Data.";
                }
                else
                {
                    Lblmsg.Text = "No Package Rate is Available for " + TxtHospital1.Text + ".";
                }

                if (!Result.Equals("invalid"))
                {
                    objOPPackageBAL.CreatePackageRateCache(entityCode, hospCode2);
                    string cacheKey = entityCode + "_OP_PRateIbx";
                    Cache.Remove(cacheKey);
                }
            }
        }
    }

    #endregion
}
