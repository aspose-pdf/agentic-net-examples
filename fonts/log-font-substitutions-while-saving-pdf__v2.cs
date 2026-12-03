using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPdfPath = "SubstitutionDetails.pdf";
        const string logPath = "SubstitutionDetails.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Clear previous log file
        File.WriteAllText(logPath, string.Empty);

        using (Document doc = new Document(inputPath))
        {
            int substitutionCount = 0;
            // Attach FontSubstitution event handler – signature is (oldFont, newFont)
            doc.FontSubstitution += (oldFont, newFont) =>
            {
                substitutionCount++;
                string line = $"Original Font = {oldFont.FontName}, Substituted Font = {newFont.FontName}";
                File.AppendAllText(logPath, line + Environment.NewLine);
            };

            // Optional: force font processing by absorbing text on each page
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                var absorber = new TextAbsorber();
                page.Accept(absorber);
            }

            // Save the PDF – the event fires during save if any substitution occurs
            doc.Save(outputPdfPath);
            Console.WriteLine($"Font substitution events recorded: {substitutionCount}");
        }

        Console.WriteLine($"PDF saved to '{outputPdfPath}'. Font substitution details written to '{logPath}'.");
    }
}
