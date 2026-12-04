using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // required for JavascriptAction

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

        // Load the PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // JavaScript executed on document open.
            // It updates the PDF metadata (Title and Author) dynamically.
            string js = "this.info.Title = 'Modified Title'; this.info.Author = 'Modified Author';";

            // Assign the JavascriptAction to the document's OpenAction.
            doc.OpenAction = new JavascriptAction(js);

            // Save the PDF with the embedded JavaScript.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with JavaScript action to '{outputPath}'.");
    }
}
