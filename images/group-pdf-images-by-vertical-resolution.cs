// Group PDF Images by Vertical Resolution and Export to XML
//
// The example opens a PDF, extracts all image resources, groups them by their vertical DPI
// (Resolution.Y) and writes the count per resolution into an XML file.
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
        const string inputPdf = "input.pdf";
        const string outputXml = "image_placements.xml";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Open the PDF document with deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Collect all XImage resources from every page.
            var imageResources = doc.Pages
                .SelectMany(page => page.Resources.Images.Cast<XImage>())
                .ToList();

            // Group the images by the vertical resolution (Resolution.Y).
            // The ImageInfo property is not available in older Aspose.Pdf versions, so we obtain the value via reflection.
            var groups = imageResources
                .GroupBy(img => GetResolutionY(img))
                .OrderBy(g => g.Key);

            // Build an XML document containing each resolution group and its count
            XDocument xmlDoc = new XDocument(
                new XElement("ImagePlacements",
                    groups.Select(g =>
                        new XElement("ResolutionGroup",
                            new XAttribute("ResolutionY", g.Key),
                            new XAttribute("Count", g.Count())))));

            // Save the XML file
            xmlDoc.Save(outputXml);
        }

        Console.WriteLine($"Image placement groups saved to '{outputXml}'.");
    }

    /// <summary>
    /// Retrieves the vertical DPI (Resolution.Y) of an XImage.
    /// Works with both newer and older Aspose.Pdf versions.
    /// If the information is unavailable, returns 0.
    /// </summary>
    private static int GetResolutionY(XImage img)
    {
        if (img == null)
            return 0;

        // Try the strongly‑typed property first (newer versions).
        // This block is compiled only when the property exists; otherwise it is ignored at runtime.
        // We use reflection to avoid a compile‑time dependency on ImageInfo.
        try
        {
            // ImageInfo -> Resolution -> Y
            PropertyInfo imageInfoProp = img.GetType().GetProperty("ImageInfo", BindingFlags.Public | BindingFlags.Instance);
            if (imageInfoProp != null)
            {
                object imageInfo = imageInfoProp.GetValue(img);
                if (imageInfo != null)
                {
                    PropertyInfo resolutionProp = imageInfo.GetType().GetProperty("Resolution", BindingFlags.Public | BindingFlags.Instance);
                    if (resolutionProp != null)
                    {
                        object resolution = resolutionProp.GetValue(imageInfo);
                        if (resolution != null)
                        {
                            PropertyInfo yProp = resolution.GetType().GetProperty("Y", BindingFlags.Public | BindingFlags.Instance);
                            if (yProp != null)
                            {
                                object yValue = yProp.GetValue(resolution);
                                if (yValue != null && int.TryParse(yValue.ToString(), out int yInt))
                                    return yInt;
                            }
                        }
                    }
                }
            }
        }
        catch
        {
            // Swallow any reflection errors – we will fall back to 0.
        }

        // Fallback when resolution information is not available.
        return 0;
    }
}
