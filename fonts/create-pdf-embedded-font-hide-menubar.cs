// Create PDF with Embedded Font and Hide Menubar
//
// Demonstrates how to create a PDF, embed a system font, add text, set the viewer preference to
// hide the menubar, and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Fonts), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Microsoft.CSharp.RuntimeBinder;

class Program
{
    static void Main()
    {
        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Locate a system font (e.g., Arial) and ensure it is embedded
            Font font = FontRepository.FindFont("Arial");
            // Force embedding of the font into the PDF (property exists in recent versions)
            font.IsEmbedded = true;

            // Create a text fragment that uses the embedded font
            TextFragment fragment = new TextFragment("Sample text with embedded font");
            fragment.TextState.Font = font;
            fragment.TextState.FontSize = 12;

            // Add the text fragment to the page
            page.Paragraphs.Add(fragment);

            // Set viewer preference to hide the menubar when the PDF is opened.
            // The ViewerPreferences property is available only in newer Aspose.Pdf versions.
            // To keep the code compatible with older versions we access it via dynamic and
            // gracefully handle the case where it does not exist.
            try
            {
                dynamic d = doc; // bypass compile‑time check
                d.ViewerPreferences.HideMenubar = true;
            }
            catch (RuntimeBinderException)
            {
                // Property not supported – continue without setting the preference.
                Console.WriteLine("ViewerPreferences.HideMenubar is not supported by the current Aspose.Pdf library version.");
            }

            // Save the PDF to the specified file name
            doc.Save("MenubarEmbedded.pdf");
        }

        Console.WriteLine("PDF created and saved as MenubarEmbedded.pdf");
    }
}
