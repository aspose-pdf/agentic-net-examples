// Measure TextFragment Width and Save to Metadata
//
// Loads a PDF, extracts the first TextFragment, measures its text width using
// TextState.MeasureString, and writes the result to a simple metadata file.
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
        const string metadataPath = "metadata.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(pdfPath))
            {
                // Ensure the PDF has at least one page.
                if (doc.Pages.Count < 1)
                {
                    Console.Error.WriteLine("PDF contains no pages.");
                    return;
                }

                Page page = doc.Pages[1];

                // Ensure the first page has at least one paragraph.
                if (page.Paragraphs.Count < 1)
                {
                    Console.Error.WriteLine("First page contains no paragraphs.");
                    return;
                }

                // Attempt to cast the first paragraph to a TextFragment.
                TextFragment fragment = page.Paragraphs[1] as TextFragment;
                if (fragment == null)
                {
                    Console.Error.WriteLine("First paragraph is not a TextFragment.");
                    return;
                }

                // Measure the width of the fragment's text using its TextState.
                double width = fragment.TextState.MeasureString(fragment.Text);

                // Record the measured width in a simple metadata file.
                string metadata = $"TextFragmentWidth={width}";
                File.WriteAllText(metadataPath, metadata);
                Console.WriteLine($"Width recorded to {metadataPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}