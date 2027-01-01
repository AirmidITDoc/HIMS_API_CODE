using HIMS.Core.Domain.Common;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.Administration;
using HIMS.Data.DTO.OPPatient;
using HIMS.Data.Models;
using HIMS.Services.Administration;
using HIMS.Services.Common;
using HIMS.Services.Report;
using HIMS.Services.Utilities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using PdfSharpCore.Pdf;
using PdfSharpCore.Pdf.IO;
using QRCoder;
using System;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.RegularExpressions;
using WkHtmlToPdfDotNet;
using WkHtmlToPdfDotNet.Contracts;



namespace HIMS.Services.Utilities
{
    public class PdfUtility : IPdfUtility
    {
        private readonly Data.Models.HIMSDbContext _context;
        private readonly IConverter converter;
        //public readonly IConfiguration _configuration;
        //private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        //public readonly IPdfUtility _pdfUtility;


        public PdfUtility(HIMSDbContext HIMSDbContext, IConverter _converter)
        {
            _context = HIMSDbContext;
            converter = _converter;
            // _configuration = configuration;
            //_hostingEnvironment = (Microsoft.AspNetCore.Hosting.IHostingEnvironment?)hostingEnvironment;
            //_pdfUtility = pdfUtility;

        }

        //public string GetHeader(string filePath, string basePath, long HospitalId = 0)
        //{
        //    string htmlHeader = System.IO.File.ReadAllText(filePath);
        //    HospitalMaster objHospital = _context.HospitalMasters.Find(Convert.ToInt64(1));
        //    //HospitalMaster objHospital = _context.HospitalMasters.Where(x => x.HospitalId == 1).FirstOrDefault();
        //    htmlHeader = htmlHeader.Replace("{{HospitalName}}", objHospital?.HospitalName ?? "");
        //    htmlHeader = htmlHeader.Replace("{{Address}}", objHospital?.HospitalAddress ?? "");
        //    htmlHeader = htmlHeader.Replace("{{City}}", objHospital?.City ?? "");
        //    htmlHeader = htmlHeader.Replace("{{Pin}}", objHospital?.Pin ?? "");
        //    htmlHeader = htmlHeader.Replace("{{Phone}}", objHospital?.Phone ?? "");
        //    htmlHeader = htmlHeader.Replace("{{Display}}", (objHospital?.HospitalId ?? 0) > 0 ? "visible" : "hidden");
        //    return htmlHeader.Replace("{{BaseUrl}}", basePath.Trim('/'));
        //}


        //public string GetHeader(string filePath, long HospitalId = 0)
        //{
        //    string htmlHeader = System.IO.File.ReadAllText(filePath);
        //    HospitalMaster objHospital = _context.HospitalMasters.Find(Convert.ToInt64(1));
        //    var logo = _context.FileMasters.FirstOrDefault(x => x.RefType == 7 && x.RefId == objHospital.HospitalId && x.IsDelete == false);
        //    htmlHeader = htmlHeader.Replace("{{HospitalName}}", objHospital?.HospitalName ?? "");
        //    htmlHeader = htmlHeader.Replace("{{Address}}", objHospital?.HospitalAddress ?? "");
        //    htmlHeader = htmlHeader.Replace("{{City}}", objHospital?.City ?? "");
        //    htmlHeader = htmlHeader.Replace("{{Pin}}", objHospital?.Pin ?? "");
        //    htmlHeader = htmlHeader.Replace("{{Phone}}", objHospital?.Phone ?? "");
        //    htmlHeader = htmlHeader.Replace("{{HospitalHeaderLine}}", objHospital?.HospitalHeaderLine ?? "");
        //    htmlHeader = htmlHeader.Replace("{{EmailID}}", objHospital?.EmailId ?? "");
        //    htmlHeader = htmlHeader.Replace("{{WebSiteInfo}}", objHospital?.WebSiteInfo ?? "");


        //    var HospitalLogo = GetBase64FromFolder("Hospital\\Logo", logo.DocSavedName);
        //    htmlHeader = htmlHeader.Replace("{{logo}}", HospitalLogo);
        //    //RS
        //    //string logoFileName = (objHospital?.Header ?? "").ConvertToString();
        //    //string logoFileName = logo.ConvertToString();

        //    //var HospitalLogo = string.IsNullOrWhiteSpace(logoFileName) ? "" : GetBase64FromFolder("Hospital\\Logo", logo.DocSavedName);

        //    //htmlHeader = htmlHeader.Replace("{{Header}}", HospitalLogo);

        //    return htmlHeader.Replace("{{Display}}", (objHospital?.HospitalId ?? 0) > 0 ? "visible" : "hidden");
        //}



        //public string GetHeader(string filePath, long HospitalId = 0)
        //{
        //    string htmlHeader = System.IO.File.ReadAllText(filePath);
        //    HospitalMaster objHospital = _context.HospitalMasters.Find(Convert.ToInt64(1));
        //    var logo = _context.FileMasters.FirstOrDefault(x => x.RefType == 7 && x.RefId == objHospital.HospitalId && x.IsDelete == false);
        //    var logo2 = _context.FileMasters.FirstOrDefault(x => x.RefType == 10 && x.RefId == objHospital.HospitalId && x.IsDelete == false);

        //    htmlHeader = htmlHeader.Replace("{{HospitalName}}", objHospital?.HospitalName ?? "");
        //    htmlHeader = htmlHeader.Replace("{{Address}}", objHospital?.HospitalAddress ?? "");
        //    htmlHeader = htmlHeader.Replace("{{City}}", objHospital?.City ?? "");
        //    htmlHeader = htmlHeader.Replace("{{Pin}}", objHospital?.Pin ?? "");
        //    htmlHeader = htmlHeader.Replace("{{Phone}}", objHospital?.Phone ?? "");
        //    htmlHeader = htmlHeader.Replace("{{HospitalHeaderLine}}", objHospital?.HospitalHeaderLine ?? "");
        //    htmlHeader = htmlHeader.Replace("{{EmailID}}", objHospital?.EmailId ?? "");
        //    htmlHeader = htmlHeader.Replace("{{WebSiteInfo}}", objHospital?.WebSiteInfo ?? "");
        //    bool hasHospitalShortName = !string.IsNullOrWhiteSpace(objHospital?.HospitalShortName);

        //    htmlHeader = htmlHeader
        //        .Replace("{{HospitalShortName}}", objHospital?.HospitalShortName ?? "")
        //        .Replace("{{chkHospitalShortNameFlag}}", hasHospitalShortName ? "table-row" : "none");



        //    var HospitalLogo = logo != null ? GetBase64FromFolder("Hospital\\Logo", logo.DocSavedName) : "";
        //    var HospitalLogo2 = logo2 != null ? GetBase64FromFolder("NABHLogo\\NABH", logo2.DocSavedName) : "";

        //    htmlHeader = htmlHeader.Replace("{{logo}}", HospitalLogo);

        //    htmlHeader = htmlHeader.Replace("{{logo2}}", HospitalLogo2);
        //    htmlHeader = htmlHeader.Replace("{{chklogo2flag}}", logo2 != null ? "block" : "none");


        //    return htmlHeader.Replace("{{Display}}", (objHospital?.HospitalId ?? 0) > 0 ? "visible" : "hidden"
        //    );
        //}

        //Original Code

        //public string GetHeaderWithImage(string filePath, long HospitalId = 0)
        //{
        //    string htmlHeader = System.IO.File.ReadAllText(filePath);
        //    HospitalMaster objHospital = _context.HospitalMasters.Find(Convert.ToInt64(1));
        //    var logo = _context.FileMasters.FirstOrDefault(x => x.RefType == 7 && x.RefId == objHospital.HospitalId && x.IsDelete == false);
        //    var logo2 = _context.FileMasters.FirstOrDefault(x => x.RefType == 10 && x.RefId == objHospital.HospitalId && x.IsDelete == false);
        //    var infoImg = _context.FileMasters.FirstOrDefault(x => x.RefType == 11 && x.RefId == objHospital.HospitalId && x.IsDelete == false);

        //    var HospitalLogo = logo != null ? GetBase64FromFolder("Hospital\\Logo", logo.DocSavedName) : "";
        //    var HospitalLogo2 = logo2 != null ? GetBase64FromFolder("NABHLogo\\NABH", logo2.DocSavedName) : "";
        //    var hospitalInfo = infoImg != null ? GetBase64FromFolder("Upload\\Img_Upload", infoImg.DocSavedName) : "";

        //    htmlHeader = htmlHeader.Replace("{{logo}}", HospitalLogo);
        //    htmlHeader = htmlHeader.Replace("{{logo2}}", HospitalLogo2);
        //    htmlHeader = htmlHeader.Replace("{{hospitalinfo}}", hospitalInfo);

        //    return htmlHeader.Replace("{{Display}}", (objHospital?.HospitalId ?? 0) > 0 ? "visible" : "hidden"
        //    );
        //}

        // My Code
        public string GetHeaderWithImage(string filePath, long HospitalId = 0)
        {
            string htmlHeader = System.IO.File.ReadAllText(filePath);
            HospitalMaster objHospital = _context.HospitalMasters.Find(Convert.ToInt64(1));
            var logo = _context.FileMasters.FirstOrDefault(x => x.RefType == 7 && x.RefId == objHospital.HospitalId && x.IsDelete == false);
            var logo2 = _context.FileMasters.FirstOrDefault(x => x.RefType == 10 && x.RefId == objHospital.HospitalId && x.IsDelete == false);
            var infoImg = _context.FileMasters.FirstOrDefault(x => x.RefType == 11 && x.RefId == objHospital.HospitalId && x.IsDelete == false);

            var HospitalLogo = logo != null ? GetBase64FromFolder("Hospital_Logo", logo.DocSavedName) : "";
            var HospitalLogo2 = logo2 != null ? GetBase64FromFolder("NABHLogo\\NABH", logo2.DocSavedName) : "";
            var hospitalInfo = infoImg != null ? GetBase64FromFolder("Upload\\Img_Upload", infoImg.DocSavedName) : "";

            htmlHeader = htmlHeader.Replace("{{logo}}", HospitalLogo);
            htmlHeader = htmlHeader.Replace("{{logo2}}", HospitalLogo2);
            htmlHeader = htmlHeader.Replace("{{hospitalinfo}}", hospitalInfo);

            return htmlHeader.Replace("{{Display}}", (objHospital?.HospitalId ?? 0) > 0 ? "visible" : "hidden"
            );
        }



        //public string GetHeader(string filePath, long hospitalId = 1)
        //{
        //    if (hospitalId <= 0) hospitalId = 1;
        //    string htmlHeader = System.IO.File.ReadAllText(filePath);
        //    HospitalMaster objHospital = _context.HospitalMasters.Find(hospitalId);


        //    //var chklogo = _context.FileMasters.FirstOrDefault(x => x.RefType == 7 && x.RefId == objHospital.HospitalId && x.IsDelete == false);
        //    //var chklogo2 = _context.FileMasters.FirstOrDefault(x => x.RefType == 10 && x.RefId == objHospital.HospitalId && x.IsDelete == false);
        //    //var chkinfoImg = _context.FileMasters.FirstOrDefault(x => x.RefType == 11 && x.RefId == objHospital.HospitalId && x.IsDelete == false);

        //    //var vIsHeaderOption = _context.HospitalMasters.FirstOrDefault(x => x.HospitalId == objHospital.HospitalId);

        //    if (objHospital.IsHeaderOption == 1)//With logo and hopital info 
        //    {  
        //        var logo = _context.FileMasters.FirstOrDefault(x => x.RefType == 7 && x.RefId == objHospital.HospitalId && x.IsDelete == false);
        //        var logo2 = _context.FileMasters.FirstOrDefault(x => x.RefType == 10 && x.RefId == objHospital.HospitalId && x.IsDelete == false);

        //        htmlHeader = htmlHeader.Replace("{{HospitalName}}", objHospital?.HospitalName ?? "");
        //        htmlHeader = htmlHeader.Replace("{{Address}}", objHospital?.HospitalAddress ?? "");
        //        htmlHeader = htmlHeader.Replace("{{City}}", objHospital?.City ?? "");
        //        htmlHeader = htmlHeader.Replace("{{Pin}}", objHospital?.Pin ?? "");
        //        htmlHeader = htmlHeader.Replace("{{Phone}}", objHospital?.Phone ?? "");
        //        htmlHeader = htmlHeader.Replace("{{HospitalHeaderLine}}", objHospital?.HospitalHeaderLine ?? "");
        //        htmlHeader = htmlHeader.Replace("{{EmailID}}", objHospital?.EmailId ?? "");
        //        htmlHeader = htmlHeader.Replace("{{WebSiteInfo}}", objHospital?.WebSiteInfo ?? "");
        //        bool hasHospitalShortName = !string.IsNullOrWhiteSpace(objHospital?.HospitalShortName);

        //        htmlHeader = htmlHeader
        //            .Replace("{{HospitalShortName}}", objHospital?.HospitalShortName ?? "")
        //            .Replace("{{chkHospitalShortNameFlag}}", hasHospitalShortName ? "table-row" : "none");

        //        var HospitalLogo = logo != null ? GetBase64FromFolder("Hospital\\Logo", logo.DocSavedName) : "";
        //        var HospitalLogo2 = logo2 != null ? GetBase64FromFolder("NABHLogo\\NABH", logo2.DocSavedName) : "";


        //        htmlHeader = htmlHeader.Replace("{{logo}}", HospitalLogo);
        //        htmlHeader = htmlHeader.Replace("{{logo2}}", HospitalLogo2);
        //        htmlHeader = htmlHeader.Replace("{{chklogo2flag}}", logo2 != null ? "block" : "none");
        //    }
        //    else if (objHospital.IsHeaderOption == 2)// With Hospital Image  
        //    {
        //        var infoImg = _context.FileMasters.FirstOrDefault(x => x.RefType == 11 && x.RefId == objHospital.HospitalId && x.IsDelete == false);
        //        var hospitalInfo = infoImg != null ? GetBase64FromFolder("Upload\\Img_Upload", infoImg.DocSavedName) : "";
        //        htmlHeader = htmlHeader.Replace("{{hospitalinfo}}", hospitalInfo);
        //    }

        //    else if (objHospital.IsHeaderOption == 3)// With  Template (Need to add Template Code) 
        //    {
        //        //var infoImg = _context.FileMasters.FirstOrDefault(x => x.RefType == 11 && x.RefId == objHospital.HospitalId && x.IsDelete == false);
        //        //var hospitalInfo = infoImg != null ? GetBase64FromFolder("Upload\\Img_Upload", infoImg.DocSavedName) : "";
        //        //htmlHeader = htmlHeader.Replace("{{hospitalinfo}}", hospitalInfo);


        //        var html = objHospital.Header;
        //        htmlHeader = htmlHeader.Replace("{{hospitalTemplate}}", html);

        //        var logo = _context.FileMasters.FirstOrDefault(x => x.RefType == 7 && x.RefId == objHospital.HospitalId && x.IsDelete == false);
        //        var logo2 = _context.FileMasters.FirstOrDefault(x => x.RefType == 10 && x.RefId == objHospital.HospitalId && x.IsDelete == false);
        //        htmlHeader = htmlHeader.Replace("{{HospitalName}}", objHospital?.HospitalName ?? "");
        //        htmlHeader = htmlHeader.Replace("{{Address}}", objHospital?.HospitalAddress ?? "");
        //        htmlHeader = htmlHeader.Replace("{{City}}", objHospital?.City ?? "");
        //        htmlHeader = htmlHeader.Replace("{{Pin}}", objHospital?.Pin ?? "");
        //        htmlHeader = htmlHeader.Replace("{{Phone}}", objHospital?.Phone ?? "");
        //        htmlHeader = htmlHeader.Replace("{{HospitalHeaderLine}}", objHospital?.HospitalHeaderLine ?? "");
        //        htmlHeader = htmlHeader.Replace("{{EmailID}}", objHospital?.EmailId ?? "");
        //        htmlHeader = htmlHeader.Replace("{{WebSiteInfo}}", objHospital?.WebSiteInfo ?? "");
        //        bool hasHospitalShortName = !string.IsNullOrWhiteSpace(objHospital?.HospitalShortName);

        //        htmlHeader = htmlHeader
        //            .Replace("{{HospitalShortName}}", objHospital?.HospitalShortName ?? "")
        //            .Replace("{{chkHospitalShortNameFlag}}", hasHospitalShortName ? "table-row" : "none");
        //        var HospitalLogo = logo != null ? GetBase64FromFolder("Hospital\\Logo", logo.DocSavedName) : "";
        //        var HospitalLogo2 = logo2 != null ? GetBase64FromFolder("NABHLogo\\NABH", logo2.DocSavedName) : "";

        //        htmlHeader = htmlHeader.Replace("{{logo}}", HospitalLogo);
        //        htmlHeader = htmlHeader.Replace("{{logo2}}", HospitalLogo2);

        //    }

        //    htmlHeader = htmlHeader.Replace("{{TextHeaderDisplay}}", (objHospital.IsHeaderOption == 1) ? "table-row" : "none");
        //    htmlHeader = htmlHeader.Replace("{{ImageHeaderDisplay}}", (objHospital.IsHeaderOption == 2) ? "table-row" : "none");
        //    htmlHeader = htmlHeader.Replace("{{TemplateHeaderDisplay}}", (objHospital.IsHeaderOption == 3) ? "table-row" : "none");
        //    //htmlHeader = htmlHeader.Replace("{{TextHeaderDisplay}}", (chkinfoImg != null && chklogo != null && chklogo2 != null) ? "table-row" : "none");
        //    return htmlHeader;
        //}

        // Original Code
        //public string GetHeader(string filePath, long hospitalId = 1)
        //{
        //    try
        //    {

        //        hospitalId = hospitalId <= 0 ? 1 : hospitalId;

        //        var hospital = _context.HospitalMasters.Find(hospitalId);
        //        if (hospital == null) return string.Empty;

        //        string html = File.ReadAllText(filePath);
        //        //if (string.IsNullOrWhiteSpace(html))
        //        //    throw new Exception($"GetHeader: Template file is empty. Path: {filePath}");

        //        // Fetch all required files in ONE DB call
        //        var files = _context.FileMasters.Where(x => x.RefId == hospital.HospitalId && x.IsDelete == false && (x.RefType == 7 || x.RefType == 10 || x.RefType == 11)).ToList();

        //        var logo = files.FirstOrDefault(x => x.RefType == 7);
        //        var logo2 = files.FirstOrDefault(x => x.RefType == 10);
        //        var infoImg = files.FirstOrDefault(x => x.RefType == 11);

        //        // Common replacements (used in multiple options)
        //        var replacements = new Dictionary<string, string>
        //        {
        //            ["{{HospitalName}}"] = hospital.HospitalName ?? "",
        //            ["{{Address}}"] = hospital.HospitalAddress ?? "",
        //            ["{{City}}"] = hospital.City ?? "",
        //            ["{{Pin}}"] = hospital.Pin ?? "",
        //            ["{{Phone}}"] = hospital.Phone ?? "",
        //            ["{{HospitalHeaderLine}}"] = hospital.HospitalHeaderLine ?? "",
        //            ["{{EmailID}}"] = hospital.EmailId ?? "",
        //            ["{{WebSiteInfo}}"] = hospital.WebSiteInfo ?? "",
        //            ["{{HospitalShortName}}"] = hospital.HospitalShortName ?? "",
        //            ["{{chkHospitalShortNameFlag}}"] = !string.IsNullOrWhiteSpace(hospital.HospitalShortName) ? "table-row" : "none"
        //        };
        //        string DestinationPath = string.Empty; //_Sales.GetFilePath();
        //        if (string.IsNullOrWhiteSpace(DestinationPath))
        //            DestinationPath = $"file:///{(AppSettings.Settings.StorageBaseUrl.Trim('\\') + "\\").Replace("\\", "/")}";

        //        switch (hospital.IsHeaderOption)
        //        {
        //            case 1: // Logo + Info
        //            case 3: // Template (shares most logic)
        //                {
        //                    if (hospital.IsHeaderOption == 3)
        //                    {
        //                        replacements["{{hospitalTemplate}}"] = hospital.Header ?? "";
        //                    }

        //                    //string hospitalLogo = logo != null ? GetBase64FromFolder("Hospital\\Logo", logo.DocSavedName) : "";
        //                    //string hospitalLogo2 = logo2 != null ? GetBase64FromFolder("NABHLogo\\NABH", logo2.DocSavedName) : "";

        //                    //if (logo != null && !File.Exists(Path.Combine(AppSettings.Settings.StorageBaseUrl, "Hospital", "Logo", logo.DocSavedName)))
        //                    //    throw new Exception($"Hospital logo file not found: {logo.DocSavedName}");

        //                    //if (logo2 != null && !File.Exists(Path.Combine(AppSettings.Settings.StorageBaseUrl, "NABHLogo", "NABH", logo2.DocSavedName)))
        //                    //    throw new Exception($"NABH logo file not found: {logo2.DocSavedName}");

        //                    string hospitalLogo = logo != null ? $"{DestinationPath}Hospital/Logo/{logo.DocSavedName}" : "";
        //                    string hospitalLogo2 = logo2 != null ? $"{DestinationPath}NABHLogo/NABH/{logo2.DocSavedName}" : "";
        //                    replacements["{{logo}}"] = hospitalLogo;
        //                    replacements["{{logo2}}"] = hospitalLogo2;
        //                    replacements["{{chklogo2flag}}"] = logo2 != null ? "block" : "none";

        //                    break;
        //                }

        //            case 2: // Image header
        //                {
        //                    //if (infoImg != null && !File.Exists(Path.Combine(AppSettings.Settings.StorageBaseUrl, "Upload", "Img_Upload", infoImg.DocSavedName)))
        //                    //    throw new Exception($"Header image file not found: {infoImg.DocSavedName}");
        //                    string hospitalInfo = infoImg != null ? $"{DestinationPath}Upload/Img_Upload/{infoImg.DocSavedName}" : "";

        //                    replacements["{{hospitalinfo}}"] = hospitalInfo;
        //                    break;
        //                }
        //        }

        //        // Apply all replacements efficiently
        //        foreach (var item in replacements)
        //        {
        //            html = html.Replace(item.Key, item.Value);
        //        }
        //        foreach (var item in replacements)
        //        {
        //            html = html.Replace(item.Key, item.Value);
        //        }

        //        // Final visibility flags
        //        html = html
        //                .Replace("{{TextHeaderDisplay}}", hospital.IsHeaderOption == 1 ? "table-row" : "none")
        //                .Replace("{{ImageHeaderDisplay}}", hospital.IsHeaderOption == 2 ? "table-row" : "none")
        //                .Replace("{{TemplateHeaderDisplay}}", hospital.IsHeaderOption == 3 ? "table-row" : "none");

        //        return html;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }

        //}


        //Shilpa Code
        public string GetHeader(string filePath, long hospitalId = 1)
        {
            try
            {
                hospitalId = hospitalId <= 0 ? 1 : hospitalId;
                var hospital = _context.HospitalMasters.Find(hospitalId);
                if (hospital == null) return string.Empty;
                string html = File.ReadAllText(filePath);
                //if (string.IsNullOrWhiteSpace(html))
                //    throw new Exception($"GetHeader: Template file is empty. Path: {filePath}");
                // Fetch all required files in ONE DB call
                var files = _context.FileMasters.Where(x => x.RefId == hospital.HospitalId && x.IsDelete == false && (x.RefType == 7 || x.RefType == 10 || x.RefType == 11)).ToList();
                var logo = files.FirstOrDefault(x => x.RefType == 7);
                var logo2 = files.FirstOrDefault(x => x.RefType == 10);
                var infoImg = files.FirstOrDefault(x => x.RefType == 11);
                // Common replacements (used in multiple options)
                var replacements = new Dictionary<string, string>
                {
                    ["{{HospitalName}}"] = hospital.HospitalName ?? "",
                    ["{{Address}}"] = hospital.HospitalAddress ?? "",
                    ["{{City}}"] = hospital.City ?? "",
                    ["{{Pin}}"] = hospital.Pin ?? "",
                    ["{{Phone}}"] = hospital.Phone ?? "",
                    ["{{HospitalHeaderLine}}"] = hospital.HospitalHeaderLine ?? "",
                    ["{{EmailID}}"] = hospital.EmailId ?? "",
                    ["{{WebSiteInfo}}"] = hospital.WebSiteInfo ?? "",
                    ["{{HospitalShortName}}"] = hospital.HospitalShortName ?? "",
                    ["{{chkHospitalShortNameFlag}}"] = !string.IsNullOrWhiteSpace(hospital.HospitalShortName) ? "table-row" : "none"
                };
                // Normalize StorageBaseUrl so it works correctly as a file:// URL on both Windows and Linux
                string DestinationPath = string.Empty; //_Sales.GetFilePath();
                if (string.IsNullOrWhiteSpace(DestinationPath))
                {
                    string normalizedBase = AppSettings.Settings.StorageBaseUrl.Replace('\\', '/').Trim('/');
                    DestinationPath = $"file:///{normalizedBase}/";
                }
                switch (hospital.IsHeaderOption)
                {
                    case 1: // Logo + Info
                    case 3: // Template (shares most logic)
                        {
                            if (hospital.IsHeaderOption == 3)
                            {
                                replacements["{{hospitalTemplate}}"] = hospital.Header ?? "";
                            }
                            //string hospitalLogo = logo != null ? GetBase64FromFolder("Hospital\\Logo", logo.DocSavedName) : "";
                            //string hospitalLogo2 = logo2 != null ? GetBase64FromFolder("NABHLogo\\NABH", logo2.DocSavedName) : "";
                            //if (logo != null && !File.Exists(Path.Combine(AppSettings.Settings.StorageBaseUrl, "Hospital", "Logo", logo.DocSavedName)))
                            //    throw new Exception($"Hospital logo file not found: {logo.DocSavedName}");
                            //if (logo2 != null && !File.Exists(Path.Combine(AppSettings.Settings.StorageBaseUrl, "NABHLogo", "NABH", logo2.DocSavedName)))
                            //    throw new Exception($"NABH logo file not found: {logo2.DocSavedName}");
                            string hospitalLogo = logo != null ? $"{DestinationPath}Hospital_Logo/{logo.DocSavedName}" : "";
                            string hospitalLogo2 = logo2 != null ? $"{DestinationPath}NABHLogo/NABH/{logo2.DocSavedName}" : "";
                            replacements["{{logo}}"] = hospitalLogo;
                            replacements["{{logo2}}"] = hospitalLogo2;
                            replacements["{{chklogo2flag}}"] = logo2 != null ? "block" : "none";
                            break;
                        }
                    case 2: // Image header
                        {
                            //if (infoImg != null && !File.Exists(Path.Combine(AppSettings.Settings.StorageBaseUrl, "Upload", "Img_Upload", infoImg.DocSavedName)))
                            //    throw new Exception($"Header image file not found: {infoImg.DocSavedName}");
                            string hospitalInfo = infoImg != null ? $"{DestinationPath}Upload/Img_Upload/{infoImg.DocSavedName}" : "";
                            replacements["{{hospitalinfo}}"] = hospitalInfo;
                            break;
                        }
                }
                // Apply all replacements
                foreach (var item in replacements)
                {
                    html = html.Replace(item.Key, item.Value);
                }

               // for Testing the template logo
                //foreach (var item in replacements)
                //{
                //    html = html.Replace(item.Key, item.Value);
                //}

                // Final visibility flags
                html = html
                        .Replace("{{TextHeaderDisplay}}", hospital.IsHeaderOption == 1 ? "table-row" : "none")
                        .Replace("{{ImageHeaderDisplay}}", hospital.IsHeaderOption == 2 ? "table-row" : "none")
                        .Replace("{{TemplateHeaderDisplay}}", hospital.IsHeaderOption == 3 ? "table-row" : "none");
                return html;
            }
            catch (Exception ex)
            {
                throw;
            }
        }



        public string GetPatientHeader(ReportRequestModel model, string filePath)
        {
            string htmlHeader = System.IO.File.ReadAllText(filePath);

            var dt = GetDataBySp(model, "m_rptDischargeSummaryPrint_New");

            htmlHeader = htmlHeader.Replace("{{TemplateHeader}}", dt.GetColValue("TemplateHeader"));

            htmlHeader = htmlHeader.Replace("{{PatientName}}", dt.GetColValue("PatientName"));
            htmlHeader = htmlHeader.Replace("{{IPDNo}}", dt.GetColValue("IPDNo"));
            htmlHeader = htmlHeader.Replace("{{RegNo}}", dt.GetColValue("RegNo"));
            htmlHeader = htmlHeader.Replace("{{AgeYear}}", dt.GetColValue("AgeYear"));
            htmlHeader = htmlHeader.Replace("{{AgeMonth}}", dt.GetColValue("AgeMonth"));
            htmlHeader = htmlHeader.Replace("{{AgeDay}}", dt.GetColValue("AgeDay"));
            htmlHeader = htmlHeader.Replace("{{GenderName}}", dt.GetColValue("GenderName"));
            htmlHeader = htmlHeader.Replace("{{PatientName}}", dt.GetColValue("PatientName"));
            htmlHeader = htmlHeader.Replace("{{GenderName}}", dt.GetColValue("GenderName"));
            htmlHeader = htmlHeader.Replace("{{AgeMonth}}", dt.GetColValue("AgeMonth"));
            htmlHeader = htmlHeader.Replace("{{AgeDay}}", dt.GetColValue("AgeDay"));
            htmlHeader = htmlHeader.Replace("{{DoctorName}}", dt.GetColValue("DoctorName"));
            htmlHeader = htmlHeader.Replace("{{RoomName}}", dt.GetColValue("RoomName"));
            htmlHeader = htmlHeader.Replace("{{BedName}}", dt.GetColValue("BedName"));
            htmlHeader = htmlHeader.Replace("{{DepartmentName}}", dt.GetColValue("DepartmentName"));
            htmlHeader = htmlHeader.Replace("{{PatientType}}", dt.GetColValue("PatientType"));
            htmlHeader = htmlHeader.Replace("{{RefDoctorName}}", dt.GetColValue("RefDoctorName"));
            htmlHeader = htmlHeader.Replace("{{CompanyName}}", dt.GetColValue("CompanyName"));
            htmlHeader = htmlHeader.Replace("{{RelativeName}}", dt.GetColValue("RelativeName"));
            htmlHeader = htmlHeader.Replace("{{PhoneNo}}", dt.GetColValue("PhoneNo"));
            htmlHeader = htmlHeader.Replace("{{RelationshipName}}", dt.GetColValue("RelationshipName"));
            htmlHeader = htmlHeader.Replace("{{Address}}", dt.GetColValue("Address"));
            htmlHeader = htmlHeader.Replace("{{DischargeTypeName}}", dt.GetColValue("DischargeTypeName"));
           



            htmlHeader = htmlHeader.Replace("{{DischargeTime}}", dt.GetColValue("DischargeTime").ConvertToDateString("dd/MM/yyyy | hh:mm tt"));
            htmlHeader = htmlHeader.Replace("{{AdmissionTime}}", dt.GetColValue("AdmissionTime").ConvertToDateString("dd/MM/yyyy | hh:mm tt"));
            htmlHeader = htmlHeader.Replace("{{Followupdate}}", dt.GetColValue("Followupdate").ConvertToDateString("dd/MM/yyyy | hh:mm tt"));
            htmlHeader = htmlHeader.Replace("{{DischargeSummaryTime}}", dt.GetColValue("DischargeSummaryTime").ConvertToDateString("dd/MM/yyyy | hh:mm tt"));


            return htmlHeader;

        }



        public string GetHeaderfromtemplate(ReportRequestModel model, string filePath)
        {
            string htmlHeader = System.IO.File.ReadAllText(filePath);

            var dt = GetDataBySp(model, "m_rptDischargeSummaryPrint_New");

            HospitalMaster objHospital = _context.HospitalMasters.Find(Convert.ToInt64(1));
            MReportTemplateConfig objDisconfig = _context.MReportTemplateConfigs.Find(Convert.ToInt64(1));

            var logo = _context.FileMasters.FirstOrDefault(x => x.RefType == 7 && x.RefId == objHospital.HospitalId && x.IsDelete == false);
            string logoFileName = (objHospital?.Header ?? "").ConvertToString();

            //var HospitalLogo = string.IsNullOrWhiteSpace(logoFileName) ? "" : GetBase64FromFolder("Hospital\\Logo", logo.DocSavedName);

            var HospitalLogo = GetBase64FromFolder("Hospital\\Logo", logo.DocSavedName);

            htmlHeader = htmlHeader.Replace("{{TemplateHeader}}", dt.GetColValue("HospitalHeader"));

            htmlHeader = htmlHeader.Replace("{{HospitalName}}", objHospital?.HospitalName ?? "");
            htmlHeader = htmlHeader.Replace("{{Address}}", objHospital?.HospitalAddress ?? "");
            htmlHeader = htmlHeader.Replace("{{City}}", objHospital?.City ?? "");
            htmlHeader = htmlHeader.Replace("{{Pin}}", objHospital?.Pin ?? "");
            htmlHeader = htmlHeader.Replace("{{Phone}}", objHospital?.Phone ?? "");
            htmlHeader = htmlHeader.Replace("{{HospitalHeaderLine}}", objHospital?.HospitalHeaderLine ?? "");
            htmlHeader = htmlHeader.Replace("{{EmailID}}", objHospital?.EmailId ?? "");
            htmlHeader = htmlHeader.Replace("{{WebSiteInfo}}", objHospital?.WebSiteInfo ?? "");
            htmlHeader = htmlHeader.Replace("{{logo}}", HospitalLogo);


            return htmlHeader;
        }
        public string GetPatientHeaders(ReportRequestModel model, string filePath)
        {
            string htmlHeader = System.IO.File.ReadAllText(filePath);

            var dt = GetDataBySp(model, "rptAppointmentPrint2");

            htmlHeader = htmlHeader.Replace("{{TemplateHeader}}", dt.GetColValue("TemplateHeader"));

            htmlHeader = htmlHeader.Replace("{{PatientName}}", dt.GetColValue("PatientName"));
            htmlHeader = htmlHeader.Replace("{{IPDNo}}", dt.GetColValue("IPDNo"));
            htmlHeader = htmlHeader.Replace("{{RegNo}}", dt.GetColValue("RegNo"));
            htmlHeader = htmlHeader.Replace("{{AgeYear}}", dt.GetColValue("AgeYear"));
            htmlHeader = htmlHeader.Replace("{{AgeMonth}}", dt.GetColValue("AgeMonth"));
            htmlHeader = htmlHeader.Replace("{{AgeDay}}", dt.GetColValue("AgeDay"));
            htmlHeader = htmlHeader.Replace("{{GenderName}}", dt.GetColValue("GenderName"));
            htmlHeader = htmlHeader.Replace("{{PatientName}}", dt.GetColValue("PatientName"));
            htmlHeader = htmlHeader.Replace("{{GenderName}}", dt.GetColValue("GenderName"));
            htmlHeader = htmlHeader.Replace("{{AgeMonth}}", dt.GetColValue("AgeMonth"));
            htmlHeader = htmlHeader.Replace("{{AgeDay}}", dt.GetColValue("AgeDay"));
            htmlHeader = htmlHeader.Replace("{{DoctorName}}", dt.GetColValue("DoctorName"));
            htmlHeader = htmlHeader.Replace("{{RoomName}}", dt.GetColValue("RoomName"));
            htmlHeader = htmlHeader.Replace("{{BedName}}", dt.GetColValue("BedName"));
            htmlHeader = htmlHeader.Replace("{{DepartmentName}}", dt.GetColValue("DepartmentName"));
            htmlHeader = htmlHeader.Replace("{{PatientType}}", dt.GetColValue("PatientType"));
            htmlHeader = htmlHeader.Replace("{{RefDoctorName}}", dt.GetColValue("RefDoctorName"));
            htmlHeader = htmlHeader.Replace("{{CompanyName}}", dt.GetColValue("CompanyName"));
            htmlHeader = htmlHeader.Replace("{{RelativeName}}", dt.GetColValue("RelativeName"));
            htmlHeader = htmlHeader.Replace("{{PhoneNo}}", dt.GetColValue("PhoneNo"));
            htmlHeader = htmlHeader.Replace("{{RelationshipName}}", dt.GetColValue("RelationshipName"));




            return htmlHeader;

        }

        public string GetAppointmentfromtemplate(ReportRequestModel model, string filePath)
        {
            string htmlHeader = System.IO.File.ReadAllText(filePath);

            var dt = GetDataBySp(model, "rptAppointmentPrint2");

            HospitalMaster objHospital = _context.HospitalMasters.Find(Convert.ToInt64(1));
            MReportTemplateConfig objDisconfig = _context.MReportTemplateConfigs.Find(Convert.ToInt64(1));

            var logo = _context.FileMasters.FirstOrDefault(x => x.RefType == 7 && x.RefId == objHospital.HospitalId && x.IsDelete == false);
            string logoFileName = (objHospital?.Header ?? "").ConvertToString();

            //var HospitalLogo = string.IsNullOrWhiteSpace(logoFileName) ? "" : GetBase64FromFolder("Hospital\\Logo", logo.DocSavedName);

            var HospitalLogo = GetBase64FromFolder("Hospital\\Logo", logo.DocSavedName);

            htmlHeader = htmlHeader.Replace("{{TemplateHeader}}", dt.GetColValue("HospitalHeader"));

            htmlHeader = htmlHeader.Replace("{{HospitalName}}", objHospital?.HospitalName ?? "");
            htmlHeader = htmlHeader.Replace("{{Address}}", objHospital?.HospitalAddress ?? "");
            htmlHeader = htmlHeader.Replace("{{City}}", objHospital?.City ?? "");
            htmlHeader = htmlHeader.Replace("{{Pin}}", objHospital?.Pin ?? "");
            htmlHeader = htmlHeader.Replace("{{Phone}}", objHospital?.Phone ?? "");
            htmlHeader = htmlHeader.Replace("{{HospitalHeaderLine}}", objHospital?.HospitalHeaderLine ?? "");
            htmlHeader = htmlHeader.Replace("{{EmailID}}", objHospital?.EmailId ?? "");
            htmlHeader = htmlHeader.Replace("{{WebSiteInfo}}", objHospital?.WebSiteInfo ?? "");
            htmlHeader = htmlHeader.Replace("{{logo}}", HospitalLogo);


            return htmlHeader;
        }

        private DataTable GetDataBySp(ReportRequestModel model, string sp_Name)
        {
            Dictionary<string, string> fields = HIMS.Data.Extensions.SearchFieldExtension.GetSearchFields(model.SearchFields).ToDictionary(e => e.FieldName, e => e.FieldValueString);
            DatabaseHelper odal = new();
            int sp_Para = 0;
            SqlParameter[] para = new SqlParameter[fields.Count];
            foreach (var property in fields)
            {
                var param = new SqlParameter
                {
                    ParameterName = "@" + property.Key,
                    Value = property.Value.ToString()
                };

                para[sp_Para] = param;
                sp_Para++;
            }
            return odal.FetchDataTableBySP(sp_Name, para);
        }





        //public string GetTemplateHeader(int Id)
        //{
        //    M_ReportTemplateConfig objTemplate = _Hospital.GetTemplateById(Id);
        //    return objTemplate.TemplateDescription;
        //}


        //Original Code

        //public string GetStoreHeader(string filePath, long storeId = 0)
        //{
        //    if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        //        return string.Empty;
        //    var htmlHeader = File.ReadAllText(filePath);
        //    if (string.IsNullOrWhiteSpace(htmlHeader))
        //        return string.Empty;
        //    var hospital = _context.HospitalMasters.AsNoTracking().FirstOrDefault(x => x.HospitalId == 1);
        //    var store = _context.MStoreMasters.AsNoTracking().FirstOrDefault(x => x.StoreId == storeId);
        //    string hospitalLogo = string.Empty;
        //    if (hospital != null)
        //    {
        //        var logo = _context.FileMasters.AsNoTracking().FirstOrDefault(x => x.RefType == 7 && x.RefId == hospital.HospitalId && x.IsDelete == false);
        //        if (!string.IsNullOrWhiteSpace(logo?.DocSavedName))
        //        {
        //            hospitalLogo = GetBase64FromFolder(@"Hospital\Logo", logo.DocSavedName);
        //        }
        //    }

        //    store ??= new MStoreMaster();

        //    return htmlHeader
        //        .Replace("{{PrintStoreName}}", store.PrintStoreName ?? string.Empty)
        //        .Replace("{{StoreAddress}}", store.StoreAddress ?? string.Empty)
        //        .Replace("{{HospitalMobileNo}}", store.HospitalMobileNo ?? string.Empty)
        //        .Replace("{{HospitalEmailId}}", store.HospitalEmailId ?? string.Empty)
        //        .Replace("{{PrintStoreUnitName}}", store.PrintStoreUnitName ?? string.Empty)
        //        .Replace("{{DL_NO}}", store.DlNo ?? string.Empty)
        //        .Replace("{{GSTIN}}", store.Gstin ?? string.Empty)
        //        .Replace("{{logo}}", hospitalLogo)
        //        .Replace("{{Display}}", store.StoreId > 0 ? "visible" : "hidden");
        //}

        //Shilpa Code 
        //public string GetStoreHeader(string filePath, long storeId = 0)
        //{
        //    if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        //        return string.Empty;
        //    var htmlHeader = File.ReadAllText(filePath);
        //    if (string.IsNullOrWhiteSpace(htmlHeader))
        //        return string.Empty;
        //    var hospital = _context.HospitalMasters.AsNoTracking().FirstOrDefault(x => x.HospitalId == 1);
        //    var store = _context.MStoreMasters.AsNoTracking().FirstOrDefault(x => x.StoreId == storeId);
        //    string hospitalLogo = string.Empty;
        //    if (hospital != null)
        //    {
        //        var logo = _context.FileMasters.AsNoTracking().FirstOrDefault(x => x.RefType == 7 && x.RefId == hospital.HospitalId && x.IsDelete == false);
        //        if (!string.IsNullOrWhiteSpace(logo?.DocSavedName))
        //        {
        //            hospitalLogo = GetBase64FromFolder(@"Hospital_Logo", logo.DocSavedName);
        //        }
        //    }

        //    store ??= new MStoreMaster();

        //    return htmlHeader
        //        .Replace("{{PrintStoreName}}", store.PrintStoreName ?? string.Empty)
        //        .Replace("{{StoreAddress}}", store.StoreAddress ?? string.Empty)
        //        .Replace("{{HospitalMobileNo}}", store.HospitalMobileNo ?? string.Empty)
        //        .Replace("{{HospitalEmailId}}", store.HospitalEmailId ?? string.Empty)
        //        .Replace("{{PrintStoreUnitName}}", store.PrintStoreUnitName ?? string.Empty)
        //        .Replace("{{DL_NO}}", store.DlNo ?? string.Empty)
        //        .Replace("{{GSTIN}}", store.Gstin ?? string.Empty)
        //        .Replace("{{logo}}", hospitalLogo)
        //        .Replace("{{Display}}", store.StoreId > 0 ? "visible" : "hidden");
        //}

      //Add Logo2 in Storeheader chnages 09/10/2026  
            public string GetStoreHeader(string filePath, long storeId = 0)
          {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))  return string.Empty;

            var htmlHeader = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(htmlHeader)) return string.Empty;
            var hospital = _context.HospitalMasters .AsNoTracking().FirstOrDefault(x => x.HospitalId == 1);
            var store = _context.MStoreMasters.AsNoTracking() .FirstOrDefault(x => x.StoreId == storeId);
            // Fetch hospital logos
            var files = _context.FileMasters  .AsNoTracking()
                .Where(x => x.RefId == 1 && x.IsDelete == false && (x.RefType == 7 || x.RefType == 10)).ToList();

            var logo = files.FirstOrDefault(x => x.RefType == 7);
            var logo2 = files.FirstOrDefault(x => x.RefType == 10);

            string hospitalLogo = string.Empty;
            string hospitalLogo2 = string.Empty;

            if (!string.IsNullOrWhiteSpace(logo?.DocSavedName))
            {
                hospitalLogo = GetBase64FromFolder( @"Hospital_Logo", logo.DocSavedName);
            }
            if (!string.IsNullOrWhiteSpace(logo2?.DocSavedName))
            {
                hospitalLogo2 = GetBase64FromFolder( @"NABHLogo\NABH", logo2.DocSavedName);
            }

            store ??= new MStoreMaster();

            return htmlHeader
                .Replace("{{PrintStoreName}}", store.PrintStoreName ?? string.Empty)
                .Replace("{{StoreAddress}}", store.StoreAddress ?? string.Empty)
                .Replace("{{HospitalMobileNo}}", store.HospitalMobileNo ?? string.Empty)
                .Replace("{{HospitalEmailId}}", store.HospitalEmailId ?? string.Empty)
                .Replace("{{PrintStoreUnitName}}", store.PrintStoreUnitName ?? string.Empty)
                .Replace("{{DL_NO}}", store.DlNo ?? string.Empty)
                .Replace("{{GSTIN}}", store.Gstin ?? string.Empty)
                .Replace("{{logo}}", hospitalLogo)
                .Replace("{{logo2}}", hospitalLogo2)
                .Replace("{{chklogo2flag}}", !string.IsNullOrWhiteSpace(hospitalLogo2) ? "block" : "none")
                .Replace("{{Display}}", store.StoreId > 0 ? "visible" : "hidden");
        }


        //public string GetStoreHeader(string filePath, long StoreId = 0)
        //{
        //    if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        //        return string.Empty;
        //    string htmlHeader = System.IO.File.ReadAllText(filePath);
        //    if (string.IsNullOrWhiteSpace(htmlHeader)) return "";
        //    HospitalMaster objHospital = _context.HospitalMasters.Find(Convert.ToInt64(1)) ?? new();
        //    MStoreMaster objStoreHospital = _context.MStoreMasters.Find(StoreId) ?? new();

        //    var logo = (objHospital?.HospitalId ?? 0) == 0 ? new() : _context.FileMasters.FirstOrDefault(x => x.RefType == 7 && x.RefId == objHospital.HospitalId && x.IsDelete == false);
        //    string logoFileName = (objStoreHospital?.Header ?? "").ConvertToString();

        //    var HospitalLogo = string.IsNullOrWhiteSpace(logo?.DocSavedName ?? "") ? "" : GetBase64FromFolder("Hospital\\Logo", logo.DocSavedName);

        //    htmlHeader = htmlHeader.Replace("{{PrintStoreName}}", objStoreHospital?.PrintStoreName ?? "");
        //    htmlHeader = htmlHeader.Replace("{{StoreAddress}}", objStoreHospital?.StoreAddress ?? "");
        //    htmlHeader = htmlHeader.Replace("{{HospitalMobileNo}}", objStoreHospital?.HospitalMobileNo ?? "");
        //    htmlHeader = htmlHeader.Replace("{{HospitalEmailId}}", objStoreHospital?.HospitalEmailId ?? "");
        //    htmlHeader = htmlHeader.Replace("{{PrintStoreUnitName}}", objStoreHospital?.PrintStoreUnitName ?? "");
        //    htmlHeader = htmlHeader.Replace("{{DL_NO}}", objStoreHospital?.DlNo ?? "");
        //    htmlHeader = htmlHeader.Replace("{{GSTIN}}", objStoreHospital?.Gstin ?? "");

        //    htmlHeader = htmlHeader.Replace("{{logo}}", HospitalLogo);
        //    return htmlHeader.Replace("{{Display}}", (objStoreHospital?.StoreId ?? 0) > 0 ? "visible" : "hidden");

        //}



        //public Tuple<byte[], string> GeneratePdfFromHtmlAsync(string html, string storageBasePath, string folderName, string fileName = "", Orientation pageOrientation = Orientation.Portrait, PaperKind paperSize = PaperKind.A4)
        //{
        //    string logFileName = $"htmlLogs_{DateTime.UtcNow:yyyy-MM-dd}.txt";
        //    string logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", logFileName);

        //    void Log(string message)
        //    {
        //        try
        //        {
        //            using FileStream fs = new(logFilePath, FileMode.Append, FileAccess.Write, FileShare.Read, 4096, useAsync: true);
        //            using StreamWriter writer = new(fs, Encoding.UTF8);
        //            writer.WriteLine($"{DateTime.UtcNow:O} :: {message}");
        //        }
        //        catch { }
        //    }

        //    var stopwatch = Stopwatch.StartNew();

        //    try
        //    {
        //        if (string.IsNullOrWhiteSpace(html))
        //            throw new ArgumentException("HTML content is empty.");

        //        html = html.Replace("{{CurrSymbol}}", CurrencyHelper.CurrencySymbol);

        //        string dateFolder = AppTime.Now.ToString("ddMMyyyy");
        //        string folderPath = Path.Combine(storageBasePath, folderName, dateFolder);
        //        Directory.CreateDirectory(folderPath);

        //        string newFileName = Path.Combine(
        //            folderPath,
        //            string.IsNullOrWhiteSpace(fileName) ? Guid.NewGuid().ToString() : fileName
        //        ) + ".pdf";

        //        int[] delays = { 2000, 5000, 8000, 12000 };
        //        byte[] bytes = null;

        //        foreach (var delay in delays)
        //        {
        //            var doc = new HtmlToPdfDocument()
        //            {
        //                GlobalSettings = {
        //            ColorMode = ColorMode.Color,
        //            Orientation = pageOrientation,
        //            PaperSize = paperSize,
        //            Margins = new MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 }
        //        },
        //                Objects = {
        //            new ObjectSettings {
        //                PagesCount = true,
        //                HtmlContent = html,
        //                WebSettings = { DefaultEncoding = "utf-8", LoadImages = true },
        //                UseLocalLinks = true,
        //                LoadSettings = new LoadSettings {BlockLocalFileAccess = false, JSDelay = delay, StopSlowScript = false}
        //            }
        //        }
        //            };

        //            try
        //            {
        //                converter.Error += (sender, e) => Log("wkhtmltopdf error: " + e.Message);
        //                converter.Warning += (sender, e) => Log("wkhtmltopdf warning: " + e.Message);

        //                bytes = converter.Convert(doc);

        //                if (bytes != null && bytes.Length > 0)
        //                {
        //                    File.WriteAllBytes(newFileName, bytes);

        //                    if (bytes.Length < 5000)
        //                    {
        //                        string snapshotFile = Path.Combine(folderPath, $"{Guid.NewGuid():N}_FailedSnapshot.html");
        //                        File.WriteAllText(snapshotFile, html);
        //                        Log($"* Blank/small PDF detected (size={bytes.Length}). HTML snapshot saved at {snapshotFile}");
        //                    }

        //                    return new Tuple<byte[], string>(bytes, newFileName);
        //                }
        //                else
        //                {
        //                    Log($"* Empty output with JSDelay={delay} ms");
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                Log($"* Exception with JSDelay={delay} ms: {ex.Message}");
        //            }
        //        }

        //        throw new Exception("PDF generation failed after adaptive retries.");
        //    }
        //    catch (Exception ex)
        //    {
        //        Log("Fatal error during PDF generation: " + ex);
        //        throw new Exception("Error during PDF generation: " + ex.Message, ex);
        //    }
        //    finally
        //    {
        //        stopwatch.Stop();
        //        if (stopwatch.ElapsedMilliseconds > 10000)
        //        {
        //            Log($"* Long execution time: {stopwatch.ElapsedMilliseconds} ms");
        //        }
        //    }
        //}

        public Tuple<byte[], string> GeneratePdfFromHtmlAsync(
            string html,
            string storageBasePath,
            string folderName,
            string fileName = "",
            Orientation pageOrientation = Orientation.Portrait,
            PaperKind paperSize = PaperKind.A4)
        {
            string logFileName = $"htmlLogs_{DateTime.UtcNow:yyyy-MM-dd}.txt";
            string logFilePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Logs",
                logFileName);

            void Log(string message)
            {
                try
                {
                    using FileStream fs = new(
                        logFilePath,
                        FileMode.Append,
                        FileAccess.Write,
                        FileShare.Read,
                        4096,
                        useAsync: true);

                    using StreamWriter writer = new(fs, Encoding.UTF8);
                    writer.WriteLine($"{DateTime.UtcNow:O} :: {message}");
                }
                catch { }
            }

            var stopwatch = Stopwatch.StartNew();

            try
            {
                if (string.IsNullOrWhiteSpace(html))
                    throw new ArgumentException("HTML content is empty.");

                html = html.Replace("{{CurrSymbol}}", CurrencyHelper.CurrencySymbol);

                string dateFolder = AppTime.Now.ToString("ddMMyyyy");
                string folderPath = Path.Combine(storageBasePath, folderName, dateFolder);

                Directory.CreateDirectory(folderPath);

                string newFileName = Path.Combine(
                    folderPath,
                    string.IsNullOrWhiteSpace(fileName)
                        ? Guid.NewGuid().ToString()
                        : fileName
                ) + ".pdf";

                int[] delays = { 2000, 5000, 8000, 12000 };
                byte[] bytes = null;

                foreach (var delay in delays)
                {
                    var doc = new HtmlToPdfDocument()
                    {
                        GlobalSettings = {
                    ColorMode = ColorMode.Color,
                    Orientation = pageOrientation,
                    PaperSize = paperSize,
                    Margins = new MarginSettings
                    {
                        Top = 10,
                        Bottom = 10,
                        Left = 10,
                        Right = 10
                    }
                },
                        Objects = {
                    new ObjectSettings {
                        PagesCount = true,
                        HtmlContent = html,
                        WebSettings = {
                            DefaultEncoding = "utf-8",
                            LoadImages = true
                        },
                        UseLocalLinks = true,
                        LoadSettings = new LoadSettings {
                            BlockLocalFileAccess = false,
                            JSDelay = delay,
                            StopSlowScript = false
                        }
                    }
                }
                    };

                    try
                    {
                        converter.Error += (sender, e) =>
                            Log("wkhtmltopdf error: " + e.Message);

                        converter.Warning += (sender, e) =>
                            Log("wkhtmltopdf warning: " + e.Message);

                        bytes = converter.Convert(doc);

                        if (bytes != null && bytes.Length > 0)
                        {
                            File.WriteAllBytes(newFileName, bytes);

                            if (bytes.Length < 5000)
                            {
                                string snapshotFile = Path.Combine(
                                    folderPath,
                                    $"{Guid.NewGuid():N}_FailedSnapshot.html");

                                File.WriteAllText(snapshotFile, html);

                                Log($"* Blank/small PDF detected (size={bytes.Length}). HTML snapshot saved at {snapshotFile}");
                            }

                            return new Tuple<byte[], string>(bytes, newFileName);
                        }
                        else
                        {
                            Log($"* Empty output with JSDelay={delay} ms");
                        }
                    }
                    catch (Exception ex)
                    {
                        Log($"* Exception with JSDelay={delay} ms: {ex.Message}");
                    }
                }

                throw new Exception("PDF generation failed after adaptive retries.");
            }
            catch (Exception ex)
            {
                Log("Fatal error during PDF generation: " + ex);
                throw new Exception("Error during PDF generation: " + ex.Message, ex);
            }
            finally
            {
                stopwatch.Stop();

                if (stopwatch.ElapsedMilliseconds > 10000)
                {
                    Log($"* Long execution time: {stopwatch.ElapsedMilliseconds} ms");
                }
            }
        }

        public Tuple<byte[], string> GeneratePdfFromHtmlAsyncMultiplePrint(string html, string storageBasePath, string folderName, string fileName = "", Orientation pageOrientation = Orientation.Portrait, PaperKind paperSize = PaperKind.A4)
        {
            string logFileName = $"htmlLogs_{DateTime.UtcNow:yyyy-MM-dd}.txt";
            string logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", logFileName);

            void Log(string message)
            {
                try
                {
                    using FileStream fs = new(logFilePath, FileMode.Append, FileAccess.Write, FileShare.Read, 4096, useAsync: true);
                    using StreamWriter writer = new(fs, Encoding.UTF8);
                    writer.WriteLine($"{DateTime.UtcNow:O} :: {message}");
                }
                catch { }
            }

            var stopwatch = Stopwatch.StartNew();

            try
            {
                if (string.IsNullOrWhiteSpace(html))
                    throw new ArgumentException("HTML content is empty.");

                html = html.Replace("{{CurrSymbol}}", CurrencyHelper.CurrencySymbol);

                string dateFolder = AppTime.Now.ToString("ddMMyyyy");
                string folderPath = Path.Combine(storageBasePath, folderName, dateFolder);
                Directory.CreateDirectory(folderPath);

                string uniqueFileName =
      $"{(string.IsNullOrWhiteSpace(fileName) ? "Report" : fileName)}_{Guid.NewGuid():N}";
                string newFileName = Path.Combine(folderPath, uniqueFileName + ".pdf");
                int[] delays = { 2000, 5000, 8000, 12000 };
                byte[] bytes = null;

                foreach (var delay in delays)
                {
                    var doc = new HtmlToPdfDocument()
                    {
                        GlobalSettings = {
               ColorMode = ColorMode.Color,
               Orientation = pageOrientation,
               PaperSize = paperSize,
               Margins = new MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 }
           },
                        Objects = {
               new ObjectSettings {
                   PagesCount = true,
                   HtmlContent = html,
                   WebSettings = { DefaultEncoding = "utf-8", LoadImages = true },
                   UseLocalLinks = true,
                   LoadSettings = new LoadSettings {BlockLocalFileAccess = false, JSDelay = delay, StopSlowScript = false}
               }
           }
                    };

                    try
                    {
                        converter.Error += (sender, e) => Log("wkhtmltopdf error: " + e.Message);
                        converter.Warning += (sender, e) => Log("wkhtmltopdf warning: " + e.Message);

                        bytes = converter.Convert(doc);

                        if (bytes != null && bytes.Length > 0)
                        {
                            File.WriteAllBytes(newFileName, bytes);

                            if (bytes.Length < 5000)
                            {
                                string snapshotFile = Path.Combine(folderPath, $"{Guid.NewGuid():N}_FailedSnapshot.html");
                                File.WriteAllText(snapshotFile, html);
                                Log($"* Blank/small PDF detected (size={bytes.Length}). HTML snapshot saved at {snapshotFile}");
                            }

                            return new Tuple<byte[], string>(bytes, newFileName);
                        }
                        else
                        {
                            Log($"* Empty output with JSDelay={delay} ms");
                        }
                    }
                    catch (Exception ex)
                    {
                        Log($"* Exception with JSDelay={delay} ms: {ex.Message}");
                    }
                }

                throw new Exception("PDF generation failed after adaptive retries.");
            }
            catch (Exception ex)
            {
                Log("Fatal error during PDF generation: " + ex);
                throw new Exception("Error during PDF generation: " + ex.Message, ex);
            }
            finally
            {
                stopwatch.Stop();
                if (stopwatch.ElapsedMilliseconds > 10000)
                {
                    Log($"* Long execution time: {stopwatch.ElapsedMilliseconds} ms");
                }
            }
        }


        //public Tuple<byte[], string> GeneratePdfFromHtmlAsync(string html, string storageBasePath, string FolderName, string FileName = "", Orientation PageOrientation = Orientation.Portrait, PaperKind PaperSize = PaperKind.A4)
        //{
        //    string fileName = $"htmlLogs_{DateTime.UtcNow:yyyy-MM-dd}.txt";
        //    string filePath = Path.Combine(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs"), fileName);
        //    try
        //    {
        //        using FileStream fs = new(filePath, FileMode.Append, FileAccess.Write, FileShare.Read, bufferSize: 4096, useAsync: true);
        //        using StreamWriter writer = new(fs, Encoding.UTF8);
        //        writer.Write("\nHtml for generate pdf =>" + html);
        //        writer.Flush();
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }

        //    html = html.Replace("{{CurrSymbol}}", CurrencyHelper.CurrencySymbol);
        //    string DestinationPath = string.Empty; //_Sales.GetFilePath();
        //    if (string.IsNullOrWhiteSpace(DestinationPath))
        //        DestinationPath = storageBasePath;// _configuration.GetValue<string>("StorageBasePath");
        //    if (!Directory.Exists(DestinationPath))
        //        Directory.CreateDirectory(DestinationPath);
        //    if (!Directory.Exists(DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy")))
        //        Directory.CreateDirectory(DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy"));
        //    string NewFileName = DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy") + "\\" + (string.IsNullOrWhiteSpace(FileName) ? Guid.NewGuid().ToString() : FileName) + ".pdf";
        //    // ✅ Write html to a temp file
        //    string tempFile = NewFileName.Replace(".pdf", $"{Guid.NewGuid():N}_temp.html");

        //    File.WriteAllText(tempFile, html, Encoding.UTF8);

        //    try
        //    {
        //        var doc = new HtmlToPdfDocument()
        //        {
        //            GlobalSettings = {
        //        ColorMode = ColorMode.Color,
        //        Orientation = PageOrientation,
        //        PaperSize = PaperSize,
        //        Margins = new MarginSettings() { Top = 10, Bottom = 10, Left = 10, Right = 10 },
        //    },
        //            Objects = {
        //             new ObjectSettings() {
        //            PagesCount = true,
        //            Page = tempFile,              // ✅ Use Page, not HtmlContent
        //            WebSettings = { DefaultEncoding = "utf-8",LoadImages=true },
        //            UseLocalLinks = true,         // ✅ Allow local file links
        //             LoadSettings = new LoadSettings
        //            {
        //                BlockLocalFileAccess = false,
        //                JSDelay = 5000,
        //                StopSlowScript = false
        //            }
        //        }
        //    }
        //        };

        //        byte[] bytes = converter.Convert(doc);
        //        if (bytes == null || bytes.Length == 0)
        //            throw new Exception("PDF generation failed. Converter returned empty output.");
        //        System.IO.File.WriteAllBytes(NewFileName, bytes);

        //        if (!File.Exists(NewFileName) || new FileInfo(NewFileName).Length == 0)
        //            throw new Exception($"PDF generation failed. Generated PDF is empty. Path: {NewFileName}");
        //        try
        //        {
        //            using FileStream fs = new(filePath, FileMode.Append, FileAccess.Write, FileShare.Read, bufferSize: 4096, useAsync: true);
        //            using StreamWriter writer = new(fs, Encoding.UTF8);
        //            writer.Write("\nGenerated Successfully =>" + NewFileName);
        //            writer.Flush();
        //        }
        //        catch (Exception)
        //        {
        //            throw;
        //        }
        //        return new Tuple<byte[], string>(bytes, NewFileName);
        //    }
        //    catch (Exception ex)
        //    {
        //        try
        //        {
        //            using FileStream fs = new(filePath, FileMode.Append, FileAccess.Write, FileShare.Read, bufferSize: 4096, useAsync: true);
        //            using StreamWriter writer = new(fs, Encoding.UTF8);
        //            writer.Write("\nError =>" + ex.Message);
        //            writer.Flush();
        //        }
        //        catch (Exception)
        //        {
        //            throw;
        //        }
        //        throw new Exception("Error during PDF generation: " + ex.Message, ex);
        //    }
        //    finally
        //    {
        //        if (File.Exists(tempFile))
        //            File.Delete(tempFile);  // ✅ Always cleanup
        //    }
        //}

        public Tuple<byte[], string> GeneratePdfFromHtmlNew(string html, string storageBasePath, string FolderName, string FileName = "", Orientation PageOrientation = Orientation.Portrait, PaperKind PaperSize = PaperKind.A4, long HeaderSpace = 10)
        {
            html = html.Replace("{{CurrSymbol}}", CurrencyHelper.CurrencySymbol);
            string DestinationPath = string.Empty; //_Sales.GetFilePath();
            if (string.IsNullOrWhiteSpace(DestinationPath))
                DestinationPath = storageBasePath;// _configuration.GetValue<string>("StorageBasePath");
            if (!Directory.Exists(DestinationPath))
                Directory.CreateDirectory(DestinationPath);
            if (!Directory.Exists(DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy")))
                Directory.CreateDirectory(DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy"));
            string NewFileName = DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy") + "\\" + (string.IsNullOrWhiteSpace(FileName) ? Guid.NewGuid().ToString() : FileName) + ".pdf";
            // ✅ Write html to a temp file
            string tempFile = NewFileName.Replace(".pdf", $"{Guid.NewGuid():N}_temp.html");
            File.WriteAllText(tempFile, html, Encoding.UTF8);

            try
            {
                var doc = new HtmlToPdfDocument()
                {
                    GlobalSettings = {
                ColorMode = ColorMode.Color,
                Orientation = PageOrientation,
                PaperSize = PaperSize,
                Margins = new MarginSettings() {
                Top = HeaderSpace,
                Bottom = 10,
                Left = 10,
                Right = 10
            },
                },
                    Objects = {
                new ObjectSettings() {
                    PagesCount = true,
                    Page = tempFile,              // ✅ Use Page, not HtmlContent
                    WebSettings = { DefaultEncoding = "utf-8",LoadImages=true },
                    UseLocalLinks = true,         // ✅ Allow local file links
                     LoadSettings = new LoadSettings
    {
                            BlockLocalFileAccess = false,
        JSDelay = 1500,
        StopSlowScript = false
    }
                }
            }
                };

                byte[] bytes = converter.Convert(doc);
                System.IO.File.WriteAllBytes(NewFileName, bytes);
                return new Tuple<byte[], string>(bytes, NewFileName);
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);  // ✅ Always cleanup
            }
        }

        //public Tuple<byte[], string> GeneratePdfFromHtmlNew(string html, string storageBasePath, string FolderName, string FileName = "", Orientation PageOrientation = Orientation.Portrait,PaperKind PaperSize = PaperKind.A4,long HeaderSpace = 10) 
        //{
        //    html = html.Replace("{{CurrSymbol}}", CurrencyHelper.CurrencySymbol);

        //    var doc = new HtmlToPdfDocument()
        //    {
        //        GlobalSettings = {
        //        ColorMode = ColorMode.Color,
        //        Orientation = PageOrientation,
        //        PaperSize = PaperSize,       
        //        Margins = new MarginSettings() {
        //        Top = HeaderSpace,      
        //        Bottom = 10,
        //        Left = 10,
        //        Right = 10
        //    },
        //},
        //        //Objects = {
        //        //    new ObjectSettings() {
        //        //        PagesCount = true,
        //        //        HtmlContent = html,
        //        //        WebSettings = { DefaultEncoding = "utf-8" },
        //        //        FooterSettings = { FontSize = 9, Left = "AirmidTech Innovation Pvt. Ltd, India | Mobile No : +91 9970164262", Right = "Page [page] of [toPage]", Line = true, Spacing = 2.812 }
        //        //    }
        //        //}
        //        Objects = {
        //     new ObjectSettings() {
        //         PagesCount = true,
        //         HtmlContent = html,
        //         WebSettings = { DefaultEncoding = "utf-8" },
        //         FooterSettings = {FontSize = 0,Left = "",Right = "",Line = false,Spacing = 0}
        //     }
        // }
        //    };
        //    byte[] bytes = converter.Convert(doc);
        //    //var pdfStream = new System.IO.MemoryStream();
        //    //pdfStream.Write(pdf, 0, pdf.Length);
        //    //pdfStream.Position = 0;
        //    //Byte[] bytes = pdfStream.ToArray();
        //    string DestinationPath = string.Empty; //_Sales.GetFilePath();
        //    if (string.IsNullOrWhiteSpace(DestinationPath))
        //        DestinationPath = storageBasePath;// _configuration.GetValue<string>("StorageBasePath");
        //    if (!Directory.Exists(DestinationPath))
        //        Directory.CreateDirectory(DestinationPath);
        //    if (!Directory.Exists(DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy")))
        //        Directory.CreateDirectory(DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy"));
        //    string NewFileName = DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy") + "\\" + (string.IsNullOrWhiteSpace(FileName) ? Guid.NewGuid().ToString() : FileName) + ".pdf";
        //    if (File.Exists(NewFileName))
        //        NewFileName = DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy") + "\\" + FileName + "_" + (Guid.NewGuid()) + ".pdf";
        //    System.IO.File.WriteAllBytes(NewFileName, bytes);
        //    return new Tuple<byte[], string>(bytes, NewFileName);
        //}

        //public Tuple<byte[], string> GeneratePdfFromHtml(string html, string storageBasePath, string FolderName, string FileName = "", Orientation PageOrientation = Orientation.Portrait, PaperKind PaperSize = PaperKind.A4)
        //{
        //    html = html.Replace("{{CurrSymbol}}", CurrencyHelper.CurrencySymbol);

        //    var doc = new HtmlToPdfDocument()
        //    {
        //        GlobalSettings = {
        //            ColorMode = ColorMode.Color,
        //            Orientation = PageOrientation,//Orientation.Portrait,
        //            PaperSize = PaperSize,//PaperKind.A4,
        //            Margins = new MarginSettings() { Top = 10, Bottom=10, Left=10, Right=10 },
        //            //Scale = 0.9f,  // Reduce size to 90% of the original content size
        //        },
        //        //Objects = {
        //        //    new ObjectSettings() {
        //        //        PagesCount = true,
        //        //        HtmlContent = html,
        //        //        WebSettings = { DefaultEncoding = "utf-8" },
        //        //        FooterSettings = { FontSize = 9, Left = "AirmidTech Innovation Pvt. Ltd, India | Mobile No : +91 9970164262", Right = "Page [page] of [toPage]", Line = true, Spacing = 2.812 }
        //        //    }
        //        //}
        //        Objects = {
        //            new ObjectSettings() {
        //                PagesCount = true,
        //                HtmlContent = html,
        //                WebSettings = { DefaultEncoding = "utf-8" },
        //                FooterSettings = {FontSize = 0,Left = "",Right = "",Line = false,Spacing = 0}
        //            }
        //        }
        //    };
        //    byte[] bytes = converter.Convert(doc);
        //    //var pdfStream = new System.IO.MemoryStream();
        //    //pdfStream.Write(pdf, 0, pdf.Length);
        //    //pdfStream.Position = 0;
        //    //Byte[] bytes = pdfStream.ToArray();
        //    string DestinationPath = string.Empty; //_Sales.GetFilePath();
        //    if (string.IsNullOrWhiteSpace(DestinationPath))
        //        DestinationPath = storageBasePath;// _configuration.GetValue<string>("StorageBasePath");
        //    if (!Directory.Exists(DestinationPath))
        //        Directory.CreateDirectory(DestinationPath);
        //    if (!Directory.Exists(DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy")))
        //        Directory.CreateDirectory(DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy"));
        //    string NewFileName = DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy") + "\\" + (string.IsNullOrWhiteSpace(FileName) ? Guid.NewGuid().ToString() : FileName) + ".pdf";
        //    if (File.Exists(NewFileName))
        //        NewFileName = DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy") + "\\" + FileName + "_" + (Guid.NewGuid()) + ".pdf";
        //    System.IO.File.WriteAllBytes(NewFileName, bytes);
        //    return new Tuple<byte[], string>(bytes, NewFileName);
        //}
        public string GeneratePasswordProtectedPdf(byte[] bytes, string Password, string storageBasePath, string FolderName, string FileName)
        {
            byte[] encryptedBytes;

            using (var inputStream = new MemoryStream(bytes))
            using (var outputStream = new MemoryStream())
            {
                PdfDocument pdfDoc = PdfReader.Open(inputStream, PdfDocumentOpenMode.Modify);

                pdfDoc.SecuritySettings.UserPassword = Password;        // PDF open password
                pdfDoc.SecuritySettings.OwnerPassword = Password;       // Owner password

                pdfDoc.SecuritySettings.PermitPrint = true;
                pdfDoc.SecuritySettings.PermitModifyDocument = false;
                pdfDoc.SecuritySettings.PermitExtractContent = false;

                pdfDoc.Save(outputStream);
                encryptedBytes = outputStream.ToArray();
            }

            // Step 3: Save encrypted PDF to disk
            string DestinationPath = string.Empty; //_Sales.GetFilePath();
            if (string.IsNullOrWhiteSpace(DestinationPath))
                DestinationPath = storageBasePath;// _configuration.GetValue<string>("StorageBasePath");
            if (!Directory.Exists(DestinationPath))
                Directory.CreateDirectory(DestinationPath);
            if (!Directory.Exists(DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy")))
                Directory.CreateDirectory(DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy"));
            string NewFileName = DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy") + "\\" + (string.IsNullOrWhiteSpace(FileName) ? Guid.NewGuid().ToString() : FileName) + ".pdf";
            File.WriteAllBytes(NewFileName, encryptedBytes);
            return NewFileName;
        }
        public string GenerateWithoutPasswordProtectedPdf(byte[] bytes, string storageBasePath, string FolderName, string FileName)
        {
            byte[] encryptedBytes;

            using (var inputStream = new MemoryStream(bytes))
            using (var outputStream = new MemoryStream())
            {
                PdfDocument pdfDoc = PdfReader.Open(inputStream, PdfDocumentOpenMode.Modify);

                //pdfDoc.SecuritySettings.UserPassword = null;        // PDF open password
                //pdfDoc.SecuritySettings.OwnerPassword = null;       // Owner password

                pdfDoc.SecuritySettings.PermitPrint = true;
                pdfDoc.SecuritySettings.PermitModifyDocument = true;
                pdfDoc.SecuritySettings.PermitExtractContent = true;

                pdfDoc.Save(outputStream);
                encryptedBytes = outputStream.ToArray();
            }

            // Step 3: Save encrypted PDF to disk
            string DestinationPath = string.Empty; //_Sales.GetFilePath();
            if (string.IsNullOrWhiteSpace(DestinationPath))
                DestinationPath = storageBasePath;// _configuration.GetValue<string>("StorageBasePath");
            if (!Directory.Exists(DestinationPath))
                Directory.CreateDirectory(DestinationPath);
            if (!Directory.Exists(DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy")))
                Directory.CreateDirectory(DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy"));
            string NewFileName = DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy") + "\\" + (string.IsNullOrWhiteSpace(FileName) ? Guid.NewGuid().ToString() : FileName) + ".pdf";
            File.WriteAllBytes(NewFileName, encryptedBytes);
            return NewFileName;
        }


        public Tuple<byte[], string> GeneratePdfFromHtmlA5(string html, string storageBasePath, string FolderName, string FileName = "", Orientation PageOrientation = Orientation.Portrait, PaperKind PaperSize = PaperKind.A5) // Default to A5 size
        {
            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings = new GlobalSettings()
                {
                    ColorMode = ColorMode.Color,
                    Orientation = PageOrientation,
                    PaperSize = PaperSize, // Now defaults to A5
                    Margins = new MarginSettings() { Top = 8, Bottom = 8, Left = 8, Right = 8 },
                    // Scale = 0.9f, // Uncomment if scaling is needed
                },
                Objects =
        {
            new ObjectSettings()
            {
                PagesCount = true,
                HtmlContent = html,
                WebSettings = new WebSettings()
                {
                    DefaultEncoding = "utf-8"
                },
                FooterSettings = new FooterSettings()
                {
                    FontSize = 9,
                    Left = "AirmidTech Innovation Pvt. Ltd | M : 9970164262",
                    Right = "Page [page] of [toPage]",
                    Line = true,
                    Spacing = 2.812
                },
                 LoadSettings = new LoadSettings
    {
                        BlockLocalFileAccess = false,
        JSDelay = 1500,
        StopSlowScript = false
    }
            }
        }
            };

            // Convert HTML to PDF
            byte[] bytes = converter.Convert(doc);

            // Determine and create storage path
            string DestinationPath = string.IsNullOrWhiteSpace(storageBasePath) ? "" : storageBasePath;
            string dateFolder = AppTime.Now.ToString("ddMMyyyy");
            string fullFolderPath = Path.Combine(DestinationPath, FolderName, dateFolder);

            if (!Directory.Exists(fullFolderPath))
                Directory.CreateDirectory(fullFolderPath);

            // Generate unique filename if not provided
            string fileBaseName = string.IsNullOrWhiteSpace(FileName) ? Guid.NewGuid().ToString() : FileName;
            string newFileName = Path.Combine(fullFolderPath, $"{fileBaseName}.pdf");

            // Avoid file name conflict
            if (File.Exists(newFileName))
                newFileName = Path.Combine(fullFolderPath, $"{fileBaseName}_{Guid.NewGuid()}.pdf");

            // Save the PDF
            File.WriteAllBytes(newFileName, bytes);

            return new Tuple<byte[], string>(bytes, newFileName);
        }
        public Tuple<byte[], string> GeneratePdfFromHtmlThermal(string html, string storageBasePath, string FolderName, string FileName = "", Orientation PageOrientation = Orientation.Portrait, PaperKind PaperSize = PaperKind.Custom) // You won't use this since it's overridden below
        {
            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings = {
            ColorMode = ColorMode.Color,
            Orientation = PageOrientation,
            PaperSize = new PechkinPaperSize("80mm", "200mm"), // 3cm width, height = max A4 height (you can increase if needed)
            Margins = new MarginSettings()
            {
                Top = 5,
                Bottom = 10, // Add bottom space for footer
                Left = 0,

                Right = 0
            }
        },
                Objects = {
            new ObjectSettings() {
                PagesCount = true,
                HtmlContent = html,
                WebSettings = { DefaultEncoding = "utf-8" },
                //FooterSettings = new FooterSettings()
                //{
                //    FontSize = 7,
                //    Right = "Page [page] of [toPage]",
                //    Line = true,
                //    Spacing = 1.5
                //}
                 LoadSettings = new LoadSettings
    {
                        BlockLocalFileAccess = false,
        JSDelay = 1500,
        StopSlowScript = false
    }
            }
        }
            };

            byte[] bytes = converter.Convert(doc);

            string DestinationPath = string.Empty;
            if (string.IsNullOrWhiteSpace(DestinationPath))
                DestinationPath = storageBasePath;

            if (!Directory.Exists(DestinationPath))
                Directory.CreateDirectory(DestinationPath);

            string datedFolderPath = Path.Combine(DestinationPath, FolderName, AppTime.Now.ToString("ddMMyyyy"));
            if (!Directory.Exists(datedFolderPath))
                Directory.CreateDirectory(datedFolderPath);

            string newFileName = Path.Combine(datedFolderPath, (string.IsNullOrWhiteSpace(FileName) ? Guid.NewGuid().ToString() : FileName) + ".pdf");

            if (File.Exists(newFileName))
                newFileName = Path.Combine(datedFolderPath, FileName + "_" + Guid.NewGuid().ToString() + ".pdf");

            File.WriteAllBytes(newFileName, bytes);

            return new Tuple<byte[], string>(bytes, newFileName);
        }

        public Tuple<byte[], string> GeneratePdfFromHtmlBarCode(string html, string storageBasePath, string FolderName, string FileName = "", Orientation PageOrientation = Orientation.Portrait, PaperKind PaperSize = PaperKind.A4)
        {

            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings = {
                    ColorMode = ColorMode.Color,
                    Orientation = PageOrientation,//Orientation.Portrait,
                    //PaperSize = PaperSize,//PaperKind.A4,
                    //Margins = new MarginSettings() { Top = 10, Bottom=10, Left=10, Right=10 },
                    //Scale = 0.9f,  // Reduce size to 90% of the original content size
                    
                    //PageSize need to define 
                    //Width : 103 mm
                    //height : 25 mm
                    PaperSize = new PechkinPaperSize("103mm", "25mm"),
                      Margins = new MarginSettings()
                        {
                            Top = 0,
                            Bottom = 0,
                            Left = 0,
                            Right = 0
                        }

                },
                Objects = {
                    new ObjectSettings() {
                        PagesCount = true,
                        HtmlContent = html,
                        WebSettings = { DefaultEncoding = "utf-8" },
                         LoadSettings = new LoadSettings
    {
                                BlockLocalFileAccess = false,
        JSDelay = 1500,
        StopSlowScript = false
    }
                       // FooterSettings = { FontSize = 9, Right = "Page [page] of [toPage]", Line = true, Spacing = 2.812 }
                    }
                }
            };
            byte[] bytes = converter.Convert(doc);
            //var pdfStream = new System.IO.MemoryStream();
            //pdfStream.Write(pdf, 0, pdf.Length);
            //pdfStream.Position = 0;
            //Byte[] bytes = pdfStream.ToArray();
            string DestinationPath = string.Empty; //_Sales.GetFilePath();
            if (string.IsNullOrWhiteSpace(DestinationPath))
                DestinationPath = storageBasePath;// _configuration.GetValue<string>("StorageBasePath");
            if (!Directory.Exists(DestinationPath))
                Directory.CreateDirectory(DestinationPath);
            if (!Directory.Exists(DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy")))
                Directory.CreateDirectory(DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy"));
            string NewFileName = DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy") + "\\" + (string.IsNullOrWhiteSpace(FileName) ? Guid.NewGuid().ToString() : FileName) + ".pdf";
            if (File.Exists(NewFileName))
                NewFileName = DestinationPath.Trim('\\') + "\\" + FolderName + "\\" + AppTime.Now.ToString("ddMMyyyy") + "\\" + FileName + "_" + (Guid.NewGuid()) + ".pdf";
            System.IO.File.WriteAllBytes(NewFileName, bytes);
            return new Tuple<byte[], string>(bytes, NewFileName);
        }

        public string GetBase64FromFolder(string Folder, string filename)
        {
            var DestinationPath = "";
            //_Sales.GetFilePath();
            if (string.IsNullOrWhiteSpace(DestinationPath))
                DestinationPath = AppSettings.Settings.StorageBaseUrl;
            //string fullFilePath = "E:\\Storage\\Hospital\\Logo\\hospitallogo.jfif";

            string FilePath = Path.Combine(DestinationPath.Trim('\\'), Folder.Trim('\\'));
            string fullFilePath = Path.Combine(FilePath, filename);


            if (!File.Exists(fullFilePath))
                return "";

            byte[] imageArray = File.ReadAllBytes(fullFilePath);
            return "data:image/png;base64," + Convert.ToBase64String(imageArray);
        }


        public enum HeaderType
        {
            None = 0,
            TextWithLogo = 1,
            ImageOnly = 2
        }


        //public Tuple<byte[], string> CreateExel(string html, string FolderName, string FileName = "", Orientation PageOrientation = Orientation.Portrait)
        //{
        //    // throw new NotImplementedException();
        //    // Instantiate a Workbook object that represents Excel file.
        //    var pdfStream = new System.IO.MemoryStream();
        //    Byte[] bytes = pdfStream.ToArray();
        //    Workbook wb = new Workbook();

        //    // When you create a new workbook, a default "Sheet1" is added to the workbook.
        //    Worksheet sheet = wb.Worksheets[0];

        //    // Access the "A1" cell in the sheet.
        //    Cell cell = sheet.Cells["A1"];

        //    // Input the "Hello World!" text into the "A1" cell.
        //    cell.PutValue("Hello World!");

        //    // Save the Excel as .xlsx file.
        //    wb.Save("Excel.xlsx", SaveFormat.Xlsx);
        //    String st = "ok";

        //    return new Tuple<byte[], string>(bytes, st); ;
        //}


        public string Render(string html, DataTable dt, string section)
        {
            html = ReplaceItemTable(html, dt, section);
            if (dt == null || dt.Rows.Count == 0)
                return html;

            DataRow firstRow = dt.Rows[0];

            html = ReplaceNormalValues(html, firstRow);
            html = ApplyOnlyN2Formatting(html, firstRow);
            html = ApplyAmountInWordsFormatting(html, firstRow);
            html = ReplaceDateFormats(html, firstRow);
            html = ReplaceFlags(html, firstRow);
            html = ReplaceImageSource(html, firstRow);

            return html;
        }

        private string ReplaceNormalValues(string html, DataRow row)
        {
            foreach (DataColumn col in row.Table.Columns)
            {
                html = html.Replace("{{" + col.ColumnName + "}}", row[col]?.ToString() ?? "");
            }
            html = html.Replace("{{CurrentDate}}", AppTime.Now.ToString("dd/MM/yyyy hh:mm tt"));
            return html;
        }

        private string ReplaceDateFormats(string html, DataRow row)
        {
            return Regex.Replace(html, @"\{\{(\w+)\|(.+?)\}\}", m =>
            {
                string column = m.Groups[1].Value;
                string format = m.Groups[2].Value;

                if (!row.Table.Columns.Contains(column))
                    return "";

                if (DateTime.TryParse(row[column]?.ToString(), out DateTime dt))
                    return dt.ToString(format);

                return "";
            });
        }

        //private string ReplaceFlags(string html, DataRow row)
        //{
        //    foreach (DataColumn col in row.Table.Columns)
        //    {
        //        string value = row[col]?.ToString();
        //        string display = (!string.IsNullOrEmpty(value) && value != "0") ? "table-row" : "none";
        //        html = html.Replace("{{" + "chk" + col.ColumnName + "flag}}", display);
        //    }
        //    return html;
        //}
        private string ReplaceFlags(string html, DataRow row)
        {
            foreach (DataColumn col in row.Table.Columns)
            {
                string value = row[col]?.ToString()?.Trim();
                bool show = !string.IsNullOrWhiteSpace(value) &&
                            value.Split(',').Any(x => !string.IsNullOrWhiteSpace(x) &&
                            (!double.TryParse(x, out double n) || n > 0));

                html = html.Replace("{{chk" + col.ColumnName + "flag}}", show ? "table-row" : "none");
            }
            return html;
        }


        private string ReplaceItemTable(string html, DataTable dt, string section)
        {
            var match = Regex.Match(html, $@"<!--{section}-->([\s\S]*?)<!--/{section}-->");

            if (!match.Success)
                return html;

            if (dt == null || dt.Rows.Count == 0)
                return html.Replace(match.Value, "");

            string template = match.Groups[1].Value;
            StringBuilder output = new StringBuilder();

            int index = 1;

            foreach (DataRow row in dt.Rows)
            {
                string rowHtml = template.Replace("{{#}}", index++.ToString());

                foreach (DataColumn col in dt.Columns)
                {
                    rowHtml = rowHtml.Replace($"{{{{{col.ColumnName}}}}}", row[col]?.ToString() ?? "");
                }

                output.Append(rowHtml);
            }

            return html.Replace(match.Value, output.ToString());
        }
        private string ApplyOnlyN2Formatting(string html, DataRow row)
        {
            try
            {
                if (string.IsNullOrEmpty(html) || row == null)
                    return html;

                return Regex.Replace(html, @"\{\{(\w+)\|N2\}\}", m =>
                {
                    try
                    {
                        string column = m.Groups[1].Value;

                        if (!row.Table.Columns.Contains(column))
                            return m.Value;

                        var value = row[column];

                        if (value == null || value == DBNull.Value)
                            return "";

                        if (double.TryParse(value.ToString(), out double num))
                            return num.ToString("0.00");

                        return value.ToString() ?? m.Value;
                    }
                    catch
                    {
                        return m.Value; // safe fallback per match
                    }
                });
            }
            catch
            {
                return html; // absolute safety: never break rendering
            }
        }
        private string ApplyAmountInWordsFormatting(string html, DataRow row)
        {
            try
            {
                return Regex.Replace(html, @"\{\{(\w+)\|AmountInWords\}\}", m =>
                {
                    string column = m.Groups[1].Value;
                    if (!row.Table.Columns.Contains(column)) return "";
                    var value = row[column];
                    if (value == null || value == DBNull.Value) return "";
                    return conversion(value.ToString());
                });
            }
            catch
            {
                return html;
            }
        }
        public static string conversion(string amount)
        {
            var Currencysymbol = CurrencyHelper.CurrencySymbol;
            double m = Convert.ToInt64(Math.Floor(Convert.ToDouble(amount)));
            double l = Convert.ToDouble(amount);

            double j = (l - m) * 100;
            //string Word = " ";

            var beforefloating = ConvertNumbertoWords(Convert.ToInt64(m));
            ConvertNumbertoWords(Convert.ToInt64(j));

            var Content = beforefloating + ' ' + Currencysymbol.ToString() + ' ' + "Only";
            return Content;
        }

        public static string ConvertNumbertoWords(long number)
        {
            if (number == 0) return "ZERO";
            if (number < 0) return "minus " + ConvertNumbertoWords(Math.Abs(number));
            string words = "";
            if ((number / 1000000) > 0)
            {
                words += ConvertNumbertoWords(number / 100000) + " LAKH  ";
                number %= 1000000;
            }
            if ((number / 1000) > 0)
            {
                words += ConvertNumbertoWords(number / 1000) + " THOUSAND ";
                number %= 1000;
            }
            if ((number / 100) > 0)
            {
                words += ConvertNumbertoWords(number / 100) + " HUNDRED ";
                number %= 100;
            }
            //if ((number / 10) > 0)  
            //{  
            // words += ConvertNumbertoWords(number / 10) + " RUPEES ";  
            // number %= 10;  
            //}  
            if (number > 0)
            {
                if (words != "") words += "AND ";
                var unitsMap = new[]
           {
            "ZERO", "ONE", "TWO", "THREE", "FOUR", "FIVE", "SIX", "SEVEN", "EIGHT", "NINE", "TEN", "ELEVEN", "TWELVE", "THIRTEEN", "FOURTEEN", "FIFTEEN", "SIXTEEN", "SEVENTEEN", "EIGHTEEN", "NINETEEN"
        };
                var tensMap = new[]
           {
            "ZERO", "TEN", "TWENTY", "THIRTY", "FORTY", "FIFTY", "SIXTY", "SEVENTY", "EIGHTY", "NINETY"
        };
                if (number < 20) words += unitsMap[number];
                else
                {
                    words += tensMap[number / 10];
                    if ((number % 10) > 0) words += " " + unitsMap[number % 10];
                }
            }
            return words;
        }
        public string ReplaceImageSource(string html, DataRow row)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(html) || row == null || row.Table == null)
                    return html;

                string imageFileName = string.Empty;
                string imageFolderName = string.Empty;

                if (row.Table.Columns.Contains("Image") && row["Image"] != DBNull.Value)
                {
                    imageFileName = Convert.ToString(row["Image"])?.Trim() ?? "";
                }

                if (row.Table.Columns.Contains("ImageFolder") && row["ImageFolder"] != DBNull.Value)
                {
                    imageFolderName = Convert.ToString(row["ImageFolder"])?.Trim() ?? "";
                }

                string image = string.Empty;

                if (!string.IsNullOrWhiteSpace(imageFileName) && !string.IsNullOrWhiteSpace(imageFolderName))
                {
                    try
                    {
                        image = GetBase64FromFolder(imageFolderName, imageFileName) ?? "";
                    }
                    catch
                    {
                        image = string.Empty;
                    }
                }

                html = html.Replace("{{ImageSource}}", image);

                html = html.Replace("{{chkImgFlag}}", string.IsNullOrWhiteSpace(imageFileName) ? "none" : "inline-block"
                );
                return html;
            }
            catch
            {
                return html;
            }
        }
        public List<List<SearchGrid>> SplitBySeparator(List<SearchGrid> fields)
        {
            var result = new List<List<SearchGrid>>();
            var current = new List<SearchGrid>();

            foreach (var item in fields)
            {
                if (item.FieldName.Equals("SEPARATOR", StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(current);
                    current = new List<SearchGrid>();
                }
                else
                {
                    current.Add(item);
                }
            }

            // add last group
            if (current.Any())
                result.Add(current);

            return result;
        }
    }
}


