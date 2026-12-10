// Extract Text Fragments Matching a Phrase from PDF
//
// Loads a PDF, searches for a specific phrase using TextFragmentAbsorber, writes each matching
// fragment to a text file, and saves the (unchanged) PDF.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string fragmentsPath = "fragments.txt";
        const string phraseToFind = "search phrase";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Use TextFragmentAbsorber to locate the phrase and retrieve matching fragments
                // The search string is supplied via the constructor (SearchString property does not exist)
                TextFragmentAbsorber absorber = new TextFragmentAbsorber(phraseToFind);
                absorber.TextSearchOptions = new TextSearchOptions(true); // case‑sensitive (adjust as needed)

                // Search all pages – Accept is defined on the Pages collection, not on Document
                doc.Pages.Accept(absorber);

                // Write each matching fragment to a text file
                using (StreamWriter writer = new StreamWriter(fragmentsPath, false))
                {
                    foreach (TextFragment fragment in absorber.TextFragments)
                    {
                        writer.WriteLine(fragment.Text);
                    }
                }

                // Save the (unchanged) PDF; Document.Save without options always writes PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Fragments saved to '{fragmentsPath}'. PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
