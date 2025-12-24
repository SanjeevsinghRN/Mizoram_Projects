 
<%@ Application Language="C#" %>
 
<script runat="server">



    void Application_Start(object sender, EventArgs e)
    {
        Application["AllUrlPath"] = new UserBAL().getAllUrlPath();
        Application["CaseYear"]   = new MasterTypeBAL().GetMasterTypeDataSet("POLYN","T_18193");
        Application["AllDownloadPath"] = new DownloadBAL().getAllDownloadPath();
        Application["EntityNames"] = new ManageAffBAL().GetEntityNames();
        Application["AllHospitals"] = new NewEntityBAL().GetALLHospitals();
        Application["AllTPA"] = new NewEntityBAL().GetALLTPA();
        Application["AllInsuranceCompany"] = new NewEntityBAL().GetALLInsuranceCompany();
        Application["AllDCLabs"] = new NewEntityBAL().GetALLDCLabs();
        Application["AllCorporate"] = new NewEntityBAL().GetALLCorporate();
        //Application["RoleActive"] = Helper.GetRoleActivie();        
        Application["AllBank"] = new BanksBAL().GetALLBank();
        Application["InsCompName"] = new NewEntityBAL().GetINSCompName();
        Application["AllPharmacy"] = new NewEntityBAL().GetALLPharmacy();
        Application["AllBloodbank"] = new NewEntityBAL().GetALLBloodBank();
        //Application["PrepolicyStatus"] = Helper.GetPrepolicyStatus();
        //Application["PaymentStatus"] = Helper.GetPaymentStatus();
        //Application["EntityTypeInfo"] = Helper.GetEntityTypeInfo();
        //Application["NewsHospital"] = Helper.GetNewsForHospital();
        Application["NewsTPA"] = new PreAuthBAL().GetNewsForTPA();
        // Application["NewsINS"] = Helper.GetNewsForINS();
        // Application["NewsDC"] = Helper.GetNewsForDC();
        // Application["NewsCORP"] = Helper.GetNewsForCORP();
        // Application["HospStatus"] = Helper.GetHospitalStatusForPreAuth();
        //Application["TPAStatus"] = Helper.GetTPAStatusForPreAuth();
        //Application["PPNAllStatus"] = Helper.GetPPNStatusForPreAuth();
        Application["TPAZONE"] = new ZoneBAL().GetTPAZone();
        //Application["COUNTRYNAME"] = new HelperBAL().GetCountryName();
        //Application["SECURITYQSTN"] = new HelperBAL().GetSecurityQuestion();




        // HCOMM
        //System.Data.DataSet ds = Helper.hcomm_patinfo();

        //Application["meddept"] = ds.Tables[0];

        //  Application["icd"] = ds.Tables[1];       
        //Application["tpa"] = ds.Tables[2];
        //Application["insurance"] = ds.Tables[3];
        //  Application["cpt"] = ds.Tables[4];


        ////app obj for blood group
        ListItem[] li = new ListItem[8];
        li[0] = new ListItem("A +ve");
        li[1] = new ListItem("A -ve");
        li[2] = new ListItem("B +ve");
        li[3] = new ListItem("B -ve");
        li[4] = new ListItem("AB +ve");
        li[5] = new ListItem("AB -ve");
        li[6] = new ListItem("O +ve");
        li[7] = new ListItem("O -ve");
        Application["bggroup"] = li;
        //app obj for blood group
        ListItem[] IDC = new ListItem[6];
        IDC[0] = new ListItem("PAN CARD");
        IDC[1] = new ListItem("PASSPORT");
        IDC[2] = new ListItem("DRIVING lICENCE");
        IDC[3] = new ListItem("VOTER ID");
        IDC[4] = new ListItem("STUDENT ID");
        IDC[5] = new ListItem("EMPLOYEE ID");
        Application["IDCARD"] = IDC;
        //app obj for ptype
        ListItem[] pt = new ListItem[2];
        pt[0] = new ListItem("Out-Patient");
        pt[1] = new ListItem("In-Patient");
        Application["ptype"] = pt;
        //app obj for billingtype
        ListItem[] bi = new ListItem[4];
        bi[0] = new ListItem("Cash");
        bi[1] = new ListItem("Cashless Insurance");
        bi[2] = new ListItem("Credit Card");
        bi[3] = new ListItem("CGHS");
        Application["bill"] = bi;
        //app obj for marital status
        ListItem[] ms = new ListItem[5];
        ms[0] = new ListItem("Single");
        ms[1] = new ListItem("Married");
        ms[2] = new ListItem("Divorced");
        ms[3] = new ListItem("Widowed");
        ms[4] = new ListItem("Separated");
        Application["marital"] = ms;


        ListItem[] ptt = new ListItem[4];
        ptt[0] = new ListItem("Anticoagulant");
        ptt[1] = new ListItem("Hemolytic");
        ptt[2] = new ListItem("Diuretic");
        ptt[3] = new ListItem("Antibiotic");
        Application["pristype"] = ptt;

        ListItem[] appt = new ListItem[12];
        appt[0] = new ListItem("Intratracheal");
        appt[1] = new ListItem("anesthesia");
        appt[2] = new ListItem("Local anesthesia");
        appt[3] = new ListItem("Analgesic sedation");
        appt[4] = new ListItem("Mask");
        appt[5] = new ListItem("Oral");
        appt[6] = new ListItem("Intravenous");
        appt[7] = new ListItem("Subcutaneous");
        appt[8] = new ListItem("Intramuscular");
        appt[9] = new ListItem("Sublingual");
        appt[10] = new ListItem("Intraarterial");
        appt[11] = new ListItem("Pre-admission");
        Application["apptype"] = appt;

    }


    void Application_End(object sender, EventArgs e)
    {
        //  Code that runs on application shutdown
    }

    void Session_Start(object sender, EventArgs e)
    {
        //Session["tpaZone"] = "";
        //Session["msg"]="";

        //Session Hijacking
        //try
        //{
        //    if (Request.IsSecureConnection == true)
        //    {
        //        Response.Cookies["ASP.NET_SessionId"].Secure = true;
        //    }
        //}
        //catch (Exception)
        //{
        //}
    }

    void Session_End(object sender, EventArgs e)
    {
        // Code that runs when a session ends. 
        // Note: The Session_End event is raised only when the sessionstate mode
        // is set to InProc in the Web.config file. If session mode is set to StateServer 
        // or SQLServer, the event is not raised.

        Session.Clear();
        //  GC.Collect();

    }

    void Application_Error(object sender, EventArgs e)
    {
        //Error Handling
        //Exception Ex = Server.GetLastError();
        //Server.ClearError();

        //ExceptionLogging err = new ExceptionLogging();
        //err.LogErrorToDB(Ex, "Application_CMCHISTN");

        //if (Ex.Message.ToString().Contains(" does not exist."))
        //{
        //    Server.Transfer("~/PageNotFound.aspx");
        //}
        //else if (Ex.GetType().Name.ToString().Contains("NullReferenceException"))
        //{
        //    Server.Transfer("~/ServerError.aspx");
        //}
        //else
        //{
        //    Server.Transfer("~/DefaultError.aspx");
        //}
    }
    protected void Global_Error(Object sender, EventArgs e)
    {
        //Error Handling
        //Exception exx = Server.GetLastError();
        //Server.ClearError();

        //ExceptionLogging err = new ExceptionLogging();
        //err.LogErrorToDB(exx, "Global_CMCHISTN");

        //if (exx.Message.ToString().Contains(" does not exist."))
        //{
        //    Server.Transfer("~/PageNotFound.aspx");
        //}
        //else if (exx.GetType().Name.ToString().Contains("NullReferenceException"))
        //{
        //    Server.Transfer("~/ServerError.aspx");
        //}
        //else
        //{
        //    Server.Transfer("~/DefaultError.aspx");
        //}
    }

    protected void Application_BeginRequest(object sender, EventArgs e)
    {
        //clickjacking
        HttpContext.Current.Response.AddHeader("X-Frame-Options", "SAMEORIGIN");
    }

    protected void Application_AcquireRequestState(object sender, EventArgs e)
    {
        ////session Hijacking
        //string _sessionIPAddress = string.Empty;
        //string _encryptedString = string.Empty;
        ////string _sessionBrowserInfo = string.Empty;
        //if (HttpContext.Current.Session != null)
        //{
        //    _encryptedString = Convert.ToString(Session["encryptedSession"]);
        //    byte[] _encodedAsBytes = System.Convert.FromBase64String(_encryptedString);
        //    string _decryptedString = System.Text.ASCIIEncoding.ASCII.GetString(_encodedAsBytes);

        //    char[] _separator = new char[] { '^' };
        //    if (_decryptedString != string.Empty && _decryptedString != "" && _decryptedString != null)
        //    {
        //        string[] _splitStrings = _decryptedString.Split(_separator);
        //        if (_splitStrings.Length > 0)
        //        {
        //            //string UserId = _splitStrings[0];
        //            //string Ticks = _splitStrings[1];
        //            //string dummyGuid = _splitStrings[3];

        //            if (_splitStrings[2].Length > 0)
        //            {
        //                string[] _userBrowserInfo = _splitStrings[2].Split('~');
        //                if (_userBrowserInfo.Length > 0)
        //                {
        //                    //_sessionBrowserInfo = _userBrowserInfo[0];
        //                    _sessionIPAddress = _userBrowserInfo[1];
        //                }
        //            }
        //        }
        //    }

        //    string _currentUseripAddress;
        //    if (string.IsNullOrEmpty(Request.ServerVariables["HTTP_X_FORWARDED_FOR"]))
        //    {
        //        _currentUseripAddress = Request.ServerVariables["REMOTE_ADDR"];
        //    }
        //    else
        //    {
        //        _currentUseripAddress = "";
        //        //Request.ServerVariables["HTTP_X_FORWARDED_FOR"].Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();

        //        string[] ss = Request.ServerVariables["HTTP_X_FORWARDED_FOR"].Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
        //        if (ss.Length > 0)
        //        {
        //            _currentUseripAddress = ss[0].ToString();
        //        }
        //    }

        //    System.Net.IPAddress result;
        //    if (!System.Net.IPAddress.TryParse(_currentUseripAddress, out result))
        //    {
        //        result = System.Net.IPAddress.None;
        //    }

        //    if (_sessionIPAddress != "" && _sessionIPAddress != string.Empty)
        //    {
        //        //Same way we can validate browser info also...
        //        //string _currentBrowserInfo = Request.Browser.Browser + Request.Browser.Version + Request.UserAgent;
        //        if (_sessionIPAddress != _currentUseripAddress)
        //        {
        //            try
        //            {
        //                //Err_Log appErr = new Err_Log();
        //                //string GlobalEnabled = appErr.GetGlobaltype();
        //                //string[] _Splitstring = GlobalEnabled.Split(';');
        //                //string[] _GlobalEnabled = _Splitstring[0].Split('=');
        //                //string[] _tpacode = _Splitstring[1].Split('=');
        //                //string[] _entitytype = _Splitstring[2].Split('=');
        //                //string hospentitycode = "";
        //                //if (_GlobalEnabled[1].ToString().Equals("Y"))
        //                //{
        //                //    appErr.Err_Log_WriteGlobal("if _^ " + Session["userid"] + " _^ " + DateTime.Now + " _^ " + _sessionIPAddress + " _^ " + _currentUseripAddress);
        //                //}
        //                //if (_entitytype[1].ToString().Equals("H"))
        //                //{
        //                //    string entitycode = Session["entitycode"].ToString(); //hospOdr["entitycode"].ToString();
        //                //    System.Data.DataTable getAffTPAdT = null;
        //                //    NewEntityBAL objNewEntityBAL = new NewEntityBAL();
        //                //    getAffTPAdT = new System.Data.DataTable();
        //                //    getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode); //Helper.GetDataTableGiveSql(selectQuery);//new DataTable();
        //                //    hospentitycode = getAffTPAdT.Rows[0]["tpacode"].ToString();
        //                //    if (getAffTPAdT != null) { getAffTPAdT.Dispose(); }
        //                //    objNewEntityBAL = null;
        //                //}
        //                //if (Session["entitycode"] != null && Session["entitycode"].ToString().Equals(_tpacode[1].ToString()))
        //                //{
        //                //}
        //                //else if (Session["entitycode"] != null && _entitytype[1].ToString().Equals(Session["entitytype"].ToString()) && hospentitycode.Equals(_tpacode[1].ToString()))
        //                //{
        //                //}
        //                //else
        //                //{
        //                //    Session.RemoveAll();
        //                //    Session.Clear();
        //                //    Session.Abandon();
        //                //    Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddSeconds(-30);
        //                //    Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));
        //                //    Response.Redirect("~/UserManagement/Logout.aspx");
        //                //}
        //            }
        //            catch (Exception ex) { }
        //        }
        //    }
        //    else
        //    {
        //        //Err_Log appErr = new Err_Log();
        //        //appErr.Err_Log_WriteGlobal("else _^ " + Session["userid"] + " _^ " + DateTime.Now + " _^ " + _sessionIPAddress + " _^ " + _currentUseripAddress);
        //        //Valid User
        //    }
        //}
    }
    protected void Application_PreSendRequestHeaders()
    {
        Response.Headers.Remove("Server");
        Response.Headers.Remove("X-AspNet-Version");
        Response.Headers.Remove("X-Frame-Options");
        Response.Headers.Remove("X-AspNetMvc-Version");
        Response.Headers.Remove("X-Powered-By");
        //Response.Headers.Remove("Expires");
        //Response.Headers.Remove("Cache-Control");
        //Response.Headers.Remove("Connection");
        //Response.Headers.Remove("Date");
        //Response.Headers.Remove("Content-Type");
        //Response.Headers.Remove("ETag");

        //Request.Headers.Remove("Accept");
        //Request.Headers.Remove("Accept-Encoding");
        //Request.Headers.Remove("Accept-Language");
        //Request.Headers.Remove("Host");
        //Request.Headers.Remove("Upgrade-Insecure-Requests");
        //Request.Headers.Remove("User-Agent");
    }
</script>
