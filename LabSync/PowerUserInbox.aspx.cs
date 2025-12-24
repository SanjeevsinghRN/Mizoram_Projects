using System;
using System.Data;
using System.Web;
using System.IO;

public partial class LabSync_Default : System.Web.UI.Page
{  
    #region PRIVATE FIELDS
    string defaultlogo = "../images/logo.png";
    int w0 = 125;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Server.Transfer("LoginSync.aspx");
            }
            else
            {
                 string entitytype = Session["entitytype"].ToString();
                if (!IsPostBack)
                {
                    LblUserName.Text = Session["userid"].ToString();
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("Power User") || userRole.Contains("Super") || userRole.Contains("Master Viewer"))
                    {
                        if (userRole.Contains("LabSync"))
                        {
                            defaultlogo = "../images_hcon/labsyncblue5.png";
                        }
                        else if (userRole.Contains("HS") || userRole.Contains("Super") )
                        {
                            // hComm Masters Related Tabs made Invisible
                        
                            //a_newgroup.Visible = true;
                            //a_groupaff.Visible = true;
                            //a_userzone.Visible = true;
                            //a_special.Visible = true;
                            //a_prepaid.Visible = true;
                            //a_newtest.Visible = true;
                            // a_bed.Visible = true;
                            //a_DocID.Visible = true;
                            //a_inventory.Visible = true;
                            //a_printheader.Visible = true;
                            //a_HospDcAff.Visible = true;
                            //a_mdupdate.Visible = true;
                            //a_pharmacy.Visible = true;
                            //a_IntegratedAppt.Visible = true;
                            //a_ScheduleDur.Visible = true;
                            //a_EMRHeader.Visible = true;

                            //a_AType.Visible = true;

                            //hComm Power Master Tab made visible
                            a_hcomm.Visible = true;
                            a_auto_misemail.Visible = true;
                            //a_misaudittrail.Visible = true;
                            a_entitylogo.Visible = true;
                            a_ftpconfig.Visible = true;
                            a_mistrail.Visible = true;
                            a_roleapp.Visible = true;
                            a_payerexcel.Visible = true;
                            a_payerzone.Visible = true;
                            a_incometax.Visible = true;
                            a_tax.Visible = true;
                            a_health.Visible = true;
                            a_validator.Visible = true;
                            a_district.Visible = true;
                            a_borad.Visible = true;
                            
                            a_package.Visible = true;
                            a_powerAff.Visible = true;
                            a_branch.Visible = true;
                            a_pkgRate.Visible = true;

                            a_logoupload.Visible = true;
                            a_webfolder.Visible = true;
                            a_bank.Visible = true;
                           
                            a_FMapper.Visible = true;
                            a_saletax.Visible = true;
                            

                            a_vengine.Visible = true;
                            a_vrules.Visible = true;
                            a_polsection.Visible = true;
                            a_pkgrule.Visible = true;
                            
                            a_pkgAFF.Visible = true;
                            a_score.Visible = true;
                            a_tds.Visible = true;
                            
                            a_claimshead.Visible = true;
                            a_footer.Visible = true;
                            a_ped.Visible = true;

                            a_claimsadjudication.Visible = true;
                            

                            a_webform.Visible = true;
                            a_controlid.Visible = true;
                            a_authorization.Visible = true;
                            a_event.Visible = true;
                            a_corp_keyword.Visible = true;
                            a_payerfax.Visible = true;
                            a_policyexcel.Visible = true;
                            a_agentworkflow.Visible = true;
                            a_email_sms_config.Visible = true;
                            a_label_text_master.Visible = true;
                            a_referral_type.Visible = true;
                            a_packageCategory.Visible = true;
                            a_PackgSpeality.Visible = true;
                            ClaimBillCustomization.Visible = true;
							//a_QueryType.Visible = true;
                            a1MasterType.Visible = true;
                            //a_autoWithhold.Visible = true;
                            a_master_type_data.Visible = true;
                            a_mastertype_aff.Visible = true;
                            a_master_aff_data.Visible = true;
                            a_expenditure.Visible = true;
                        }
                        else
                        {
                            a_eqmis.Visible = false;
                            if (userRole.Contains("Hospital") || userRole.Equals("Master Viewer"))
                            {
                                a_district.Visible = true;
                                a_borad.Visible = true;
                                a_package.Visible = true;
                                a_pkgRate.Visible = false;
                                a_mis.Visible = false;
                                a_tds.Visible = true;
                                a_vrules.Visible = true;
                                a_Zone.Visible = true;
                                a_footer.Visible = true;
                                a_bulkCancel.Visible = true;
                                a_pkgInfo.Visible = true;
                                //a_NewPkg.Visible = true;
                                //a_bulkimport.Visible = true;
                                a1_UserAttendence.Visible = true;
                                a_SMSMIS.Visible = true; //added by Nithya on 17/7/2014 - show smsmis tab
                            }
                        }
                        if (entitytype.Equals("H"))
                        {
                            a_pkgInfo.Visible = false;
                        }

                        //While Migration: Start
                        a_entitylogo.Visible = false;
                        
                       //a_mistrail.Visible = false;
                      //  a_payerexcel.Visible = false;
                        a_payerzone.Visible = false;
                       // a_health.Visible = false;
                        a_claimsadjudication.Visible = false;
                        //a_mou.Visible = false;
                        a_Zone.Visible = false;
                       // a_pkgRate.Visible = false;
                        a_webfolder.Visible = false;
                        a_FMapper.Visible = false;
                        
                        a_polsection.Visible = false;
                        a_score.Visible = false;
                        a_bulkCancel.Visible = false;
                        //a_webform.Visible = false;
                        a_corp_keyword.Visible = false;
                        a_payerfax.Visible = false;
                        a_agentworkflow.Visible = false;
                        //a_mis.Visible = false;
                        a_eqmis.Visible = false;
                       // a_profile.Visible = false;
                        a_borad.Visible = false;
                        //a_branch.Visible = false;
                        //While Migration: End
                        if (userRole.Contains("Power User"))
                        {
                            if (userRole.Contains("Viewer"))
                            {
                                a_mou.Visible = false;
                                a_package.Visible = false;
                                a_pkgRate.Visible = false;
                                a_vengine.Visible = false;
                                a_footer.Visible = false;
                                a_vrules.Visible = false;
								a_SMSMIS.Visible = true;
                            }
                        }
                        if (userRole.Equals("Master Viewer"))
                        {
                            a_mou.Visible = false;
                            a_package.Visible = false;
                            a_pkgRate.Visible = false;
                            a_vengine.Visible = false;
                            a_footer.Visible = false;
                            a_vrules.Visible = false;
                            a_SMSMIS.Visible = true;
                        }

                        string entitycode = Session["entitycode"].ToString();
                        if (entitytype != "HS")
                        {
                            if (Session["logo"] == null)
                            {
                                new UploadLogoStyleBAL().GetEntityLogoAndStyle(entitycode); 
                            }
                            if (Session["logo"].ToString().Length > 3)
                            {
                                string imageloc = Server.MapPath("~/images_hcon") + "/" + Session["logo"].ToString();
                                if (File.Exists(imageloc))
                                {
                                    hconlogo.Src = "../images_hcon/" + Session["logo"].ToString();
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

                                    hconlogo.Width = Convert.ToInt32(w1);
                                    hconlogo.Height = Convert.ToInt32(h1);
                                }
                                else
                                {
                                    hconlogo.Src = defaultlogo;
                                }

                            }
                            else
                            {
                                hconlogo.Src = defaultlogo;
                            }

                        }
                        else
                        {
                            hconlogo.Src = defaultlogo;
                        }
                    }
                    else
                    {
                        Server.Transfer("LoginSync.aspx");
                    }
                }
            }
            a_policyexcel.Visible = false;
        }
        catch (HttpException ex)
        {
            LblUserName.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblUserName.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }
    #endregion
    
}