// Load the PDF, count TextFragment objects on page two, and write the count value to a txt file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "page2_textfragment_count.txt";

        // Verify the source PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Ensure the document has at least two pages (1‑based indexing)
            if (pdfDoc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The PDF does not contain a second page.");
                File.WriteAllText(outputTxtPath, "0");
                return;
            }

            // Access page 2 (pages are 1‑based)
            Page pageTwo = pdfDoc.Pages[2];

            // Count objects of type TextFragment in the page's Paragraphs collection
            int textFragmentCount = 0;
            foreach (var paragraph in pageTwo.Paragraphs)
            {
                if (paragraph is TextFragment)
                    textFragmentCount++;
            }

            // Write the count to a text file
            File.WriteAllText(outputTxtPath, textFragmentCount.ToString());
        }

        Console.WriteLine($"TextFragment count on page 2 written to '{outputTxtPath}'.");
    }
}