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
            Response.Redirect("../../../UserManagement/HS_Gen_Login.aspx");
        }
       
        if (!IsPostBack)
        {
            string entityType = Session["entitytype"].ToString();
            string userrole = Session["userRole"].ToString();
            if (userrole != "HS Portfolio User")
            {
                if ((entityType == "D") || ((entityType == "H")))
                { }
                else
                { Response.Redirect("../../../UserManagement/HS_Gen_Login.aspx"); 
                }
                //if (entityType != "D")

                //{ Response.Redirect("../../../UserManagement/HS_Gen_Login.aspx"); }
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
        hospitalnamelbl.Text = Session["entityName"].ToString();
    }

    
    protected void LogoutLink_Click(object sender, EventArgs e)
    {

    }
    private void GetNewsFromDB()
    {
        DataTable DCNewsDT = (DataTable)Application["NewsDC"];
        string strScrolling = "";
        HtmlTableCell cellScrolling = new HtmlTableCell();
        strScrolling = "<Marquee OnMouseOver='this.stop();' OnMouseOut='this.start();' direction='up'  align='center' scrollamount='1'  width='150px' height='150px'>";
        foreach (DataRow dr in DCNewsDT.Rows)
        { strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../../../newsDetail.aspx?NewsId=" + dr[0].ToString() + "','NewsDetail','width=700,height=400;toolbar=no;');" + "><font  face='tahoma' size='2' color='#ffffff'>" + dr[1].ToString() + "</a>&nbsp;&nbsp;</font><br><br>";

        }
        strScrolling = strScrolling + "</Marquee>";
        cellScrolling.InnerHtml = strScrolling;
        rowScrolling.Cells.Add(cellScrolling);

    }
}
