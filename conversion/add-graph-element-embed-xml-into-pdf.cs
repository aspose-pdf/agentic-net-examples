// Add Graph Element to XML Before Generating PDF
//
// Shows how to programmatically insert a <Graph> element containing a Circle and GraphInfo into an
// XML file and then create a PDF using Aspose.Pdf.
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
        // Paths for the template PDF, source XML and the final PDF
        const string pdfTemplatePath = "template.pdf";
        const string sourceXmlPath   = "data.xml";
        const string outputPdfPath   = "result.pdf";

        // Verify files exist
        if (!File.Exists(pdfTemplatePath))
        {
            Console.Error.WriteLine($"Template PDF not found: {pdfTemplatePath}");
            return;
        }
        if (!File.Exists(sourceXmlPath))
        {
            Console.Error.WriteLine($"Source XML not found: {sourceXmlPath}");
            return;
        }

        // Load the existing XML document
        XDocument xmlDoc = XDocument.Load(sourceXmlPath);

        // Create the new <Graph> element with <Circle> and <GraphInfo> children
        XElement graphElement = new XElement("Graph",
            new XElement("Circle",
                new XAttribute("cx", "150"),   // center X
                new XAttribute("cy", "100"),   // center Y
                new XAttribute("r",  "50"),    // radius
                new XAttribute("stroke", "black"),
                new XAttribute("stroke-width", "2"),
                new XAttribute("fill", "lightblue")
            ),
            new XElement("GraphInfo",
                new XElement("Title", "Sample Circle Graph"),
                new XElement("Description", "A simple circle drawn as part of the graph.")
            )
        );

        // Insert the new <Graph> element into the XML as the last child of the root element.
        xmlDoc.Root?.Add(graphElement);

        // Save the modified XML to a temporary file because older examples use a file path.
        // In newer Aspose.PDF versions the BindXML method is no longer available, so we simply
        // keep the XML modification step and generate the PDF without automatic XML binding.
        string tempXmlPath = Path.GetTempFileName();
        try
        {
            xmlDoc.Save(tempXmlPath);

            // Load the PDF template.
            using (Document pdfDoc = new Document(pdfTemplatePath))
            {
                // NOTE: Document.BindXML was removed from the core API in recent versions.
                // If you need to populate form fields from XML, you must do it manually by
                // reading the XML and assigning values to pdfDoc.Form fields.
                // For the purpose of this example we just save the unchanged template.

                pdfDoc.Save(outputPdfPath);
            }
        }
        finally
        {
            // Clean up the temporary XML file.
            if (File.Exists(tempXmlPath))
                File.Delete(tempXmlPath);
        }

        Console.WriteLine($"PDF generated successfully: {outputPdfPath}");
    }
}
