// Create PDF from XML Using Aspose.Pdf
//
// Demonstrates loading an XML file that follows Aspose.Pdf's XML schema, binding it to a Document
// object, and saving the resulting PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string xmlPath = "graphics.xml";
        const string pdfPath = "output.pdf";

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Load the XML file that follows Aspose.Pdf's XML schema
        XmlLoadOptions loadOptions = new XmlLoadOptions();

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document(xmlPath, loadOptions))
        {
            // Save the bound document as PDF
            doc.Save(pdfPath);
        }

        Console.WriteLine($"PDF successfully saved to '{pdfPath}'.");
    }
}