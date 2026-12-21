// Convert XML to PDF with Custom Page Settings
//
// This example loads a PDF document from its XML representation, sets portrait orientation with
// custom margins using PageInfo, and saves the result as a PDF file.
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

        // Load the XML representation of a PDF and bind it to a Document
        using (Document doc = new Document(xmlPath, new XmlLoadOptions()))
        {
            // Define custom page settings: portrait orientation and specific margins
            doc.PageInfo = new PageInfo
            {
                IsLandscape = false,
                Margin = new MarginInfo
                {
                    Top = 20,
                    Bottom = 20,
                    Left = 30,
                    Right = 30
                }
            };

            // Save the resulting PDF
            doc.Save(pdfPath);
        }

        Console.WriteLine($"PDF saved to '{pdfPath}'.");
    }
}