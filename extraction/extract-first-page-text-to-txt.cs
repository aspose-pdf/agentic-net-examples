// Extract First Page Text from PDF to TXT
//
// Shows how to open a PDF with Aspose.Pdf, extract the text of the first page using TextAbsorber,
// and write the result to a .txt file.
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
        const string inputPdfPath  = "input.pdf";
        const string outputTxtPath = "page1.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Open the PDF document inside a using block for deterministic disposal.
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // TextAbsorber extracts text; configure if needed.
                TextAbsorber absorber = new TextAbsorber();

                // Aspose.Pdf uses 1‑based page indexing. Extract text from the first page only.
                pdfDoc.Pages[1].Accept(absorber);

                // Retrieve the extracted text.
                string pageText = absorber.Text ?? string.Empty;

                // Write the text to a .txt file.
                File.WriteAllText(outputTxtPath, pageText);
            }

            Console.WriteLine($"Text from page 1 saved to '{outputTxtPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}