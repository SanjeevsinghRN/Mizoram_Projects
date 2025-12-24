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


public partial class Payer_DataCollectionPrint : System.Web.UI.Page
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
            string policyno = string.Empty;
            string rationcardno = string.Empty;

            string memberName = string.Empty;
            string gender = string.Empty;
            string mobileNo = string.Empty;
            string district = Request.QueryString["district"] == null ? string.Empty : QueryStringModule.DecryptParam("district", Request.QueryString["district"].ToString());
            string village = Request.QueryString["village"] == null ? string.Empty : QueryStringModule.DecryptParam("village", Request.QueryString["village"].ToString());
            string taluk = Request.QueryString["taluk"] == null ? string.Empty : QueryStringModule.DecryptParam("taluk", Request.QueryString["taluk"].ToString());
            string pincode = string.Empty;
            string isPrimary = "Y";

            dt = objClaimsBAL.getSearchMemberDetails("DATA_COLLECTION", policyno, rationcardno, tpacode, memberName, gender, mobileNo, district, village, taluk, pincode, isPrimary);
            Lblmsg.Text = dt.Rows.Count == 0 ? "There is no Item to Show." : string.Empty;

            //Lblmsg.Text = tpacode + "_" + district + "_" + village + "_" + taluk;

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                lblState.Text = "TAMIL NADU";
                lblDistrict.Text = dr["DIST_NAME"].ToString();
                lblBlock.Text = dr["TALUKNAME"].ToString();
                lblVillage.Text = dr["VILLAGENAME"].ToString();
            }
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
        int pageSize = 4;
        double totalPageNo = Math.Ceiling(Convert.ToDouble(Convert.ToDouble(ViewState["TotalRecords"]) / Convert.ToDouble(pageSize)));
        double page = Math.Ceiling( Convert.ToDouble(e.Item.ItemIndex + 1) / Convert.ToDouble(pageSize));
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && ((e.Item.ItemIndex + 1) % pageSize == 0))
        {
                StringBuilder pageFooter = new StringBuilder();
                pageFooter.Append("<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\">");
                pageFooter.Append("<tr>");
                pageFooter.Append("<th align='right'>");
                pageFooter.Append("Page ");
                pageFooter.Append(page);
                pageFooter.Append(" of ");
                pageFooter.Append(totalPageNo);
                pageFooter.Append("</th>");
                pageFooter.Append("</tr>");
                pageFooter.Append("</table>");
                e.Item.Controls.Add(new LiteralControl(pageFooter.ToString()));

                if (e.Item.ItemIndex + 1 != Convert.ToInt32(ViewState["TotalRecords"]))
                {
                    e.Item.Controls.Add(new LiteralControl("<p style='PAGE-BREAK-AFTER: always'> </p>"));

                    StringBuilder header = new StringBuilder();
                    header.Append("<table border=\"1\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\">");
                    header.Append("<tr>");
                    header.Append("<th style=\"width:15%\">State:<br />" + lblState.Text + " </th>");
                    header.Append("<th style=\"width:15%\">District:<br />" + lblDistrict.Text + "</th>");
                    header.Append("<th style=\"width:15%\">Block:<br />" + lblBlock.Text + "</th>");
                    header.Append("<th style=\"width:15%\">Gram Panchayat:<br />" + lblGramPanchayat.Text + "</th>");
                    header.Append("<th style=\"width:15%\">Village:<br />" + lblVillage.Text + "</th>");
                    header.Append("<th style=\"width:20%\">Activation toll free :<br />1800-212-4684<br />Helpline number: 1097</th>");
                    header.Append("</tr>");
                    header.Append("<tr>");
                    header.Append("<th>Family status:</th>");
                    header.Append("<td colspan=\"5\">1-Family found, 2-Family migrated, 3-Family could not be contacted, 4-Family does not exist</td>");
                    header.Append("</tr>");
                    header.Append("<tr>");
                    header.Append("<th>குடும்ப நிலை</th>");
                    header.Append("<td colspan=\"5\">1.கண்டுபிடிக்கப்பட்ட குடும்பம் 2.இடம் பெயர்ந்த குடும்பம் 3.தொடர்பு கொள்ள முடியாத குடும்பம் 4.கிராமத்தில் குடும்பம் இல்லை</td>");
                    header.Append("</tr>");
                    header.Append("</table>");
                    e.Item.Controls.Add(new LiteralControl(header.ToString()));


                    StringBuilder str = new StringBuilder();
                    str.Append("<table border=\"1\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\"> ");
                    str.Append("<tr>");
                    str.Append("<th colspan=\"2\" style=\"width:20%\"></th>");
                    str.Append("<th style=\"width:15%\">Head of HH / Father Name <br />குடும்பத் தலைவர் / தந்தையின் பெயர்</th>");
                    str.Append("<th>Family Members <br />குடும்ப உறுப்பினர்கள்</th>");
                    str.Append("</tr>");
                    str.Append("</table>");
                    e.Item.Controls.Add(new LiteralControl(str.ToString()));
                }

        }

        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && ((e.Item.ItemIndex + 1) % pageSize != 0) && e.Item.ItemIndex + 1 == Convert.ToInt32(ViewState["TotalRecords"]))
        {
            StringBuilder pageFooter = new StringBuilder();
            pageFooter.Append("<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\">");
            pageFooter.Append("<tr>");
            pageFooter.Append("<th align='right'>");
            pageFooter.Append("Page ");
            pageFooter.Append(page);
            pageFooter.Append(" of ");
            pageFooter.Append(totalPageNo);
            pageFooter.Append("</th>");
            pageFooter.Append("</tr>");
            pageFooter.Append("</table>");
            e.Item.Controls.Add(new LiteralControl(pageFooter.ToString()));
        }
    }

}
