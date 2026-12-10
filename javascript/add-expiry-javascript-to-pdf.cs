using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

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

        // Load the PDF and embed a JavaScript action that closes the document after 5 minutes (300,000 ms)
        using (Document doc = new Document(inputPath))
        {
            string js = "app.setTimeOut('this.closeDoc();', 300000);";
            doc.OpenAction = new JavascriptAction(js);

            // Save the PDF with the embedded script
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with expiry script to '{outputPath}'.");
    }
}
