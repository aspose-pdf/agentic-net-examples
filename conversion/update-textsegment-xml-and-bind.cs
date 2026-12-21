// Update TextSegment Text in PDF XML Before Binding
//
// Shows how to locate a TextSegment element by its Id in a PDF's XML representation, change its
// text, and then bind the modified XML to create a new PDF.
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
        // Paths for the source XML, the output PDF and the Id of the TextSegment to modify
        const string xmlPath = "source.xml";
        const string outputPdf = "updated.pdf";
        const string targetId = "segment123"; // replace with the actual Id value

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Load the XML representation of the PDF
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.Load(xmlPath);

        // Locate the TextSegment element with the specified Id attribute
        XmlNode textSegment = xmlDoc.SelectSingleNode($"//TextSegment[@Id='{targetId}']");
        if (textSegment == null)
        {
            Console.Error.WriteLine($"TextSegment with Id='{targetId}' not found.");
            return;
        }

        // Update the text content of the found TextSegment
        textSegment.InnerText = "This is the new text for the segment.";

        // Save the modified XML to a temporary file because Document.BindXml expects a file path
        string tempXmlPath = Path.GetTempFileName();
        xmlDoc.Save(tempXmlPath);

        // Create a new PDF document and bind the modified XML to it
        using (Document pdfDoc = new Document())
        {
            pdfDoc.BindXml(tempXmlPath);
            pdfDoc.Save(outputPdf);
        }

        // Clean up the temporary XML file
        try { File.Delete(tempXmlPath); } catch { /* ignore cleanup errors */ }

        Console.WriteLine($"PDF generated successfully: {outputPdf}");
    }
}
