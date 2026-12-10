// Compute Average Image Size in PDF and Export to XML
//
// Opens a PDF, extracts all ImagePlacement objects, calculates the average image width and height,
// and saves the averages to an XML file.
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
        const string inputPdfPath = "input.pdf";
        const string outputXmlPath = "image_averages.xml";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            double totalWidth = 0.0;
            double totalHeight = 0.0;
            int imageCount = 0;

            // Iterate over all pages and collect ImagePlacement objects via ImagePlacementAbsorber
            foreach (Page page in pdfDoc.Pages)
            {
                var absorber = new ImagePlacementAbsorber();
                page.Accept(absorber);

                foreach (ImagePlacement placement in absorber.ImagePlacements)
                {
                    // The Rectangle property holds the image bounds (Width & Height are in points)
                    totalWidth += placement.Rectangle.Width;
                    totalHeight += placement.Rectangle.Height;
                    imageCount++;
                }
            }

            double avgWidth = imageCount > 0 ? totalWidth / imageCount : 0.0;
            double avgHeight = imageCount > 0 ? totalHeight / imageCount : 0.0;

            // Build the XML document with the computed averages
            XDocument xmlDoc = new XDocument(
                new XElement("ImageAverages",
                    new XElement("AverageWidth", avgWidth),
                    new XElement("AverageHeight", avgHeight)
                )
            );

            // Save the XML file
            xmlDoc.Save(outputXmlPath);
            Console.WriteLine($"Averages saved to '{outputXmlPath}'.");
        }
    }
}
