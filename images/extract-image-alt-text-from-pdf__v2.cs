using System;
using System.IO;
using System.Text;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "image_alts.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            StringBuilder altTexts = new StringBuilder();

            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Iterate over all images on the page
                foreach (XImage img in page.Resources.Images)
                {
                    // GetAlternativeText returns a List<string> – iterate through it
                    var alts = img.GetAlternativeText(page);
                    if (alts != null)
                    {
                        foreach (var alt in alts)
                        {
                            if (!string.IsNullOrEmpty(alt))
                            {
                                altTexts.AppendLine(alt);
                            }
                        }
                    }
                }
            }

            // Write the concatenated alt texts to a text file
            File.WriteAllText(outputTxt, altTexts.ToString());
            Console.WriteLine($"Alt texts extracted to '{outputTxt}'.");
        }
    }
}
