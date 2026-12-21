// Convert XML to PDF with Custom Landscape Page Size
//
// Demonstrates loading an XML file into an Aspose.Pdf Document, adding a new page with landscape
// orientation and custom dimensions, and saving the result as a PDF.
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

        // Load the XML file into a PDF document.
        // XmlLoadOptions is used to tell Aspose.Pdf that the source is XML.
        using (Document doc = new Document(xmlPath, new XmlLoadOptions()))
        {
            // Add a new page and then set its custom size and landscape orientation.
            Page page = doc.Pages.Add();
            page.PageInfo.IsLandscape = true;
            page.PageInfo.Width = 800;   // width in points
            page.PageInfo.Height = 600;  // height in points

            // Save the resulting document as PDF.
            doc.Save(pdfPath);
        }

        Console.WriteLine($"PDF saved to '{pdfPath}'.");
    }
}
