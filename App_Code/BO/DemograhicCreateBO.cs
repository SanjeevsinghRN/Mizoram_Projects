using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for DemograhicCreateBO
/// </summary>
public class DemograhicCreateBO
{
	public DemograhicCreateBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}
}
    public class AuthData
    {
        public string[] authMethods { get; set; }
        public DemoAuth demo_auth { get; set; }
    }

    public class DemoAuth
    {
        public string aadhaarNumber { get; set; }
        public string districtCode { get; set; }
        public string stateCode { get; set; }
        public string dateOfBirth { get; set; }
        public string gender { get; set; }
        public string name { get; set; }
        public string mobile { get; set; }
        public string address { get; set; }
        public string pinCode { get; set; }
    }

    public class Consent
    {
        public string code { get; set; }
        public string version { get; set; }
    }

    public class MyData
    {
        public AuthData authData { get; set; }
        public Consent consent { get; set; }
    }

    public class demoaadhar
    {
        public string AadharNo { get; set; }
    }


    //public class AbhaAdressAbhaOTPVerification
    //{
    //    public string message { get; set; }
    //    public string authResult { get; set; }
    //    public List<User> users { get; set; }
    //    public tokens Tokens { get; set; }
    //    public Error_Direct error { get; set; }
    //}

    //public class User
    //{
    //    public string abhaAddress { get; set; }
    //    public string fullName { get; set; }
    //    public string abhaNumber { get; set; }
    //    public string status { get; set; }
    //    public string kycStatus { get; set; }
    //}

    //public class tokens
    //{
    //    public string token { get; set; }
    //    public int expiresIn { get; set; }
    //    public string refreshToken { get; set; }
    //    public int refreshExpiresIn { get; set; }
    //    public bool switchProfileEnabled { get; set; }
    //}