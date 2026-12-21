// Generate PDF from XML using XSLT with Custom Filename
//
// Demonstrates how to load an XML file, apply an XSLT template to it, and save the resulting PDF
// with a custom file name using Aspose.Pdf.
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
        const string xsltPath = "template.xslt";
        const string outputPath = "custom_name.pdf";

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }
        if (!File.Exists(xsltPath))
        {
            Console.Error.WriteLine($"XSLT file not found: {xsltPath}");
            return;
        }

        try
        {
            using (Document pdfDoc = new Document())
            {
                // Bind the XML data with the XSLT template to generate PDF content
                pdfDoc.BindXml(xmlPath, xsltPath);
                // Save the PDF with the desired custom name
                pdfDoc.Save(outputPath);
            }

            Console.WriteLine($"PDF successfully saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}