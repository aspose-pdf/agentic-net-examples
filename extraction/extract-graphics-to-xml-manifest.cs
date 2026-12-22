// Extract Graphic Elements from PDF Page and Create XML Manifest
//
// The example loads a PDF, uses Aspose.Pdf's GraphicsAbsorber to collect all graphic elements on
// page 25, and writes an XML manifest containing each element's ID, bounding rectangle, and the
// list of operator types.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Vector;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputXml = "manifest.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // GraphicsAbsorber lives in Aspose.Pdf.Vector
            using (GraphicsAbsorber absorber = new GraphicsAbsorber())
            {
                // Visit the specific page (1‑based index)
                absorber.Visit(doc.Pages[25]);

                // Create the root element for the XML manifest
                XElement manifestRoot = new XElement("GraphicsManifest");

                int elementCounter = 0; // fallback ID generator because GraphicElement has no Id property

                // Iterate over all graphic elements collected from page 25
                foreach (GraphicElement gElem in absorber.Elements)
                {
                    // Rectangle of the element
                    Aspose.Pdf.Rectangle rect = gElem.Rectangle;
                    string rectString = $"{rect.LLX},{rect.LLY},{rect.URX},{rect.URY}";

                    // Operators collection – represent each operator by its type name
                    string operatorsString = string.Join(", ", gElem.Operators.Select(op => op.GetType().Name));

                    // Build an XML element for the current graphic element
                    XElement element = new XElement("GraphicsObject",
                        new XAttribute("Id", elementCounter++), // generated sequential ID
                        new XAttribute("Rectangle", rectString),
                        new XAttribute("Operators", operatorsString));

                    manifestRoot.Add(element);
                }

                // Save the XML manifest to disk
                XDocument xmlDoc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), manifestRoot);
                xmlDoc.Save(outputXml);
            }
        }

        Console.WriteLine($"XML manifest saved to '{outputXml}'.");
    }
}
