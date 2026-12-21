// Insert HtmlFragment with CDATA into PDF via XML
//
// Shows how to export a PDF to XML, add an HtmlFragment element containing CDATA‑wrapped HTML, and
// bind the modified XML back to generate a new PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Xml;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string tempXmlPath   = "temp.xml";
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the source PDF and export its structure to XML
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            pdfDoc.Save(tempXmlPath, new XmlSaveOptions());
        }

        // Load the XML, insert an HtmlFragment element with CDATA-wrapped HTML
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.Load(tempXmlPath);

        // Create <HtmlFragment> element
        XmlElement htmlFragment = xmlDoc.CreateElement("HtmlFragment");

        // CDATA section containing the HTML snippet
        string htmlContent = "<p>This is <b>sample</b> HTML inside CDATA.</p>";
        XmlCDataSection cdata = xmlDoc.CreateCDataSection(htmlContent);
        htmlFragment.AppendChild(cdata);

        // Append the new element to the root of the XML document
        xmlDoc.DocumentElement.AppendChild(htmlFragment);

        // Save the modified XML back to the temporary file
        xmlDoc.Save(tempXmlPath);

        // Bind the modified XML back to a PDF document and save the result
        using (Document boundDoc = new Document())
        {
            boundDoc.BindXml(tempXmlPath);
            boundDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF with inserted HtmlFragment saved to '{outputPdfPath}'.");
    }
}