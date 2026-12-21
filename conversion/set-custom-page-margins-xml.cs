// Set Custom Page Margins via XML and Save PDF
//
// Demonstrates exporting a PDF to XML, modifying the PageInfo margin attributes, and binding the
// updated XML back to create a new PDF with custom margins.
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

        // 1. Load the source PDF and export its structure to XML.
        using (Document srcDoc = new Document(inputPdfPath))
        {
            // Save as XML using the proper XmlSaveOptions subclass.
            srcDoc.Save(tempXmlPath, new XmlSaveOptions());
        }

        // 2. Load the generated XML and modify PageInfo margin values.
        XDocument xmlDoc = XDocument.Load(tempXmlPath);

        // Example custom margins (in points). Adjust as needed.
        const string leftMargin   = "15";
        const string rightMargin  = "15";
        const string topMargin    = "30";
        const string bottomMargin = "30";

        foreach (XElement pageInfo in xmlDoc.Descendants("PageInfo"))
        {
            XElement margin = pageInfo.Element("Margin");
            if (margin != null)
            {
                margin.SetAttributeValue("Left",   leftMargin);
                margin.SetAttributeValue("Right",  rightMargin);
                margin.SetAttributeValue("Top",    topMargin);
                margin.SetAttributeValue("Bottom", bottomMargin);
            }
            else
            {
                // If <Margin> element does not exist, create it with the desired attributes.
                margin = new XElement("Margin",
                    new XAttribute("Left",   leftMargin),
                    new XAttribute("Right",  rightMargin),
                    new XAttribute("Top",    topMargin),
                    new XAttribute("Bottom", bottomMargin));
                pageInfo.Add(margin);
            }
        }

        // Save the modified XML back to the temporary file.
        xmlDoc.Save(tempXmlPath);

        // 3. Bind the modified XML to a new PDF document and save the result.
        using (Document resultDoc = new Document())
        {
            // BindXml loads the PDF structure from the XML representation.
            resultDoc.BindXml(tempXmlPath);
            resultDoc.Save(outputPdfPath);
        }

        // Clean up the temporary XML file if desired.
        try { File.Delete(tempXmlPath); } catch { /* ignore cleanup errors */ }

        Console.WriteLine($"PDF with custom margins saved to '{outputPdfPath}'.");
    }
}