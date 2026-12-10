// Insert Text with Custom Font into PDF
//
// Loads an existing PDF, creates a TextFragment, sets its font and size, adds it to the first page,
// and saves the modified document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextFragment with the desired text
            TextFragment fragment = new TextFragment("Sample text with custom font and size.");

            // Set font and size via the TextState property
            fragment.TextState.Font = FontRepository.FindFont("Arial"); // replace with any installed font name
            fragment.TextState.FontSize = 14; // desired font size

            // Add the fragment to the first page (pages are 1‑based)
            Page page = doc.Pages[1];
            page.Paragraphs.Add(fragment);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}