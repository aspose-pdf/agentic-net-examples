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

        try
        {
            // Load the PDF document using the high‑level Document API.
            Document pdf = new Document(inputPath);

            // Search for every occurrence of the word "Sample".
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("Sample");
            pdf.Pages.Accept(absorber);

            // Replace each found fragment with "Example" and change its colour to blue.
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.Text = "Example";
                fragment.TextState.ForegroundColor = Aspose.Pdf.Color.Blue;
            }

            // Save the modified PDF.
            pdf.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
