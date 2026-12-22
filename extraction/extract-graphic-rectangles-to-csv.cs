// Extract Graphic Element Rectangles from PDF Page to CSV
//
// Loads a PDF, uses GraphicsAbsorber to collect graphic elements on page 6, extracts each element's
// rectangle coordinates, and writes them to a CSV report.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Vector; // GraphicsAbsorber lives here

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string csvReport = "page6_graphics.csv";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Ensure the document has at least 6 pages (1‑based indexing)
            if (doc.Pages.Count < 6)
            {
                Console.Error.WriteLine("Document does not contain page 6.");
                return;
            }

            // Get page 6
            Page page6 = doc.Pages[6];

            // Absorb graphic elements from the page using the Vector API
            using (GraphicsAbsorber graphicsAbsorber = new GraphicsAbsorber())
            {
                graphicsAbsorber.Visit(page6); // Page.Accept does not have an overload for GraphicsAbsorber

                // Prepare CSV writer
                using (StreamWriter writer = new StreamWriter(csvReport))
                {
                    // Write CSV header
                    writer.WriteLine("Index,LLX,LLY,URX,URY");

                    // Iterate through each graphic element
                    int index = 0;
                    foreach (GraphicElement element in graphicsAbsorber.Elements)
                    {
                        // Each graphic element exposes a Rectangle (Aspose.Pdf.Rectangle)
                        Aspose.Pdf.Rectangle rect = element.Rectangle;

                        // Write coordinates to CSV
                        writer.WriteLine($"{index},{rect.LLX},{rect.LLY},{rect.URX},{rect.URY}");
                        index++;
                    }
                }
            }

            Console.WriteLine($"Graphics report for page 6 saved to '{csvReport}'.");
        }
    }
}
