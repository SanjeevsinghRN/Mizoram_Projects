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
using Oracle.ManagedDataAccess.Client;

public partial class HS_Hosp_User : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }

        if (!IsPostBack)
        {
            string entityType = Session["entitytype"].ToString();
            if (entityType != "T")
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");

            }
            string userRole = Session["userRole"].ToString();
            
            if (!userRole.Contains("Finance"))
            {
                TR_ePayment.Visible = false;
                TR_PackageRate.Visible = false;
            }

            string entityname = Session["entityName"].ToString();
            if ((entityname.Contains("CGHS")) || (entityname.Contains("ECHS")))
            {
                if (userRole.Contains("Validator"))
                {
                    A_CGHS_AuthReq.Visible = false;
                }
                else
                {
                    A_CGHS_AuthReq.Visible = true;
                }
            }
            else
            {
                A_CGHS_AuthReq.Visible = false;
            }

            GetUserDetails();
            
        }
        GetNewsFromDB();
    }
    private void GetUserDetails()
    {
        usernamelbl.Text = Session["userName"].ToString();
        rolenamelbl.Text = Session["userRole"].ToString();
        lastloggedinlbl.Text = Session["LastLoginTime"].ToString();
        currenttimelbl.Text = Session["currentlogintime"].ToString();
        tpanamelbl.Text = Session["entityName"].ToString();
    }

    private void GetNewsFromDB()
    {
        
        DataTable TPANewsDT = (DataTable)Application["NewsTPA"];
        string strScrolling = "";
        HtmlTableCell cellScrolling = new HtmlTableCell();
        strScrolling = "<Marquee OnMouseOver='this.stop();' OnMouseOut='this.start();' direction='up'  align='center' scrollamount='1'  width='150px' height='150px'>";
        foreach (DataRow dr in TPANewsDT.Rows)
        {
            //strScrolling = strScrolling + "<a href='#' OnClick="+"javascript:window.open('newsDetail.aspx?NewsId="+OracleRdr.GetValue(0)  +"','NewsDetail','width=400,height=400;toolbar=no;');"+"><font  face='verdana' size='2' color='#ffffff'>"+ OracleRdr.GetValue(1)  +"</a>&nbsp;&nbsp;"+OracleRdr.GetValue(2).ToString()+"</font><br><br>";
            strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../../../newsDetail.aspx?NewsId=" + dr[0].ToString() + "','NewsDetail','width=700,height=400;toolbar=no;');" + "><font  face='tahoma' size='2' color='#ffffff'>" + dr[1].ToString() + "</a>&nbsp;&nbsp;</font><br><br>";

        }
        strScrolling = strScrolling + "</Marquee>";
        cellScrolling.InnerHtml = strScrolling;
        rowScrolling.Cells.Add(cellScrolling);

    }

}
