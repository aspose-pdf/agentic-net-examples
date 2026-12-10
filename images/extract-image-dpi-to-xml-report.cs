// Extract Image DPI from PDF and Generate XML Report
//
// The example opens a PDF, extracts the X and Y DPI values of each image using
// ImagePlacementAbsorber, and writes the data to an XML report.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using System.Xml.Linq;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string xmlReportPath = "image_dpi_report.xml";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Create XML document with root element <Images>
        XDocument report = new XDocument(new XElement("Images"));

        // Open PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Iterate over all pages (1‑based indexing)
            for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
            {
                Page page = pdfDoc.Pages[pageNum];

                // Use ImagePlacementAbsorber to get placement information (including DPI)
                ImagePlacementAbsorber absorber = new ImagePlacementAbsorber();
                page.Accept(absorber);

                int imageIndex = 0;
                foreach (ImagePlacement placement in absorber.ImagePlacements)
                {
                    double dpiX = 0;
                    double dpiY = 0;
                    if (placement?.Resolution != null)
                    {
                        dpiX = placement.Resolution.X;
                        dpiY = placement.Resolution.Y;
                    }

                    // Add an <Image> element to the XML report
                    XElement imageElement = new XElement("Image",
                        new XAttribute("Page", pageNum),
                        new XAttribute("Index", imageIndex),
                        new XAttribute("DpiX", dpiX),
                        new XAttribute("DpiY", dpiY));

                    report.Root.Add(imageElement);
                    imageIndex++;
                }
            }
        }

        // Save the XML report
        report.Save(xmlReportPath);
        Console.WriteLine($"Image DPI report saved to '{xmlReportPath}'.");
    }
}
