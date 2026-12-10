// Add Tab Stops to a TextFragment in a PDF
//
// Demonstrates loading a PDF, defining TabStops with alignment and leader types, applying them to a
// TextFragment, and saving the modified document.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TabStops collection and configure each TabStop
            TabStops tabStops = new TabStops();

            TabStop leftTab = new TabStop(100);
            leftTab.AlignmentType = TabAlignmentType.Left;
            leftTab.LeaderType = TabLeaderType.Dot; // dotted leader
            tabStops.Add(leftTab);

            TabStop centerTab = new TabStop(200);
            centerTab.AlignmentType = TabAlignmentType.Center;
            centerTab.LeaderType = TabLeaderType.Solid; // solid leader
            tabStops.Add(centerTab);

            TabStop rightTab = new TabStop(300);
            rightTab.AlignmentType = TabAlignmentType.Right;
            rightTab.LeaderType = TabLeaderType.None; // no leader
            tabStops.Add(rightTab);

            // Create a TextFragment containing tab characters; supply the TabStops collection
            TextFragment fragment = new TextFragment("Item1\tItem2\tItem3", tabStops);

            // Optional styling
            fragment.TextState.Font = FontRepository.FindFont("Arial");
            fragment.TextState.FontSize = 12;

            // Add the fragment to the first page (1‑based indexing)
            Page page = doc.Pages[1];
            page.Paragraphs.Add(fragment);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
