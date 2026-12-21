// Add Custom Aligned Table to PDF via XML Binding
//
// Shows how to insert a Table element with a custom Alignment attribute into an XML data file and
// bind it to a PDF template using Aspose.Pdf.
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
        // Paths to the source PDF, the original XML data and the final output PDF
        const string pdfTemplatePath = "template.pdf";
        const string xmlInputPath    = "data.xml";
        const string outputPdfPath   = "output.pdf";

        // Verify that the required files exist
        if (!File.Exists(pdfTemplatePath))
        {
            Console.Error.WriteLine($"Missing PDF template: {pdfTemplatePath}");
            return;
        }
        if (!File.Exists(xmlInputPath))
        {
            Console.Error.WriteLine($"Missing XML data file: {xmlInputPath}");
            return;
        }

        // Load the XML document that will be bound to the PDF
        XDocument xmlDoc = XDocument.Load(xmlInputPath);

        // Create a new <Table> element with a custom Alignment attribute
        XElement tableElement = new XElement("Table",
            new XAttribute("Alignment", "Center"), // custom alignment
            // Example content – you can adjust rows/cells as needed
            new XElement("Row",
                new XElement("Cell", "Header 1"),
                new XElement("Cell", "Header 2")
            ),
            new XElement("Row",
                new XElement("Cell", "Value 1"),
                new XElement("Cell", "Value 2")
            )
        );

        // Append the new table to the root element of the XML
        xmlDoc.Root.Add(tableElement);

        // Save the modified XML to a temporary file
        string modifiedXmlPath = Path.Combine(Path.GetDirectoryName(xmlInputPath) ?? string.Empty, "modified.xml");
        xmlDoc.Save(modifiedXmlPath);

        // Load the PDF template using the core Document API
        Document pdfDoc = new Document(pdfTemplatePath);

        // Bind the modified XML to the PDF (core API replacement for PdfFileEditor.BindXml)
        pdfDoc.BindXml(modifiedXmlPath);

        // Save the resulting PDF
        pdfDoc.Save(outputPdfPath);

        Console.WriteLine($"Successfully created PDF with bound XML: {outputPdfPath}");
    }
}
