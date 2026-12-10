// Determine PDF Page Colour Space and Summarize by Type
//
// Opens a PDF, inspects each page's resources to infer the colour space (CMYK, RGB, Gray, or
// Unknown), groups pages by colour type, and prints a summary report.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Dictionary to collect pages per colour type (using string keys because Aspose.Pdf does not expose a direct ColorSpace property on Page)
        var pagesByColor = new Dictionary<string, List<int>>();

        // Load the PDF inside a using block (document-disposal-with-using rule)
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages using 1‑based indexing (page-indexing-one-based rule)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Determine the colour space of the page by inspecting its resources (image colour spaces)
                string colourType = GetPageColourSpace(page);

                // Group page numbers by colour type
                if (!pagesByColor.ContainsKey(colourType))
                {
                    pagesByColor[colourType] = new List<int>();
                }
                pagesByColor[colourType].Add(i);
            }
        }

        // Produce the summary report
        Console.WriteLine("Colour type summary:");
        foreach (var entry in pagesByColor)
        {
            string pageList = string.Join(", ", entry.Value);
            Console.WriteLine($"{entry.Key}: pages {pageList}");
        }
    }

    /// <summary>
    /// Inspects the page's resources (images) to infer the colour space used on the page.
    /// Returns one of "CMYK", "RGB", "Gray", or "Unknown".
    /// </summary>
    private static string GetPageColourSpace(Page page)
    {
        // If the page contains images, examine each image's colour space via reflection.
        var images = page?.Resources?.Images;
        if (images != null && images.Count > 0)
        {
            bool foundRgb = false;
            bool foundGray = false;
            foreach (string name in images.Names)
            {
                var img = images[name];
                string cs = GetImageColourSpace(img);
                if (cs == "CMYK")
                    return "CMYK"; // Prefer CMYK when present.
                if (cs == "RGB")
                    foundRgb = true;
                if (cs == "Gray")
                    foundGray = true;
            }
            if (foundRgb) return "RGB";
            if (foundGray) return "Gray";
        }
        // No images or unable to determine – treat as Unknown.
        return "Unknown";
    }

    /// <summary>
    /// Uses reflection to read XImage.ImageInfo.ColorSpace.
    /// Returns "CMYK", "RGB", "Gray", or "Unknown".
    /// </summary>
    private static string GetImageColourSpace(XImage img)
    {
        try
        {
            var imgInfoProp = img.GetType().GetProperty("ImageInfo");
            if (imgInfoProp != null)
            {
                var imgInfo = imgInfoProp.GetValue(img);
                var csProp = imgInfo?.GetType().GetProperty("ColorSpace");
                if (csProp != null)
                {
                    var csValue = csProp.GetValue(imgInfo)?.ToString();
                    if (!string.IsNullOrEmpty(csValue))
                    {
                        if (csValue.Contains("CMYK", StringComparison.OrdinalIgnoreCase))
                            return "CMYK";
                        if (csValue.Contains("RGB", StringComparison.OrdinalIgnoreCase))
                            return "RGB";
                        if (csValue.Contains("Gray", StringComparison.OrdinalIgnoreCase) || csValue.Contains("Grey", StringComparison.OrdinalIgnoreCase))
                            return "Gray";
                    }
                }
            }
        }
        catch
        {
            // Swallow any reflection errors – fall back to Unknown.
        }
        return "Unknown";
    }
}
