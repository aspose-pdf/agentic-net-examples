using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string xmlPath = "output.xml";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        bool hasEditPassword;

        // PdfFileInfo implements IDisposable; wrap in using for deterministic disposal
        using (PdfFileInfo info = new PdfFileInfo(pdfPath))
        {
            hasEditPassword = info.HasEditPassword;
        }

        // Create XML document with the result
        XDocument xmlDoc = new XDocument(
            new XElement("PdfInfo",
                new XElement("HasEditPassword", hasEditPassword)
            )
        );

        // Save the XML file
        xmlDoc.Save(xmlPath);
        Console.WriteLine($"Result saved to '{xmlPath}'. HasEditPassword = {hasEditPassword}");
    }
}