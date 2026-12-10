// Extract Image Color Space from PDF
//
// Loads a PDF, uses ImagePlacementAbsorber to locate images, obtains each image's color space (via
// reflection for version compatibility), and writes the page number, position and color space to a
// text file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using System.Reflection;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputTxt = "image_color_type.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        using (Document doc = new Document(pdfPath))
        {
            // Extract image placements from the whole document
            var imgAbsorber = new ImagePlacementAbsorber();
            doc.Pages.Accept(imgAbsorber);

            var result = string.Empty;

            foreach (ImagePlacement placement in imgAbsorber.ImagePlacements)
            {
                // Page number is obtained via the Page property
                int pageNumber = placement.Page.Number;

                // Get colour space via reflection – works for versions that expose it
                string colorSpace = GetColorSpace(placement.Image);

                // Rectangle describing the image location on the page
                var rect = placement.Rectangle;

                result += $"Page {pageNumber}: Image at [{rect.LLX}, {rect.LLY}, {rect.URX}, {rect.URY}] – ColorSpace: {colorSpace}{Environment.NewLine}";
            }

            File.WriteAllText(outputTxt, result);
        }

        Console.WriteLine($"Image color type information written to '{outputTxt}'.");
    }

    /// <summary>
    /// Retrieves the colour space of an XImage using reflection.
    /// If the property does not exist (older Aspose.Pdf versions) it returns "Unknown".
    /// </summary>
    private static string GetColorSpace(XImage img)
    {
        if (img == null)
            return "Unknown";

        // Look for a public instance property named "ColorSpace"
        PropertyInfo prop = img.GetType().GetProperty("ColorSpace", BindingFlags.Public | BindingFlags.Instance);
        if (prop != null)
        {
            object value = prop.GetValue(img);
            return value?.ToString() ?? "Unknown";
        }

        // Fallback – some newer versions expose ImageInfo with a ColorSpace member
        PropertyInfo imgInfoProp = img.GetType().GetProperty("ImageInfo", BindingFlags.Public | BindingFlags.Instance);
        if (imgInfoProp != null)
        {
            object imgInfo = imgInfoProp.GetValue(img);
            if (imgInfo != null)
            {
                PropertyInfo csProp = imgInfo.GetType().GetProperty("ColorSpace", BindingFlags.Public | BindingFlags.Instance);
                if (csProp != null)
                {
                    object csValue = csProp.GetValue(imgInfo);
                    return csValue?.ToString() ?? "Unknown";
                }
            }
        }

        return "Unknown";
    }
}
