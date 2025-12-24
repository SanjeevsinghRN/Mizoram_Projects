using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Configuration;
public partial class HISPrintHeaderManage : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    NewEntityBAL ObjEntityBAL = new NewEntityBAL();
    HISPrintHeaderManageBAL ObjHeaderBAL = new HISPrintHeaderManageBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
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
                LblMsg.Text = "";

                if (!IsPostBack)
                {
                    string userRole = Session["userRole"].ToString();
                    if (!(userRole.Contains("Power") || userRole.Contains("Super")))
                    {
                        BtnSave.Visible = false;
                        BtnClear.Visible = false;
                    }
                    FillEntityCode();
                    FillHeaderGrid();
                }
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }

    protected void BtnSave_OnClick(object sender, EventArgs e)
    {
        bool emailSend = false;
        string entityCode = "";
        string userid = Convert.ToString(Session["userid"]);
        string entityname = "";
        try
        {
            if (DdlEntity.SelectedIndex > 0)
            {
                entityCode = DdlEntity.SelectedValue.Trim();
                entityname = DdlEntity.SelectedItem.Text.Trim();
                string btnText = BtnSave.Text;

                if (btnText.Equals("Save"))
                {
                    int rowCnt = GVPrintHeader.Rows.Count;
                    for (int i = 0; i < rowCnt; i++)
                    {
                        if (GVPrintHeader.Rows[i].Cells[1].Text.Trim().Equals(entityCode))
                        {
                            LblMsg.Text = "Header/Footer Already Exist for the Entity: " + DdlEntity.SelectedItem.Text;
                            return;
                        }
                    }
                }

                //Header/Footer Image Upload

                string imageLoc = Server.MapPath("~/images_hcon\\");

                string headerImg = entityCode + "_hComm_Header";
                string footerImg = entityCode + "_hComm_Footer";
                string extn = "";
                bool flag1 = true;
                bool flag2 = true;
                string currentHeader = "";
                string currentFooter = "";

                if (btnText.Equals("Update"))
                {
                    currentHeader = GVPrintHeader.SelectedRow.Cells[2].Text.Trim();
                    currentFooter = GVPrintHeader.SelectedRow.Cells[3].Text.Trim();
                }

                if (FileHeader.HasFile)
                {
                    extn = System.IO.Path.GetExtension(FileHeader.PostedFile.FileName);
                    extn = extn.ToLower();

                    if (extn.Equals(".jpg") || extn.Equals(".gif") || extn.Equals(".png"))
                    {
                        if (FileHeader.PostedFile.ContentLength > 0 && FileHeader.PostedFile.ContentLength <= 204800)
                        {
                            headerImg = headerImg + extn;
                            if (currentHeader.Length < 4)
                            {
                                if (File.Exists(imageLoc + headerImg))
                                {
                                    for (int i = 1; i < 11; i++)
                                    {
                                        headerImg = headerImg.Replace(extn, "") + "_" + Convert.ToString(i) + extn;
                                        if (!File.Exists(imageLoc + headerImg))
                                        {
                                            break;
                                        }
                                        else
                                        {
                                            headerImg = headerImg.Replace("_" + Convert.ToString(i), "");
                                        }
                                    }
                                }
                            }

                            try
                            {
                                FileHeader.PostedFile.SaveAs(imageLoc + headerImg);
                                flag1 = false;
                            }
                            catch (Exception ex)
                            {
                                LblMsg.Text = ex.ToString() + "The Header Image is currently used by Customers ... You cannot Update it Now.";
                                return;
                            }
                        }
                        else
                        {
                            LblMsg.Text = "Header Image Size Should not be Greater than 100 KB.";
                            return;
                        }
                    }
                    else
                    {
                        LblMsg.Text = "Only JPG,GIF and PNG File Format Supported.";
                        return;
                    }
                }

                if (!flag1)
                {
                    if (FileFooter.HasFile)
                    {
                        extn = System.IO.Path.GetExtension(FileFooter.PostedFile.FileName);
                        extn = extn.ToLower();

                        if (extn.Equals(".jpg") || extn.Equals(".gif") || extn.Equals(".png"))
                        {
                            if (FileFooter.PostedFile.ContentLength > 0 && FileFooter.PostedFile.ContentLength <= 204800)
                            {
                                footerImg = footerImg + extn;
                                if (currentFooter.Length < 4)
                                {
                                    if (File.Exists(imageLoc + footerImg))
                                    {
                                        for (int i = 1; i < 11; i++)
                                        {
                                            footerImg = footerImg.Replace(extn, "") + "_" + Convert.ToString(i) + extn;
                                            if (!File.Exists(imageLoc + footerImg))
                                            {
                                                break;
                                            }
                                            else
                                            {
                                                footerImg = footerImg.Replace("_" + Convert.ToString(i), "");
                                            }
                                        }
                                    }
                                }

                                try
                                {
                                    FileFooter.PostedFile.SaveAs(imageLoc + footerImg);
                                    flag2 = false;
                                }
                                catch (Exception ex)
                                {
                                    LblMsg.Text = ex.ToString() + "The Footer Image is currently used by Customers ... You cannot Update it Now.";
                                    return;
                                }
                            }
                            else
                            {
                                LblMsg.Text = "Footer Image Size Should not be Greater than 100 KB.";
                                return;
                            }
                        }
                        else
                        {
                            LblMsg.Text = "Only JPG,GIF and PNG File Format Supported.";
                            return;
                        }
                    }

                    if (currentFooter.Length > 3 && flag2)
                    {
                        if (File.Exists(imageLoc + currentFooter))
                        {
                            File.Delete(imageLoc + currentFooter);
                        }
                    }
                }

                if (flag1)
                {
                    LblMsg.Text = "Please Enter a Valid Header Image.";
                }
                else
                {
                    if (flag1)
                    {
                        headerImg = "";
                    }
                    if (flag2)
                    {
                        footerImg = "";
                    }

                    ObjHeaderBAL.SaveUpdateHFImages(btnText, headerImg, footerImg, entityCode, userid);
                    LblMsg.Text = "Header/Footer Image has been " + BtnSave.Text + "d  For " + entityname +".";
                    emailSend = true;
                }
            }
            else
            {
                LblMsg.Text = "Please Select Entity.";
            }

            if (emailSend)
            {
                DdlEntity.Enabled = true;
                DdlEntity.ClearSelection();
                BtnSave.Text = "Save";
                FillHeaderGrid();
                string cacheKey = entityCode + "_PrintHeaderImage";
                Cache.Remove(cacheKey);

            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }

    protected void GVPrintHeader_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string entityCode = GVPrintHeader.SelectedRow.Cells[1].Text.Trim();
            if (DdlEntity.Items.FindByValue(entityCode) != null)
            {
                DdlEntity.ClearSelection();
                DdlEntity.Items.FindByValue(entityCode).Selected = true;
            }
            DdlEntity.Enabled = false;
            BtnSave.Text = "Update";
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }

    protected void BtnClear_OnClick(object sender, EventArgs e)
    {
        try
        {
            BtnSave.Text = "Save";
            DdlEntity.Enabled = true;
            DdlEntity.ClearSelection();
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillEntityCode()
    {
        DataTable entityDt = new DataTable();
        DataTable hospDt = null;
        DataTable dcDt = null;
        DataTable pharmaDt = null;
        DataTable bldbnkDt = null;
        DataTable tpaDt = null;
        DataTable inscompDt = null;
        DataTable corpoDt = null;
        try
        {
            if (Application["AllHospitals"] == null)
            {
                Application["AllHospitals"] = ObjEntityBAL.GetALLHospitals();
            }
            hospDt = (DataTable)Application["AllHospitals"];

            if (Application["AllDCLabs"] == null)
            {
                Application["AllDCLabs"] = ObjEntityBAL.GetALLDCLabs();
            }
            dcDt = (DataTable)Application["AllDCLabs"];

            if (Application["AllPharmacy"] == null)
            {
                Application["AllPharmacy"] = ObjEntityBAL.GetALLPharmacy();
            }
            pharmaDt = (DataTable)Application["AllPharmacy"];

            if (Application["ALLBloodBank"] == null)
            {
                Application["ALLBloodBank"] = ObjEntityBAL.GetALLBloodBank();
            }
            bldbnkDt = (DataTable)Application["ALLBloodBank"];

            if (Application["ALLTPA"] == null)
            {
                Application["ALLTPA"] = ObjEntityBAL.GetALLTPA();
            }
            tpaDt = (DataTable)Application["ALLTPA"];

            if (Application["ALLInsuranceCompany"] == null)
            {
                Application["ALLInsuranceCompany"] = ObjEntityBAL.GetALLInsuranceCompany();
            }
            inscompDt = (DataTable)Application["ALLInsuranceCompany"];

            if (Application["ALLCorporate"] == null)
            {
                Application["ALLCorporate"] = ObjEntityBAL.GetALLCorporate();
            }
            corpoDt = (DataTable)Application["ALLCorporate"];
            entityDt.Merge(hospDt);
            entityDt.Merge(dcDt);
            entityDt.Merge(pharmaDt);
            entityDt.Merge(bldbnkDt);
            entityDt.Merge(tpaDt);
            entityDt.Merge(inscompDt);
            entityDt.Merge(corpoDt);

            if (entityDt != null)
            {
                DdlEntity.DataSource = entityDt;
                DdlEntity.DataTextField = Convert.ToString(entityDt.Columns["ENTITYNAME"]);
                DdlEntity.DataValueField = Convert.ToString(entityDt.Columns["ENTITYCODE"]);
                DdlEntity.DataBind();
            }
            DdlEntity.Items.Insert(0, "Select Entity");
        }
        finally
        {
            if (entityDt != null)
            {
                entityDt.Dispose();
            }
            if (hospDt != null)
            {
                hospDt.Dispose();
            }
            if (dcDt != null)
            {
                dcDt.Dispose();
            }
            if (pharmaDt != null)
            {
                pharmaDt.Dispose();
            }
            if (tpaDt != null)
            {
                tpaDt.Dispose();
            }
            if (bldbnkDt != null)
            {
                bldbnkDt.Dispose();
            }
            if (inscompDt != null)
            {
                inscompDt.Dispose();
            }
            if (corpoDt != null)
            {
                corpoDt.Dispose();
            }
        }
    }

    private void FillHeaderGrid()
    {
        DataTable dt = new DataTable();
        try
        {
            dt = ObjHeaderBAL.FillHeaderGrid();
            GVPrintHeader.DataSource = dt;
            GVPrintHeader.DataBind();

            if (dt.Rows.Count < 1)
            {
                LblMsg.Text = "There Is No Item To Show.";
            }
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }
    #endregion

}
