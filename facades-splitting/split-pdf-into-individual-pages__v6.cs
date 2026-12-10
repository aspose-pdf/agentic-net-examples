// Split PDF into Individual Pages and Rename Files
//
// Demonstrates how to split a PDF into separate page files using Aspose.Pdf.Facades.PdfFileEditor
// and rename the generated files to a custom "Page_{index}.pdf" pattern.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputFolder = "SplitPages";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Split the PDF into individual pages using the two‑argument overload
        PdfFileEditor editor = new PdfFileEditor();
        editor.SplitToPages(inputPath, outputFolder);

        // The default output files are named "<sourceFileName>_1.pdf", "<sourceFileName>_2.pdf", etc.
        // Rename them to the required pattern "Page_{index}.pdf"
        string sourceFileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
        string[] generatedFiles = Directory.GetFiles(outputFolder, $"{sourceFileNameWithoutExt}_*.pdf");

        // Sort files by the page number extracted from the default name
        Array.Sort(generatedFiles, (a, b) =>
        {
            int GetPageNumber(string path)
            {
                string name = Path.GetFileNameWithoutExtension(path);
                int underscore = name.LastIndexOf('_');
                if (underscore >= 0 && int.TryParse(name.Substring(underscore + 1), out int num))
                    return num;
                return 0;
            }
            return GetPageNumber(a).CompareTo(GetPageNumber(b));
        });

        // Rename each file to "Page_{index}.pdf"
        for (int i = 0; i < generatedFiles.Length; i++)
        {
            string newFilePath = Path.Combine(outputFolder, $"Page_{i + 1}.pdf");
            if (File.Exists(newFilePath))
                File.Delete(newFilePath);
            File.Move(generatedFiles[i], newFilePath);
        }

        Console.WriteLine($"PDF split into individual pages saved in '{outputFolder}'.");
    }
}