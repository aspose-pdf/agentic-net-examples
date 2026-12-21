// Set Custom Page Size via XML Binding in PDF
//
// Shows how to export a PDF to XML, change the PageInfo Height and Width attributes, and bind the
// modified XML back to generate a PDF with custom page dimensions.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Xml.Linq;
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

        // Load the original PDF and export its structure to XML
        using (Document srcDoc = new Document(inputPdfPath))
        {
            srcDoc.Save(tempXmlPath, new XmlSaveOptions());
        }

        // Load the XML, modify PageInfo Height and Width, then bind back to a PDF
        XDocument xmlDoc = XDocument.Load(tempXmlPath);

        // Find all PageInfo elements (there may be one per page) and set custom dimensions
        foreach (XElement pageInfo in xmlDoc.Descendants("PageInfo"))
        {
            // Set desired dimensions (values are in points; 1 inch = 72 points)
            pageInfo.SetAttributeValue("Height", "842"); // e.g., A4 height in points
            pageInfo.SetAttributeValue("Width",  "595"); // e.g., A4 width in points
        }

        // Convert the modified XML back to a string
        string modifiedXml = xmlDoc.Declaration + xmlDoc.ToString();

        // Bind the modified XML to a new PDF document and save it
        using (Document newDoc = new Document())
        {
            newDoc.BindXml(modifiedXml);
            newDoc.Save(outputPdfPath);
        }

        // Clean up temporary XML file
        try { File.Delete(tempXmlPath); } catch { /* ignore cleanup errors */ }

        Console.WriteLine($"PDF saved with custom page size to '{outputPdfPath}'.");
    }
}