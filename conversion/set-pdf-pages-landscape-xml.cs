// Set PDF Pages to Landscape via XML Manipulation
//
// Exports a PDF to XML, updates each PageInfo element to landscape orientation, then binds the
// modified XML back to create a new PDF with landscape pages.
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
        const string inputPdf = "input.pdf";
        const string tempXml = "temp.xml";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Export the PDF to XML
        using (Document doc = new Document(inputPdf))
        {
            XmlSaveOptions xmlOpts = new XmlSaveOptions();
            doc.Save(tempXml, xmlOpts);
        }

        // Load the XML, set IsLandscape="true" on every PageInfo element
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.Load(tempXml);
        XmlNodeList pageInfoNodes = xmlDoc.GetElementsByTagName("PageInfo");
        foreach (XmlNode pageInfo in pageInfoNodes)
        {
            XmlAttribute attr = pageInfo.Attributes["IsLandscape"];
            if (attr == null)
            {
                attr = xmlDoc.CreateAttribute("IsLandscape");
                pageInfo.Attributes.Append(attr);
            }
            attr.Value = "true";
        }

        // Save the modified XML back to the temporary file
        xmlDoc.Save(tempXml);

        // Bind the modified XML to a new PDF document and save it
        using (Document doc = new Document())
        {
            doc.BindXml(tempXml);
            doc.Save(outputPdf);
        }

        // Optional cleanup of the temporary XML file
        try { File.Delete(tempXml); } catch { }

        Console.WriteLine($"Saved PDF with landscape pages to '{outputPdf}'.");
    }
}
