using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for AadharOTP
/// </summary>
public class AadharOTP
{
    public AadharOTP()
    {
        //
        // TODO: Add constructor logic here
        //
    }
}

    #region otp send
    public class txnId_OTP
    {
        public string txnId { get; set; }
        public string[] scope { get; set; }
        public string loginHint { get; set; }
        public string loginId { get; set; }
        public string otpSystem { get; set; }      
    }

   
    #endregion

    #region ABHA Verification otp send
    public class ABHA_OTP
    {        
        public string[] scope { get; set; }
        public string loginHint { get; set; }
        public string loginId { get; set; }
        public string otpSystem { get; set; }
    }


    #endregion

    #region aadhar OTP verification

    public class AuthDataOTP
    {
        public string[] authMethods { get; set; }
        public otp1 otp { get; set; }
    }

    public class otp1
    {
        public string timeStamp { get; set; }
        public string txnId { get; set; }
        public string otpValue { get; set; }
        public string mobile { get; set; }        
    }


    public class AadharOTPData
    {
        public AuthDataOTP authData { get; set; }
        public Consent consent { get; set; }
    }

    #endregion


    #region communication Mobile NO otp

    public class MobileOTPVerification
    {
        public string[] scope { get; set; }
        public MobileAuth authData { get; set; }
        
    }

    public class Mobileotp
    {
        public string timeStamp { get; set; }
        public string txnId { get; set; }
        public string otpValue { get; set; }        
    }
    public class MobileAuth
    {
        public string[] authMethods { get; set; }
        public Mobileotp otp { get; set; }
    }


    #endregion


    #region AbhaAddress

    public class abhaAddress1
    {
        public string txnId { get; set; }
        public string abhaAddress { get; set; }
        public int preferred { get; set; }
    }

    #endregion


    #region ABHA Verification Mobile NO otp

    public class ABHAMobileOTPVerification
    {
        public string[] scope { get; set; }
        public ABHAMobileAuth authData { get; set; }

    }

    public class AbhaMobileotp
    {        
        public string txnId { get; set; }
        public string otpValue { get; set; }
    }
    public class ABHAMobileAuth
    {
        public string[] authMethods { get; set; }
        public AbhaMobileotp otp { get; set; }
    }


    #endregion

#region ABHA Verification Aadhar OTP
    public class ABHAMobileOTPVerificationAadhar 
    {
        public string[] scope { get; set; }
        public ABHAMobileAuth authData { get; set; }

    }

    public class AbhaMobileotpAadhar
    {
        public string txnId { get; set; }
        public string otpValue { get; set; }
    }
    public class ABHAMobileAuthAadhar
    {
        public string[] authMethods { get; set; }
        public AbhaMobileotp otp { get; set; }
    }
#endregion