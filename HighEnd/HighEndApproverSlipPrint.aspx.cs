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
using System.IO;


public partial class HighEnd_HighEndApproverSlipPrint : System.Web.UI.Page
{
    #region PRIVATE FIELDS

    HighEndBAL objHighEndBAL = null;
    HelperBAL objHelperBAL = null;
    PreauthClaimsBAL objPreAuthClaims = new PreauthClaimsBAL();
    BanksBAL objBanksBAL = null;
    string defaultlogo = "../images_hcon/tamilnadu5.gif";
    string defaultStyle = "../stylesync.css";
    int w0 = 150;
    UploadLogoStyleBAL objUploadLogo = new UploadLogoStyleBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        objHelperBAL = new HelperBAL();
        objBanksBAL = new BanksBAL();
        objHighEndBAL =new HighEndBAL();
        string payer = string.Empty;
        string payerScheme = string.Empty;
        string strRefno = string.Empty;
        string strHid = string.Empty;
        string entitytype= string.Empty;
        DataTable dt=null;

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
            if (!IsPostBack)
            {

                if (Request.QueryString["refno"] != null)
                {
                    ViewState["DP_refno"] = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                    strRefno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;

                    DataSet highEndDs = objHighEndBAL.GetHighEndDisplay(strRefno, "0");
                    dt = highEndDs.Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        DataRow drow = dt.Rows[0];

                        lblMeetingDate.Text = drow["COMMITTEE_MEETING_DATE1"].ToString();

                        lblPatientName.Text = drow["PATIENT_NAME"].ToString();
                        lblHospNo.Text = drow["HNO"].ToString();
                        lblDonorName.Text = drow["DONOR_NAME"].ToString().Trim().Length > 0 ? drow["DONOR_NAME"].ToString() : "NIL";

                        string strGender = string.Empty;
                        if (drow["GENDER"].ToString().Equals("M"))
                            strGender = "Male";
                        else if (drow["GENDER"].ToString().Equals("F"))
                            strGender = "Female";
                        else if (drow["GENDER"].ToString().Equals("T"))
                            strGender = "Transgender";

                        int numAge = 0; string strAge = "&nbsp;&nbsp;";
                        if (drow["AGE"].ToString().Trim().Length > 0 && int.TryParse(drow["AGE"].ToString().Trim(), out numAge))
                        {
                            string strAgeTime = string.Empty;
                            if (drow["AGE_Time"].ToString() == "01")
                                strAgeTime = "Years";
                            if (drow["AGE_Time"].ToString() == "02")
                                strAgeTime = "Months";
                            if (drow["AGE_Time"].ToString() == "03")
                                strAgeTime = "Days";
                            strAge = numAge.ToString() + " " + strAgeTime;
                        }
                        lblAge.Text = strAge + " /  " + strGender;

                        lblHospName.Text = drow["HOSPNAME"].ToString();
                        lblDepartment.Text = drow["DEPARTMENT"].ToString();
                        lblDistrict.Text = drow["PATIENT_DISTRICT"].ToString();
                        lblCardNo.Text = drow["PR_TPAID"].ToString();

                        txtCmCellPettionNo.Text = drow["CM_CELL_PETITION_NO"].ToString();
                        txtPresentingComplaint.Text = drow["PRESENTING_COMPLAINT"].ToString();
                        txtSignficantPastIllness.Text = drow["SIGNIFICANT_PAST_ILLNESS"].ToString();
                        txtPositiveClinicalFindings.Text = drow["POSITIVE_CLINICAL_FINDINGS"].ToString();
                        txtProvisionalDiagnosis.Text = drow["PROVISIONAL_DIAGNOSIS"].ToString();
                        txtInvestigationDiagnosis.Text = drow["INVESTIGATION_DIAGNOSIS"].ToString();
                        txtDeclartionBy.Text = drow["DECLARTION_BY_TREATING_CONSULTANT"].ToString();
                        txtBenificiaryFinancialReport.Text = drow["BENEFICIARY_FINANCIAL_ASSESSMENT_REPORT"].ToString();
                        lblPackage.Text = drow["PACKAGE_PRO"].ToString();
                        if (drow["MO_STATUS"].ToString().Length > 0)
                        {
                            string[] strStatus = drow["MO_STATUS"].ToString().Split('-');
                            lblStatus.Text = strStatus.Length > 0 ? strStatus[0].ToString() : String.Empty;
                        }
                    }
                }

                #region LOGO
                try
                {
                    string logostr = defaultlogo;
                    if (logostr.Length > 3)
                    {
                        string imageloc = Server.MapPath("~/images_hcon") + "/" + logostr;
                        if (File.Exists(imageloc))
                        {
                            payerlogo.Src = "../images_hcon/" + logostr;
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

                            payerlogo.Width = Convert.ToInt32(w1);
                            payerlogo.Height = Convert.ToInt32(h1);
                        }
                        else
                        {
                            payerlogo.Visible = false;
                        }

                    }


                }
                finally
                {
                    if (dt != null) { dt.Dispose(); }
                }
                #endregion
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.print();", true);

            }
        }
    }

    #endregion

  

}
