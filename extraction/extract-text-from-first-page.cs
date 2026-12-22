// Extract Text from First PDF Page to TXT
//
// Shows how to load a PDF, use TextAbsorber to extract plain text from page 1, and write the result
// to a .txt file.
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
        const string pdfPath = "input.pdf";
        const string txtPath = "page1.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // TextAbsorber extracts text; it works on the whole document or a specific page
            TextAbsorber absorber = new TextAbsorber();

            // Apply absorber only to page 1 (Aspose.Pdf uses 1‑based indexing)
            doc.Pages[1].Accept(absorber);

            // Retrieve extracted text
            string extractedText = absorber.Text ?? string.Empty;

            // Write the text to a .txt file
            File.WriteAllText(txtPath, extractedText);
        }

        Console.WriteLine($"Text from page 1 saved to '{txtPath}'.");
    }
}