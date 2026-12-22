// Extract PDF Fonts and Save to XML
//
// Demonstrates loading a PDF with Aspose.Pdf, retrieving all fonts via FontUtilities, and creating
// an XML file that lists each font name.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string xmlPath = "fonts.xml";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(pdfPath))
        {
            // Retrieve all fonts used in the PDF via FontUtilities
            Font[] fonts = doc.FontUtilities.GetAllFonts();

            // Create the root XML element
            XElement root = new XElement("Fonts");

            // Iterate over the fonts and add their names to the XML
            foreach (var font in fonts)
            {
                string name = font.FontName ?? "Unnamed";
                XElement fontElement = new XElement("Font",
                    new XElement("FontName", name));
                root.Add(fontElement);
            }

            // Build the XML document and save it
            XDocument xmlDoc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
            xmlDoc.Save(xmlPath);
        }

        Console.WriteLine($"Font list saved to '{xmlPath}'.");
    }
}
