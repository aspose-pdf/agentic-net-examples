// Extract PDF Page CropBox to XML
//
// Opens a PDF with Aspose.Pdf, reads each page's CropBox (fallback to MediaBox), and writes the
// coordinates to an XML file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputXml = "pages_cropbox.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create the root XML element that will hold page information
            XElement root = new XElement("Pages");

            // Aspose.Pdf uses 1‑based page indexing
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // CropBox may be null; if not defined, fall back to MediaBox
                Aspose.Pdf.Rectangle cropBox = page.CropBox ?? page.MediaBox;

                // Build XML for the current page
                XElement pageElement = new XElement("Page",
                    new XAttribute("Number", i),
                    new XElement("CropBox",
                        new XAttribute("LLX", cropBox.LLX),
                        new XAttribute("LLY", cropBox.LLY),
                        new XAttribute("URX", cropBox.URX),
                        new XAttribute("URY", cropBox.URY)));

                root.Add(pageElement);
            }

            // Save the XML document to disk
            XDocument xmlDoc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
            xmlDoc.Save(outputXml);
            Console.WriteLine($"CropBox data saved to '{outputXml}'.");
        }
    }
}