// Create PDF with Duplex Long Edge Printing
//
// Shows how to set the duplex printing mode to flip on the long edge, add a page with sample text,
// and save the PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Ensure output directory exists
        const string outputPath = "DuplexLongEdge.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Set duplex printing mode to flip on the long edge
            doc.Duplex = PrintDuplex.DuplexFlipLongEdge;

            // Add a page and some sample text
            Page page = doc.Pages.Add();
            TextFragment tf = new TextFragment("Sample PDF with DuplexFlipLongEdge setting.");
            page.Paragraphs.Add(tf);

            // Save the document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
