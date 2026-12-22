// Extract Text from PDF Pages to Separate Files
//
// Loads a PDF, extracts the plain text of each page using Aspose.Pdf, and saves each page's content
// into its own .txt file named by page number.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "PagesText";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
            {
                // Extract text from the current page using TextAbsorber
                TextAbsorber absorber = new TextAbsorber
                {
                    ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
                };
                pdfDoc.Pages[pageNum].Accept(absorber);
                string pageText = absorber.Text ?? string.Empty;

                // Write the extracted text to a file named by page number
                string outputPath = Path.Combine(outputFolder, $"Page_{pageNum}.txt");
                File.WriteAllText(outputPath, pageText);
            }
        }

        Console.WriteLine("Text extraction completed.");
    }
}