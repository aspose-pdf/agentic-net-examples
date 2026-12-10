// Extract Image DPI from PDF and Generate XML Report
//
// The example opens a PDF, extracts the DPI of each embedded image using Aspose.Pdf, calculates the
// median DPI, and writes the results to an XML report.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputXmlPath = "image_report.xml";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Collect DPI values (average of X and Y resolution) from each image on every page
            List<double> dpiValues = new List<double>();

            foreach (Page page in pdfDoc.Pages)
            {
                // The page resources collection stores images as XImage objects.
                foreach (XImage img in page.Resources.Images)
                {
                    // Resolve resolution values via reflection – works across Aspose.Pdf versions.
                    (double resX, double resY) = GetImageResolution(img);

                    // Guard against zero or missing resolution values.
                    if (resX <= 0 && resY <= 0)
                        continue; // skip images without DPI information

                    double avgDpi = (resX + resY) / 2.0;
                    dpiValues.Add(avgDpi);
                }
            }

            // Calculate median DPI
            double medianDpi = 0.0;
            if (dpiValues.Count > 0)
            {
                dpiValues.Sort();
                int count = dpiValues.Count;
                if (count % 2 == 1) // odd number of items
                {
                    medianDpi = dpiValues[count / 2];
                }
                else // even number of items
                {
                    medianDpi = (dpiValues[(count / 2) - 1] + dpiValues[count / 2]) / 2.0;
                }
            }

            // Build XML report
            XDocument report = new XDocument(
                new XElement("ImageResolutionReport",
                    new XElement("SourcePdf", Path.GetFileName(inputPdfPath)),
                    new XElement("ImageCount", dpiValues.Count),
                    new XElement("MedianDPI", medianDpi),
                    new XElement("Images",
                        from dpi in dpiValues
                        select new XElement("Image",
                            new XElement("DPI", dpi))
                    )
                )
            );

            // Save XML report
            report.Save(outputXmlPath);
            Console.WriteLine($"Report saved to '{outputXmlPath}'. Median DPI = {medianDpi}");
        }
    }

    /// <summary>
    /// Retrieves the X and Y resolution (DPI) of an XImage using reflection.
    /// Returns (0,0) when the information is unavailable.
    /// </summary>
    private static (double resX, double resY) GetImageResolution(XImage img)
    {
        if (img == null)
            return (0, 0);

        // Try to get the ImageInfo property (present in newer versions).
        PropertyInfo imageInfoProp = img.GetType().GetProperty("ImageInfo", BindingFlags.Public | BindingFlags.Instance);
        if (imageInfoProp != null)
        {
            object imageInfo = imageInfoProp.GetValue(img);
            if (imageInfo != null)
            {
                // ImageInfo may expose ImageResolutionX and ImageResolutionY.
                PropertyInfo resXProp = imageInfo.GetType().GetProperty("ImageResolutionX", BindingFlags.Public | BindingFlags.Instance);
                PropertyInfo resYProp = imageInfo.GetType().GetProperty("ImageResolutionY", BindingFlags.Public | BindingFlags.Instance);

                double resX = 0, resY = 0;
                if (resXProp != null && resXProp.PropertyType == typeof(double))
                    resX = (double)resXProp.GetValue(imageInfo);
                else if (resXProp != null && resXProp.PropertyType == typeof(int))
                    resX = Convert.ToDouble(resXProp.GetValue(imageInfo));

                if (resYProp != null && resYProp.PropertyType == typeof(double))
                    resY = (double)resYProp.GetValue(imageInfo);
                else if (resYProp != null && resYProp.PropertyType == typeof(int))
                    resY = Convert.ToDouble(resYProp.GetValue(imageInfo));

                return (resX, resY);
            }
        }

        // Fallback: older versions expose ImageResolutionX/Y directly on XImage (unlikely but handled).
        PropertyInfo resXDirect = img.GetType().GetProperty("ImageResolutionX", BindingFlags.Public | BindingFlags.Instance);
        PropertyInfo resYDirect = img.GetType().GetProperty("ImageResolutionY", BindingFlags.Public | BindingFlags.Instance);
        double directX = 0, directY = 0;
        if (resXDirect != null && resXDirect.PropertyType == typeof(double))
            directX = (double)resXDirect.GetValue(img);
        else if (resXDirect != null && resXDirect.PropertyType == typeof(int))
            directX = Convert.ToDouble(resXDirect.GetValue(img));

        if (resYDirect != null && resYDirect.PropertyType == typeof(double))
            directY = (double)resYDirect.GetValue(img);
        else if (resYDirect != null && resYDirect.PropertyType == typeof(int))
            directY = Convert.ToDouble(resYDirect.GetValue(img));

        return (directX, directY);
    }
}
