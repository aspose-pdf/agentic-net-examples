// Extract Image Color Spaces from PDF and Export CSV Report
//
// Loads a PDF, iterates each page to collect all placed images, determines each image's
// colour‑space, and writes the results to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Reflection;
using Aspose.Pdf;
using Aspose.Pdf.Text; // ImagePlacementAbsorber lives in this namespace

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string csvReportPath = "image_colors_report.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Prepare CSV header
        StringBuilder csvBuilder = new StringBuilder();
        csvBuilder.AppendLine("PageNumber,ImageIndex,ColorSpace");

        // Load PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf rule)
            for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
            {
                var page = pdfDoc.Pages[pageNum];

                // Use ImagePlacementAbsorber to collect all placed images on the page
                var absorber = new ImagePlacementAbsorber();
                absorber.Visit(page);

                int imgIndex = 1;
                foreach (var placement in absorber.ImagePlacements)
                {
                    // placement.Image is an XImage instance
                    var xImg = placement.Image;
                    string colorSpace = GetColorSpace(xImg);

                    csvBuilder.AppendLine($"{pageNum},{imgIndex},{colorSpace}");
                    imgIndex++;
                }
            }
        }

        // Write CSV report to disk
        try
        {
            File.WriteAllText(csvReportPath, csvBuilder.ToString(), Encoding.UTF8);
            Console.WriteLine($"CSV report generated: {csvReportPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write CSV: {ex.Message}");
        }
    }

    /// <summary>
    /// Retrieves the colour‑space information of an XImage in a version‑agnostic way.
    /// The property may be named "ColorSpace" (newer versions) or be nested inside an
    /// "ImageInfo" object (older versions). If neither is available, "Unknown" is returned.
    /// </summary>
    private static string GetColorSpace(XImage img)
    {
        if (img == null)
            return "Unknown";

        // Try direct ColorSpace property (newer Aspose.Pdf releases)
        PropertyInfo directProp = img.GetType().GetProperty("ColorSpace", BindingFlags.Public | BindingFlags.Instance);
        if (directProp != null)
        {
            object value = directProp.GetValue(img);
            return value?.ToString() ?? "Unknown";
        }

        // Fallback: look for ImageInfo.ColorSpace (older releases)
        PropertyInfo infoProp = img.GetType().GetProperty("ImageInfo", BindingFlags.Public | BindingFlags.Instance);
        if (infoProp != null)
        {
            object infoObj = infoProp.GetValue(img);
            if (infoObj != null)
            {
                PropertyInfo csProp = infoObj.GetType().GetProperty("ColorSpace", BindingFlags.Public | BindingFlags.Instance);
                if (csProp != null)
                {
                    object csValue = csProp.GetValue(infoObj);
                    return csValue?.ToString() ?? "Unknown";
                }
            }
        }

        // If all attempts fail, return a default placeholder
        return "Unknown";
    }
}
