using System;
using System.IO;
using Aspose.Pdf.Facades;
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

        // Load the PDF document
        var editor = new PdfContentEditor();
        editor.BindPdf(inputPath);

        // Define the text appearance (italic)
        var textState = new TextState { FontStyle = FontStyles.Italic };

        // Replace all occurrences of "Internal" with "External" on every page (pageNumber = 0)
        editor.ReplaceText("Internal", 0, "External", textState);

        // Save the modified PDF
        editor.Save(outputPath);

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
