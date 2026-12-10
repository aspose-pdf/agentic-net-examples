// Retrieve PDF Password Type and Save Summary as XML
//
// The example binds a PDF file to PdfFileInfo, reads its PasswordType (None, User, Owner, Both) and
// writes an XML summary containing the file name and password type.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string xmlPath = "summary.xml";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Bind the PDF file to PdfFileInfo to access security information
        PdfFileInfo pdfInfo = new PdfFileInfo();
        pdfInfo.BindPdf(pdfPath);

        // Retrieve the password type (None, User, Owner, Both)
        var passwordType = pdfInfo.PasswordType;

        // Create an XML document summarizing the password type
        XDocument summary = new XDocument(
            new XElement("PdfSecuritySummary",
                new XElement("FileName", Path.GetFileName(pdfPath)),
                new XElement("PasswordType", passwordType.ToString())
            )
        );

        // Save the XML summary
        summary.Save(xmlPath);
        Console.WriteLine($"Summary saved to '{xmlPath}'.");
    }
}