using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class Payer_AgentInbox : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PayerAgent objagent = new PayerAgent();
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }
        else
        {
            if (!IsPostBack)
            {
                LblUserName.Text = Session["username"].ToString();
                string userrole = Session["userrole"].ToString().Trim();
                string entitytype = Session["entitytype"].ToString();
                string agentid="AG_00";
                string saleRepid = "SR_00";
                
                a_agent_info.Visible = true;
                if (userrole.Contains("Agent"))
                {
                    a_payout.Visible = true;
                    a_payout_rules.Visible = true;
                    a_sales_rep.Visible = true;
                    a_new_sales_rep.Visible = true;
                    a_sales_rep_type.Visible = true; 
                    agentid = Session["userid"].ToString();
                    a_agent_info.HRef = "PayerNewAgent.aspx?agentid=" + agentid;
                }
                else if (userrole.Contains("Sales Rep"))
                {                          
                    saleRepid = Session["userid"].ToString();
                    agentid = objagent.GetAgentId(saleRepid);
                   // a_agent_info.InnerHtml
                    a_agent_info.HRef = "AgentSalesRepNew.aspx?SalesRepid=" + saleRepid;
                }
               
                Session["agentid"] = agentid;

                if (entitytype.Equals("I"))
                {
                   
                }
            }

        }
    }

}
