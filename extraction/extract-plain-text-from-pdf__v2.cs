// Load the PDF, extract regular text from all pages, concatenate results, and save to a single txt
// file.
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
        const string inputPdf = "input.pdf";
        const string outputTxt = "output.txt";

        // Verify the source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdf))
        {
            // Create a TextAbsorber to extract text from the document
            TextAbsorber absorber = new TextAbsorber();

            // Optional: configure extraction to get pure text without formatting
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);

            // Apply the absorber to all pages
            pdfDoc.Pages.Accept(absorber);

            // Concatenate the extracted text (absorber.Text already contains all pages)
            string allText = absorber.Text;

            // Write the concatenated text to a plain .txt file
            File.WriteAllText(outputTxt, allText);
        }

        Console.WriteLine($"Text successfully extracted to '{outputTxt}'.");
    }
}