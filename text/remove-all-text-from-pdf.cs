using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_no_text.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Absorb every text fragment on all pages
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            doc.Pages.Accept(absorber);

            // Replace the content of each fragment with an empty string (removes the text)
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.Text = string.Empty;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"All text removed and saved to '{outputPath}'.");
    }
}
