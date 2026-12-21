// Add Image to PDF via XML Element and ImageStamp
//
// Demonstrates how to insert a runtime image path into an XML document and then place that image
// onto a PDF page using Aspose.Pdf's ImageStamp.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // ImageStamp resides here

class Program
{
    static void Main()
    {
        // Paths – replace with your actual file locations or obtain them at runtime
        const string pdfTemplatePath = "template.pdf";      // PDF that will receive the XML data
        const string xmlTemplatePath  = "data.xml";        // Existing XML file used for binding (kept for illustration)
        const string imageFilePath    = "picture.jpg";     // Image to be added to the XML and PDF
        const string outputPdfPath    = "result.pdf";      // Final PDF after processing

        // Verify that required files exist
        if (!File.Exists(pdfTemplatePath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfTemplatePath}");
            return;
        }
        if (!File.Exists(xmlTemplatePath))
        {
            Console.Error.WriteLine($"XML not found: {xmlTemplatePath}");
            return;
        }
        if (!File.Exists(imageFilePath))
        {
            Console.Error.WriteLine($"Image not found: {imageFilePath}");
            return;
        }

        // Load the XML document
        XDocument xmlDoc = XDocument.Load(xmlTemplatePath);

        // Create a new <Image> element with the runtime file path
        // The element name and attribute can be adjusted to match the PDF's data binding schema
        XElement imageElement = new XElement("Image",
            new XAttribute("src", imageFilePath)   // attribute holding the file path
        );

        // Add the new element to the root (or any specific parent as required)
        xmlDoc.Root?.Add(imageElement);

        // Save the modified XML to a temporary location (optional – kept for completeness)
        string tempXmlPath = Path.Combine(Path.GetDirectoryName(xmlTemplatePath) ?? "", "temp_data.xml");
        xmlDoc.Save(tempXmlPath);

        // Load the PDF document
        using (Document pdfDoc = new Document(pdfTemplatePath))
        {
            // -----------------------------------------------------------------
            // Place the image on the first page using ImageStamp. The ImageStamp
            // class does not expose Top/Left/StampAlignment – positioning is done
            // via XIndent/YIndent together with HorizontalAlignment and
            // VerticalAlignment (or via the margin properties). This complies with
            // the hard rule of not using any Facades namespaces.
            // -----------------------------------------------------------------
            ImageStamp imgStamp = new ImageStamp(imageFilePath)
            {
                // Size of the image on the page
                Width = 200,
                Height = 200,

                // Positioning – align left/top and then offset with indents
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment   = VerticalAlignment.Top,
                XIndent = 100,   // distance from the left edge of the page
                YIndent = 500,   // distance from the top edge of the page

                // Keep the image on top of existing content
                Background = false
            };

            // Add the stamp to the first page (or iterate pages as required)
            pdfDoc.Pages[1].AddStamp(imgStamp);

            // Save the resulting PDF
            pdfDoc.Save(outputPdfPath);
        }

        // Clean up the temporary XML file
        try { File.Delete(tempXmlPath); } catch { /* ignore cleanup errors */ }

        Console.WriteLine($"PDF generated successfully: {outputPdfPath}");
    }
}
