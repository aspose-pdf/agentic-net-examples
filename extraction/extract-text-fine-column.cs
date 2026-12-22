// Extract Text from PDF with Fine Column Detection
//
// Demonstrates loading a PDF, configuring TextAbsorber with a low ScaleFactor for better column
// separation, extracting text from all pages, and saving the result to a plain text file.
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

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Create a TextAbsorber to extract text.
            TextAbsorber absorber = new TextAbsorber();

            // Configure extraction options for fine column detection.
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            {
                ScaleFactor = 0.1 // Smaller scale factor improves column separation.
            };

            // Apply the absorber to all pages of the document.
            doc.Pages.Accept(absorber);

            // Write the extracted text to a plain text file.
            File.WriteAllText(outputPath, absorber.Text);
        }

        Console.WriteLine($"Text extracted to '{outputPath}'.");
    }
}