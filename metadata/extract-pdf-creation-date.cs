using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "CreationDate.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Retrieve the CreationDate from the document's metadata
            DateTime? creationDate = doc.Info.CreationDate;

            // Convert to a readable string; handle null if the property is missing
            string dateText = creationDate?.ToString("o") ?? "CreationDate not set";

            // Write the date to a text file
            File.WriteAllText(outputTxt, dateText);
        }

        Console.WriteLine($"CreationDate saved to '{outputTxt}'.");
    }
}