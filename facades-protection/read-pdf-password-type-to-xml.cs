// Read PDF Password Type and Save to XML
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileInfo to obtain the password protection type of
// a PDF file and write that information to an XML document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputXml = "type.xml";

        // Verify the source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // PdfFileInfo reads file metadata without loading the full document
        PdfFileInfo pdfInfo = new PdfFileInfo(inputPdf);

        // Retrieve the password type (None, User, Owner, etc.)
        var passwordType = pdfInfo.PasswordType;

        // Build a simple XML document containing the password type value
        XDocument xmlDoc = new XDocument(
            new XElement("PasswordInfo",
                new XElement("PasswordType", passwordType.ToString())
            )
        );

        // Save the XML to the specified file
        xmlDoc.Save(outputXml);
        Console.WriteLine($"Password type written to '{outputXml}'.");
    }
}