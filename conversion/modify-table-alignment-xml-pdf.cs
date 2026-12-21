// Programmatically change the Alignment attribute of a Table element in the XML before binding.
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
        const string inputPdf = "input.pdf";
        const string tempXml = "temp.xml";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Export the PDF to XML using XmlSaveOptions
        using (Document pdfDoc = new Document(inputPdf))
        {
            pdfDoc.Save(tempXml, new XmlSaveOptions());
        }

        // Load the XML, locate Table elements, and change the Alignment attribute
        XDocument xDoc = XDocument.Load(tempXml);
        foreach (XElement table in xDoc.Descendants("Table"))
        {
            table.SetAttributeValue("Alignment", "Center"); // set desired alignment
        }
        xDoc.Save(tempXml); // overwrite the temporary XML with the modification

        // Bind the modified XML back to a PDF document using XmlLoadOptions
        using (Document boundDoc = new Document(tempXml, new XmlLoadOptions()))
        {
            boundDoc.Save(outputPdf);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPdf}'.");
    }
}