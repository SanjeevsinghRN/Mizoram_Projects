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
using System.Data.OleDb;
using System.IO;

public partial class LabSync_webfolderEntity : System.Web.UI.Page
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
        }
        else
        {
            Lblmsg.Text = "";
            if (!IsPostBack)
            {
                string userRole = Session["userrole"].ToString().Trim();
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {
                    TxtWebfolder.Attributes.Add("OnKeyPress", "JavaScript:return numcharvalidate(event);");
                    //TxtWebfolder.Attributes.Add("onpaste", "JavaScript:return false;");
                    DdlPlatform.Items.AddRange(GetHomePage());
                    FillEntityWebfolder();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                }


            }
        }

    }

    private void FillEntityWebfolder()
    {

        int count = 0;
        DataTable globalDataTable = new DataTable();
        string aff_query = " SELECT a.entityname,a.entitycode,b.WEBFOLDER,b.HOMEPAGE FROM HSENTITY_VIEW a LEFT OUTER JOIN ENTITY_WEBFOLDER b ON a.ENTITYCODE=b.ENTITYCODE order by LOWER(a.entityname) asc";
        OleDbDataAdapter adpt = new OleDbDataAdapter(aff_query, conn);
        adpt.Fill(globalDataTable);
        GridAdWords.DataSource = globalDataTable;
        GridAdWords.DataBind();
        string cachkey = "Entity_webfolder" + Session.SessionID;
        Cache.Insert(cachkey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));

    }

    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        string str = TxtWebfolder.Text.Trim();
        char[] ch = str.ToCharArray();
        int ascival = 0;
        bool flag = true;
        for (int i = 0; i < ch.Length; i++)
        {
            ascival = Convert.ToInt32(ch[i]);
            if ((ascival >= 48 && ascival <= 57) || (ascival >= 65 && ascival <= 90) || (ascival >= 97 && ascival <= 122))
            {                
            }
            else
            {
                flag = false;
                break;
            }
        }
        if (flag)
        {
            if (finalValidation())
            {
                CreateWebFolderandUpdateDb();
            }
        }
        else
        {
            Lblmsg.Text = "Webfolder name should not contains Special Characters !!";
        }
    }

    protected void BTNUpdateYes_Click(object sender, EventArgs e)
    {
        CreateWebFolderandUpdateDb();
    }
    
    private void CreateWebFolderandUpdateDb()
    {
        string entitycode = ViewState["entitycode"].ToString().Trim();
        string oldwebfolder = ViewState["webfolder"].ToString().Trim();
        string webfolder = TxtWebfolder.Text.Trim();

        string homepage = DdlPlatform.SelectedItem.Text;
        string title = "";
        string linkhref = "";
        string linktext = "";
        switch (homepage)
        {
            case "LoginhCon.aspx":
                title = "Online Appointment Management Platform:";
                linkhref = "../hConnect/LoginhCon.aspx?UIentitycode=" + entitycode;
                linktext = "Online Appointment Scheduling Platform";
                break;

            case "hConSearch_Group.aspx":
                title = "Online Appointment Management Platform:";
                linkhref = "../hConnect/hConSearch_Group.aspx?UIentitycode=" + entitycode;
                linktext = "Online Appointment Scheduling Platform";
                break;

            case "LoginPPN.aspx":
                title = "Online Payer-Provider Healthcare Data Exchange Platform:";
                linkhref = "../hConnect/LoginPPN.aspx?UIentitycode=" + entitycode;
                linktext = "Online Payer-Provider Healthcare Data Exchange Platform";
                break;
            case "Loginhcomm.aspx":
                title = "Welcome to Hospital Management Platform:";
                linkhref = "../hConnect/Loginhcomm.aspx?UIentitycode=" + entitycode;
                linktext = "Welcome to Hospital Management Platform";
                break;
            case "LoginPP.aspx":
                title = "Online Pre-Policy/Pre-Employment Health CheckUp Data Exchange Platform:";
                linkhref = "../hConnect/LoginPP.aspx?UIentitycode=" + entitycode;
                linktext = "Online Pre-Policy/Pre-Employment Health CheckUp Data Exchange Platform";
                break;
            case "Loginhr.aspx":
                title = "Online HR Management Platform:";
                linkhref = "../hr/Loginhr.aspx?UIentitycode=" + entitycode;
                linktext = "Online HR Management Platform";
                break;
            case "LoginSync.aspx":
                title = "Online Lab-Vendor Data Exchange Platform:";
                linkhref = "../LabSync/LoginSync.aspx?UIentitycode=" + entitycode;
                linktext = "Online Lab-Vendor Data Exchange Platform";
                break;

        }

        bool isDirectory = false;
        try
        {
            string template = "<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\n" +
                    "<html xmlns=\"http://www.w3.org/1999/xhtml\" >\n" +
                    "<head>\n" +
                       "<title>" + title + " remedinet.com </title>\n" +
                    "</head>\n" +
                    "<frameset cols=\"100%\">\n" +
                     " <frame src =\"" + linkhref + "\" />\n" +
                    "</frameset>\n" +
                    "<body>\n" +
                    "<div>\n" +
                     "<a href=\"" + linkhref + "\" target=\"_top\">" + linktext + "</a>\n" +
                     "</div>\n" +
                    "</body>\n" +
                    "</html>";

            if (!Directory.Exists(Server.MapPath("~/" + webfolder)))
            {
                Directory.CreateDirectory(Server.MapPath("~/" + webfolder));
            }



            string indexfile = Server.MapPath("~/" + webfolder + "/index.htm");
            if (File.Exists(indexfile))
            {
                File.Delete(indexfile);
            }
            FileStream outputfile = new FileStream(indexfile, FileMode.OpenOrCreate, FileAccess.Write);
            StreamWriter writer = new StreamWriter(outputfile);
            writer.BaseStream.Seek(0, SeekOrigin.End);
            writer.Write(template);
            writer.Close();
            isDirectory = true;
            outputfile = null;
            writer = null;
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "Directory/Index File Creation Failed !!";
        }


        if (isDirectory)
        {
            string sql = "";
            string msg = "";
            if (oldwebfolder.Length > 2)
            {
                sql = "UPDATE ENTITY_WEBFOLDER SET WEBFOLDER=?,HOMEPAGE=? WHERE ENTITYCODE=?";
                msg = "Home Page for Entity " + LblEntityname.Text + " has been Updated. New Home Page : " + homepage + " !!";
            }
            else
            {
                sql = "INSERT INTO ENTITY_WEBFOLDER(WEBFOLDER,HOMEPAGE,ENTITYCODE) VALUES(?,?,?)";
                msg = "Webfolder '" + webfolder + "' has been Created for Entity " + LblEntityname.Text + ". Home Page : " + homepage + " !!";
            }
            OleDbCommand Cmd = null;
            try
            {
                conn.Open();
                Cmd = new OleDbCommand(sql, conn);
                Cmd.Parameters.AddWithValue("@vWEBFOLDER", webfolder);
                Cmd.Parameters.AddWithValue("@vHOMEPAGE", homepage);
                Cmd.Parameters.AddWithValue("@ENTITYCODE_VAR", entitycode);
                Cmd.ExecuteNonQuery();
                conn.Close();
                FillEntityWebfolder();
                Lblmsg.Text = msg;
                ViewState["webfolder"] = webfolder;

                TxtWebfolder.Text = "";
                DdlPlatform.ClearSelection();
                TB_WebFolder.Visible = false;
            }
            catch (Exception ex)
            {
                Lblmsg.Text = "Webfolder has been Created...DB Updation Failed due to some Exception !!";
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
        }
    }
    
    private bool finalValidation()
    {
        if (LblEntityname.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Select One Entity !!";
            return false;
        }
        else if (TxtWebfolder.Text.Trim().Length < 4)
        {
            Lblmsg.Text = "Please Enter Entity Web folder !!";
            return false;
        }
        else if (DdlPlatform.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Entity Platform Home-page !!";
            return false;
        }
        else
        {
            string webfolder = TxtWebfolder.Text.Trim();
            string oldwebfolder = ViewState["webfolder"].ToString().Trim();
            bool isfolderexist = false;
            if (Directory.Exists(Server.MapPath("~/" + webfolder)))
            {
                isfolderexist = true;
            }            
            if (oldwebfolder.Length > 2)  //Updation
            {
                if (isfolderexist)
                {

                  //  Lblmsg.Text = "Webfolder '" + webfolder + "' already Exist";
                    LblCusName.Text = "Webfolder '" + webfolder + "' already Exist.Do You want to Update the Home Page ?";
                    ModalPopupExtender2.Show();
                    return false;

                }
                else
                {
                    return true;
                }                
            }
            else   //insert
            {
                if (isfolderexist)
                {
                    Lblmsg.Text = "Webfolder '" + webfolder + "' already Exist !!";
                    return false;
                }
                else
                {
                    return true;
                }
            }            
        }          
        
    }

    public ListItem[] GetHomePage()
    {
        ListItem[] HomePage = new ListItem[8];
        HomePage[0] = new ListItem("Select Home Page", "0");
        HomePage[1] = new ListItem("LoginhCon.aspx", "1");
        HomePage[2] = new ListItem("LoginPPN.aspx", "2");
        HomePage[3] = new ListItem("Loginhcomm.aspx", "3");
        HomePage[4] = new ListItem("LoginPP.aspx", "4");
        HomePage[5] = new ListItem("LoginSync.aspx", "5");
        HomePage[6] = new ListItem("Loginhr.aspx", "6");
        HomePage[7] = new ListItem("hConSearch_Group.aspx", "7"); 
        return HomePage;
    }
    protected void GridAdWords_SelectedIndexChanged(object sender, EventArgs e)
    {
        TB_WebFolder.Visible = true;
        string entitycode = GridAdWords.SelectedDataKey[0].ToString();        
        LblEntityname.Text = GridAdWords.SelectedRow.Cells[0].Text;
        ViewState["entitycode"] = entitycode;
        ViewState["webfolder"] = GridAdWords.SelectedRow.Cells[1].Text.Trim();
        if (ViewState["webfolder"].Equals("&nbsp;"))
        {
            ViewState["webfolder"] = "";
        }
        TxtWebfolder.Text = ViewState["webfolder"].ToString();
        string homepage = GridAdWords.SelectedRow.Cells[2].Text.Trim().Replace("&nbsp;", "");
        if (DdlPlatform.Items.FindByText(homepage) != null)
        {
            DdlPlatform.ClearSelection();
            DdlPlatform.Items.FindByText(homepage).Selected = true;
        }
    }

    protected void GridAdWords_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        string cachkey = "Entity_webfolder" + Session.SessionID;
        if (Cache[cachkey] == null)
        {
            FillEntityWebfolder();
        }
        DataTable dt = (DataTable)Cache[cachkey];
        GridAdWords.DataSource = dt;
        GridAdWords.PageIndex = e.NewPageIndex;
        GridAdWords.DataBind();

    }
}
