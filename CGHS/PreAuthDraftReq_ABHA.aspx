<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="PreAuthDraftReq_ABHA.aspx.cs" Inherits="CGHS_PreAuthDraftReq_ABHA" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/bootstrap.min.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />


    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>


    <style type="text/css">
        .modalBackground {
            --bs-backdrop-bg: #000;
            --bs-backdrop-opacity: 1;
            position: fixed;
            padding-top: 10%;
            top: 0;
            left: 0;
            z-index: var(--bs-backdrop-zindex);
            width: 100vw;
            height: 100vh;
            background-color: var(--bs-backdrop-bg);
        }

        .modalPopup {
            background-color: #CECEFF;
            border-width: 1px;
            border-style: solid;
            border-color: black;
            width: auto;
            height: auto;
        }
    </style>


    <%--<script type="text/javascript" language="javascript">

        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
                pnlPopup.style.display = '';
                var x = 400;
                var y = document.body.scrollHeight - 100;

                Sys.UI.DomElement.setLocation(pnlPopup, x, y);
            }
            function onUpdated() {
                var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }
       
        </script>
        
        <script language="javascript" type="text/javascript">

    var bioEnv;
    var messageDigest = null;
    var count = 1;
    var posh = "UNKNOWN";
    var FINGERPRINT = "FINGERPRINT";
    var IRIS = "IRIS";
    var curBiometricType = null;

    function calcHash(message) {
        try {
            var hashInput = message;
            var hashInputType = "TEXT";
            var hashVariant = "SHA-256";
            var hashRounds = "1";
            var hashOutputType = "B64";
            var hashOutput = "";
            var hashObj = new jsSHA(
                hashVariant,
                hashInputType,
                { numRounds: parseInt(hashRounds, 10) }
            );
            hashObj.update(hashInput);
            hashOutput = hashObj.getHash(hashOutputType);
            messageDigest = hashOutput;
        } catch (e) {
            onFailureCapture(e.message);
        }
    }

    function captureForEkyc(env, ver, type, rc, lr, de, pfr, biometricType, fCount, biometric_position) {
        
        if (document.getElementById('<%=txtAadharCardNo.ClientID %>').value.length != 12) {
            alert("Please Enter Valid Aadhaar No!!");
            return false;
        }

        var message = "" + ver + type + rc + lr + de + pfr;
        calcHash(message);
        bioEnv = env;
        setEnvironment(biometricType, fCount, biometric_position);
        callCapture(11100)
    }

    function capture(env, biometricType, fCount, biometricPosition) {
        
        if (document.getElementById('<%=txtAadharCardNo.ClientID %>').value.length != 12) {
            alert("Please Enter Valid Aadhaar No!!");
            
            return false;
        }
        bioEnv = env;
        setEnvironment(biometricType, fCount, biometricPosition);
        callCapture(11100)
    }

    function setEnvironment(biometricType, fCount, biometricPosition) {
        if (biometricType == FINGERPRINT) {
            curBiometricType = FINGERPRINT;
            if (fCount > 0 && fCount <= 10)
                count = fCount;
            else
                count = 1;
        } else if (biometricType == IRIS) {
            curBiometricType = IRIS;
            if (fCount > 0 && fCount <= 2)
                count = fCount;
            else
                count = 1;
        }
        var a = /\s/g;
        posh = biometricPosition.replace(a, "");
    }

    function callCapture(portNo) {
        if (portNo > 11120) {
            onFailureCapture("No sensor is found connected");
            return;
        }
        var uri = "http://127.0.0.1:" + portNo;
        var webClient = new XMLHttpRequest();
        webClient.onreadystatechange = function () {
            if (webClient.readyState == 4) {
                if (webClient.status == 200)
                    sucessInfo(webClient.responseText, portNo);
                else
                    failInfo(portNo);
            }
        }
        webClient.onabort = function () {
            failInfo(-1);
        }
        webClient.open("RDSERVICE", uri, true);
        webClient.send();
    }

    function sucessInfo(result, portNo) {
        //document.getElementById("txtData").value = String(result);
        var x, i, xmlDoc, txt;
        xmlDoc = StringToXML(result);
        x = xmlDoc.getElementsByTagName('RDService');
        txt = x[0].getAttribute('status');
        if (txt === "READY") {
            //console.log('device is ready');
            NewCapture(portNo);
        } else {
            //console.log('device is not ready');
            callCapture(portNo + 1);
        }
    }
    function failInfo(portNo) {
        //onFailureCapture("No sensor is found connected");
        callCapture(portNo + 1);
    }
    function NewCapture(port) {
        var uri = "http://localhost:" + port + "/rd/capture";
        var params;
        if (messageDigest === null) {
            console.log('auth');
            if (curBiometricType == FINGERPRINT) {
                params = '<PidOptions ver="1.0"> <Opts fCount=\"' + count + '\"  format="0" pidVer="2.0" timeout="20000" env="' + bioEnv + '" posh="' + posh + '" /></PidOptions>';
            } else if (curBiometricType == IRIS) {
                params = '<PidOptions ver="1.0"> <Opts iCount=\"' + count + '\" format="0" pidVer="2.0" timeout="20000" env="' + bioEnv + '" posh="' + posh + '" /></PidOptions>';
            }
        }
        else {
            console.log('kyc');
            if (curBiometricType == FINGERPRINT) {
                params = '<PidOptions ver="1.0"> <Opts fCount=\"' + count + '\"  format="0" pidVer="2.0" timeout="20000" env="' + bioEnv + '" posh="' + posh + '" wadh="' + messageDigest + '"/></PidOptions>';
            } else if (curBiometricType == IRIS) {
                params = '<PidOptions ver="1.0"> <Opts iCount=\"' + count + '\"  format="0" pidVer="2.0" timeout="20000" env="' + bioEnv + '" posh="' + posh + '" wadh="' + messageDigest + '"/></PidOptions>';
            }
        }

        var xmlhttp = new XMLHttpRequest();
        xmlhttp.onreadystatechange = function () {
            if (xmlhttp.readyState == 4) {
                if (xmlhttp.status == 200)
                    successCapture(xmlhttp.responseText);
                else
                    failCapture(xmlhttp.status)
            }
        }
        xmlhttp.open("CAPTURE", uri, true);
        xmlhttp.send(params);
    }

    function successCapture(response) {
        var x, i, xmlDoc, txt;
        xmlDoc = StringToXML(response);
        x = xmlDoc.getElementsByTagName('Resp');
        txt = x[0].getAttribute('errCode');
        if (txt === "0") {
            onSuccessCapture(response);
        }
        else
            onFailureCapture(x[0].getAttribute('errInfo'));
    }

 

    function failCapture(status) {
        onFailureCapture("Failed to Capture");
    }

    function StringToXML(oString) {
        if (window.ActiveXObject) {
            var oXML = new ActiveXObject("Microsoft.XMLDOM");
            oXML.loadXML(oString);
            return oXML;
        }
        else {
            return (new DOMParser()).parseFromString(oString, "text/xml");
        }
    }

    'use strict'; (function (Y) {
        function C(c, a, b) {
            var e = 0, h = [], n = 0, g, l, d, f, m, q, u, r, I = !1, v = [], w = [], t, y = !1, z = !1, x = -1; b = b || {}; g = b.encoding || "UTF8"; t = b.numRounds || 1; if (t !== parseInt(t, 10) || 1 > t) throw Error("numRounds must a integer >= 1"); if ("SHA-1" === c) m = 512, q = K, u = Z, f = 160, r = function (a) { return a.slice() }; else if (0 === c.lastIndexOf("SHA-", 0)) if (q = function (a, b) { return L(a, b, c) }, u = function (a, b, h, e) {
            var k, f; if ("SHA-224" === c || "SHA-256" === c) k = (b + 65 >>> 9 << 4) + 15, f = 16; else if ("SHA-384" === c || "SHA-512" === c) k = (b + 129 >>> 10 <<
                    5) + 31, f = 32; else throw Error("Unexpected error in SHA-2 implementation"); for (; a.length <= k;) a.push(0); a[b >>> 5] |= 128 << 24 - b % 32; b = b + h; a[k] = b & 4294967295; a[k - 1] = b / 4294967296 | 0; h = a.length; for (b = 0; b < h; b += f) e = L(a.slice(b, b + f), e, c); if ("SHA-224" === c) a = [e[0], e[1], e[2], e[3], e[4], e[5], e[6]]; else if ("SHA-256" === c) a = e; else if ("SHA-384" === c) a = [e[0].a, e[0].b, e[1].a, e[1].b, e[2].a, e[2].b, e[3].a, e[3].b, e[4].a, e[4].b, e[5].a, e[5].b]; else if ("SHA-512" === c) a = [e[0].a, e[0].b, e[1].a, e[1].b, e[2].a, e[2].b, e[3].a, e[3].b, e[4].a,
                    e[4].b, e[5].a, e[5].b, e[6].a, e[6].b, e[7].a, e[7].b]; else throw Error("Unexpected error in SHA-2 implementation"); return a
            }, r = function (a) { return a.slice() }, "SHA-224" === c) m = 512, f = 224; else if ("SHA-256" === c) m = 512, f = 256; else if ("SHA-384" === c) m = 1024, f = 384; else if ("SHA-512" === c) m = 1024, f = 512; else throw Error("Chosen SHA variant is not supported"); else if (0 === c.lastIndexOf("SHA3-", 0) || 0 === c.lastIndexOf("SHAKE", 0)) {
                var F = 6; q = D; r = function (a) { var c = [], e; for (e = 0; 5 > e; e += 1) c[e] = a[e].slice(); return c }; x = 1; if ("SHA3-224" ===
                c) m = 1152, f = 224; else if ("SHA3-256" === c) m = 1088, f = 256; else if ("SHA3-384" === c) m = 832, f = 384; else if ("SHA3-512" === c) m = 576, f = 512; else if ("SHAKE128" === c) m = 1344, f = -1, F = 31, z = !0; else if ("SHAKE256" === c) m = 1088, f = -1, F = 31, z = !0; else throw Error("Chosen SHA variant is not supported"); u = function (a, c, e, b, h) {
                    e = m; var k = F, f, g = [], n = e >>> 5, l = 0, d = c >>> 5; for (f = 0; f < d && c >= e; f += n) b = D(a.slice(f, f + n), b), c -= e; a = a.slice(f); for (c %= e; a.length < n;) a.push(0); f = c >>> 3; a[f >> 2] ^= k << f % 4 * 8; a[n - 1] ^= 2147483648; for (b = D(a, b) ; 32 * g.length < h;) {
                        a = b[l %
                        5][l / 5 | 0]; g.push(a.b); if (32 * g.length >= h) break; g.push(a.a); l += 1; 0 === 64 * l % e && D(null, b)
                    } return g
                }
            } else throw Error("Chosen SHA variant is not supported"); d = M(a, g, x); l = A(c); this.setHMACKey = function (a, b, h) {
                var k; if (!0 === I) throw Error("HMAC key already set"); if (!0 === y) throw Error("Cannot set HMAC key after calling update"); if (!0 === z) throw Error("SHAKE is not supported for HMAC"); g = (h || {}).encoding || "UTF8"; b = M(b, g, x)(a); a = b.binLen; b = b.value; k = m >>> 3; h = k / 4 - 1; if (k < a / 8) {
                    for (b = u(b, a, 0, A(c), f) ; b.length <= h;) b.push(0);
                    b[h] &= 4294967040
                } else if (k > a / 8) { for (; b.length <= h;) b.push(0); b[h] &= 4294967040 } for (a = 0; a <= h; a += 1) v[a] = b[a] ^ 909522486, w[a] = b[a] ^ 1549556828; l = q(v, l); e = m; I = !0
            }; this.update = function (a) { var c, b, k, f = 0, g = m >>> 5; c = d(a, h, n); a = c.binLen; b = c.value; c = a >>> 5; for (k = 0; k < c; k += g) f + m <= a && (l = q(b.slice(k, k + g), l), f += m); e += f; h = b.slice(f >>> 5); n = a % m; y = !0 }; this.getHash = function (a, b) {
                var k, g, d, m; if (!0 === I) throw Error("Cannot call getHash after setting HMAC key"); d = N(b); if (!0 === z) {
                    if (-1 === d.shakeLen) throw Error("shakeLen must be specified in options");
                    f = d.shakeLen
                } switch (a) { case "HEX": k = function (a) { return O(a, f, x, d) }; break; case "B64": k = function (a) { return P(a, f, x, d) }; break; case "BYTES": k = function (a) { return Q(a, f, x) }; break; case "ARRAYBUFFER": try { g = new ArrayBuffer(0) } catch (p) { throw Error("ARRAYBUFFER not supported by this environment"); } k = function (a) { return R(a, f, x) }; break; default: throw Error("format must be HEX, B64, BYTES, or ARRAYBUFFER"); } m = u(h.slice(), n, e, r(l), f); for (g = 1; g < t; g += 1) !0 === z && 0 !== f % 32 && (m[m.length - 1] &= 16777215 >>> 24 - f % 32), m = u(m, f,
                0, A(c), f); return k(m)
            }; this.getHMAC = function (a, b) {
                var k, g, d, p; if (!1 === I) throw Error("Cannot call getHMAC without first setting HMAC key"); d = N(b); switch (a) {
                    case "HEX": k = function (a) { return O(a, f, x, d) }; break; case "B64": k = function (a) { return P(a, f, x, d) }; break; case "BYTES": k = function (a) { return Q(a, f, x) }; break; case "ARRAYBUFFER": try { k = new ArrayBuffer(0) } catch (v) { throw Error("ARRAYBUFFER not supported by this environment"); } k = function (a) { return R(a, f, x) }; break; default: throw Error("outputFormat must be HEX, B64, BYTES, or ARRAYBUFFER");
                } g = u(h.slice(), n, e, r(l), f); p = q(w, A(c)); p = u(g, f, m, p, f); return k(p)
            }
        } function b(c, a) { this.a = c; this.b = a } function O(c, a, b, e) { var h = ""; a /= 8; var n, g, d; d = -1 === b ? 3 : 0; for (n = 0; n < a; n += 1) g = c[n >>> 2] >>> 8 * (d + n % 4 * b), h += "0123456789abcdef".charAt(g >>> 4 & 15) + "0123456789abcdef".charAt(g & 15); return e.outputUpper ? h.toUpperCase() : h } function P(c, a, b, e) {
            var h = "", n = a / 8, g, d, p, f; f = -1 === b ? 3 : 0; for (g = 0; g < n; g += 3) for (d = g + 1 < n ? c[g + 1 >>> 2] : 0, p = g + 2 < n ? c[g + 2 >>> 2] : 0, p = (c[g >>> 2] >>> 8 * (f + g % 4 * b) & 255) << 16 | (d >>> 8 * (f + (g + 1) % 4 * b) & 255) << 8 | p >>> 8 * (f +
            (g + 2) % 4 * b) & 255, d = 0; 4 > d; d += 1) 8 * g + 6 * d <= a ? h += "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/".charAt(p >>> 6 * (3 - d) & 63) : h += e.b64Pad; return h
        } function Q(c, a, b) { var e = ""; a /= 8; var h, d, g; g = -1 === b ? 3 : 0; for (h = 0; h < a; h += 1) d = c[h >>> 2] >>> 8 * (g + h % 4 * b) & 255, e += String.fromCharCode(d); return e } function R(c, a, b) { a /= 8; var e, h = new ArrayBuffer(a), d, g; g = new Uint8Array(h); d = -1 === b ? 3 : 0; for (e = 0; e < a; e += 1) g[e] = c[e >>> 2] >>> 8 * (d + e % 4 * b) & 255; return h } function N(c) {
            var a = { outputUpper: !1, b64Pad: "=", shakeLen: -1 }; c = c || {};
            a.outputUpper = c.outputUpper || !1; !0 === c.hasOwnProperty("b64Pad") && (a.b64Pad = c.b64Pad); if (!0 === c.hasOwnProperty("shakeLen")) { if (0 !== c.shakeLen % 8) throw Error("shakeLen must be a multiple of 8"); a.shakeLen = c.shakeLen } if ("boolean" !== typeof a.outputUpper) throw Error("Invalid outputUpper formatting option"); if ("string" !== typeof a.b64Pad) throw Error("Invalid b64Pad formatting option"); return a
        } function M(c, a, b) {
            switch (a) {
                case "UTF8": case "UTF16BE": case "UTF16LE": break; default: throw Error("encoding must be UTF8, UTF16BE, or UTF16LE");
            } switch (c) {
                case "HEX": c = function (a, c, d) { var g = a.length, l, p, f, m, q, u; if (0 !== g % 2) throw Error("String of HEX type must be in byte increments"); c = c || [0]; d = d || 0; q = d >>> 3; u = -1 === b ? 3 : 0; for (l = 0; l < g; l += 2) { p = parseInt(a.substr(l, 2), 16); if (isNaN(p)) throw Error("String of HEX type contains invalid characters"); m = (l >>> 1) + q; for (f = m >>> 2; c.length <= f;) c.push(0); c[f] |= p << 8 * (u + m % 4 * b) } return { value: c, binLen: 4 * g + d } }; break; case "TEXT": c = function (c, h, d) {
                    var g, l, p = 0, f, m, q, u, r, t; h = h || [0]; d = d || 0; q = d >>> 3; if ("UTF8" === a) for (t = -1 ===
                    b ? 3 : 0, f = 0; f < c.length; f += 1) for (g = c.charCodeAt(f), l = [], 128 > g ? l.push(g) : 2048 > g ? (l.push(192 | g >>> 6), l.push(128 | g & 63)) : 55296 > g || 57344 <= g ? l.push(224 | g >>> 12, 128 | g >>> 6 & 63, 128 | g & 63) : (f += 1, g = 65536 + ((g & 1023) << 10 | c.charCodeAt(f) & 1023), l.push(240 | g >>> 18, 128 | g >>> 12 & 63, 128 | g >>> 6 & 63, 128 | g & 63)), m = 0; m < l.length; m += 1) { r = p + q; for (u = r >>> 2; h.length <= u;) h.push(0); h[u] |= l[m] << 8 * (t + r % 4 * b); p += 1 } else if ("UTF16BE" === a || "UTF16LE" === a) for (t = -1 === b ? 2 : 0, l = "UTF16LE" === a && 1 !== b || "UTF16LE" !== a && 1 === b, f = 0; f < c.length; f += 1) {
                        g = c.charCodeAt(f);
                        !0 === l && (m = g & 255, g = m << 8 | g >>> 8); r = p + q; for (u = r >>> 2; h.length <= u;) h.push(0); h[u] |= g << 8 * (t + r % 4 * b); p += 2
                    } return { value: h, binLen: 8 * p + d }
                }; break; case "B64": c = function (a, c, d) {
                    var g = 0, l, p, f, m, q, u, r, t; if (-1 === a.search(/^[a-zA-Z0-9=+\/]+$/)) throw Error("Invalid character in base-64 string"); p = a.indexOf("="); a = a.replace(/\=/g, ""); if (-1 !== p && p < a.length) throw Error("Invalid '=' found in base-64 string"); c = c || [0]; d = d || 0; u = d >>> 3; t = -1 === b ? 3 : 0; for (p = 0; p < a.length; p += 4) {
                        q = a.substr(p, 4); for (f = m = 0; f < q.length; f += 1) l = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/".indexOf(q[f]),
                        m |= l << 18 - 6 * f; for (f = 0; f < q.length - 1; f += 1) { r = g + u; for (l = r >>> 2; c.length <= l;) c.push(0); c[l] |= (m >>> 16 - 8 * f & 255) << 8 * (t + r % 4 * b); g += 1 }
                    } return { value: c, binLen: 8 * g + d }
                }; break; case "BYTES": c = function (a, c, d) { var g, l, p, f, m, q; c = c || [0]; d = d || 0; p = d >>> 3; q = -1 === b ? 3 : 0; for (l = 0; l < a.length; l += 1) g = a.charCodeAt(l), m = l + p, f = m >>> 2, c.length <= f && c.push(0), c[f] |= g << 8 * (q + m % 4 * b); return { value: c, binLen: 8 * a.length + d } }; break; case "ARRAYBUFFER": try { c = new ArrayBuffer(0) } catch (e) { throw Error("ARRAYBUFFER not supported by this environment"); } c =
                function (a, c, d) { var g, l, p, f, m, q; c = c || [0]; d = d || 0; l = d >>> 3; m = -1 === b ? 3 : 0; q = new Uint8Array(a); for (g = 0; g < a.byteLength; g += 1) f = g + l, p = f >>> 2, c.length <= p && c.push(0), c[p] |= q[g] << 8 * (m + f % 4 * b); return { value: c, binLen: 8 * a.byteLength + d } }; break; default: throw Error("format must be HEX, TEXT, B64, BYTES, or ARRAYBUFFER");
            } return c
        } function y(c, a) { return c << a | c >>> 32 - a } function S(c, a) { return 32 < a ? (a -= 32, new b(c.b << a | c.a >>> 32 - a, c.a << a | c.b >>> 32 - a)) : 0 !== a ? new b(c.a << a | c.b >>> 32 - a, c.b << a | c.a >>> 32 - a) : c } function w(c, a) {
            return c >>>
            a | c << 32 - a
        } function t(c, a) { var k = null, k = new b(c.a, c.b); return k = 32 >= a ? new b(k.a >>> a | k.b << 32 - a & 4294967295, k.b >>> a | k.a << 32 - a & 4294967295) : new b(k.b >>> a - 32 | k.a << 64 - a & 4294967295, k.a >>> a - 32 | k.b << 64 - a & 4294967295) } function T(c, a) { var k = null; return k = 32 >= a ? new b(c.a >>> a, c.b >>> a | c.a << 32 - a & 4294967295) : new b(0, c.a >>> a - 32) } function aa(c, a, b) { return c & a ^ ~c & b } function ba(c, a, k) { return new b(c.a & a.a ^ ~c.a & k.a, c.b & a.b ^ ~c.b & k.b) } function U(c, a, b) { return c & a ^ c & b ^ a & b } function ca(c, a, k) {
            return new b(c.a & a.a ^ c.a & k.a ^ a.a &
            k.a, c.b & a.b ^ c.b & k.b ^ a.b & k.b)
        } function da(c) { return w(c, 2) ^ w(c, 13) ^ w(c, 22) } function ea(c) { var a = t(c, 28), k = t(c, 34); c = t(c, 39); return new b(a.a ^ k.a ^ c.a, a.b ^ k.b ^ c.b) } function fa(c) { return w(c, 6) ^ w(c, 11) ^ w(c, 25) } function ga(c) { var a = t(c, 14), k = t(c, 18); c = t(c, 41); return new b(a.a ^ k.a ^ c.a, a.b ^ k.b ^ c.b) } function ha(c) { return w(c, 7) ^ w(c, 18) ^ c >>> 3 } function ia(c) { var a = t(c, 1), k = t(c, 8); c = T(c, 7); return new b(a.a ^ k.a ^ c.a, a.b ^ k.b ^ c.b) } function ja(c) { return w(c, 17) ^ w(c, 19) ^ c >>> 10 } function ka(c) {
            var a = t(c, 19), k = t(c, 61);
            c = T(c, 6); return new b(a.a ^ k.a ^ c.a, a.b ^ k.b ^ c.b)
        } function G(c, a) { var b = (c & 65535) + (a & 65535); return ((c >>> 16) + (a >>> 16) + (b >>> 16) & 65535) << 16 | b & 65535 } function la(c, a, b, e) { var h = (c & 65535) + (a & 65535) + (b & 65535) + (e & 65535); return ((c >>> 16) + (a >>> 16) + (b >>> 16) + (e >>> 16) + (h >>> 16) & 65535) << 16 | h & 65535 } function H(c, a, b, e, h) { var d = (c & 65535) + (a & 65535) + (b & 65535) + (e & 65535) + (h & 65535); return ((c >>> 16) + (a >>> 16) + (b >>> 16) + (e >>> 16) + (h >>> 16) + (d >>> 16) & 65535) << 16 | d & 65535 } function ma(c, a) {
            var d, e, h; d = (c.b & 65535) + (a.b & 65535); e = (c.b >>> 16) +
            (a.b >>> 16) + (d >>> 16); h = (e & 65535) << 16 | d & 65535; d = (c.a & 65535) + (a.a & 65535) + (e >>> 16); e = (c.a >>> 16) + (a.a >>> 16) + (d >>> 16); return new b((e & 65535) << 16 | d & 65535, h)
        } function na(c, a, d, e) { var h, n, g; h = (c.b & 65535) + (a.b & 65535) + (d.b & 65535) + (e.b & 65535); n = (c.b >>> 16) + (a.b >>> 16) + (d.b >>> 16) + (e.b >>> 16) + (h >>> 16); g = (n & 65535) << 16 | h & 65535; h = (c.a & 65535) + (a.a & 65535) + (d.a & 65535) + (e.a & 65535) + (n >>> 16); n = (c.a >>> 16) + (a.a >>> 16) + (d.a >>> 16) + (e.a >>> 16) + (h >>> 16); return new b((n & 65535) << 16 | h & 65535, g) } function oa(c, a, d, e, h) {
            var n, g, l; n = (c.b &
            65535) + (a.b & 65535) + (d.b & 65535) + (e.b & 65535) + (h.b & 65535); g = (c.b >>> 16) + (a.b >>> 16) + (d.b >>> 16) + (e.b >>> 16) + (h.b >>> 16) + (n >>> 16); l = (g & 65535) << 16 | n & 65535; n = (c.a & 65535) + (a.a & 65535) + (d.a & 65535) + (e.a & 65535) + (h.a & 65535) + (g >>> 16); g = (c.a >>> 16) + (a.a >>> 16) + (d.a >>> 16) + (e.a >>> 16) + (h.a >>> 16) + (n >>> 16); return new b((g & 65535) << 16 | n & 65535, l)
        } function B(c, a) { return new b(c.a ^ a.a, c.b ^ a.b) } function A(c) {
            var a = [], d; if ("SHA-1" === c) a = [1732584193, 4023233417, 2562383102, 271733878, 3285377520]; else if (0 === c.lastIndexOf("SHA-", 0)) switch (a =
            [3238371032, 914150663, 812702999, 4144912697, 4290775857, 1750603025, 1694076839, 3204075428], d = [1779033703, 3144134277, 1013904242, 2773480762, 1359893119, 2600822924, 528734635, 1541459225], c) {
                case "SHA-224": break; case "SHA-256": a = d; break; case "SHA-384": a = [new b(3418070365, a[0]), new b(1654270250, a[1]), new b(2438529370, a[2]), new b(355462360, a[3]), new b(1731405415, a[4]), new b(41048885895, a[5]), new b(3675008525, a[6]), new b(1203062813, a[7])]; break; case "SHA-512": a = [new b(d[0], 4089235720), new b(d[1], 2227873595),
                new b(d[2], 4271175723), new b(d[3], 1595750129), new b(d[4], 2917565137), new b(d[5], 725511199), new b(d[6], 4215389547), new b(d[7], 327033209)]; break; default: throw Error("Unknown SHA variant");
            } else if (0 === c.lastIndexOf("SHA3-", 0) || 0 === c.lastIndexOf("SHAKE", 0)) for (c = 0; 5 > c; c += 1) a[c] = [new b(0, 0), new b(0, 0), new b(0, 0), new b(0, 0), new b(0, 0)]; else throw Error("No SHA variants supported"); return a
        } function K(c, a) {
            var b = [], e, d, n, g, l, p, f; e = a[0]; d = a[1]; n = a[2]; g = a[3]; l = a[4]; for (f = 0; 80 > f; f += 1) b[f] = 16 > f ? c[f] : y(b[f -
            3] ^ b[f - 8] ^ b[f - 14] ^ b[f - 16], 1), p = 20 > f ? H(y(e, 5), d & n ^ ~d & g, l, 1518500249, b[f]) : 40 > f ? H(y(e, 5), d ^ n ^ g, l, 1859775393, b[f]) : 60 > f ? H(y(e, 5), U(d, n, g), l, 2400959708, b[f]) : H(y(e, 5), d ^ n ^ g, l, 3395469782, b[f]), l = g, g = n, n = y(d, 30), d = e, e = p; a[0] = G(e, a[0]); a[1] = G(d, a[1]); a[2] = G(n, a[2]); a[3] = G(g, a[3]); a[4] = G(l, a[4]); return a
        } function Z(c, a, b, e) { var d; for (d = (a + 65 >>> 9 << 4) + 15; c.length <= d;) c.push(0); c[a >>> 5] |= 128 << 24 - a % 32; a += b; c[d] = a & 4294967295; c[d - 1] = a / 4294967296 | 0; a = c.length; for (d = 0; d < a; d += 16) e = K(c.slice(d, d + 16), e); return e } function L(c,
        a, k) {
            var e, h, n, g, l, p, f, m, q, u, r, t, v, w, y, A, z, x, F, B, C, D, E = [], J; if ("SHA-224" === k || "SHA-256" === k) u = 64, t = 1, D = Number, v = G, w = la, y = H, A = ha, z = ja, x = da, F = fa, C = U, B = aa, J = d; else if ("SHA-384" === k || "SHA-512" === k) u = 80, t = 2, D = b, v = ma, w = na, y = oa, A = ia, z = ka, x = ea, F = ga, C = ca, B = ba, J = V; else throw Error("Unexpected error in SHA-2 implementation"); k = a[0]; e = a[1]; h = a[2]; n = a[3]; g = a[4]; l = a[5]; p = a[6]; f = a[7]; for (r = 0; r < u; r += 1) 16 > r ? (q = r * t, m = c.length <= q ? 0 : c[q], q = c.length <= q + 1 ? 0 : c[q + 1], E[r] = new D(m, q)) : E[r] = w(z(E[r - 2]), E[r - 7], A(E[r - 15]), E[r -
            16]), m = y(f, F(g), B(g, l, p), J[r], E[r]), q = v(x(k), C(k, e, h)), f = p, p = l, l = g, g = v(n, m), n = h, h = e, e = k, k = v(m, q); a[0] = v(k, a[0]); a[1] = v(e, a[1]); a[2] = v(h, a[2]); a[3] = v(n, a[3]); a[4] = v(g, a[4]); a[5] = v(l, a[5]); a[6] = v(p, a[6]); a[7] = v(f, a[7]); return a
        } function D(c, a) {
            var d, e, h, n, g = [], l = []; if (null !== c) for (e = 0; e < c.length; e += 2) a[(e >>> 1) % 5][(e >>> 1) / 5 | 0] = B(a[(e >>> 1) % 5][(e >>> 1) / 5 | 0], new b(c[e + 1], c[e])); for (d = 0; 24 > d; d += 1) {
                n = A("SHA3-"); for (e = 0; 5 > e; e += 1) {
                    h = a[e][0]; var p = a[e][1], f = a[e][2], m = a[e][3], q = a[e][4]; g[e] = new b(h.a ^ p.a ^ f.a ^
                    m.a ^ q.a, h.b ^ p.b ^ f.b ^ m.b ^ q.b)
                } for (e = 0; 5 > e; e += 1) l[e] = B(g[(e + 4) % 5], S(g[(e + 1) % 5], 1)); for (e = 0; 5 > e; e += 1) for (h = 0; 5 > h; h += 1) a[e][h] = B(a[e][h], l[e]); for (e = 0; 5 > e; e += 1) for (h = 0; 5 > h; h += 1) n[h][(2 * e + 3 * h) % 5] = S(a[e][h], W[e][h]); for (e = 0; 5 > e; e += 1) for (h = 0; 5 > h; h += 1) a[e][h] = B(n[e][h], new b(~n[(e + 1) % 5][h].a & n[(e + 2) % 5][h].a, ~n[(e + 1) % 5][h].b & n[(e + 2) % 5][h].b)); a[0][0] = B(a[0][0], X[d])
            } return a
        } var d, V, W, X; d = [1116352408, 1899447441, 3049323471, 3921009573, 961987163, 1508970993, 2453635748, 2870763221, 3624381080, 310598401, 607225278,
        1426881987, 1925078388, 2162078206, 2614888103, 3248222580, 3835390401, 4022224774, 264347078, 604807628, 770255983, 1249150122, 1555081692, 1996064986, 2554220882, 2821834349, 2952996808, 3210313671, 3336571891, 3584528711, 113926993, 338241895, 666307205, 773529912, 1294757372, 1396182291, 1695183700, 1986661051, 2177026350, 2456956037, 2730485921, 2820302411, 3259730800, 3345764771, 3516065817, 3600352804, 4094571909, 275423344, 430227734, 506948616, 659060556, 883997877, 958139571, 1322822218, 1537002063, 1747873779, 1955562222, 2024104815,
        2227730452, 2361852424, 2428436474, 2756734187, 3204031479, 3329325298]; V = [new b(d[0], 3609767458), new b(d[1], 602891725), new b(d[2], 3964484399), new b(d[3], 2173295548), new b(d[4], 4081628472), new b(d[5], 3053834265), new b(d[6], 2937671579), new b(d[7], 3664609560), new b(d[8], 2734883394), new b(d[9], 1164996542), new b(d[10], 1323610764), new b(d[11], 3590304994), new b(d[12], 4068182383), new b(d[13], 991336113), new b(d[14], 633803317), new b(d[15], 3479774868), new b(d[16], 2666613458), new b(d[17], 944711139), new b(d[18], 2341262773),
        new b(d[19], 2007800933), new b(d[20], 1495990901), new b(d[21], 1856431235), new b(d[22], 3175218132), new b(d[23], 2198950837), new b(d[24], 3999719339), new b(d[25], 766784016), new b(d[26], 2566594879), new b(d[27], 3203337956), new b(d[28], 1034457026), new b(d[29], 2466948901), new b(d[30], 3758326383), new b(d[31], 168717936), new b(d[32], 1188179964), new b(d[33], 1546045734), new b(d[34], 1522805485), new b(d[35], 2643833823), new b(d[36], 2343527390), new b(d[37], 1014477480), new b(d[38], 1206759142), new b(d[39], 344077627),
        new b(d[40], 1290863460), new b(d[41], 3158454273), new b(d[42], 3505952657), new b(d[43], 106217008), new b(d[44], 3606008344), new b(d[45], 1432725776), new b(d[46], 1467031594), new b(d[47], 851169720), new b(d[48], 3100823752), new b(d[49], 1363258195), new b(d[50], 3750685593), new b(d[51], 3785050280), new b(d[52], 3318307427), new b(d[53], 3812723403), new b(d[54], 2003034995), new b(d[55], 3602036899), new b(d[56], 1575990012), new b(d[57], 1125592928), new b(d[58], 2716904306), new b(d[59], 442776044), new b(d[60], 593698344), new b(d[61],
        3733110249), new b(d[62], 2999351573), new b(d[63], 3815920427), new b(3391569614, 3928383900), new b(3515267271, 566280711), new b(3940187606, 3454069534), new b(4118630271, 4000239992), new b(116418474, 1914138554), new b(174292421, 2731055270), new b(289380356, 3203993006), new b(460393269, 320620315), new b(685471733, 587496836), new b(852142971, 1086792851), new b(1017036298, 365543100), new b(1126000580, 2618297676), new b(1288033470, 3409855158), new b(1501505948, 4234509866), new b(1607167915, 987167468), new b(1816402316,
        1246189591)]; X = [new b(0, 1), new b(0, 32898), new b(2147483648, 32906), new b(2147483648, 2147516416), new b(0, 32907), new b(0, 2147483649), new b(2147483648, 2147516545), new b(2147483648, 32777), new b(0, 138), new b(0, 136), new b(0, 2147516425), new b(0, 2147483658), new b(0, 2147516555), new b(2147483648, 139), new b(2147483648, 32905), new b(2147483648, 32771), new b(2147483648, 32770), new b(2147483648, 128), new b(0, 32778), new b(2147483648, 2147483658), new b(2147483648, 2147516545), new b(2147483648, 32896), new b(0, 2147483649),
        new b(2147483648, 2147516424)]; W = [[0, 36, 3, 41, 18], [1, 44, 10, 45, 2], [62, 6, 43, 15, 61], [28, 55, 25, 21, 56], [27, 20, 39, 8, 14]]; "function" === typeof define && define.amd ? define(function () { return C }) : "undefined" !== typeof exports ? ("undefined" !== typeof module && module.exports && (module.exports = C), exports = C) : Y.jsSHA = C
    })(this);
</script>
        
    --%>

    <script type="text/javascript" language="javascript" id="Script1">

        var cal2x = new CalendarPopup("testdiv2");
        cal2x.showNavigationDropdowns();

        function popupcal(i) {
            var ca = new CalendarPopup("testdiv1");
            ca.select(txt, a, 'dd/MM/yyyy');
        }

    </script>

    <script type="text/javascript">

        function ResendTimerOTP() {

            document.getElementById('<%= lnkcreateResentOtp.ClientID %>').style.disabled = false;
            document.getElementById('<%= lnkcreateResentOtp.ClientID %>').style.visibility = "visible";
        }



        function ResendTimer(values) {

            var hdnval = document.getElementById('<%= hdnResponsemessage.ClientID %>').value;
            alert(hdnval);

             // var hdnvalsend = document.getElementById('<%= hdncreateresend.ClientID %>').value;
            // if(hdnvalsend !=100)
            // {
            //    alert(hdnval);
            // }

            let timerOn = true;
            let cnt;
            var systemON = false;
            let otpcnt;


            function timer(remaining) {
                var m = Math.floor(remaining / 60);
                var s = remaining % 60;

                m = m < 10 ? '0' + m : m;
                s = s < 10 ? '0' + s : s;

                remaining -= 1;

                //document.getElementById('lbltimer').value ="OTP Resend in "+ remaining +" sec ";

                document.getElementById('<%=lbltimer.ClientID %>').innerHTML = "OTP Resend in " + remaining + " sec ";

                if (remaining >= 0 && timerOn) {
                    setTimeout(function () {
                        timer(remaining);
                    }, 1000);
                    return;

                }

                if (!timerOn) {
                    return;
                }

                 //document.getElementById('lbltimer').style.visibility = "hidden";
                 //localStorage.setItem("Timer",'<%=lbltimer.ClientID %>');

                if (values == 3) {
                    document.getElementById('<%=lbltimer.ClientID %>').style.visibility = "hidden";
                    document.getElementById('<%= lnkcreateResentOtp.ClientID %>').style.disabled = false;
                }
                else {
                    document.getElementById('<%=lbltimer.ClientID %>').style.visibility = "hidden";
                    document.getElementById('<%= lnkcreateResentOtp.ClientID %>').style.disabled = false;
                    document.getElementById('<%= lnkcreateResentOtp.ClientID %>').style.visibility = "visible";
                }
            }
            timer(60);
        }




        function ResendTimer2OTP() {

            document.getElementById('<%= btnstep4Resend.ClientID %>').style.disabled = false;
            document.getElementById('<%= btnstep4Resend.ClientID %>').style.visibility = "visible";
        }



        //step 4 resend 
        function ResendTimer2(values) {

            var hdnval = document.getElementById('<%= hdnResponsemessage.ClientID %>').value;
            alert(hdnval);
            let timerOn = true;
            let cnt;
            var systemON = false;

            function timer(remaining) {
                var m = Math.floor(remaining / 60);
                var s = remaining % 60;

                m = m < 10 ? '0' + m : m;
                s = s < 10 ? '0' + s : s;

                remaining -= 1;
                // document.getElementById('lbltimer3').value = "OTP Resend in " + remaining + " sec ";
                document.getElementById('<%=lbltimer3.ClientID %>').innerHTML = "OTP Resend in " + remaining + " sec ";
                if (remaining >= 0 && timerOn) {
                    setTimeout(function () {
                        timer(remaining);
                    }, 1000);
                    return;

                }


                if (!timerOn) {
                    return;
                }

                if (values == 3) {
                    document.getElementById('<%=lbltimer3.ClientID %>').style.visibility = "hidden";
                    document.getElementById('<%= btnstep4Resend.ClientID %>').style.disabled = false;
                }
                else {
                    //document.getElementById('lbltimer3').style.visibility = "hidden";
                    document.getElementById('<%=lbltimer3.ClientID %>').style.visibility = "hidden";
                    document.getElementById('<%= btnstep4Resend.ClientID %>').style.disabled = false;

                    document.getElementById('<%= btnstep4Resend.ClientID %>').style.visibility = "visible";
                }

            }

            timer(60);
        }

        function valResendTimerOTP() {

            document.getElementById('<%= btnResendOTP.ClientID %>').style.disabled = false;
            document.getElementById('<%= btnResendOTP.ClientID %>').style.visibility = "visible";
        }


        // for validation otp
        function valResendTimer(values) {

            var hdnval = document.getElementById('<%= hdnResponsemessage.ClientID %>').value;
            alert(hdnval);
            let timerOn = true;
            let cnt;
            var systemON = false;

            function timer(remaining) {
                var m = Math.floor(remaining / 60);
                var s = remaining % 60;

                m = m < 10 ? '0' + m : m;
                s = s < 10 ? '0' + s : s;

                remaining -= 1;
                // document.getElementById('lbltimer2').value ="OTP Resend in "+ remaining +" sec ";
                document.getElementById('<%=lbltimer2.ClientID %>').innerHTML = "OTP Resend in " + remaining + " sec ";
                if (remaining >= 0 && timerOn) {
                    setTimeout(function () {
                        timer(remaining);
                    }, 1000);
                    return;

                }


                if (!timerOn) {
                    return;
                }

                if (values == 3) {
                    document.getElementById('<%=lbltimer2.ClientID %>').style.visibility = "hidden";
                    document.getElementById('<%= btnResendOTP.ClientID %>').style.disabled = false;
                }
                else {
                    // document.getElementById('lbltimer2').style.visibility = "hidden";
                    document.getElementById('<%=lbltimer2.ClientID %>').style.visibility = "hidden";
                    document.getElementById('<%= btnResendOTP.ClientID %>').style.disabled = false;

                    document.getElementById('<%= btnResendOTP.ClientID %>').style.visibility = "visible";
                }
            }

            timer(60);
        }




        // for validation Aadhaar otp


        function valAadharAbhaCreation() {

            document.getElementById('<%= lnkAbhaCreation.ClientID %>').style.disabled = false;
            document.getElementById('<%= lnkAbhaCreation.ClientID %>').style.visibility = "visible";
        }

        function divAadharshowhide() {

            var div = document.getElementById("ModalPop_ValidateAadharOTP");
            if (div.style.display === "none") {
                div.style.display = "block";
            } else {
                div.style.display = "none";
            }
        }

        function valAadharResendTimerOTP() {

            document.getElementById('<%= btnstep5Resend.ClientID %>').style.disabled = false;
            document.getElementById('<%= btnstep5Resend.ClientID %>').style.visibility = "visible";
        }

        function valAadharResendTimer(values) {

            var hdnval = document.getElementById('<%= hdnResponsemessage.ClientID %>').value;
            alert(hdnval);
            let timerOn = true;
            let cnt;
            var systemON = false;

            function timer(remaining) {
                var m = Math.floor(remaining / 60);
                var s = remaining % 60;

                m = m < 10 ? '0' + m : m;
                s = s < 10 ? '0' + s : s;

                remaining -= 1;
                // document.getElementById('lbltimer2').value ="OTP Resend in "+ remaining +" sec ";
                document.getElementById('<%=lbltimer4.ClientID %>').innerHTML = "OTP Resend in " + remaining + " sec ";
                if (remaining >= 0 && timerOn) {
                    setTimeout(function () {
                        timer(remaining);
                    }, 1000);
                    return;

                }


                if (!timerOn) {
                    return;
                }

                if (values == 3) {
                    document.getElementById('<%=lbltimer4.ClientID %>').style.visibility = "hidden";
                    document.getElementById('<%= btnstep5Resend.ClientID %>').style.disabled = false;
                }
                else {
                    // document.getElementById('lbltimer2').style.visibility = "hidden";
                    document.getElementById('<%=lbltimer4.ClientID %>').style.visibility = "hidden";
                    document.getElementById('<%= btnstep5Resend.ClientID %>').style.disabled = false;

                    document.getElementById('<%= btnstep5Resend.ClientID %>').style.visibility = "visible";
                }
            }

            timer(60);
        }



        // for validation Abha Adress otp

        function valAbhaAdressResendTimerOTPExhau() {

            document.getElementById('<%= lblExhauseted3.ClientID %>').style.disabled = false;
            document.getElementById('<%= lblExhauseted3.ClientID %>').innerHTML = "Maximum OTP attempts Exhausted";
            document.getElementById('<%= lblExhauseted3.ClientID %>').style.visibility = "visible";
        }

        function valAbhaAdressResendTimerOTP() {

            document.getElementById('<%= btnstep6Resend.ClientID %>').style.disabled = false;
            document.getElementById('<%= btnstep6Resend.ClientID %>').style.visibility = "visible";
        }

        function valAbhaAdressResendTimer(values) {

            var hdnval = document.getElementById('<%= hdnResponsemessage.ClientID %>').value;
            alert(hdnval);
            let timerOn = true;
            let cnt;
            var systemON = false;

            function timer(remaining) {
                var m = Math.floor(remaining / 60);
                var s = remaining % 60;

                m = m < 10 ? '0' + m : m;
                s = s < 10 ? '0' + s : s;

                remaining -= 1;
                // document.getElementById('lbltimer2').value ="OTP Resend in "+ remaining +" sec ";
                document.getElementById('<%=lbltimer5.ClientID %>').innerHTML = "OTP Resend in " + remaining + " sec ";
                if (remaining >= 0 && timerOn) {
                    setTimeout(function () {
                        timer(remaining);
                    }, 1000);
                    return;

                }


                if (!timerOn) {
                    return;
                }

                if (values == 3) {
                    document.getElementById('<%=lbltimer5.ClientID %>').style.visibility = "hidden";
                    document.getElementById('<%= btnstep6Resend.ClientID %>').style.disabled = false;
                }
                else {
                    // document.getElementById('lbltimer2').style.visibility = "hidden";
                    document.getElementById('<%=lbltimer5.ClientID %>').style.visibility = "hidden";
                    document.getElementById('<%= btnstep6Resend.ClientID %>').style.disabled = false;

                    document.getElementById('<%= btnstep6Resend.ClientID %>').style.visibility = "visible";
                }
            }

            timer(60);
        }

        //Mobile Number OTP

        function valResendTimerMobOTP() {

            document.getElementById('<%= btnstep7Resend.ClientID %>').style.disabled = false;
            document.getElementById('<%= btnstep7Resend.ClientID %>').style.visibility = "visible";
        }


        // for validation otp
        function valResendTimerMobile(values) {

            var hdnval = document.getElementById('<%= hdnResponsemessage.ClientID %>').value;
            alert(hdnval);
            let timerOn = true;
            let cnt;
            var systemON = false;

            function timer(remaining) {
                var m = Math.floor(remaining / 60);
                var s = remaining % 60;

                m = m < 10 ? '0' + m : m;
                s = s < 10 ? '0' + s : s;

                remaining -= 1;
                // document.getElementById('lbltimer6').value ="OTP Resend in "+ remaining +" sec ";
                document.getElementById('<%=lbltimer6.ClientID %>').innerHTML = "OTP Resend in " + remaining + " sec ";
                if (remaining >= 0 && timerOn) {
                    setTimeout(function () {
                        timer(remaining);
                    }, 1000);
                    return;

                }


                if (!timerOn) {
                    return;
                }

                if (values == 3) {
                    document.getElementById('<%=lbltimer6.ClientID %>').style.visibility = "hidden";
                    document.getElementById('<%= btnstep7Resend.ClientID %>').style.disabled = false;
                }
                else {
                    document.getElementById('<%=lbltimer6.ClientID %>').style.visibility = "hidden";
                    document.getElementById('<%= btnstep7Resend.ClientID %>').style.disabled = false;

                    document.getElementById('<%= btnstep7Resend.ClientID %>').style.visibility = "visible";
                }
            }

            timer(60);
        }
    </script>



    <script type="text/javascript">

        function onlyNumberKey(evt) {
            var ASCIICode = (evt.which) ? evt.which : evt.keyCode
            if ((ASCIICode < 48 || ASCIICode > 57) && (ASCIICode < 65 || ASCIICode > 90) && (ASCIICode < 97 || ASCIICode > 122) && !(ASCIICode == 95) && !(ASCIICode == 46))
                return false;
            return true;
        }

        function allownumbers(evt) {
            var ASCIICode = (evt.which) ? evt.which : evt.keyCode
            if ((ASCIICode < 48 || ASCIICode > 57))
                return false;
            return true;
        }

        function colorChange() {
            var val = document.getElementById("<%=txtNewABHAAddress.ClientID%>").value.length;
            let val1 = document.getElementById("<%=txtNewABHAAddress.ClientID%>").value;

            var dotCount = (val1.match(/\./g) || []).length;
            var underscoreCount = (val1.match(/_/g) || []).length;

            var startchar = val1.charAt(0);
            var lastChar = val1[val1.length - 1];

            if (val < 8) {
                var txtnewcolr = document.getElementById("<%=txtNewABHAAddress.ClientID%>");
                txtnewcolr.style.borderColor = "red";
                return false;
            }
            else if (startchar == "." || startchar == "/" || startchar == "_") {
                var txtnewcolr = document.getElementById("<%=txtNewABHAAddress.ClientID%>");
                txtnewcolr.style.borderColor = "red";
                return false;
            }
            else if (lastChar == "." || lastChar == "/" || lastChar == "_") {
                var txtnewcolr = document.getElementById("<%=txtNewABHAAddress.ClientID%>");
                txtnewcolr.style.borderColor = "red";
                return false;
            }
            else if (dotCount > 1 || underscoreCount > 1) {
                var txtnewcolr = document.getElementById("<%=txtNewABHAAddress.ClientID%>");
                txtnewcolr.style.borderColor = "red";
                return false;
            }
            else {
                var txtnewcolr = document.getElementById("<%=txtNewABHAAddress.ClientID%>");
                txtnewcolr.style.borderColor = "green";
                return true;
            }

        }

        function handleClientClick() {

            var txtNewABHAAddress = document.getElementById("<%=txtNewABHAAddress.ClientID%>");
            let val1 = document.getElementById("<%=txtNewABHAAddress.ClientID%>").value;

            var regex = /^[a-zA-Z0-9]+([._/]{1}[a-zA-Z0-9]+)?$/;

            var dotCount = (val1.match(/\./g) || []).length;
            var underscoreCount = (val1.match(/_/g) || []).length;


            var startchar = val1.charAt(0);
            var lastChar = val1[val1.length - 1];

            if (txtNewABHAAddress.value.length < 8) {
                alert("ABHA address must be at least 8 characters long.");
                return false;
            }

            else if (startchar == "." || startchar == "/" || startchar == "_") {
                var txtnewcolr = document.getElementById("<%=txtNewABHAAddress.ClientID%>");
                alert("Special characters are not allowed at the start with a dot (.) or an underscore (_).");
                return false;
            }
            else if (lastChar == "." || lastChar == "/" || lastChar == "_") {
                var txtnewcolr = document.getElementById("<%=txtNewABHAAddress.ClientID%>");
                alert("Special characters are not allowed at the end with a dot (.) or an underscore (_).");
                return false;
            }
            else if (dotCount > 1 || underscoreCount > 1) {
                alert("Only one dot (.) and/or one underscore (_) is allowed.");
                return false;
            }

            return true;
        }



        function abhaoptmob() {
            var txtAdharOtp = document.getElementById("<%= txtAdhar_ABDM_otp.ClientID %>").value;
            var txtMobileOtp = document.getElementById("<%= txtMobileno_otp.ClientID %>").value;

            if (!txtAdharOtp) {
                alert('Please enter OTP');
                return false;
            }

            if (!txtMobileOtp) {
                alert('Please enter Mobile Number');
                return false;
            }
            else if (txtMobileno_otp.value.length < 10) {
                alert('Please enter 10 digits Mobile No');
                return false;
            }
            return true;
        }

        function commobvalidate() {
            var com_mob = document.getElementById("<%= txtAdharLinkedMobile.ClientID %>").value;
            var mobile = com_mob.length;

            if (!com_mob) {
                alert('Please enter Mobile No you want to link ABHA Address');
                return false;
            } else if (mobile < 10) {
                alert('Please enter 10 digits Mobile No');
                return false;
            }
            return true;
        }

        function commobotpvalidate() {
            var txtstep4OTP = document.getElementById("<%= txtstep4OTP.ClientID %>").value;

            if (!txtstep4OTP) {
                alert('Please enter otp');
                return false;
            }
            return true;
        }

        function abhaAadharotpvalidate() {
            var txtOTPValidate = document.getElementById("<%= txtOTPValidate.ClientID %>").value;

            if (!txtOTPValidate) {
                alert('Please enter otp');
                return false;
            }
            return true;
        }


        function abhaAddressotpvalidate() {
            var txtOTPValidate = document.getElementById("<%= txtAbhaAddOTPValidate.ClientID %>").value;

            if (!txtOTPValidate) {
                alert('Please enter otp');
                return false;
            }
            return true;
        }

        function abhaaddressAadharotpvalidate() {
            var txtOTPValidate = document.getElementById("<%= txtAadharOTPValidate.ClientID %>").value;

            if (!txtOTPValidate) {
                alert('Please enter otp');
                return false;
            }
            return true;
        }

        function MobileNumberotpvalidate() {
            var txtOTPValidate = document.getElementById("<%= txtMobileNumberOTPValidate.ClientID %>").value;

            if (!txtOTPValidate) {
                alert('Please enter otp');
                return false;
            }
            return true;
        }


        function demograhicvalidate() {
            var txtcreateDemoName = document.getElementById("<%= txtcreateDemoName.ClientID %>").value;
            var txtCreateDemoDOB = document.getElementById("<%= txtCreateDemoDOB.ClientID %>").value;
            var txtCreateDemoAddress = document.getElementById("<%= txtCreateDemoAddress.ClientID %>").value;
            var txtCreateDemoPIN = document.getElementById("<%= txtCreateDemoPIN.ClientID %>").value;
            var txtcreateDemoMobile = document.getElementById("<%= txtcreateDemoMobile.ClientID %>").value;
            var ddlcreateDemoDist = document.getElementById("<%= ddlcreateDemoDist.ClientID %>");
            var ddlCraeteDEmoGender = document.getElementById("<%= ddlCraeteDEmoGender.ClientID %>");
            var txtdemopatient = document.getElementById("<%= txtdemopatient.ClientID %>").value;

            if (!txtdemopatient) {
                alert('Please enter beneficiary Name');
                return false;
            }
            else if (!txtcreateDemoName) {
                alert('Please enter Name');
                return false;
            }
            else if (!txtCreateDemoDOB) {
                alert('Please enter Date of Birth');
                return false;
            }
            else if (!txtCreateDemoAddress) {
                alert('Please enter Address');
                return false;
            }
            else if (ddlCraeteDEmoGender.selectedIndex === 0) {
                alert('Please select Gender');
                return false;
            }
            else if (!txtCreateDemoPIN) {
                alert('Please enter Pincode');
                return false;
            }
            else if (txtCreateDemoPIN.value.length < 6) {
                alert('Please enter 6 digits pincode');
                return false;
            }
            else if (!txtcreateDemoMobile) {
                alert('Please enter Mobile');
                return false;
            }
            else if (txtcreateDemoMobile.value.length < 10) {
                alert('Please enter Mobile');
                return false;
            }
            else if (ddlcreateDemoDist.selectedIndex === 0) {
                alert('Please select District');
                return false;
            }

            return true;
        }

        function onSelectionChanged() {
            // Get the selected value of the RadioButtonList
            var selectedValue = document.querySelector('input[name="<%= rblABHAaadressAdharValidate.ClientID %>"]:checked').value;
            alert(selectedValue);
            // Show/hide elements based on the selected value
            if (selectedValue === 'AN') {
                document.getElementById('<%= trAbhaAddNo.ClientID %>').style.visibility = "visible";
                document.getElementById('<%= trAadharNo.ClientID %>').style.visibility = "hidden";
            } else if (selectedValue === 'AA') {
                document.getElementById('<%= trAbhaAddNo.ClientID %>').style.visibility = "visible";
                document.getElementById('<%= trAadharNo.ClientID %>').style.visibility = "hidden";
            } else if (selectedValue == "AD") {
                document.getElementById('<%= trAbhaAddNo.ClientID %>').style.visibility = "hidden";
                document.getElementById('<%= trAadharNo.ClientID %>').style.visibility = "visible";
            }
        }


        function getSelectedRadioabhavalidate() {
            var radioButtons = document.getElementsByName('<%= rblABHAaadressAdharValidate.ClientID %>');

            for (var i = 0; i < radioButtons.length; i++) {
                if (radioButtons[i].checked) {
                    return radioButtons[i].value;
                }
            }
            return null;
        }

        function consentlangvalidate() {

            var txtconsentBenefiary = document.getElementById("<%= txtconsentBenefiary.ClientID %>").value;

            if (!txtconsentBenefiary) {
                alert('Please enter beneficiary Name');
                return false;
            }
        }


        function getRadioSelectedValue() {

            var selectedValue = getSelectedRadioabhavalidate();

            if (selectedValue == "AN") {
                var abha1 = document.getElementById('<%= txtABhAValidtae.ClientID %>').value.trim();
                var abha2 = document.getElementById('<%= txtABhAValidtae1.ClientID %>').value.trim();
                var abha3 = document.getElementById('<%= txtABhAValidtae2.ClientID %>').value.trim();
                var abha4 = document.getElementById('<%= txtABhAValidtae3.ClientID %>').value.trim();
                var rbl = document.getElementsByName('<%= rblABHAValidate.ClientID %>');
                var isChecked = false;

                if (abha1 === "" || abha2 === "" || abha3 === "" || abha4 === "") {
                    alert('Please enter ABHA Number');
                    return false;
                }

                for (var i = 0; i < rbl.length; i++) {
                    if (rbl[i].checked) {
                        isChecked = true;
                        break;
                    }
                }

                if (!isChecked) {
                    alert("Please select either option ABHA Number or Aadhaar Number.");
                    return false;
                }
            }
            else if (selectedValue == "AA") {

                var abhaaddress = document.getElementById('<%= txtAbhaadress.ClientID %>').value.trim();
                var emailPattern = /^[a-zA-Z0-9._%+-]+@sbx$/;
                var rbl = document.getElementsByName('<%= rblABHAValidate.ClientID %>');
                var isChecked = false;

                if (abhaaddress === "") {
                    alert('Please enter ABHA Address');
                    return false;
                }
                else if (!emailPattern.test(abhaaddress)) {
                    alert("Please enter a valid ABHA address.");
                    return false;
                }

                for (var i = 0; i < rbl.length; i++) {
                    if (rbl[i].checked) {
                        isChecked = true;
                        break;
                    }
                }

                if (!isChecked) {
                    alert("Please select either option ABHA Number or Aadhaar Number.");
                    return false;
                }
            }
            else if (selectedValue == "AD") {

                var aadhaarno = document.getElementById('<%= txtMobileValidate.ClientID %>').value.trim();

                if (aadhaarno === "") {
                    alert('Please enter Aadhaar Number');
                    return false;
                }
                else if (aadhaarno.length < 12) {
                    alert('Please enter 12 digits Aadhaar Number');
                    return false;
                }
            }
            else if (selectedValue == "MOB") {

                var mobilenumber = document.getElementById('<%= txtMobileno.ClientID %>').value.trim();

                if (mobilenumber === "") {
                    alert('Please enter Mobile Number');
                    return false;
                }
                else if (mobilenumber.length < 10) {
                    alert('Please enter 10 digits Mobile Number');
                    return false;
                }
            }

            return true;
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">


    <%--<ajaxToolkit:ToolkitScriptManager runat="server">
</ajaxToolkit:ToolkitScriptManager>--%>
    <%--<ajaxToolkit:ToolkitScriptManager ID="scriptmanager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
    <div class="form-header">
        <h6>ABHA Creation / Verification</h6>
    </div>
    <div class="container-fluid">
        <div class="row">
            <div class="col-sm-12">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td class="form-label small" style="width: 25%;">Aadhaar Number<sup style="color: red;" id="Sup1" runat="server">*</sup></td>
                        <td style="width: 25%;">
                            <input id="txtAadharCardNo" onkeypress="javascript:return allownumbers(event);" onpaste="return false" runat="server" type="password" class="form-control small" maxlength="12" />

                            <asp:ImageButton ID="ImageButton1" runat="server" ImageAlign="Bottom" ImageUrl="~/images/clicky-hover.gif" Visible="false" /></td>
                        <%--<td class="form-label small" style="width: 25%" id="td_enteropttext" runat="server">Enter OTP</td>--%>
                        <td id="td_enteropttext1" runat="server">
                            <asp:Button ID="Button1" runat="server" CssClass="btn btn-primary btn-sm" OnClick="btnABHAValidate_Click" Text="ABHA Verification" />
                            <asp:Button ID="BtnCreateABHA" runat="server" CssClass="btn btn-primary btn-sm" OnClick="BtnCreateABHA_Click" Text="ABHA Creation" />
                            <asp:Button ID="Btn_MemberPage" runat="server" CssClass="btn btn-primary btn-sm" OnClick="Btn_MemberPage_Click" Text="Back" Visible="false" />
                            <asp:HiddenField ID="hdnABDMverifyFlag" runat="server" Value="0" />
                            <asp:HiddenField ID="hdnABHAAddress" runat="server" Value="0" />
                            <asp:HiddenField ID="hdnABHAID" runat="server" Value="0" />
                            <asp:HiddenField ID="hdnResponsemessage" runat="server" />
                            <asp:HiddenField ID="hdncreateresend" runat="server" />

                            <asp:TextBox ID="txtOTP" runat="server" Visible="false" Style="width: 98%;"></asp:TextBox>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtOTP" WatermarkCssClass="watermarked" WatermarkText="Enter Aadhaar OTP No." />
                        </td>
                    </tr>


                    <tr style="width: 100%;" id="tr_otp" runat="server">
                        <td class="form-label small" style="width: 25%;">
                            <asp:TextBox ID="PidData" runat="server" Height="0px" Style="display: none;" Width="0px"></asp:TextBox>

                        </td>
                        <td style="width: 25%;">
                            <asp:Button ID="btnCapture" runat="server" CssClass="btn btn-primary btn-sm" Visible="false" OnClientClick="captureForEkyc('P', '2.5', 'F', 'Y', 'N', 'N', 'N', 'FINGERPRINT', 1, 'UNKNOWN')" Text="Biometric Capture   " />&nbsp; 
                                <asp:Button ID="BtnValidateAadhaar" runat="server" CssClass="btn btn-primary btn-sm" Visible="false" OnClientClick="return ValidateAAdhaar('Normal');" OnClick="BtnValidateAadhaar_Click" Text="Biometric Validation" Enabled="False" />


                        </td>
                        <td class="form-label small" style="width: 25%">&nbsp;</td>
                        <td>
                            <asp:Button ID="BtnRequestOtp" runat="server" CssClass="btn btn-primary btn-sm" Visible="false" OnClientClick="return ValidateAAdhaar('Normal');" OnClick="BtnRequestOtp_Click" Style="width: 120px" Text="Request OTP" />
                            <asp:Button ID="BtnValidateotpAadhaar" runat="server" CssClass="btn btn-primary btn-sm" Visible="false" OnClientClick="return ValidateAAdhaar('Otp');" OnClick="BtnValidateotpAadhaar_Click" Style="width: 120px" Text="Validate OTP" Enabled="False" /></td>

                        <td>
                            <input id="hdnAadharFlag" runat="server" type="hidden" value="0" />
                            <input id="hdnModeofverify" runat="server" type="hidden" />
                        </td>
                    </tr>

                    <tr style="width: 100%;">
                        <td class="form-label small" style="width: 25%;">ABHA Number</td>
                        <td style="width: 25%;">
                            <input id="txtABHAID" disabled="disabled" onkeypress="javascript:return allownumbers(event);" runat="server" type="text" class="form-control small" maxlength="30" />
                        </td>
                        <td class="form-label small" style="width: 25%;">ABHA Address</td>

                        <td style="width: 25%;">
                            <input id="txtabhaAddress" disabled="disabled" onkeypress="javascript:return allownumbers(event);" runat="server" type="text" class="form-control small" maxlength="30" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
                            <asp:HiddenField ID="hidRefno" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:Label ID="LBLmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
                                <asp:Label ID="message" runat="server" CssClass="bluecontentbold"></asp:Label>
                                <%--<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />--%>
                                <asp:GridView CssClass="content" ID="GridGetProfile" runat="server" Width="100%"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="True" PageSize="10">
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Sr.#
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:BoundField HeaderText="Name" DataField="name" SortExpression="name" />
                                        <asp:BoundField HeaderText="MobileNumber" DataField="mobile" SortExpression="MobileNumber" />
                                        <asp:TemplateField HeaderText="DOB" SortExpression="DOB">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDOB" runat="server" Text='<%#Eval("dayOfBirth")+ "/" + Eval("monthOfBirth")+"/"+Eval("yearOfBirth") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Gender" DataField="gender" SortExpression="Gender" />
                                        <asp:BoundField HeaderText="Address" DataField="address" SortExpression="Address" />
                                        <asp:BoundField HeaderText="Pincode" DataField="pincode" SortExpression="Pincode" />
                                        <asp:BoundField HeaderText="ABHANumber" DataField="ABHANumber" SortExpression="ABHANumber"></asp:BoundField>
                                        <asp:BoundField HeaderText="ABHAAddress" DataField="preferredAbhaAddress" SortExpression="ABHAAddress"></asp:BoundField>
                                        <asp:BoundField HeaderText="StateName" DataField="stateName" SortExpression="StateName"></asp:BoundField>
                                        <asp:BoundField HeaderText="DistrictName" DataField="districtName" SortExpression="DistrictName"></asp:BoundField>
                                        <asp:BoundField HeaderText="SubdistrictName" DataField="subdistrictName" SortExpression="SubdistrictName"></asp:BoundField>

                                    </Columns>
                                    <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
                                    <AlternatingRowStyle BackColor="GhostWhite" />
                                </asp:GridView>
                                <asp:Button ID="Btn_LinkABHA" runat="server" CssClass="btn btn-primary btn-sm" Text="Update ABHA" Visible="false" />
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="GridGetProfile" />
                                <asp:PostBackTrigger ControlID="Btn_LinkABHA" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </tr>
                    <tr>
                        <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:Label ID="LBLmsg1" runat="server" CssClass="bluecontentbold"></asp:Label>
                                <asp:Label ID="message1" runat="server" CssClass="bluecontentbold"></asp:Label>
                                <%--<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />--%>
                                <asp:GridView CssClass="content" ID="GridGetDemoProfile" runat="server" Width="100%"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="True" PageSize="10">
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Sr.#
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:BoundField HeaderText="Name" DataField="name" SortExpression="name" />
                                        <asp:BoundField HeaderText="MobileNumber" DataField="mobile" SortExpression="MobileNumber" />
                                        <asp:TemplateField HeaderText="DOB" SortExpression="DOB">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDOB" runat="server" Text='<%#Eval("dayOfBirth")+ "/" + Eval("monthOfBirth")+"/"+Eval("yearOfBirth") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:BoundField HeaderText="Gender" DataField="gender" SortExpression="Gender" />
                                        <asp:BoundField HeaderText="Address" DataField="address" SortExpression="Address" />
                                        <asp:BoundField HeaderText="Pincode" DataField="pincode" SortExpression="Pincode" />
                                        <asp:BoundField HeaderText="ABHANumber" DataField="ABHANumber" SortExpression="ABHANumber"></asp:BoundField>
                                        <asp:BoundField HeaderText="ABHAAddress" DataField="preferredAbhaAddress" SortExpression="ABHAAddress"></asp:BoundField>
                                        <asp:BoundField HeaderText="StateName" DataField="stateName" SortExpression="StateName"></asp:BoundField>
                                        <asp:BoundField HeaderText="DistrictName" DataField="districtName" SortExpression="DistrictName"></asp:BoundField>
                                        <asp:BoundField HeaderText="SubdistrictName" DataField="subdistrictName" SortExpression="SubdistrictName"></asp:BoundField>
                                    </Columns>
                                    <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
                                    <AlternatingRowStyle BackColor="GhostWhite" />
                                </asp:GridView>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="GridGetDemoProfile" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </tr>
                    <tr>
                        <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:Label ID="LBLmsg2" runat="server" CssClass="bluecontentbold"></asp:Label>
                                <asp:Label ID="message2" runat="server" CssClass="bluecontentbold"></asp:Label>
                                <asp:GridView CssClass="content" ID="GridViewAadhar" runat="server" Width="100%"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="True" PageSize="10">
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Sr.#
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:BoundField HeaderText="Name" DataField="fullName" SortExpression="name" />
                                        <asp:BoundField HeaderText="MobileNumber" DataField="mobile" SortExpression="MobileNumber" />
                                        <asp:TemplateField HeaderText="DOB" SortExpression="DOB">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDOB" runat="server" Text='<%#Eval("dayOfBirth")+ "/" + Eval("monthOfBirth")+"/"+Eval("yearOfBirth") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Gender" DataField="gender" SortExpression="Gender" />
                                        <asp:BoundField HeaderText="Address" DataField="address" SortExpression="Address" />
                                        <asp:BoundField HeaderText="Pincode" DataField="pincode" SortExpression="Pincode" />
                                        <asp:BoundField HeaderText="ABHANumber" DataField="abhaNumber" SortExpression="ABHANumber"></asp:BoundField>
                                        <asp:BoundField HeaderText="ABHAAddress" DataField="abhaAddress" SortExpression="ABHAAddress"></asp:BoundField>
                                        <asp:BoundField HeaderText="StateName" DataField="stateName" SortExpression="StateName"></asp:BoundField>
                                        <asp:BoundField HeaderText="DistrictName" DataField="districtName" SortExpression="DistrictName"></asp:BoundField>
                                        <asp:BoundField HeaderText="SubdistrictName" DataField="districtName" SortExpression="SubdistrictName"></asp:BoundField>
                                    </Columns>
                                    <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
                                    <AlternatingRowStyle BackColor="GhostWhite" />
                                </asp:GridView>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="GridViewAadhar" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </tr>
                    <tr>
                        <td colspan="3" style="align-content: center;">
                            <asp:Button ID="Btn_MapABHA" runat="server" CssClass="btn btn-primary btn-sm" Text="Update ABHA" OnClick="Btn_MapABHA_Click" Visible="false" />
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </div>
    <%-- slection popup --%>
    <div id="ModalPopup_createoption" runat="server" class="modalBackground" visible="false" style="margin: auto">
        <asp:Panel ID="pnlCReateOption" runat="server" Style="width: 80%; height: auto; border-radius: 10px; margin-left: 10%" CssClass="modalPopup">
            <asp:UpdatePanel ID="UpdatePanel33" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header" style="background-color: #1b6599; color: white; border-top-left-radius: 10px; border-top-right-radius: 10px;">
                                <h6>ABHA Number Creation</h6>
                            </div>
                            <div class="modal-body">
                                <div>

                                    <table align="center" width="100%" cellpadding="10px">

                                        <tr>
                                            <td></td>
                                            <td style="text-align: center">
                                                <asp:RadioButtonList ID="rblCreateOption" runat="server" RepeatDirection="Horizontal" Font-Size="20px" Font-Bold="true" AutoPostBack="true">

                                                    <asp:ListItem Value="A" Selected="True"> Aadhaar OTP</asp:ListItem>

                                                    <asp:ListItem Value="D"> Demographic</asp:ListItem>
                                                </asp:RadioButtonList></td>
                                            <td></td>

                                        </tr>

                                    </table>

                                </div>
                            </div>
                            <div class="modal-footer">
                                <asp:Button ID="btncreateoption" runat="server" class="btn btn-primary btn-sm" Font-Size="Medium" Font-Bold="true" Height="40px" Width="150px" BorderWidth="3px" OnClick="btncreateoption_Click" Text="Continue" />
                                <asp:HiddenField ID="HiddenField11" runat="server" Value="0" />

                                <asp:Button Text="Cancel" runat="server" ID="Button8" class="btn btn-primary btn-sm" Font-Size="Medium" Font-Bold="true" Height="40px" Width="150px" BorderWidth="3px" OnClientClick="javascript:window.close()" OnClick="Button8_Click" />
                                <input type="hidden" id="hdncreateoption" runat="server" />
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btncreateoption" />
                    <asp:PostBackTrigger ControlID="Button8" />
                </Triggers>
            </asp:UpdatePanel>
            <div style="text-align: center;">
            </div>
        </asp:Panel>
    </div>
    <%-- ended  --%>

    <%--ABHA VALIDTAE Demographic --%>
    <div id="ModalPopup_abhaValidate" runat="server" visible="false">
        <asp:Panel ID="pnlValidtaeABHA" runat="server" Style="width: 60%; height: auto; border-radius: 10px; border: solid 1px black; margin-left: 20%" HorizontalAlign="Center" CssClass="modalPopup">
            <asp:UpdatePanel ID="UpdatePanel25" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header" style="background-color: #1b6599; color: white; border-top-left-radius: 10px; border-top-right-radius: 10px;">
                                <h6>ABHA  Verification</h6>
                                <asp:HiddenField ID="HiddenField2" runat="server" />
                            </div>
                            <div class="modal-body">
                                <table align="center" width="95%" cellpadding="10px">
                                    <tr>
                                        <td>
                                            <label for="" class="form-label small">Select Type</label>
                                        </td>
                                        <td>
                                            <asp:RadioButtonList ID="rblABHAaadressAdharValidate" runat="server" CssClass="form-check small" AutoPostBack="true" OnSelectedIndexChanged="rblABHAaadressAdharValidate_SelectedIndexChanged" RepeatDirection="Horizontal" TextAlign="Right">
                                                <asp:ListItem Selected="True" Value="AN">ABHA Number</asp:ListItem>
                                                <asp:ListItem Value="AA">ABHA Address</asp:ListItem>
                                                <asp:ListItem Value="AD">Aadhaar Number</asp:ListItem>
                                                <asp:ListItem Value="MOB">Mobile Number</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                    </tr>
                                    <tr id="trAbha" runat="server" visible="false">
                                        <td>
                                            <label for="" class="form-label small">ABHA Address</label>
                                        </td>
                                        <td style="text-align: left;">
                                            <asp:TextBox ID="txtAbhaadress" runat="server" CssClass="form-control small"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr id="trMobile" runat="server" visible="false">
                                        <td>
                                            <label for="" class="form-label small">Aadhaar Number</label>
                                        </td>
                                        <td style="text-align: left;">
                                            <asp:TextBox ID="txtMobileValidate" runat="server" type="password" MaxLength="12" onkeypress="javascript:return allownumbers(event);" CssClass="form-control small"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr id="trabhaadress" runat="server" visible="true">
                                        <td style="text-align: left">
                                            <label for="" class="form-label small">ABHA Number</label>
                                        </td>
                                        <td style="text-align: left">
                                            <asp:TextBox ID="txtABhAValidtae" runat="server" CssClass="clearfix" MaxLength="2" onkeypress="javascript:return allownumbers(event);" onpaste="return false" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="35px"></asp:TextBox>
                                            <span>-</span>
                                            <asp:TextBox ID="txtABhAValidtae1" runat="server" CssClass="clearfix" MaxLength="4" onkeypress="javascript:return allownumbers(event);" onpaste="return false" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="60px"></asp:TextBox>
                                            <span>-</span>
                                            <asp:TextBox ID="txtABhAValidtae2" runat="server" CssClass="clearfix" MaxLength="4" onkeypress="javascript:return allownumbers(event);" onpaste="return false" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="60px"></asp:TextBox>
                                            <span>-</span>
                                            <asp:TextBox ID="txtABhAValidtae3" runat="server" CssClass="clearfix" MaxLength="4" onkeypress="javascript:return allownumbers(event);" onpaste="return false" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="60px"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr id="trAbhaAddNo" runat="server" style="text-align: center;">
                                        <td>
                                            <label for="" class="form-label small">OTP Type</label></td>
                                        <td style="text-align: center;">
                                            <asp:RadioButtonList ID="rblABHAValidate" runat="server" CssClass="form-check small" AutoPostBack="true" RepeatDirection="Horizontal" TextAlign="Right">
                                                <asp:ListItem Value="A">ABHA OTP</asp:ListItem>
                                                <asp:ListItem Value="M">Aadhaar OTP</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                    </tr>
                                    <tr id="trAadharNo" runat="server" visible="false">
                                        <td></td>
                                        <td style="text-align: center;">
                                            <asp:RadioButtonList ID="rblAadharValidate" runat="server" AutoPostBack="true" Font-Bold="true" Font-Size="Small" RepeatDirection="vertical" TextAlign="Right">
                                                <asp:ListItem Value="AO" Selected="True">Aadhaar OTP</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                    </tr>
                                    <tr id="trMobileAddress" runat="server" visible="false">
                                        <td>
                                            <label for="" class="form-label small">Mobile Number</label>
                                        </td>
                                        <td style="text-align: left;">
                                            <asp:TextBox ID="txtMobileno" runat="server" MaxLength="10" CssClass="form-control small"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <div class="modal-footer">
                                <asp:Button ID="Button2" runat="server" CssClass="btn btn-primary btn-sm" OnClick="lnkOTPValidate_Click" OnClientClick="return getRadioSelectedValue();" Text="Next" />&nbsp;&nbsp;&nbsp;
                                <asp:Button Text="Cancel" runat="server" ID="Button11" CssClass="btn btn-primary btn-sm" OnClientClick="javascript:window.close()" OnClick="Button11_Click" />&nbsp;&nbsp;&nbsp;
                                <asp:HiddenField ID="hdnOtpValidate" runat="server" Value="0" />
                                <input type="hidden" id="hdnabhaidValidate" runat="server" />
                            </div>
                        </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="Button2" />
                    <asp:PostBackTrigger ControlID="Button11" />
                </Triggers>
            </asp:UpdatePanel>
        </asp:Panel>
    </div>

    <%--ABHA VALIDTAE Demographic end --%>

    <%--STEP 1--%>
    <div id="ModalPopup_CreateNew" runat="server" class="modalBackground" visible="false">
        <asp:Panel ID="pnlaadharABDM" runat="server" Style="width: 55%; height: auto; border-radius: 10px; margin-left: 30%" HorizontalAlign="Center" CssClass="modalPopup">
            <asp:UpdatePanel ID="UpdatePanel24" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header" style="background-color: #1b6599; color: white; border-top-left-radius: 10px; border-top-right-radius: 10px;">
                                <h6>ABHA Number Creation</h6>
                                <asp:HiddenField ID="HiddenField1" runat="server" />
                            </div>
                            <div class="modal-body">
                                <div>
                                    <table align="center" width="95%">
                                        <tr>
                                            <td style="width: 25%">
                                                <h6>Aadhaar Number</h6>
                                            </td>
                                            <td style="width: 25%">
                                                <asp:TextBox ID="txtAdhar_ABDM" ReadOnly="true" runat="server" Height="35px" type="password" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="420px"></asp:TextBox></td>
                                            <td style="width: 25%">
                                                <asp:LinkButton ID="lnkaadharOTP" runat="server" Text="Click Here to Generate OTP" Visible="false"></asp:LinkButton>
                                                <asp:HiddenField ID="hdnOtp" runat="server" Value="0" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 25%"></td>

                                        </tr>
                                    </table>
                                </div>
                                <div style="overflow-y: scroll; height: 200px">
                                    <table>
                                        <tr>

                                            <td>
                                                <asp:CheckBox Checked="true" ID="chkconsent" runat="server" />

                                            </td>
                                            <td align="left" style="font-size: small">I am voluntarily sharing my Aadhaar Number / Virtual ID issued by the Unique Identification Authority of India (“UIDAI”), and my demographic information for the purpose of creating an Ayushman Bharat Health Account number (“ABHA number”) and Ayushman Bharat Health Account address (“ABHA Address”). I authorize NHA to use my Aadhaar number / Virtual ID for performing Aadhaar based authentication with UIDAI as per the provisions of the Aadhaar (Targeted Delivery of Financial and other Subsidies, Benefits and Services) Act, 2016 for the aforesaid purpose. I understand that UIDAI will share my e-KYC details, or response of “Yes” with NHA upon successful authentication.
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox Checked="true" ID="CheckBox2" runat="server" /></td>
                                            <td align="left" style="font-size: small">I intend to create Ayushman Bharat Health Account Number (“ABHA number”) and Ayushman Bharat Health Account address (“ABHA Address”) using document other than Aadhaar. (Click here to proceed further)

                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox Checked="true" ID="CheckBox3" runat="server" /></td>
                                            <td align="left" style="font-size: small">I consent to usage of my ABHA address and ABHA number for linking of my legacy (past) government health records and those which will be generated during this encounter.
                                            </td>

                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox Checked="true" ID="CheckBox4" runat="server" /></td>
                                            <td align="left" style="font-size: small">I authorize the sharing of all my health records with healthcare provider(s) for the purpose of providing healthcare services to me during this encounter.

                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox Checked="true" ID="CheckBox5" runat="server" /></td>
                                            <td align="left" style="font-size: small">I consent to the anonymization and subsequent use of my government health records for public health purposes.


                                            </td>
                                        </tr>
                                        <tr>
                                            <td>&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; 
                                        <asp:CheckBox Checked="true" ID="CheckBox6" runat="server" /></td>
                                            <td align="left" style="font-size: small">I,
                                 <input style="width: 95%" id="txtconsentheathworker" type="text" maxlength="100" runat="server" />
                                                , confirm that I have duly informed and explained the beneficiary of the contents of consent for aforementioned purposes.


                                            </td>
                                        </tr>

                                        <tr>
                                            <td>&nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                                        <asp:CheckBox Checked="true" ID="CheckBox7" runat="server" /></td>
                                            <td align="left" style="font-size: small">I,
                                        <input style="width: 95%" id="txtconsentBenefiary" type="text" maxlength="100" runat="server" />

                                                , have been explained about the consent as stated above and hereby provide my consent for the aforementioned purposes.

                                            </td>
                                        </tr>

                                    </table>
                                </div>
                            </div>
                            <div class="modal-footer">
                                <asp:Button Text="Next" runat="server" ID="btncreateStep1" CssClass="btn btn-primary btn-sm" OnClick="btncreateStep1_Click" OnClientClick="return consentlangvalidate();" />
                                &nbsp; 
 <asp:Button Text="Cancel" runat="server" ID="btncancelabdm" CssClass="btn btn-primary btn-sm" OnClientClick="javascript:window.close()" OnClick="btncancelabdm_Click" />
                                <input type="hidden" id="hdnaadharABDM" runat="server" />
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btncreateStep1" />
                    <asp:PostBackTrigger ControlID="btncancelabdm" />
                </Triggers>
            </asp:UpdatePanel>
        </asp:Panel>
    </div>
    <%--  ended STEP1 --%>

    <%-- STEP 2 --%>
    <div id="ModalPopup_CreateStep2" class="modalBackground" runat="server" visible="false">
        <asp:Panel ID="pnlCreateNewStep2" runat="server" Style="width: 50%; height: 30%; border-radius: 10px; margin-left: 30%" HorizontalAlign="Center" CssClass="modalPopup">
            <asp:UpdatePanel ID="UpdatePanel29" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header" style="background-color: #1b6599; color: white; border-top-left-radius: 10px; border-top-right-radius: 10px;">
                                <h6>ABHA Number Creation</h6>
                                <asp:HiddenField ID="HiddenField6" runat="server" />
                            </div>
                            <div class="modal-body">
                                <table align="center" width="95%;">
                                    <tr>
                                        <td>
                                            <label for="" class="form-label small">OTP</label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtAdhar_ABDM_otp" runat="server" onkeypress="javascript:return allownumbers(event);" MaxLength="6" onpaste="return false" CssClass="form-label small" Height="35px" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="380px"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblcount" runat="server" Visible="false" Style="border: none; font-size: medium; background-color: #f8f8ff;"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <label for="" class="form-label small">Mobile No</label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtMobileno_otp" runat="server" onkeypress="javascript:return allownumbers(event);" onpaste="return false" CssClass="form-label small" MaxLength="10" Height="35px" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="380px"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td></td>
                                        <td>
                                            <asp:LinkButton ID="lnkcreateResentOtp" runat="server" Style="visibility: hidden" Font-Size="medium" Text="Resend OTP" OnClick="lnkaadharOTP_Click"></asp:LinkButton>
                                            <asp:Label ID="lbltimer" runat="server" Style="border: none; font-size: medium; background-color: #f8f8ff;"></asp:Label><br />
                                            <br />
                                            <asp:Label ID="lblExhauseted" runat="server" Style="border: none; font-size: medium; background-color: #f8f8ff;"></asp:Label>
                                            <%--<input type="text" id="lbltimer" style="border: none; font-size: small; background-color: #f8f8ff;" />--%>
                                        

                                        </td>
                                        <td></td>

                                    </tr>
                                </table>
                            </div>
                            <div class="modal-footer">
                                <asp:Button Text="Next" runat="server" ID="btnCreateStep2" CssClass="btn btn-primary btn-sm" OnClientClick="return abhaoptmob();" OnClick="btnAadharAbdmSubmit_Click" />
                                &nbsp; 
 <asp:Button Text="Cancel" runat="server" ID="Button3" CssClass="btn btn-primary btn-sm" OnClientClick="javascript:window.close()" OnClick="Button3_Click" />
                                <input type="hidden" id="hdncreateStep2" runat="server" />
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnCreateStep2" />
                    <asp:PostBackTrigger ControlID="Button3" />
                </Triggers>
            </asp:UpdatePanel>
        </asp:Panel>
    </div>
    <%--  ended STEP2 --%>

    <%-- step 3 --%>
    <div id="ModalPopup_createStep3" runat="server" class="modalBackground" visible="false">
        <asp:Panel ID="pnlcreateStep3" runat="server" Style="width: 60%; height: 40%; border-radius: 10px; margin-left: 30%" HorizontalAlign="Center" CssClass="modalPopup">
            <asp:UpdatePanel ID="UpdatePanel30" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header" style="background-color: #1b6599; color: white; border-top-left-radius: 10px; border-top-right-radius: 10px;">
                                <h6>ABHA Communication Mobile No</h6>
                                <asp:HiddenField ID="HiddenField8" runat="server" />
                            </div>
                            <div class="modal-body">
                                <table align="center" width="95%">
                                    <tr>
                                        <td>
                                            <label for="" class="form-label small">Communication Mobile No</label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtAdharLinkedMobile" runat="server" MaxLength="10" onkeypress="javascript:return allownumbers(event);" onpaste="return false" CssClass="form-label small" Height="35px" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="300px"></asp:TextBox></td>
                                        <td>
                                            <asp:Button ID="lnkNewLinkedOTP" runat="server" Font-Size="Medium" Font-Bold="true" Height="40px" Width="150px" BorderWidth="3px" Text="Resend OTP" Visible="false" OnClick="btnCreateStep3_Click"></asp:Button></td>
                                        <td></td>
                                    </tr>

                                </table>
                            </div>
                            <div class="modal-footer">
                                <asp:Button Text="Next" runat="server" ID="btnCreateStep3" CssClass="btn btn-primary btn-sm" OnClientClick="return commobvalidate();" OnClick="btnCreateStep3_Click" />
                                &nbsp; 
 <asp:Button Text="Cancel" runat="server" ID="Button6" CssClass="btn btn-primary btn-sm" OnClientClick="javascript:window.close()" OnClick="Button6_Click" />
                                <input type="hidden" id="hdncreatestep3" runat="server" />
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnCreateStep3" />
                    <asp:PostBackTrigger ControlID="Button6" />
                </Triggers>
            </asp:UpdatePanel>
            <div style="text-align: center;">
            </div>
        </asp:Panel>
    </div>
    <%-- step 3 ended --%>

    <%-- step 4 --%>
    <div id="ModalPopup_CreateStep4" runat="server" class="modalBackground" visible="false">
        <asp:Panel ID="pnlcreateStep4" runat="server" Style="width: 60%; height: 40%; margin-left: 30%" HorizontalAlign="Center" CssClass="modalPopup">
            <asp:UpdatePanel ID="UpdatePanel31" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header" style="background-color: #1b6599; color: white; border-top-left-radius: 10px; border-top-right-radius: 10px;">
                                <h6>ABHA Number Creation</h6>
                                <asp:HiddenField ID="HiddenField9" runat="server" />
                            </div>
                            <div class="modal-body">
                                <table align="center" width="95%">
                                    <tr>
                                        <td>
                                            <label for="" class="form-label small">OTP</label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtstep4OTP" runat="server" onkeypress="javascript:return allownumbers(event);" MaxLength="6" onpaste="return false" CssClass="form-label small" Height="35px" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="380px"></asp:TextBox></td>
                                        <td>
                                            <asp:Label ID="lblcount3" runat="server" Visible="false" Style="border: none; font-size: medium; background-color: #f8f8ff;"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <asp:LinkButton ID="btnstep4Resend" runat="server" Text="Resend OTP" Style="visibility: hidden" Font-Size="Medium" OnClick="btnstep4Resend_Click"></asp:LinkButton>
                                            <%--<input type="text" id="lbltimer3" style="border: none; font-size: small; background-color: #f8f8ff;" />--%>
                                            <asp:Label ID="lblExhauseted1" runat="server" Style="border: none; font-size: medium; background-color: #f8f8ff;"></asp:Label>
                                            <br />
                                            <br />
                                            <asp:Label ID="lbltimer3" runat="server" Style="border: none; font-size: small; background-color: #f8f8ff;"></asp:Label>

                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <div class="modal-footer">
                                <asp:Button Text="Next" runat="server" ID="btnCreateStep4" CssClass="btn btn-primary btn-sm" OnClientClick="return commobotpvalidate();" OnClick="btnCreateStep4_Click" />
                                &nbsp; 
 <asp:Button Text="Cancel" runat="server" ID="Button7" CssClass="btn btn-primary btn-sm" OnClientClick="javascript:window.close()" OnClick="Button7_Click" />
                                <input type="hidden" id="hdncreatestep4" runat="server" />
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnCreateStep4" />
                    <asp:PostBackTrigger ControlID="Button7" />
                </Triggers>
            </asp:UpdatePanel>
        </asp:Panel>
    </div>
    <%-- STEP 4 ENDED --%>

    <%--step 5  --%>
    <div id="ModalPopup_CreateStep5" runat="server" class="modalBackground" visible="false">
        <asp:Panel ID="pnlcreateStep5" runat="server" Style="width: 60%; height: 40%; border-radius: 10px; margin-left: 30%" HorizontalAlign="Center" CssClass="modalPopup">
            <asp:UpdatePanel ID="UpdatePanel32" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header" style="background-color: #1b6599; color: white; border-top-left-radius: 10px; border-top-right-radius: 10px;">
                                <h6>ABHA Number Creation</h6>
                                <asp:HiddenField ID="HiddenField10" runat="server" />
                            </div>
                            <div class="modal-body">
                                <table align="center" width="95%">
                                    <tr>
                                        <td>
                                            <label for="" class="form-label small">ABHA Address </label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtNewABHAAddress" MaxLength="18" runat="server" onkeypress="return onlyNumberKey(event)" onkeyup="return colorChange(event)" CssClass="form-label small" Height="35px" Style="font-size: medium;" Width="350px"></asp:TextBox>
                                        </td>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="left"><b>Suggestion :</b></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblSug" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="left"><b>Note :</b></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="left">
                                            <asp:Label ID="lblmin" runat="server" Text="1.Minimum length - 8 charaters"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="left">
                                            <asp:Label ID="lbmax" runat="server" Text="2.Maximum length - 18 charaters"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="left">
                                            <asp:Label ID="lblspl" runat="server" Text="3.Special charaters allowed - 1 dot (.) and/or 1 underscore (_)"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="left">
                                            <asp:Label ID="lblsplunder" runat="server" Text="4.Special charaters dot and underscore should be in between. Special charaters cannot be in the beginning or at the end"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="left">
                                            <asp:Label ID="lblapl" runat="server" Text="5.Alphanumeíic - only numbers, only letters or any combination of numbers and letters is allowed"></asp:Label></td>
                                    </tr>
                                </table>
                            </div>
                            <div class="modal-footer">
                                <asp:Button Text="Next" runat="server" ID="btnCreateStep5" CssClass="btn btn-primary btn-sm" autocomplete="off" OnClientClick="return handleClientClick();" OnClick="btnCreateStep5_Click" />
                                &nbsp; 
            <asp:Button Text="Cancel" runat="server" ID="Button5" CssClass="btn btn-primary btn-sm" OnClientClick="javascript:window.close()" OnClick="Button5_Click" />
                                <input type="hidden" id="hdncreatestep5" runat="server" />
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnCreateStep5" />
                    <asp:PostBackTrigger ControlID="Button5" />
                </Triggers>
            </asp:UpdatePanel>
        </asp:Panel>
    </div>
    <%--  step 5 ended --%>

    <%-- create Abha by Demographic --%>
    <div id="ModalPopup_demographicCreate" runat="server" class="modalBackground" visible="false">
        <asp:Panel ID="pnlCreateDemographic" runat="server" Style="width: 50%; height: 90%; margin-left: 30%" HorizontalAlign="Center" CssClass="modalPopup">
            <asp:UpdatePanel ID="UpdatePanel34" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header" style="background-color: #1b6599; color: white; border-top-left-radius: 10px; border-top-right-radius: 10px;">
                                <h6>ABHA Number Creation</h6>
                                <asp:HiddenField ID="HiddenField12" runat="server" />
                            </div>
                            <div class="modal-body">
                                <div>
                                    <table align="center" width="95%" cellpadding="10px">
                                        <tr>
                                            <td style="text-align: left">
                                                <label for="" class="form-label small">Aadhaar Number</label>
                                            </td>
                                            <td style="text-align: center">
                                                <asp:TextBox ID="txtDemoCreateAadhar" Enabled="false" runat="server" Height="25px" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="320px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: left">
                                                <label for="" class="form-label small">Name</label>
                                            </td>
                                            <td style="text-align: center">
                                                <asp:TextBox ID="txtcreateDemoName" runat="server" Height="25px" onpaste="return false" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="320px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: left">
                                                <label for="" class="form-label small">DOB</label>
                                            </td>
                                            <td style="text-align: center">

                                                <%--<asp:TextBox ID="txtCreateDemoDOB" placeholder="DD-MM-YYYY" runat="server" Height="25px" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="320px"></asp:TextBox>--%>
                                                <input id="txtCreateDemoDOB" runat="server" type="text" placeholder="DD-MM-YYYY" enableviewstate="true" readonly="readonly" maxlength="10" style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black; width: 320px; height: 25px" />

                                                <a id="anchor1x" onclick="cal2x.select(document.getElementById('<%=txtCreateDemoDOB.ClientID%>'),'anchor1x','dd-MM-yyyy'); return false;">
                                                    <img alt="" src="../images/calendar.jpg" /></a>
                                                <div id="testdiv2" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()' />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: left">
                                                <label for="" class="form-label small">Address</label>
                                            </td>
                                            <td style="text-align: center">
                                                <asp:TextBox ID="txtCreateDemoAddress" runat="server" Height="40px" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="320px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: left">
                                                <label for="" class="form-label small">PinCode</label>
                                            </td>
                                            <td style="text-align: center">
                                                <asp:TextBox ID="txtCreateDemoPIN" runat="server" MaxLength="6" onpaste="return false" onkeypress="return allownumbers(event)" Height="25px" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="320px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: left">
                                                <label for="" class="form-label small">Gender</label>
                                            </td>
                                            <td style="text-align: center">
                                                <asp:DropDownList ID="ddlCraeteDEmoGender" runat="server" Height="25px" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="320px">
                                                    <asp:ListItem Value="S">Select Gender</asp:ListItem>
                                                    <asp:ListItem Value="M">MALE</asp:ListItem>
                                                    <asp:ListItem Value="F">FEMALE</asp:ListItem>
                                                    <asp:ListItem Value="O">OTHERS</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: left">
                                                <%--<label for="" class="form-label small">Mobile NO</label>--%>
                                                <label for="" class="form-label small">Mobile Number</label>
                                            </td>
                                            <td style="text-align: center">
                                                <asp:TextBox ID="txtcreateDemoMobile" runat="server" onkeypress="return allownumbers(event)" onpaste="return false" MaxLength="10" Height="25px" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="320px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: left">
                                                <label for="" class="form-label small">State </label>
                                            </td>
                                            <td style="text-align: center">
                                                <asp:DropDownList ID="ddlcreateDemoState" runat="server" Height="35px" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="320px">
                                                    <asp:ListItem Value="33">TAMILNADU</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <tr>
                                                <td style="text-align: left">
                                                    <label for="" class="form-label small">District </label>
                                                </td>
                                                <td style="text-align: center">
                                                    <asp:DropDownList ID="ddlcreateDemoDist" runat="server" Height="25px" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="320px"></asp:DropDownList>
                                                </td>
                                            </tr>
                                    </table>
                                </div>
                                <br />
                                <div style="overflow-y: scroll; height: 380px">
                                    <table>
                                        <tr>

                                            <td>
                                                <asp:CheckBox Checked="true" ID="CheckBox8" runat="server" />

                                            </td>
                                            <td align="left" style="font-size: small">I am voluntarily sharing my Aadhaar Number / Virtual ID issued by the Unique Identification Authority of India (“UIDAI”), and my demographic information for the purpose of creating an Ayushman Bharat Health Account number (“ABHA number”) and Ayushman Bharat Health Account address (“ABHA Address”). I authorize NHA to use my Aadhaar number / Virtual ID for performing Aadhaar based authentication with UIDAI as per the provisions of the Aadhaar (Targeted Delivery of Financial and other Subsidies, Benefits and Services) Act, 2016 for the aforesaid purpose. I understand that UIDAI will share my e-KYC details, or response of “Yes” with NHA upon successful authentication.
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="CheckBox9" Checked="true" runat="server" /></td>
                                            <td align="left" style="font-size: small">I intend to create Ayushman Bharat Health Account Number (“ABHA number”) and Ayushman Bharat Health Account address (“ABHA Address”) using document other than Aadhaar. (Click here to proceed further)

                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox Checked="true" ID="CheckBox10" runat="server" /></td>
                                            <td align="left" style="font-size: small">I consent to usage of my ABHA address and ABHA number for linking of my legacy (past) government health records and those which will be generated during this encounter.
                                            </td>

                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox Checked="true" ID="CheckBox11" runat="server" /></td>
                                            <td align="left" style="font-size: small">I authorize the sharing of all my health records with healthcare provider(s) for the purpose of providing healthcare services to me during this encounter.

                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox Checked="true" ID="CheckBox12" runat="server" /></td>
                                            <td align="left" style="font-size: small">I consent to the anonymization and subsequent use of my government health records for public health purposes.


                                            </td>
                                        </tr>
                                        <tr>
                                            <td>&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; 
                                    <asp:CheckBox ID="CheckBox13" Checked="true" runat="server" /></td>
                                            <td align="left" style="font-size: small">I,
                                 <input style="width: 95%" id="txthospUser" type="text" maxlength="100" runat="server" />
                                                , confirm that I have duly informed and explained the beneficiary of the contents of consent for aforementioned purposes.


                                            </td>
                                        </tr>

                                        <tr>
                                            <td>&nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                                    <asp:CheckBox ID="CheckBox14" Checked="true" runat="server" /></td>
                                            <td align="left" style="font-size: small">I,
                                    <input style="width: 95%" id="txtdemopatient" type="text" maxlength="100" runat="server" />

                                                , have been explained about the consent as stated above and hereby provide my consent for the aforementioned purposes.

                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                            <div class="modal-footer">
                                <asp:Button Text="Next" runat="server" ID="btncreateDemographic" CssClass="btn btn-primary btn-sm" OnClientClick="return demograhicvalidate();" OnClick="btncreateDemographic_Click" />
                                &nbsp; 
 <asp:Button Text="Cancel" runat="server" ID="Button10" CssClass="btn btn-primary btn-sm" OnClientClick="javascript:window.close()" OnClick="Button10_Click" />
                                <input type="hidden" id="hdncreateDemographic" runat="server" />
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btncreateDemographic" />
                    <asp:PostBackTrigger ControlID="Button10" />
                </Triggers>
            </asp:UpdatePanel>
        </asp:Panel>
    </div>
    <%-- ended --%>


    <%-- ABHA CARD GENERATE --%>

    <div id="ModalPopup_AbhaCardDOwnload" runat="server" class="modalBackground" visible="false">
        <asp:Panel ID="pnlABHACard" runat="server" Style="width: 60%; height: auto; margin-left: 20%;" HorizontalAlign="Center" CssClass="modalPopup">
            <asp:UpdatePanel ID="UpdatePanel36" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header" style="background-color: #1b6599; color: white; border-top-left-radius: 10px; border-top-right-radius: 10px;">
                                <h6>ABHA Card Generate</h6>
                                <asp:HiddenField ID="HiddenField4" runat="server" />
                            </div>
                            <div class="modal-body">
                                <img alt="" src="" runat="server" id="imgABhACard" style="width: 100%; height: 250px;" />
                            </div>
                            <div class="modal-footer">
                                <asp:Button ID="btnABHACardGenerate" runat="server" CssClass="btn btn-primary btn-sm" OnClick="btnABHACardGenerate_Click" Text="Download ABHACard" />
                                <asp:Button ID="Button_closeABhaCArd" runat="server" Text="Close" CssClass="btn btn-primary btn-sm" OnClientClick="javascript:window.close()" OnClick="Button_closeABhaCArd_Click"></asp:Button>
                                <input type="hidden" id="Hidden4" runat="server" />
                            </div>
                        </div>
                    </div>

                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnABHACardGenerate" />
                    <asp:PostBackTrigger ControlID="Button_closeABhaCArd" />
                </Triggers>
            </asp:UpdatePanel>
        </asp:Panel>
    </div>
    <%--ABHA CARD GENERATE ended  --%>


    <%-- Validate ABHA Address  Continue --%>

    <%--<div id="ModalPopup_OTPoPTION" runat="server" visible="false">
        <asp:Panel ID="pnlABHAOtpOption" runat="server" Style="width:40%; height:30%;margin-left:30%" HorizontalAlign="Center" CssClass="modalPopup"> 
            <asp:UpdatePanel ID="UpdatePanel27" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="headerContent1 rdb12">
                        <asp:Label ID="Label6" runat="server" Text="ABHA  Verification"></asp:Label>
                        <asp:HiddenField ID="HiddenField5" runat="server" />

                    </div>
                    <br />
                    <div>

                        <table align="center" width="80%" cellpadding="10px">

                            <caption>
                                <br />
                                <tr>

                                    <td style="text-align: left">
                                        <asp:RadioButtonList ID="rbOTPOption" runat="server" RepeatDirection="vertical" Font-Size="Medium" Font-Bold="true" AutoPostBack="true">
                                            <asp:ListItem Value="AADHAR" Selected="True">OTP to be sent to Mobile number linked with Aadhaar</asp:ListItem>
                                            <asp:ListItem Value="ABHA">OTP to be sent to Mobile number linked with ABHA</asp:ListItem>
                                        </asp:RadioButtonList></td>
                                    <td></td>
                                </tr>

                            </caption>
                        </table>
                    </div>
                    <br />
                </ContentTemplate>
            </asp:UpdatePanel>
            <div style="text-align: center;">                
                <asp:Button ID="btnABHAOTPOption" runat="server" CssClass="btn btn-primary btn-sm" Font-Size="Medium"  Font-Bold="true" Height="40px" Width="150px"  BorderWidth="3px"  OnClick="btnABHAOTPOption_Click"  Text="Next" />
                <asp:Button ID="btn_close3" runat="server" Text="Cancel" CssClass="btn btn-primary btn-sm" Font-Size="Medium" Font-Bold="true" Height="40px" Width="150px" BorderWidth="3px" OnClientClick="javascript:window.close()" OnClick="btn_close3_Click"></asp:Button>
                <input type="hidden" id="Hidden2" runat="server" />
            </div>
            </asp:Panel>
        </div>--%>
    <%--ValidateABHA Address Continue ended  --%>


    <%-- Validate Mobile OTP --%>

    <div id="ModalPop_ValidateMobile" runat="server" class="modalBackground" visible="false">
        <asp:Panel ID="pnlValidateMobie" runat="server" Style="width: 40%; height: 40%; border-radius: 10px; margin-left: 30%" HorizontalAlign="Center" CssClass="modalPopup">
            <asp:UpdatePanel ID="UpdatePanel26" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header" style="background-color: #1b6599; color: white; border-top-left-radius: 10px; border-top-right-radius: 10px;">
                                <h6>ABHA  Verification</h6>
                                <asp:HiddenField ID="HiddenField3" runat="server" />
                            </div>
                            <div class="modal-body">
                                <table align="center" width="95%" cellpadding="10px">
                                    <caption>
                                        <tr>
                                            <td style="text-align: left">
                                                <label for="" class="form-label small">OTP</label>
                                            </td>
                                            <td style="text-align: left">
                                                <asp:TextBox ID="txtOTPValidate" runat="server" onkeypress="javascript:return allownumbers(event);" onpaste="return false" MaxLength="6" CssClass="form-label small" Height="35px" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="420px"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblcount2" runat="server" Visible="false" Style="border: none; font-size: medium; background-color: #f8f8ff;"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td></td>
                                            <td>
                                                <asp:LinkButton ID="btnResendOTP" runat="server" Style="visibility: hidden" Font-Size="Medium" OnClick="btnResendOTP_Click" Text="Resend OTP" />
                                                <%--<input type="text" id="lbltimer2" style="border:none;font-size:small;background-color:#f8f8ff; "  />--%>
                                                <asp:Label ID="lblExhauseted2" runat="server" Style="border: none; font-size: small; background-color: #f8f8ff;"></asp:Label>
                                                <br />
                                                <br />
                                                <asp:Label ID="lbltimer2" runat="server" Style="border: none; font-size: small; background-color: #f8f8ff;"></asp:Label>

                                            </td>
                                            <td></td>
                                        </tr>

                                    </caption>
                                </table>
                            </div>
                            <div class="modal-footer">
                                <asp:Button ID="btnvalidateOTPContinue" runat="server" CssClass="btn btn-primary btn-sm" OnClick="btnABHAAdressValidate_Click" OnClientClick="return abhaAadharotpvalidate();" Text="Next" />
                                <asp:Button ID="btn_close" runat="server" Text="Close" CssClass="btn btn-primary btn-sm" OnClientClick="javascript:window.close()" OnClick="btn_close_Click1"></asp:Button>
                                <input type="hidden" id="Hidden1" runat="server" />
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnvalidateOTPContinue" />
                    <asp:PostBackTrigger ControlID="btn_close" />
                </Triggers>
            </asp:UpdatePanel>
        </asp:Panel>
    </div>
    <%--Validate Mobile OTP ended  --%>


    <%--Validate OTP AadharNumber Start--%>
    <div id="ModalPop_ValidateAadharOTP" runat="server" class="modalBackground" visible="false">
        <asp:Panel ID="pnlValidateAadharOTP" runat="server" Style="width: 40%; height: 40%; border-radius: 10px; margin-left: 30%" HorizontalAlign="Center" CssClass="modalPopup">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header" style="background-color: #1b6599; color: white; border-top-left-radius: 10px; border-top-right-radius: 10px;">
                                <h6>ABHA  Verification</h6>
                                <asp:HiddenField ID="HiddenField5" runat="server" />
                            </div>
                            <div class="modal-body">
                                <table align="center" width="95%" cellpadding="10px">
                                    <caption>
                                        <tr>
                                            <td style="text-align: left">
                                                <label for="" class="form-label small">OTP</label>
                                            </td>
                                            <td style="text-align: left">
                                                <asp:TextBox ID="txtAadharOTPValidate" runat="server" onkeypress="javascript:return allownumbers(event);" onpaste="return false" MaxLength="6" CssClass="form-label small" Height="35px" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="420px"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblcount4" runat="server" Visible="false" Style="border: none; font-size: medium; background-color: #f8f8ff;"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td></td>
                                            <td>
                                                <asp:LinkButton ID="btnstep5Resend" runat="server" Style="visibility: hidden" Font-Size="Medium" OnClick="btnstep5Resend_Click" Text="Resend OTP" />
                                                <%--<input type="text" id="lbltimer2" style="border:none;font-size:small;background-color:#f8f8ff; "  />--%>
                                                <asp:LinkButton ID="lnkAbhaCreation" runat="server" Style="visibility: hidden" Font-Size="Medium" Text="Create ABHA" OnClientClick="divAadharshowhide(); return false;" />
                                                <%-- OnClick="lnkAbhaCreation_Click" --%>

                                                <asp:Label ID="lblExhauseted4" runat="server" Style="border: none; font-size: small; background-color: #f8f8ff; text-align: center;"></asp:Label>
                                                <br />
                                                <br />
                                                <asp:Label ID="lbltimer4" runat="server" Style="border: none; font-size: small; background-color: #f8f8ff;"></asp:Label>

                                            </td>
                                            <td></td>
                                        </tr>
                                    </caption>
                                </table>
                            </div>
                            <div class="modal-footer">
                                <asp:Button ID="btnvalidateAadharOTPContinue" runat="server" CssClass="btn btn-primary btn-sm" OnClick="btnvalidateAadharOTPContinue_Click" OnClientClick="return abhaaddressAadharotpvalidate();" Text="Next" />
                                <asp:Button ID="btn_close4" runat="server" Text="Close" CssClass="btn btn-primary btn-sm" OnClientClick="javascript:window.close()" OnClick="btn_close4_Click"></asp:Button>
                                <input type="hidden" id="Hidden2" runat="server" />
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnvalidateAadharOTPContinue" />
                    <asp:PostBackTrigger ControlID="btn_close4" />
                </Triggers>
            </asp:UpdatePanel>
        </asp:Panel>
    </div>
    <%--Validate OTP AadharNumber end--%>



    <%--Validate OTP Abha Address Start--%>
    <div id="ModalPop_ValidateAbhaAddOTP" runat="server" class="modalBackground" visible="false">
        <asp:Panel ID="pnlValidateAbhaAddOTP" runat="server" Style="width: 40%; height: 40%; border-radius: 10px; margin-left: 30%" HorizontalAlign="Center" CssClass="modalPopup">
            <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header" style="background-color: #1b6599; color: white; border-top-left-radius: 10px; border-top-right-radius: 10px;">
                                <h6>ABHA  Verification</h6>
                                <%--<asp:HiddenField ID="HiddenField7" runat="server" />--%>
                            </div>
                            <div class="modal-body">
                                <table align="center" width="95%" cellpadding="10px">
                                    <caption>
                                        <tr>
                                            <td style="text-align: left">
                                                <label for="" class="form-label small">OTP</label>
                                            </td>
                                            <td style="text-align: left">
                                                <asp:TextBox ID="txtAbhaAddOTPValidate" runat="server" onkeypress="javascript:return allownumbers(event);" onpaste="return false" MaxLength="6" CssClass="form-label small" Height="35px" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="420px"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblcount5" runat="server" Visible="false" Style="border: none; font-size: medium; background-color: #f8f8ff;"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td></td>
                                            <td>
                                                <asp:LinkButton ID="btnstep6Resend" runat="server" Style="visibility: hidden" Font-Size="Medium" OnClick="btnstep6Resend_Click" Text="Resend OTP" />
                                                <%--<input type="text" id="lbltimer2" style="border:none;font-size:small;background-color:#f8f8ff; "  />--%>
                                                <asp:Label ID="lblExhauseted3" runat="server" Style="border: none; font-size: small; background-color: #f8f8ff;"></asp:Label>
                                                <br />
                                                <br />
                                                <asp:Label ID="lbltimer5" runat="server" Style="border: none; font-size: small; background-color: #f8f8ff;"></asp:Label>

                                            </td>
                                            <td></td>
                                        </tr>

                                    </caption>
                                </table>
                            </div>
                            <div class="modal-footer">
                                <asp:Button ID="btnvalidateAbhaAddressOTPContinue" runat="server" CssClass="btn btn-primary btn-sm" OnClick="btnvalidateAbhaAddressOTPContinue_Click" OnClientClick="return abhaAddressotpvalidate();" Text="Next" />
                                <asp:Button ID="btn_close5" runat="server" Text="Close" CssClass="btn btn-primary btn-sm" OnClientClick="javascript:window.close()" OnClick="btn_close5_Click"></asp:Button>
                                <input type="hidden" id="Hidden3" runat="server" />
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnvalidateAbhaAddressOTPContinue" />
                    <asp:PostBackTrigger ControlID="btn_close5" />
                </Triggers>
            </asp:UpdatePanel>
        </asp:Panel>
    </div>

    <%--Validate OTP  Abha Address end--%>

    <%--Validate OTP Mobile Number Start--%>
    <div id="ModalPop_ValidateMobileOTP" runat="server" class="modalBackground" visible="false">
        <asp:Panel ID="pnlValidateMobileOTP" runat="server" Style="width: 40%; height: 40%; border-radius: 10px; margin-left: 30%" HorizontalAlign="Center" CssClass="modalPopup">
            <asp:UpdatePanel ID="UpdatePanel6" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header" style="background-color: #1b6599; color: white; border-top-left-radius: 10px; border-top-right-radius: 10px;">
                                <h6>ABHA  Verification</h6>
                                <%--<asp:HiddenField ID="HiddenField13" runat="server" />--%>
                            </div>
                            <div class="modal-body">
                                <table align="center" width="80%" cellpadding="10px">
                                    <caption>
                                        <tr>
                                            <td style="text-align: left">
                                                <label for="" class="form-label small">OTP</label>
                                            </td>
                                            <td style="text-align: left">
                                                <asp:TextBox ID="txtMobileNumberOTPValidate" runat="server" onkeypress="javascript:return allownumbers(event);" onpaste="return false" MaxLength="6" CssClass="form-label small" Height="35px" Style="border: 1px solid #cdcdcd; border-radius: 4px; font-size: medium; border-color: black;" Width="420px"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblcount6" runat="server" Visible="false" Style="border: none; font-size: medium; background-color: #f8f8ff;"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td></td>
                                            <td>
                                                <asp:LinkButton ID="btnstep7Resend" runat="server" Style="visibility: hidden" Font-Size="Medium" Text="Resend OTP" OnClick="btnstep7Resend_Click" />

                                                <asp:Label ID="lblExhauseted6" runat="server" Style="border: none; font-size: small; background-color: #f8f8ff; text-align: center;"></asp:Label>
                                                <br />
                                                <asp:Label ID="lbltimer6" runat="server" Style="border: none; font-size: small; background-color: #f8f8ff;"></asp:Label>

                                            </td>
                                            <td></td>
                                        </tr>

                                    </caption>
                                </table>
                            </div>
                            <div class="modal-footer">
                                <asp:Button ID="btnvalidateMobileNumberOTPContinue" runat="server" CssClass="btn btn-primary btn-sm" OnClientClick="return MobileNumberotpvalidate();" Text="Next" OnClick="btnvalidateMobileNumberOTPContinue_Click" />
                                <asp:Button ID="btn_close6" runat="server" Text="Close" CssClass="btn btn-primary btn-sm" OnClick="btn_close6_Click"></asp:Button>
                                <input type="hidden" id="Hidden6" runat="server" />
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnvalidateMobileNumberOTPContinue" />
                    <asp:PostBackTrigger ControlID="btn_close6" />
                </Triggers>
            </asp:UpdatePanel>
        </asp:Panel>
    </div>

    <%--Validate OTP Mobile Number end--%>







    <script type="text/javascript">
        function validate_checkbox(rdo) {
            all = document.getElementsByTagName("input");
            count = 0;
            for (i = 0; i < all.length; i++) {
                if (all[i].type == "checkbox") {
                    if (all[i].checked == true) {
                        count++;
                    }
                }
            }
            if (count > 1) {
                for (i = 0; i < all.length; i++) {
                    if (all[i].type == "checkbox") {
                        all[i].checked = false;
                    }
                }
            }
            if (count != 0) {
                rdo.checked = true;
            }
        }
    </script>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <br />
    <br />
    <br />
    <br />
</asp:Content>
