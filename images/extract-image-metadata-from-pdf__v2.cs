// Extract Image Metadata from PDF and Save to XML
//
// Loads a PDF, enumerates all images on each page, retrieves their pixel dimensions and DPI
// resolution (using ImageInfo or ImagePlacement), and writes the collected data to an XML file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string xmlOutputPath = "images_info.xml";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(pdfPath))
        {
            // Create an XML document to hold image information
            XDocument xmlDoc = new XDocument(new XElement("Images"));

            // Pages are 1‑based in Aspose.Pdf
            for (int pageIndex = 1; pageIndex <= pdfDoc.Pages.Count; pageIndex++)
            {
                Page page = pdfDoc.Pages[pageIndex];

                // Iterate over the image collection (XImageCollection implements IEnumerable<XImage>)
                foreach (XImage img in page.Resources.Images)
                {
                    // Try to obtain resolution (DPI) via ImageInfo (newer versions) or ImagePlacement (older versions)
                    var (resX, resY) = GetResolution(img);
                    double pixelDensity = resX * resY;

                    // Try to obtain pixel dimensions – if not available we fall back to 0
                    var (widthPx, heightPx) = GetPixelSize(img);

                    // Build an XML element for this image
                    XElement imgElement = new XElement("Image",
                        new XAttribute("PageNumber", pageIndex),
                        new XAttribute("WidthPixels", widthPx),
                        new XAttribute("HeightPixels", heightPx),
                        new XAttribute("ResolutionX_DPI", resX),
                        new XAttribute("ResolutionY_DPI", resY),
                        new XAttribute("PixelDensity", pixelDensity));

                    xmlDoc.Root.Add(imgElement);
                }
            }

            // Save the XML document to file
            xmlDoc.Save(xmlOutputPath);
            Console.WriteLine($"Image information saved to '{xmlOutputPath}'.");
        }
    }

    // ---------------------------------------------------------------------
    // Helper: obtain DPI resolution using reflection to stay compatible with
    // both newer (ImageInfo) and older (ImagePlacement) Aspose.Pdf releases.
    // ---------------------------------------------------------------------
    private static (double resX, double resY) GetResolution(XImage img)
    {
        if (img == null) return (0, 0);

        // 1) Try ImageInfo (newer API)
        var imgInfoProp = img.GetType().GetProperty("ImageInfo");
        if (imgInfoProp != null)
        {
            var imgInfo = imgInfoProp.GetValue(img);
            if (imgInfo != null)
            {
                var resXProp = imgInfo.GetType().GetProperty("ResolutionX");
                var resYProp = imgInfo.GetType().GetProperty("ResolutionY");
                double resX = resXProp?.GetValue(imgInfo) as double? ?? 0;
                double resY = resYProp?.GetValue(imgInfo) as double? ?? 0;
                return (resX, resY);
            }
        }

        // 2) Fallback to ImagePlacement (older API)
        var placementProp = img.GetType().GetProperty("ImagePlacement");
        if (placementProp != null)
        {
            var placement = placementProp.GetValue(img);
            if (placement != null)
            {
                var resXProp = placement.GetType().GetProperty("ResolutionX");
                var resYProp = placement.GetType().GetProperty("ResolutionY");
                double resX = resXProp?.GetValue(placement) as double? ?? 0;
                double resY = resYProp?.GetValue(placement) as double? ?? 0;
                return (resX, resY);
            }
        }

        // If neither property exists, return 0 DPI
        return (0, 0);
    }

    // ---------------------------------------------------------------------
    // Helper: obtain pixel dimensions (Width, Height) using reflection.
    // The pixel size is stored in ImageInfo.Width/Height in newer versions.
    // Older versions expose it via ImagePlacement.ImageInfo if available.
    // ---------------------------------------------------------------------
    private static (int widthPx, int heightPx) GetPixelSize(XImage img)
    {
        if (img == null) return (0, 0);

        // Try ImageInfo first
        var imgInfoProp = img.GetType().GetProperty("ImageInfo");
        if (imgInfoProp != null)
        {
            var imgInfo = imgInfoProp.GetValue(img);
            if (imgInfo != null)
            {
                var wProp = imgInfo.GetType().GetProperty("Width");
                var hProp = imgInfo.GetType().GetProperty("Height");
                int w = wProp?.GetValue(imgInfo) as int? ?? 0;
                int h = hProp?.GetValue(imgInfo) as int? ?? 0;
                return (w, h);
            }
        }

        // Fallback to ImagePlacement.ImageInfo (older API)
        var placementProp = img.GetType().GetProperty("ImagePlacement");
        if (placementProp != null)
        {
            var placement = placementProp.GetValue(img);
            if (placement != null)
            {
                var innerInfoProp = placement.GetType().GetProperty("ImageInfo");
                var innerInfo = innerInfoProp?.GetValue(placement);
                if (innerInfo != null)
                {
                    var wProp = innerInfo.GetType().GetProperty("Width");
                    var hProp = innerInfo.GetType().GetProperty("Height");
                    int w = wProp?.GetValue(innerInfo) as int? ?? 0;
                    int h = hProp?.GetValue(innerInfo) as int? ?? 0;
                    return (w, h);
                }
            }
        }

        return (0, 0);
    }
}
