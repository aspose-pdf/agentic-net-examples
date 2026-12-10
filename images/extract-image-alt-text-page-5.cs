// Extract Image Alt Text from PDF Page 5
//
// Loads a PDF, accesses the fifth page, retrieves the alternative text of the first image (using
// reflection to support multiple Aspose.Pdf versions), and saves the result as a JSON document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using System.Reflection;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";          // source PDF
        const string outputPath = "image_alt.json";    // JSON output

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least five pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document has fewer than 5 pages.");
                return;
            }

            // Get page five
            Page pageFive = doc.Pages[5];

            string altText = null;

            // Iterate over images on the page. XImageCollection implements IEnumerable<XImage>.
            foreach (XImage img in pageFive.Resources.Images)
            {
                // Try to obtain the alternative text using reflection – the property name may differ
                // between Aspose.Pdf versions (e.g., "AlternativeText" directly on XImage or via ImageInfo).
                altText = GetAlternativeText(img);
                if (!string.IsNullOrEmpty(altText))
                    break; // stop after the first image with alt text
            }

            // Prepare an anonymous object for JSON serialization
            var jsonObject = new { AltText = altText };

            // Serialize with indentation for readability
            string json = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON to the output file
            File.WriteAllText(outputPath, json);
        }

        Console.WriteLine($"Alt text saved to '{outputPath}'.");
    }

    /// <summary>
    /// Retrieves the alternative text of an XImage using reflection.
    /// Works with multiple Aspose.Pdf versions where the property may be located
    /// directly on XImage ("AlternativeText") or inside an ImageInfo object.
    /// </summary>
    private static string GetAlternativeText(XImage img)
    {
        if (img == null)
            return null;

        // 1. Look for a direct "AlternativeText" property on XImage.
        PropertyInfo directProp = typeof(XImage).GetProperty("AlternativeText", BindingFlags.Public | BindingFlags.Instance);
        if (directProp != null)
        {
            return directProp.GetValue(img) as string;
        }

        // 2. Fallback to the older pattern: XImage.ImageInfo.AlternativeText
        PropertyInfo imgInfoProp = typeof(XImage).GetProperty("ImageInfo", BindingFlags.Public | BindingFlags.Instance);
        if (imgInfoProp != null)
        {
            object imgInfo = imgInfoProp.GetValue(img);
            if (imgInfo != null)
            {
                PropertyInfo altProp = imgInfo.GetType().GetProperty("AlternativeText", BindingFlags.Public | BindingFlags.Instance);
                if (altProp != null)
                {
                    return altProp.GetValue(imgInfo) as string;
                }
            }
        }

        // No alternative text found.
        return null;
    }
}
