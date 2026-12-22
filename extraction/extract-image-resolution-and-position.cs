// Extract Image Placement Data from PDF Page and Save to XML
//
// The example loads a PDF, uses ImagePlacementAbsorber to collect image resolution and rectangle
// information from page 9, and writes the extracted data to an XML file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputXmlPath = "image_metadata.xml";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block to ensure deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Verify that page 9 exists (pages are 1‑based)
            if (pdfDoc.Pages.Count < 9)
            {
                Console.Error.WriteLine("The document has fewer than 9 pages.");
                return;
            }

            // Create the absorber that collects image placement information
            ImagePlacementAbsorber absorber = new ImagePlacementAbsorber();

            // Apply the absorber to page 9
            pdfDoc.Pages[9].Accept(absorber);

            // Build an XML document with the collected data
            XElement rootElement = new XElement("Images");

            foreach (var placement in absorber.ImagePlacements)
            {
                // Image resolution (DPI). If the Resolution object is null, default to 0.
                double resolutionX = placement.Resolution?.X ?? 0;
                double resolutionY = placement.Resolution?.Y ?? 0;
                // For simplicity we store the horizontal DPI; you can store both if needed.
                double resolution = resolutionX;

                // Rectangle describing the image position on the page (Aspose.Pdf.Rectangle)
                Aspose.Pdf.Rectangle rect = placement.Rectangle;

                XElement imageElement = new XElement("Image",
                    new XElement("Page", 9),
                    new XElement("Resolution", resolution),
                    new XElement("Rectangle",
                        new XElement("LLX", rect.LLX),
                        new XElement("LLY", rect.LLY),
                        new XElement("URX", rect.URX),
                        new XElement("URY", rect.URY)
                    )
                );

                rootElement.Add(imageElement);
            }

            // Save the XML to file
            XDocument xmlDoc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), rootElement);
            xmlDoc.Save(outputXmlPath);
        }

        Console.WriteLine($"Image metadata written to '{outputXmlPath}'.");
    }
}
