using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string txtPath = "InitScript.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Retrieve the JavaScript script text associated with the key "InitScript"
            string script = doc.JavaScript["InitScript"];
            if (!string.IsNullOrEmpty(script))
            {
                // Save the script to a text file
                File.WriteAllText(txtPath, script);
                Console.WriteLine($"InitScript saved to '{txtPath}'.");
            }
            else
            {
                Console.WriteLine("InitScript not found in the PDF.");
            }
        }
    }
}
