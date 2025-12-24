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

public partial class OP_CGHS_OP_EmergencyPreauthAuditrial : System.Web.UI.Page
{
    #region PUBLIC FIELDS
    OPEmergencyPreauthDraftBAL objEmergencyPreauthDraftBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decrefno = null;
    string dechistoryid = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        string refno = "";
        string historyid = "";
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
                if (Request.QueryString["refno"] != null)
                {
                    decrefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
                }
                if (Request.QueryString["historyid"] != null)
                {
                    dechistoryid = QueryStringModule.DecryptParam("historyid", Request.QueryString["historyid"]);
                }
                if (decrefno != null)
                {
                    if (!IsPostBack)
                    {
                        refno = Convert.ToString(decrefno);
                        HyperLinkRefNo.Text = refno.ToString();
                        HyperLinkRefNo.NavigateUrl = QueryStringModule.Encrypt("OP_EmergencyPreauthAuditrial.aspx?refno=" + refno);
                        FillHistoryGrid(refno);
                        FillEmergencyPreauthAuditrial(refno);
                    }
                    //HistoryGridView.Columns[3].Visible = false;
                    //HistoryGridView.Columns[4].Visible = false;
                }
                if ((decrefno != null) && (dechistoryid != null))
                {
                    refno = Convert.ToString(decrefno);
                    historyid = Convert.ToString(dechistoryid);
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblMessage.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }
    #endregion

    #region PRIVATE METHODS

    private void FillHistoryGrid(string refno)
    {
        DataTable dt = new DataTable();
        objEmergencyPreauthDraftBAL = new OPEmergencyPreauthDraftBAL();
        try
        {
            dt = objEmergencyPreauthDraftBAL.FillAuditrialHistoryGrid(refno);
            HistoryGridView.DataSource = dt;
            HistoryGridView.DataBind();
        }
        finally
        {

        }
    }

    private void FillEmergencyPreauthAuditrial(string refno)
    {
        string historyid = "";
        DataTable dt = new DataTable();
        string payercode = Convert.ToString(Session["entitycode"]);
        objEmergencyPreauthDraftBAL = new OPEmergencyPreauthDraftBAL();
        try
        {
            if (dechistoryid != null)
            {
                historyid = Convert.ToString(dechistoryid);
                dt = objEmergencyPreauthDraftBAL.FillPreauthAuditrial(refno, payercode, historyid);
            }
            else
            {
                dt = objEmergencyPreauthDraftBAL.FillEmergencyDraftDetails(refno, payercode);
            }
            if (dt.Rows.Count > 0)
            {
                DataRow drow = dt.Rows[0];

                lblTPAID.Text = drow["PR_TPAID"].ToString();                      
                LblFamilyCardNo.Text = drow["FAMILY_CARD_NO"].ToString();         
                lblempdiagnocenter.Text = drow["HOSP_NAME"].ToString();           
                string payerzone = drow["PAYER_ZONE"].ToString();
                if (payerzone.Equals("Select Payer Zone"))
                {
                    lbltpazone.Text = "";
                }
                else
                {
                    lbltpazone.Text = drow["PAYER_ZONE"].ToString();
                }
                LblFamilyCardType.Text = drow["FAMILY_CARD_TYPE"].ToString();     
                LblFamilyType1.Text = drow["FAMILY_TYPE"].ToString();             
                LblFamilyHeadName.Text = drow["FAMILY_HEAD_NAME"].ToString();     
                LblRelationWithHead.Text = drow["RELATION_WITH_HEAD"].ToString(); 
                LblPatientName.Text = drow["PATIENT_NAME"].ToString();            
                string cast = drow["CASTE"].ToString();
                if (cast.Equals("Select"))
                {
                    Lblmastercast.Text = "";       
                }
                else
                {
                    Lblmastercast.Text = drow["CASTE"].ToString();            
                }

                LblDateOfBirth.Text = drow["DATE_OF_BIRTH1"].ToString();                 
                Lblage.Text = drow["AGE"].ToString();                        
                string agetime = drow["AGE_Time"].ToString();
                if (agetime.Equals("01"))
                {
                    Lblage.Text = drow["AGE"].ToString() + " Years";   
                }
                if (agetime.Equals("02"))
                {
                    Lblage.Text = drow["AGE"].ToString() + " Months";  
                }
                if (agetime.Equals("03"))
                {
                    Lblage.Text = drow["AGE"].ToString() + " Days"; 
                }

                string gender = drow["GENDER"].ToString();
                if (gender.Equals("M"))
                {
                    Lblgender.Text = "Male";
                }
                else if (gender.Equals("F"))
                {
                    Lblgender.Text = "Female";
                }
                else
                {
                    Lblgender.Text = "Transgender";
                }
                LblMaritalStatus.Text = drow["MARITAL_STATUS"].ToString();
                string ischild = drow["IS_CHILD"].ToString();
                if (ischild.Equals("1"))
                {
                    LblIsChild.Text = "YES";    
                }
                else
                {
                    LblIsChild.Text = "NO";
                }
                Lblgender1.Font.Bold = true;
                LblVillage.Text = drow["PATIENT_VILLAGE"].ToString();                      
                LblCityTB.Text = drow["PATIENT_TALUK"].ToString();                        
                LblDistrict.Text = drow["PATIENT_DISTRICT"].ToString();                 
                LblPostalCodeTB.Text = drow["PINCODE"].ToString();               
                LblState.Text = drow["PATIENT_STATE"].ToString();                
                LblCountryTB.Text = drow["PATIENT_COUNTRY"].ToString();          
                LblAddress1.Text = drow["ADDRESS"].ToString();                   
                LblMobileNo.Text = drow["MOBILE"].ToString();                    
                LblMail.Text = drow["EMAIL"].ToString();                         
                LblCardIssueDate.Text = drow["CARD_ISSUE_DATE1"].ToString();     
                LblInsurComp.Text = drow["ENTITYNAME"].ToString();               
                LblDateReportingNWH.Text = drow["DATE_REPORTING_NWH1"].ToString();
                LblPatientIPNo.Text = drow["PATIENT_IP_NO"].ToString();           
                LblReferrer.Text = drow["REFERAL_TYPE"].ToString();               
                Lblreferaldate.Text = drow["DATE_OF_REFERAL1"].ToString();        
                LblReferalId.Text = drow["REFERAL_ID"].ToString();                
                LblReferrerRemarks.Text = drow["REFERRER_REMARKS"].ToString();    
                LblFromDate.Text = drow["ADATE"].ToString().Trim();               
                Lblpdiagnosis1.Text = drow["PDIAGNOSIS1"].ToString();
                //Added by Karthick Aadhar Card No on 19/01/2015
                //LblAadharCardNo.Text = drow["AADHAR_CARD_NO"].ToString(); 
            }
        }
        finally
        {

        }
    }

    #endregion
    protected void HistoryGridView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
                string url = hyper.NavigateUrl.ToString();
                hyper.NavigateUrl = QueryStringModule.Encrypt(url);
            }
        }
    }
}
