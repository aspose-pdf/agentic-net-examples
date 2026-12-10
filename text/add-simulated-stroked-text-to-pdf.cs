// Add Simulated Stroked Text to PDF
//
// Loads an existing PDF, creates a TextFragment with a bold font and fill color to simulate a
// stroked effect, places it on the first page, and saves the modified document.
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
        const string outputPath = "stroked_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            Page page = doc.Pages[1];

            // Create a TextFragment with the desired content
            TextFragment fragment = new TextFragment("Stroked Text");

            // Stroke (outline) is not directly supported on TextFragmentState.
            // Simulate an outlined effect by using a bold font and setting the fill color.
            fragment.TextState.Font = FontRepository.FindFont("Helvetica-Bold");
            fragment.TextState.FontSize = 12; // adjust as needed
            fragment.TextState.ForegroundColor = Color.Blue; // fill / visible color

            // Add the TextFragment to the page
            page.Paragraphs.Add(fragment);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with simulated stroked text to '{outputPath}'.");
    }
}
