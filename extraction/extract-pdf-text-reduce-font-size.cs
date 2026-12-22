// Extract Text and Reduce Font Size in PDF
//
// Loads a PDF, captures its text fragments with a TextFragmentAbsorber, reduces each fragment's
// font size, and writes the combined extracted text to a .txt file.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Create absorber to capture text fragments with formatting details
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();

            // Process all pages
            doc.Pages.Accept(absorber);

            // Reduce font size of each fragment (e.g., by 20%)
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // FontSize is a float; use a float literal or cast the result to float
                fragment.TextState.FontSize = fragment.TextState.FontSize * 0.8f;
            }

            // Extract the combined text
            string extractedText = absorber.Text;

            // Write the result to a text file
            File.WriteAllText(outputPath, extractedText);
        }

        Console.WriteLine($"Text extracted to '{outputPath}'.");
    }
}
