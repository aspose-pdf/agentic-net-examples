// Add Button Fields Over Text Fragments in PDF
//
// Loads a PDF, extracts each text fragment with its position, and creates a button field over the
// fragment rectangle with the fragment text as a tooltip, then saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_with_buttons.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Extract all text fragments with their positions.
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            doc.Pages.Accept(absorber); // processes all pages

            // Iterate over each fragment and create a button field over its rectangle.
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // The page on which the fragment resides (1‑based index).
                int pageNumber = fragment.Page.Number; // <-- corrected property

                // Rectangle of the fragment.
                Aspose.Pdf.Rectangle rect = fragment.Rectangle;

                // Create a button field on the target page at the fragment's rectangle.
                ButtonField button = new ButtonField(doc.Pages[pageNumber], rect);

                // Set the tooltip (AlternateName) – here we use the fragment's text.
                button.AlternateName = fragment.Text;

                // Add the button to the page's annotations collection.
                doc.Pages[pageNumber].Annotations.Add(button);
            }

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with button fields: {outputPath}");
    }
}
