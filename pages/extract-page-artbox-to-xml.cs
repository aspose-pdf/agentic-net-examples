// Extract Page ArtBox Dimensions to XML
//
// Loads a PDF, iterates through each page, retrieves the ArtBox (or MediaBox) dimensions, and
// writes the page number and box coordinates to an XML file.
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
        const string outputXml = "pages.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create the root element for the XML document
            XElement pagesRoot = new XElement("Pages");

            // Iterate pages using 1‑based indexing (Aspose.Pdf uses 1‑based page numbers)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Retrieve the ArtBox; if not defined fall back to MediaBox
                Aspose.Pdf.Rectangle artBox = page.ArtBox ?? page.MediaBox;

                // Build an XML element with page number and ArtBox coordinates
                XElement pageElement = new XElement("Page",
                    new XAttribute("Number", i),
                    new XAttribute("LLX", artBox.LLX),
                    new XAttribute("LLY", artBox.LLY),
                    new XAttribute("URX", artBox.URX),
                    new XAttribute("URY", artBox.URY));

                pagesRoot.Add(pageElement);
            }

            // Assemble the full XML document
            XDocument xmlDoc = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                pagesRoot);

            // Save the XML file (standard .NET XML saving, no Aspose.Pdf Save needed)
            xmlDoc.Save(outputXml);

            Console.WriteLine($"Page ArtBox data saved to '{outputXml}'.");
        }
    }
}