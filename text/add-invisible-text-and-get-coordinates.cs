// Add Invisible Text to a PDF and Retrieve Its Coordinates
//
// Demonstrates how to insert an invisible TextFragment into a PDF, save the document, then search
// for that hidden text and write its page number and bounding‑box coordinates to a text file.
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
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output_with_hidden.pdf";
        const string resultTxtPath = "hidden_text_coordinates.txt";
        const string hiddenText    = "SecretCode123";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Add an invisible TextFragment on the first page
            Page page = doc.Pages[1];

            // Position the hidden text at (100, 700) – adjust as needed
            TextFragment hiddenFragment = new TextFragment(hiddenText);
            hiddenFragment.Position = new Position(100, 700);

            // Make the fragment invisible: zero font size and transparent color
            hiddenFragment.TextState.FontSize = 0;
            hiddenFragment.TextState.ForegroundColor = Aspose.Pdf.Color.Transparent;

            // Add the fragment to the page
            page.Paragraphs.Add(hiddenFragment);

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        // Search for the hidden text and write its coordinates to a text file
        using (Document searchDoc = new Document(outputPdfPath))
        using (StreamWriter writer = new StreamWriter(resultTxtPath, false))
        {
            // TextFragmentAbsorber finds all occurrences of the specified string
            TextFragmentAbsorber absorber = new TextFragmentAbsorber(hiddenText);
            searchDoc.Pages.Accept(absorber);

            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // Retrieve page number
                int pageNumber = fragment.Page.Number;

                // Retrieve position (X, Y) and rectangle (width, height)
                double x = fragment.Position.XIndent;
                double y = fragment.Position.YIndent;
                Aspose.Pdf.Rectangle rect = fragment.Rectangle;
                double width  = rect.URX - rect.LLX;
                double height = rect.URY - rect.LLY;

                // Write coordinates to the result file
                writer.WriteLine($"Page {pageNumber}: X={x}, Y={y}, Width={width}, Height={height}");
            }
        }

        Console.WriteLine($"Hidden text added to '{outputPdfPath}'.");
        Console.WriteLine($"Coordinates of hidden text written to '{resultTxtPath}'.");
    }
}