using Leadtools;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.IO;
using System.Diagnostics.Eventing.Reader;

namespace LeadToolsMedViewDemo
{
    /// <summary>
    /// Helper class to load the required licenses for LT
    /// </summary>
    internal class LicenseConfig
    {
        /// <summary>
        /// Returns the local path (lic)
        /// See: 
        /// </summary>
        /// <returns>File path where the license files are expected</returns>
        private static string GetLicensePath()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            return Path.Combine(baseDir, "lic");
        }

        /// <summary>
        /// Enables leadtools controls
        /// See: https://www.leadtools.com/help/sdk/tutorials/dotnet-winforms-add-references-and-set-a-license.html
        /// </summary>
        internal static void SetLicense()
        {
            string strErr = "";
            string licFile = Path.Combine(GetLicensePath(), "LEADTOOLS.LIC");
            string licKeyFile = Path.Combine(GetLicensePath(), "LEADTOOLS.LIC.KEY");
            if (File.Exists(licFile) && File.Exists(licKeyFile))
            {
                string licKey = File.ReadAllText(licKeyFile);
                RasterSupport.SetLicense(licFile, licKey);
                if (RasterSupport.KernelExpired)
                    strErr = "License file invalid or expired";
                //else
                 //   MessageBox.Show("License file set successfully");
            }
            else
                strErr = "License file/key are missing";
            
            if (!string.IsNullOrEmpty(strErr))
            {
                Console.WriteLine(string.Concat("LeadToolsLoad", ":", strErr));
                System.Windows.MessageBox.Show(strErr, "Lead Tools Error");
            }
        }
    }
}
