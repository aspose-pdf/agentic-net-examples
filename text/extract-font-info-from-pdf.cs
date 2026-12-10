// Extract Font Information from PDF Text Fragments
//
// Loads a PDF, uses a TextFragmentAbsorber with pure formatting to retrieve each text fragment's
// font name and size, and writes the details to a plain‑text report.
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
        const string inputPdf = "input.pdf";
        const string reportPath = "font_report.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Use TextFragmentAbsorber to collect individual text fragments (includes font info)
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            // Pure extraction mode preserves original formatting such as font name and size
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);
            doc.Pages.Accept(absorber);

            // Write the extracted font details to a plain text report
            using (StreamWriter writer = new StreamWriter(reportPath, false))
            {
                int fragmentIndex = 1;
                foreach (TextFragment fragment in absorber.TextFragments)
                {
                    // Font may be null for some fragments; handle gracefully
                    string fontName = fragment.TextState.Font?.FontName ?? "Unknown";
                    string fontSize = fragment.TextState.FontSize
                        .ToString(System.Globalization.CultureInfo.InvariantCulture);

                    writer.WriteLine($"Fragment {fragmentIndex}:");
                    writer.WriteLine($"  Text      : {fragment.Text}");
                    writer.WriteLine($"  Font Name : {fontName}");
                    writer.WriteLine($"  Font Size : {fontSize}");
                    writer.WriteLine();

                    fragmentIndex++;
                }
            }
        }

        Console.WriteLine($"Font report written to '{reportPath}'.");
    }
}
