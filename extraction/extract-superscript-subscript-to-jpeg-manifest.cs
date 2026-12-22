// Extract Superscript/Subscript Text and Create JPEG Manifest
//
// Loads a PDF, extracts text fragments that are likely superscript or subscript using a font‑size
// heuristic, saves the extracted text to a TXT file, and generates a JPEG image of the extracted
// content as a manifest.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "superscript_subscript.txt";
        const string outputJpegPath = "manifest.jpg";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPdfPath))
        {
            // Collect superscript and subscript text
            StringBuilder sb = new StringBuilder();

            // Iterate through each page because TextFragmentAbsorber works per page
            foreach (Page page in doc.Pages)
            {
                // Use TextFragmentAbsorber to get access to TextFragments collection
                TextFragmentAbsorber absorber = new TextFragmentAbsorber();
                absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);
                page.Accept(absorber);

                foreach (TextFragment fragment in absorber.TextFragments)
                {
                    // The TextFragmentState (exposed via TextState) does not expose IsSuperscript/IsSubscript
                    // in recent versions. A common heuristic is to treat a fragment with a noticeably
                    // smaller font size as superscript/subscript. Adjust the threshold as needed.
                    bool isSuperscript = false;
                    bool isSubscript = false;

                    if (fragment.TextState != null)
                    {
                        // Example heuristic: font size smaller than 8 points is considered superscript/subscript
                        if (fragment.TextState.FontSize < 8)
                        {
                            isSuperscript = true;
                            isSubscript = true;
                        }
                    }

                    if (isSuperscript || isSubscript)
                    {
                        sb.AppendLine(fragment.Text);
                    }
                }
            }

            // Save extracted text to a .txt file
            File.WriteAllText(outputTxtPath, sb.ToString(), Encoding.UTF8);
            Console.WriteLine($"Extracted superscript/subscript text saved to '{outputTxtPath}'.");

            // Create a simple PDF containing the extracted text to render as JPEG
            using (Document manifestDoc = new Document())
            {
                // Add a page
                Page manifestPage = manifestDoc.Pages.Add();

                // Add the extracted text as a TextFragment
                TextFragment tf = new TextFragment(sb.ToString());
                tf.Position = new Position(0, 0);
                tf.TextState.Font = FontRepository.FindFont("Arial");
                tf.TextState.FontSize = 12;
                tf.TextState.ForegroundColor = Color.Black;
                manifestPage.Paragraphs.Add(tf);

                // Render the first page of the manifest PDF to JPEG
                JpegDevice jpegDevice = new JpegDevice(new Resolution(300));
                jpegDevice.Process(manifestDoc.Pages[1], outputJpegPath);
                Console.WriteLine($"JPEG manifest saved to '{outputJpegPath}'.");
            }
        }
    }
}
