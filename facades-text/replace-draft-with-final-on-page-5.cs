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

        // Verify the source PDF exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document.
        Document pdfDocument = new Document(inputPath);

        // Create an absorber that looks for the term "Draft".
        TextFragmentAbsorber absorber = new TextFragmentAbsorber("Draft");

        // Apply the absorber only to page 5 (1‑based index).
        // Using the page‑specific Accept overload avoids the need for TextSearchOptions page range.
        pdfDocument.Pages[5].Accept(absorber);

        // Replace each found fragment with "Final".
        foreach (TextFragment fragment in absorber.TextFragments)
        {
            fragment.Text = "Final";
        }

        // Save the modified PDF to a new file.
        pdfDocument.Save(outputPath);

        Console.WriteLine($"Replaced text saved to '{outputPath}'.");
    }
}
