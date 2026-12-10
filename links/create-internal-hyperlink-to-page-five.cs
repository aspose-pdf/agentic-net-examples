// Create Internal PDF Hyperlink to Page Five
//
// Loads a PDF, adds an invisible target paragraph on page 5 and a visible link on page 1 using
// LocalHyperlink, then saves the document with the internal hyperlink.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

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
            // Ensure the document has at least 5 pages (Aspose.Pdf uses 1‑based indexing)
            while (doc.Pages.Count < 5)
                doc.Pages.Add();

            // -----------------------------------------------------------------
            // 1️⃣ Create a *target* paragraph on page 5 that will be the hyperlink destination.
            //    The paragraph can be an empty (or invisible) TextFragment – it only needs to
            //    exist so that LocalHyperlink can reference it via its BaseParagraph ctor.
            // -----------------------------------------------------------------
            TextFragment targetFragment = new TextFragment(string.Empty);
            // Make the fragment effectively invisible (tiny font, no visible characters).
            targetFragment.TextState.FontSize = 0.1f;
            targetFragment.TextState.Font = FontRepository.FindFont("Arial");
            doc.Pages[5].Paragraphs.Add(targetFragment);

            // -----------------------------------------------------------------
            // 2️⃣ Create the visible link text on the first page.
            // -----------------------------------------------------------------
            TextFragment linkFragment = new TextFragment("Go to page 5");

            // Assign a LocalHyperlink that points to the *targetFragment* created above.
            // The Hyperlink property belongs to TextFragment, not to TextFragmentState.
            linkFragment.Hyperlink = new LocalHyperlink(targetFragment);

            // Style the link (blue and underlined) – optional but typical for hyperlinks.
            linkFragment.TextState.FontSize = 12;
            linkFragment.TextState.Font = FontRepository.FindFont("Arial");
            linkFragment.TextState.ForegroundColor = Aspose.Pdf.Color.Blue;
            linkFragment.TextState.Underline = true;

            // Add the link fragment to the first page (Pages[1] is the first page).
            doc.Pages[1].Paragraphs.Add(linkFragment);

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with internal hyperlink to page 5: {outputPath}");
    }
}
