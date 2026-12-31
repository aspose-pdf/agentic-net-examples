// Export PDF Form Field Font Details to XML
//
// Loads a PDF, iterates through its form fields, extracts each field's font name and size from the
// default appearance, and writes the information to a fonts.xml file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputXmlPath = "fonts.xml";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document actually contains a form
            if (doc.Form == null || doc.Form.Fields == null || !doc.Form.Fields.Any())
            {
                Console.WriteLine("No form fields found in the PDF.");
                return;
            }

            // Prepare XML document
            XDocument xmlDoc = new XDocument(new XElement("Fonts"));

            foreach (Field field in doc.Form.Fields)
            {
                // DefaultAppearance holds font information directly (no TextState)
                var da = field.DefaultAppearance;
                if (da == null)
                    continue; // No appearance information for this field

                string fontName = da.FontName ?? string.Empty;
                double fontSize = da.FontSize;

                // Optionally resolve the Font object if you need more details
                // Font font = FontRepository.FindFont(fontName);

                XElement fieldElement = new XElement("Field",
                    new XAttribute("Name", field.Name ?? string.Empty),
                    new XElement("FontName", fontName),
                    new XElement("FontSize", fontSize.ToString())
                );

                xmlDoc.Root.Add(fieldElement);
            }

            // Save the XML document
            xmlDoc.Save(outputXmlPath);
            Console.WriteLine($"Font details exported to '{outputXmlPath}'.");
        }
    }
}
