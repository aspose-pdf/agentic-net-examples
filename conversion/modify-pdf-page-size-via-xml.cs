// Set PDF Page Size from XML and Save Document
//
// Demonstrates loading a PDF structure from an XML file, modifying the first page's Width and
// Height via PageInfo, and saving the result as a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string xmlPath = "input.xml";
        const string pdfPath = "output.pdf";

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Load the PDF structure from the XML representation
        XmlLoadOptions loadOptions = new XmlLoadOptions();
        using (Document doc = new Document(xmlPath, loadOptions))
        {
            // Ensure the document contains at least one page
            if (doc.Pages.Count == 0)
            {
                Console.Error.WriteLine("The loaded document contains no pages.");
                return;
            }

            // Access the first page (1‑based indexing) and its PageInfo
            Page page = doc.Pages[1];
            PageInfo pageInfo = page.PageInfo;

            // Set custom dimensions (example values in points)
            pageInfo.Width = 595;   // width
            pageInfo.Height = 842;  // height

            // Save the modified document as PDF
            doc.Save(pdfPath);
        }

        Console.WriteLine($"PDF successfully saved to '{pdfPath}'.");
    }
}