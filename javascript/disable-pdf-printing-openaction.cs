using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // Required for JavascriptAction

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

        // Load the PDF, embed JavaScript that disables printing, and assign it to OpenAction
        using (Document doc = new Document(inputPath))
        {
            // JavaScript to override the print function (effectively disabling printing)
            string js = "this.print = function() {};";

            // Set the OpenAction to execute the JavaScript when the document is opened
            doc.OpenAction = new JavascriptAction(js);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with printing disabled: {outputPath}");
    }
}