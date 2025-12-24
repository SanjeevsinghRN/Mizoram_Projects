using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.IO;
using System.Configuration;

public partial class PPN_TPA_UI_AuthorizationLetter : System.Web.UI.Page
{
    #region PRIVATE FIELD
    //ClaimsBAL objClaim = new ClaimsBAL();
    PreAuthBAL objpreAuth = new PreAuthBAL();
    UploadLogoStyleBAL objUploadLogo = new UploadLogoStyleBAL();
    HospitalEmpanelmentBAL objHospitalEmpanelment = new HospitalEmpanelmentBAL();
    int w0 = 150;
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    //HelperBAL objHelperBAL = null;
    string dechistoryid = null;
    string decrefno = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {

        DataTable dt = null;
        DataTable dt1=null;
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
                Page.EnableViewState = false;
                if (Request.QueryString["refno"] != null)
                {
                    decrefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
                }
                if (Request.QueryString["historyid"] != null)
                {
                    dechistoryid = QueryStringModule.DecryptParam("historyid", Request.QueryString["historyid"]);
                }
                if (!IsPostBack)
                {
                    if ((Convert.ToString(decrefno) != null) && (Convert.ToString(dechistoryid) != null))
                    {
                        string refno = Convert.ToString(decrefno);
                        string historyid = Convert.ToString(dechistoryid);
                        if ((refno.Length > 3) && (refno.Length < 25) && (historyid.Length < 3))
                        {
                            if ((refno.Contains("'")) || (refno.Contains("--")) || (refno.Contains(";")) || (historyid.Contains("'")) || (historyid.Contains("--")) || (historyid.Contains(";")))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Ref No. or History Id !!');window.close();", true);
                            }
                            else
                            {

                                dt = objpreAuth.getHistory(refno, historyid);
                                if (dt.Rows.Count > 0)
                                {
                                    DataRow authorizationInfo = dt.Rows[0];
                                    LBLAge.Text = authorizationInfo["pr_age"].ToString();
                                    if (authorizationInfo["AUTHRIZATIONNO"].ToString().Length > 3)
                                    {
                                        LBLPreAuthNo.Text = authorizationInfo["AUTHRIZATIONNO"].ToString();
                                    }
                                    else
                                    {
                                        LBLPreAuthNo.Text = refno + "-" + historyid;
                                    }
                                    LBLName.Text = authorizationInfo["pr_name"].ToString();
                                    LBLSex.Text = authorizationInfo["pr_sex"].ToString();
                                    LBLDiagnosis.Text = authorizationInfo["adailment"].ToString();
                                    LBLAppAmount.Text = authorizationInfo["appamount"].ToString();
                                    LBLAppAmountWords.Text = authorizationInfo["appamountwords"].ToString();
                                    LBLTO.Text = authorizationInfo["hospname"].ToString();
                                    LBLDate.Text = authorizationInfo["AUTHORIZEDTIME1"].ToString();
                                    LBLTPAID.Text = authorizationInfo["pr_tpaid"].ToString();
                                    LBLAdmitDate.Text = authorizationInfo["adate"].ToString();
                                    LBLRemarks.Text = authorizationInfo["remarks"].ToString();
                                    //LBLPreAuthNo.Text = decrefno.ToString();
                                    //LBLDated.Text = currentDTString;
                                    //LBLPatientName.Text = authorizationInfo["pr_name"].ToString();
                                    //LBLSex.Text = authorizationInfo["pr_sex"].ToString();
                                    //LBLAddress.Text = authorizationInfo["pr_add"].ToString();
                                    //LBLRelation.Text = authorizationInfo["relation"].ToString();
                                    //LBLInsuredPerson.Text = authorizationInfo["employeename"].ToString();
                                    //LBLTPAID.Text = authorizationInfo["pr_tpaid"].ToString();
                                    //LBLTPAName.Text = authorizationInfo["pr_tpa"].ToString();
                                    LBLPolicyNo.Text = authorizationInfo["pr_polno"].ToString();
                                    //LBLHospitalName.Text = authorizationInfo["hospname"].ToString();
                                    //LBLReasonHospitalization.Text = authorizationInfo["adailment"].ToString();
                                    //LBLMedicalConsultant.Text = authorizationInfo["treatdoctor"].ToString();
                                    //LBLApprovedAmount.Text = authorizationInfo["appamount"].ToString();
                                    //LBLApprovedBy.Text = authorizationInfo["approvedby"].ToString();
                                    //LBLTPANameConditions.Text = authorizationInfo["pr_tpa"].ToString();
                                    //LBLHospName.Text = authorizationInfo["hospname"].ToString();
                                    NewEntityBAL objnewentityBAL = new NewEntityBAL();
                                    PowerEntityViewBO objPowerEntityViewBO = new PowerEntityViewBO();
                                    string etype = "T";
                                    objPowerEntityViewBO = objnewentityBAL.RetrivePowerEntity(authorizationInfo["TPACODE"].ToString(), etype, "0");
                                    LblContactno.Text = objPowerEntityViewBO.PHONE1.ToString().Trim();
                                    LblFax.Text = objPowerEntityViewBO.FAX.ToString().Trim();
                                    Lblemail.Text = objPowerEntityViewBO.EMAIL.ToString().Trim();
                                    dt1 = objHospitalEmpanelment.SelectProviderInfo(refno, historyid);
                                    if (dt1.Rows.Count > 0)
                                    {
                                        LBLRegNo.Text = dt1.Rows[0]["REGISTRATION_NO"].ToString().Trim();
                                        LBLFaxNo.Text = dt1.Rows[0]["FAX"].ToString().Trim();
                                    }
                                    string entitycode = authorizationInfo["TPACODE"].ToString();
                                    //Added on 2/9/13 by Raj Sharma : Commettee Aprroval Amount for High end
                                    string cmtApr = string.Empty;
                                    cmtApr = objpreAuth.getCommeteeApprvd(refno, entitycode);
                                    if (cmtApr.Length > 0)
                                    {
                                        lblCmtAprAmt.Visible = true;
                                        lblCmmtApprAmnt.Visible = true;
                                        lblCmmtApprAmnt.Text = authorizationInfo["COMMTAPPAMOUNT"].ToString();
                                    }
                                    else
                                    {
                                        lblCmtAprAmt.Visible = false;
                                        lblCmmtApprAmnt.Visible = false;
                                    }
                                    //End
                                    #region LOGO
                                    try
                                    {
                                        string cachekey = entitycode + "LogoStyle";
                                        if (Cache[cachekey] == null)
                                        {
                                            objUploadLogo.GetEntityLogoAndStyle(entitycode);
                                        }

                                        ArrayList arylist = (ArrayList)Cache[cachekey];

                                        string logostr = "";
                                        if (arylist != null)
                                        {
                                            if (arylist.Count > 0)
                                            {
                                                logostr = arylist[0].ToString();
                                                if (logostr.Length > 3)
                                                {
                                                    string imageloc = Server.MapPath("~/images_hcon") + "/" + logostr;
                                                    if (File.Exists(imageloc))
                                                    {
                                                        hconlogo.Src = "../../../images_hcon/" + logostr;
                                                        System.Drawing.Image Image1 = System.Drawing.Image.FromFile(imageloc);
                                                        double h1 = Image1.PhysicalDimension.Height;
                                                        double w1 = Image1.PhysicalDimension.Width;

                                                        double ratio = h1 / w1;

                                                        if (w1 > w0)
                                                        {
                                                            w1 = w0;
                                                            h1 = ratio * w0;
                                                        }
                                                        if (h1 > w0)
                                                        {
                                                            h1 = w0;
                                                            w1 = 1 / ratio * w0;
                                                        }

                                                        hconlogo.Width = Convert.ToInt32(w1);
                                                        hconlogo.Height = Convert.ToInt32(h1);
                                                    }
                                                    else
                                                    {
                                                        hconlogo.Visible = false;
                                                    }

                                                }

                                            }
                                        }
                                    }

                                    finally
                                    {
                                        if (dt != null) { dt.Dispose(); }
                                        if (dt1 != null) { dt1.Dispose(); }
                                    }
                                    #endregion
                                    string status = authorizationInfo["PREAUTHSTATUS"].ToString();
                                    switch (status)
                                    {
                                        case "APPROVED":
                                            LblAuthHeader.Text = "AUTHORIZAION LETTER";
                                            break;
                                        case "ENHANCED":
                                            LblAuthHeader.Text = "ENHANCEMENT AUTHORIZAION LETTER";
                                            break;
                                        case "DENIED":
                                            LblAuthHeader.Text = "DENIAL OF CASHLESS ACCESS";
                                            break;
                                        case "NEED MORE INFO":
                                            LblAuthHeader.Text = "ADDITIONAL INFORMATION REQUEST";
                                            break;
                                        default:
                                            LblAuthHeader.Text = "PAYER RESPONSE LETTER";
                                            break;

                                    }
                                }

                            }
                        }

                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Ref No. or History Id !!');window.close();", true);
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Ref No. or History Id !!');window.close();", true);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('There seems to be an Exception.  !!');window.close();", true);
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }
    #endregion

 }