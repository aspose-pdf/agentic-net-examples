// Extract Text from PDF with Wide Column Scaling
//
// Shows how to load a PDF, set TextAbsorber.ExtractionOptions.ScaleFactor to 2.0 for wide column
// extraction, extract text from all pages, and save the result to a text file.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextAbsorber and configure extraction options
            TextAbsorber absorber = new TextAbsorber();

            // Set ScaleFactor to 2.0 for wide column extraction
            absorber.ExtractionOptions.ScaleFactor = 2.0;

            // Apply the absorber to all pages of the document
            doc.Pages.Accept(absorber);

            // Write the extracted text to a plain text file
            File.WriteAllText(outputPath, absorber.Text);
        }

        Console.WriteLine($"Text extracted to '{outputPath}'.");
    }
}