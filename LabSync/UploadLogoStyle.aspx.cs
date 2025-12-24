using System;
using System.Data;
using System.Web;
using System.IO;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Configuration;

public partial class LabSync_webfolder : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    readonly UploadLogoStyleBAL ObjUploadBAL = new UploadLogoStyleBAL();
    readonly Entity_LogoBO ObjLogoBO = new Entity_LogoBO();
    readonly int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    readonly int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
    readonly UnZipFile objUnZipFile = new UnZipFile();
    readonly int Uploadinmb = 0;
    readonly string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    readonly string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    readonly UserBAL objUserBAL = new UserBAL();
    // private const string ASCENDING = " ASC";
    // private const string DESCENDING = " DESC";
    #endregion

    #region EVENT METHODS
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
                //ScriptManager1.RegisterPostBackControl(BTNUpdate);
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "UploadLogoStyle";
                GridAdWords.DataSourceID = "ObjectDataSource1";
                ViewState["upload_size"] = UploadFileMaxSize.ToString();
                ViewState["upload_filelength"] = upload_filelength.ToString();
                string entityType = Session["entitytype"].ToString();
                if (entityType != "HS")
                {
                    Response.Redirect(logoutUrl);
                }
                else
                {
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("Power User") || userRole.Contains("Super"))
                    {
                        Lblmsg.Text = "";
                        if (!IsPostBack)
                        {

                            ViewState["entitycode"] = "";
                            ViewState["LogoLoc"] = "";
                            FillEntityLogoLocation();
                        }
                    }
                    else
                    {
                        Response.Redirect(logoutUrl);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }

    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        string newlogoloc;
        string css = "";
        string innerban = "";
        string SaveLocation;
        string msg = "";
        string msg1 = "";
        bool isFilesExist = false;
        bool IsValid = false;
        string entitycode = ViewState["entitycode"].ToString().Trim();
        try
        {
            if (FinalValidation())
            {
                string entitytype = ViewState["entitytype"].ToString().Trim();
                string logoloc = ViewState["LogoLoc"].ToString().Trim();
                if (File1.HasFile)
                {
                    newlogoloc = File1.PostedFile.FileName;
                    newlogoloc = objUnZipFile.ReplaceSpecialCharacters(newlogoloc);
                    newlogoloc = CheckBlackList(newlogoloc);

                    if (File.Exists(Server.MapPath("~/images_hcon/") + newlogoloc))
                    {
                        isFilesExist = true;
                        msg = "Entity Image Logo " + newlogoloc + " already Exist.";
                    }
                    else
                    {
                        SaveLocation = Server.MapPath("~/images_hcon/") + newlogoloc;
                        File1.PostedFile.SaveAs(SaveLocation);
                        msg1 = "Entity Logo, ";
                    }
                }
                else
                {
                    newlogoloc = TxtLogoLoc.Text.Trim();
                }

                if (!isFilesExist)
                {
                    if (File2.HasFile)
                    {
                        innerban = File2.PostedFile.FileName;
                        innerban = objUnZipFile.ReplaceSpecialCharacters(innerban);
                        innerban = CheckBlackList(innerban);
                        if (File.Exists(Server.MapPath("~/images/") + innerban))
                        {
                            isFilesExist = true;
                            msg = "Entity InnerBan Image  " + innerban + " already Exist.";
                        }
                        else
                        {
                            SaveLocation = Server.MapPath("~/images/") + innerban;
                            File2.PostedFile.SaveAs(SaveLocation);
                            msg1 += " InnerBan Image, ";
                        }
                    }
                    else
                    {
                        innerban = TxtInnerBan.Text.Trim();
                    }
                }
                if (!isFilesExist)
                {
                    if (File3.HasFile)
                    {
                        css = File3.PostedFile.FileName;
                        css = objUnZipFile.ReplaceSpecialCharacters(css);
                        css = CheckBlackList(css);
                        if (File.Exists(Server.MapPath("~/") + css))
                        {
                            isFilesExist = true;
                            msg = "Entity Style Sheet  '" + css + "' already Exist.";
                        }
                        else
                        {
                            SaveLocation = Server.MapPath("~/") + css;
                            File3.PostedFile.SaveAs(SaveLocation);
                            msg1 += " Style Sheet ";
                        }
                    }
                    else
                    {
                        css = TxtStyleSheet.Text.Trim();
                    }
                }


                if (isFilesExist)
                {
                    Lblmsg.Text = msg;
                }
                else
                {
                    ObjLogoBO.EntityCode = entitycode;
                    ObjLogoBO.EntityType = entitytype;
                    ObjLogoBO.Logo = newlogoloc;
                    ObjLogoBO.StylesSheet = css;
                    ObjLogoBO.Innerban = innerban;
                    Int64 StyleLan = Convert.ToInt64(TxtStyleSheet.Text.Length);
                    Int64 InnerBanLan = Convert.ToInt64(TxtInnerBan.Text.Length);
                    ObjUploadBAL.BTNUpdate(ObjLogoBO, logoloc, StyleLan, InnerBanLan);
                    IsValid = true;
                    Lblmsg.Text = msg1 + " for Entity " + LblEntityname.Text + " has been Uploaded.";
                    ViewState["LogoLoc"] = newlogoloc;
                    ObjUploadBAL.FillEntityLogoLocation();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
        finally
        {
            if (IsValid)
            {
                LblEntityname.Text = "";
                TxtLogoLoc.Text = "";
                TxtInnerBan.Text = "";
                TxtStyleSheet.Text = "";
                string cachkey = "adword_logo";
                if (Cache[cachkey] != null)
                {
                    Cache.Remove(cachkey);
                }
                string cachekey1 = entitycode + "LogoStyle";
                if (Cache[cachekey1] != null)
                {
                    Cache.Remove(cachekey1);
                }
                FillEntityLogoLocation();
            }
        }
    }

    //protected void GridAdWords_Sorting(object sender, GridViewSortEventArgs e)
    //{
    //    try
    //    {
    //        string sortExpression = e.SortExpression;
    //        if (GridViewSortDirection == SortDirection.Ascending)
    //        {
    //            GridViewSortDirection = SortDirection.Descending;
    //            SortGridView(sortExpression, DESCENDING);
    //        }
    //        else
    //        {
    //            GridViewSortDirection = SortDirection.Ascending;
    //            SortGridView(sortExpression, ASCENDING);
    //        }
    //    }
    //    catch (HttpException ex)
    //    {
    //        Lblmsg.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team";
    //    }
    //    catch (Exception ex)
    //    {
    //        Lblmsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team";
    //    }
    //}

    protected void GridAdWords_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //ScriptManager1.RegisterPostBackControl(BTNUpdate);
            //string entitycode = GridAdWords.SelectedDataKey.Value.ToString();
            TB_Logo.Visible = true;
            string entitycode = GridAdWords.SelectedDataKey[0].ToString();
            string entitytype = GridAdWords.SelectedDataKey[1].ToString();
            LblEntityname.Text = GridAdWords.SelectedRow.Cells[0].Text;
            ViewState["entitycode"] = entitycode;
            ViewState["entitytype"] = entitytype;
            ViewState["LogoLoc"] = GridAdWords.SelectedRow.Cells[1].Text.Trim();
            if (ViewState["LogoLoc"].Equals("&nbsp;"))
            {
                ViewState["LogoLoc"] = "";
            }
            TxtLogoLoc.Text = ViewState["LogoLoc"].ToString();
            TxtStyleSheet.Text = GridAdWords.SelectedRow.Cells[2].Text.Trim().Replace("&nbsp;", "");
            TxtInnerBan.Text = GridAdWords.SelectedRow.Cells[3].Text.Trim().Replace("&nbsp;", "");
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }

    //protected void GridAdWords_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{
    //    DataTable dt = null;
    //    try
    //    {
    //        string cachkey = "adword_logo";
    //        if (Cache[cachkey] == null)
    //        {
    //            ObjUploadBAL.FillEntityLogoLocation();
    //        }
    //        dt = (DataTable)Cache[cachkey];
    //        GridAdWords.DataSource = dt;
    //        GridAdWords.PageIndex = e.NewPageIndex;
    //        //GridAdWords.DataBind();
    //    }
    //    catch (HttpException ex)
    //    {
    //        Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
    //    }
    //    catch (Exception ex)
    //    {
    //        Lblmsg.Text = ex.ToString() + "There seems to be an Exception. ";
    //    }
    //    finally
    //    {
    //        if (dt != null)
    //        {
    //            dt.Dispose();
    //        }
    //    }
    //}
    #endregion

    #region PRIVATE METHODS
    private bool FinalValidation()
    {
        if (LblEntityname.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Select One Entity.";
            return false;
        }
        else
        {
            bool isonefile = false;
            //bool flag = false;
            string extension;
            //string[] ext = new string[] { ".jpg", ".gif", ".png" };
            //if (File1.HasFile)
            //{
            //    isonefile = true;
            //extension = System.IO.Path.GetExtension(File1.PostedFile.FileName).ToLower();
            //    for (int i = 0; i < ext.Length; i++)
            //    {
            //        if (extension == ext[i])
            //        {
            //            flag = true;
            //            break;
            //        }
            //    }

            //}
            //if (File2.HasFile)
            //{
            //    isonefile = true;
            //    extension = System.IO.Path.GetExtension(File2.PostedFile.FileName).ToLower();
            //    for (int i = 0; i < ext.Length; i++)
            //    {
            //        if (extension == ext[i])
            //        {
            //            flag = true;
            //            break;
            //        }
            //    }
            //}
            //if (!flag)
            //{
            //    Lblmsg.Text = "Only png, jpg and gif File Format is Allowed for Logo and InnerBan Image.";
            //}
            if (File1.HasFile)
            {
                isonefile = true;
                if (File1.PostedFile.FileName.Length > upload_filelength)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + File1.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... ');", true);
                    return false;
                }
                if ((File1.PostedFile.ContentLength > 0) && (File1.PostedFile.ContentLength < UploadFileMaxSize))
                {
                    //string fileExt = System.IO.Path.GetExtension(File1.PostedFile.FileName);
                    if (objUnZipFile.CheckFileExtension(File1) == false)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpeg, jpg and gif File Format is Allowed.');", true);
                        return false;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File1 cannot be uploaded...Size should be less than " + Uploadinmb + " MB.');", true);
                    return false;
                }
            }
            if (File2.HasFile)
            {
                isonefile = true;
                if (File2.PostedFile.FileName.Length > upload_filelength)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + File2.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... ');", true);
                    return false;
                }
                if ((File2.PostedFile.ContentLength > 0) && (File2.PostedFile.ContentLength < UploadFileMaxSize))
                {
                    //string fileExt = System.IO.Path.GetExtension(File2.PostedFile.FileName);
                    if (objUnZipFile.CheckFileExtension(File2) == false)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpeg, jpg and gif File Format is Allowed.');", true);
                        return false;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File2 cannot be uploaded...Size should be less than " + Uploadinmb + " MB.');", true);
                    return false;
                }
            }

            if (File3.HasFile)
            {
                isonefile = true;
                extension = System.IO.Path.GetExtension(File3.PostedFile.FileName).ToLower();
                if (extension == ".css")
                {
                    
                }
                else
                {
                    Lblmsg.Text = "Only css File Format is Allowed for Entity Style Sheet.";
                }

                if (File3.PostedFile.FileName.Length > upload_filelength)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + File3.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... ');", true);
                    return false;
                }
                if ((File3.PostedFile.ContentLength > 0) && (File3.PostedFile.ContentLength < UploadFileMaxSize))
                {                     
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File3 cannot be uploaded...Size should be less than " + Uploadinmb + " MB.');", true);
                    return false;
                }
            }

            if (!isonefile)
            {
                Lblmsg.Text = "Please Select atleast One File.";
                return false;
            }
            return true;
        }
    }

    private void FillEntityLogoLocation()
    {
        DataTable Dt = new DataTable();
        try
        {
              string cachkey = "adword_logo";
              if (HttpRuntime.Cache[cachkey] == null)
              {
                 ObjUploadBAL.FillEntityLogoLocation();
              }
              Dt = (DataTable)HttpRuntime.Cache[cachkey];

           // GridAdWords.DataSource = Dt;
            //GridAdWords.DataBind();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
        finally
        {
            if (Dt != null)
            {
                Dt.Dispose();
            }
        }
    }

    private string CheckBlackList(string inputstr)
    {
        string[] specialchar = new string[] { "'", "*", "&", "," };
        string logoloc = inputstr;
        for (int i = 0; i < specialchar.Length; i++)
        {
            if (logoloc.Contains(specialchar[i]))
            {
                logoloc = logoloc.Replace(specialchar[i], "");
            }
        }
        return logoloc;
    }

    //private SortDirection GridViewSortDirection
    //{
    //    get
    //    {
    //        if (ViewState["sortDirection"] == null)
    //            ViewState["sortDirection"] = SortDirection.Ascending;
    //        return (SortDirection)ViewState["sortDirection"];
    //    }
    //    set { ViewState["sortDirection"] = value; }
    //}

    //private void SortGridView(string sortExpression, string direction)
    //{
    //    DataTable dt = null; ;
    //    DataView dv = null; ;
    //    try
    //    {
    //        string cachkey = "adword_logo";
    //        if (Cache[cachkey] == null)
    //        {
    //            FillEntityLogoLocation();
    //        }
    //        dt = (DataTable)Cache[cachkey];
    //        dv = new DataView(dt);
    //        dv.Sort = sortExpression + direction;
    //        GridAdWords.DataSource = dv;
    //        GridAdWords.DataBind();
    //    }
    //    finally
    //    {
    //        if (dt != null)
    //        {
    //            dt.Dispose();
    //        }
    //        if (dv != null)
    //        {
    //            dv.Dispose();
    //        }
    //    }
    //}
    #endregion








}
