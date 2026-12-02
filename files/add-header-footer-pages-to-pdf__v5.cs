using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "Sample59.pdf";
        const string outputPath = "SampleHeaderFooterPair.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Remember the original page count (1‑based indexing)
            int originalPageCount = doc.Pages.Count;

            // Add two new pages at the end of the document
            doc.Pages.Add(); // first new page
            doc.Pages.Add(); // second new page

            // First added page: insert "Header"
            Page headerPage = doc.Pages[originalPageCount + 1]; // 1‑based index
            TextFragment headerFragment = new TextFragment("Header");
            headerPage.Paragraphs.Add(headerFragment);

            // Second added page: insert "Footer"
            Page footerPage = doc.Pages[originalPageCount + 2];
            TextFragment footerFragment = new TextFragment("Footer");
            footerPage.Paragraphs.Add(footerFragment);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with header/footer to '{outputPath}'.");
    }
}