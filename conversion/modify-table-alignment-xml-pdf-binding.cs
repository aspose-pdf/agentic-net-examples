// Update Table Alignment in XML and Generate PDF
//
// The example loads an XML file, changes the Alignment attribute of a Table element, and then binds
// the modified XML to a new PDF document using Aspose.Pdf before saving it.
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
        const string xmlPath = "input.xml";
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Load the XML document
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.Load(xmlPath);

        // Locate the <Table> element with a specific Id attribute
        // Adjust the Id value ("myTable") as needed for your scenario
        XmlElement tableElement = xmlDoc.SelectSingleNode("//Table[@Id='myTable']") as XmlElement;
        if (tableElement == null)
        {
            Console.Error.WriteLine("Table element with Id='myTable' not found.");
            return;
        }

        // Modify (or add) the Alignment attribute
        tableElement.SetAttribute("Alignment", "Center");

        // Serialize the modified XML back to a string
        string modifiedXml;
        using (StringWriter sw = new StringWriter())
        {
            xmlDoc.Save(sw);
            modifiedXml = sw.ToString();
        }

        // Bind the XML data to a new PDF document and save it
        using (Document pdfDoc = new Document())
        {
            // BindXml binds the XML data to the PDF (template can be embedded in the XML)
            pdfDoc.BindXml(modifiedXml);
            pdfDoc.Save(outputPdfPath); // PDF format, no SaveOptions needed
        }

        Console.WriteLine($"PDF successfully saved to '{outputPdfPath}'.");
    }
}