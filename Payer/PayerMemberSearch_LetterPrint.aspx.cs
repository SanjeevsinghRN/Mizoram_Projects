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
using System.Text;

public partial class Payer_PayerMemberSearch_LetterPrint : System.Web.UI.Page
{
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();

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

                if (!IsPostBack)
                {
                    FillData();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
        }
    }


    private void FillData()
    {
        ClaimsBAL objClaimsBAL = new ClaimsBAL();
        try
        {
            DataTable dt = new DataTable();

            string tpacode = Request.QueryString["payerCode"] == null ? "T_18193" : QueryStringModule.DecryptParam("payerCode", Request.QueryString["payerCode"].ToString());
            string policyno = Request.QueryString["policyno"] == null ? string.Empty : QueryStringModule.DecryptParam("policyno", Request.QueryString["policyno"].ToString());
            string rationcardno = string.Empty;

            string memberName = string.Empty;
            string gender = string.Empty;
            string mobileNo = string.Empty;
            string district = Request.QueryString["district"] == null ? string.Empty : QueryStringModule.DecryptParam("district", Request.QueryString["district"].ToString());
            string village = Request.QueryString["village"] == null ? string.Empty : QueryStringModule.DecryptParam("village", Request.QueryString["village"].ToString());
            string taluk = Request.QueryString["taluk"] == null ? string.Empty : QueryStringModule.DecryptParam("taluk", Request.QueryString["taluk"].ToString());
            string pincode = string.Empty;
            string isPrimary = "Y";
            
            // dt = objMemberBAL.GetMemberPrintCardData(urnno, entitycode);

            dt = objClaimsBAL.getSearchMemberDetails("MAIN_MEMBER_WITH_FAMILYMEMBER", policyno, rationcardno, tpacode, memberName, gender, mobileNo, district, village, taluk, pincode, isPrimary);
            Lblmsg.Text = dt.Rows.Count == 0 ? "There is no Item to Show." : string.Empty;

            //Lblmsg.Text = tpacode + "_" + district + "_" + village + "_" + taluk;

            //if (dt.Rows.Count > 0)
            //{
            //    DataRow dr = dt.Rows[0];
            //    lblState.Text = "TAMIL NADU";
            //    lblDistrict.Text = dr["MEMB_DISTRICT"].ToString();
            //    lblBlock.Text = dr["CITY"].ToString();
            //    lblVillage.Text = dr["MEMB_VILLAGE"].ToString();
            //}

            ViewState["TotalRecords"] = dt.Rows.Count;
            Repeater1.DataSource = dt;
            Repeater1.DataBind();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
        }
        finally
        {
            objClaimsBAL = null;
        }
    }

    protected void Repeater1_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

    }
}
