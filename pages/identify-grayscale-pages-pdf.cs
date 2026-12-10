// Identify Grayscale Pages in a PDF and Export Their Indices
//
// The example scans each page of a PDF, checks the colour space of embedded images via reflection,
// and writes the 1‑based indices of grayscale pages to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Aspose.Pdf; // XImage and other PDF types are in this namespace

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "grayscale_pages.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // List to hold 1‑based page numbers that are grayscale
        List<string> grayPageIndices = new List<string>();

        // Always wrap Document in a using block (lifecycle rule)
        using (Document doc = new Document(inputPdfPath))
        {
            // Page indexing is 1‑based (global rule)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                if (IsPageGrayscale(page))
                {
                    grayPageIndices.Add(i.ToString());
                }
            }
        }

        // Write the list of page numbers to a text file, one per line.
        File.WriteAllLines(outputTxtPath, grayPageIndices);

        Console.WriteLine($"Grayscale pages saved to '{outputTxtPath}'.");
    }

    /// <summary>
    /// Determines whether a page can be considered grayscale.
    /// The method inspects all images on the page and checks their colour space via reflection.
    /// If any image uses a colour space other than DeviceGray, the page is treated as colour.
    /// Pages without images are assumed to be grayscale (no colour resources detected).
    /// </summary>
    private static bool IsPageGrayscale(Page page)
    {
        // If the page has no resources or no images, we treat it as grayscale.
        if (page.Resources?.Images == null || page.Resources.Images.Count == 0)
            return true;

        foreach (XImage img in page.Resources.Images)
        {
            // Use reflection to obtain ImageInfo.ColorSpace (not directly exposed).
            var imgInfoProp = img.GetType().GetProperty("ImageInfo", BindingFlags.Instance | BindingFlags.Public);
            if (imgInfoProp == null)
                continue; // cannot determine, assume safe and continue

            var imgInfo = imgInfoProp.GetValue(img);
            if (imgInfo == null)
                continue;

            var csProp = imgInfo.GetType().GetProperty("ColorSpace", BindingFlags.Instance | BindingFlags.Public);
            if (csProp == null)
                continue;

            var csValue = csProp.GetValue(imgInfo)?.ToString();
            // If the colour space is anything other than DeviceGray, the page is not grayscale.
            if (!string.Equals(csValue, "DeviceGray", StringComparison.OrdinalIgnoreCase))
                return false;
        }

        // All examined images are DeviceGray (or could not be examined), so treat as grayscale.
        return true;
    }
}
