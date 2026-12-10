// Count Phrase Occurrences in a PDF
//
// Loads a PDF, extracts all its text, counts how many times the word "Agreement" appears, and
// writes the count to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "agreement_count.txt";
        const string phrase = "Agreement";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Extract all text from the document using TextAbsorber
            TextAbsorber absorber = new TextAbsorber();
            doc.Pages.Accept(absorber);
            string allText = absorber.Text ?? string.Empty;

            // Count occurrences of the phrase "Agreement"
            int count = 0;
            int startIndex = 0;
            while ((startIndex = allText.IndexOf(phrase, startIndex, StringComparison.Ordinal)) != -1)
            {
                count++;
                startIndex += phrase.Length;
            }

            // Write the count to a text file
            File.WriteAllText(outputPath, count.ToString());
            Console.WriteLine($"Found {count} occurrences of \"{phrase}\". Count written to {outputPath}.");
        }
    }
}