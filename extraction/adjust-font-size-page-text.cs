// Adjust Font Size of PDF Text Fragments and Extract Text
//
// The example loads a PDF, uses a TextFragmentAbsorber to capture text on page 9, reduces each
// fragment's font size by 20 %, and writes the resulting text to a .txt file.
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
        const string outputTxtPath = "output.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 9 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 9)
            {
                Console.Error.WriteLine("The document does not contain page 9.");
                return;
            }

            // Create a TextFragmentAbsorber to capture text fragments on page 9
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();

            // Accept the absorber only on page 9
            doc.Pages[9].Accept(absorber);

            // Adjust each fragment's font size by reducing it to 80% of its original value
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // FontSize is a float; use a float literal for the multiplier
                fragment.TextState.FontSize = fragment.TextState.FontSize * 0.8f;
            }

            // Concatenate the adjusted text from all fragments
            string adjustedText = string.Empty;
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                adjustedText += fragment.Text;
            }

            // Write the adjusted text to the output file
            File.WriteAllText(outputTxtPath, adjustedText);
        }

        Console.WriteLine($"Adjusted text saved to '{outputTxtPath}'.");
    }
}